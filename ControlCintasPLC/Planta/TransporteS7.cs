using S7.Net;

namespace ControlCintasPLC.Planta
{
    /// <summary>
    /// Lo mínimo que el servicio necesita del PLC: leer bytes, escribir un bit y
    /// escribir bytes en un DB. Las pruebas lo reemplazan por un PLC falso.
    /// </summary>
    public interface ITransporteS7 : IDisposable
    {
        bool Conectado { get; }
        Task AbrirAsync(CancellationToken ct);
        void Cerrar();
        Task<byte[]> LeerAsync(int db, int inicio, int cantidad, CancellationToken ct);
        Task EscribirBitAsync(int db, int byteDir, int bit, bool valor, CancellationToken ct);
        Task EscribirBytesAsync(int db, int inicio, byte[] datos, CancellationToken ct);
    }

    /// <summary>Transporte real con S7netplus (S7-1200, rack 0, slot 1).</summary>
    public sealed class TransporteS7Net : ITransporteS7
    {
        private readonly S7.Net.Plc plc;

        public TransporteS7Net(string ip, int puerto, int timeoutMs = 2000)
        {
            plc = new S7.Net.Plc(CpuType.S71200, ip, puerto, 0, 1)
            {
                ReadTimeout = timeoutMs,
                WriteTimeout = timeoutMs
            };
        }

        public bool Conectado => plc.IsConnected;

        public Task AbrirAsync(CancellationToken ct) => plc.OpenAsync(ct);

        public void Cerrar() => plc.Close();

        public Task<byte[]> LeerAsync(int db, int inicio, int cantidad, CancellationToken ct) =>
            plc.ReadBytesAsync(DataType.DataBlock, db, inicio, cantidad, ct);

        // Siempre con número de bit: la escritura de un bool sin bit pisa el byte entero.
        public Task EscribirBitAsync(int db, int byteDir, int bit, bool valor, CancellationToken ct) =>
            plc.WriteBitAsync(DataType.DataBlock, db, byteDir, bit, valor, ct);

        public Task EscribirBytesAsync(int db, int inicio, byte[] datos, CancellationToken ct) =>
            plc.WriteBytesAsync(DataType.DataBlock, db, inicio, datos, ct);

        public void Dispose() => plc.Close();
    }
}
