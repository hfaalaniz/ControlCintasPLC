using ControlCintasPLC.Pantalla;
using ControlCintasPLC.Planta;

namespace ControlCintasPLC.Controles
{
    /// <summary>
    /// Panel de un sensor de temperatura. Muestra lo que recibe y avisa con eventos:
    /// no sabe nada del PLC.
    /// </summary>
    public partial class TemperaturaControl : UserControl
    {
        private readonly ToolTip ayuda = new();

        /// <summary>Valor crudo a simular, en décimas de °C (32767 = rotura).</summary>
        public event EventHandler<short>? Simular;

        /// <summary>Número del sensor en el PLC (1..16).</summary>
        public int Numero { get; private set; }

        public TemperaturaControl()
        {
            InitializeComponent();
            Disposed += TemperaturaControl_Disposed;
            ayuda.SetToolTip(btnSimular, "Simula esta temperatura (sólo con la simulación activa).");
            ayuda.SetToolTip(btnRotura, "Simula el hilo cortado del sensor: el PLC dispara la cinta asociada.");
            ayuda.SetToolTip(nudSimulado, "Temperatura a simular, en °C.");
        }

        public void Configurar(int numero, ConfigTemperatura config)
        {
            Numero = numero;
            lblNombre.Text = $"{numero}. {config.Nombre}";
            ayuda.SetToolTip(lblNombre, lblNombre.Text);
            Limpiar();
        }

        public void Mostrar(EstadoTemperatura e, bool simulacion)
        {
            lblValor.Text = Presentacion.Grados(e);
            pbValor.Value = Presentacion.Barra(e);
            Colores.Pintar(lblEstado, Presentacion.Temperatura(e));
            lblLimites.Text = Presentacion.Limites(e);
            nudSimulado.Enabled = simulacion;
            btnSimular.Enabled = simulacion;
            btnRotura.Enabled = simulacion;
        }

        /// <summary>Sin conexión: nada de valores viejos como si fueran reales.</summary>
        public void Limpiar()
        {
            lblValor.Text = Presentacion.SinDato;
            pbValor.Value = 0;
            Colores.Neutro(lblEstado);
            lblLimites.Text = Presentacion.SinDato;
            nudSimulado.Enabled = false;
            btnSimular.Enabled = false;
            btnRotura.Enabled = false;
        }

        private void btnSimular_Click(object? sender, EventArgs e)
        {
            // El campo ya está acotado a un valor que entra en un INT de décimas.
            if (Presentacion.DecimasDeGrado(nudSimulado.Value) is short decimas)
                Simular?.Invoke(this, decimas);
        }

        private void btnRotura_Click(object? sender, EventArgs e) => Simular?.Invoke(this, Presentacion.RawRotura);

        private void TemperaturaControl_Disposed(object? sender, EventArgs e) => ayuda.Dispose();
    }
}
