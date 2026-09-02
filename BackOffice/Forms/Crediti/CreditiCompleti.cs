using BackOffice.Reports;
using Common.Utility;
using DevExpress.XtraEditors;
using DevExpress.XtraGrid.Views.Grid;
using DevExpress.XtraReports.UI;
using System.Data;
using System.Diagnostics;

namespace BackOffice.Forms.Crediti {
    public partial class CreditiCompleti : Form {
        public CreditiCompleti() {
            InitializeComponent();
            UpdateGrid();

            bar2.Appearance.BackColor = Color.FromArgb(168, 216, 234);
        }

        // ATTRIBUTI
        private JsonSettingsHandler settingsHandler = new();

        // METODI
        private void UpdateGrid() {
            sqlDataSourceCreditiCompleti.Fill();
        }

        private DataTable GetOrderedGridTable() {
            DataTable table = new();
            table.Columns.Add("Nome", typeof(string));
            table.Columns.Add("DataCreato", typeof(DateOnly));
            table.Columns.Add("RifDoc", typeof(string));
            table.Columns.Add("Importo", typeof(double));
            table.Columns.Add("ImportoPagato", typeof(double));

            int rowCount = gridViewCreditiCompleti.RowCount;
            for (int i = 0; i < rowCount; i++) {
                int handle = gridViewCreditiCompleti.GetVisibleRowHandle(i);

                table.Rows.Add([
                    gridViewCreditiCompleti.GetRowCellValue(handle, "Nome") != DBNull.Value ? (string)gridViewCreditiCompleti.GetRowCellValue(handle, "Nome") : DBNull.Value,
                    gridViewCreditiCompleti.GetRowCellValue(handle, "DataCreato") != DBNull.Value ? (DateOnly)gridViewCreditiCompleti.GetRowCellValue(handle, "DataCreato") : DBNull.Value,
                    gridViewCreditiCompleti.GetRowCellValue(handle, "RifDoc") != DBNull.Value ? (string)gridViewCreditiCompleti.GetRowCellValue(handle, "RifDoc") : DBNull.Value,
                    gridViewCreditiCompleti.GetRowCellValue(handle, "Importo") != DBNull.Value ? (double)gridViewCreditiCompleti.GetRowCellValue(handle, "Importo") : DBNull.Value,
                    gridViewCreditiCompleti.GetRowCellValue(handle, "ImportoPagato") != DBNull.Value ? (double)gridViewCreditiCompleti.GetRowCellValue(handle, "ImportoPagato") : DBNull.Value
                ]);
                //Debug.WriteLine($"{n}\n");
            }

            return table;
        }

        private void PresentReportCreditiCompleti() {
            var report = new ReportCompleto();

            string sortColumn = gridViewCreditiCompleti.SortInfo[0].Column.Caption;
            DevExpress.Data.ColumnSortOrder sortOrder = gridViewCreditiCompleti.SortInfo[0].SortOrder;

            Debug.WriteLine($"{sortColumn} - {sortOrder}");

            switch (sortColumn) {
                case "Nome":
                    report.Parameters["SortColumn"].Value = "Nome";
                    break;
                case "Data":
                    report.Parameters["SortColumn"].Value = "Data";
                    break;
                case "Rif. Doc.":
                    report.Parameters["SortColumn"].Value = "RifDoc";
                    break;
                case "Importo":
                    report.Parameters["SortColumn"].Value = "Importo";
                    break;
                case "Importo Pagato":
                    report.Parameters["SortColumn"].Value = "ImportoPagato";
                    break;
                case "Saldo":
                    report.Parameters["SortColumn"].Value = "Saldo";
                    break;
                default:
                    break;
            }

            switch (sortOrder) {
                case DevExpress.Data.ColumnSortOrder.Ascending:
                    report.Parameters["SortOrder"].Value = false;
                    break;
                case DevExpress.Data.ColumnSortOrder.Descending:
                    report.Parameters["SortOrder"].Value = true;
                    break;
                default:
                    report.Parameters["SortOrder"].Value = false;
                    break;
            }

            // Imposto i valori di esportazione del report
            report.DisplayName = "ReportDebitiCompleti";

            // Imposto i parametri manualmente
            // - Impostazioni
            report.Parameters["MovimentiApertiMese"].Value = settingsHandler.settings.ConditionalFormat?.MovimentiApertiMese;
            report.Parameters["IsReportFornitore"].Value = false;

            // - Azienda
            report.Parameters["AziendaNome"].Value = settingsHandler.settings.DatiAzienda.AziendaNome;
            report.Parameters["AziendaIndirizzo"].Value = settingsHandler.settings.DatiAzienda.AziendaIndirizzo;
            report.Parameters["AziendaPIva"].Value = settingsHandler.settings.DatiAzienda.AziendaPIva;
            report.Parameters["AziendaCodFis"].Value = settingsHandler.settings.DatiAzienda.AziendaCodFis;
            report.Parameters["AziendaIban"].Value = settingsHandler.settings.DatiAzienda.AziendaIban;
            report.Parameters["AziendaTel"].Value = settingsHandler.settings.DatiAzienda.AziendaTel;
            report.Parameters["AziendaCell"].Value = settingsHandler.settings.DatiAzienda.AziendaCell;
            report.Parameters["AziendaEMail"].Value = settingsHandler.settings.DatiAzienda.AziendaEMail;

            // Nascondo i parametri
            // - Impostazioni
            report.Parameters["MovimentiApertiMese"].Visible = false;
            report.Parameters["IsReportFornitore"].Visible = false;

            // - Azienda
            report.Parameters["AziendaNome"].Visible = false;
            report.Parameters["AziendaIndirizzo"].Visible = false;
            report.Parameters["AziendaPIva"].Visible = false;
            report.Parameters["AziendaCodFis"].Visible = false;
            report.Parameters["AziendaIban"].Visible = false;
            report.Parameters["AziendaTel"].Visible = false;
            report.Parameters["AziendaCell"].Visible = false;
            report.Parameters["AziendaEMail"].Visible = false;

            report.Parameters["SortColumn"].Visible = false;
            report.Parameters["SortOrder"].Visible = false;

            // Imposto la tabella esattamente come viene visualizzata come DataSource
            report.DataSource = GetOrderedGridTable();

            // Disattivo la finestra dei parametri
            report.RequestParameters = false;

            // Mostro il report
            var printTool = new ReportPrintTool(report);
            printTool.ShowRibbonPreviewDialog();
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
            if (settingsHandler.settings.ConditionalFormat?.MovimentiApertiMese ?? true) {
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

        private void barButtonReport_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e) {
            if (gridViewCreditiCompleti.GroupCount > 0) {
                XtraMessageBox.Show("Non è possibile generare il report.\nE' stato applicato un raggruppamento di una o più colonne.\nRimuovere eventuali raggruppamenti e riprovare.", "Report Crediti", MessageBoxButtons.OK);
                return;
            }

            if (gridViewCreditiCompleti.RowCount > 0) {
                if (!String.IsNullOrWhiteSpace(settingsHandler.settings.DatiAzienda.AziendaNome)) PresentReportCreditiCompleti();
                else XtraMessageBox.Show("Non è possibile generare il report.\nNon sono stati specificati i dati aziendali.\nRecarsi nelle Impostazioni e poi riprovare.", "Report Crediti", MessageBoxButtons.OK);
            }
            else XtraMessageBox.Show("Non è possibile generare il report.\nNon sono presenti movimenti aperti", "Report Crediti", MessageBoxButtons.OK);
        }
    }
}
