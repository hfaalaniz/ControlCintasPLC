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
            btnConectar = new Button();
            txtIP = new TextBox();
            txtPort = new TextBox();
            btnCinta1_ON = new Button();
            btnCinta2_ON = new Button();
            btnCinta3_ON = new Button();
            grpControlCintas = new GroupBox();
            txtDelay = new TextBox();
            label3 = new Label();
            lblCinta3 = new Label();
            lblCinta2 = new Label();
            lblCinta1 = new Label();
            btnMarchaParada = new Button();
            btnAplicarAQ = new Button();
            btnDesactivarEmergencia = new Button();
            btnEmergencia = new Button();
            grpConectar = new GroupBox();
            label2 = new Label();
            label1 = new Label();
            btnDesconectar = new Button();
            timerLectura = new System.Windows.Forms.Timer(components);
            stBar = new StatusStrip();
            stCinta1 = new ToolStripStatusLabel();
            stCinta2 = new ToolStripStatusLabel();
            stCinta3 = new ToolStripStatusLabel();
            lblAI1 = new ToolStripStatusLabel();
            lblAI2 = new ToolStripStatusLabel();
            lblAI3 = new ToolStripStatusLabel();
            lblAI4 = new ToolStripStatusLabel();
            lblEmergencia = new ToolStripStatusLabel();
            btnSensorCinta1 = new Button();
            btnSensorCinta2 = new Button();
            btnSensorCinta3 = new Button();
            groupBox1 = new GroupBox();
            numericUpDownAQ4 = new NumericUpDown();
            numericUpDownAQ3 = new NumericUpDown();
            numericUpDownAQ2 = new NumericUpDown();
            numericUpDownAQ1 = new NumericUpDown();
            grpEntradas = new GroupBox();
            lblI0_0 = new Label();
            lblI0_1 = new Label();
            lblI0_2 = new Label();
            lblI0_3 = new Label();
            lblI0_4 = new Label();
            lblI0_5 = new Label();
            lblI0_6 = new Label();
            lblI0_7 = new Label();
            lblI1_0 = new Label();
            lblI1_1 = new Label();
            lblMensaje = new Label();
            grpControlCintas.SuspendLayout();
            grpConectar.SuspendLayout();
            stBar.SuspendLayout();
            groupBox1.SuspendLayout();
            grpEntradas.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numericUpDownAQ4).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numericUpDownAQ3).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numericUpDownAQ2).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numericUpDownAQ1).BeginInit();
            SuspendLayout();
            // 
            // btnConectar
            // 
            btnConectar.Location = new Point(447, 22);
            btnConectar.Name = "btnConectar";
            btnConectar.Size = new Size(75, 23);
            btnConectar.TabIndex = 0;
            btnConectar.Text = "Conectar";
            btnConectar.UseVisualStyleBackColor = true;
            btnConectar.Click += btnConectar_Click;
            // 
            // txtIP
            // 
            txtIP.Location = new Point(102, 22);
            txtIP.Name = "txtIP";
            txtIP.Size = new Size(148, 23);
            txtIP.TabIndex = 1;
            txtIP.Text = "192.168.1.11";
            // 
            // txtPort
            // 
            txtPort.Location = new Point(321, 22);
            txtPort.Name = "txtPort";
            txtPort.Size = new Size(100, 23);
            txtPort.TabIndex = 2;
            txtPort.Text = "102";
            // 
            // btnCinta1_ON
            // 
            btnCinta1_ON.Location = new Point(8, 46);
            btnCinta1_ON.Name = "btnCinta1_ON";
            btnCinta1_ON.Size = new Size(108, 54);
            btnCinta1_ON.TabIndex = 0;
            btnCinta1_ON.Text = "Encender Cinta 1";
            btnCinta1_ON.UseVisualStyleBackColor = true;
            btnCinta1_ON.Click += btnCinta1_Click;
            // 
            // btnCinta2_ON
            // 
            btnCinta2_ON.Location = new Point(122, 46);
            btnCinta2_ON.Name = "btnCinta2_ON";
            btnCinta2_ON.Size = new Size(108, 54);
            btnCinta2_ON.TabIndex = 0;
            btnCinta2_ON.Text = "Encender Cinta 2";
            btnCinta2_ON.UseVisualStyleBackColor = true;
            btnCinta2_ON.Click += btnCinta2_Click;
            // 
            // btnCinta3_ON
            // 
            btnCinta3_ON.Location = new Point(236, 46);
            btnCinta3_ON.Name = "btnCinta3_ON";
            btnCinta3_ON.Size = new Size(108, 54);
            btnCinta3_ON.TabIndex = 0;
            btnCinta3_ON.Text = "Encender Cinta 3";
            btnCinta3_ON.UseVisualStyleBackColor = true;
            btnCinta3_ON.Click += btnCinta3_Click;
            // 
            // grpControlCintas
            // 
            grpControlCintas.Controls.Add(txtDelay);
            grpControlCintas.Controls.Add(label3);
            grpControlCintas.Controls.Add(lblCinta3);
            grpControlCintas.Controls.Add(lblCinta2);
            grpControlCintas.Controls.Add(lblCinta1);
            grpControlCintas.Controls.Add(btnMarchaParada);
            grpControlCintas.Controls.Add(btnAplicarAQ);
            grpControlCintas.Controls.Add(btnCinta1_ON);
            grpControlCintas.Controls.Add(btnCinta2_ON);
            grpControlCintas.Controls.Add(btnDesactivarEmergencia);
            grpControlCintas.Controls.Add(btnEmergencia);
            grpControlCintas.Controls.Add(btnCinta3_ON);
            grpControlCintas.Location = new Point(12, 81);
            grpControlCintas.Name = "grpControlCintas";
            grpControlCintas.Size = new Size(675, 112);
            grpControlCintas.TabIndex = 3;
            grpControlCintas.TabStop = false;
            grpControlCintas.Text = "Envío de comandos al PLC";
            // 
            // txtDelay
            // 
            txtDelay.Location = new Point(456, 48);
            txtDelay.Name = "txtDelay";
            txtDelay.Size = new Size(48, 23);
            txtDelay.TabIndex = 2;
            txtDelay.Text = "1000";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(456, 25);
            label3.Name = "label3";
            label3.Size = new Size(47, 15);
            label3.TabIndex = 1;
            label3.Text = "Tiempo";
            // 
            // lblCinta3
            // 
            lblCinta3.AutoSize = true;
            lblCinta3.Location = new Point(246, 25);
            lblCinta3.Name = "lblCinta3";
            lblCinta3.Size = new Size(86, 15);
            lblCinta3.TabIndex = 1;
            lblCinta3.Text = "Cinta 3: Parada";
            // 
            // lblCinta2
            // 
            lblCinta2.AutoSize = true;
            lblCinta2.Location = new Point(134, 25);
            lblCinta2.Name = "lblCinta2";
            lblCinta2.Size = new Size(86, 15);
            lblCinta2.TabIndex = 1;
            lblCinta2.Text = "Cinta 2: Parada";
            // 
            // lblCinta1
            // 
            lblCinta1.AutoSize = true;
            lblCinta1.Location = new Point(18, 25);
            lblCinta1.Name = "lblCinta1";
            lblCinta1.Size = new Size(86, 15);
            lblCinta1.TabIndex = 1;
            lblCinta1.Text = "Cinta 1: Parada";
            // 
            // btnMarchaParada
            // 
            btnMarchaParada.Location = new Point(350, 76);
            btnMarchaParada.Name = "btnMarchaParada";
            btnMarchaParada.Size = new Size(100, 24);
            btnMarchaParada.TabIndex = 0;
            btnMarchaParada.Text = "Marcha";
            btnMarchaParada.UseVisualStyleBackColor = true;
            btnMarchaParada.Click += btnMarchaParada_Click;
            // 
            // btnAplicarAQ
            // 
            btnAplicarAQ.Location = new Point(350, 46);
            btnAplicarAQ.Name = "btnAplicarAQ";
            btnAplicarAQ.Size = new Size(100, 24);
            btnAplicarAQ.TabIndex = 0;
            btnAplicarAQ.Text = "Aplicar AQ";
            btnAplicarAQ.UseVisualStyleBackColor = true;
            btnAplicarAQ.Click += btnAplicarAQ_Click;
            // 
            // btnDesactivarEmergencia
            // 
            btnDesactivarEmergencia.BackColor = Color.Red;
            btnDesactivarEmergencia.ForeColor = SystemColors.ControlText;
            btnDesactivarEmergencia.Location = new Point(587, 46);
            btnDesactivarEmergencia.Name = "btnDesactivarEmergencia";
            btnDesactivarEmergencia.Size = new Size(85, 54);
            btnDesactivarEmergencia.TabIndex = 0;
            btnDesactivarEmergencia.Text = "Desactivar Emergencia";
            btnDesactivarEmergencia.UseVisualStyleBackColor = false;
            btnDesactivarEmergencia.Click += btnDesactivarEmergencia_Click;
            // 
            // btnEmergencia
            // 
            btnEmergencia.BackColor = Color.Red;
            btnEmergencia.ForeColor = SystemColors.ControlText;
            btnEmergencia.Location = new Point(507, 46);
            btnEmergencia.Name = "btnEmergencia";
            btnEmergencia.Size = new Size(77, 54);
            btnEmergencia.TabIndex = 0;
            btnEmergencia.Text = "Activar Emergencia";
            btnEmergencia.UseVisualStyleBackColor = false;
            btnEmergencia.Click += btnEmergencia_Click;
            // 
            // grpConectar
            // 
            grpConectar.Controls.Add(txtPort);
            grpConectar.Controls.Add(txtIP);
            grpConectar.Controls.Add(label2);
            grpConectar.Controls.Add(label1);
            grpConectar.Controls.Add(btnDesconectar);
            grpConectar.Controls.Add(btnConectar);
            grpConectar.Location = new Point(12, 12);
            grpConectar.Name = "grpConectar";
            grpConectar.Size = new Size(675, 63);
            grpConectar.TabIndex = 4;
            grpConectar.TabStop = false;
            grpConectar.Text = "Conectar al PLC";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(270, 26);
            label2.Name = "label2";
            label2.Size = new Size(45, 15);
            label2.TabIndex = 1;
            label2.Text = "Puerto:";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(23, 26);
            label1.Name = "label1";
            label1.Size = new Size(73, 15);
            label1.TabIndex = 1;
            label1.Text = "Dirección IP:";
            // 
            // btnDesconectar
            // 
            btnDesconectar.Location = new Point(528, 22);
            btnDesconectar.Name = "btnDesconectar";
            btnDesconectar.Size = new Size(100, 23);
            btnDesconectar.TabIndex = 0;
            btnDesconectar.Text = "Desconectar";
            btnDesconectar.UseVisualStyleBackColor = true;
            btnDesconectar.Click += btnDesconectar_Click;
            // 
            // timerLectura
            // 
            timerLectura.Interval = 500;
            timerLectura.Tick += timerLectura_Tick;
            //
            // stBar
            //
            stBar.Items.AddRange(new ToolStripItem[] { stCinta1, stCinta2, stCinta3, lblAI1, lblAI2, lblAI3, lblAI4, lblEmergencia });
            stBar.Location = new Point(0, 402);
            stBar.Name = "stBar";
            stBar.Size = new Size(693, 22);
            stBar.TabIndex = 5;
            stBar.Text = "statusStrip1";
            // 
            // stCinta1
            // 
            stCinta1.Name = "stCinta1";
            stCinta1.Size = new Size(44, 17);
            stCinta1.Text = "Cinta 1";
            // 
            // stCinta2
            // 
            stCinta2.Name = "stCinta2";
            stCinta2.Size = new Size(44, 17);
            stCinta2.Text = "Cinta 2";
            // 
            // stCinta3
            // 
            stCinta3.Name = "stCinta3";
            stCinta3.Size = new Size(44, 17);
            stCinta3.Text = "Cinta 3";
            // 
            // lblAI1
            // 
            lblAI1.Name = "lblAI1";
            lblAI1.Size = new Size(51, 17);
            lblAI1.Text = "Sensor 1";
            // 
            // lblAI2
            // 
            lblAI2.Name = "lblAI2";
            lblAI2.Size = new Size(51, 17);
            lblAI2.Text = "Sensor 2";
            // 
            // lblAI3
            // 
            lblAI3.Name = "lblAI3";
            lblAI3.Size = new Size(51, 17);
            lblAI3.Text = "Sensor 3";
            // 
            // lblAI4
            // 
            lblAI4.Name = "lblAI4";
            lblAI4.Size = new Size(51, 17);
            lblAI4.Text = "Sensor 4";
            //
            // lblEmergencia
            // 
            lblEmergencia.Name = "lblEmergencia";
            lblEmergencia.Size = new Size(69, 17);
            lblEmergencia.Text = "Emergencia";
            // 
            // btnSensorCinta1
            // 
            btnSensorCinta1.Location = new Point(5, 31);
            btnSensorCinta1.Name = "btnSensorCinta1";
            btnSensorCinta1.Size = new Size(63, 42);
            btnSensorCinta1.TabIndex = 0;
            btnSensorCinta1.Text = "Sensor Cinta 1";
            btnSensorCinta1.UseVisualStyleBackColor = true;
            btnSensorCinta1.Click += btnSensorCinta1_Click;
            // 
            // btnSensorCinta2
            // 
            btnSensorCinta2.Location = new Point(78, 31);
            btnSensorCinta2.Name = "btnSensorCinta2";
            btnSensorCinta2.Size = new Size(60, 42);
            btnSensorCinta2.TabIndex = 0;
            btnSensorCinta2.Text = "Sensor Cinta 2";
            btnSensorCinta2.UseVisualStyleBackColor = true;
            btnSensorCinta2.Click += btnSensorCinta2_Click;
            // 
            // btnSensorCinta3
            // 
            btnSensorCinta3.Location = new Point(144, 31);
            btnSensorCinta3.Name = "btnSensorCinta3";
            btnSensorCinta3.Size = new Size(61, 42);
            btnSensorCinta3.TabIndex = 0;
            btnSensorCinta3.Text = "Sensor Cinta 3";
            btnSensorCinta3.UseVisualStyleBackColor = true;
            btnSensorCinta3.Click += btnSensorCinta3_Click;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(numericUpDownAQ4);
            groupBox1.Controls.Add(numericUpDownAQ3);
            groupBox1.Controls.Add(numericUpDownAQ2);
            groupBox1.Controls.Add(numericUpDownAQ1);
            groupBox1.Controls.Add(btnSensorCinta3);
            groupBox1.Controls.Add(btnSensorCinta2);
            groupBox1.Controls.Add(btnSensorCinta1);
            groupBox1.Location = new Point(12, 199);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(675, 89);
            groupBox1.TabIndex = 3;
            groupBox1.TabStop = false;
            groupBox1.Text = "Envío de comandos al PLC";
            // 
            // numericUpDownAQ4
            // 
            numericUpDownAQ4.Location = new Point(484, 43);
            numericUpDownAQ4.Maximum = new decimal(new int[] { 27648, 0, 0, 0 });
            numericUpDownAQ4.Name = "numericUpDownAQ4";
            numericUpDownAQ4.Size = new Size(85, 23);
            numericUpDownAQ4.TabIndex = 1;
            // 
            // numericUpDownAQ3
            // 
            numericUpDownAQ3.Location = new Point(393, 43);
            numericUpDownAQ3.Maximum = new decimal(new int[] { 27648, 0, 0, 0 });
            numericUpDownAQ3.Name = "numericUpDownAQ3";
            numericUpDownAQ3.Size = new Size(85, 23);
            numericUpDownAQ3.TabIndex = 1;
            // 
            // numericUpDownAQ2
            // 
            numericUpDownAQ2.Location = new Point(302, 43);
            numericUpDownAQ2.Maximum = new decimal(new int[] { 27648, 0, 0, 0 });
            numericUpDownAQ2.Name = "numericUpDownAQ2";
            numericUpDownAQ2.Size = new Size(85, 23);
            numericUpDownAQ2.TabIndex = 1;
            // 
            // numericUpDownAQ1
            // 
            numericUpDownAQ1.Location = new Point(211, 43);
            numericUpDownAQ1.Maximum = new decimal(new int[] { 27648, 0, 0, 0 });
            numericUpDownAQ1.Name = "numericUpDownAQ1";
            numericUpDownAQ1.Size = new Size(85, 23);
            numericUpDownAQ1.TabIndex = 1;
            //
            // grpEntradas
            //
            grpEntradas.Controls.Add(lblI0_0);
            grpEntradas.Controls.Add(lblI0_1);
            grpEntradas.Controls.Add(lblI0_2);
            grpEntradas.Controls.Add(lblI0_3);
            grpEntradas.Controls.Add(lblI0_4);
            grpEntradas.Controls.Add(lblI0_5);
            grpEntradas.Controls.Add(lblI0_6);
            grpEntradas.Controls.Add(lblI0_7);
            grpEntradas.Controls.Add(lblI1_0);
            grpEntradas.Controls.Add(lblI1_1);
            grpEntradas.Location = new Point(12, 294);
            grpEntradas.Name = "grpEntradas";
            grpEntradas.Size = new Size(675, 78);
            grpEntradas.TabIndex = 6;
            grpEntradas.TabStop = false;
            grpEntradas.Text = "Entradas digitales";
            //
            // lblI0_0
            //
            lblI0_0.BorderStyle = BorderStyle.FixedSingle;
            lblI0_0.Location = new Point(8, 22);
            lblI0_0.Name = "lblI0_0";
            lblI0_0.Size = new Size(127, 22);
            lblI0_0.TabIndex = 0;
            lblI0_0.Text = "I0.0 Start Cinta 1";
            lblI0_0.TextAlign = ContentAlignment.MiddleLeft;
            //
            // lblI0_1
            //
            lblI0_1.BorderStyle = BorderStyle.FixedSingle;
            lblI0_1.Location = new Point(8, 48);
            lblI0_1.Name = "lblI0_1";
            lblI0_1.Size = new Size(127, 22);
            lblI0_1.TabIndex = 1;
            lblI0_1.Text = "I0.1 Stop Cinta 1";
            lblI0_1.TextAlign = ContentAlignment.MiddleLeft;
            //
            // lblI0_2
            //
            lblI0_2.BorderStyle = BorderStyle.FixedSingle;
            lblI0_2.Location = new Point(141, 22);
            lblI0_2.Name = "lblI0_2";
            lblI0_2.Size = new Size(127, 22);
            lblI0_2.TabIndex = 2;
            lblI0_2.Text = "I0.2 Start Cinta 2";
            lblI0_2.TextAlign = ContentAlignment.MiddleLeft;
            //
            // lblI0_3
            //
            lblI0_3.BorderStyle = BorderStyle.FixedSingle;
            lblI0_3.Location = new Point(141, 48);
            lblI0_3.Name = "lblI0_3";
            lblI0_3.Size = new Size(127, 22);
            lblI0_3.TabIndex = 3;
            lblI0_3.Text = "I0.3 Stop Cinta 2";
            lblI0_3.TextAlign = ContentAlignment.MiddleLeft;
            //
            // lblI0_4
            //
            lblI0_4.BorderStyle = BorderStyle.FixedSingle;
            lblI0_4.Location = new Point(274, 22);
            lblI0_4.Name = "lblI0_4";
            lblI0_4.Size = new Size(127, 22);
            lblI0_4.TabIndex = 4;
            lblI0_4.Text = "I0.4 Start Cinta 3";
            lblI0_4.TextAlign = ContentAlignment.MiddleLeft;
            //
            // lblI0_5
            //
            lblI0_5.BorderStyle = BorderStyle.FixedSingle;
            lblI0_5.Location = new Point(274, 48);
            lblI0_5.Name = "lblI0_5";
            lblI0_5.Size = new Size(127, 22);
            lblI0_5.TabIndex = 5;
            lblI0_5.Text = "I0.5 Stop Cinta 3";
            lblI0_5.TextAlign = ContentAlignment.MiddleLeft;
            //
            // lblI0_6
            //
            lblI0_6.BorderStyle = BorderStyle.FixedSingle;
            lblI0_6.Location = new Point(407, 22);
            lblI0_6.Name = "lblI0_6";
            lblI0_6.Size = new Size(127, 22);
            lblI0_6.TabIndex = 6;
            lblI0_6.Text = "I0.6 Sensor Cinta 1";
            lblI0_6.TextAlign = ContentAlignment.MiddleLeft;
            //
            // lblI0_7
            //
            lblI0_7.BorderStyle = BorderStyle.FixedSingle;
            lblI0_7.Location = new Point(407, 48);
            lblI0_7.Name = "lblI0_7";
            lblI0_7.Size = new Size(127, 22);
            lblI0_7.TabIndex = 7;
            lblI0_7.Text = "I0.7 Sensor Cinta 2";
            lblI0_7.TextAlign = ContentAlignment.MiddleLeft;
            //
            // lblI1_0
            //
            lblI1_0.BorderStyle = BorderStyle.FixedSingle;
            lblI1_0.Location = new Point(540, 22);
            lblI1_0.Name = "lblI1_0";
            lblI1_0.Size = new Size(127, 22);
            lblI1_0.TabIndex = 8;
            lblI1_0.Text = "I1.0 Sensor Cinta 3";
            lblI1_0.TextAlign = ContentAlignment.MiddleLeft;
            //
            // lblI1_1
            //
            lblI1_1.BorderStyle = BorderStyle.FixedSingle;
            lblI1_1.Location = new Point(540, 48);
            lblI1_1.Name = "lblI1_1";
            lblI1_1.Size = new Size(127, 22);
            lblI1_1.TabIndex = 9;
            lblI1_1.Text = "I1.1 Emergencia";
            lblI1_1.TextAlign = ContentAlignment.MiddleLeft;
            //
            // lblMensaje
            //
            lblMensaje.BorderStyle = BorderStyle.Fixed3D;
            lblMensaje.Location = new Point(12, 377);
            lblMensaje.Name = "lblMensaje";
            lblMensaje.Size = new Size(675, 22);
            lblMensaje.TabIndex = 7;
            lblMensaje.TextAlign = ContentAlignment.MiddleLeft;
            //
            // Form1
            //
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(693, 424);
            Controls.Add(lblMensaje);
            Controls.Add(grpEntradas);
            Controls.Add(stBar);
            Controls.Add(grpConectar);
            Controls.Add(groupBox1);
            Controls.Add(grpControlCintas);
            Name = "Form1";
            Text = "Control de Cintas Transportadoras con PLC";
            FormClosing += Form1_FormClosing;
            grpControlCintas.ResumeLayout(false);
            grpControlCintas.PerformLayout();
            grpConectar.ResumeLayout(false);
            grpConectar.PerformLayout();
            stBar.ResumeLayout(false);
            stBar.PerformLayout();
            groupBox1.ResumeLayout(false);
            grpEntradas.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)numericUpDownAQ4).EndInit();
            ((System.ComponentModel.ISupportInitialize)numericUpDownAQ3).EndInit();
            ((System.ComponentModel.ISupportInitialize)numericUpDownAQ2).EndInit();
            ((System.ComponentModel.ISupportInitialize)numericUpDownAQ1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnConectar;
        private TextBox txtIP;
        private TextBox txtPort;
        private Button btnCinta1_ON;
        private Button btnCinta2_ON;
        private Button btnCinta3_ON;
        private GroupBox grpControlCintas;
        private Label lblCinta3;
        private Label lblCinta2;
        private Label lblCinta1;
        private GroupBox grpConectar;
        private Label label2;
        private Label label1;
        private Button btnDesconectar;
        private System.Windows.Forms.Timer timerLectura;
        private Button btnEmergencia;
        private Button btnAplicarAQ;
        private StatusStrip stBar;
        private ToolStripStatusLabel stCinta1;
        private ToolStripStatusLabel stCinta2;
        private ToolStripStatusLabel stCinta3;
        private Button btnDesactivarEmergencia;
        private ToolStripStatusLabel lblAI1;
        private ToolStripStatusLabel lblAI2;
        private ToolStripStatusLabel lblAI3;
        private ToolStripStatusLabel lblAI4;
        private ToolStripStatusLabel lblEmergencia;
        private Button btnSensorCinta1;
        private Button btnSensorCinta2;
        private Button btnSensorCinta3;
        private GroupBox groupBox1;
        private TextBox txtDelay;
        private Label label3;
        private Button btnMarchaParada;
        private NumericUpDown numericUpDownAQ4;
        private NumericUpDown numericUpDownAQ3;
        private NumericUpDown numericUpDownAQ2;
        private NumericUpDown numericUpDownAQ1;
        private GroupBox grpEntradas;
        private Label lblI0_0;
        private Label lblI0_1;
        private Label lblI0_2;
        private Label lblI0_3;
        private Label lblI0_4;
        private Label lblI0_5;
        private Label lblI0_6;
        private Label lblI0_7;
        private Label lblI1_0;
        private Label lblI1_1;
        private Label lblMensaje;
    }
}
