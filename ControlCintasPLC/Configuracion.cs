using System.Text.Json;

namespace ControlCintasPLC
{
    /// <summary>
    /// Valores que la app recuerda entre usos. Se guardan en
    /// %APPDATA%\ControlCintasPLC\config.json.
    /// </summary>
    public sealed class Configuracion
    {
        public const string IpPorDefecto = "192.168.1.11";
        public const int PuertoPorDefecto = 102;
        public const int RetardoPorDefecto = 1000;
        public const int CantidadAQ = 4;
        public const int MaximoAQ = 27648; // 20 mA en el SM 1232

        public string Ip { get; set; } = IpPorDefecto;
        public int Puerto { get; set; } = PuertoPorDefecto;
        public int RetardoMs { get; set; } = RetardoPorDefecto;

        /// <summary>Últimos valores de %QW96..%QW102. Sólo completan los campos; nunca se escriben solos en el PLC.</summary>
        public int[] SalidasAnalogicas { get; set; } = new int[CantidadAQ];

        private static readonly JsonSerializerOptions Opciones = new() { WriteIndented = true };

        public static string Carpeta { get; } =
            Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "ControlCintasPLC");

        public static string Ruta { get; } = Path.Combine(Carpeta, "config.json");

        public static bool PuertoValido(int puerto) => puerto is > 0 and <= 65535;
        public static bool RetardoValido(int retardoMs) => retardoMs >= 0;
        public static bool AQValida(int valor) => valor is >= 0 and <= MaximoAQ;

        /// <summary>
        /// Lee la configuración guardada. Si el archivo no existe, no se puede leer
        /// o trae valores inválidos, se usan los valores por defecto (campo por campo).
        /// </summary>
        public static Configuracion Cargar()
        {
            var porDefecto = new Configuracion();
            try
            {
                if (!File.Exists(Ruta)) return porDefecto;
                var leida = JsonSerializer.Deserialize<Configuracion>(File.ReadAllText(Ruta));
                if (leida is null) return porDefecto;

                if (string.IsNullOrWhiteSpace(leida.Ip)) leida.Ip = IpPorDefecto;
                if (!PuertoValido(leida.Puerto)) leida.Puerto = PuertoPorDefecto;
                if (!RetardoValido(leida.RetardoMs)) leida.RetardoMs = RetardoPorDefecto;
                if (leida.SalidasAnalogicas is not { Length: CantidadAQ })
                {
                    leida.SalidasAnalogicas = new int[CantidadAQ];
                }
                else
                {
                    for (int i = 0; i < CantidadAQ; i++)
                        if (!AQValida(leida.SalidasAnalogicas[i])) leida.SalidasAnalogicas[i] = 0;
                }
                return leida;
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or JsonException)
            {
                return porDefecto;
            }
        }

        /// <summary>Escribe la configuración. Devuelve false si no se pudo.</summary>
        public bool Guardar()
        {
            try
            {
                Directory.CreateDirectory(Carpeta);
                File.WriteAllText(Ruta, JsonSerializer.Serialize(this, Opciones));
                return true;
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
            {
                return false;
            }
        }
    }
}
