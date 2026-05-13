namespace WinFormsAppVideogiochi {
    partial class FormVideogiochi {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent() {
            dgvVideogiochi = new DataGridView();
            btnAutori = new Button();
            btnDettaglio = new DataGridViewButtonColumn();
            ((System.ComponentModel.ISupportInitialize)dgvVideogiochi).BeginInit();
            SuspendLayout();
            // 
            // dgvVideogiochi
            // 
            dgvVideogiochi.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvVideogiochi.Columns.AddRange(new DataGridViewColumn[] { btnDettaglio });
            dgvVideogiochi.Location = new Point(332, 167);
            dgvVideogiochi.Name = "dgvVideogiochi";
            dgvVideogiochi.RowHeadersWidth = 62;
            dgvVideogiochi.Size = new Size(664, 395);
            dgvVideogiochi.TabIndex = 0;
            dgvVideogiochi.CellContentClick += dgvVideogiochi_CellContentClick;
            // 
            // btnAutori
            // 
            btnAutori.Location = new Point(355, 76);
            btnAutori.Name = "btnAutori";
            btnAutori.Size = new Size(112, 34);
            btnAutori.TabIndex = 1;
            btnAutori.Text = "AUTORI";
            btnAutori.UseVisualStyleBackColor = true;
            btnAutori.Click += btnAutori_Click;
            // 
            // btnDettaglio
            // 
            btnDettaglio.HeaderText = "Dettaglio";
            btnDettaglio.MinimumWidth = 8;
            btnDettaglio.Name = "btnDettaglio";
            btnDettaglio.Resizable = DataGridViewTriState.True;
            btnDettaglio.SortMode = DataGridViewColumnSortMode.Automatic;
            btnDettaglio.Width = 150;
            // 
            // FormVideogiochi
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1371, 782);
            Controls.Add(btnAutori);
            Controls.Add(dgvVideogiochi);
            Name = "FormVideogiochi";
            Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)dgvVideogiochi).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private DataGridView dgvVideogiochi;
        private Button btnAutori;
        private DataGridViewButtonColumn btnDettaglio;
    }
}
