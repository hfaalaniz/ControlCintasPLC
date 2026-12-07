using S7.Net;

namespace ControlCintasPLC
{
    public partial class Form1 : Form
    {
        // Mapa de E/S según la tabla de variables del proyecto TIA "ControlCintas" (PLC_1, CPU 1214C).
        //   %I0.0..%I0.5  Start/Stop Cinta 1..3      %I0.6, %I0.7, %I1.0  Sensor Cinta 1..3
        //   %I1.1         Emergencia                  %Q0.0..%Q0.2         Motor Cinta 1..3
        //   DB1.DBX0.0..0.2  Cinta1_On..Cinta3_On
        //   %IW96..%IW102 SM 1231 AI 4xRTD            %QW96..%QW102        SM 1232 AQ4 (4-20 mA)
        //   (%IW64..%IW67 son las 2 entradas analógicas propias de la CPU, no se usan)
        private const int DbCintas = 1;
        private const int ByteEmergencia = 1, BitEmergencia = 1;
        private static readonly (int Byte, int Bit)[] SensorCinta = { (0, 6), (0, 7), (1, 0) };
        private const int DirAnalogicas = 96;

        // El SM 1231 RTD entrega la temperatura como INT en décimas de grado (rango estándar).
        // 32767 indica rebose o rotura de hilo; -32768, valor por debajo del rango.
        private const short RtdRebose = short.MaxValue;
        private const short RtdBajoRango = short.MinValue;

        private static readonly Color ColorActiva = Color.LimeGreen;

        private Plc? plc;
        private bool enMarcha = false; // Estado de marcha/parada
        private readonly Label[] lblEntradas;
        private readonly Configuracion config;

        public Form1()
        {
            InitializeComponent();

            // Valores recordados del uso anterior (o los de siempre, si no hay).
            config = Configuracion.Cargar();
            txtIP.Text = config.Ip;
            txtPort.Text = config.Puerto.ToString();
            txtDelay.Text = config.RetardoMs.ToString();
            CompletarCamposAQ(config.SalidasAnalogicas);

            // Índice = número de bit contando desde %I0.0 (0..7 = I0.x, 8..9 = I1.0..I1.1).
            lblEntradas = new[]
            {
                lblI0_0, lblI0_1, lblI0_2, lblI0_3, lblI0_4,
                lblI0_5, lblI0_6, lblI0_7, lblI1_0, lblI1_1
            };
            btnSensores = new[] { btnSensorCinta1, btnSensorCinta2, btnSensorCinta3 };
            LimpiarIndicadores();
        }

        private readonly Button[] btnSensores;

        /// <summary>Muestra un aviso con la hora en la línea de mensajes, sin interrumpir.</summary>
        private void Avisar(string texto) => lblMensaje.Text = $"{DateTime.Now:HH:mm:ss}  {texto}";

        private static void PintarBoton(Button boton, bool activo)
        {
            if (activo)
            {
                boton.BackColor = ColorActiva;
            }
            else
            {
                boton.BackColor = SystemColors.Control;
                boton.UseVisualStyleBackColor = true;
            }
        }

        /// <summary>Estado neutro: sin conexión no se muestran valores viejos como si fueran reales.</summary>
        private void LimpiarIndicadores()
        {
            Label[] cintas = { lblCinta1, lblCinta2, lblCinta3 };
            for (int i = 0; i < cintas.Length; i++) cintas[i].Text = $"Cinta {i + 1}: --";

            ToolStripStatusLabel[] motores = { stCinta1, stCinta2, stCinta3 };
            for (int i = 0; i < motores.Length; i++) motores[i].Text = $"Motor {i + 1}: --";

            ToolStripStatusLabel[] rtd = { lblAI1, lblAI2, lblAI3, lblAI4 };
            for (int i = 0; i < rtd.Length; i++) rtd[i].Text = $"RTD {i + 1}: --";

            lblEmergencia.Text = "Emergencia: --";
            foreach (Label entrada in lblEntradas) entrada.BackColor = SystemColors.Control;
            foreach (Button sensor in btnSensores) PintarBoton(sensor, false);
        }

        private void Form1_FormClosing(object? sender, FormClosingEventArgs e)
        {
            timerLectura.Stop();
            try
            {
                plc?.Close();
            }
            catch
            {
                // La ventana se cierra igual; no hay a quién avisarle.
            }

            // Sólo se guardan los valores válidos; uno mal escrito no pisa el anterior.
            if (IpValida(txtIP.Text)) config.Ip = txtIP.Text.Trim();
            if (int.TryParse(txtPort.Text, out int puerto) && Configuracion.PuertoValido(puerto)) config.Puerto = puerto;
            if (int.TryParse(txtDelay.Text, out int retardo) && Configuracion.RetardoValido(retardo)) config.RetardoMs = retardo;
            config.SalidasAnalogicas = LeerCamposAQ(); // Los campos ya están acotados a 0..27648.
            config.Guardar(); // Si falla, la ventana se cierra igual.
        }

        private static bool IpValida(string texto) => System.Net.IPAddress.TryParse(texto.Trim(), out _);

        private bool Conectado => plc is { IsConnected: true };

        private bool VerificarConexion()
        {
            if (Conectado) return true;
            MessageBox.Show("Primero conecte el PLC.");
            return false;
        }

        private static void MostrarError(string texto, Exception ex)
        {
            MessageBox.Show($"{texto}\n\nDetalle: {ex.Message}", "Control de cintas",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        private static bool Bit(byte valor, int bit) => ((valor >> bit) & 1) != 0;

        private void btnConectar_Click(object? sender, EventArgs e)
        {
            if (!int.TryParse(txtPort.Text, out int puerto) || !Configuracion.PuertoValido(puerto))
            {
                MessageBox.Show("Ingrese un puerto válido (1 a 65535).");
                return;
            }

            try
            {
                timerLectura.Stop();
                plc?.Close();
                plc = new Plc(CpuType.S71200, txtIP.Text, puerto, 0, 1); // Rack 0, Slot 1
                plc.Open();
                if (plc.IsConnected)
                {
                    timerLectura.Start();

                    // Se recuerda la IP y el puerto que funcionaron.
                    config.Ip = txtIP.Text.Trim();
                    config.Puerto = puerto;
                    bool guardada = config.Guardar();
                    Avisar($"Conectado al PLC en {txtIP.Text}:{puerto}" +
                           (guardada ? "" : $" (no se pudo guardar la configuración en {Configuracion.Ruta})"));
                }
            }
            catch (Exception ex)
            {
                LimpiarIndicadores();
                MostrarError($"No se pudo conectar con el PLC en {txtIP.Text}:{puerto}.", ex);
            }
        }

        private void btnDesconectar_Click(object? sender, EventArgs e)
        {
            timerLectura.Stop();
            LimpiarIndicadores();
            if (plc is null) return;
            try
            {
                plc.Close();
                Avisar("Desconectado del PLC");
            }
            catch (Exception ex)
            {
                MostrarError("No se pudo cerrar la conexión con el PLC.", ex);
            }
        }

        private void timerLectura_Tick(object? sender, EventArgs e)
        {
            if (plc is null) return;
            try
            {
                // Cuatro lecturas de bloque por ciclo.
                byte[] entradas = plc.ReadBytes(DataType.Input, 0, 0, 2);                // IB0..IB1
                byte salidas = plc.ReadBytes(DataType.Output, 0, 0, 1)[0];               // QB0
                byte cintas = plc.ReadBytes(DataType.DataBlock, DbCintas, 0, 1)[0];      // DB1.DBB0
                byte[] rtd = plc.ReadBytes(DataType.Input, 0, DirAnalogicas, 8);         // IW96..IW102

                MostrarCintas(cintas);
                MostrarSalidas(salidas);
                MostrarEntradas(entradas);
                MostrarRtd(rtd);
            }
            catch (Exception ex)
            {
                // Se detiene antes del mensaje para no apilar una ventana por cada disparo.
                timerLectura.Stop();
                LimpiarIndicadores();
                Avisar("Sin conexión con el PLC");
                MostrarError("Se perdió la conexión con el PLC. La lectura se detuvo; vuelva a conectar.", ex);
            }
        }

        private void MostrarCintas(byte cintas)
        {
            Label[] etiquetas = { lblCinta1, lblCinta2, lblCinta3 };
            for (int i = 0; i < etiquetas.Length; i++)
                etiquetas[i].Text = $"Cinta {i + 1}: {(Bit(cintas, i) ? "Encendida" : "Apagada")}";
        }

        private void MostrarSalidas(byte salidas)
        {
            ToolStripStatusLabel[] etiquetas = { stCinta1, stCinta2, stCinta3 };
            for (int i = 0; i < etiquetas.Length; i++)
                etiquetas[i].Text = $"Motor {i + 1}: {(Bit(salidas, i) ? "ON" : "OFF")}";
        }

        private void MostrarEntradas(byte[] entradas)
        {
            for (int i = 0; i < lblEntradas.Length; i++)
            {
                bool activa = Bit(entradas[i / 8], i % 8);
                lblEntradas[i].BackColor = activa ? ColorActiva : SystemColors.Control;
            }
            for (int i = 0; i < btnSensores.Length; i++)
            {
                var (byteSensor, bitSensor) = SensorCinta[i];
                PintarBoton(btnSensores[i], Bit(entradas[byteSensor], bitSensor));
            }
            bool emergencia = Bit(entradas[ByteEmergencia], BitEmergencia);
            lblEmergencia.Text = $"Emergencia: {(emergencia ? "1" : "0")}";
        }

        private void MostrarRtd(byte[] rtd)
        {
            ToolStripStatusLabel[] etiquetas = { lblAI1, lblAI2, lblAI3, lblAI4 };
            for (int i = 0; i < etiquetas.Length; i++)
            {
                short valor = (short)((rtd[2 * i] << 8) | rtd[2 * i + 1]); // S7 es big-endian
                string texto = valor switch
                {
                    RtdRebose => "rotura/rebose",
                    RtdBajoRango => "bajo rango",
                    _ => $"{valor / 10.0:0.0} °C"
                };
                etiquetas[i].Text = $"RTD {i + 1}: {texto}";
            }
        }

        private async void btnMarchaParada_Click(object? sender, EventArgs e)
        {
            if (!VerificarConexion()) return;
            if (!int.TryParse(txtDelay.Text, out int delay) || delay < 0)
            {
                MessageBox.Show("Ingrese un retraso válido (número positivo en ms)");
                return;
            }

            btnMarchaParada.Enabled = false;
            try
            {
                if (!enMarcha)
                {
                    // Limpia los sensores simulados. La emergencia (%I1.1) no se toca.
                    foreach (var (byteSensor, bitSensor) in SensorCinta)
                        plc!.WriteBit(DataType.Input, 0, byteSensor, bitSensor, false);

                    // Arranque: Cinta 3 → Cinta 2 → Cinta 1
                    plc!.WriteBit(DataType.DataBlock, DbCintas, 0, 2, true); // Cinta3_On
                    await Task.Delay(delay);
                    plc.WriteBit(DataType.DataBlock, DbCintas, 0, 1, true);  // Cinta2_On
                    await Task.Delay(delay);
                    plc.WriteBit(DataType.DataBlock, DbCintas, 0, 0, true);  // Cinta1_On
                    enMarcha = true;
                    btnMarchaParada.Text = "Parada";
                    Avisar("Arranque automático completado");
                }
                else
                {
                    // Parada: Cinta 1 → Cinta 2 → Cinta 3
                    plc!.WriteBit(DataType.DataBlock, DbCintas, 0, 0, false); // Cinta1_On
                    await Task.Delay(delay);
                    plc.WriteBit(DataType.DataBlock, DbCintas, 0, 1, false);  // Cinta2_On
                    await Task.Delay(delay);
                    plc.WriteBit(DataType.DataBlock, DbCintas, 0, 2, false);  // Cinta3_On
                    enMarcha = false;
                    btnMarchaParada.Text = "Marcha";
                    Avisar("Parada automática completada");
                }
            }
            catch (Exception ex)
            {
                MostrarError("No se pudo completar la secuencia de marcha/parada.", ex);
            }
            finally
            {
                btnMarchaParada.Enabled = true;
            }
        }

        private void AlternarCinta(int numero)
        {
            if (!VerificarConexion()) return;
            try
            {
                int bit = numero - 1;
                bool actual = Convert.ToBoolean(plc!.Read(DataType.DataBlock, DbCintas, 0, VarType.Bit, 1, (byte)bit));
                plc.WriteBit(DataType.DataBlock, DbCintas, 0, bit, !actual);
                Avisar($"Cinta{numero}_On cambiado a: {!actual}");
            }
            catch (Exception ex)
            {
                MostrarError($"No se pudo cambiar Cinta{numero}_On.", ex);
            }
        }

        private void btnCinta1_Click(object? sender, EventArgs e) => AlternarCinta(1);
        private void btnCinta2_Click(object? sender, EventArgs e) => AlternarCinta(2);
        private void btnCinta3_Click(object? sender, EventArgs e) => AlternarCinta(3);

        private void EscribirEmergencia(bool activa)
        {
            if (!VerificarConexion()) return;
            try
            {
                plc!.WriteBit(DataType.Input, 0, ByteEmergencia, BitEmergencia, activa); // %I1.1
                Avisar(activa ? "Emergencia activada" : "Emergencia desactivada");
            }
            catch (Exception ex)
            {
                MostrarError("No se pudo escribir la emergencia (%I1.1).", ex);
            }
        }

        private void btnEmergencia_Click(object? sender, EventArgs e) => EscribirEmergencia(true);
        private void btnDesactivarEmergencia_Click(object? sender, EventArgs e) => EscribirEmergencia(false);

        private void AlternarSensor(int numero)
        {
            if (!VerificarConexion()) return;
            var (byteSensor, bitSensor) = SensorCinta[numero - 1];
            string direccion = $"%I{byteSensor}.{bitSensor}";
            try
            {
                bool actual = Convert.ToBoolean(plc!.Read(DataType.Input, 0, byteSensor, VarType.Bit, 1, (byte)bitSensor));
                plc.WriteBit(DataType.Input, 0, byteSensor, bitSensor, !actual);
                Avisar($"Sensor Cinta {numero} ({direccion}) cambiado a: {!actual}");
            }
            catch (Exception ex)
            {
                MostrarError($"No se pudo cambiar {direccion}.", ex);
            }
        }

        private void btnSensorCinta1_Click(object? sender, EventArgs e) => AlternarSensor(1);
        private void btnSensorCinta2_Click(object? sender, EventArgs e) => AlternarSensor(2);
        private void btnSensorCinta3_Click(object? sender, EventArgs e) => AlternarSensor(3);

        private void btnAplicarAQ_Click(object? sender, EventArgs e)
        {
            if (!VerificarConexion()) return;
            try
            {
                // %QW96..%QW102 en una sola escritura (0..27648 = 4..20 mA).
                int[] valores = LeerCamposAQ();
                byte[] datos = new byte[valores.Length * 2];
                for (int i = 0; i < valores.Length; i++)
                {
                    ushort valor = (ushort)valores[i];
                    datos[2 * i] = (byte)(valor >> 8);
                    datos[2 * i + 1] = (byte)(valor & 0xFF);
                }
                plc!.WriteBytes(DataType.Output, 0, DirAnalogicas, datos);

                // Se recuerdan los valores que se aplicaron.
                config.SalidasAnalogicas = valores;
                bool guardada = config.Guardar();
                Avisar("Salidas analógicas aplicadas" +
                       (guardada ? "" : $" (no se pudo guardar la configuración en {Configuracion.Ruta})"));
            }
            catch (Exception ex)
            {
                MostrarError("No se pudieron aplicar las salidas analógicas.", ex);
            }
        }

        private NumericUpDown[] CamposAQ => new[] { numericUpDownAQ1, numericUpDownAQ2, numericUpDownAQ3, numericUpDownAQ4 };

        private int[] LeerCamposAQ() => CamposAQ.Select(campo => (int)campo.Value).ToArray();

        /// <summary>Sólo completa los campos: no escribe en el PLC.</summary>
        private void CompletarCamposAQ(int[] valores)
        {
            NumericUpDown[] campos = CamposAQ;
            for (int i = 0; i < campos.Length && i < valores.Length; i++)
                campos[i].Value = Math.Clamp(valores[i], (int)campos[i].Minimum, (int)campos[i].Maximum);
        }
    }
}
