namespace ControlCintasPLC.Controles
{
    partial class TemperaturaControl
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
            lblValor = new Label();
            pbValor = new ProgressBar();
            lblEstado = new Label();
            lblLimites = new Label();
            nudSimulado = new NumericUpDown();
            btnSimular = new Button();
            btnRotura = new Button();
            ((System.ComponentModel.ISupportInitialize)nudSimulado).BeginInit();
            SuspendLayout();
            //
            // lblNombre
            //
            lblNombre.AutoEllipsis = true;
            lblNombre.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblNombre.Location = new Point(6, 6);
            lblNombre.Name = "lblNombre";
            lblNombre.Size = new Size(170, 24);
            lblNombre.TabIndex = 0;
            lblNombre.Text = "Temperatura";
            lblNombre.TextAlign = ContentAlignment.MiddleLeft;
            //
            // lblValor
            //
            lblValor.BorderStyle = BorderStyle.FixedSingle;
            lblValor.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblValor.Location = new Point(180, 6);
            lblValor.Name = "lblValor";
            lblValor.Size = new Size(86, 24);
            lblValor.TabIndex = 1;
            lblValor.Text = "--";
            lblValor.TextAlign = ContentAlignment.MiddleCenter;
            //
            // pbValor
            //
            pbValor.Location = new Point(270, 6);
            pbValor.Name = "pbValor";
            pbValor.Size = new Size(100, 24);
            pbValor.TabIndex = 2;
            //
            // lblEstado
            //
            lblEstado.BorderStyle = BorderStyle.FixedSingle;
            lblEstado.Location = new Point(374, 6);
            lblEstado.Name = "lblEstado";
            lblEstado.Size = new Size(138, 24);
            lblEstado.TabIndex = 3;
            lblEstado.Text = "--";
            lblEstado.TextAlign = ContentAlignment.MiddleCenter;
            //
            // lblLimites
            //
            lblLimites.Location = new Point(6, 37);
            lblLimites.Name = "lblLimites";
            lblLimites.Size = new Size(300, 24);
            lblLimites.TabIndex = 4;
            lblLimites.Text = "--";
            lblLimites.TextAlign = ContentAlignment.MiddleLeft;
            //
            // nudSimulado
            //
            nudSimulado.DecimalPlaces = 1;
            nudSimulado.Location = new Point(312, 38);
            nudSimulado.Maximum = new decimal(new int[] { 32766, 0, 0, 65536 });
            nudSimulado.Minimum = new decimal(new int[] { 32768, 0, 0, -2147418112 });
            nudSimulado.Name = "nudSimulado";
            nudSimulado.Size = new Size(62, 23);
            nudSimulado.TabIndex = 5;
            nudSimulado.Value = new decimal(new int[] { 25, 0, 0, 0 });
            //
            // btnSimular
            //
            btnSimular.Location = new Point(378, 36);
            btnSimular.Name = "btnSimular";
            btnSimular.Size = new Size(70, 26);
            btnSimular.TabIndex = 6;
            btnSimular.Text = "Simular";
            btnSimular.UseVisualStyleBackColor = true;
            btnSimular.Click += btnSimular_Click;
            //
            // btnRotura
            //
            btnRotura.Location = new Point(452, 36);
            btnRotura.Name = "btnRotura";
            btnRotura.Size = new Size(60, 26);
            btnRotura.TabIndex = 7;
            btnRotura.Text = "Rotura";
            btnRotura.UseVisualStyleBackColor = true;
            btnRotura.Click += btnRotura_Click;
            //
            // TemperaturaControl
            //
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BorderStyle = BorderStyle.FixedSingle;
            Controls.Add(lblNombre);
            Controls.Add(lblValor);
            Controls.Add(pbValor);
            Controls.Add(lblEstado);
            Controls.Add(lblLimites);
            Controls.Add(nudSimulado);
            Controls.Add(btnSimular);
            Controls.Add(btnRotura);
            Name = "TemperaturaControl";
            Size = new Size(518, 68);
            ((System.ComponentModel.ISupportInitialize)nudSimulado).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Label lblNombre;
        private Label lblValor;
        private ProgressBar pbValor;
        private Label lblEstado;
        private Label lblLimites;
        private NumericUpDown nudSimulado;
        private Button btnSimular;
        private Button btnRotura;
    }
}
