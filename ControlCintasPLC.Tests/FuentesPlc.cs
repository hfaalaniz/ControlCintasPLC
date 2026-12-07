using System.Text.RegularExpressions;

namespace ControlCintasPLC.Tests
{
    /// <summary>Dirección de un campo dentro de una estructura del PLC. Bit = -1 si no es Bool.</summary>
    public readonly record struct DirCampo(int Byte, int Bit, string Tipo);

    /// <summary>Estructura leída de una fuente del PLC, con sus offsets calculados.</summary>
    public sealed record EstructuraPlc(IReadOnlyDictionary<string, DirCampo> Campos, int Tamano);

    /// <summary>
    /// Lee las fuentes externas de PLC/ (las mismas que se importan en TIA) y calcula
    /// los offsets con las reglas del S7 para bloques NO optimizados, sin usar nada de
    /// la app: los Bool seguidos comparten byte (8 por byte), los tipos de 1 byte van
    /// al byte siguiente libre, los de 2 y 4 bytes empiezan en byte par, y el tamaño
    /// total se redondea a par.
    /// </summary>
    public static class FuentesPlc
    {
        public static string Carpeta { get; } = Path.Combine(AppContext.BaseDirectory, "PLC");

        public static string Leer(string archivo) => File.ReadAllText(Path.Combine(Carpeta, archivo));

        /// <summary>Un TYPE "nombre" ... STRUCT ... END_STRUCT de 01_UDTs.udt.</summary>
        public static EstructuraPlc Udt(string nombre)
        {
            string texto = Leer("01_UDTs.udt");
            var m = Regex.Match(texto, $"TYPE \"{Regex.Escape(nombre)}\".*?STRUCT(.*?)END_STRUCT", RegexOptions.Singleline);
            if (!m.Success) throw new InvalidDataException($"No está el tipo {nombre} en 01_UDTs.udt");
            return Calcular(m.Groups[1].Value);
        }

        /// <summary>El VAR ... END_VAR de un DATA_BLOCK de 02_DBs.db.</summary>
        public static EstructuraPlc Db(string nombre)
        {
            string texto = Leer("02_DBs.db");
            var m = Regex.Match(texto, $"DATA_BLOCK \"{Regex.Escape(nombre)}\".*?VAR(.*?)END_VAR", RegexOptions.Singleline);
            if (!m.Success) throw new InvalidDataException($"No está el bloque {nombre} en 02_DBs.db");
            return Calcular(m.Groups[1].Value);
        }

        /// <summary>Largo de cada Array[1..N] of "UDT_x" de 02_DBs.db, por nombre de tipo.</summary>
        public static Dictionary<string, int> LargosDeArrays()
        {
            var r = new Dictionary<string, int>();
            foreach (Match m in Regex.Matches(Leer("02_DBs.db"), "Array\\[1\\.\\.(\\d+)\\] of \"(\\w+)\""))
                r[m.Groups[2].Value] = int.Parse(m.Groups[1].Value);
            return r;
        }

        /// <summary>Valores iniciales (líneas «x := y;» entre BEGIN y END_DATA_BLOCK) de un DB.</summary>
        public static Dictionary<string, string> ValoresIniciales(string nombre)
        {
            string texto = Leer("02_DBs.db");
            var m = Regex.Match(texto, $"DATA_BLOCK \"{Regex.Escape(nombre)}\".*?BEGIN(.*?)END_DATA_BLOCK", RegexOptions.Singleline);
            if (!m.Success) throw new InvalidDataException($"No está el bloque {nombre} en 02_DBs.db");
            var r = new Dictionary<string, string>();
            foreach (Match a in Regex.Matches(m.Groups[1].Value, @"^\s*([\w\[\]\.]+)\s*:=\s*([^;]+);", RegexOptions.Multiline))
                r[a.Groups[1].Value] = a.Groups[2].Value.Trim();
            return r;
        }

        private static EstructuraPlc Calcular(string cuerpo)
        {
            var campos = new Dictionary<string, DirCampo>();
            int libre = 0;          // primer byte libre
            int byteBool = -1;      // byte de los Bool en curso (-1 = ninguno abierto)
            int bit = 0;

            foreach (string linea in cuerpo.Split('\n'))
            {
                string sinComentario = linea.Split("//")[0];
                var m = Regex.Match(sinComentario, @"^\s*(\w+)\s*:\s*(\w+)\s*;");
                if (!m.Success) continue;
                string nombre = m.Groups[1].Value, tipo = m.Groups[2].Value;

                if (tipo == "Bool")
                {
                    if (byteBool < 0 || bit == 8)
                    {
                        byteBool = libre;
                        libre++;
                        bit = 0;
                    }
                    campos.Add(nombre, new DirCampo(byteBool, bit, tipo));
                    bit++;
                    continue;
                }

                byteBool = -1;
                int tamano = tipo switch
                {
                    "USInt" or "SInt" or "Byte" or "Char" => 1,
                    "Int" or "UInt" or "Word" => 2,
                    "DInt" or "UDInt" or "DWord" or "Real" or "Time" => 4,
                    _ => throw new InvalidDataException($"Tipo {tipo} no contemplado en la prueba ({nombre})")
                };
                if (tamano > 1 && libre % 2 != 0) libre++;
                campos.Add(nombre, new DirCampo(libre, -1, tipo));
                libre += tamano;
            }

            if (libre % 2 != 0) libre++;
            return new EstructuraPlc(campos, libre);
        }
    }
}
