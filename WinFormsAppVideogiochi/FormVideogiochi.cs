using ClassLibraryVideogiochi;

namespace WinFormsAppVideogiochi {
    public partial class FormVideogiochi : Form {
        private Gestore gestore;
        public FormVideogiochi() {
            InitializeComponent();
            gestore = Gestore.GetSampleData();
            dgvVideogiochi.DataSource = gestore.Videogiochi;
        }

        public void dgvVideogiochi_CellContentClick(object sender, DataGridViewCellEventArgs e) {
            if (e.RowIndex >= 0) {
                if (e.ColumnIndex == 0) {
                    string nomeVideogioco = dgvVideogiochi.Rows[e.RowIndex].Cells["Nome"].Value.ToString();
                    Videogioco videogioco = gestore.Videogiochi.FirstOrDefault(v => v.Nome == nomeVideogioco);
                    if (videogioco != null) {
                        FormVideogioco fv = new FormVideogioco(videogioco, this);
                        fv.Show();
                    }
                }
            }
        }

        private void btnAutori_Click(object sender, EventArgs e) {
            FormAutori fa = new FormAutori(gestore);
            fa.Show();
        }

        public void UpdateData() {
            dgvVideogiochi.Refresh();
        }
    }
}
