using System.Globalization;
using ControlCintasPLC.Planta;

namespace ControlCintasPLC.Pantalla
{
    /// <summary>Qué tan bien está algo; la pantalla lo pinta con un color.</summary>
    public enum Tono { Neutro, Bien, Aviso, Falla, Inactivo }

    /// <summary>Un texto para mostrar y su tono.</summary>
    public readonly record struct Indicacion(string Texto, Tono Tono);

    /// <summary>
    /// Textos y tonos de lo que se lee del PLC, sin nada de pantalla (se prueba aparte).
    /// </summary>
    public static class Presentacion
    {
        public const string SinDato = "--";

        // ------------------------------------------------------------ Cinta

        /// <summary>El fallo manda sobre todo; después la marcha y la espera de permiso.</summary>
        public static Indicacion Cinta(EstadoCinta e)
        {
            if (e.Fault)
            {
                if (e.Termico) return new("Fallo: térmico", Tono.Falla);
                if (e.Atasco) return new("Fallo: atasco", Tono.Falla);
                return new("Fallo: temperatura o variador", Tono.Falla);
            }
            if (e.Running) return new("En marcha", Tono.Bien);
            if (e.CmdOn && !e.Permiso) return new("Esperando a la cinta siguiente", Tono.Aviso);
            return new("Parada", Tono.Neutro);
        }

        public static string Piezas(EstadoCinta e) => $"Piezas: {e.Contador.ToString(CultureInfo.CurrentCulture)}";

        // ------------------------------------------------------ Temperatura

        public static Indicacion Temperatura(EstadoTemperatura e)
        {
            if (!e.Habilitado) return new("Fuera de uso", Tono.Inactivo);
            if (e.RoturaSensor) return new("Rotura del sensor", Tono.Falla);
            if (e.Disparo) return new("Disparo", Tono.Falla);
            if (e.Aviso) return new("Aviso", Tono.Aviso);
            return new("Normal", Tono.Bien);
        }

        public static string Grados(EstadoTemperatura e) =>
            e.Habilitado && !e.RoturaSensor ? $"{e.Valor.ToString("0.0", CultureInfo.CurrentCulture)} °C" : SinDato;

        /// <summary>Porcentaje de la barra: la escala llega a un 25 % por encima del disparo.</summary>
        public static int Barra(EstadoTemperatura e)
        {
            if (!e.Habilitado || e.RoturaSensor) return 0;
            float tope = Math.Max(e.LimiteDisparo * 1.25f, 1f);
            return (int)Math.Clamp(MathF.Round(e.Valor / tope * 100f), 0f, 100f);
        }

        public static string Limites(EstadoTemperatura e)
        {
            var c = CultureInfo.CurrentCulture;
            string cinta = e.CintaAsociada == 0 ? "no detiene ninguna cinta" : $"detiene la cinta {e.CintaAsociada}";
            return $"Aviso {e.LimiteAviso.ToString("0.#", c)} °C · Disparo {e.LimiteDisparo.ToString("0.#", c)} °C · {cinta}";
        }

        /// <summary>°C a décimas para el valor simulado; fuera de rango, null.</summary>
        public static short? DecimasDeGrado(decimal grados)
        {
            decimal decimas = Math.Round(grados * 10m, MidpointRounding.AwayFromZero);
            return decimas is >= short.MinValue and <= short.MaxValue ? (short)decimas : null;
        }

        /// <summary>Valor crudo que el módulo RTD da con el hilo cortado.</summary>
        public const short RawRotura = short.MaxValue;

        // --------------------------------------------------------- Variador

        public static Indicacion Variador(EstadoVariador e)
        {
            if (e.CintaAsociada == 0) return new("Sin cablear", Tono.Inactivo);
            if (e.Fault) return new("Fallo", Tono.Falla);
            if (e.Running) return new("En marcha", Tono.Bien);
            return new("Parado", Tono.Neutro);
        }

        public static string Cinta(EstadoVariador e) =>
            e.CintaAsociada == 0 ? "Sin cablear en el PLC" : $"Marcha con la cinta {e.CintaAsociada}";

        /// <summary>No hay realimentación: siempre se aclara que es una estimación.</summary>
        public static string Hz(EstadoVariador e) => $"{e.ActualHz.ToString("0.0", CultureInfo.CurrentCulture)} Hz (estimado)";

        public static string Sentido(bool inverso) => inverso ? "Inverso" : "Adelante";

        public static string SentidoAplicado(EstadoVariador e) => $"Gira: {Sentido(e.SentidoInverso)}";

        /// <summary>Si el pedido todavía no se aplicó, por qué.</summary>
        public static Indicacion AvisoSentido(EstadoVariador e) =>
            e.CmdReverse == e.SentidoInverso
                ? new("", Tono.Neutro)
                : new($"Pedido: {Sentido(e.CmdReverse)}. Se aplica con el variador parado.", Tono.Aviso);

        /// <summary>Texto del botón que pide el sentido contrario al pedido actual.</summary>
        public static string BotonSentido(EstadoVariador e) => $"Pedir {Sentido(!e.CmdReverse).ToLowerInvariant()}";

        // ----------------------------------------------------------- General

        public static Indicacion Emergencia(EstadoGeneral g) =>
            g.Emergencia ? new("EMERGENCIA", Tono.Falla) : new("Sin emergencia", Tono.Bien);

        public static Indicacion Secuencia(EstadoGeneral g)
        {
            if (g.PasoSecuencia > 0) return new($"Secuencia: cinta {g.PasoSecuencia}", Tono.Aviso);
            return g.SecuenciaActiva ? new("Línea en marcha", Tono.Bien) : new("Línea parada", Tono.Neutro);
        }

        public static Indicacion Simulacion(EstadoGeneral g) =>
            g.SimulacionActiva ? new("Simulación", Tono.Aviso) : new("Entradas reales", Tono.Neutro);

        // ---------------------------------------------------------- Coherencia

        private static bool Distinto(float a, float b) => MathF.Abs(a - b) > 0.001f;

        /// <summary>
        /// Lo que no coincide entre el PLC y la configuración de la app. Sólo avisa:
        /// la corrección es mandar la configuración con el botón.
        /// </summary>
        public static List<string> Diferencias(FotoPlanta f, ConfigPlanta c)
        {
            var avisos = new List<string>();
            if (f.General.NumCintas != c.Cintas.Count)
                avisos.Add($"El PLC tiene {f.General.NumCintas} cintas en uso y la configuración {c.Cintas.Count}.");

            var distintos = new List<string>();
            for (int i = 0; i < Math.Min(f.Cintas.Count, c.Cintas.Count); i++)
            {
                var (e, k) = (f.Cintas[i], c.Cintas[i]);
                if (e.Habilitada != k.Habilitada || e.TiempoAtascoS != k.TiempoAtascoS) distintos.Add(k.Nombre);
            }
            for (int i = 0; i < Math.Min(f.Temperaturas.Count, c.Temperaturas.Count); i++)
            {
                var (e, k) = (f.Temperaturas[i], c.Temperaturas[i]);
                if (e.Habilitado != k.Habilitado || e.CintaAsociada != k.CintaAsociada ||
                    Distinto(e.LimiteAviso, k.LimiteAviso) || Distinto(e.LimiteDisparo, k.LimiteDisparo))
                    distintos.Add(k.Nombre);
            }
            for (int i = 0; i < Math.Min(f.Variadores.Count, c.Variadores.Count); i++)
            {
                var (e, k) = (f.Variadores[i], c.Variadores[i]);
                if (Distinto(e.SetpointHz, k.SetpointHz) || Distinto(e.FrecMaxHz, k.FrecMaxHz) || Distinto(e.RampaS, k.RampaS))
                    distintos.Add(k.Nombre);
            }
            if (distintos.Count > 0)
                avisos.Add($"Valores distintos en el PLC: {string.Join(", ", distintos)}.");
            if (avisos.Count > 0)
                avisos.Add("Para igualarlos: «Enviar configuración al PLC».");

            var sinCablear = f.Variadores.Select((v, i) => (v, i))
                .Where(x => x.v.CintaAsociada == 0 && x.i < c.Variadores.Count)
                .Select(x => c.Variadores[x.i].Nombre).ToList();
            if (sinCablear.Count > 0)
                avisos.Add($"Sin cablear en el PLC: {string.Join(", ", sinCablear)}.");

            return avisos;
        }
    }
}
