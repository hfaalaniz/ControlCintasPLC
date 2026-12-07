using ControlCintasPLC.Pantalla;
using ControlCintasPLC.Planta;

namespace ControlCintasPLC.Controles
{
    /// <summary>
    /// Panel de una cinta. Muestra lo que recibe y avisa con eventos cuando se aprieta
    /// un botón: no sabe nada del PLC.
    /// </summary>
    public partial class CintaControl : UserControl
    {
        private readonly ToolTip ayuda = new();
        private EstadoCinta? ultimo;

        public event EventHandler? Marcha;
        public event EventHandler? Paro;
        public event EventHandler? Rearmar;
        /// <summary>El valor nuevo del sensor simulado (el contrario del actual).</summary>
        public event EventHandler<bool>? SensorSimulado;

        /// <summary>Número de la cinta en el PLC (1..16).</summary>
        public int Numero { get; private set; }

        public CintaControl()
        {
            InitializeComponent();
            Disposed += CintaControl_Disposed;
            ayuda.SetToolTip(btnMarcha, "Da la orden de marcha. Arranca si la cinta siguiente está en marcha.");
            ayuda.SetToolTip(btnParo, "Quita la orden de marcha.");
            ayuda.SetToolTip(btnRearmar, "Rearma el fallo, si la causa ya desapareció.");
            ayuda.SetToolTip(btnSensor, "Ocupa o libera el sensor (sólo con la simulación activa).");
            ayuda.SetToolTip(lblStart, "Pulsador Start del tablero.");
            ayuda.SetToolTip(lblStop, "Pulsador Stop del tablero.");
        }

        public void Configurar(int numero, ConfigCinta config)
        {
            Numero = numero;
            lblNombre.Text = $"{numero}. {config.Nombre}";
            ayuda.SetToolTip(lblNombre, lblNombre.Text + (config.Habilitada ? "" : " (fuera de la secuencia)"));
            Limpiar();
        }

        public void Mostrar(EstadoCinta e, bool simulacion)
        {
            ultimo = e;
            Colores.Pintar(lblEstado, Presentacion.Cinta(e));
            Colores.Senal(lblSensor, e.SensorSalida);
            Colores.Senal(lblStart, e.BotonStart);
            Colores.Senal(lblStop, e.BotonStop);
            lblContador.Text = Presentacion.Piezas(e);
            btnRearmar.Enabled = e.Fault;
            btnSensor.Enabled = simulacion;
            btnSensor.Text = e.SimSensorSalida ? "Liberar sensor" : "Ocupar sensor";
        }

        /// <summary>Sin conexión: nada de valores viejos como si fueran reales.</summary>
        public void Limpiar()
        {
            ultimo = null;
            Colores.Neutro(lblEstado);
            Colores.Senal(lblSensor, false);
            Colores.Senal(lblStart, false);
            Colores.Senal(lblStop, false);
            lblContador.Text = $"Piezas: {Presentacion.SinDato}";
            btnRearmar.Enabled = false;
            btnSensor.Enabled = false;
            btnSensor.Text = "Ocupar sensor";
        }

        private void btnMarcha_Click(object? sender, EventArgs e) => Marcha?.Invoke(this, EventArgs.Empty);
        private void btnParo_Click(object? sender, EventArgs e) => Paro?.Invoke(this, EventArgs.Empty);
        private void btnRearmar_Click(object? sender, EventArgs e) => Rearmar?.Invoke(this, EventArgs.Empty);

        private void btnSensor_Click(object? sender, EventArgs e)
        {
            if (ultimo is null) return;
            SensorSimulado?.Invoke(this, !ultimo.SimSensorSalida);
        }

        private void CintaControl_Disposed(object? sender, EventArgs e) => ayuda.Dispose();
    }
}
