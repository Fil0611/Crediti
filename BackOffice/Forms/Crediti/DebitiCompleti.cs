using BackOffice.Reports;
using Common.Utility;
using DevExpress.XtraEditors;
using DevExpress.XtraReports.UI;
using System.Data;
using System.Diagnostics;

namespace BackOffice.Forms.Crediti {
    public partial class DebitiCompleti : Form {
        public DebitiCompleti() {
            InitializeComponent();
            UpdateGrid();

            bar2.Appearance.BackColor = Color.FromArgb(246, 198, 198);
        }

        // ATTRIBUTI
        private JsonSettingsHandler settingsHandler = new();

        // METODI
        private void UpdateGrid() {
            sqlDataSourceDebitiCompleti.Fill();
        }

        private DataTable GetOrderedGridTable() {
            DataTable table = new();
            table.Columns.Add("Nome", typeof(string));
            table.Columns.Add("DataCreato", typeof(DateOnly));
            table.Columns.Add("RifDoc", typeof(string));
            table.Columns.Add("Importo", typeof(double));
            table.Columns.Add("ImportoPagato", typeof(double));
            table.Columns.Add("DataChiuso", typeof(DateOnly));

            int rowCount = gridViewDebitiCompleti.RowCount;
            for (int i = 0; i < rowCount; i++) {
                int handle = gridViewDebitiCompleti.GetVisibleRowHandle(i);

                table.Rows.Add([
                    gridViewDebitiCompleti.GetRowCellValue(handle, "Nome") != DBNull.Value ? (string)gridViewDebitiCompleti.GetRowCellValue(handle, "Nome") : DBNull.Value,
                    gridViewDebitiCompleti.GetRowCellValue(handle, "DataCreato") != DBNull.Value ? (DateOnly)gridViewDebitiCompleti.GetRowCellValue(handle, "DataCreato") : DBNull.Value,
                    gridViewDebitiCompleti.GetRowCellValue(handle, "RifDoc") != DBNull.Value ? (string)gridViewDebitiCompleti.GetRowCellValue(handle, "RifDoc") : DBNull.Value,
                    gridViewDebitiCompleti.GetRowCellValue(handle, "Importo") != DBNull.Value ? (double)gridViewDebitiCompleti.GetRowCellValue(handle, "Importo") : DBNull.Value,
                    gridViewDebitiCompleti.GetRowCellValue(handle, "ImportoPagato") != DBNull.Value ? (double)gridViewDebitiCompleti.GetRowCellValue(handle, "ImportoPagato") : DBNull.Value,
                    gridViewDebitiCompleti.GetRowCellValue(handle, "DataChiuso") != DBNull.Value ? (DateOnly)gridViewDebitiCompleti.GetRowCellValue(handle, "DataChiuso") : DBNull.Value
                ]);
                //Debug.WriteLine($"{n}\n");
            }

            return table;
        }

        private void PresentReportDebitiCompleti() {
            var report = new ReportCompleto();

            string sortColumn = gridViewDebitiCompleti.SortInfo[0].Column.Caption;
            DevExpress.Data.ColumnSortOrder sortOrder = gridViewDebitiCompleti.SortInfo[0].SortOrder;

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
                case "DataChiuso":
                    report.Parameters["SortColumn"].Value = "DataChiuso";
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
            report.Parameters["IsReportFornitore"].Value = true;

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
        private void DebitiCompleti_FormClosing(object sender, FormClosingEventArgs e) {
            this.DialogResult = DialogResult.OK;
        }

        private void gridViewDebitiCompleti_RowClick(object sender, DevExpress.XtraGrid.Views.Grid.RowClickEventArgs e) {
            int rowHandle = e.RowHandle;

            if (e.Clicks == 2 && e.Button == MouseButtons.Left) {
                int selectedIDFornitore = (int)(long)gridViewDebitiCompleti.GetRowCellValue(rowHandle, "ID");
                string selectedNome = (string)gridViewDebitiCompleti.GetRowCellValue(rowHandle, "Nome");
                string? selectedPIva = gridViewDebitiCompleti.GetRowCellValue(rowHandle, "PIva") == DBNull.Value ? null : (string)gridViewDebitiCompleti.GetRowCellValue(rowHandle, "PIva");
                string? selectedCell = gridViewDebitiCompleti.GetRowCellValue(rowHandle, "Cell") == DBNull.Value ? null : (string)gridViewDebitiCompleti.GetRowCellValue(rowHandle, "Cell");
                string? selectedEMail = gridViewDebitiCompleti.GetRowCellValue(rowHandle, "EMail") == DBNull.Value ? null : (string)gridViewDebitiCompleti.GetRowCellValue(rowHandle, "EMail");

                // Apre la finestra dei movimenti del cliente
                using (var movimentiClienteForm = new MovimentiCliente()) {
                    movimentiClienteForm.Cliente = new MovimentiCliente.ClienteRep(selectedIDFornitore, selectedNome, selectedPIva, selectedCell, selectedEMail, true);
                    if (movimentiClienteForm.ShowDialog() == DialogResult.OK) {
                        UpdateGrid();
                    }
                }
            }
        }

        private void gridViewDebitiCompleti_RowCellStyle(object sender, DevExpress.XtraGrid.Views.Grid.RowCellStyleEventArgs e) {
            object rowOpenDate = gridViewDebitiCompleti.GetRowCellValue(e.RowHandle, "DataCreato");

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
            if (gridViewDebitiCompleti.GroupCount > 0) {
                XtraMessageBox.Show("Non è possibile generare il report.\nE' stato applicato un raggruppamento di una o più colonne.\nRimuovere eventuali raggruppamenti e riprovare.", "Report Debiti", MessageBoxButtons.OK);
                return;
            }

            if (gridViewDebitiCompleti.RowCount > 0) {
                if (!String.IsNullOrWhiteSpace(settingsHandler.settings.DatiAzienda.AziendaNome)) PresentReportDebitiCompleti();
                else XtraMessageBox.Show("Non è possibile generare il report.\nNon sono stati specificati i dati aziendali.\nRecarsi nelle Impostazioni e poi riprovare.", "Report Debiti", MessageBoxButtons.OK);
            }
            else XtraMessageBox.Show("Non è possibile generare il report.\nNon sono presenti movimenti aperti", "Report Debiti", MessageBoxButtons.OK);
        }
    }
}
