namespace WinFormsAppVideogiochi {
    partial class FormAutore {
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
            txtLuogo = new TextBox();
            txtCognome = new TextBox();
            txtDataNascita = new TextBox();
            lblNome = new Label();
            lblCognome = new Label();
            lblLuogo = new Label();
            lblDataNascita = new Label();
            dgvVideogiochi = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)dgvVideogiochi).BeginInit();
            SuspendLayout();
            // 
            // txtNome
            // 
            txtNome.Location = new Point(381, 70);
            txtNome.Name = "txtNome";
            txtNome.Size = new Size(150, 31);
            txtNome.TabIndex = 0;
            // 
            // txtLuogo
            // 
            txtLuogo.Location = new Point(381, 238);
            txtLuogo.Name = "txtLuogo";
            txtLuogo.Size = new Size(150, 31);
            txtLuogo.TabIndex = 1;
            // 
            // txtCognome
            // 
            txtCognome.Location = new Point(381, 157);
            txtCognome.Name = "txtCognome";
            txtCognome.Size = new Size(150, 31);
            txtCognome.TabIndex = 2;
            // 
            // txtDataNascita
            // 
            txtDataNascita.Location = new Point(381, 316);
            txtDataNascita.Name = "txtDataNascita";
            txtDataNascita.Size = new Size(150, 31);
            txtDataNascita.TabIndex = 3;
            // 
            // lblNome
            // 
            lblNome.AutoSize = true;
            lblNome.Location = new Point(287, 73);
            lblNome.Name = "lblNome";
            lblNome.Size = new Size(65, 25);
            lblNome.TabIndex = 4;
            lblNome.Text = "Nome:";
            // 
            // lblCognome
            // 
            lblCognome.AutoSize = true;
            lblCognome.Location = new Point(270, 161);
            lblCognome.Name = "lblCognome";
            lblCognome.Size = new Size(95, 25);
            lblCognome.TabIndex = 5;
            lblCognome.Text = "Cognome:";
            // 
            // lblLuogo
            // 
            lblLuogo.AutoSize = true;
            lblLuogo.Location = new Point(249, 241);
            lblLuogo.Name = "lblLuogo";
            lblLuogo.Size = new Size(126, 25);
            lblLuogo.TabIndex = 6;
            lblLuogo.Text = "Luogo nascita:";
            // 
            // lblDataNascita
            // 
            lblDataNascita.AutoSize = true;
            lblDataNascita.Location = new Point(255, 320);
            lblDataNascita.Name = "lblDataNascita";
            lblDataNascita.Size = new Size(112, 25);
            lblDataNascita.TabIndex = 7;
            lblDataNascita.Text = "Data nascita:";
            // 
            // dgvVideogiochi
            // 
            dgvVideogiochi.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvVideogiochi.Location = new Point(244, 403);
            dgvVideogiochi.Name = "dgvVideogiochi";
            dgvVideogiochi.RowHeadersWidth = 62;
            dgvVideogiochi.Size = new Size(689, 233);
            dgvVideogiochi.TabIndex = 8;
            // 
            // FormAutore
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1249, 693);
            Controls.Add(dgvVideogiochi);
            Controls.Add(lblDataNascita);
            Controls.Add(lblLuogo);
            Controls.Add(lblCognome);
            Controls.Add(lblNome);
            Controls.Add(txtDataNascita);
            Controls.Add(txtCognome);
            Controls.Add(txtLuogo);
            Controls.Add(txtNome);
            Name = "FormAutore";
            Text = "FormAutore";
            ((System.ComponentModel.ISupportInitialize)dgvVideogiochi).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtNome;
        private TextBox txtLuogo;
        private TextBox txtCognome;
        private TextBox txtDataNascita;
        private Label lblNome;
        private Label lblCognome;
        private Label lblLuogo;
        private Label lblDataNascita;
        private DataGridView dgvVideogiochi;
    }
}