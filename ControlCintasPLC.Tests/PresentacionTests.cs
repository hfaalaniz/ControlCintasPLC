using System.Globalization;
using ControlCintasPLC.Pantalla;
using ControlCintasPLC.Planta;

namespace ControlCintasPLC.Tests
{
    /// <summary>Textos y tonos de lo leído del PLC, y los avisos de coherencia.</summary>
    public sealed class PresentacionTests : IDisposable
    {
        private readonly CultureInfo antes = CultureInfo.CurrentCulture;

        public PresentacionTests() => CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo("es-AR");
        public void Dispose() => CultureInfo.CurrentCulture = antes;

        private static EstadoCinta Cinta(bool cmdOn = false, bool running = false, bool fault = false, bool atasco = false,
            bool permiso = true, bool termico = false, bool habilitada = true, int atascoS = 10, int contador = 0) =>
            new(cmdOn, running, fault, false, false, atasco, habilitada, false, false, permiso, termico, false, false, atascoS, contador);

        private static EstadoTemperatura Temp(float valor = 25f, bool aviso = false, bool disparo = false, bool rotura = false,
            bool habilitado = true, int cinta = 1, float limAviso = 70f, float limDisparo = 85f) =>
            new((short)(valor * 10), valor, limAviso, limDisparo, aviso, disparo, rotura, habilitado, cinta, 0);

        private static EstadoVariador Vfd(int cinta = 1, bool running = false, bool fault = false, bool cmdRev = false,
            bool rev = false, float hz = 0f, float sp = 50f, float max = 50f, float rampa = 5f) =>
            new(cmdRev, running, fault, rev, false, cinta, sp, hz, max, rampa);

        private static EstadoGeneral General(int numCintas = 3, bool emergencia = false, bool activa = false, int paso = 0, bool sim = false) =>
            new(emergencia, false, sim, activa, 1000, numCintas, paso);

        // ------------------------------------------------------------ Cinta

        [Fact] public void CintaParada() => Assert.Equal(new Indicacion("Parada", Tono.Neutro), Presentacion.Cinta(Cinta()));
        [Fact] public void CintaEnMarcha() => Assert.Equal(Tono.Bien, Presentacion.Cinta(Cinta(cmdOn: true, running: true)).Tono);
        [Fact] public void CintaEsperando() => Assert.Equal(new Indicacion("Esperando a la cinta siguiente", Tono.Aviso), Presentacion.Cinta(Cinta(cmdOn: true, permiso: false)));
        [Fact] public void CintaConOrdenYPermisoSinArrancarEstaParada() => Assert.Equal(new Indicacion("Parada", Tono.Neutro), Presentacion.Cinta(Cinta(cmdOn: true, permiso: true)));
        [Fact] public void CintaSinOrdenYSinPermisoEstaParada() => Assert.Equal("Parada", Presentacion.Cinta(Cinta(permiso: false)).Texto);
        [Fact] public void FalloTermicoAntesQueAtasco() => Assert.Equal("Fallo: térmico", Presentacion.Cinta(Cinta(fault: true, termico: true, atasco: true)).Texto);
        [Fact] public void FalloPorAtasco() => Assert.Equal(new Indicacion("Fallo: atasco", Tono.Falla), Presentacion.Cinta(Cinta(fault: true, atasco: true)));
        [Fact] public void FalloSinCausaPropia() => Assert.Equal("Fallo: temperatura o variador", Presentacion.Cinta(Cinta(fault: true)).Texto);
        [Fact] public void FalloAntesQueMarcha() => Assert.Equal(Tono.Falla, Presentacion.Cinta(Cinta(fault: true, running: true, cmdOn: true)).Tono);
        [Fact] public void Piezas() => Assert.Equal("Piezas: 12345", Presentacion.Piezas(Cinta(contador: 12345)));

        // ------------------------------------------------------ Temperatura

        [Fact] public void TempNormal() => Assert.Equal(new Indicacion("Normal", Tono.Bien), Presentacion.Temperatura(Temp()));
        [Fact] public void TempAviso() => Assert.Equal(Tono.Aviso, Presentacion.Temperatura(Temp(aviso: true)).Tono);
        [Fact] public void DisparoAntesQueAviso() => Assert.Equal(new Indicacion("Disparo", Tono.Falla), Presentacion.Temperatura(Temp(aviso: true, disparo: true)));
        [Fact] public void RoturaAntesQueDisparo() => Assert.Equal("Rotura del sensor", Presentacion.Temperatura(Temp(disparo: true, rotura: true)).Texto);
        [Fact] public void FueraDeUsoAntesQueTodo() => Assert.Equal(new Indicacion("Fuera de uso", Tono.Inactivo), Presentacion.Temperatura(Temp(rotura: true, habilitado: false)));
        [Fact] public void GradosConComa() => Assert.Equal("72,5 °C", Presentacion.Grados(Temp(72.5f)));
        [Fact] public void GradosSinDatoConRotura() => Assert.Equal("--", Presentacion.Grados(Temp(rotura: true)));
        [Fact] public void GradosSinDatoFueraDeUso() => Assert.Equal("--", Presentacion.Grados(Temp(habilitado: false)));

        [Theory]
        [InlineData(0f, 0)]
        [InlineData(53.125f, 50)]   // la mitad de 85 * 1,25
        [InlineData(85f, 80)]
        [InlineData(500f, 100)]
        [InlineData(-10f, 0)]
        public void Barra(float valor, int esperado) => Assert.Equal(esperado, Presentacion.Barra(Temp(valor)));

        [Fact] public void BarraEnCeroConRotura() => Assert.Equal(0, Presentacion.Barra(Temp(80f, rotura: true)));

        [Fact]
        public void Limites()
        {
            Assert.Equal("Aviso 70 °C · Disparo 85,5 °C · detiene la cinta 2", Presentacion.Limites(Temp(cinta: 2, limDisparo: 85.5f)));
            Assert.EndsWith("no detiene ninguna cinta", Presentacion.Limites(Temp(cinta: 0)));
        }

        [Theory]
        [InlineData("25", (short)250)]
        [InlineData("72.55", (short)726)]
        [InlineData("-10.05", (short)-101)]
        [InlineData("3276.7", short.MaxValue)]
        public void DecimasDeGrado(string grados, short esperado) =>
            Assert.Equal(esperado, Presentacion.DecimasDeGrado(decimal.Parse(grados, CultureInfo.InvariantCulture)));

        [Fact] public void DecimasFueraDeRango() => Assert.Null(Presentacion.DecimasDeGrado(3276.8m));

        // --------------------------------------------------------- Variador

        [Fact] public void VfdParado() => Assert.Equal(new Indicacion("Parado", Tono.Neutro), Presentacion.Variador(Vfd()));
        [Fact] public void VfdEnMarcha() => Assert.Equal(Tono.Bien, Presentacion.Variador(Vfd(running: true)).Tono);
        [Fact] public void VfdFalloAntesQueMarcha() => Assert.Equal(new Indicacion("Fallo", Tono.Falla), Presentacion.Variador(Vfd(running: true, fault: true)));
        [Fact] public void VfdSinCablearAntesQueTodo() => Assert.Equal(new Indicacion("Sin cablear", Tono.Inactivo), Presentacion.Variador(Vfd(cinta: 0, fault: true)));
        [Fact] public void VfdCinta() => Assert.Equal("Marcha con la cinta 3", Presentacion.Cinta(Vfd(cinta: 3)));
        [Fact] public void VfdHzEstimados() => Assert.Equal("12,5 Hz (estimado)", Presentacion.Hz(Vfd(hz: 12.5f)));
        [Fact] public void SentidoAplicado() => Assert.Equal("Gira: Inverso", Presentacion.SentidoAplicado(Vfd(rev: true)));
        [Fact] public void SinAvisoSiCoincide() => Assert.Equal("", Presentacion.AvisoSentido(Vfd(cmdRev: true, rev: true)).Texto);

        [Fact]
        public void AvisoSiElPedidoNoSeAplico()
        {
            var a = Presentacion.AvisoSentido(Vfd(cmdRev: true, rev: false));
            Assert.Equal(Tono.Aviso, a.Tono);
            Assert.Equal("Pedido: Inverso. Se aplica con el variador parado.", a.Texto);
        }

        [Fact]
        public void BotonPideElContrarioDelPedido()
        {
            Assert.Equal("Pedir inverso", Presentacion.BotonSentido(Vfd(cmdRev: false, rev: true)));
            Assert.Equal("Pedir adelante", Presentacion.BotonSentido(Vfd(cmdRev: true, rev: false)));
        }

        // ---------------------------------------------------------- General

        [Fact] public void Emergencia() => Assert.Equal(new Indicacion("EMERGENCIA", Tono.Falla), Presentacion.Emergencia(General(emergencia: true)));
        [Fact] public void SinEmergencia() => Assert.Equal(Tono.Bien, Presentacion.Emergencia(General()).Tono);
        [Fact] public void SecuenciaEnCurso() => Assert.Equal(new Indicacion("Secuencia: cinta 2", Tono.Aviso), Presentacion.Secuencia(General(paso: 2, activa: true)));
        [Fact] public void SecuenciaEnElPasoUno() => Assert.Equal(new Indicacion("Secuencia: cinta 1", Tono.Aviso), Presentacion.Secuencia(General(paso: 1, activa: true)));
        [Fact] public void LineaEnMarcha() => Assert.Equal("Línea en marcha", Presentacion.Secuencia(General(activa: true)).Texto);
        [Fact] public void LineaParada() => Assert.Equal("Línea parada", Presentacion.Secuencia(General()).Texto);
        [Fact] public void Simulacion() => Assert.Equal(Tono.Aviso, Presentacion.Simulacion(General(sim: true)).Tono);

        // ------------------------------------------------------- Coherencia

        private static FotoPlanta FotoIgualA(ConfigPlanta c) => new(
            General(c.Cintas.Count),
            c.Cintas.Select(k => Cinta(habilitada: k.Habilitada, atascoS: k.TiempoAtascoS)).ToList(),
            c.Temperaturas.Select(k => Temp(habilitado: k.Habilitado, cinta: k.CintaAsociada, limAviso: k.LimiteAviso, limDisparo: k.LimiteDisparo)).ToList(),
            c.Variadores.Select((k, i) => Vfd(cinta: i + 1, sp: k.SetpointHz, max: k.FrecMaxHz, rampa: k.RampaS)).ToList());

        [Fact]
        public void SinDiferencias() => Assert.Empty(Presentacion.Diferencias(FotoIgualA(ConfigPlanta.PorDefecto()), ConfigPlanta.PorDefecto()));

        [Fact]
        public void OtraCantidadDeCintas()
        {
            var c = ConfigPlanta.PorDefecto();
            var f = FotoIgualA(c) with { General = General(numCintas: 2) };
            var avisos = Presentacion.Diferencias(f, c);
            Assert.Contains("El PLC tiene 2 cintas en uso y la configuración 3.", avisos);
            Assert.Contains("Para igualarlos: «Enviar configuración al PLC».", avisos);
        }

        [Fact]
        public void ValoresDistintosConNombre()
        {
            var c = ConfigPlanta.PorDefecto();
            var f = FotoIgualA(c);
            c.Cintas[1].TiempoAtascoS = 20;
            c.Temperaturas[0].LimiteDisparo = 90f;
            c.Variadores[2].RampaS = 3f;
            Assert.Contains("Valores distintos en el PLC: Cinta 2, Temperatura 1, Variador 3.", Presentacion.Diferencias(f, c));
        }

        [Fact]
        public void CadaCampoCuenta()
        {
            var cambios = new List<Action<ConfigPlanta>>
            {
                c => c.Cintas[0].Habilitada = false,
                c => c.Cintas[0].TiempoAtascoS = 11,
                c => c.Temperaturas[0].Habilitado = false,
                c => c.Temperaturas[0].CintaAsociada = 2,
                c => c.Temperaturas[0].LimiteAviso = 60f,
                c => c.Temperaturas[0].LimiteDisparo = 80f,
                c => c.Variadores[0].SetpointHz = 40f,
                c => c.Variadores[0].FrecMaxHz = 60f,
                c => c.Variadores[0].RampaS = 4f,
            };
            foreach (var cambio in cambios)
            {
                var c = ConfigPlanta.PorDefecto();
                var f = FotoIgualA(c);
                cambio(c);
                Assert.NotEmpty(Presentacion.Diferencias(f, c));
            }
        }

        [Fact]
        public void VariadorSinCablear()
        {
            var c = ConfigPlanta.PorDefecto();
            var f = FotoIgualA(c);
            f = f with { Variadores = f.Variadores.Select((v, i) => i == 2 ? v with { CintaAsociada = 0 } : v).ToList() };
            Assert.Equal(new[] { "Sin cablear en el PLC: Variador 3." }, Presentacion.Diferencias(f, c));
        }
    }
}
