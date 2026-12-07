using ControlCintasPLC.Pantalla;
using ControlCintasPLC.Planta;

namespace ControlCintasPLC.Controles
{
    /// <summary>
    /// Panel de un variador. Muestra lo que recibe y avisa con eventos: no sabe nada del PLC.
    /// Los Hz son una estimación del PLC con la rampa: no hay realimentación analógica.
    /// </summary>
    public partial class VariadorControl : UserControl
    {
        private readonly ToolTip ayuda = new();
        private EstadoVariador? ultimo;

        /// <summary>Consigna nueva, en Hz.</summary>
        public event EventHandler<float>? AplicarConsigna;
        /// <summary>Sentido pedido nuevo: true = inverso.</summary>
        public event EventHandler<bool>? CambiarSentido;
        /// <summary>Valor nuevo del fallo simulado.</summary>
        public event EventHandler<bool>? FalloSimulado;

        /// <summary>Número del variador en el PLC (1..16).</summary>
        public int Numero { get; private set; }

        public VariadorControl()
        {
            InitializeComponent();
            Disposed += VariadorControl_Disposed;
            ayuda.SetToolTip(btnAplicarConsigna, "Escribe la consigna en el PLC y la recuerda en la configuración.");
            ayuda.SetToolTip(btnSentido, "Pide el sentido contrario. El PLC lo aplica con el variador parado.");
            ayuda.SetToolTip(btnFalloSimulado, "Simula la entrada de fallo (sólo con la simulación activa): detiene su cinta.");
            ayuda.SetToolTip(lblHz, "Estimación con la rampa configurada: el variador no informa su frecuencia.");
        }

        /// <summary>El campo de consigna toma el valor de la configuración; después lo maneja el usuario.</summary>
        public void Configurar(int numero, ConfigVariador config)
        {
            Numero = numero;
            lblNombre.Text = $"{numero}. {config.Nombre}";
            nudConsigna.Maximum = (decimal)config.FrecMaxHz;
            nudConsigna.Value = Math.Clamp((decimal)config.SetpointHz, nudConsigna.Minimum, nudConsigna.Maximum);
            Limpiar();
        }

        public void Mostrar(EstadoVariador e, bool simulacion)
        {
            ultimo = e;
            lblCinta.Text = Presentacion.Cinta(e);
            Colores.Pintar(lblEstado, Presentacion.Variador(e));
            lblHz.Text = Presentacion.Hz(e);
            lblSentido.Text = Presentacion.SentidoAplicado(e);
            var aviso = Presentacion.AvisoSentido(e);
            lblAvisoSentido.Text = aviso.Texto;
            lblAvisoSentido.BackColor = aviso.Tono == Tono.Neutro ? SystemColors.Control : Colores.Fondo(aviso.Tono);
            btnSentido.Text = Presentacion.BotonSentido(e);
            btnAplicarConsigna.Enabled = true;
            btnSentido.Enabled = true;
            btnFalloSimulado.Enabled = simulacion;
            btnFalloSimulado.Text = e.SimFallo ? "Quitar fallo" : "Simular fallo";
        }

        /// <summary>Sin conexión: nada de valores viejos como si fueran reales.</summary>
        public void Limpiar()
        {
            ultimo = null;
            lblCinta.Text = Presentacion.SinDato;
            Colores.Neutro(lblEstado);
            lblHz.Text = Presentacion.SinDato;
            lblSentido.Text = Presentacion.SinDato;
            lblAvisoSentido.Text = "";
            lblAvisoSentido.BackColor = SystemColors.Control;
            btnAplicarConsigna.Enabled = false;
            btnSentido.Enabled = false;
            btnFalloSimulado.Enabled = false;
            btnFalloSimulado.Text = "Simular fallo";
        }

        private void btnAplicarConsigna_Click(object? sender, EventArgs e) =>
            AplicarConsigna?.Invoke(this, (float)nudConsigna.Value);

        private void btnSentido_Click(object? sender, EventArgs e)
        {
            if (ultimo is null) return;
            CambiarSentido?.Invoke(this, !ultimo.CmdReverse);
        }

        private void btnFalloSimulado_Click(object? sender, EventArgs e)
        {
            if (ultimo is null) return;
            FalloSimulado?.Invoke(this, !ultimo.SimFallo);
        }

        private void VariadorControl_Disposed(object? sender, EventArgs e) => ayuda.Dispose();
    }
}
