using DevExpress.XtraEditors;

namespace BackOffice.Forms.Ordini {
    public partial class ListaOrdini : Form {
        public ListaOrdini() {
            InitializeComponent();
        }

        private void ListaOrdini_FormClosing(object sender, FormClosingEventArgs e) {
            if (XtraMessageBox.Show("Sei sicuro di voler uscire?", "Uscita", MessageBoxButtons.YesNo) == DialogResult.No) {
                e.Cancel = true;
            }
        }
    }
}
