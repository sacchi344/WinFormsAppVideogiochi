using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using ClassLibraryVideogiochi;

namespace WinFormsAppVideogiochi {
    public partial class FormAutore : Form {
        private Autore autore;
        public FormAutore(Autore autore) {
            this.autore = autore;
            InitializeComponent();
            DataLoad();
        }

        private void DataLoad() {
            txtNome.Text = autore.Nome;
            txtCognome.Text = autore.Cognome;
            txtLuogo.Text = autore.LuogoNascita;
            txtDataNascita.Text = autore.DataNascita.ToString();
            dgvVideogiochi.DataSource = autore.Videogiochi;
        }
    }
}
