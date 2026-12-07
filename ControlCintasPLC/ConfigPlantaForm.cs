using System.Globalization;
using ControlCintasPLC.Pantalla;
using ControlCintasPLC.Planta;

namespace ControlCintasPLC
{
    /// <summary>
    /// Diálogo «Configuración de planta»: cintas, temperaturas, variadores y números de DB.
    /// Aceptar valida y deja el resultado en <see cref="Resultado"/>; quien lo abre lo guarda.
    /// Este diálogo no escribe nada en el PLC.
    /// </summary>
    public partial class ConfigPlantaForm : Form
    {
        private static CultureInfo Cultura => CultureInfo.CurrentCulture;

        /// <summary>La configuración aceptada; null si se canceló.</summary>
        public ConfigPlanta? Resultado { get; private set; }

        /// <summary>Lo necesita el diseñador de Visual Studio.</summary>
        public ConfigPlantaForm() : this(ConfigPlanta.PorDefecto()) { }

        public ConfigPlantaForm(ConfigPlanta actual)
        {
            InitializeComponent();

            nudDbGeneral.Value = Math.Clamp(actual.Db.General, (int)nudDbGeneral.Minimum, (int)nudDbGeneral.Maximum);
            nudDbCintas.Value = Math.Clamp(actual.Db.Cintas, (int)nudDbCintas.Minimum, (int)nudDbCintas.Maximum);
            nudDbTemperaturas.Value = Math.Clamp(actual.Db.Temperaturas, (int)nudDbTemperaturas.Minimum, (int)nudDbTemperaturas.Maximum);
            nudDbVariadores.Value = Math.Clamp(actual.Db.Variadores, (int)nudDbVariadores.Minimum, (int)nudDbVariadores.Maximum);

            foreach (object[] fila in EdicionPlanta.FilasCintas(actual, Cultura)) dgvCintas.Rows.Add(fila);
            foreach (object[] fila in EdicionPlanta.FilasTemperaturas(actual, Cultura)) dgvTemperaturas.Rows.Add(fila);
            foreach (object[] fila in EdicionPlanta.FilasVariadores(actual, Cultura)) dgvVariadores.Rows.Add(fila);
            ActualizarBotones();
        }

        // ------------------------------------------------------- Agregar / quitar

        private void btnAgregarCinta_Click(object? sender, EventArgs e)
        {
            int n = dgvCintas.Rows.Count + 1;
            dgvCintas.Rows.Add(n, ConfigPlanta.NombreCinta(n), true, ConfigCinta.TiempoAtascoPorDefecto.ToString(Cultura));
            ActualizarBotones();
        }

        private void btnAgregarTemperatura_Click(object? sender, EventArgs e)
        {
            int n = dgvTemperaturas.Rows.Count + 1;
            dgvTemperaturas.Rows.Add(n, ConfigPlanta.NombreTemperatura(n), true,
                ConfigTemperatura.AvisoPorDefecto.ToString(Cultura), ConfigTemperatura.DisparoPorDefecto.ToString(Cultura),
                0.ToString(Cultura));
            ActualizarBotones();
        }

        private void btnAgregarVariador_Click(object? sender, EventArgs e)
        {
            int n = dgvVariadores.Rows.Count + 1;
            dgvVariadores.Rows.Add(n, ConfigPlanta.NombreVariador(n),
                ConfigVariador.ConsignaPorDefecto.ToString(Cultura), ConfigVariador.FrecMaxPorDefecto.ToString(Cultura),
                ConfigVariador.RampaPorDefecto.ToString(Cultura));
            ActualizarBotones();
        }

        private void btnQuitarCinta_Click(object? sender, EventArgs e) => Quitar(dgvCintas);
        private void btnQuitarTemperatura_Click(object? sender, EventArgs e) => Quitar(dgvTemperaturas);
        private void btnQuitarVariador_Click(object? sender, EventArgs e) => Quitar(dgvVariadores);

        /// <summary>Quita la fila elegida (o la última) y vuelve a numerar: el número es la posición en el DB.</summary>
        private void Quitar(DataGridView grilla)
        {
            if (grilla.Rows.Count == 0) return;
            int fila = grilla.CurrentRow?.Index ?? grilla.Rows.Count - 1;
            grilla.Rows.RemoveAt(fila);
            for (int i = 0; i < grilla.Rows.Count; i++) grilla.Rows[i].Cells[0].Value = i + 1;
            ActualizarBotones();
        }

        /// <summary>Entre 1 y 16 cintas; entre 0 y 16 temperaturas y variadores.</summary>
        private void ActualizarBotones()
        {
            btnAgregarCinta.Enabled = dgvCintas.Rows.Count < MapaDb.MaxElementos;
            btnQuitarCinta.Enabled = dgvCintas.Rows.Count > 1;
            btnAgregarTemperatura.Enabled = dgvTemperaturas.Rows.Count < MapaDb.MaxElementos;
            btnQuitarTemperatura.Enabled = dgvTemperaturas.Rows.Count > 0;
            btnAgregarVariador.Enabled = dgvVariadores.Rows.Count < MapaDb.MaxElementos;
            btnQuitarVariador.Enabled = dgvVariadores.Rows.Count > 0;
        }

        // -------------------------------------------------------------- Aceptar

        private void btnAceptar_Click(object? sender, EventArgs e)
        {
            // Una celda en edición todavía no pasó su valor a la grilla.
            dgvCintas.EndEdit();
            dgvTemperaturas.EndEdit();
            dgvVariadores.EndEdit();

            var r = EdicionPlanta.Armar(
                (int)nudDbGeneral.Value, (int)nudDbCintas.Value, (int)nudDbTemperaturas.Value, (int)nudDbVariadores.Value,
                Filas(dgvCintas), Filas(dgvTemperaturas), Filas(dgvVariadores), Cultura);

            if (!r.Valido)
            {
                // Se muestran los primeros; con eso alcanza para ubicar el problema.
                lblErrores.Text = string.Join(Environment.NewLine, r.Errores.Take(3)) +
                                  (r.Errores.Count > 3 ? $"{Environment.NewLine}(y {r.Errores.Count - 3} más)" : "");
                return;
            }

            Resultado = r.Planta;
            DialogResult = DialogResult.OK;
            Close();
        }

        private static List<object?[]> Filas(DataGridView grilla) =>
            grilla.Rows.Cast<DataGridViewRow>()
                .Select(fila => fila.Cells.Cast<DataGridViewCell>().Select(c => c.Value).ToArray())
                .ToList();
    }
}
