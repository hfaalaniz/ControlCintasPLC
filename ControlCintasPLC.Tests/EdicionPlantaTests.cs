using System.Globalization;
using ControlCintasPLC.Pantalla;
using ControlCintasPLC.Planta;

namespace ControlCintasPLC.Tests
{
    /// <summary>El diálogo «Configuración de planta»: de las filas de las grillas a la configuración.</summary>
    public class EdicionPlantaTests
    {
        private static readonly CultureInfo Ar = CultureInfo.GetCultureInfo("es-AR");

        private static object?[] Cinta(string nombre = "Cinta", bool hab = true, string atasco = "10") =>
            new object?[] { 1, nombre, hab, atasco };

        private static object?[] Temp(string nombre = "Motor", bool hab = true, string aviso = "70", string disparo = "85", string cinta = "1") =>
            new object?[] { 1, nombre, hab, aviso, disparo, cinta };

        private static object?[] Vfd(string nombre = "VFD", string consigna = "50", string frecMax = "50", string rampa = "5") =>
            new object?[] { 1, nombre, consigna, frecMax, rampa };

        private static EdicionPlanta.Resultado Armar(IReadOnlyList<object?[]> c, IReadOnlyList<object?[]> t, IReadOnlyList<object?[]> v,
            int g = 10, int dc = 11, int dt = 12, int dv = 13) =>
            EdicionPlanta.Armar(g, dc, dt, dv, c, t, v, Ar);

        [Fact]
        public void LasFilasDeLaConfiguracionPorDefectoVuelvenIguales()
        {
            var original = ConfigPlanta.PorDefecto();
            original.Temperaturas[0].LimiteAviso = 72.5f;
            original.Variadores[1].SetpointHz = 42.5f;

            var r = EdicionPlanta.Armar(10, 11, 12, 13,
                EdicionPlanta.FilasCintas(original, Ar).Select(f => f.Cast<object?>().ToArray()).ToList(),
                EdicionPlanta.FilasTemperaturas(original, Ar).Select(f => f.Cast<object?>().ToArray()).ToList(),
                EdicionPlanta.FilasVariadores(original, Ar).Select(f => f.Cast<object?>().ToArray()).ToList(), Ar);

            Assert.True(r.Valido, string.Join(" | ", r.Errores));
            var p = r.Planta!;
            Assert.Equal(original.Cintas.Select(c => (c.Nombre, c.Habilitada, c.TiempoAtascoS)), p.Cintas.Select(c => (c.Nombre, c.Habilitada, c.TiempoAtascoS)));
            Assert.Equal(original.Temperaturas.Select(t => (t.Nombre, t.Habilitado, t.LimiteAviso, t.LimiteDisparo, t.CintaAsociada)),
                         p.Temperaturas.Select(t => (t.Nombre, t.Habilitado, t.LimiteAviso, t.LimiteDisparo, t.CintaAsociada)));
            Assert.Equal(original.Variadores.Select(v => (v.Nombre, v.SetpointHz, v.FrecMaxHz, v.RampaS)),
                         p.Variadores.Select(v => (v.Nombre, v.SetpointHz, v.FrecMaxHz, v.RampaS)));
            Assert.Equal("72,5", EdicionPlanta.FilasTemperaturas(original, Ar)[0][3]);
        }

        [Fact]
        public void LoQueAceptaElDialogoNoNecesitaCorrecciones()
        {
            var r = Armar(new[] { Cinta(), Cinta(atasco: "0") }, new[] { Temp(cinta: "2"), Temp(cinta: "0") }, new[] { Vfd(consigna: "0") });
            Assert.True(r.Valido);
            Assert.Empty(r.Planta!.Normalizar());
        }

        [Fact]
        public void UsaLaComaDecimal()
        {
            var r = Armar(new[] { Cinta() }, new[] { Temp(aviso: "72,5", disparo: "80,25") }, new[] { Vfd(consigna: "42,5") });
            Assert.True(r.Valido);
            Assert.Equal((72.5f, 80.25f), (r.Planta!.Temperaturas[0].LimiteAviso, r.Planta.Temperaturas[0].LimiteDisparo));
            Assert.Equal(42.5f, r.Planta.Variadores[0].SetpointHz);
        }

        [Fact]
        public void CasillasYNombres()
        {
            var r = Armar(new[] { Cinta("  Alimentación  ", hab: false) }, new[] { new object?[] { 1, "T", null, "70", "85", "0" } }, Array.Empty<object?[]>());
            Assert.True(r.Valido);
            Assert.Equal(("Alimentación", false), (r.Planta!.Cintas[0].Nombre, r.Planta.Cintas[0].Habilitada));
            Assert.False(r.Planta.Temperaturas[0].Habilitado);
        }

        [Fact]
        public void SinTemperaturasNiVariadoresEsValido()
        {
            var r = Armar(new[] { Cinta() }, Array.Empty<object?[]>(), Array.Empty<object?[]>());
            Assert.True(r.Valido);
        }

        private static void Error(EdicionPlanta.Resultado r, string contiene)
        {
            Assert.False(r.Valido);
            Assert.Null(r.Planta);
            Assert.Contains(r.Errores, e => e.Contains(contiene));
        }

        [Fact] public void SinCintas() => Error(Armar(Array.Empty<object?[]>(), Array.Empty<object?[]>(), Array.Empty<object?[]>()), "entre 1 y 16 cintas");
        [Fact] public void DiecisieteCintas() => Error(Armar(Enumerable.Range(0, 17).Select(_ => Cinta()).ToList(), Array.Empty<object?[]>(), Array.Empty<object?[]>()), "entre 1 y 16 cintas");
        [Fact] public void DiecisieteTemperaturas() => Error(Armar(new[] { Cinta() }, Enumerable.Range(0, 17).Select(_ => Temp()).ToList(), Array.Empty<object?[]>()), "hasta 16 temperaturas");
        [Fact] public void DiecisieteVariadores() => Error(Armar(new[] { Cinta() }, Array.Empty<object?[]>(), Enumerable.Range(0, 17).Select(_ => Vfd()).ToList()), "hasta 16 variadores");
        [Fact] public void DbRepetido() => Error(Armar(new[] { Cinta() }, Array.Empty<object?[]>(), Array.Empty<object?[]>(), dt: 11), "distintos");
        [Fact] public void DbFueraDeRango() => Error(Armar(new[] { Cinta() }, Array.Empty<object?[]>(), Array.Empty<object?[]>(), g: 0), "1 a 65535");
        [Fact] public void NombreVacio() => Error(Armar(new[] { Cinta("   ") }, Array.Empty<object?[]>(), Array.Empty<object?[]>()), "Cintas, fila 1: falta el nombre");
        [Fact] public void AtascoNegativo() => Error(Armar(new[] { Cinta(), Cinta(atasco: "-1") }, Array.Empty<object?[]>(), Array.Empty<object?[]>()), "Cintas, fila 2: el tiempo de atasco");
        [Fact] public void AtascoConDecimales() => Error(Armar(new[] { Cinta(atasco: "1,5") }, Array.Empty<object?[]>(), Array.Empty<object?[]>()), "tiempo de atasco");
        [Fact] public void AtascoEnorme() => Error(Armar(new[] { Cinta(atasco: "40000") }, Array.Empty<object?[]>(), Array.Empty<object?[]>()), "tiempo de atasco");
        [Fact] public void AvisoNoNumerico() => Error(Armar(new[] { Cinta() }, new[] { Temp(aviso: "alto") }, Array.Empty<object?[]>()), "el aviso tiene que ser un número");
        [Fact] public void AvisoIgualAlDisparo() => Error(Armar(new[] { Cinta() }, new[] { Temp(aviso: "80", disparo: "80") }, Array.Empty<object?[]>()), "menor que el disparo");
        [Fact] public void CintaAsociadaInexistente() => Error(Armar(new[] { Cinta() }, new[] { Temp(cinta: "2") }, Array.Empty<object?[]>()), "de 0 (ninguna) a 1");
        [Fact] public void ConsignaMayorQueLaMaxima() => Error(Armar(new[] { Cinta() }, Array.Empty<object?[]>(), new[] { Vfd(consigna: "60") }), "la consigna");
        [Fact] public void ConsignaNegativa() => Error(Armar(new[] { Cinta() }, Array.Empty<object?[]>(), new[] { Vfd(consigna: "-1") }), "la consigna");
        [Fact] public void FrecuenciaMaximaCero() => Error(Armar(new[] { Cinta() }, Array.Empty<object?[]>(), new[] { Vfd(frecMax: "0") }), "frecuencia máxima");
        [Fact] public void RampaCero() => Error(Armar(new[] { Cinta() }, Array.Empty<object?[]>(), new[] { Vfd(rampa: "0") }), "la rampa");
        [Fact] public void CintaAsociadaNegativa() => Error(Armar(new[] { Cinta() }, new[] { Temp(cinta: "-1") }, Array.Empty<object?[]>()), "de 0 (ninguna) a 1");
        [Fact] public void NumeroQueDesbordaComoInfinito() => Error(Armar(new[] { Cinta() }, Array.Empty<object?[]>(), new[] { Vfd(rampa: "1e40") }), "la rampa");

        [Fact]
        public void LasFilasSeNumeranDesdeUno()
        {
            var p = ConfigPlanta.PorDefecto();
            Assert.Equal(new object[] { 1, 2, 3 }, EdicionPlanta.FilasCintas(p, Ar).Select(f => f[0]));
            Assert.Equal(new object[] { 1, 2, 3 }, EdicionPlanta.FilasTemperaturas(p, Ar).Select(f => f[0]));
            Assert.Equal(new object[] { 1, 2, 3 }, EdicionPlanta.FilasVariadores(p, Ar).Select(f => f[0]));
        }

        [Fact] public void CeldaVacia() =>Error(Armar(new[] { Cinta() }, Array.Empty<object?[]>(), new[] { Vfd(rampa: null!) }), "la rampa");

        [Fact]
        public void JuntaTodosLosErrores()
        {
            var r = Armar(new[] { Cinta("", atasco: "x") }, new[] { Temp(aviso: "90", disparo: "80") }, new[] { Vfd(rampa: "0") });
            Assert.Equal(4, r.Errores.Count);
        }
    }
}
