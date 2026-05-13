using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using ClassLibraryVideogiochi;

namespace WinFormsAppVideogiochi {
    public partial class FormAutori : Form {
        Gestore gestore;
        public FormAutori(Gestore gestore) {
            this.gestore = gestore;
            InitializeComponent();
            dgvAutori.DataSource = gestore.Autori;
        }

        private void dgvAutori_CellContentClick(object sender, DataGridViewCellEventArgs e) {
            if (e.RowIndex >= 0) {
                if(e.ColumnIndex == 0) {
                    string nome = dgvAutori.Rows[e.RowIndex].Cells["Nome"].Value.ToString();
                    Autore autore = gestore.Autori.FirstOrDefault(x => x.Nome == nome);
                    if (autore != null) {
                        FormAutore fa = new FormAutore(autore);
                        fa.Show();
                    }
                }
            }
        }
    }
}
