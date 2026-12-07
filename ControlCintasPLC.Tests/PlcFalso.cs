using ControlCintasPLC.Planta;

namespace ControlCintasPLC.Tests
{
    /// <summary>Una operación hecha sobre el PLC falso.</summary>
    public abstract record Operacion;
    public sealed record Lectura(int Db, int Inicio, int Cantidad) : Operacion;
    public sealed record EscrituraBit(int Db, int Byte, int Bit, bool Valor) : Operacion;
    public sealed record EscrituraBytes(int Db, int Inicio, string Datos) : Operacion
    {
        public static EscrituraBytes De(int db, int inicio, byte[] datos) => new(db, inicio, Convert.ToHexString(datos));
    }

    /// <summary>
    /// PLC falso: registra cada operación en orden y devuelve, al leer, los bytes
    /// cargados para cada DB. Mide además cuántas operaciones corren a la vez.
    /// </summary>
    public sealed class PlcFalso : ITransporteS7
    {
        private readonly object cerrojo = new();
        private int enCurso;

        public List<Operacion> Operaciones { get; } = new();
        public Dictionary<int, byte[]> Memoria { get; } = new();
        public int MaximoSimultaneas { get; private set; }
        public TimeSpan Demora { get; set; } = TimeSpan.Zero;
        public bool Conectado { get; private set; }

        public Task AbrirAsync(CancellationToken ct) { Conectado = true; return Task.CompletedTask; }
        public void Cerrar() => Conectado = false;
        public void Dispose() => Conectado = false;

        public async Task<byte[]> LeerAsync(int db, int inicio, int cantidad, CancellationToken ct)
        {
            await Operar(new Lectura(db, inicio, cantidad));
            byte[] memoria = Memoria.TryGetValue(db, out var m) ? m : Array.Empty<byte>();
            return memoria.Skip(inicio).Take(cantidad).ToArray();
        }

        public Task EscribirBitAsync(int db, int byteDir, int bit, bool valor, CancellationToken ct) =>
            Operar(new EscrituraBit(db, byteDir, bit, valor));

        public Task EscribirBytesAsync(int db, int inicio, byte[] datos, CancellationToken ct) =>
            Operar(EscrituraBytes.De(db, inicio, datos));

        private async Task Operar(Operacion op)
        {
            lock (cerrojo)
            {
                enCurso++;
                MaximoSimultaneas = Math.Max(MaximoSimultaneas, enCurso);
                Operaciones.Add(op);
            }
            try
            {
                if (Demora > TimeSpan.Zero) await Task.Delay(Demora);
                else await Task.Yield();
            }
            finally
            {
                lock (cerrojo) enCurso--;
            }
        }
    }
}
