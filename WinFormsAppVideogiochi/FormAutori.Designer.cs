namespace WinFormsAppVideogiochi {
    partial class FormAutori {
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
            dgvAutori = new DataGridView();
            btnDettaglio = new DataGridViewButtonColumn();
            ((System.ComponentModel.ISupportInitialize)dgvAutori).BeginInit();
            SuspendLayout();
            // 
            // dgvAutori
            // 
            dgvAutori.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvAutori.Columns.AddRange(new DataGridViewColumn[] { btnDettaglio });
            dgvAutori.Location = new Point(177, 86);
            dgvAutori.Name = "dgvAutori";
            dgvAutori.RowHeadersWidth = 62;
            dgvAutori.Size = new Size(968, 557);
            dgvAutori.TabIndex = 0;
            dgvAutori.CellContentClick += dgvAutori_CellContentClick;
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
            // FormAutori
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1348, 759);
            Controls.Add(dgvAutori);
            Name = "FormAutori";
            Text = "FormAutori";
            ((System.ComponentModel.ISupportInitialize)dgvAutori).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private DataGridView dgvAutori;
        private DataGridViewButtonColumn btnDettaglio;
    }
}