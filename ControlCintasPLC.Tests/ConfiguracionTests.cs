using ControlCintasPLC.Planta;

namespace ControlCintasPLC.Tests
{
    /// <summary>
    /// Carga y guardado del config.json con la parte de la planta. Cada prueba usa
    /// un archivo propio en una carpeta temporal: nunca el config.json real.
    /// </summary>
    public sealed class ConfiguracionTests : IDisposable
    {
        private readonly string carpeta = Path.Combine(Path.GetTempPath(), "ControlCintasPLC.Tests", Guid.NewGuid().ToString("N"));
        private string Ruta => Path.Combine(carpeta, "config.json");

        public ConfiguracionTests() => Directory.CreateDirectory(carpeta);

        public void Dispose()
        {
            try { Directory.Delete(carpeta, true); } catch (IOException) { }
        }

        private void Escribir(string json) => File.WriteAllText(Ruta, json);

        private static void EsLaPlantaPorDefecto(ConfigPlanta p)
        {
            Assert.Equal(3, p.Cintas.Count);
            Assert.Equal(3, p.Temperaturas.Count);
            Assert.Equal(3, p.Variadores.Count);
            Assert.Equal(new[] { "Cinta 1", "Cinta 2", "Cinta 3" }, p.Cintas.Select(c => c.Nombre));
            Assert.Equal(new[] { 1, 2, 3 }, p.Temperaturas.Select(t => t.CintaAsociada));
            Assert.Equal((10, 11, 12, 13), (p.Db.General, p.Db.Cintas, p.Db.Temperaturas, p.Db.Variadores));
        }

        [Fact]
        public void SinArchivoUsaLosValoresPorDefecto()
        {
            var c = Configuracion.Cargar(Ruta);
            EsLaPlantaPorDefecto(c.Planta);
            Assert.Empty(c.Correcciones);
        }

        [Fact]
        public void ArchivoAnteriorALaPlantaSeLeeBien()
        {
            Escribir("""
                { "Ip": "10.0.0.5", "Puerto": 102, "RetardoMs": 1500, "SalidasAnalogicas": [1, 2, 3, 4] }
                """);
            var c = Configuracion.Cargar(Ruta);
            Assert.Equal("10.0.0.5", c.Ip);
            Assert.Equal(1500, c.RetardoMs);
            EsLaPlantaPorDefecto(c.Planta);

            // Al guardarlo, el campo que ya no se usa desaparece y lo demás queda.
            Assert.True(c.Guardar(Ruta));
            string guardado = File.ReadAllText(Ruta);
            Assert.DoesNotContain("SalidasAnalogicas", guardado);
            Assert.Contains("10.0.0.5", guardado);
            Assert.Empty(c.Correcciones);
        }

        [Fact]
        public void PlantaNulaUsaLaPorDefecto()
        {
            Escribir("""{ "Ip": "10.0.0.5", "Planta": null }""");
            EsLaPlantaPorDefecto(Configuracion.Cargar(Ruta).Planta);
        }

        [Fact]
        public void ArchivoRotoUsaLosValoresPorDefecto()
        {
            Escribir("{ esto no es json");
            var c = Configuracion.Cargar(Ruta);
            Assert.Equal(Configuracion.IpPorDefecto, c.Ip);
            EsLaPlantaPorDefecto(c.Planta);
        }

        [Fact]
        public void IdaYVuelta()
        {
            var c = new Configuracion { Ip = "10.0.0.9" };
            c.Planta.Db.Cintas = 31;
            c.Planta.Cintas.Add(new ConfigCinta { Nombre = "Expedición", Habilitada = false, TiempoAtascoS = 25 });
            c.Planta.Temperaturas[1] = new ConfigTemperatura { Nombre = "Armario", Habilitado = false, LimiteAviso = 40f, LimiteDisparo = 50f, CintaAsociada = 0 };
            c.Planta.Variadores.RemoveAt(2);
            c.Planta.Variadores[0].SetpointHz = 42.5f;
            c.Planta.Variadores[0].RampaS = 3f;
            Assert.True(c.Guardar(Ruta));

            var leida = Configuracion.Cargar(Ruta);

            Assert.Empty(leida.Correcciones);
            Assert.Equal("10.0.0.9", leida.Ip);
            Assert.Equal(31, leida.Planta.Db.Cintas);
            Assert.Equal(4, leida.Planta.Cintas.Count);
            var cinta = leida.Planta.Cintas[3];
            Assert.Equal(("Expedición", false, 25), (cinta.Nombre, cinta.Habilitada, cinta.TiempoAtascoS));
            var t = leida.Planta.Temperaturas[1];
            Assert.Equal(("Armario", false, 40f, 50f, 0), (t.Nombre, t.Habilitado, t.LimiteAviso, t.LimiteDisparo, t.CintaAsociada));
            Assert.Equal(2, leida.Planta.Variadores.Count);
            Assert.Equal((42.5f, 3f), (leida.Planta.Variadores[0].SetpointHz, leida.Planta.Variadores[0].RampaS));
        }

        [Fact]
        public void CorrigeCampoPorCampoSinTocarLoValido()
        {
            Escribir("""
                {
                  "Ip": "10.0.0.7",
                  "Planta": {
                    "Db": { "General": 0, "Cintas": 11, "Temperaturas": 70000, "Variadores": 13 },
                    "Cintas": [
                      { "Nombre": "Alimentación", "Habilitada": true, "TiempoAtascoS": -1 },
                      { "Nombre": "", "Habilitada": false, "TiempoAtascoS": 20 }
                    ],
                    "Temperaturas": [
                      { "Nombre": "Motor", "Habilitado": true, "LimiteAviso": 90, "LimiteDisparo": 80, "CintaAsociada": 1 },
                      { "Nombre": "Rodamiento", "Habilitado": true, "LimiteAviso": 60, "LimiteDisparo": 75, "CintaAsociada": 5 }
                    ],
                    "Variadores": [
                      { "Nombre": "VFD 1", "SetpointHz": 70, "FrecMaxHz": 50, "RampaS": 0 },
                      { "Nombre": "VFD 2", "SetpointHz": 30, "FrecMaxHz": -5, "RampaS": 4 }
                    ]
                  }
                }
                """);

            var c = Configuracion.Cargar(Ruta);
            var p = c.Planta;

            Assert.Equal("10.0.0.7", c.Ip);
            Assert.Equal((10, 11, 12, 13), (p.Db.General, p.Db.Cintas, p.Db.Temperaturas, p.Db.Variadores));

            Assert.Equal(("Alimentación", 10), (p.Cintas[0].Nombre, p.Cintas[0].TiempoAtascoS));
            Assert.Equal(("Cinta 2", false, 20), (p.Cintas[1].Nombre, p.Cintas[1].Habilitada, p.Cintas[1].TiempoAtascoS));

            Assert.Equal((70f, 85f, 1), (p.Temperaturas[0].LimiteAviso, p.Temperaturas[0].LimiteDisparo, p.Temperaturas[0].CintaAsociada));
            Assert.Equal((60f, 75f, 0), (p.Temperaturas[1].LimiteAviso, p.Temperaturas[1].LimiteDisparo, p.Temperaturas[1].CintaAsociada));

            Assert.Equal((50f, 50f, 5f), (p.Variadores[0].SetpointHz, p.Variadores[0].FrecMaxHz, p.Variadores[0].RampaS));
            Assert.Equal((30f, 50f, 4f), (p.Variadores[1].SetpointHz, p.Variadores[1].FrecMaxHz, p.Variadores[1].RampaS));

            // DB general, DB de temperaturas, atasco, límites, cinta asociada, consigna, rampa, frecuencia máxima.
            Assert.Equal(8, c.Correcciones.Count);
        }

        [Fact]
        public void SinCintasUsaLasPorDefecto()
        {
            Escribir("""{ "Planta": { "Cintas": [], "Temperaturas": [], "Variadores": [] } }""");
            var c = Configuracion.Cargar(Ruta);
            Assert.Equal(3, c.Planta.Cintas.Count);
            Assert.Empty(c.Planta.Temperaturas);
            Assert.Empty(c.Planta.Variadores);
            Assert.Single(c.Correcciones);
        }

        [Fact]
        public void MasDe16SeRecortan()
        {
            var c = new Configuracion();
            c.Planta.Cintas = Enumerable.Range(1, 20).Select(i => new ConfigCinta { Nombre = $"C{i}" }).ToList();
            Assert.True(c.Guardar(Ruta));

            var leida = Configuracion.Cargar(Ruta);

            Assert.Equal(16, leida.Planta.Cintas.Count);
            Assert.Equal("C16", leida.Planta.Cintas[15].Nombre);
            Assert.Single(leida.Correcciones);
        }

        [Fact]
        public void LaConfiguracionPorDefectoNoNecesitaCorrecciones()
        {
            Assert.Empty(ConfigPlanta.PorDefecto().Normalizar());
        }
    }
}
