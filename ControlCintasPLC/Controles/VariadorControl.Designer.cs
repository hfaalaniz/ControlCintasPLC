namespace ControlCintasPLC.Controles
{
    partial class VariadorControl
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
            lblCinta = new Label();
            lblEstado = new Label();
            lblHz = new Label();
            lblSentido = new Label();
            lblConsigna = new Label();
            nudConsigna = new NumericUpDown();
            btnAplicarConsigna = new Button();
            btnSentido = new Button();
            btnFalloSimulado = new Button();
            lblAvisoSentido = new Label();
            ((System.ComponentModel.ISupportInitialize)nudConsigna).BeginInit();
            SuspendLayout();
            //
            // lblNombre
            //
            lblNombre.AutoEllipsis = true;
            lblNombre.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblNombre.Location = new Point(6, 6);
            lblNombre.Name = "lblNombre";
            lblNombre.Size = new Size(250, 20);
            lblNombre.TabIndex = 0;
            lblNombre.Text = "Variador";
            lblNombre.TextAlign = ContentAlignment.MiddleLeft;
            //
            // lblCinta
            //
            lblCinta.Location = new Point(262, 6);
            lblCinta.Name = "lblCinta";
            lblCinta.Size = new Size(247, 20);
            lblCinta.TabIndex = 1;
            lblCinta.Text = "--";
            lblCinta.TextAlign = ContentAlignment.MiddleLeft;
            //
            // lblEstado
            //
            lblEstado.BorderStyle = BorderStyle.FixedSingle;
            lblEstado.Location = new Point(6, 30);
            lblEstado.Name = "lblEstado";
            lblEstado.Size = new Size(140, 26);
            lblEstado.TabIndex = 2;
            lblEstado.Text = "--";
            lblEstado.TextAlign = ContentAlignment.MiddleCenter;
            //
            // lblHz
            //
            lblHz.BorderStyle = BorderStyle.FixedSingle;
            lblHz.Location = new Point(152, 30);
            lblHz.Name = "lblHz";
            lblHz.Size = new Size(180, 26);
            lblHz.TabIndex = 3;
            lblHz.Text = "--";
            lblHz.TextAlign = ContentAlignment.MiddleCenter;
            //
            // lblSentido
            //
            lblSentido.BorderStyle = BorderStyle.FixedSingle;
            lblSentido.Location = new Point(338, 30);
            lblSentido.Name = "lblSentido";
            lblSentido.Size = new Size(171, 26);
            lblSentido.TabIndex = 4;
            lblSentido.Text = "--";
            lblSentido.TextAlign = ContentAlignment.MiddleCenter;
            //
            // lblConsigna
            //
            lblConsigna.AutoSize = true;
            lblConsigna.Location = new Point(6, 67);
            lblConsigna.Name = "lblConsigna";
            lblConsigna.Size = new Size(85, 15);
            lblConsigna.TabIndex = 5;
            lblConsigna.Text = "Consigna (Hz):";
            //
            // nudConsigna
            //
            nudConsigna.DecimalPlaces = 1;
            nudConsigna.Location = new Point(97, 64);
            nudConsigna.Maximum = new decimal(new int[] { 400, 0, 0, 0 });
            nudConsigna.Name = "nudConsigna";
            nudConsigna.Size = new Size(70, 23);
            nudConsigna.TabIndex = 6;
            //
            // btnAplicarConsigna
            //
            btnAplicarConsigna.Location = new Point(173, 63);
            btnAplicarConsigna.Name = "btnAplicarConsigna";
            btnAplicarConsigna.Size = new Size(75, 26);
            btnAplicarConsigna.TabIndex = 7;
            btnAplicarConsigna.Text = "Aplicar";
            btnAplicarConsigna.UseVisualStyleBackColor = true;
            btnAplicarConsigna.Click += btnAplicarConsigna_Click;
            //
            // btnSentido
            //
            btnSentido.Location = new Point(262, 63);
            btnSentido.Name = "btnSentido";
            btnSentido.Size = new Size(130, 26);
            btnSentido.TabIndex = 8;
            btnSentido.Text = "Pedir inverso";
            btnSentido.UseVisualStyleBackColor = true;
            btnSentido.Click += btnSentido_Click;
            //
            // btnFalloSimulado
            //
            btnFalloSimulado.Location = new Point(398, 63);
            btnFalloSimulado.Name = "btnFalloSimulado";
            btnFalloSimulado.Size = new Size(111, 26);
            btnFalloSimulado.TabIndex = 9;
            btnFalloSimulado.Text = "Simular fallo";
            btnFalloSimulado.UseVisualStyleBackColor = true;
            btnFalloSimulado.Click += btnFalloSimulado_Click;
            //
            // lblAvisoSentido
            //
            lblAvisoSentido.Location = new Point(6, 94);
            lblAvisoSentido.Name = "lblAvisoSentido";
            lblAvisoSentido.Size = new Size(503, 20);
            lblAvisoSentido.TabIndex = 10;
            lblAvisoSentido.TextAlign = ContentAlignment.MiddleLeft;
            //
            // VariadorControl
            //
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BorderStyle = BorderStyle.FixedSingle;
            Controls.Add(lblNombre);
            Controls.Add(lblCinta);
            Controls.Add(lblEstado);
            Controls.Add(lblHz);
            Controls.Add(lblSentido);
            Controls.Add(lblConsigna);
            Controls.Add(nudConsigna);
            Controls.Add(btnAplicarConsigna);
            Controls.Add(btnSentido);
            Controls.Add(btnFalloSimulado);
            Controls.Add(lblAvisoSentido);
            Name = "VariadorControl";
            Size = new Size(518, 120);
            ((System.ComponentModel.ISupportInitialize)nudConsigna).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblNombre;
        private Label lblCinta;
        private Label lblEstado;
        private Label lblHz;
        private Label lblSentido;
        private Label lblConsigna;
        private NumericUpDown nudConsigna;
        private Button btnAplicarConsigna;
        private Button btnSentido;
        private Button btnFalloSimulado;
        private Label lblAvisoSentido;
    }
}
