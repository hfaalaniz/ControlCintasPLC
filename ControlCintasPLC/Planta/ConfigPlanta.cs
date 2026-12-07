namespace ControlCintasPLC.Planta
{
    /// <summary>Números de los DB de intercambio (los asignados en TIA).</summary>
    public sealed class NumerosDb
    {
        public const int GeneralPorDefecto = 10, CintasPorDefecto = 11, TemperaturasPorDefecto = 12, VariadoresPorDefecto = 13;

        public int General { get; set; } = GeneralPorDefecto;
        public int Cintas { get; set; } = CintasPorDefecto;
        public int Temperaturas { get; set; } = TemperaturasPorDefecto;
        public int Variadores { get; set; } = VariadoresPorDefecto;

        public static bool Valido(int numero) => numero is >= 1 and <= 65535;
    }

    public sealed class ConfigCinta
    {
        public const int TiempoAtascoPorDefecto = 10;

        public string Nombre { get; set; } = "";
        public bool Habilitada { get; set; } = true;
        /// <summary>Segundos con el sensor ocupado para dar atasco; 0 = sin control.</summary>
        public int TiempoAtascoS { get; set; } = TiempoAtascoPorDefecto;
    }

    public sealed class ConfigTemperatura
    {
        public const float AvisoPorDefecto = 70f, DisparoPorDefecto = 85f;

        public string Nombre { get; set; } = "";
        public bool Habilitado { get; set; } = true;
        public float LimiteAviso { get; set; } = AvisoPorDefecto;
        public float LimiteDisparo { get; set; } = DisparoPorDefecto;
        /// <summary>Cinta que se detiene con el disparo: 0 = ninguna, 1..N.</summary>
        public int CintaAsociada { get; set; }
    }

    /// <summary>
    /// Parámetros de un variador. A qué cinta está atado no se configura aquí:
    /// lo fija el cableado en el PLC (FC_Entradas) y la app sólo lo lee.
    /// </summary>
    public sealed class ConfigVariador
    {
        public const float FrecMaxPorDefecto = 50f, ConsignaPorDefecto = 50f, RampaPorDefecto = 5f;

        public string Nombre { get; set; } = "";
        public float SetpointHz { get; set; } = ConsignaPorDefecto;
        /// <summary>Frecuencia que corresponde a 20 mA.</summary>
        public float FrecMaxHz { get; set; } = FrecMaxPorDefecto;
        /// <summary>Segundos de 0 a FrecMax; tiene que ser igual a la rampa del variador.</summary>
        public float RampaS { get; set; } = RampaPorDefecto;
    }

    /// <summary>Cintas, sensores de temperatura y variadores de la planta.</summary>
    public sealed class ConfigPlanta
    {
        public const int CantidadInicial = 3;

        public NumerosDb Db { get; set; } = new();
        public List<ConfigCinta> Cintas { get; set; } = new();
        public List<ConfigTemperatura> Temperaturas { get; set; } = new();
        public List<ConfigVariador> Variadores { get; set; } = new();

        /// <summary>3 cintas, 3 temperaturas y 3 variadores, con los valores iniciales de los DB del PLC.</summary>
        public static ConfigPlanta PorDefecto() => new()
        {
            Cintas = Enumerable.Range(1, CantidadInicial)
                .Select(i => new ConfigCinta { Nombre = NombreCinta(i) }).ToList(),
            Temperaturas = Enumerable.Range(1, CantidadInicial)
                .Select(i => new ConfigTemperatura { Nombre = NombreTemperatura(i), CintaAsociada = i }).ToList(),
            Variadores = Enumerable.Range(1, CantidadInicial)
                .Select(i => new ConfigVariador { Nombre = NombreVariador(i) }).ToList()
        };

        public static string NombreCinta(int n) => $"Cinta {n}";
        public static string NombreTemperatura(int n) => $"Temperatura {n}";
        public static string NombreVariador(int n) => $"Variador {n}";

        /// <summary>
        /// Corrige, campo por campo, lo que no se puede mandar al PLC. Lo válido no se toca.
        /// Devuelve una línea por corrección, para avisarle al usuario.
        /// </summary>
        public List<string> Normalizar()
        {
            var c = new List<string>();

            Db ??= new NumerosDb();
            if (!NumerosDb.Valido(Db.General)) { c.Add($"DB general {Db.General} inválido: se usa {NumerosDb.GeneralPorDefecto}"); Db.General = NumerosDb.GeneralPorDefecto; }
            if (!NumerosDb.Valido(Db.Cintas)) { c.Add($"DB de cintas {Db.Cintas} inválido: se usa {NumerosDb.CintasPorDefecto}"); Db.Cintas = NumerosDb.CintasPorDefecto; }
            if (!NumerosDb.Valido(Db.Temperaturas)) { c.Add($"DB de temperaturas {Db.Temperaturas} inválido: se usa {NumerosDb.TemperaturasPorDefecto}"); Db.Temperaturas = NumerosDb.TemperaturasPorDefecto; }
            if (!NumerosDb.Valido(Db.Variadores)) { c.Add($"DB de variadores {Db.Variadores} inválido: se usa {NumerosDb.VariadoresPorDefecto}"); Db.Variadores = NumerosDb.VariadoresPorDefecto; }

            var porDefecto = PorDefecto();
            if (Cintas is null || Cintas.Count == 0)
            {
                c.Add($"No había cintas: se usan {CantidadInicial}");
                Cintas = porDefecto.Cintas;
            }
            Temperaturas ??= new List<ConfigTemperatura>();
            Variadores ??= new List<ConfigVariador>();
            Cintas = Recortar(Cintas, "cintas", c);
            Temperaturas = Recortar(Temperaturas, "temperaturas", c);
            Variadores = Recortar(Variadores, "variadores", c);

            for (int i = 0; i < Cintas.Count; i++)
            {
                int n = i + 1;
                var cinta = Cintas[i] ??= new ConfigCinta();
                if (string.IsNullOrWhiteSpace(cinta.Nombre)) cinta.Nombre = NombreCinta(n);
                if (cinta.TiempoAtascoS is < 0 or > short.MaxValue)
                {
                    c.Add($"{cinta.Nombre}: tiempo de atasco {cinta.TiempoAtascoS} s inválido, se usa {ConfigCinta.TiempoAtascoPorDefecto} s");
                    cinta.TiempoAtascoS = ConfigCinta.TiempoAtascoPorDefecto;
                }
            }

            for (int i = 0; i < Temperaturas.Count; i++)
            {
                int n = i + 1;
                var t = Temperaturas[i] ??= new ConfigTemperatura();
                if (string.IsNullOrWhiteSpace(t.Nombre)) t.Nombre = NombreTemperatura(n);
                if (!float.IsFinite(t.LimiteAviso) || !float.IsFinite(t.LimiteDisparo) || t.LimiteAviso >= t.LimiteDisparo)
                {
                    c.Add($"{t.Nombre}: límites {t.LimiteAviso} / {t.LimiteDisparo} °C inválidos (el aviso tiene que ser menor que el disparo), " +
                          $"se usan {ConfigTemperatura.AvisoPorDefecto} / {ConfigTemperatura.DisparoPorDefecto} °C");
                    t.LimiteAviso = ConfigTemperatura.AvisoPorDefecto;
                    t.LimiteDisparo = ConfigTemperatura.DisparoPorDefecto;
                }
                if (t.CintaAsociada < 0 || t.CintaAsociada > Cintas.Count)
                {
                    c.Add($"{t.Nombre}: la cinta asociada {t.CintaAsociada} no existe, queda sin cinta");
                    t.CintaAsociada = 0;
                }
            }

            for (int i = 0; i < Variadores.Count; i++)
            {
                int n = i + 1;
                var v = Variadores[i] ??= new ConfigVariador();
                if (string.IsNullOrWhiteSpace(v.Nombre)) v.Nombre = NombreVariador(n);
                if (!float.IsFinite(v.FrecMaxHz) || v.FrecMaxHz <= 0)
                {
                    c.Add($"{v.Nombre}: frecuencia máxima {v.FrecMaxHz} Hz inválida, se usa {ConfigVariador.FrecMaxPorDefecto} Hz");
                    v.FrecMaxHz = ConfigVariador.FrecMaxPorDefecto;
                }
                if (!float.IsFinite(v.SetpointHz) || v.SetpointHz < 0 || v.SetpointHz > v.FrecMaxHz)
                {
                    float nueva = float.IsFinite(v.SetpointHz) ? Math.Clamp(v.SetpointHz, 0f, v.FrecMaxHz) : 0f;
                    c.Add($"{v.Nombre}: consigna {v.SetpointHz} Hz fuera de 0..{v.FrecMaxHz} Hz, se usa {nueva} Hz");
                    v.SetpointHz = nueva;
                }
                if (!float.IsFinite(v.RampaS) || v.RampaS <= 0)
                {
                    c.Add($"{v.Nombre}: rampa {v.RampaS} s inválida, se usa {ConfigVariador.RampaPorDefecto} s");
                    v.RampaS = ConfigVariador.RampaPorDefecto;
                }
            }

            return c;
        }

        private static List<T> Recortar<T>(List<T> lista, string que, List<string> c)
        {
            if (lista.Count <= MapaDb.MaxElementos) return lista;
            c.Add($"Hay {lista.Count} {que}; el PLC admite {MapaDb.MaxElementos}: se usan las primeras {MapaDb.MaxElementos}");
            return lista.Take(MapaDb.MaxElementos).ToList();
        }
    }
}
