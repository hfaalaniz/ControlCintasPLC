namespace ControlCintasPLC
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            grpConectar = new GroupBox();
            label1 = new Label();
            txtIP = new TextBox();
            label2 = new Label();
            txtPort = new TextBox();
            btnConectar = new Button();
            btnDesconectar = new Button();
            grpConfiguracion = new GroupBox();
            btnConfigPlanta = new Button();
            btnEnviarConfig = new Button();
            grpLinea = new GroupBox();
            btnMarchaLinea = new Button();
            btnParadaLinea = new Button();
            label3 = new Label();
            txtDelay = new TextBox();
            btnEmergencia = new Button();
            btnDesactivarEmergencia = new Button();
            btnRearmeGeneral = new Button();
            btnSimulacion = new Button();
            grpCintas = new GroupBox();
            pnlCintas = new Panel();
            grpTemperaturas = new GroupBox();
            pnlTemperaturas = new Panel();
            grpVariadores = new GroupBox();
            pnlVariadores = new Panel();
            lblMensaje = new Label();
            stBar = new StatusStrip();
            stConexion = new ToolStripStatusLabel();
            stEmergencia = new ToolStripStatusLabel();
            stSimulacion = new ToolStripStatusLabel();
            stSecuencia = new ToolStripStatusLabel();
            timerLectura = new System.Windows.Forms.Timer(components);
            grpConectar.SuspendLayout();
            grpConfiguracion.SuspendLayout();
            grpLinea.SuspendLayout();
            grpCintas.SuspendLayout();
            grpTemperaturas.SuspendLayout();
            grpVariadores.SuspendLayout();
            stBar.SuspendLayout();
            SuspendLayout();
            //
            // grpConectar
            //
            grpConectar.Controls.Add(label1);
            grpConectar.Controls.Add(txtIP);
            grpConectar.Controls.Add(label2);
            grpConectar.Controls.Add(txtPort);
            grpConectar.Controls.Add(btnConectar);
            grpConectar.Controls.Add(btnDesconectar);
            grpConectar.Location = new Point(12, 12);
            grpConectar.Name = "grpConectar";
            grpConectar.Size = new Size(512, 58);
            grpConectar.TabIndex = 0;
            grpConectar.TabStop = false;
            grpConectar.Text = "Conectar al PLC";
            //
            // label1
            //
            label1.AutoSize = true;
            label1.Location = new Point(10, 25);
            label1.Name = "label1";
            label1.Size = new Size(75, 15);
            label1.TabIndex = 0;
            label1.Text = "Dirección IP:";
            //
            // txtIP
            //
            txtIP.Location = new Point(90, 22);
            txtIP.Name = "txtIP";
            txtIP.Size = new Size(130, 23);
            txtIP.TabIndex = 1;
            txtIP.Text = "192.168.1.11";
            //
            // label2
            //
            label2.AutoSize = true;
            label2.Location = new Point(230, 25);
            label2.Name = "label2";
            label2.Size = new Size(45, 15);
            label2.TabIndex = 2;
            label2.Text = "Puerto:";
            //
            // txtPort
            //
            txtPort.Location = new Point(280, 22);
            txtPort.Name = "txtPort";
            txtPort.Size = new Size(50, 23);
            txtPort.TabIndex = 3;
            txtPort.Text = "102";
            //
            // btnConectar
            //
            btnConectar.Location = new Point(340, 21);
            btnConectar.Name = "btnConectar";
            btnConectar.Size = new Size(80, 26);
            btnConectar.TabIndex = 4;
            btnConectar.Text = "Conectar";
            btnConectar.UseVisualStyleBackColor = true;
            btnConectar.Click += btnConectar_Click;
            //
            // btnDesconectar
            //
            btnDesconectar.Location = new Point(426, 21);
            btnDesconectar.Name = "btnDesconectar";
            btnDesconectar.Size = new Size(80, 26);
            btnDesconectar.TabIndex = 5;
            btnDesconectar.Text = "Desconectar";
            btnDesconectar.UseVisualStyleBackColor = true;
            btnDesconectar.Click += btnDesconectar_Click;
            //
            // grpConfiguracion
            //
            grpConfiguracion.Controls.Add(btnConfigPlanta);
            grpConfiguracion.Controls.Add(btnEnviarConfig);
            grpConfiguracion.Location = new Point(530, 12);
            grpConfiguracion.Name = "grpConfiguracion";
            grpConfiguracion.Size = new Size(588, 58);
            grpConfiguracion.TabIndex = 1;
            grpConfiguracion.TabStop = false;
            grpConfiguracion.Text = "Configuración";
            //
            // btnConfigPlanta
            //
            btnConfigPlanta.Location = new Point(10, 21);
            btnConfigPlanta.Name = "btnConfigPlanta";
            btnConfigPlanta.Size = new Size(200, 26);
            btnConfigPlanta.TabIndex = 0;
            btnConfigPlanta.Text = "Configuración de planta…";
            btnConfigPlanta.UseVisualStyleBackColor = true;
            btnConfigPlanta.Click += btnConfigPlanta_Click;
            //
            // btnEnviarConfig
            //
            btnEnviarConfig.Location = new Point(216, 21);
            btnEnviarConfig.Name = "btnEnviarConfig";
            btnEnviarConfig.Size = new Size(220, 26);
            btnEnviarConfig.TabIndex = 1;
            btnEnviarConfig.Text = "Enviar configuración al PLC";
            btnEnviarConfig.UseVisualStyleBackColor = true;
            btnEnviarConfig.Click += btnEnviarConfig_Click;
            //
            // grpLinea
            //
            grpLinea.Controls.Add(btnMarchaLinea);
            grpLinea.Controls.Add(btnParadaLinea);
            grpLinea.Controls.Add(label3);
            grpLinea.Controls.Add(txtDelay);
            grpLinea.Controls.Add(btnEmergencia);
            grpLinea.Controls.Add(btnDesactivarEmergencia);
            grpLinea.Controls.Add(btnRearmeGeneral);
            grpLinea.Controls.Add(btnSimulacion);
            grpLinea.Location = new Point(12, 76);
            grpLinea.Name = "grpLinea";
            grpLinea.Size = new Size(1106, 62);
            grpLinea.TabIndex = 2;
            grpLinea.TabStop = false;
            grpLinea.Text = "Línea";
            //
            // btnMarchaLinea
            //
            btnMarchaLinea.Location = new Point(10, 22);
            btnMarchaLinea.Name = "btnMarchaLinea";
            btnMarchaLinea.Size = new Size(100, 28);
            btnMarchaLinea.TabIndex = 0;
            btnMarchaLinea.Text = "Marcha línea";
            btnMarchaLinea.UseVisualStyleBackColor = true;
            btnMarchaLinea.Click += btnMarchaLinea_Click;
            //
            // btnParadaLinea
            //
            btnParadaLinea.Location = new Point(116, 22);
            btnParadaLinea.Name = "btnParadaLinea";
            btnParadaLinea.Size = new Size(100, 28);
            btnParadaLinea.TabIndex = 1;
            btnParadaLinea.Text = "Parada línea";
            btnParadaLinea.UseVisualStyleBackColor = true;
            btnParadaLinea.Click += btnParadaLinea_Click;
            //
            // label3
            //
            label3.AutoSize = true;
            label3.Location = new Point(226, 29);
            label3.Name = "label3";
            label3.Size = new Size(78, 15);
            label3.TabIndex = 2;
            label3.Text = "Retardo (ms):";
            //
            // txtDelay
            //
            txtDelay.Location = new Point(310, 25);
            txtDelay.Name = "txtDelay";
            txtDelay.Size = new Size(60, 23);
            txtDelay.TabIndex = 3;
            txtDelay.Text = "1000";
            //
            // btnEmergencia
            //
            btnEmergencia.Location = new Point(390, 22);
            btnEmergencia.Name = "btnEmergencia";
            btnEmergencia.Size = new Size(130, 28);
            btnEmergencia.TabIndex = 4;
            btnEmergencia.Text = "Activar emergencia";
            btnEmergencia.UseVisualStyleBackColor = true;
            btnEmergencia.Click += btnEmergencia_Click;
            //
            // btnDesactivarEmergencia
            //
            btnDesactivarEmergencia.Location = new Point(526, 22);
            btnDesactivarEmergencia.Name = "btnDesactivarEmergencia";
            btnDesactivarEmergencia.Size = new Size(145, 28);
            btnDesactivarEmergencia.TabIndex = 5;
            btnDesactivarEmergencia.Text = "Desactivar emergencia";
            btnDesactivarEmergencia.UseVisualStyleBackColor = true;
            btnDesactivarEmergencia.Click += btnDesactivarEmergencia_Click;
            //
            // btnRearmeGeneral
            //
            btnRearmeGeneral.Location = new Point(677, 22);
            btnRearmeGeneral.Name = "btnRearmeGeneral";
            btnRearmeGeneral.Size = new Size(115, 28);
            btnRearmeGeneral.TabIndex = 6;
            btnRearmeGeneral.Text = "Rearme general";
            btnRearmeGeneral.UseVisualStyleBackColor = true;
            btnRearmeGeneral.Click += btnRearmeGeneral_Click;
            //
            // btnSimulacion
            //
            btnSimulacion.Location = new Point(798, 22);
            btnSimulacion.Name = "btnSimulacion";
            btnSimulacion.Size = new Size(160, 28);
            btnSimulacion.TabIndex = 7;
            btnSimulacion.Text = "Activar simulación";
            btnSimulacion.UseVisualStyleBackColor = true;
            btnSimulacion.Click += btnSimulacion_Click;
            //
            // grpCintas
            //
            grpCintas.Controls.Add(pnlCintas);
            grpCintas.Location = new Point(12, 144);
            grpCintas.Name = "grpCintas";
            grpCintas.Size = new Size(552, 242);
            grpCintas.TabIndex = 3;
            grpCintas.TabStop = false;
            grpCintas.Text = "Cintas";
            //
            // pnlCintas
            //
            pnlCintas.AutoScroll = true;
            pnlCintas.Location = new Point(6, 22);
            pnlCintas.Name = "pnlCintas";
            pnlCintas.Size = new Size(540, 214);
            pnlCintas.TabIndex = 0;
            //
            // grpTemperaturas
            //
            grpTemperaturas.Controls.Add(pnlTemperaturas);
            grpTemperaturas.Location = new Point(12, 392);
            grpTemperaturas.Name = "grpTemperaturas";
            grpTemperaturas.Size = new Size(552, 242);
            grpTemperaturas.TabIndex = 4;
            grpTemperaturas.TabStop = false;
            grpTemperaturas.Text = "Temperaturas";
            //
            // pnlTemperaturas
            //
            pnlTemperaturas.AutoScroll = true;
            pnlTemperaturas.Location = new Point(6, 22);
            pnlTemperaturas.Name = "pnlTemperaturas";
            pnlTemperaturas.Size = new Size(540, 214);
            pnlTemperaturas.TabIndex = 0;
            //
            // grpVariadores
            //
            grpVariadores.Controls.Add(pnlVariadores);
            grpVariadores.Location = new Point(570, 144);
            grpVariadores.Name = "grpVariadores";
            grpVariadores.Size = new Size(548, 490);
            grpVariadores.TabIndex = 5;
            grpVariadores.TabStop = false;
            grpVariadores.Text = "Variadores";
            //
            // pnlVariadores
            //
            pnlVariadores.AutoScroll = true;
            pnlVariadores.Location = new Point(6, 22);
            pnlVariadores.Name = "pnlVariadores";
            pnlVariadores.Size = new Size(536, 462);
            pnlVariadores.TabIndex = 0;
            //
            // lblMensaje
            //
            lblMensaje.BorderStyle = BorderStyle.Fixed3D;
            lblMensaje.Location = new Point(12, 640);
            lblMensaje.Name = "lblMensaje";
            lblMensaje.Size = new Size(1106, 24);
            lblMensaje.TabIndex = 6;
            lblMensaje.TextAlign = ContentAlignment.MiddleLeft;
            //
            // stBar
            //
            stBar.Items.AddRange(new ToolStripItem[] { stConexion, stEmergencia, stSimulacion, stSecuencia });
            stBar.Location = new Point(0, 670);
            stBar.Name = "stBar";
            stBar.Size = new Size(1130, 22);
            stBar.TabIndex = 7;
            stBar.Text = "statusStrip1";
            //
            // stConexion
            //
            stConexion.Name = "stConexion";
            stConexion.Size = new Size(80, 17);
            stConexion.Text = "Sin conexión";
            //
            // stEmergencia
            //
            stEmergencia.Name = "stEmergencia";
            stEmergencia.Size = new Size(80, 17);
            stEmergencia.Text = "Emergencia: --";
            //
            // stSimulacion
            //
            stSimulacion.Name = "stSimulacion";
            stSimulacion.Size = new Size(80, 17);
            stSimulacion.Text = "--";
            //
            // stSecuencia
            //
            stSecuencia.Name = "stSecuencia";
            stSecuencia.Size = new Size(80, 17);
            stSecuencia.Text = "--";
            //
            // timerLectura
            //
            timerLectura.Interval = 500;
            timerLectura.Tick += timerLectura_Tick;
            //
            // Form1
            //
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1130, 692);
            Controls.Add(grpConectar);
            Controls.Add(grpConfiguracion);
            Controls.Add(grpLinea);
            Controls.Add(grpCintas);
            Controls.Add(grpTemperaturas);
            Controls.Add(grpVariadores);
            Controls.Add(lblMensaje);
            Controls.Add(stBar);
            Name = "Form1";
            Text = "Control de Cintas Transportadoras con PLC";
            FormClosing += Form1_FormClosing;
            grpConectar.ResumeLayout(false);
            grpConectar.PerformLayout();
            grpConfiguracion.ResumeLayout(false);
            grpLinea.ResumeLayout(false);
            grpLinea.PerformLayout();
            grpCintas.ResumeLayout(false);
            grpTemperaturas.ResumeLayout(false);
            grpVariadores.ResumeLayout(false);
            stBar.ResumeLayout(false);
            stBar.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private GroupBox grpConectar;
        private Label label1;
        private TextBox txtIP;
        private Label label2;
        private TextBox txtPort;
        private Button btnConectar;
        private Button btnDesconectar;
        private GroupBox grpConfiguracion;
        private Button btnConfigPlanta;
        private Button btnEnviarConfig;
        private GroupBox grpLinea;
        private Button btnMarchaLinea;
        private Button btnParadaLinea;
        private Label label3;
        private TextBox txtDelay;
        private Button btnEmergencia;
        private Button btnDesactivarEmergencia;
        private Button btnRearmeGeneral;
        private Button btnSimulacion;
        private GroupBox grpCintas;
        private Panel pnlCintas;
        private GroupBox grpTemperaturas;
        private Panel pnlTemperaturas;
        private GroupBox grpVariadores;
        private Panel pnlVariadores;
        private Label lblMensaje;
        private StatusStrip stBar;
        private ToolStripStatusLabel stConexion;
        private ToolStripStatusLabel stEmergencia;
        private ToolStripStatusLabel stSimulacion;
        private ToolStripStatusLabel stSecuencia;
        private System.Windows.Forms.Timer timerLectura;
    }
}
