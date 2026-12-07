using System.Globalization;
using ControlCintasPLC.Planta;

namespace ControlCintasPLC.Tests
{
    /// <summary>
    /// El mapa de la app (MapaDb) tiene que coincidir con las fuentes del PLC.
    /// Si alguien cambia un tipo en PLC/ y no en la app (o al revés), esto falla.
    /// </summary>
    public class MapaDbContraPlcTests
    {
        private static void Comparar(EstructuraPlc plc, int tamanoApp,
            IReadOnlyDictionary<string, DirBit> bits, IReadOnlyDictionary<string, int> valores)
        {
            Assert.Equal(plc.Tamano, tamanoApp);

            // Todos los campos del PLC están en la app, y ninguno de más.
            var enApp = bits.Keys.Concat(valores.Keys).OrderBy(k => k).ToList();
            Assert.Equal(plc.Campos.Keys.OrderBy(k => k).ToList(), enApp);

            foreach (var (nombre, dir) in bits)
            {
                var campo = plc.Campos[nombre];
                Assert.True(campo.Tipo == "Bool", $"{nombre} es {campo.Tipo} en el PLC, no Bool");
                Assert.True(campo.Byte == dir.Byte && campo.Bit == dir.Bit,
                    $"{nombre}: PLC {campo.Byte}.{campo.Bit}, app {dir.Byte}.{dir.Bit}");
            }
            foreach (var (nombre, dir) in valores)
            {
                var campo = plc.Campos[nombre];
                Assert.True(campo.Tipo != "Bool", $"{nombre} es Bool en el PLC");
                Assert.True(campo.Byte == dir, $"{nombre}: PLC byte {campo.Byte}, app byte {dir}");
            }
        }

        [Fact]
        public void DbGeneral()
        {
            Comparar(FuentesPlc.Db("DB_General"), MapaDb.General.Tamano,
                new Dictionary<string, DirBit>
                {
                    ["Emergencia"] = MapaDb.General.Emergencia,
                    ["CmdEmergenciaHMI"] = MapaDb.General.CmdEmergenciaHMI,
                    ["CmdResetGeneral"] = MapaDb.General.CmdResetGeneral,
                    ["SimulacionActiva"] = MapaDb.General.SimulacionActiva,
                    ["SecuenciaActiva"] = MapaDb.General.SecuenciaActiva,
                    ["CmdMarchaSecuencia"] = MapaDb.General.CmdMarchaSecuencia,
                    ["CmdParadaSecuencia"] = MapaDb.General.CmdParadaSecuencia,
                },
                new Dictionary<string, int>
                {
                    ["RetardoSecuencia_ms"] = MapaDb.General.RetardoSecuencia_ms,
                    ["NumCintas"] = MapaDb.General.NumCintas,
                    ["PasoSecuencia"] = MapaDb.General.PasoSecuencia,
                });
        }

        [Fact]
        public void UdtCinta()
        {
            Comparar(FuentesPlc.Udt("UDT_Cinta"), MapaDb.Cinta.Tamano,
                new Dictionary<string, DirBit>
                {
                    ["CmdOn"] = MapaDb.Cinta.CmdOn,
                    ["CmdReset"] = MapaDb.Cinta.CmdReset,
                    ["Running"] = MapaDb.Cinta.Running,
                    ["Fault"] = MapaDb.Cinta.Fault,
                    ["SensorEntrada"] = MapaDb.Cinta.SensorEntrada,
                    ["SensorSalida"] = MapaDb.Cinta.SensorSalida,
                    ["Atasco"] = MapaDb.Cinta.Atasco,
                    ["Habilitada"] = MapaDb.Cinta.Habilitada,
                    ["SimSensorEntrada"] = MapaDb.Cinta.SimSensorEntrada,
                    ["SimSensorSalida"] = MapaDb.Cinta.SimSensorSalida,
                    ["Permiso"] = MapaDb.Cinta.Permiso,
                    ["Termico"] = MapaDb.Cinta.Termico,
                    ["BotonStart"] = MapaDb.Cinta.BotonStart,
                    ["BotonStop"] = MapaDb.Cinta.BotonStop,
                },
                new Dictionary<string, int>
                {
                    ["TiempoAtasco_s"] = MapaDb.Cinta.TiempoAtasco_s,
                    ["Contador"] = MapaDb.Cinta.Contador,
                });
        }

        [Fact]
        public void UdtTemperatura()
        {
            Comparar(FuentesPlc.Udt("UDT_Temperatura"), MapaDb.Temperatura.Tamano,
                new Dictionary<string, DirBit>
                {
                    ["Aviso"] = MapaDb.Temperatura.Aviso,
                    ["Disparo"] = MapaDb.Temperatura.Disparo,
                    ["RoturaSensor"] = MapaDb.Temperatura.RoturaSensor,
                    ["Habilitado"] = MapaDb.Temperatura.Habilitado,
                },
                new Dictionary<string, int>
                {
                    ["Raw"] = MapaDb.Temperatura.Raw,
                    ["Valor"] = MapaDb.Temperatura.Valor,
                    ["LimiteAviso"] = MapaDb.Temperatura.LimiteAviso,
                    ["LimiteDisparo"] = MapaDb.Temperatura.LimiteDisparo,
                    ["CintaAsociada"] = MapaDb.Temperatura.CintaAsociada,
                    ["SimRaw"] = MapaDb.Temperatura.SimRaw,
                });
        }

        [Fact]
        public void UdtVariador()
        {
            Comparar(FuentesPlc.Udt("UDT_Variador"), MapaDb.Variador.Tamano,
                new Dictionary<string, DirBit>
                {
                    ["CmdReverse"] = MapaDb.Variador.CmdReverse,
                    ["Running"] = MapaDb.Variador.Running,
                    ["Fault"] = MapaDb.Variador.Fault,
                    ["SentidoInverso"] = MapaDb.Variador.SentidoInverso,
                    ["SimFallo"] = MapaDb.Variador.SimFallo,
                },
                new Dictionary<string, int>
                {
                    ["CintaAsociada"] = MapaDb.Variador.CintaAsociada,
                    ["SetpointHz"] = MapaDb.Variador.SetpointHz,
                    ["ActualHz"] = MapaDb.Variador.ActualHz,
                    ["FrecMaxHz"] = MapaDb.Variador.FrecMaxHz,
                    ["Rampa_s"] = MapaDb.Variador.Rampa_s,
                });
        }

        [Fact]
        public void LosArraysDelPlcTienenElLargoDeLaApp()
        {
            var largos = FuentesPlc.LargosDeArrays();
            Assert.Equal(MapaDb.MaxElementos, largos["UDT_Cinta"]);
            Assert.Equal(MapaDb.MaxElementos, largos["UDT_Temperatura"]);
            Assert.Equal(MapaDb.MaxElementos, largos["UDT_Variador"]);
        }

        private static float R(string s) => float.Parse(s, CultureInfo.InvariantCulture);

        /// <summary>La configuración por defecto de la app es la misma con la que arrancan los DB.</summary>
        [Fact]
        public void LaConfiguracionPorDefectoEsLaDeLosDb()
        {
            var planta = ConfigPlanta.PorDefecto();

            var general = FuentesPlc.ValoresIniciales("DB_General");
            Assert.Equal(planta.Cintas.Count, int.Parse(general["NumCintas"]));
            Assert.Equal(Configuracion.RetardoPorDefecto, int.Parse(general["RetardoSecuencia_ms"]));

            var cintas = FuentesPlc.ValoresIniciales("DB_Cintas");
            var temps = FuentesPlc.ValoresIniciales("DB_Temperaturas");
            var vfds = FuentesPlc.ValoresIniciales("DB_Variadores");
            Assert.Equal(planta.Cintas.Count * 2, cintas.Count);
            Assert.Equal(planta.Temperaturas.Count * 4, temps.Count);
            Assert.Equal(planta.Variadores.Count * 3, vfds.Count);

            for (int n = 1; n <= planta.Cintas.Count; n++)
            {
                var c = planta.Cintas[n - 1];
                Assert.Equal(c.Habilitada, bool.Parse(cintas[$"Cinta[{n}].Habilitada"]));
                Assert.Equal(c.TiempoAtascoS, int.Parse(cintas[$"Cinta[{n}].TiempoAtasco_s"]));
            }
            for (int n = 1; n <= planta.Temperaturas.Count; n++)
            {
                var t = planta.Temperaturas[n - 1];
                Assert.Equal(t.Habilitado, bool.Parse(temps[$"Sensor[{n}].Habilitado"]));
                Assert.Equal(t.LimiteAviso, R(temps[$"Sensor[{n}].LimiteAviso"]));
                Assert.Equal(t.LimiteDisparo, R(temps[$"Sensor[{n}].LimiteDisparo"]));
                Assert.Equal(t.CintaAsociada, int.Parse(temps[$"Sensor[{n}].CintaAsociada"]));
            }
            for (int n = 1; n <= planta.Variadores.Count; n++)
            {
                var v = planta.Variadores[n - 1];
                Assert.Equal(v.SetpointHz, R(vfds[$"Variador[{n}].SetpointHz"]));
                Assert.Equal(v.FrecMaxHz, R(vfds[$"Variador[{n}].FrecMaxHz"]));
                Assert.Equal(v.RampaS, R(vfds[$"Variador[{n}].Rampa_s"]));
            }
        }
    }
}
