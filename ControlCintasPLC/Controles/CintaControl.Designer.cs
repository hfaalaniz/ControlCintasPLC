namespace ControlCintasPLC.Controles
{
    partial class CintaControl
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

        #region Component Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            lblNombre = new Label();
            lblEstado = new Label();
            lblSensor = new Label();
            lblStart = new Label();
            lblStop = new Label();
            lblContador = new Label();
            btnMarcha = new Button();
            btnParo = new Button();
            btnRearmar = new Button();
            btnSensor = new Button();
            SuspendLayout();
            //
            // lblNombre
            //
            lblNombre.AutoEllipsis = true;
            lblNombre.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblNombre.Location = new Point(6, 6);
            lblNombre.Name = "lblNombre";
            lblNombre.Size = new Size(150, 24);
            lblNombre.TabIndex = 0;
            lblNombre.Text = "Cinta";
            lblNombre.TextAlign = ContentAlignment.MiddleLeft;
            //
            // lblEstado
            //
            lblEstado.BorderStyle = BorderStyle.FixedSingle;
            lblEstado.Location = new Point(160, 6);
            lblEstado.Name = "lblEstado";
            lblEstado.Size = new Size(220, 24);
            lblEstado.TabIndex = 1;
            lblEstado.Text = "--";
            lblEstado.TextAlign = ContentAlignment.MiddleCenter;
            //
            // lblSensor
            //
            lblSensor.BorderStyle = BorderStyle.FixedSingle;
            lblSensor.Location = new Point(6, 37);
            lblSensor.Name = "lblSensor";
            lblSensor.Size = new Size(60, 24);
            lblSensor.TabIndex = 2;
            lblSensor.Text = "Sensor";
            lblSensor.TextAlign = ContentAlignment.MiddleCenter;
            //
            // lblStart
            //
            lblStart.BorderStyle = BorderStyle.FixedSingle;
            lblStart.Location = new Point(70, 37);
            lblStart.Name = "lblStart";
            lblStart.Size = new Size(55, 24);
            lblStart.TabIndex = 3;
            lblStart.Text = "Start";
            lblStart.TextAlign = ContentAlignment.MiddleCenter;
            //
            // lblStop
            //
            lblStop.BorderStyle = BorderStyle.FixedSingle;
            lblStop.Location = new Point(129, 37);
            lblStop.Name = "lblStop";
            lblStop.Size = new Size(55, 24);
            lblStop.TabIndex = 4;
            lblStop.Text = "Stop";
            lblStop.TextAlign = ContentAlignment.MiddleCenter;
            //
            // lblContador
            //
            lblContador.Location = new Point(386, 6);
            lblContador.Name = "lblContador";
            lblContador.Size = new Size(126, 24);
            lblContador.TabIndex = 5;
            lblContador.Text = "Piezas: --";
            lblContador.TextAlign = ContentAlignment.MiddleLeft;
            //
            // btnMarcha
            //
            btnMarcha.Location = new Point(190, 36);
            btnMarcha.Name = "btnMarcha";
            btnMarcha.Size = new Size(70, 26);
            btnMarcha.TabIndex = 6;
            btnMarcha.Text = "Marcha";
            btnMarcha.UseVisualStyleBackColor = true;
            btnMarcha.Click += btnMarcha_Click;
            //
            // btnParo
            //
            btnParo.Location = new Point(264, 36);
            btnParo.Name = "btnParo";
            btnParo.Size = new Size(70, 26);
            btnParo.TabIndex = 7;
            btnParo.Text = "Paro";
            btnParo.UseVisualStyleBackColor = true;
            btnParo.Click += btnParo_Click;
            //
            // btnRearmar
            //
            btnRearmar.Location = new Point(338, 36);
            btnRearmar.Name = "btnRearmar";
            btnRearmar.Size = new Size(75, 26);
            btnRearmar.TabIndex = 8;
            btnRearmar.Text = "Rearmar";
            btnRearmar.UseVisualStyleBackColor = true;
            btnRearmar.Click += btnRearmar_Click;
            //
            // btnSensor
            //
            btnSensor.Location = new Point(417, 36);
            btnSensor.Name = "btnSensor";
            btnSensor.Size = new Size(95, 26);
            btnSensor.TabIndex = 9;
            btnSensor.Text = "Ocupar sensor";
            btnSensor.UseVisualStyleBackColor = true;
            btnSensor.Click += btnSensor_Click;
            //
            // CintaControl
            //
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BorderStyle = BorderStyle.FixedSingle;
            Controls.Add(lblNombre);
            Controls.Add(lblEstado);
            Controls.Add(lblSensor);
            Controls.Add(lblStart);
            Controls.Add(lblStop);
            Controls.Add(lblContador);
            Controls.Add(btnMarcha);
            Controls.Add(btnParo);
            Controls.Add(btnRearmar);
            Controls.Add(btnSensor);
            Name = "CintaControl";
            Size = new Size(518, 68);
            ResumeLayout(false);
        }

        #endregion

        private Label lblNombre;
        private Label lblEstado;
        private Label lblSensor;
        private Label lblStart;
        private Label lblStop;
        private Label lblContador;
        private Button btnMarcha;
        private Button btnParo;
        private Button btnRearmar;
        private Button btnSensor;
    }
}
