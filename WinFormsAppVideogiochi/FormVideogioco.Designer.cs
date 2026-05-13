namespace WinFormsAppVideogiochi {
    partial class FormVideogioco {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing) {
            if (disposing && (components != null)) {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent() {
            txtNome = new TextBox();
            txtGenere = new TextBox();
            txtAnno = new TextBox();
            txtImmagine = new TextBox();
            txtEtaMin = new TextBox();
            cbDisponibile = new CheckBox();
            lblNome = new Label();
            lblGenere = new Label();
            lblAnno = new Label();
            lblImmagine = new Label();
            lblEtaMin = new Label();
            pbImmagine = new PictureBox();
            dgvAutori = new DataGridView();
            btnSalva = new Button();
            ((System.ComponentModel.ISupportInitialize)pbImmagine).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvAutori).BeginInit();
            SuspendLayout();
            // 
            // txtNome
            // 
            txtNome.Location = new Point(216, 39);
            txtNome.Name = "txtNome";
            txtNome.Size = new Size(150, 31);
            txtNome.TabIndex = 0;
            // 
            // txtGenere
            // 
            txtGenere.Location = new Point(214, 94);
            txtGenere.Name = "txtGenere";
            txtGenere.Size = new Size(150, 31);
            txtGenere.TabIndex = 1;
            // 
            // txtAnno
            // 
            txtAnno.Location = new Point(216, 146);
            txtAnno.Name = "txtAnno";
            txtAnno.Size = new Size(150, 31);
            txtAnno.TabIndex = 2;
            // 
            // txtImmagine
            // 
            txtImmagine.Location = new Point(215, 207);
            txtImmagine.Name = "txtImmagine";
            txtImmagine.Size = new Size(150, 31);
            txtImmagine.TabIndex = 3;
            // 
            // txtEtaMin
            // 
            txtEtaMin.Location = new Point(217, 266);
            txtEtaMin.Name = "txtEtaMin";
            txtEtaMin.Size = new Size(150, 31);
            txtEtaMin.TabIndex = 4;
            // 
            // cbDisponibile
            // 
            cbDisponibile.AutoSize = true;
            cbDisponibile.Location = new Point(221, 322);
            cbDisponibile.Name = "cbDisponibile";
            cbDisponibile.Size = new Size(127, 29);
            cbDisponibile.TabIndex = 5;
            cbDisponibile.Text = "Disponibile";
            cbDisponibile.UseVisualStyleBackColor = true;
            // 
            // lblNome
            // 
            lblNome.AutoSize = true;
            lblNome.Location = new Point(121, 42);
            lblNome.Name = "lblNome";
            lblNome.Size = new Size(65, 25);
            lblNome.TabIndex = 6;
            lblNome.Text = "Nome:";
            // 
            // lblGenere
            // 
            lblGenere.AutoSize = true;
            lblGenere.Location = new Point(117, 94);
            lblGenere.Name = "lblGenere";
            lblGenere.Size = new Size(71, 25);
            lblGenere.TabIndex = 7;
            lblGenere.Text = "Genere:";
            // 
            // lblAnno
            // 
            lblAnno.AutoSize = true;
            lblAnno.Location = new Point(119, 144);
            lblAnno.Name = "lblAnno";
            lblAnno.Size = new Size(59, 25);
            lblAnno.TabIndex = 8;
            lblAnno.Text = "Anno:";
            // 
            // lblImmagine
            // 
            lblImmagine.AutoSize = true;
            lblImmagine.Location = new Point(66, 207);
            lblImmagine.Name = "lblImmagine";
            lblImmagine.Size = new Size(143, 25);
            lblImmagine.TabIndex = 9;
            lblImmagine.Text = "PATH Immagine:";
            // 
            // lblEtaMin
            // 
            lblEtaMin.AutoSize = true;
            lblEtaMin.Location = new Point(89, 266);
            lblEtaMin.Name = "lblEtaMin";
            lblEtaMin.Size = new Size(104, 25);
            lblEtaMin.TabIndex = 10;
            lblEtaMin.Text = "Età minima:";
            // 
            // pbImmagine
            // 
            pbImmagine.Location = new Point(661, 71);
            pbImmagine.Name = "pbImmagine";
            pbImmagine.Size = new Size(307, 362);
            pbImmagine.TabIndex = 11;
            pbImmagine.TabStop = false;
            // 
            // dgvAutori
            // 
            dgvAutori.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvAutori.Location = new Point(48, 366);
            dgvAutori.Name = "dgvAutori";
            dgvAutori.RowHeadersWidth = 62;
            dgvAutori.Size = new Size(569, 217);
            dgvAutori.TabIndex = 12;
            // 
            // btnSalva
            // 
            btnSalva.Location = new Point(258, 604);
            btnSalva.Name = "btnSalva";
            btnSalva.Size = new Size(112, 34);
            btnSalva.TabIndex = 13;
            btnSalva.Text = "SALVA";
            btnSalva.UseVisualStyleBackColor = true;
            btnSalva.Click += btnSalva_Click;
            // 
            // FormVideogioco
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1333, 763);
            Controls.Add(btnSalva);
            Controls.Add(dgvAutori);
            Controls.Add(pbImmagine);
            Controls.Add(lblEtaMin);
            Controls.Add(lblImmagine);
            Controls.Add(lblAnno);
            Controls.Add(lblGenere);
            Controls.Add(lblNome);
            Controls.Add(cbDisponibile);
            Controls.Add(txtEtaMin);
            Controls.Add(txtImmagine);
            Controls.Add(txtAnno);
            Controls.Add(txtGenere);
            Controls.Add(txtNome);
            Name = "FormVideogioco";
            Text = "FormVideogioco";
            ((System.ComponentModel.ISupportInitialize)pbImmagine).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvAutori).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtNome;
        private TextBox txtGenere;
        private TextBox txtAnno;
        private TextBox txtImmagine;
        private TextBox txtEtaMin;
        private CheckBox cbDisponibile;
        private Label lblNome;
        private Label lblGenere;
        private Label lblAnno;
        private Label lblImmagine;
        private Label lblEtaMin;
        private PictureBox pbImmagine;
        private DataGridView dgvAutori;
        private Button btnSalva;
    }
}