using ControlCintasPLC.Planta;

namespace ControlCintasPLC.Tests
{
    /// <summary>Lectura de los estados desde bytes armados a mano, en el formato del S7.</summary>
    public class EstadosTests
    {
        // 75.0f, 70.0f, 85.0f, 40.0f, 50.0f, 5.0f y 12.5f en IEEE 754 big-endian.
        private static readonly byte[] R75 = { 0x42, 0x96, 0x00, 0x00 };
        private static readonly byte[] R70 = { 0x42, 0x8C, 0x00, 0x00 };
        private static readonly byte[] R85 = { 0x42, 0xAA, 0x00, 0x00 };
        private static readonly byte[] R40 = { 0x42, 0x20, 0x00, 0x00 };
        private static readonly byte[] R50 = { 0x42, 0x48, 0x00, 0x00 };
        private static readonly byte[] R5 = { 0x40, 0xA0, 0x00, 0x00 };
        private static readonly byte[] R12_5 = { 0x41, 0x48, 0x00, 0x00 };

        [Fact]
        public void General()
        {
            byte[] b =
            {
                0b0101_1001,            // Emergencia (0), SimulacionActiva (3), SecuenciaActiva (4), CmdParada (6)
                0x00,
                0x00, 0x00, 0x05, 0xDC, // RetardoSecuencia_ms = 1500
                0x00, 0x03,             // NumCintas = 3
                0x00, 0x02,             // PasoSecuencia = 2
            };
            var e = EstadoGeneral.Desde(b);
            Assert.Equal(new EstadoGeneral(true, false, true, true, 1500, 3, 2), e);
        }

        [Fact]
        public void Cinta()
        {
            byte[] b =
            {
                0b1010_0101,            // CmdOn (0), Running (2), SensorSalida (5), Habilitada (7)
                0b0010_0110,            // SimSensorSalida (1), Permiso (2), BotonStop (5)
                0x00, 0x0F,             // TiempoAtasco_s = 15
                0x00, 0x01, 0x00, 0x02, // Contador = 65538
            };
            var e = EstadoCinta.Desde(b);
            Assert.Equal(new EstadoCinta(
                CmdOn: true, Running: true, Fault: false, SensorEntrada: false, SensorSalida: true, Atasco: false,
                Habilitada: true, SimSensorEntrada: false, SimSensorSalida: true, Permiso: true, Termico: false,
                BotonStart: false, BotonStop: true, TiempoAtascoS: 15, Contador: 65538), e);
        }

        [Fact]
        public void Temperatura()
        {
            byte[] b = new byte[18];
            b[0] = 0x02; b[1] = 0xEE;       // Raw = 750
            R75.CopyTo(b, 2);               // Valor
            R70.CopyTo(b, 6);               // LimiteAviso
            R85.CopyTo(b, 10);              // LimiteDisparo
            b[14] = 0b0000_1001;            // Aviso (0), Habilitado (3)
            b[15] = 2;                      // CintaAsociada
            b[16] = 0x7F; b[17] = 0xFF;     // SimRaw = 32767 (rotura)
            var e = EstadoTemperatura.Desde(b);
            Assert.Equal(new EstadoTemperatura(750, 75f, 70f, 85f,
                Aviso: true, Disparo: false, RoturaSensor: false, Habilitado: true, CintaAsociada: 2, SimRaw: 32767), e);
        }

        [Fact]
        public void TemperaturaNegativa()
        {
            byte[] b = new byte[18];
            b[0] = 0xFF; b[1] = 0x9C;       // Raw = -100 (-10,0 °C)
            var e = EstadoTemperatura.Desde(b);
            Assert.Equal(-100, e.Raw);
        }

        [Fact]
        public void Variador()
        {
            byte[] b = new byte[18];
            b[0] = 0b0001_1010;             // Running (1), SentidoInverso (3), SimFallo (4)
            b[1] = 3;                       // CintaAsociada
            R40.CopyTo(b, 2);               // SetpointHz
            R12_5.CopyTo(b, 6);             // ActualHz
            R50.CopyTo(b, 10);              // FrecMaxHz
            R5.CopyTo(b, 14);               // Rampa_s
            var e = EstadoVariador.Desde(b);
            Assert.Equal(new EstadoVariador(
                CmdReverse: false, Running: true, Fault: false, SentidoInverso: true, SimFallo: true,
                CintaAsociada: 3, SetpointHz: 40f, ActualHz: 12.5f, FrecMaxHz: 50f, RampaS: 5f), e);
        }

        [Fact]
        public void EscrituraEnFormatoS7()
        {
            Assert.Equal(new byte[] { 0x7F, 0xFF }, S7Bytes.DeInt(32767));
            Assert.Equal(new byte[] { 0xFF, 0x9C }, S7Bytes.DeInt(-100));
            Assert.Equal(new byte[] { 0x00, 0x00, 0x05, 0xDC }, S7Bytes.DeDInt(1500));
            Assert.Equal(R12_5, S7Bytes.DeReal(12.5f));
        }
    }
}
