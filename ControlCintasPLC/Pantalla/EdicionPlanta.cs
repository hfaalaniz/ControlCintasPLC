using System.Globalization;
using ControlCintasPLC.Planta;

namespace ControlCintasPLC.Pantalla
{
    /// <summary>
    /// Arma la configuración de la planta desde las filas del diálogo «Configuración de planta»
    /// y la valida. A diferencia de la carga del config.json, aquí no se corrige nada solo:
    /// se le dice al usuario qué está mal y en qué fila.
    /// Las celdas llegan como las da la grilla: texto, bool o null.
    /// </summary>
    public static class EdicionPlanta
    {
        // Columnas de cada grilla (la 0 es el número de fila, que no se edita).
        public const int ColNombre = 1;
        public const int CintaHabilitada = 2, CintaAtasco = 3;
        public const int TempHabilitado = 2, TempAviso = 3, TempDisparo = 4, TempCinta = 5;
        public const int VfdConsigna = 2, VfdFrecMax = 3, VfdRampa = 4;

        public sealed record Resultado(ConfigPlanta? Planta, IReadOnlyList<string> Errores)
        {
            public bool Valido => Errores.Count == 0;
        }

        /// <summary>Filas para llenar las grillas desde una configuración.</summary>
        public static List<object[]> FilasCintas(ConfigPlanta p, CultureInfo cultura) =>
            p.Cintas.Select((c, i) => new object[] { i + 1, c.Nombre, c.Habilitada, c.TiempoAtascoS.ToString(cultura) }).ToList();

        public static List<object[]> FilasTemperaturas(ConfigPlanta p, CultureInfo cultura) =>
            p.Temperaturas.Select((t, i) => new object[]
            {
                i + 1, t.Nombre, t.Habilitado, t.LimiteAviso.ToString(cultura), t.LimiteDisparo.ToString(cultura),
                t.CintaAsociada.ToString(cultura)
            }).ToList();

        public static List<object[]> FilasVariadores(ConfigPlanta p, CultureInfo cultura) =>
            p.Variadores.Select((v, i) => new object[]
            {
                i + 1, v.Nombre, v.SetpointHz.ToString(cultura), v.FrecMaxHz.ToString(cultura), v.RampaS.ToString(cultura)
            }).ToList();

        public static Resultado Armar(int dbGeneral, int dbCintas, int dbTemperaturas, int dbVariadores,
            IReadOnlyList<object?[]> cintas, IReadOnlyList<object?[]> temperaturas, IReadOnlyList<object?[]> variadores,
            CultureInfo cultura)
        {
            var e = new List<string>();
            var p = new ConfigPlanta
            {
                Db = new NumerosDb { General = dbGeneral, Cintas = dbCintas, Temperaturas = dbTemperaturas, Variadores = dbVariadores }
            };

            int[] dbs = { dbGeneral, dbCintas, dbTemperaturas, dbVariadores };
            if (dbs.Any(d => !NumerosDb.Valido(d))) e.Add("Los números de DB van de 1 a 65535.");
            else if (dbs.Distinct().Count() != dbs.Length) e.Add("Los cuatro DB tienen que ser distintos.");

            if (cintas.Count < 1 || cintas.Count > MapaDb.MaxElementos)
                e.Add($"Tiene que haber entre 1 y {MapaDb.MaxElementos} cintas.");
            if (temperaturas.Count > MapaDb.MaxElementos)
                e.Add($"Puede haber hasta {MapaDb.MaxElementos} temperaturas.");
            if (variadores.Count > MapaDb.MaxElementos)
                e.Add($"Puede haber hasta {MapaDb.MaxElementos} variadores.");

            for (int i = 0; i < cintas.Count; i++)
            {
                string donde = $"Cintas, fila {i + 1}";
                var f = cintas[i];
                var c = new ConfigCinta { Nombre = Nombre(f, donde, e), Habilitada = Casilla(f, CintaHabilitada) };
                if (Entero(f, CintaAtasco, cultura) is int atasco && atasco is >= 0 and <= short.MaxValue) c.TiempoAtascoS = atasco;
                else e.Add($"{donde}: el tiempo de atasco tiene que ser un número entero de 0 a {short.MaxValue} segundos (0 = sin control).");
                p.Cintas.Add(c);
            }

            for (int i = 0; i < temperaturas.Count; i++)
            {
                string donde = $"Temperaturas, fila {i + 1}";
                var f = temperaturas[i];
                var t = new ConfigTemperatura { Nombre = Nombre(f, donde, e), Habilitado = Casilla(f, TempHabilitado) };
                float? aviso = Real(f, TempAviso, cultura), disparo = Real(f, TempDisparo, cultura);
                if (aviso is null) e.Add($"{donde}: el aviso tiene que ser un número (°C).");
                if (disparo is null) e.Add($"{donde}: el disparo tiene que ser un número (°C).");
                if (aviso is float a && disparo is float d)
                {
                    if (a >= d) e.Add($"{donde}: el aviso tiene que ser menor que el disparo.");
                    t.LimiteAviso = a;
                    t.LimiteDisparo = d;
                }
                if (Entero(f, TempCinta, cultura) is int cinta && cinta >= 0 && cinta <= cintas.Count) t.CintaAsociada = cinta;
                else e.Add($"{donde}: la cinta asociada tiene que ser un número de 0 (ninguna) a {cintas.Count}.");
                p.Temperaturas.Add(t);
            }

            for (int i = 0; i < variadores.Count; i++)
            {
                string donde = $"Variadores, fila {i + 1}";
                var f = variadores[i];
                var v = new ConfigVariador { Nombre = Nombre(f, donde, e) };
                float? consigna = Real(f, VfdConsigna, cultura), frecMax = Real(f, VfdFrecMax, cultura), rampa = Real(f, VfdRampa, cultura);
                if (frecMax is float fm && fm > 0) v.FrecMaxHz = fm;
                else e.Add($"{donde}: la frecuencia máxima tiene que ser un número mayor que 0 Hz.");
                if (consigna is float sp && sp >= 0 && (frecMax is not float fm2 || fm2 <= 0 || sp <= fm2)) v.SetpointHz = sp;
                else e.Add($"{donde}: la consigna tiene que ser un número entre 0 Hz y la frecuencia máxima.");
                if (rampa is float r && r > 0) v.RampaS = r;
                else e.Add($"{donde}: la rampa tiene que ser un número mayor que 0 segundos.");
                p.Variadores.Add(v);
            }

            return e.Count == 0 ? new Resultado(p, e) : new Resultado(null, e);
        }

        private static object? Celda(object?[] fila, int col) => col < fila.Length ? fila[col] : null;

        private static string Nombre(object?[] fila, string donde, List<string> e)
        {
            string nombre = Convert.ToString(Celda(fila, ColNombre), CultureInfo.InvariantCulture)?.Trim() ?? "";
            if (nombre.Length == 0) e.Add($"{donde}: falta el nombre.");
            return nombre;
        }

        private static bool Casilla(object?[] fila, int col) => Celda(fila, col) is true;

        private static int? Entero(object?[] fila, int col, CultureInfo cultura) =>
            int.TryParse(Convert.ToString(Celda(fila, col), cultura)?.Trim(), NumberStyles.Integer, cultura, out int v) ? v : null;

        private static float? Real(object?[] fila, int col, CultureInfo cultura) =>
            float.TryParse(Convert.ToString(Celda(fila, col), cultura)?.Trim(), NumberStyles.Float, cultura, out float v) && float.IsFinite(v)
                ? v : null;
    }
}
