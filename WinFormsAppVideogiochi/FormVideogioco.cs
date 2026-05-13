using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using ClassLibraryVideogiochi;

namespace WinFormsAppVideogiochi {
    public partial class FormVideogioco : Form {
        Videogioco videogioco;
        FormVideogiochi formVideogiochi;
        public FormVideogioco(Videogioco videogioco, FormVideogiochi formVideogiochi) {
            this.videogioco = videogioco;
            this.formVideogiochi = formVideogiochi;
            InitializeComponent();
            LoadData();
        }

        private void LoadData() {
            txtNome.Text = videogioco.Nome;
            txtGenere.Text = videogioco.Genere;
            txtAnno.Text = videogioco.Anno.ToString();
            txtImmagine.Text = videogioco.PathImmagine;
            txtEtaMin.Text = videogioco.EtaMin.ToString();
            cbDisponibile.Checked = videogioco.Disponibile;
            pbImmagine.Image = Image.FromFile(videogioco.PathImmagine);
            dgvAutori.DataSource = videogioco.Autori;
        }

        private void btnSalva_Click(object sender, EventArgs e) {
            if(Convert.ToInt32(txtEtaMin.Text) <= 0) {
                MessageBox.Show("Inserire un'età minima valida");
                return;
            }
            videogioco.Nome = txtNome.Text;
            videogioco.Anno = Convert.ToInt32(txtAnno.Text);
            videogioco.Genere = txtGenere.Text;
            videogioco.PathImmagine = txtImmagine.Text;
            videogioco.EtaMin = Convert.ToInt32(txtEtaMin.Text);
            videogioco.Disponibile = cbDisponibile.Checked;
            formVideogiochi.UpdateData();
        }
    }
}
