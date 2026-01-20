using System.Diagnostics;

namespace BackOffice.Forms.Crediti {
    public partial class CreditiCompleti : Form {
        public CreditiCompleti() {
            InitializeComponent();
            UpdateGrid();
        }

        // METODI
        private void UpdateGrid() {
            sqlDataSourceCreditiCompleti.Fill();
        }

        // EVENTI
        private void gridViewCreditiCompleti_RowClick(object sender, DevExpress.XtraGrid.Views.Grid.RowClickEventArgs e) {
            int rowHandle = e.RowHandle;

            if (e.Clicks == 2 && e.Button == MouseButtons.Left) {
                int selectedIDCliente = (int)(long)gridViewCreditiCompleti.GetRowCellValue(rowHandle, "ID");
                string selectedNome = (string)gridViewCreditiCompleti.GetRowCellValue(rowHandle, "Nome");
                string? selectedPIva = gridViewCreditiCompleti.GetRowCellValue(rowHandle, "PIva") == DBNull.Value ? null : (string)gridViewCreditiCompleti.GetRowCellValue(rowHandle, "PIva");
                string? selectedCell = gridViewCreditiCompleti.GetRowCellValue(rowHandle, "Cell") == DBNull.Value ? null : (string)gridViewCreditiCompleti.GetRowCellValue(rowHandle, "Cell");
                string? selectedEMail = gridViewCreditiCompleti.GetRowCellValue(rowHandle, "EMail") == DBNull.Value ? null : (string)gridViewCreditiCompleti.GetRowCellValue(rowHandle, "EMail");

                // Apre la finestra dei movimenti del cliente
                using (var movimentiClienteForm = new MovimentiCliente()) {
                    movimentiClienteForm.Cliente = new MovimentiCliente.ClienteRep(selectedIDCliente, selectedNome, selectedPIva, selectedCell, selectedEMail, false);
                    if (movimentiClienteForm.ShowDialog() == DialogResult.OK) {
                        UpdateGrid();
                    }
                }
            }
        }

        private void CreditiCompleti_FormClosing(object sender, FormClosingEventArgs e) {
            this.DialogResult = DialogResult.OK;
        }

        private void gridViewCreditiCompleti_RowStyle(object sender, DevExpress.XtraGrid.Views.Grid.RowStyleEventArgs e) {
            object rowOpenDate = gridViewCreditiCompleti.GetRowCellValue(e.RowHandle, "DataCreato");

            // Testo in rosso e in grassetto se il movimento è aperto da più di 30 giorni
            if (rowOpenDate != DBNull.Value && rowOpenDate != null) {
                DateOnly date = (DateOnly)rowOpenDate;
                var daysTillOpened = DateTime.Today - date.ToDateTime(new(0, 0));
                if (daysTillOpened.Days >= 30) {
                    // Colore testo in rosso
                    e.Appearance.ForeColor = Color.Red;

                    // Testo in corsivo
                    e.Appearance.Font = new(e.Appearance.Font, FontStyle.Bold);
                }
                Debug.WriteLine($"Handle: {e.RowHandle} - {daysTillOpened.Days}");
            }
        }
    }
}
