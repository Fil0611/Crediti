using BackOffice.Reports;
using Common.Utility;
using DevExpress.CodeParser;
using DevExpress.Drawing.Internal.Interop;
using DevExpress.Mvvm.Xpf;
using DevExpress.Utils;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using DevExpress.XtraReports.UI;
using Microsoft.Data.Sqlite;
using System.Data;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Linq;
using Common.Forms;
using System.Windows.Forms;

namespace BackOffice.Forms.Crediti {
    public partial class MovimentiCliente : Form {
        public MovimentiCliente() {
            InitializeComponent();

            SubscribeSommarioEvents();
        }

        [method: SetsRequiredMembers]
        public class ClienteRep(int IDCliente, string Nome, string? PIva, string? Cell, string? EMail, bool IsFornitore) {
            public required int IDCliente { get; set; } = IDCliente;
            public required string Nome { get; set; } = Nome;
            public string? PIva { get; set; } = PIva;
            public string? Cell { get; set; } = Cell;
            public string? EMail { get; set; } = EMail;
            public bool IsFornitore { get; set; } = IsFornitore;
        }

        // ATTRIBUTI
        private ClienteRep? _cliente;
        public ClienteRep Cliente {
            get => _cliente ?? new ClienteRep(0, "", null, null, null, false);
            set {
                _cliente = value;
                sqlDataSourceMovimentiCliente.Queries[0].Parameters["IDClienteSelezionato"].Value = (int)_cliente.IDCliente;
                sqlDataSourceMovimentiCliente.Queries[0].Validate();
                LinkDB();

                labelNomeCliente.Text = _cliente.Nome;
                labelPIvaCliente.Text = $"P. IVA: {_cliente.PIva}";
                labelEMailCliente.Text = $"E-Mail: {_cliente.EMail}";
                labelCellCliente.Text = $"Cell: {_cliente.Cell}";

                if (_cliente.IsFornitore) {
                    this.Text = "Movimenti Fornitore";
                    barButtonReport.Caption = "Report Fornitore";

                    // Imposto ordinamento movimenti per Data Chiuso (usata per inserire la scadenza)
                    //gridMovimenti.ClearSorting();
                    //gridMovimenti.Columns["DataChiuso"].SortOrder = DevExpress.Data.ColumnSortOrder.Descending;
                    //gridMovimenti.Columns["DataCreato"].SortOrder = DevExpress.Data.ColumnSortOrder.Descending;
                    this.BackColor = Color.FromArgb(246, 198, 198);
                    bar2.Appearance.BackColor = Color.FromArgb(246, 198, 198);
                } else {
                    this.BackColor = Color.FromArgb(168, 216, 234);
                    bar2.Appearance.BackColor = Color.FromArgb(168, 216, 234);
                }
            }
        }

        private DataTable dtMovimenti = new();
        private List<Movimento> movimenti = [];

        private int closedRows = 0;
        private int rowCount = 0;

        private JsonSettingsHandler settingsHandler = new();

        private SommarioMovimentiSelezionati sommarioMovimentiSelezionatiForm = new();
        private bool isSommarioShowing = false;

        private DateRangePicker dateRangePicker = new();

        // METODI
        private void LinkDB() {
            dtMovimenti = new();

            dtMovimenti.Columns.Add("ID", typeof(int));
            dtMovimenti.Columns.Add("IDCliente", typeof(int));
            dtMovimenti.Columns.Add("Importo", typeof(float));
            dtMovimenti.Columns.Add("ImportoPagato", typeof(float));
            dtMovimenti.Columns.Add("RifDoc", typeof(string));
            dtMovimenti.Columns.Add("DataCreato", typeof(DateOnly));
            dtMovimenti.Columns.Add("DataChiuso", typeof(DateOnly));
            dtMovimenti.Columns.Add("IsChiuso", typeof(bool));

            UpdateDataTable();

            gridControl1.DataSource = dtMovimenti;
        }

        private void UpdateDataTable() {
            using (var conn = new SqliteConnection(DBConfig.ConnectionString)) {
                conn.Open();

                using var cmd = conn.CreateCommand();
                cmd.CommandText = $"SELECT * FROM Movimenti WHERE IDCliente = {_cliente!.IDCliente}";

                using (var reader = cmd.ExecuteReader()) {
                    while (reader.Read()) {
                        int id = reader.GetInt32(0);
                        int idC = reader.GetInt32(1);
                        float? importo = reader.IsDBNull(2) ? null : reader.GetFloat(2);
                        float? importoPagato = reader.IsDBNull(3) ? null : reader.GetFloat(3);
                        string? rifDoc = reader.IsDBNull(4) ? null : reader.GetString(4);
                        DateOnly dataCreato = DateOnly.FromDateTime(reader.GetDateTime(5));
                        DateOnly? dataChiuso = reader.IsDBNull(6) ? null : DateOnly.FromDateTime(reader.GetDateTime(6));
                        bool isChiuso = reader.GetBoolean(7);
                        dtMovimenti.Rows.Add(id, idC, importo, importoPagato, rifDoc, dataCreato, dataChiuso, isChiuso);
                        movimenti.Add(new Movimento(importo ?? 0, importoPagato, rifDoc ?? "", dataCreato, dataChiuso));
                    }
                    dtMovimenti.AcceptChanges();
                }
            }
        }

        private void SaveChanges() {
            using (var conn = new SqliteConnection(DBConfig.ConnectionString)) {
                //conn.DefaultTimeout = 30;
                conn.Open();

                foreach (DataRow row in dtMovimenti.Rows) {
                    // Recupero dei dati della riga
                    List<string> consideredUpdateColsValues = [];
                    List<string> consideredAddCols = [];
                    List<string> consideredAddValues = [];

                    foreach (DataColumn col in row.Table.Columns) {
                        if (col.ColumnName == "ID" || col.ColumnName == "IDCliente") continue;       // Salto la colonna dell'ID e dell'IDCliente

                        // Cella modificata - SI POTREBBE RISCRIVERE PER RENDERE IL CODICE PIU' EFFICIENTE
                        if (row.RowState == DataRowState.Modified && (col.ColumnName == "IsChiuso" || !Equals(row[col], row[col, DataRowVersion.Original]))) {
                            if (col.ColumnName == "DataCreato" || col.ColumnName == "DataChiuso") {
                                if (row[col] != DBNull.Value) {
                                    DateOnly date = (DateOnly)row[col];
                                    consideredUpdateColsValues.Add($"{col.ColumnName}={string.Concat("\"", date.ToString("o", CultureInfo.InvariantCulture), "\"")}");
                                } else consideredUpdateColsValues.Add($"{col.ColumnName}=NULL");
                            } else if (col.ColumnName == "Importo" || col.ColumnName == "ImportoPagato") {
                                if (row[col] != DBNull.Value) {
                                    float value = (float)row[col];
                                    consideredUpdateColsValues.Add($"{col.ColumnName}={value.ToString("0.00", CultureInfo.InvariantCulture)}");
                                } else consideredUpdateColsValues.Add($"{col.ColumnName}=NULL");
                            } else if (col.ColumnName == "RifDoc") consideredUpdateColsValues.Add($"{col.ColumnName}=\"{row[col]}\"");
                            else if (col.ColumnName == "IsChiuso") consideredUpdateColsValues.Add($"{col.ColumnName}={((bool)row[col] ? 1 : 0)}");
                            else consideredUpdateColsValues.Add($"{col.ColumnName}={row[col].ToString()}");
                        }

                        // Riga aggiunta, controllo se il valore non è aggiunto così che il database assegni i valori default
                        if (row[col] != DBNull.Value) {
                            consideredAddCols.Add(col.ColumnName);

                            if (col.ColumnName == "Importo" || col.ColumnName == "ImportoPagato") {
                                float value = (float)row[col];
                                consideredAddValues.Add(value.ToString("0.00", CultureInfo.InvariantCulture));
                            } else if (col.ColumnName == "DataCreato" || col.ColumnName == "DataChiuso") {
                                DateOnly date = (DateOnly)row[col];
                                consideredAddValues.Add($"\"{date.ToString("o", CultureInfo.InvariantCulture)}\"");
                            } else if (col.ColumnName == "RifDoc") consideredAddValues.Add($"\"{row[col]}\"");
                            else if (col.ColumnName == "IsChiuso") consideredAddValues.Add($"{((bool)row[col] ? 1 : 0)}");
                            else consideredAddValues.Add(row[col].ToString() ?? "NULL");
                        }
                    }

                    using var cmd = conn.CreateCommand();

                    switch (row.RowState) {
                        case DataRowState.Added:
                            string addQuery = $"INSERT INTO Movimenti (IDCliente, {string.Join(", ", consideredAddCols)}) VALUES ({_cliente.IDCliente}, {string.Join(", ", consideredAddValues)})";
                            Debug.WriteLine($"QUERY -> {addQuery}");

                            // Aggiungo la riga
                            cmd.CommandText = addQuery;
                            cmd.ExecuteNonQuery();

                            break;
                        case DataRowState.Modified:
                            string updateQuery = $"UPDATE Movimenti SET {string.Join(", ", consideredUpdateColsValues)} WHERE ID = {row["ID"]}";
                            Debug.WriteLine($"QUERY -> {updateQuery}");

                            // Modifico la riga
                            if (consideredUpdateColsValues.Count != 0) {
                                cmd.CommandText = updateQuery;
                                cmd.ExecuteNonQuery();
                            }

                            break;
                        case DataRowState.Deleted:
                            string deleteQuery = $"DELETE FROM Movimenti WHERE ID = {row["ID"]}";
                            Debug.WriteLine($"QUERY -> {deleteQuery}");

                            // Elimino la riga
                            cmd.CommandText = deleteQuery;
                            cmd.ExecuteNonQuery();

                            break;
                    }

                    Debug.WriteLine($"ID: {row["ID"]}\tState: {row.RowState}");
                }

                dtMovimenti.AcceptChanges();
            }
        }

        private void OnIsChiusoChanged(int rowHandle, bool nuovoValore) {
            DataRow row = gridMovimenti.GetDataRow(rowHandle);

            if (row == null) return;

            row["IsChiuso"] = nuovoValore;

            if (nuovoValore) {
                if (row["DataChiuso"] == DBNull.Value) row["DataChiuso"] = DateOnly.FromDateTime(DateTime.Now);
                row["ImportoPagato"] = row["Importo"];
            } else {
                row["DataChiuso"] = DBNull.Value;
                row["ImportoPagato"] = DBNull.Value;
            }
        }

        private DataTable GetMovimentiByCliente(int idCliente) {
            var movimentiTable = new DataTable("Movimenti");

            movimentiTable.Columns.Add("Importo", typeof(float));
            movimentiTable.Columns.Add("ImportoPagato", typeof(float));
            movimentiTable.Columns.Add("RifDoc", typeof(string));
            movimentiTable.Columns.Add("DataCreato", typeof(DateOnly));
            movimentiTable.Columns.Add("DataChiuso", typeof(DateOnly));
            movimentiTable.Columns.Add("IsChiuso", typeof(bool));

            using (var conn = new SqliteConnection(DBConfig.ConnectionString)) {
                conn.Open();

                using var cmd = conn.CreateCommand();
                cmd.CommandText = @"
                    SELECT Importo, ImportoPagato, RifDoc, DataCreato, DataChiuso, IsChiuso
                    FROM Movimenti
                    WHERE IDCliente = @idCliente
                ";
                cmd.Parameters.AddWithValue("@idCliente", idCliente);

                using (var reader = cmd.ExecuteReader()) {
                    while (reader.Read()) {
                        movimentiTable.Rows.Add(
                            reader.IsDBNull(0) ? 0.0 : reader.GetFloat(0),                              // Importo
                            reader.IsDBNull(1) ? 0.0 : reader.GetFloat(1),                              // ImportoPagato
                            reader.IsDBNull(2) ? null : reader.GetString(2),                            // RifDoc
                            reader.IsDBNull(3) ? null : DateOnly.FromDateTime(reader.GetDateTime(3)),   // DataCreato
                            reader.IsDBNull(4) ? null : DateOnly.FromDateTime(reader.GetDateTime(4)),   // DataChiuso
                            reader.IsDBNull(5) ? false : reader.GetBoolean(5)                           // IsChiuso
                        );
                    }
                }
            }

            return movimentiTable;
        }

        private List<Movimento> GetMovimentiFromHandles(int[] handles) {
            List<Movimento> movimenti = [];

            foreach (int handle in handles) {
                DataRow row = gridMovimenti.GetDataRow(handle);
                Movimento movimento = new Movimento(
                    row.Field<float>("Importo"),
                    row.Field<float?>("ImportoPagato"),
                    row.Field<string>("RifDoc"),
                    row.Field<DateOnly?>("DataCreato"),
                    row.Field<DateOnly?>("DataChiuso")
                );
                movimento.ID = row.Field<int>("ID");
                movimenti.Add(movimento);
            }
            return movimenti;
        }

        private void PresentReportCliente(DataTable table) {
            var report = new ReportCliente();

            report.IsReportFornitore = _cliente.IsFornitore;

            // Imposto i valori di esportazione del report
            report.DisplayName = $"Report{_cliente!.Nome.Trim().Replace(" ", "").ToLower()}";
            report.ExportOptions.Email.RecipientName = _cliente.Nome;
            if (_cliente.EMail != null) report.ExportOptions.Email.RecipientAddress = _cliente.EMail;
            report.ExportOptions.Email.Subject = "Estratto Conto";
            report.ExportOptions.Email.Body = $"Allegato estratto conto.\n\nCordiali saluti.\n\n{settingsHandler.settings.DatiAzienda.AziendaNome}";

            // Imposto i parametri manualmente
            // - Impostazioni
            report.Parameters["MovimentiApertiMese"].Value = settingsHandler.settings.ConditionalFormat?.MovimentiApertiMese;
            report.Parameters["MovimentiChiusi"].Value = settingsHandler.settings.ConditionalFormat?.MovimentiChiusi;

            // - Azienda
            report.Parameters["AziendaNome"].Value = settingsHandler.settings.DatiAzienda.AziendaNome;
            report.Parameters["AziendaIndirizzo"].Value = settingsHandler.settings.DatiAzienda.AziendaIndirizzo;
            report.Parameters["AziendaPIva"].Value = settingsHandler.settings.DatiAzienda.AziendaPIva;
            report.Parameters["AziendaCodFis"].Value = settingsHandler.settings.DatiAzienda.AziendaCodFis;
            report.Parameters["AziendaIban"].Value = settingsHandler.settings.DatiAzienda.AziendaIban;
            report.Parameters["AziendaNomeBanca"].Value = settingsHandler.settings.DatiAzienda.AziendaNomeBanca;
            report.Parameters["AziendaTel"].Value = settingsHandler.settings.DatiAzienda.AziendaTel;
            report.Parameters["AziendaCell"].Value = settingsHandler.settings.DatiAzienda.AziendaCell;
            report.Parameters["AziendaEMail"].Value = settingsHandler.settings.DatiAzienda.AziendaEMail;

            // - Cliente
            report.Parameters["Nome"].Value = _cliente.Nome;
            report.Parameters["PIva"].Value = _cliente.PIva;
            report.Parameters["Cell"].Value = _cliente.Cell;
            report.Parameters["EMail"].Value = _cliente.EMail;

            // Nascondo i parametri
            // - Impostazioni
            report.Parameters["MovimentiApertiMese"].Visible = false;
            report.Parameters["MovimentiChiusi"].Visible = false;

            // - Azienda
            report.Parameters["AziendaNome"].Visible = false;
            report.Parameters["AziendaIndirizzo"].Visible = false;
            report.Parameters["AziendaPIva"].Visible = false;
            report.Parameters["AziendaCodFis"].Visible = false;
            report.Parameters["AziendaIban"].Visible = false;
            report.Parameters["AziendaNomeBanca"].Visible = false;
            report.Parameters["AziendaTel"].Visible = false;
            report.Parameters["AziendaCell"].Visible = false;
            report.Parameters["AziendaEMail"].Visible = false;

            // - Cliente
            report.Parameters["Nome"].Visible = false;
            report.Parameters["PIva"].Visible = false;
            report.Parameters["Cell"].Visible = false;
            report.Parameters["EMail"].Visible = false;

            // Imposto la tabella movimenti come DataSource
            report.DataSource = table;

            // Disattivo la finestra dei parametri
            report.RequestParameters = false;

            // Mostro il report
            var printTool = new ReportPrintTool(report);
            printTool.ShowRibbonPreviewDialog();
        }

        private void UpdateStatusBarTexts() {
            closedRows = rowCount = 0;
            foreach (DataRow row in dtMovimenti.Rows) if (row["IsChiuso"] != DBNull.Value && (bool)row["IsChiuso"]) closedRows++;
            rowCount = dtMovimenti.Rows.Count;
            statusBarTextNumMovimenti.Caption = $"{rowCount} Moviment{(rowCount == 1 ? "o" : "i")}";
            statusBarTextNumMovimentiChiusi.Caption = $"{closedRows} Chius{(closedRows == 1 ? "o" : "i")}";
        }

        private void PositionSommario() {
            if (!isSommarioShowing) return;

            Form parent = this;

            Debug.WriteLine($"Punti finestra\n{parent.Bounds.ToString()}");

            // coordinate CLIENT del parent
            var clientBottomRight = new Point(
                parent.ClientSize.Width,
                parent.ClientSize.Height
            );

            // converto in coordinate SCREEN (DPI-aware)
            var screenBottomRight = parent.PointToScreen(clientBottomRight);

            int x = screenBottomRight.X - sommarioMovimentiSelezionatiForm.Width;
            int y = screenBottomRight.Y - sommarioMovimentiSelezionatiForm.Height + 130;

            // schermo corrente del parent
            Screen screen = Screen.FromControl(parent);

            // ATTENZIONE: WorkingArea ≠ Bounds
            // WorkingArea esclude taskbar
            Rectangle workArea = screen.WorkingArea;

            // ---- CLAMP ORIZZONTALE ----
            if (x < workArea.Left)
                x = workArea.Left;

            if (x + sommarioMovimentiSelezionatiForm.Width > workArea.Right)
                x = workArea.Right - sommarioMovimentiSelezionatiForm.Width;

            // ---- CLAMP VERTICALE ----
            if (y < workArea.Top)
                y = workArea.Top;

            if (y + sommarioMovimentiSelezionatiForm.Height > workArea.Bottom)
                y = workArea.Bottom - sommarioMovimentiSelezionatiForm.Height;

            sommarioMovimentiSelezionatiForm.Location = new Point(x, y);
        }

        private void SubscribeSommarioEvents() {
            sommarioMovimentiSelezionatiForm.FormClosing += SommarioMovimentiSelezionati_FormClosing;
        }

        //EVENTI
        private void SommarioMovimentiSelezionati_FormClosing(object? sender, FormClosingEventArgs e) {
            List<DeltaMovimento> deltaMovimenti = sommarioMovimentiSelezionatiForm.deltaMovimenti;

            foreach (DeltaMovimento delta in deltaMovimenti) {
                Debug.WriteLine($"{delta.ID} - {delta.importoPagato} - {delta.dataChiuso} - {delta.isChiuso}");

                int rowHandle = gridMovimenti.LocateByValue("ID", delta.ID);

                DataRow row = gridMovimenti.GetDataRow(rowHandle);

                if (delta.importoPagato != null && delta.importoPagato != 0) {
                    if (delta.isChiuso) {
                        // 44 - 12 - true
                        OnIsChiusoChanged(rowHandle, delta.isChiuso);
                        row["ImportoPagato"] = delta.importoPagato;
                    } else {
                        // 44 - 12 - false
                        row["ImportoPagato"] = delta.importoPagato;
                    }
                } else {
                    // 44 -  - true oppure 44 - 0 - false
                    OnIsChiusoChanged(rowHandle, delta.isChiuso);
                }

                if (delta.dataChiuso != null) row["DataChiuso"] = delta.dataChiuso;
                else row["DataChiuso"] = DBNull.Value;
            }

            // Pulisco la selezione
            gridMovimenti.ClearSelection();
        }

        private void MovimentiCliente_FormClosing(object sender, FormClosingEventArgs e) {
            SaveChanges();
            this.DialogResult = DialogResult.OK;
        }

        private void gridTest_ValidateRow(object sender, DevExpress.XtraGrid.Views.Base.ValidateRowEventArgs e) {
            Debug.WriteLine("--- VALIDATE ROWS ---");

            var view = sender as DevExpress.XtraGrid.Views.Grid.GridView;
            if (view == null) return;

            // L'utente ha confermato la riga
            DataRow row = gridMovimenti.GetDataRow(e.RowHandle);

            // - Controllo se un movimento con stesso RifDoc e la stessa DataCreato è stato già inserito, nel caso chiedo se continuare o annullare l'inserimento
            bool match = movimenti.Any(m => (m.RifDoc == (string)row["RifDoc"] && m.DataCreato == (DateOnly)row["DataCreato"]));

            if (match) {
                if (XtraMessageBox.Show("Un movimento con lo stesso Rif. Doc. e la stessa Data è già presente. Proseguire con l'inserimento?", "Inserimento Movimento", MessageBoxButtons.YesNo) == DialogResult.No) {
                    // - Se l'utente seleziona NO interrompo l'inserimento e annullo le modifiche
                    e.Valid = false;
                    e.ErrorText = "Il movimento non è stato inserito.";
                    view.CloseEditor();
                    view.CancelUpdateCurrentRow();
                    e.Valid = true;

                    return;
                } else {
                    // - Se l'utente seleziona SI imposto DataCreato al giorno odierno
                    if (row["DataCreato"] == DBNull.Value) row["DataCreato"] = DateOnly.FromDateTime(DateTime.Now);
                }
            }

            UpdateStatusBarTexts();
        }

        private void gridMovimenti_CellValueChanging(object sender, DevExpress.XtraGrid.Views.Base.CellValueChangedEventArgs e) {
            Debug.WriteLine("--- CELL VALUE CHANGING ---");

            // Controllo se il valore cambiato è quello della colonna IsChiuso, nel caso imposto la data di chiusura (solo se la data di chiusura non è già presente)
            //var gridRow = gridMovimenti.GetRow(e.RowHandle);

            if (e.Column.Name == "colIsChiuso") {
                OnIsChiusoChanged(e.RowHandle, (bool)e.Value);
            }

            UpdateStatusBarTexts();
        }

        private void gridMovimenti_RowStyle(object sender, DevExpress.XtraGrid.Views.Grid.RowStyleEventArgs e) {
            object rowIsChiuso = gridMovimenti.GetRowCellValue(e.RowHandle, "IsChiuso");
            object rowOpenDate = gridMovimenti.GetRowCellValue(e.RowHandle, "DataCreato");

            if (rowIsChiuso != DBNull.Value && Convert.ToBoolean(rowIsChiuso)) {
                if (settingsHandler.settings.ConditionalFormat?.MovimentiChiusi ?? true) {
                    // Colore testo attenuato
                    e.Appearance.ForeColor = Color.Gray;

                    // Testo in corsivo
                    e.Appearance.Font = new(e.Appearance.Font, FontStyle.Italic);

                    return;
                }
            } else if (rowOpenDate != DBNull.Value && rowOpenDate != null) {
                if (settingsHandler.settings.ConditionalFormat?.MovimentiApertiMese ?? true) {
                    DateOnly date = (DateOnly)rowOpenDate;
                    var daysTillOpened = DateTime.Today - date.ToDateTime(new(0, 0));

                    if (daysTillOpened.Days >= 30) {
                        // Colore testo in rosso
                        e.Appearance.ForeColor = Color.Red;

                        // Testo in corsivo
                        e.Appearance.Font = new(e.Appearance.Font, FontStyle.Bold);
                    }

                    return;
                }
            }
        }

        private void barButtonReportCompleto_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e) {
            SaveChanges();

            if (dtMovimenti.Rows.Count > 0) {
                if (!String.IsNullOrWhiteSpace(settingsHandler.settings.DatiAzienda.AziendaNome)) {
                    var movimentiTable = GetMovimentiByCliente(_cliente.IDCliente);
                    PresentReportCliente(movimentiTable);
                } else XtraMessageBox.Show("Non è possibile generare il report.\nNon sono stati specificati i dati aziendali.\nRecarsi nelle Impostazioni e poi riprovare.", $"Report {(_cliente.IsFornitore ? "Fornitore" : "Cliente")}", MessageBoxButtons.OK);
            } else XtraMessageBox.Show($"Non è possibile generare il report.\nIl {(_cliente.IsFornitore ? "fornitore" : "cliente")} non possiede movimenti a suo nome.", $"Report {(_cliente.IsFornitore ? "Fornitore" : "Cliente")}", MessageBoxButtons.OK);
        }

        private void barButtonReportDaA_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e) {
            SaveChanges();

            if (dtMovimenti.Rows.Count > 0) {
                if (!String.IsNullOrWhiteSpace(settingsHandler.settings.DatiAzienda.AziendaNome)) {
                    // Apro il dialog per la scelta del range di date
                    DateRange range = new();

                    DialogResult resultDRPForm = dateRangePicker.ShowDialog();

                    if (resultDRPForm == DialogResult.Continue) {
                        Debug.WriteLine($"RANGE DATE -> Da {(dateRangePicker.dataDa != null ? dateRangePicker.dataDa : "null")} - A {(dateRangePicker.dataA != null ? dateRangePicker.dataA : "null")}");

                        var movimentiTable = GetMovimentiByCliente(_cliente.IDCliente);

                        DateOnly? from = dateRangePicker.dataDa;
                        DateOnly? to = dateRangePicker.dataA;

                        var rows = movimentiTable.AsEnumerable();

                        if (from.HasValue && !to.HasValue) {
                            rows = rows.Where(r => {
                                var d = r.Field<DateOnly?>("DataCreato");
                                return d.HasValue && d.Value >= from.Value;
                            });
                        } else if (to.HasValue && !from.HasValue) {
                            rows = rows.Where(r => {
                                var d = r.Field<DateOnly?>("DataCreato");
                                return d.HasValue && d.Value <= to.Value;
                            });
                        } else {
                            rows = rows.Where(r => {
                                var d = r.Field<DateOnly?>("DataCreato");
                                return d.HasValue && d.Value >= from!.Value && d.Value <= to!.Value;
                            });
                        }

                        DataTable table;
                        if (rows.Any()) table = rows.CopyToDataTable();
                        else table = movimentiTable.Clone(); // tabella vuota con stesso schema

                        if (table.Rows.Count > 0) PresentReportCliente(table);
                        else {
                            XtraMessageBox.Show("Nessun movimento nell'intervallo selezionato.", "Report", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                    } else if (resultDRPForm == DialogResult.Cancel) {
                        Debug.WriteLine("OP ANNULLATA");
                    }

                    dateRangePicker.Dispose();
                    dateRangePicker = new();
                } else XtraMessageBox.Show("Non è possibile generare il report.\nNon sono stati specificati i dati aziendali.\nRecarsi nelle Impostazioni e poi riprovare.", $"Report {(_cliente.IsFornitore ? "Fornitore" : "Cliente")}", MessageBoxButtons.OK);
            } else XtraMessageBox.Show($"Non è possibile generare il report.\nIl {(_cliente.IsFornitore ? "fornitore" : "cliente")} non possiede movimenti a suo nome.", $"Report {(_cliente.IsFornitore ? "Fornitore" : "Cliente")}", MessageBoxButtons.OK);
        }

        private void gridMovimenti_RowCountChanged(object sender, EventArgs e) {
            UpdateStatusBarTexts();
        }

        private void gridMovimenti_RowClick(object sender, DevExpress.XtraGrid.Views.Grid.RowClickEventArgs e) {
            if (gridMovimenti.GroupCount == 0 && e.RowHandle >= 0) {
                int selectedIDMovimento = (int)gridMovimenti.GetRowCellValue(e.RowHandle, "ID");
                if (e.Button == MouseButtons.Right) {
                    // Seleziono la riga cliccata e mostro il menu contestuale
                    gridMovimenti.SelectRow(e.RowHandle);
                    popupMenuRow.ShowPopup(Control.MousePosition);

                    // Handler che si auto-rimuove e deseleziona tutte le righe selezionate al Dispose del popup
                    EventHandler disposedHandler = (s, args) => {
                        // Termino eventuali operazioni di selezione in corso
                        gridMovimenti.EndSelection();

                        // Deseleziono esplicitamente tutte le righe selezionate
                        int[] selectedRows = gridMovimenti.GetSelectedRows();
                        foreach (int handle in selectedRows) {
                            gridMovimenti.UnselectRow(handle);
                        }

                        // Fallback: pulisco e annullo eventuali selezioni residue
                        gridMovimenti.ClearSelection();
                        gridMovimenti.CancelSelection();

                        Debug.WriteLine("DISPOSATO");
                    };

                    popupMenuRow.CloseUp += disposedHandler;
                }
            }
        }

        private void barButtonDeleteMovimento_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e) {
            string confirmText;

            // Controllo che la selezione non sia nulla
            if (gridMovimenti.SelectedRowsCount <= 0) return;
            else if (gridMovimenti.SelectedRowsCount == 1)
                confirmText = $"Sei sicuro di voler eliminare il movimento?\nQuesta azione è irreversibile.";
            else
                confirmText = $"Sei sicuro di voler eliminare i movimenti?\nQuesta azione è irreversibile.";

            if (XtraMessageBox.Show(confirmText, "Eliminare", MessageBoxButtons.YesNo, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2) == DialogResult.Yes) {
                Debug.WriteLine(gridMovimenti.SelectedRowsCount);

                if (gridMovimenti.SelectedRowsCount > 0) {
                    DBHandler handler = new DBHandler();

                    int[] ids = new int[gridMovimenti.SelectedRowsCount];
                    int i = 0;
                    foreach (int handle in gridMovimenti.GetSelectedRows()) {
                        int id = (int)gridMovimenti.GetRowCellValue(handle, "ID");
                        Debug.WriteLine($"{handle} - {id}");

                        ids[i] = id;
                        i++;
                    }

                    handler.RemoveMovimenti(ids);

                    dtMovimenti = new();
                    LinkDB();
                }
            }
        }

        private void gridMovimenti_SelectionChanged(object sender, DevExpress.Data.SelectionChangedEventArgs e) {
            int numSel = gridMovimenti.SelectedRowsCount;
            int[] selHandles = gridMovimenti.GetSelectedRows();

            if (numSel >= 2) {
                statusBarTextNumSelezionati.Caption = $"{numSel} Selezionati";
                statusBarTextNumSelezionati.Visibility = DevExpress.XtraBars.BarItemVisibility.Always;

                // Mostro il sommario dei movimenti selezionati
                sommarioMovimentiSelezionatiForm.movimenti = GetMovimentiFromHandles(selHandles);
                if (!isSommarioShowing) {
                    sommarioMovimentiSelezionatiForm.Show(this);

                    isSommarioShowing = true;
                }

                PositionSommario();
            } else {
                statusBarTextNumSelezionati.Visibility = DevExpress.XtraBars.BarItemVisibility.Never;

                // Nascondo il sommario dei movimenti selezionati
                if (isSommarioShowing) {
                    sommarioMovimentiSelezionatiForm.Dispose();
                    sommarioMovimentiSelezionatiForm = new();

                    SubscribeSommarioEvents();

                    isSommarioShowing = false;
                }
            }
        }

        private void MovimentiCliente_Move(object sender, EventArgs e) {
            PositionSommario();
        }

        private void MovimentiCliente_Resize(object sender, EventArgs e) {
            PositionSommario();
        }

        private void gridMovimenti_RowUpdated(object sender, DevExpress.XtraGrid.Views.Base.RowObjectEventArgs e) {
            SaveChanges();
            dtMovimenti = new();
            LinkDB();
        }

        private void gridMovimenti_KeyDown(object sender, KeyEventArgs e) {
            if (e.KeyCode == Keys.Enter) {
                if (gridMovimenti.IsEditing && !gridMovimenti.IsNewItemRow(gridMovimenti.FocusedRowHandle)) {
                    int currentRowHandle = gridMovimenti.FocusedRowHandle;

                    gridMovimenti.CloseEditor();
                    gridMovimenti.UpdateCurrentRow();

                    gridMovimenti.FocusedRowHandle = currentRowHandle;
                    //gridMovimenti.SelectRow(currentRowHandle);

                    e.Handled = true;
                }
            } else if (e.KeyCode == Keys.Escape) {
                gridMovimenti.CloseEditor();
                gridMovimenti.CancelUpdateCurrentRow();
                gridMovimenti.FocusedRowHandle = 0;
            }
        }
    }
}
