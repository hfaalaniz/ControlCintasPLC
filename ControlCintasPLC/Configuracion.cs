using System.Text.Json;
using System.Text.Json.Serialization;
using ControlCintasPLC.Planta;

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

        /// <summary>Cintas, temperaturas y variadores del programa SCL (DB10..DB13).</summary>
        public ConfigPlanta Planta { get; set; } = ConfigPlanta.PorDefecto();

        /// <summary>Lo que se corrigió al cargar, para avisarle al usuario. No se guarda.</summary>
        [JsonIgnore]
        public IReadOnlyList<string> Correcciones { get; private set; } = Array.Empty<string>();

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
        public static Configuracion Cargar() => Cargar(Ruta);

        /// <summary>Igual que <see cref="Cargar()"/>, desde otro archivo (lo usan las pruebas).</summary>
        public static Configuracion Cargar(string ruta)
        {
            var porDefecto = new Configuracion();
            try
            {
                if (!File.Exists(ruta)) return porDefecto;
                var leida = JsonSerializer.Deserialize<Configuracion>(File.ReadAllText(ruta));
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

                // Un config.json anterior a la planta escalable no trae esta parte.
                leida.Planta ??= ConfigPlanta.PorDefecto();
                leida.Correcciones = leida.Planta.Normalizar();
                return leida;
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or JsonException)
            {
                return porDefecto;
            }
        }

        /// <summary>Escribe la configuración. Devuelve false si no se pudo.</summary>
        public bool Guardar() => Guardar(Ruta);

        /// <summary>Igual que <see cref="Guardar()"/>, en otro archivo (lo usan las pruebas).</summary>
        public bool Guardar(string ruta)
        {
            try
            {
                Directory.CreateDirectory(Path.GetDirectoryName(Path.GetFullPath(ruta))!);
                File.WriteAllText(ruta, JsonSerializer.Serialize(this, Opciones));
                return true;
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
            {
                return false;
            }
        }
    }
}
