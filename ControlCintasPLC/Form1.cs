using ControlCintasPLC.Controles;
using ControlCintasPLC.Pantalla;
using ControlCintasPLC.Planta;

namespace ControlCintasPLC
{
    /// <summary>
    /// Pantalla principal para el programa SCL de N cintas (DB10..DB13).
    /// Al abrir no se escribe nada en el PLC: cada escritura la pide el usuario con un botón.
    /// </summary>
    public partial class Form1 : Form
    {
        // Separación vertical entre paneles de un mismo tipo.
        private const int Separacion = 4;

        private readonly Configuracion config;
        private ServicioPlc? servicio;
        private string direccion = "";
        private bool leyendo;               // hay una lectura en curso: el tick siguiente no se superpone
        private bool coherenciaRevisada;    // la comparación PLC / configuración se hace una vez por conexión
        private FotoPlanta? ultimaFoto;

        private readonly List<CintaControl> cintas = new();
        private readonly List<TemperaturaControl> temperaturas = new();
        private readonly List<VariadorControl> variadores = new();

        public Form1()
        {
            InitializeComponent();

            // Valores recordados del uso anterior (o los de siempre, si no hay).
            config = Configuracion.Cargar();
            txtIP.Text = config.Ip;
            txtPort.Text = config.Puerto.ToString();
            txtDelay.Text = config.RetardoMs.ToString();

            ArmarPaneles();
            LimpiarIndicadores();
            if (config.Correcciones.Count > 0)
                Avisar($"Se corrigieron {config.Correcciones.Count} valores de la configuración: {config.Correcciones[0]}");
        }

        // ------------------------------------------------------------ Paneles

        /// <summary>
        /// Excepción a «todo en el diseñador»: la cantidad de cintas, temperaturas y variadores
        /// se conoce recién al leer la configuración. Cada panel es un UserControl hecho en el
        /// diseñador; aquí sólo se ponen N copias, una debajo de otra.
        /// </summary>
        private void ArmarPaneles()
        {
            Vaciar(pnlCintas, cintas);
            Vaciar(pnlTemperaturas, temperaturas);
            Vaciar(pnlVariadores, variadores);

            for (int i = 0; i < config.Planta.Cintas.Count; i++)
            {
                var c = new CintaControl();
                c.Location = new Point(0, i * (c.Height + Separacion));
                c.Configurar(i + 1, config.Planta.Cintas[i]);
                c.Marcha += Cinta_Marcha;
                c.Paro += Cinta_Paro;
                c.Rearmar += Cinta_Rearmar;
                c.SensorSimulado += Cinta_SensorSimulado;
                cintas.Add(c);
                pnlCintas.Controls.Add(c);
            }

            for (int i = 0; i < config.Planta.Temperaturas.Count; i++)
            {
                var t = new TemperaturaControl();
                t.Location = new Point(0, i * (t.Height + Separacion));
                t.Configurar(i + 1, config.Planta.Temperaturas[i]);
                t.Simular += Temperatura_Simular;
                temperaturas.Add(t);
                pnlTemperaturas.Controls.Add(t);
            }

            for (int i = 0; i < config.Planta.Variadores.Count; i++)
            {
                var v = new VariadorControl();
                v.Location = new Point(0, i * (v.Height + Separacion));
                v.Configurar(i + 1, config.Planta.Variadores[i]);
                v.AplicarConsigna += Variador_AplicarConsigna;
                v.CambiarSentido += Variador_CambiarSentido;
                v.FalloSimulado += Variador_FalloSimulado;
                variadores.Add(v);
                pnlVariadores.Controls.Add(v);
            }

            grpCintas.Text = $"Cintas ({cintas.Count})";
            grpTemperaturas.Text = $"Temperaturas ({temperaturas.Count})";
            grpVariadores.Text = $"Variadores ({variadores.Count})";
        }

        private static void Vaciar<T>(Panel panel, List<T> lista) where T : Control
        {
            foreach (T control in lista)
            {
                panel.Controls.Remove(control);
                control.Dispose();
            }
            lista.Clear();
        }

        // ------------------------------------------------------- Indicadores

        /// <summary>Muestra un aviso con la hora en la línea de mensajes, sin interrumpir.</summary>
        private void Avisar(string texto) => lblMensaje.Text = $"{DateTime.Now:HH:mm:ss}  {texto}";

        private static void MostrarError(string texto, Exception ex)
        {
            MessageBox.Show($"{texto}\n\nDetalle: {ex.Message}", "Control de cintas",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        private static void Pintar(ToolStripStatusLabel etiqueta, Indicacion i)
        {
            etiqueta.Text = i.Texto;
            etiqueta.BackColor = Colores.Fondo(i.Tono);
        }

        /// <summary>Estado neutro: sin conexión no se muestran valores viejos como si fueran reales.</summary>
        private void LimpiarIndicadores()
        {
            ultimaFoto = null;
            foreach (var c in cintas) c.Limpiar();
            foreach (var t in temperaturas) t.Limpiar();
            foreach (var v in variadores) v.Limpiar();
            stConexion.Text = "Sin conexión";
            Pintar(stEmergencia, new Indicacion("Emergencia: --", Tono.Neutro));
            Pintar(stSimulacion, new Indicacion(Presentacion.SinDato, Tono.Neutro));
            Pintar(stSecuencia, new Indicacion(Presentacion.SinDato, Tono.Neutro));
            btnSimulacion.Text = "Activar simulación";
        }

        private void Mostrar(FotoPlanta f)
        {
            ultimaFoto = f;
            bool sim = f.General.SimulacionActiva;
            for (int i = 0; i < cintas.Count; i++) cintas[i].Mostrar(f.Cintas[i], sim);
            for (int i = 0; i < temperaturas.Count; i++) temperaturas[i].Mostrar(f.Temperaturas[i], sim);
            for (int i = 0; i < variadores.Count; i++) variadores[i].Mostrar(f.Variadores[i], sim);

            stConexion.Text = $"Conectado a {direccion}";
            Pintar(stEmergencia, Presentacion.Emergencia(f.General));
            Pintar(stSimulacion, Presentacion.Simulacion(f.General));
            Pintar(stSecuencia, Presentacion.Secuencia(f.General));
            btnSimulacion.Text = sim ? "Desactivar simulación" : "Activar simulación";
        }

        // ---------------------------------------------------------- Conexión

        private bool Conectado => servicio is { Conectado: true };

        private bool VerificarConexion()
        {
            if (Conectado) return true;
            MessageBox.Show("Primero conecte el PLC.");
            return false;
        }

        private static bool IpValida(string texto) => System.Net.IPAddress.TryParse(texto.Trim(), out _);

        private void CerrarServicio()
        {
            timerLectura.Stop();
            var s = servicio;
            servicio = null;
            if (s is null) return;
            try
            {
                s.Desconectar();
            }
            finally
            {
                s.Dispose();
            }
        }

        private async void btnConectar_Click(object? sender, EventArgs e)
        {
            if (!int.TryParse(txtPort.Text, out int puerto) || !Configuracion.PuertoValido(puerto))
            {
                MessageBox.Show("Ingrese un puerto válido (1 a 65535).");
                return;
            }

            string ip = txtIP.Text.Trim();
            btnConectar.Enabled = false;
            try
            {
                CerrarServicio();
                LimpiarIndicadores();
                var nuevo = new ServicioPlc(new TransporteS7Net(ip, puerto), config.Planta.Db);
                servicio = nuevo;
                await nuevo.ConectarAsync();
                if (nuevo.Conectado)
                {
                    direccion = $"{ip}:{puerto}";
                    coherenciaRevisada = false;
                    timerLectura.Start();

                    // Se recuerda la IP y el puerto que funcionaron.
                    config.Ip = ip;
                    config.Puerto = puerto;
                    bool guardada = config.Guardar();
                    Avisar($"Conectado al PLC en {direccion}" +
                           (guardada ? "" : $" (no se pudo guardar la configuración en {Configuracion.Ruta})"));
                }
            }
            catch (Exception ex)
            {
                CerrarServicio();
                LimpiarIndicadores();
                MostrarError($"No se pudo conectar con el PLC en {ip}:{puerto}.", ex);
            }
            finally
            {
                btnConectar.Enabled = true;
            }
        }

        private void btnDesconectar_Click(object? sender, EventArgs e)
        {
            bool habia = servicio is not null;
            try
            {
                CerrarServicio();
                if (habia) Avisar("Desconectado del PLC");
            }
            catch (Exception ex)
            {
                MostrarError("No se pudo cerrar la conexión con el PLC.", ex);
            }
            finally
            {
                LimpiarIndicadores();
            }
        }

        private async void timerLectura_Tick(object? sender, EventArgs e)
        {
            var s = servicio;
            if (leyendo || s is null) return;
            leyendo = true;
            try
            {
                var p = config.Planta;
                var foto = await s.LeerAsync(p.Cintas.Count, p.Temperaturas.Count, p.Variadores.Count);
                // Se desconectó, o cambió la configuración de planta, mientras se leía.
                if (s != servicio || p != config.Planta) return;

                Mostrar(foto);
                if (!coherenciaRevisada)
                {
                    coherenciaRevisada = true;
                    var avisos = Presentacion.Diferencias(foto, p);
                    if (avisos.Count > 0) Avisar(string.Join(" ", avisos));
                }
            }
            catch (Exception ex)
            {
                if (s != servicio) return;
                // Se detiene antes del mensaje para no apilar una ventana por cada disparo.
                CerrarServicio();
                LimpiarIndicadores();
                Avisar("Sin conexión con el PLC");
                MostrarError("Se perdió la conexión con el PLC. La lectura se detuvo; vuelva a conectar.", ex);
            }
            finally
            {
                leyendo = false;
            }
        }

        // --------------------------------------------------------- Escrituras

        /// <summary>Una escritura pedida por el usuario: avisa el resultado o muestra el error.</summary>
        private async Task Ejecutar(Func<ServicioPlc, Task> accion, string hecho, string siFalla)
        {
            if (!VerificarConexion()) return;
            try
            {
                await accion(servicio!);
                Avisar(hecho);
            }
            catch (Exception ex)
            {
                MostrarError(siFalla, ex);
            }
        }

        private async void btnMarchaLinea_Click(object? sender, EventArgs e) =>
            await Ejecutar(s => s.MarchaSecuenciaAsync(), "Marcha de la línea pedida", "No se pudo pedir la marcha de la línea.");

        private async void btnParadaLinea_Click(object? sender, EventArgs e) =>
            await Ejecutar(s => s.ParadaSecuenciaAsync(), "Parada de la línea pedida", "No se pudo pedir la parada de la línea.");

        private async void btnEmergencia_Click(object? sender, EventArgs e) =>
            await Ejecutar(s => s.EmergenciaAsync(true), "Emergencia activada desde la app", "No se pudo activar la emergencia.");

        private async void btnDesactivarEmergencia_Click(object? sender, EventArgs e) =>
            await Ejecutar(s => s.EmergenciaAsync(false), "Emergencia de la app desactivada", "No se pudo desactivar la emergencia.");

        private async void btnRearmeGeneral_Click(object? sender, EventArgs e) =>
            await Ejecutar(s => s.RearmeGeneralAsync(), "Rearme general pedido", "No se pudo pedir el rearme general.");

        private async void btnSimulacion_Click(object? sender, EventArgs e)
        {
            if (ultimaFoto is null) { VerificarConexion(); return; }
            bool activar = !ultimaFoto.General.SimulacionActiva;
            await Ejecutar(s => s.SimulacionAsync(activar),
                activar ? "Simulación activada: los sensores y fallos salen de la app" : "Simulación desactivada: entradas reales",
                "No se pudo cambiar la simulación.");
        }

        private string NombreCinta(int n) => config.Planta.Cintas[n - 1].Nombre;
        private string NombreTemperatura(int n) => config.Planta.Temperaturas[n - 1].Nombre;
        private string NombreVariador(int n) => config.Planta.Variadores[n - 1].Nombre;

        private async void Cinta_Marcha(object? sender, EventArgs e)
        {
            if (sender is not CintaControl c) return;
            await Ejecutar(s => s.MarchaCintaAsync(c.Numero, true), $"{NombreCinta(c.Numero)}: orden de marcha", "No se pudo dar la orden de marcha.");
        }

        private async void Cinta_Paro(object? sender, EventArgs e)
        {
            if (sender is not CintaControl c) return;
            await Ejecutar(s => s.MarchaCintaAsync(c.Numero, false), $"{NombreCinta(c.Numero)}: orden de paro", "No se pudo dar la orden de paro.");
        }

        private async void Cinta_Rearmar(object? sender, EventArgs e)
        {
            if (sender is not CintaControl c) return;
            await Ejecutar(s => s.RearmarCintaAsync(c.Numero), $"{NombreCinta(c.Numero)}: rearme pedido", "No se pudo pedir el rearme.");
        }

        private async void Cinta_SensorSimulado(object? sender, bool ocupado)
        {
            if (sender is not CintaControl c) return;
            await Ejecutar(s => s.SensorSimuladoAsync(c.Numero, ocupado),
                $"{NombreCinta(c.Numero)}: sensor simulado {(ocupado ? "ocupado" : "libre")}", "No se pudo cambiar el sensor simulado.");
        }

        private async void Temperatura_Simular(object? sender, short decimas)
        {
            if (sender is not TemperaturaControl t) return;
            string valor = decimas == Presentacion.RawRotura ? "rotura del sensor" : $"{decimas / 10.0:0.0} °C";
            await Ejecutar(s => s.TemperaturaSimuladaAsync(t.Numero, decimas),
                $"{NombreTemperatura(t.Numero)}: simulada {valor}", "No se pudo simular la temperatura.");
        }

        private async void Variador_AplicarConsigna(object? sender, float hz)
        {
            if (sender is not VariadorControl v) return;
            if (!VerificarConexion()) return;
            try
            {
                await servicio!.ConsignaVariadorAsync(v.Numero, hz);

                // Se recuerda la consigna aplicada.
                config.Planta.Variadores[v.Numero - 1].SetpointHz = hz;
                bool guardada = config.Guardar();
                Avisar($"{NombreVariador(v.Numero)}: consigna {hz:0.0} Hz" +
                       (guardada ? "" : $" (no se pudo guardar la configuración en {Configuracion.Ruta})"));
            }
            catch (Exception ex)
            {
                MostrarError("No se pudo escribir la consigna.", ex);
            }
        }

        private async void Variador_CambiarSentido(object? sender, bool inverso)
        {
            if (sender is not VariadorControl v) return;
            await Ejecutar(s => s.SentidoVariadorAsync(v.Numero, inverso),
                $"{NombreVariador(v.Numero)}: pedido sentido {Presentacion.Sentido(inverso).ToLowerInvariant()} (se aplica con el variador parado)",
                "No se pudo pedir el sentido de giro.");
        }

        private async void Variador_FalloSimulado(object? sender, bool fallo)
        {
            if (sender is not VariadorControl v) return;
            await Ejecutar(s => s.FalloSimuladoAsync(v.Numero, fallo),
                $"{NombreVariador(v.Numero)}: fallo simulado {(fallo ? "activado" : "quitado")}", "No se pudo cambiar el fallo simulado.");
        }

        // ------------------------------------------------------ Configuración

        private void btnConfigPlanta_Click(object? sender, EventArgs e)
        {
            using var dialogo = new ConfigPlantaForm(config.Planta);
            if (dialogo.ShowDialog(this) != DialogResult.OK || dialogo.Resultado is null) return;

            var antes = config.Planta.Db;
            var nueva = dialogo.Resultado;
            bool otrosDb = antes.General != nueva.Db.General || antes.Cintas != nueva.Db.Cintas ||
                           antes.Temperaturas != nueva.Db.Temperaturas || antes.Variadores != nueva.Db.Variadores;

            config.Planta = nueva;
            bool guardada = config.Guardar();

            // Con otros números de DB, la conexión actual habla con los DB viejos.
            if (otrosDb && servicio is not null) CerrarServicio();
            ArmarPaneles();
            LimpiarIndicadores();
            coherenciaRevisada = false;

            Avisar("Configuración de planta guardada" +
                   (guardada ? "" : $" (no se pudo guardar en {Configuracion.Ruta})") +
                   (otrosDb ? ". Cambiaron los DB: vuelva a conectar." : ". Para que el PLC la use: «Enviar configuración al PLC»."));
        }

        private async void btnEnviarConfig_Click(object? sender, EventArgs e)
        {
            if (!VerificarConexion()) return;
            if (!int.TryParse(txtDelay.Text, out int retardo) || !Configuracion.RetardoValido(retardo))
            {
                MessageBox.Show("Ingrese un retardo válido (número positivo en ms).");
                return;
            }

            var p = config.Planta;
            var respuesta = MessageBox.Show(
                $"Se van a escribir en el PLC {p.Cintas.Count} cintas, {p.Temperaturas.Count} temperaturas, " +
                $"{p.Variadores.Count} variadores y un retardo de {retardo} ms.\n\n¿Enviar la configuración?",
                "Enviar configuración al PLC", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (respuesta != DialogResult.Yes) return;

            btnEnviarConfig.Enabled = false;
            try
            {
                await servicio!.EnviarConfiguracionAsync(p, retardo);
                config.RetardoMs = retardo;
                config.Guardar();
                coherenciaRevisada = false;
                Avisar("Configuración enviada al PLC");
            }
            catch (Exception ex)
            {
                MostrarError("No se pudo enviar la configuración al PLC.", ex);
            }
            finally
            {
                btnEnviarConfig.Enabled = true;
            }
        }

        // ------------------------------------------------------------- Cierre

        private void Form1_FormClosing(object? sender, FormClosingEventArgs e)
        {
            try
            {
                CerrarServicio();
            }
            catch
            {
                // La ventana se cierra igual; no hay a quién avisarle.
            }

            // Sólo se guardan los valores válidos; uno mal escrito no pisa el anterior.
            if (IpValida(txtIP.Text)) config.Ip = txtIP.Text.Trim();
            if (int.TryParse(txtPort.Text, out int puerto) && Configuracion.PuertoValido(puerto)) config.Puerto = puerto;
            if (int.TryParse(txtDelay.Text, out int retardo) && Configuracion.RetardoValido(retardo)) config.RetardoMs = retardo;
            config.Guardar(); // Si falla, la ventana se cierra igual.
        }
    }
}
