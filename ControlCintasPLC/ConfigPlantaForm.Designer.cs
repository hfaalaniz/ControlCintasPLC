namespace ControlCintasPLC
{
    partial class ConfigPlantaForm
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
            grpDb = new GroupBox();
            lblDbGeneral = new Label();
            nudDbGeneral = new NumericUpDown();
            lblDbCintas = new Label();
            nudDbCintas = new NumericUpDown();
            lblDbTemperaturas = new Label();
            nudDbTemperaturas = new NumericUpDown();
            lblDbVariadores = new Label();
            nudDbVariadores = new NumericUpDown();
            tabElementos = new TabControl();
            tabCintas = new TabPage();
            dgvCintas = new DataGridView();
            colCintaN = new DataGridViewTextBoxColumn();
            colCintaNombre = new DataGridViewTextBoxColumn();
            colCintaHabilitada = new DataGridViewCheckBoxColumn();
            colCintaAtasco = new DataGridViewTextBoxColumn();
            btnAgregarCinta = new Button();
            btnQuitarCinta = new Button();
            tabTemperaturas = new TabPage();
            dgvTemperaturas = new DataGridView();
            colTempN = new DataGridViewTextBoxColumn();
            colTempNombre = new DataGridViewTextBoxColumn();
            colTempHabilitado = new DataGridViewCheckBoxColumn();
            colTempAviso = new DataGridViewTextBoxColumn();
            colTempDisparo = new DataGridViewTextBoxColumn();
            colTempCinta = new DataGridViewTextBoxColumn();
            btnAgregarTemperatura = new Button();
            btnQuitarTemperatura = new Button();
            lblNotaTemperaturas = new Label();
            tabVariadores = new TabPage();
            dgvVariadores = new DataGridView();
            colVfdN = new DataGridViewTextBoxColumn();
            colVfdNombre = new DataGridViewTextBoxColumn();
            colVfdConsigna = new DataGridViewTextBoxColumn();
            colVfdFrecMax = new DataGridViewTextBoxColumn();
            colVfdRampa = new DataGridViewTextBoxColumn();
            btnAgregarVariador = new Button();
            btnQuitarVariador = new Button();
            lblNotaVariadores = new Label();
            lblErrores = new Label();
            btnAceptar = new Button();
            btnCancelar = new Button();
            grpDb.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nudDbGeneral).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudDbCintas).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudDbTemperaturas).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudDbVariadores).BeginInit();
            tabElementos.SuspendLayout();
            tabCintas.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvCintas).BeginInit();
            tabTemperaturas.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvTemperaturas).BeginInit();
            tabVariadores.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvVariadores).BeginInit();
            SuspendLayout();
            //
            // grpDb
            //
            grpDb.Controls.Add(lblDbGeneral);
            grpDb.Controls.Add(nudDbGeneral);
            grpDb.Controls.Add(lblDbCintas);
            grpDb.Controls.Add(nudDbCintas);
            grpDb.Controls.Add(lblDbTemperaturas);
            grpDb.Controls.Add(nudDbTemperaturas);
            grpDb.Controls.Add(lblDbVariadores);
            grpDb.Controls.Add(nudDbVariadores);
            grpDb.Location = new Point(12, 12);
            grpDb.Name = "grpDb";
            grpDb.Size = new Size(696, 58);
            grpDb.TabIndex = 0;
            grpDb.TabStop = false;
            grpDb.Text = "Números de DB en el PLC";
            //
            // lblDbGeneral
            //
            lblDbGeneral.AutoSize = true;
            lblDbGeneral.Location = new Point(10, 25);
            lblDbGeneral.Name = "lblDbGeneral";
            lblDbGeneral.Size = new Size(50, 15);
            lblDbGeneral.TabIndex = 0;
            lblDbGeneral.Text = "General:";
            //
            // nudDbGeneral
            //
            nudDbGeneral.Location = new Point(70, 22);
            nudDbGeneral.Maximum = new decimal(new int[] { 65535, 0, 0, 0 });
            nudDbGeneral.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            nudDbGeneral.Name = "nudDbGeneral";
            nudDbGeneral.Size = new Size(70, 23);
            nudDbGeneral.TabIndex = 1;
            nudDbGeneral.Value = new decimal(new int[] { 10, 0, 0, 0 });
            //
            // lblDbCintas
            //
            lblDbCintas.AutoSize = true;
            lblDbCintas.Location = new Point(160, 25);
            lblDbCintas.Name = "lblDbCintas";
            lblDbCintas.Size = new Size(43, 15);
            lblDbCintas.TabIndex = 2;
            lblDbCintas.Text = "Cintas:";
            //
            // nudDbCintas
            //
            nudDbCintas.Location = new Point(215, 22);
            nudDbCintas.Maximum = new decimal(new int[] { 65535, 0, 0, 0 });
            nudDbCintas.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            nudDbCintas.Name = "nudDbCintas";
            nudDbCintas.Size = new Size(70, 23);
            nudDbCintas.TabIndex = 3;
            nudDbCintas.Value = new decimal(new int[] { 11, 0, 0, 0 });
            //
            // lblDbTemperaturas
            //
            lblDbTemperaturas.AutoSize = true;
            lblDbTemperaturas.Location = new Point(305, 25);
            lblDbTemperaturas.Name = "lblDbTemperaturas";
            lblDbTemperaturas.Size = new Size(83, 15);
            lblDbTemperaturas.TabIndex = 4;
            lblDbTemperaturas.Text = "Temperaturas:";
            //
            // nudDbTemperaturas
            //
            nudDbTemperaturas.Location = new Point(395, 22);
            nudDbTemperaturas.Maximum = new decimal(new int[] { 65535, 0, 0, 0 });
            nudDbTemperaturas.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            nudDbTemperaturas.Name = "nudDbTemperaturas";
            nudDbTemperaturas.Size = new Size(70, 23);
            nudDbTemperaturas.TabIndex = 5;
            nudDbTemperaturas.Value = new decimal(new int[] { 12, 0, 0, 0 });
            //
            // lblDbVariadores
            //
            lblDbVariadores.AutoSize = true;
            lblDbVariadores.Location = new Point(485, 25);
            lblDbVariadores.Name = "lblDbVariadores";
            lblDbVariadores.Size = new Size(66, 15);
            lblDbVariadores.TabIndex = 6;
            lblDbVariadores.Text = "Variadores:";
            //
            // nudDbVariadores
            //
            nudDbVariadores.Location = new Point(560, 22);
            nudDbVariadores.Maximum = new decimal(new int[] { 65535, 0, 0, 0 });
            nudDbVariadores.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            nudDbVariadores.Name = "nudDbVariadores";
            nudDbVariadores.Size = new Size(70, 23);
            nudDbVariadores.TabIndex = 7;
            nudDbVariadores.Value = new decimal(new int[] { 13, 0, 0, 0 });
            //
            // tabElementos
            //
            tabElementos.Controls.Add(tabCintas);
            tabElementos.Controls.Add(tabTemperaturas);
            tabElementos.Controls.Add(tabVariadores);
            tabElementos.Location = new Point(12, 78);
            tabElementos.Name = "tabElementos";
            tabElementos.SelectedIndex = 0;
            tabElementos.Size = new Size(696, 300);
            tabElementos.TabIndex = 1;
            //
            // tabCintas
            //
            tabCintas.Controls.Add(dgvCintas);
            tabCintas.Controls.Add(btnAgregarCinta);
            tabCintas.Controls.Add(btnQuitarCinta);
            tabCintas.Location = new Point(4, 24);
            tabCintas.Name = "tabCintas";
            tabCintas.Padding = new Padding(3);
            tabCintas.Size = new Size(688, 272);
            tabCintas.TabIndex = 0;
            tabCintas.Text = "Cintas";
            tabCintas.UseVisualStyleBackColor = true;
            //
            // dgvCintas
            //
            dgvCintas.AllowUserToAddRows = false;
            dgvCintas.AllowUserToDeleteRows = false;
            dgvCintas.AllowUserToResizeRows = false;
            dgvCintas.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvCintas.Columns.AddRange(new DataGridViewColumn[] { colCintaN, colCintaNombre, colCintaHabilitada, colCintaAtasco });
            dgvCintas.Location = new Point(6, 6);
            dgvCintas.MultiSelect = false;
            dgvCintas.Name = "dgvCintas";
            dgvCintas.RowHeadersVisible = false;
            dgvCintas.Size = new Size(676, 226);
            dgvCintas.TabIndex = 0;
            //
            // colCintaN
            //
            colCintaN.HeaderText = "N.º";
            colCintaN.Name = "colCintaN";
            colCintaN.ReadOnly = true;
            colCintaN.Width = 45;
            //
            // colCintaNombre
            //
            colCintaNombre.HeaderText = "Nombre";
            colCintaNombre.Name = "colCintaNombre";
            colCintaNombre.Width = 300;
            //
            // colCintaHabilitada
            //
            colCintaHabilitada.HeaderText = "En la secuencia";
            colCintaHabilitada.Name = "colCintaHabilitada";
            colCintaHabilitada.Width = 110;
            //
            // colCintaAtasco
            //
            colCintaAtasco.HeaderText = "Atasco (s, 0 = sin control)";
            colCintaAtasco.Name = "colCintaAtasco";
            colCintaAtasco.Width = 190;
            //
            // btnAgregarCinta
            //
            btnAgregarCinta.Location = new Point(6, 238);
            btnAgregarCinta.Name = "btnAgregarCinta";
            btnAgregarCinta.Size = new Size(100, 26);
            btnAgregarCinta.TabIndex = 1;
            btnAgregarCinta.Text = "Agregar";
            btnAgregarCinta.UseVisualStyleBackColor = true;
            btnAgregarCinta.Click += btnAgregarCinta_Click;
            //
            // btnQuitarCinta
            //
            btnQuitarCinta.Location = new Point(112, 238);
            btnQuitarCinta.Name = "btnQuitarCinta";
            btnQuitarCinta.Size = new Size(100, 26);
            btnQuitarCinta.TabIndex = 2;
            btnQuitarCinta.Text = "Quitar";
            btnQuitarCinta.UseVisualStyleBackColor = true;
            btnQuitarCinta.Click += btnQuitarCinta_Click;
            //
            // tabTemperaturas
            //
            tabTemperaturas.Controls.Add(dgvTemperaturas);
            tabTemperaturas.Controls.Add(btnAgregarTemperatura);
            tabTemperaturas.Controls.Add(btnQuitarTemperatura);
            tabTemperaturas.Controls.Add(lblNotaTemperaturas);
            tabTemperaturas.Location = new Point(4, 24);
            tabTemperaturas.Name = "tabTemperaturas";
            tabTemperaturas.Padding = new Padding(3);
            tabTemperaturas.Size = new Size(688, 272);
            tabTemperaturas.TabIndex = 1;
            tabTemperaturas.Text = "Temperaturas";
            tabTemperaturas.UseVisualStyleBackColor = true;
            //
            // dgvTemperaturas
            //
            dgvTemperaturas.AllowUserToAddRows = false;
            dgvTemperaturas.AllowUserToDeleteRows = false;
            dgvTemperaturas.AllowUserToResizeRows = false;
            dgvTemperaturas.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvTemperaturas.Columns.AddRange(new DataGridViewColumn[] { colTempN, colTempNombre, colTempHabilitado, colTempAviso, colTempDisparo, colTempCinta });
            dgvTemperaturas.Location = new Point(6, 6);
            dgvTemperaturas.MultiSelect = false;
            dgvTemperaturas.Name = "dgvTemperaturas";
            dgvTemperaturas.RowHeadersVisible = false;
            dgvTemperaturas.Size = new Size(676, 226);
            dgvTemperaturas.TabIndex = 0;
            //
            // colTempN
            //
            colTempN.HeaderText = "N.º";
            colTempN.Name = "colTempN";
            colTempN.ReadOnly = true;
            colTempN.Width = 45;
            //
            // colTempNombre
            //
            colTempNombre.HeaderText = "Nombre";
            colTempNombre.Name = "colTempNombre";
            colTempNombre.Width = 220;
            //
            // colTempHabilitado
            //
            colTempHabilitado.HeaderText = "En uso";
            colTempHabilitado.Name = "colTempHabilitado";
            colTempHabilitado.Width = 65;
            //
            // colTempAviso
            //
            colTempAviso.HeaderText = "Aviso (°C)";
            colTempAviso.Name = "colTempAviso";
            colTempAviso.Width = 95;
            //
            // colTempDisparo
            //
            colTempDisparo.HeaderText = "Disparo (°C)";
            colTempDisparo.Name = "colTempDisparo";
            colTempDisparo.Width = 95;
            //
            // colTempCinta
            //
            colTempCinta.HeaderText = "Cinta que detiene";
            colTempCinta.Name = "colTempCinta";
            colTempCinta.Width = 130;
            //
            // btnAgregarTemperatura
            //
            btnAgregarTemperatura.Location = new Point(6, 238);
            btnAgregarTemperatura.Name = "btnAgregarTemperatura";
            btnAgregarTemperatura.Size = new Size(100, 26);
            btnAgregarTemperatura.TabIndex = 1;
            btnAgregarTemperatura.Text = "Agregar";
            btnAgregarTemperatura.UseVisualStyleBackColor = true;
            btnAgregarTemperatura.Click += btnAgregarTemperatura_Click;
            //
            // btnQuitarTemperatura
            //
            btnQuitarTemperatura.Location = new Point(112, 238);
            btnQuitarTemperatura.Name = "btnQuitarTemperatura";
            btnQuitarTemperatura.Size = new Size(100, 26);
            btnQuitarTemperatura.TabIndex = 2;
            btnQuitarTemperatura.Text = "Quitar";
            btnQuitarTemperatura.UseVisualStyleBackColor = true;
            btnQuitarTemperatura.Click += btnQuitarTemperatura_Click;
            //
            // lblNotaTemperaturas
            //
            lblNotaTemperaturas.AutoSize = true;
            lblNotaTemperaturas.Location = new Point(230, 244);
            lblNotaTemperaturas.Name = "lblNotaTemperaturas";
            lblNotaTemperaturas.Size = new Size(300, 15);
            lblNotaTemperaturas.TabIndex = 3;
            lblNotaTemperaturas.Text = "Cinta que detiene: 0 = ninguna. El disparo la detiene.";
            //
            // tabVariadores
            //
            tabVariadores.Controls.Add(dgvVariadores);
            tabVariadores.Controls.Add(btnAgregarVariador);
            tabVariadores.Controls.Add(btnQuitarVariador);
            tabVariadores.Controls.Add(lblNotaVariadores);
            tabVariadores.Location = new Point(4, 24);
            tabVariadores.Name = "tabVariadores";
            tabVariadores.Padding = new Padding(3);
            tabVariadores.Size = new Size(688, 272);
            tabVariadores.TabIndex = 2;
            tabVariadores.Text = "Variadores";
            tabVariadores.UseVisualStyleBackColor = true;
            //
            // dgvVariadores
            //
            dgvVariadores.AllowUserToAddRows = false;
            dgvVariadores.AllowUserToDeleteRows = false;
            dgvVariadores.AllowUserToResizeRows = false;
            dgvVariadores.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvVariadores.Columns.AddRange(new DataGridViewColumn[] { colVfdN, colVfdNombre, colVfdConsigna, colVfdFrecMax, colVfdRampa });
            dgvVariadores.Location = new Point(6, 6);
            dgvVariadores.MultiSelect = false;
            dgvVariadores.Name = "dgvVariadores";
            dgvVariadores.RowHeadersVisible = false;
            dgvVariadores.Size = new Size(676, 226);
            dgvVariadores.TabIndex = 0;
            //
            // colVfdN
            //
            colVfdN.HeaderText = "N.º";
            colVfdN.Name = "colVfdN";
            colVfdN.ReadOnly = true;
            colVfdN.Width = 45;
            //
            // colVfdNombre
            //
            colVfdNombre.HeaderText = "Nombre";
            colVfdNombre.Name = "colVfdNombre";
            colVfdNombre.Width = 250;
            //
            // colVfdConsigna
            //
            colVfdConsigna.HeaderText = "Consigna (Hz)";
            colVfdConsigna.Name = "colVfdConsigna";
            colVfdConsigna.Width = 120;
            //
            // colVfdFrecMax
            //
            colVfdFrecMax.HeaderText = "Hz a 20 mA";
            colVfdFrecMax.Name = "colVfdFrecMax";
            colVfdFrecMax.Width = 120;
            //
            // colVfdRampa
            //
            colVfdRampa.HeaderText = "Rampa (s)";
            colVfdRampa.Name = "colVfdRampa";
            colVfdRampa.Width = 120;
            //
            // btnAgregarVariador
            //
            btnAgregarVariador.Location = new Point(6, 238);
            btnAgregarVariador.Name = "btnAgregarVariador";
            btnAgregarVariador.Size = new Size(100, 26);
            btnAgregarVariador.TabIndex = 1;
            btnAgregarVariador.Text = "Agregar";
            btnAgregarVariador.UseVisualStyleBackColor = true;
            btnAgregarVariador.Click += btnAgregarVariador_Click;
            //
            // btnQuitarVariador
            //
            btnQuitarVariador.Location = new Point(112, 238);
            btnQuitarVariador.Name = "btnQuitarVariador";
            btnQuitarVariador.Size = new Size(100, 26);
            btnQuitarVariador.TabIndex = 2;
            btnQuitarVariador.Text = "Quitar";
            btnQuitarVariador.UseVisualStyleBackColor = true;
            btnQuitarVariador.Click += btnQuitarVariador_Click;
            //
            // lblNotaVariadores
            //
            lblNotaVariadores.AutoSize = true;
            lblNotaVariadores.Location = new Point(230, 244);
            lblNotaVariadores.Name = "lblNotaVariadores";
            lblNotaVariadores.Size = new Size(420, 15);
            lblNotaVariadores.TabIndex = 3;
            lblNotaVariadores.Text = "La cinta de cada variador la fija el cableado del PLC. La rampa, igual a la del variador.";
            //
            // lblErrores
            //
            lblErrores.ForeColor = Color.Firebrick;
            lblErrores.Location = new Point(12, 384);
            lblErrores.Name = "lblErrores";
            lblErrores.Size = new Size(696, 46);
            lblErrores.TabIndex = 2;
            //
            // btnAceptar
            //
            btnAceptar.Location = new Point(552, 436);
            btnAceptar.Name = "btnAceptar";
            btnAceptar.Size = new Size(75, 26);
            btnAceptar.TabIndex = 3;
            btnAceptar.Text = "Aceptar";
            btnAceptar.UseVisualStyleBackColor = true;
            btnAceptar.Click += btnAceptar_Click;
            //
            // btnCancelar
            //
            btnCancelar.DialogResult = DialogResult.Cancel;
            btnCancelar.Location = new Point(633, 436);
            btnCancelar.Name = "btnCancelar";
            btnCancelar.Size = new Size(75, 26);
            btnCancelar.TabIndex = 4;
            btnCancelar.Text = "Cancelar";
            btnCancelar.UseVisualStyleBackColor = true;
            //
            // ConfigPlantaForm
            //
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            CancelButton = btnCancelar;
            ClientSize = new Size(720, 472);
            Controls.Add(grpDb);
            Controls.Add(tabElementos);
            Controls.Add(lblErrores);
            Controls.Add(btnAceptar);
            Controls.Add(btnCancelar);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "ConfigPlantaForm";
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterParent;
            Text = "Configuración de planta";
            grpDb.ResumeLayout(false);
            grpDb.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)nudDbGeneral).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudDbCintas).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudDbTemperaturas).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudDbVariadores).EndInit();
            tabElementos.ResumeLayout(false);
            tabCintas.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvCintas).EndInit();
            tabTemperaturas.ResumeLayout(false);
            tabTemperaturas.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvTemperaturas).EndInit();
            tabVariadores.ResumeLayout(false);
            tabVariadores.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvVariadores).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox grpDb;
        private Label lblDbGeneral;
        private NumericUpDown nudDbGeneral;
        private Label lblDbCintas;
        private NumericUpDown nudDbCintas;
        private Label lblDbTemperaturas;
        private NumericUpDown nudDbTemperaturas;
        private Label lblDbVariadores;
        private NumericUpDown nudDbVariadores;
        private TabControl tabElementos;
        private TabPage tabCintas;
        private DataGridView dgvCintas;
        private DataGridViewTextBoxColumn colCintaN;
        private DataGridViewTextBoxColumn colCintaNombre;
        private DataGridViewCheckBoxColumn colCintaHabilitada;
        private DataGridViewTextBoxColumn colCintaAtasco;
        private Button btnAgregarCinta;
        private Button btnQuitarCinta;
        private TabPage tabTemperaturas;
        private DataGridView dgvTemperaturas;
        private DataGridViewTextBoxColumn colTempN;
        private DataGridViewTextBoxColumn colTempNombre;
        private DataGridViewCheckBoxColumn colTempHabilitado;
        private DataGridViewTextBoxColumn colTempAviso;
        private DataGridViewTextBoxColumn colTempDisparo;
        private DataGridViewTextBoxColumn colTempCinta;
        private Button btnAgregarTemperatura;
        private Button btnQuitarTemperatura;
        private Label lblNotaTemperaturas;
        private TabPage tabVariadores;
        private DataGridView dgvVariadores;
        private DataGridViewTextBoxColumn colVfdN;
        private DataGridViewTextBoxColumn colVfdNombre;
        private DataGridViewTextBoxColumn colVfdConsigna;
        private DataGridViewTextBoxColumn colVfdFrecMax;
        private DataGridViewTextBoxColumn colVfdRampa;
        private Button btnAgregarVariador;
        private Button btnQuitarVariador;
        private Label lblNotaVariadores;
        private Label lblErrores;
        private Button btnAceptar;
        private Button btnCancelar;
    }
}
