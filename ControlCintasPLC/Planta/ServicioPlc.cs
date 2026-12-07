namespace ControlCintasPLC.Planta
{
    /// <summary>
    /// Habla con el programa SCL a través de DB10..DB13. Las operaciones se hacen
    /// de a una (S7netplus no admite dos a la vez). Los números de cinta,
    /// temperatura y variador van de 1 a 16, como en el PLC.
    /// Nada de esto escribe en el PLC por su cuenta: cada escritura la pide el usuario.
    /// </summary>
    public sealed class ServicioPlc : IDisposable
    {
        private readonly ITransporteS7 transporte;
        private readonly NumerosDb db;
        private readonly SemaphoreSlim turno = new(1, 1);

        public ServicioPlc(ITransporteS7 transporte, NumerosDb db)
        {
            this.transporte = transporte;
            this.db = db;
        }

        public bool Conectado => transporte.Conectado;

        public Task ConectarAsync(CancellationToken ct = default) => EnTurno(t => t.AbrirAsync(ct), ct);

        public void Desconectar()
        {
            bool tomado = turno.Wait(3000);
            try { transporte.Cerrar(); }
            finally { if (tomado) turno.Release(); }
        }

        // ------------------------------------------------------------- Lectura

        /// <summary>Lee la planta: una lectura por DB, sólo de los elementos indicados.</summary>
        public Task<FotoPlanta> LeerAsync(int cintas, int temperaturas, int variadores, CancellationToken ct = default)
        {
            ValidarCantidad(cintas, 1, nameof(cintas));
            ValidarCantidad(temperaturas, 0, nameof(temperaturas));
            ValidarCantidad(variadores, 0, nameof(variadores));

            return EnTurno(async t =>
            {
                byte[] g = await t.LeerAsync(db.General, 0, MapaDb.General.Tamano, ct).ConfigureAwait(false);
                byte[] c = await LeerElementos(t, db.Cintas, cintas, MapaDb.Cinta.Tamano, ct).ConfigureAwait(false);
                byte[] te = await LeerElementos(t, db.Temperaturas, temperaturas, MapaDb.Temperatura.Tamano, ct).ConfigureAwait(false);
                byte[] v = await LeerElementos(t, db.Variadores, variadores, MapaDb.Variador.Tamano, ct).ConfigureAwait(false);

                return new FotoPlanta(
                    EstadoGeneral.Desde(g),
                    Separar(c, cintas, MapaDb.Cinta.Tamano, EstadoCinta.Desde),
                    Separar(te, temperaturas, MapaDb.Temperatura.Tamano, EstadoTemperatura.Desde),
                    Separar(v, variadores, MapaDb.Variador.Tamano, EstadoVariador.Desde));
            }, ct);
        }

        private static async Task<byte[]> LeerElementos(ITransporteS7 t, int numeroDb, int cantidad, int tamano, CancellationToken ct)
        {
            if (cantidad == 0) return Array.Empty<byte>();
            byte[] datos = await t.LeerAsync(numeroDb, 0, cantidad * tamano, ct).ConfigureAwait(false);
            if (datos.Length < cantidad * tamano)
                throw new InvalidDataException($"El DB{numeroDb} devolvió {datos.Length} bytes y se esperaban {cantidad * tamano}.");
            return datos;
        }

        private delegate T Lector<out T>(ReadOnlySpan<byte> b);

        private static List<T> Separar<T>(byte[] datos, int cantidad, int tamano, Lector<T> leer)
        {
            var r = new List<T>(cantidad);
            for (int i = 0; i < cantidad; i++) r.Add(leer(datos.AsSpan(i * tamano, tamano)));
            return r;
        }

        // ------------------------------------------------------------- General

        public Task MarchaSecuenciaAsync(CancellationToken ct = default) => BitGeneral(MapaDb.General.CmdMarchaSecuencia, true, ct);
        public Task ParadaSecuenciaAsync(CancellationToken ct = default) => BitGeneral(MapaDb.General.CmdParadaSecuencia, true, ct);
        public Task RearmeGeneralAsync(CancellationToken ct = default) => BitGeneral(MapaDb.General.CmdResetGeneral, true, ct);
        public Task EmergenciaAsync(bool activa, CancellationToken ct = default) => BitGeneral(MapaDb.General.CmdEmergenciaHMI, activa, ct);
        public Task SimulacionAsync(bool activa, CancellationToken ct = default) => BitGeneral(MapaDb.General.SimulacionActiva, activa, ct);

        // -------------------------------------------------------------- Cintas

        public Task MarchaCintaAsync(int cinta, bool marcha, CancellationToken ct = default) =>
            BitElemento(db.Cintas, cinta, MapaDb.Cinta.Tamano, MapaDb.Cinta.CmdOn, marcha, ct);

        public Task RearmarCintaAsync(int cinta, CancellationToken ct = default) =>
            BitElemento(db.Cintas, cinta, MapaDb.Cinta.Tamano, MapaDb.Cinta.CmdReset, true, ct);

        /// <summary>Sensor de la cinta simulado (vale con la simulación activa).</summary>
        public Task SensorSimuladoAsync(int cinta, bool ocupado, CancellationToken ct = default) =>
            BitElemento(db.Cintas, cinta, MapaDb.Cinta.Tamano, MapaDb.Cinta.SimSensorSalida, ocupado, ct);

        // -------------------------------------------------------- Temperaturas

        /// <summary>Valor crudo simulado, en décimas de °C (32767 = rotura del sensor).</summary>
        public Task TemperaturaSimuladaAsync(int sensor, short decimasDeGrado, CancellationToken ct = default) =>
            BytesElemento(db.Temperaturas, sensor, MapaDb.Temperatura.Tamano, MapaDb.Temperatura.SimRaw,
                          S7Bytes.DeInt(decimasDeGrado), ct);

        // ---------------------------------------------------------- Variadores

        public Task ConsignaVariadorAsync(int variador, float hz, CancellationToken ct = default)
        {
            if (!float.IsFinite(hz) || hz < 0)
                throw new ArgumentOutOfRangeException(nameof(hz), hz, "La consigna tiene que ser 0 Hz o más.");
            return BytesElemento(db.Variadores, variador, MapaDb.Variador.Tamano, MapaDb.Variador.SetpointHz,
                                 S7Bytes.DeReal(hz), ct);
        }

        /// <summary>Sentido pedido. El PLC lo aplica recién con el variador parado.</summary>
        public Task SentidoVariadorAsync(int variador, bool inverso, CancellationToken ct = default) =>
            BitElemento(db.Variadores, variador, MapaDb.Variador.Tamano, MapaDb.Variador.CmdReverse, inverso, ct);

        public Task FalloSimuladoAsync(int variador, bool fallo, CancellationToken ct = default) =>
            BitElemento(db.Variadores, variador, MapaDb.Variador.Tamano, MapaDb.Variador.SimFallo, fallo, ct);

        // ------------------------------------------------------- Configuración

        /// <summary>
        /// Manda al PLC la configuración de la planta. Sólo cuando el usuario lo pide.
        /// </summary>
        public async Task EnviarConfiguracionAsync(ConfigPlanta planta, int retardoSecuenciaMs, CancellationToken ct = default)
        {
            if (retardoSecuenciaMs < 0)
                throw new ArgumentOutOfRangeException(nameof(retardoSecuenciaMs), retardoSecuenciaMs, "El retardo no puede ser negativo.");
            ValidarCantidad(planta.Cintas.Count, 1, "cintas");
            ValidarCantidad(planta.Temperaturas.Count, 0, "temperaturas");
            ValidarCantidad(planta.Variadores.Count, 0, "variadores");

            await Bytes(db.General, MapaDb.General.RetardoSecuencia_ms, S7Bytes.DeDInt(retardoSecuenciaMs), ct).ConfigureAwait(false);
            await Bytes(db.General, MapaDb.General.NumCintas, S7Bytes.DeInt((short)planta.Cintas.Count), ct).ConfigureAwait(false);

            for (int i = 0; i < planta.Cintas.Count; i++)
            {
                var c = planta.Cintas[i];
                int n = i + 1;
                await BytesElemento(db.Cintas, n, MapaDb.Cinta.Tamano, MapaDb.Cinta.TiempoAtasco_s,
                                    S7Bytes.DeInt(checked((short)c.TiempoAtascoS)), ct).ConfigureAwait(false);
                await BitElemento(db.Cintas, n, MapaDb.Cinta.Tamano, MapaDb.Cinta.Habilitada, c.Habilitada, ct).ConfigureAwait(false);
            }

            for (int i = 0; i < planta.Temperaturas.Count; i++)
            {
                var t = planta.Temperaturas[i];
                int n = i + 1;
                await BytesElemento(db.Temperaturas, n, MapaDb.Temperatura.Tamano, MapaDb.Temperatura.LimiteAviso,
                                    S7Bytes.DeReal(t.LimiteAviso), ct).ConfigureAwait(false);
                await BytesElemento(db.Temperaturas, n, MapaDb.Temperatura.Tamano, MapaDb.Temperatura.LimiteDisparo,
                                    S7Bytes.DeReal(t.LimiteDisparo), ct).ConfigureAwait(false);
                await BytesElemento(db.Temperaturas, n, MapaDb.Temperatura.Tamano, MapaDb.Temperatura.CintaAsociada,
                                    new[] { checked((byte)t.CintaAsociada) }, ct).ConfigureAwait(false);
                await BitElemento(db.Temperaturas, n, MapaDb.Temperatura.Tamano, MapaDb.Temperatura.Habilitado, t.Habilitado, ct).ConfigureAwait(false);
            }

            for (int i = 0; i < planta.Variadores.Count; i++)
            {
                var v = planta.Variadores[i];
                int n = i + 1;
                await BytesElemento(db.Variadores, n, MapaDb.Variador.Tamano, MapaDb.Variador.FrecMaxHz,
                                    S7Bytes.DeReal(v.FrecMaxHz), ct).ConfigureAwait(false);
                await BytesElemento(db.Variadores, n, MapaDb.Variador.Tamano, MapaDb.Variador.SetpointHz,
                                    S7Bytes.DeReal(v.SetpointHz), ct).ConfigureAwait(false);
                await BytesElemento(db.Variadores, n, MapaDb.Variador.Tamano, MapaDb.Variador.Rampa_s,
                                    S7Bytes.DeReal(v.RampaS), ct).ConfigureAwait(false);
            }
        }

        // ------------------------------------------------------------- Apoyo

        private static void ValidarCantidad(int cantidad, int minimo, string que)
        {
            if (cantidad < minimo || cantidad > MapaDb.MaxElementos)
                throw new ArgumentOutOfRangeException(que, cantidad, $"Tiene que haber entre {minimo} y {MapaDb.MaxElementos} {que}.");
        }

        private static int Inicio(int numero, int tamano)
        {
            if (numero < 1 || numero > MapaDb.MaxElementos)
                throw new ArgumentOutOfRangeException(nameof(numero), numero, $"Los elementos van de 1 a {MapaDb.MaxElementos}.");
            return (numero - 1) * tamano;
        }

        private Task BitGeneral(DirBit dir, bool valor, CancellationToken ct) =>
            EnTurno(t => t.EscribirBitAsync(db.General, dir.Byte, dir.Bit, valor, ct), ct);

        private Task BitElemento(int numeroDb, int numero, int tamano, DirBit dir, bool valor, CancellationToken ct)
        {
            int inicio = Inicio(numero, tamano);
            return EnTurno(t => t.EscribirBitAsync(numeroDb, inicio + dir.Byte, dir.Bit, valor, ct), ct);
        }

        private Task BytesElemento(int numeroDb, int numero, int tamano, int dir, byte[] datos, CancellationToken ct)
        {
            int inicio = Inicio(numero, tamano);
            return Bytes(numeroDb, inicio + dir, datos, ct);
        }

        private Task Bytes(int numeroDb, int dir, byte[] datos, CancellationToken ct) =>
            EnTurno(t => t.EscribirBytesAsync(numeroDb, dir, datos, ct), ct);

        private async Task EnTurno(Func<ITransporteS7, Task> operacion, CancellationToken ct)
        {
            await turno.WaitAsync(ct).ConfigureAwait(false);
            try { await operacion(transporte).ConfigureAwait(false); }
            finally { turno.Release(); }
        }

        private async Task<T> EnTurno<T>(Func<ITransporteS7, Task<T>> operacion, CancellationToken ct)
        {
            await turno.WaitAsync(ct).ConfigureAwait(false);
            try { return await operacion(transporte).ConfigureAwait(false); }
            finally { turno.Release(); }
        }

        public void Dispose()
        {
            transporte.Dispose();
            turno.Dispose();
        }
    }
}
