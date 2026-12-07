using ControlCintasPLC.Planta;

namespace ControlCintasPLC.Tests
{
    /// <summary>
    /// Cada operación del servicio va al DB, byte y bit correctos. Las direcciones
    /// esperadas están escritas a mano (DB11.DBX8.0, etc.), no sacadas de MapaDb.
    /// </summary>
    public class ServicioPlcTests
    {
        private readonly PlcFalso plc = new();
        private readonly ServicioPlc servicio;

        public ServicioPlcTests()
        {
            servicio = new ServicioPlc(plc, new NumerosDb());
        }

        private static string Hex(params byte[] b) => Convert.ToHexString(b);

        private void SoloEsto(params Operacion[] esperadas) => Assert.Equal(esperadas, plc.Operaciones);

        // ----------------------------------------------------------- General

        [Fact] public async Task MarchaSecuencia() { await servicio.MarchaSecuenciaAsync(); SoloEsto(new EscrituraBit(10, 0, 5, true)); }
        [Fact] public async Task ParadaSecuencia() { await servicio.ParadaSecuenciaAsync(); SoloEsto(new EscrituraBit(10, 0, 6, true)); }
        [Fact] public async Task RearmeGeneral() { await servicio.RearmeGeneralAsync(); SoloEsto(new EscrituraBit(10, 0, 2, true)); }
        [Fact] public async Task EmergenciaSi() { await servicio.EmergenciaAsync(true); SoloEsto(new EscrituraBit(10, 0, 1, true)); }
        [Fact] public async Task EmergenciaNo() { await servicio.EmergenciaAsync(false); SoloEsto(new EscrituraBit(10, 0, 1, false)); }
        [Fact] public async Task Simulacion() { await servicio.SimulacionAsync(true); SoloEsto(new EscrituraBit(10, 0, 3, true)); }

        // ------------------------------------------------------------ Cintas

        [Fact] public async Task MarchaCinta1() { await servicio.MarchaCintaAsync(1, true); SoloEsto(new EscrituraBit(11, 0, 0, true)); }
        [Fact] public async Task ParoCinta2() { await servicio.MarchaCintaAsync(2, false); SoloEsto(new EscrituraBit(11, 8, 0, false)); }
        [Fact] public async Task RearmarCinta3() { await servicio.RearmarCintaAsync(3); SoloEsto(new EscrituraBit(11, 16, 1, true)); }
        [Fact] public async Task SensorSimuladoCinta2() { await servicio.SensorSimuladoAsync(2, true); SoloEsto(new EscrituraBit(11, 9, 1, true)); }
        [Fact] public async Task MarchaCinta16() { await servicio.MarchaCintaAsync(16, true); SoloEsto(new EscrituraBit(11, 120, 0, true)); }

        // ------------------------------------------------------ Temperaturas

        [Fact]
        public async Task TemperaturaSimulada()
        {
            await servicio.TemperaturaSimuladaAsync(2, 32767);
            SoloEsto(new EscrituraBytes(12, 34, Hex(0x7F, 0xFF)));
        }

        // -------------------------------------------------------- Variadores

        [Fact]
        public async Task ConsignaVariador3()
        {
            await servicio.ConsignaVariadorAsync(3, 40f);
            SoloEsto(new EscrituraBytes(13, 38, Hex(0x42, 0x20, 0x00, 0x00)));
        }

        [Fact] public async Task SentidoVariador2() { await servicio.SentidoVariadorAsync(2, true); SoloEsto(new EscrituraBit(13, 18, 0, true)); }
        [Fact] public async Task FalloSimuladoVariador1() { await servicio.FalloSimuladoAsync(1, true); SoloEsto(new EscrituraBit(13, 0, 4, true)); }

        [Theory]
        [InlineData(-1f)]
        [InlineData(float.NaN)]
        [InlineData(float.PositiveInfinity)]
        public async Task ConsignaInvalidaNoSeEscribe(float hz)
        {
            await Assert.ThrowsAsync<ArgumentOutOfRangeException>(() => servicio.ConsignaVariadorAsync(1, hz));
            Assert.Empty(plc.Operaciones);
        }

        [Theory]
        [InlineData(0)]
        [InlineData(17)]
        public async Task ElementoFueraDeRangoNoSeEscribe(int n)
        {
            await Assert.ThrowsAsync<ArgumentOutOfRangeException>(() => servicio.MarchaCintaAsync(n, true));
            await Assert.ThrowsAsync<ArgumentOutOfRangeException>(() => servicio.TemperaturaSimuladaAsync(n, 0));
            await Assert.ThrowsAsync<ArgumentOutOfRangeException>(() => servicio.SentidoVariadorAsync(n, true));
            Assert.Empty(plc.Operaciones);
        }

        // ----------------------------------------------------------- Lectura

        [Fact]
        public async Task LeeUnaVezCadaDbSoloLoConfigurado()
        {
            plc.Memoria[10] = new byte[10];
            plc.Memoria[11] = new byte[16 * 8];
            plc.Memoria[12] = new byte[16 * 18];
            plc.Memoria[13] = new byte[16 * 18];

            await servicio.LeerAsync(3, 2, 4);

            SoloEsto(new Lectura(10, 0, 10), new Lectura(11, 0, 24), new Lectura(12, 0, 36), new Lectura(13, 0, 72));
        }

        [Fact]
        public async Task SinTemperaturasNoLeeSuDb()
        {
            plc.Memoria[10] = new byte[10];
            plc.Memoria[11] = new byte[8];
            plc.Memoria[13] = new byte[18];

            var foto = await servicio.LeerAsync(1, 0, 1);

            SoloEsto(new Lectura(10, 0, 10), new Lectura(11, 0, 8), new Lectura(13, 0, 18));
            Assert.Empty(foto.Temperaturas);
        }

        [Fact]
        public async Task SeparaLosElementos()
        {
            plc.Memoria[10] = new byte[10];
            plc.Memoria[11] = new byte[3 * 8];
            plc.Memoria[12] = new byte[3 * 18];
            plc.Memoria[13] = new byte[3 * 18];
            for (int i = 0; i < 3; i++)
            {
                plc.Memoria[11][i * 8 + 7] = (byte)(i + 1);   // Contador = número de cinta
                plc.Memoria[12][i * 18 + 15] = (byte)(i + 1); // CintaAsociada
                plc.Memoria[13][i * 18 + 1] = (byte)(i + 1);  // CintaAsociada
            }

            var foto = await servicio.LeerAsync(3, 3, 3);

            Assert.Equal(new[] { 1, 2, 3 }, foto.Cintas.Select(c => c.Contador));
            Assert.Equal(new[] { 1, 2, 3 }, foto.Temperaturas.Select(t => t.CintaAsociada));
            Assert.Equal(new[] { 1, 2, 3 }, foto.Variadores.Select(v => v.CintaAsociada));
        }

        [Fact]
        public async Task LecturaCortaEsError()
        {
            plc.Memoria[10] = new byte[10];
            plc.Memoria[11] = new byte[8]; // se piden 2 cintas = 16 bytes
            await Assert.ThrowsAsync<InvalidDataException>(() => servicio.LeerAsync(2, 0, 0));
        }

        [Theory]
        [InlineData(0, 0, 0)]
        [InlineData(17, 0, 0)]
        [InlineData(1, 17, 0)]
        [InlineData(1, 0, 17)]
        [InlineData(1, -1, 0)]
        public async Task CantidadesInvalidas(int cintas, int temps, int vfds)
        {
            await Assert.ThrowsAsync<ArgumentOutOfRangeException>(() => servicio.LeerAsync(cintas, temps, vfds));
            Assert.Empty(plc.Operaciones);
        }

        // ---------------------------------------------------- Configuración

        [Fact]
        public async Task EnviaLaConfiguracionCompleta()
        {
            var planta = ConfigPlanta.PorDefecto();
            planta.Cintas[1].Habilitada = false;
            planta.Cintas[2].TiempoAtascoS = 0;
            planta.Temperaturas[0].LimiteAviso = 60f;
            planta.Temperaturas[2].CintaAsociada = 0;
            planta.Variadores[1].SetpointHz = 40f;

            await servicio.EnviarConfiguracionAsync(planta, 1500);

            string r(float v) => Convert.ToHexString(S7Bytes.DeReal(v));
            SoloEsto(
                new EscrituraBytes(10, 2, Hex(0x00, 0x00, 0x05, 0xDC)),   // RetardoSecuencia_ms
                new EscrituraBytes(10, 6, Hex(0x00, 0x03)),               // NumCintas
                new EscrituraBytes(11, 2, Hex(0x00, 0x0A)), new EscrituraBit(11, 0, 7, true),
                new EscrituraBytes(11, 10, Hex(0x00, 0x0A)), new EscrituraBit(11, 8, 7, false),
                new EscrituraBytes(11, 18, Hex(0x00, 0x00)), new EscrituraBit(11, 16, 7, true),
                new EscrituraBytes(12, 6, r(60f)), new EscrituraBytes(12, 10, r(85f)), new EscrituraBytes(12, 15, Hex(1)), new EscrituraBit(12, 14, 3, true),
                new EscrituraBytes(12, 24, r(70f)), new EscrituraBytes(12, 28, r(85f)), new EscrituraBytes(12, 33, Hex(2)), new EscrituraBit(12, 32, 3, true),
                new EscrituraBytes(12, 42, r(70f)), new EscrituraBytes(12, 46, r(85f)), new EscrituraBytes(12, 51, Hex(0)), new EscrituraBit(12, 50, 3, true),
                new EscrituraBytes(13, 10, r(50f)), new EscrituraBytes(13, 2, r(50f)), new EscrituraBytes(13, 14, r(5f)),
                new EscrituraBytes(13, 28, r(50f)), new EscrituraBytes(13, 20, r(40f)), new EscrituraBytes(13, 32, r(5f)),
                new EscrituraBytes(13, 46, r(50f)), new EscrituraBytes(13, 38, r(50f)), new EscrituraBytes(13, 50, r(5f)));
        }

        [Fact]
        public async Task ConfiguracionInvalidaNoSeEnvia()
        {
            var sinCintas = ConfigPlanta.PorDefecto();
            sinCintas.Cintas.Clear();
            await Assert.ThrowsAsync<ArgumentOutOfRangeException>(() => servicio.EnviarConfiguracionAsync(sinCintas, 1000));
            await Assert.ThrowsAsync<ArgumentOutOfRangeException>(() => servicio.EnviarConfiguracionAsync(ConfigPlanta.PorDefecto(), -1));
            Assert.Empty(plc.Operaciones);
        }

        [Fact]
        public async Task UsaLosNumerosDeDbConfigurados()
        {
            var otro = new ServicioPlc(plc, new NumerosDb { General = 20, Cintas = 21, Temperaturas = 22, Variadores = 23 });
            await otro.EmergenciaAsync(true);
            await otro.MarchaCintaAsync(1, true);
            await otro.TemperaturaSimuladaAsync(1, 0);
            await otro.SentidoVariadorAsync(1, true);
            SoloEsto(new EscrituraBit(20, 0, 1, true), new EscrituraBit(21, 0, 0, true),
                     new EscrituraBytes(22, 16, Hex(0, 0)), new EscrituraBit(23, 0, 0, true));
        }

        // -------------------------------------------------------- De a una

        [Fact]
        public async Task NuncaHayDosOperacionesALaVez()
        {
            plc.Demora = TimeSpan.FromMilliseconds(5);
            plc.Memoria[10] = new byte[10];
            plc.Memoria[11] = new byte[8];

            var tareas = new List<Task>();
            for (int i = 0; i < 10; i++)
            {
                tareas.Add(Task.Run(() => servicio.LeerAsync(1, 0, 0)));
                tareas.Add(Task.Run(() => servicio.MarchaCintaAsync(1, true)));
                tareas.Add(Task.Run(() => servicio.ConsignaVariadorAsync(1, 30f)));
            }
            await Task.WhenAll(tareas);

            Assert.Equal(40, plc.Operaciones.Count);
            Assert.Equal(1, plc.MaximoSimultaneas);
        }
    }
}
