using System.Buffers.Binary;

namespace ControlCintasPLC.Planta
{
    /// <summary>Dirección de un bit dentro de un elemento: byte relativo y número de bit.</summary>
    public readonly record struct DirBit(int Byte, int Bit);

    /// <summary>
    /// Mapa de los DB de intercambio con el programa SCL (PLC/01_UDTs.udt y PLC/02_DBs.db).
    /// Los DB son de acceso NO optimizado. Las direcciones son relativas al inicio del
    /// elemento; el elemento n (1..16) empieza en (n - 1) * Tamano.
    /// Si cambia un tipo del PLC, cambia esto: lo controla la prueba MapaDbContraPlcTests.
    /// </summary>
    public static class MapaDb
    {
        /// <summary>Largo de los Array[1..16] de los DB.</summary>
        public const int MaxElementos = 16;

        /// <summary>DB_General (DB10).</summary>
        public static class General
        {
            public const int Tamano = 10;
            public static readonly DirBit Emergencia = new(0, 0);
            public static readonly DirBit CmdEmergenciaHMI = new(0, 1);
            public static readonly DirBit CmdResetGeneral = new(0, 2);
            public static readonly DirBit SimulacionActiva = new(0, 3);
            public static readonly DirBit SecuenciaActiva = new(0, 4);
            public static readonly DirBit CmdMarchaSecuencia = new(0, 5);
            public static readonly DirBit CmdParadaSecuencia = new(0, 6);
            public const int RetardoSecuencia_ms = 2; // DInt
            public const int NumCintas = 6;           // Int
            public const int PasoSecuencia = 8;       // Int
        }

        /// <summary>UDT_Cinta, elemento de DB_Cintas (DB11).</summary>
        public static class Cinta
        {
            public const int Tamano = 8;
            public static readonly DirBit CmdOn = new(0, 0);
            public static readonly DirBit CmdReset = new(0, 1);
            public static readonly DirBit Running = new(0, 2);
            public static readonly DirBit Fault = new(0, 3);
            public static readonly DirBit SensorEntrada = new(0, 4);
            public static readonly DirBit SensorSalida = new(0, 5);
            public static readonly DirBit Atasco = new(0, 6);
            public static readonly DirBit Habilitada = new(0, 7);
            public static readonly DirBit SimSensorEntrada = new(1, 0);
            public static readonly DirBit SimSensorSalida = new(1, 1);
            public static readonly DirBit Permiso = new(1, 2);
            public static readonly DirBit Termico = new(1, 3);
            public static readonly DirBit BotonStart = new(1, 4);
            public static readonly DirBit BotonStop = new(1, 5);
            public const int TiempoAtasco_s = 2; // Int
            public const int Contador = 4;       // DInt
        }

        /// <summary>UDT_Temperatura, elemento de DB_Temperaturas (DB12).</summary>
        public static class Temperatura
        {
            public const int Tamano = 18;
            public const int Raw = 0;            // Int, décimas de °C
            public const int Valor = 2;          // Real
            public const int LimiteAviso = 6;    // Real
            public const int LimiteDisparo = 10; // Real
            public static readonly DirBit Aviso = new(14, 0);
            public static readonly DirBit Disparo = new(14, 1);
            public static readonly DirBit RoturaSensor = new(14, 2);
            public static readonly DirBit Habilitado = new(14, 3);
            public const int CintaAsociada = 15; // USInt
            public const int SimRaw = 16;        // Int
        }

        /// <summary>UDT_Variador, elemento de DB_Variadores (DB13).</summary>
        public static class Variador
        {
            public const int Tamano = 18;
            public static readonly DirBit CmdReverse = new(0, 0);
            public static readonly DirBit Running = new(0, 1);
            public static readonly DirBit Fault = new(0, 2);
            public static readonly DirBit SentidoInverso = new(0, 3);
            public static readonly DirBit SimFallo = new(0, 4);
            public const int CintaAsociada = 1; // USInt
            public const int SetpointHz = 2;    // Real
            public const int ActualHz = 6;      // Real
            public const int FrecMaxHz = 10;    // Real
            public const int Rampa_s = 14;      // Real
        }
    }

    /// <summary>Lectura y escritura de valores en el formato del S7 (big-endian).</summary>
    public static class S7Bytes
    {
        public static bool Bit(ReadOnlySpan<byte> b, DirBit dir) => (b[dir.Byte] & (1 << dir.Bit)) != 0;
        public static short Int(ReadOnlySpan<byte> b, int dir) => BinaryPrimitives.ReadInt16BigEndian(b[dir..]);
        public static int DInt(ReadOnlySpan<byte> b, int dir) => BinaryPrimitives.ReadInt32BigEndian(b[dir..]);
        public static float Real(ReadOnlySpan<byte> b, int dir) => BinaryPrimitives.ReadSingleBigEndian(b[dir..]);

        public static byte[] DeInt(short valor)
        {
            var r = new byte[2];
            BinaryPrimitives.WriteInt16BigEndian(r, valor);
            return r;
        }

        public static byte[] DeDInt(int valor)
        {
            var r = new byte[4];
            BinaryPrimitives.WriteInt32BigEndian(r, valor);
            return r;
        }

        public static byte[] DeReal(float valor)
        {
            var r = new byte[4];
            BinaryPrimitives.WriteSingleBigEndian(r, valor);
            return r;
        }
    }
}
