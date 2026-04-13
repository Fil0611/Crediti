using Common.Utility;
using Common.Utility.Models;
using DevExpress.XtraEditors;
using System.Data;
using System.Diagnostics;
using System.Threading.Tasks;

namespace BackOffice.Forms.Ordini {
    public partial class ListaOrdini : Form {
        public ListaOrdini() {
            InitializeComponent();

            UpdateOrdini();
        }

        // ATTRIBUTI
        private OrdiniHandler ordiniHandler = new();
        private List<Ordine> listOrdini;
        private bool firstUpdate = true;

        JsonSettingsHandler settingsHandler = new();

        // METODI
        private void UpdateOrdini() {
            if (firstUpdate) {
                // Magari rendere il metodo asincrono e mostrare un loading screen (dovrebbe sempre essere della categoria degli splash screen) mentre viene eseguita la richiesta
                listOrdini = ordiniHandler.GetOrdini().GetAwaiter().GetResult();
                firstUpdate = false;
            }

            gridControl1.DataSource = listOrdini;
        }

        private async void OnIsChiusoChanged(int rowHandle, bool nuovoValore) {
            int idOrdine = (int)gridOrdini.GetRowCellValue(rowHandle, "ID");
            await ordiniHandler.ChangeStatusOrdine(nuovoValore, idOrdine);
        }

        // EVENTI
        private void ListaOrdini_FormClosing(object sender, FormClosingEventArgs e) {
            if (XtraMessageBox.Show("Sei sicuro di voler uscire?", "Uscita", MessageBoxButtons.YesNo) == DialogResult.No) {
                e.Cancel = true;
            }
        }

        private async void gridOrdini_MasterRowExpanding(object sender, DevExpress.XtraGrid.Views.Grid.MasterRowCanExpandEventArgs e) {
            Debug.WriteLine($"{e.RowHandle} - count: {gridOrdini.DataRowCount}");

            Ordine? row = gridOrdini.GetRow(e.RowHandle) as Ordine;
            if (row != null && row.Articoli == null) {
                Debug.WriteLine(row.NomeCliente);

                if (row.Articoli == null || row.Articoli.Count == 0) row.Articoli = await ordiniHandler.GetOrdineArticoli(row.ID);
                UpdateOrdini();
                gridOrdini.ExpandMasterRow(e.RowHandle);
            }
        }

        private void barButtonAggiorna_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e) {
            firstUpdate = true;
            UpdateOrdini();
        }

        private void gridOrdini_CellValueChanging(object sender, DevExpress.XtraGrid.Views.Base.CellValueChangedEventArgs e) {
            // Controllo se il valore cambiato è quello della colonna IsChiuso, nel caso chiudo l'ordine su DB
            if (e.Column.Name == "colIsChiuso") {
                OnIsChiusoChanged(e.RowHandle, (bool)e.Value);
            }

            UpdateOrdini();
        }

        private void gridOrdini_RowStyle(object sender, DevExpress.XtraGrid.Views.Grid.RowStyleEventArgs e) {
            object rowIsChiuso = gridOrdini.GetRowCellValue(e.RowHandle, "IsChiuso");

            if (rowIsChiuso != DBNull.Value && Convert.ToBoolean(rowIsChiuso)) {
                if (settingsHandler.settings.ConditionalFormat?.MovimentiChiusi ?? true) {
                    // Colore testo attenuato
                    e.Appearance.ForeColor = Color.Gray;

                    // Testo in corsivo
                    e.Appearance.Font = new(e.Appearance.Font, FontStyle.Italic);

                    return;
                }
            }
        }
    }
}
