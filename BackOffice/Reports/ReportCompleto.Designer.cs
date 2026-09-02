namespace BackOffice.Reports {
    partial class ReportCompleto {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing) {
            if (disposing && (components != null)) {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent() {
            DevExpress.XtraReports.UI.XRSummary xrSummary1 = new DevExpress.XtraReports.UI.XRSummary();
            DevExpress.XtraReports.UI.XRSummary xrSummary2 = new DevExpress.XtraReports.UI.XRSummary();
            DevExpress.XtraReports.Parameters.GroupLayoutItem groupLayoutItem1 = new DevExpress.XtraReports.Parameters.GroupLayoutItem("Impostazioni", true);
            DevExpress.XtraReports.Parameters.GroupLayoutItem groupLayoutItem2 = new DevExpress.XtraReports.Parameters.GroupLayoutItem("Sorting", true);
            DevExpress.XtraReports.Parameters.GroupLayoutItem groupLayoutItem3 = new DevExpress.XtraReports.Parameters.GroupLayoutItem("Azienda", true);
            this.MovimentiApertiMese = new DevExpress.XtraReports.Parameters.Parameter();
            this.IsReportFornitore = new DevExpress.XtraReports.Parameters.Parameter();
            this.SortColumn = new DevExpress.XtraReports.Parameters.Parameter();
            this.SortOrder = new DevExpress.XtraReports.Parameters.Parameter();
            this.AziendaNome = new DevExpress.XtraReports.Parameters.Parameter();
            this.AziendaIndirizzo = new DevExpress.XtraReports.Parameters.Parameter();
            this.AziendaPIva = new DevExpress.XtraReports.Parameters.Parameter();
            this.AziendaCodFis = new DevExpress.XtraReports.Parameters.Parameter();
            this.AziendaIban = new DevExpress.XtraReports.Parameters.Parameter();
            this.AziendaTel = new DevExpress.XtraReports.Parameters.Parameter();
            this.AziendaEMail = new DevExpress.XtraReports.Parameters.Parameter();
            this.AziendaCell = new DevExpress.XtraReports.Parameters.Parameter();
            this.TopMargin = new DevExpress.XtraReports.UI.TopMarginBand();
            this.BottomMargin = new DevExpress.XtraReports.UI.BottomMarginBand();
            this.xrLabel2 = new DevExpress.XtraReports.UI.XRLabel();
            this.xrLabel3 = new DevExpress.XtraReports.UI.XRLabel();
            this.Detail = new DevExpress.XtraReports.UI.DetailBand();
            this.xrTableMovimento = new DevExpress.XtraReports.UI.XRTable();
            this.xrTableRowMovimento = new DevExpress.XtraReports.UI.XRTableRow();
            this.xrTableCell4 = new DevExpress.XtraReports.UI.XRTableCell();
            this.xrTableCellDataCreato = new DevExpress.XtraReports.UI.XRTableCell();
            this.xrTableCellRifDoc = new DevExpress.XtraReports.UI.XRTableCell();
            this.xrTableCellDataChiuso = new DevExpress.XtraReports.UI.XRTableCell();
            this.xrTableCellImporto = new DevExpress.XtraReports.UI.XRTableCell();
            this.xrTableCellImportoPagato = new DevExpress.XtraReports.UI.XRTableCell();
            this.xrTableCellIsChiuso = new DevExpress.XtraReports.UI.XRTableCell();
            this.ReportHeader = new DevExpress.XtraReports.UI.ReportHeaderBand();
            this.xrLabel4 = new DevExpress.XtraReports.UI.XRLabel();
            this.xrLabel1 = new DevExpress.XtraReports.UI.XRLabel();
            this.pictureAziendaLogo = new DevExpress.XtraReports.UI.XRPictureBox();
            this.labelAziendaNome = new DevExpress.XtraReports.UI.XRLabel();
            this.labelAziendaIndirizzo = new DevExpress.XtraReports.UI.XRLabel();
            this.labelAziendaDatiFiscali = new DevExpress.XtraReports.UI.XRLabel();
            this.labelAziendaContatti = new DevExpress.XtraReports.UI.XRLabel();
            this.xrLine1 = new DevExpress.XtraReports.UI.XRLine();
            this.GroupHeaderSummaries = new DevExpress.XtraReports.UI.GroupHeaderBand();
            this.xrTableHeaders = new DevExpress.XtraReports.UI.XRTable();
            this.xrTableRowHeaders = new DevExpress.XtraReports.UI.XRTableRow();
            this.xrTableHeaderNome = new DevExpress.XtraReports.UI.XRTableCell();
            this.xrTableHeaderDataCreato = new DevExpress.XtraReports.UI.XRTableCell();
            this.xrTableHeaderRifDoc = new DevExpress.XtraReports.UI.XRTableCell();
            this.xrTableHeaderDataChiuso = new DevExpress.XtraReports.UI.XRTableCell();
            this.xrTableHeaderImporto = new DevExpress.XtraReports.UI.XRTableCell();
            this.xrTableHeaderImportoPagato = new DevExpress.XtraReports.UI.XRTableCell();
            this.xrTableHeaderSaldo = new DevExpress.XtraReports.UI.XRTableCell();
            this.xrPageInfoPageNum = new DevExpress.XtraReports.UI.XRPageInfo();
            this.GroupFooterSummaries = new DevExpress.XtraReports.UI.GroupFooterBand();
            this.xrTable1 = new DevExpress.XtraReports.UI.XRTable();
            this.xrTableRow1 = new DevExpress.XtraReports.UI.XRTableRow();
            this.xrTableCell1 = new DevExpress.XtraReports.UI.XRTableCell();
            this.xrTableCellSummaryImporto = new DevExpress.XtraReports.UI.XRTableCell();
            this.xrTableCellSummaryImportoPagato = new DevExpress.XtraReports.UI.XRTableCell();
            this.xrTableCellSummaryCredito = new DevExpress.XtraReports.UI.XRTableCell();
            ((System.ComponentModel.ISupportInitialize)(this.xrTableMovimento)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.xrTableHeaders)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.xrTable1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this)).BeginInit();
            // 
            // MovimentiApertiMese
            // 
            this.MovimentiApertiMese.Description = "Movimenti aperti da 30 o più giorni";
            this.MovimentiApertiMese.Name = "MovimentiApertiMese";
            this.MovimentiApertiMese.Type = typeof(bool);
            this.MovimentiApertiMese.ValueInfo = "True";
            // 
            // IsReportFornitore
            // 
            this.IsReportFornitore.Description = "Indica se il report completo è dei crediti dei clienti o dei debiti ai fornitori";
            this.IsReportFornitore.Name = "IsReportFornitore";
            this.IsReportFornitore.Type = typeof(bool);
            this.IsReportFornitore.ValueInfo = "False";
            // 
            // SortColumn
            // 
            this.SortColumn.Description = "Colonna per cui si sta ordinando la lista dei movimenti";
            this.SortColumn.Name = "SortColumn";
            this.SortColumn.ValueInfo = "Nome";
            // 
            // SortOrder
            // 
            this.SortOrder.Description = "Ordine dell\'ordinamento della colonna dei movimenti aperti (False -> Asc, True ->" +
    " Des)";
            this.SortOrder.Name = "SortOrder";
            this.SortOrder.Type = typeof(bool);
            this.SortOrder.ValueInfo = "False";
            // 
            // AziendaNome
            // 
            this.AziendaNome.Description = "Nome dell\'azienda";
            this.AziendaNome.Name = "AziendaNome";
            // 
            // AziendaIndirizzo
            // 
            this.AziendaIndirizzo.AllowNull = true;
            this.AziendaIndirizzo.Description = "Indirizzo legale dell\'azienda";
            this.AziendaIndirizzo.Name = "AziendaIndirizzo";
            // 
            // AziendaPIva
            // 
            this.AziendaPIva.AllowNull = true;
            this.AziendaPIva.Description = "P. IVA dell\'azienda";
            this.AziendaPIva.Name = "AziendaPIva";
            // 
            // AziendaCodFis
            // 
            this.AziendaCodFis.AllowNull = true;
            this.AziendaCodFis.Description = "Codice Fiscale dell\'azienda";
            this.AziendaCodFis.Name = "AziendaCodFis";
            // 
            // AziendaIban
            // 
            this.AziendaIban.AllowNull = true;
            this.AziendaIban.Description = "IBAN dell\'azienda";
            this.AziendaIban.Name = "AziendaIban";
            // 
            // AziendaTel
            // 
            this.AziendaTel.AllowNull = true;
            this.AziendaTel.Description = "Numero di telefono dell\'azienda o di un referente";
            this.AziendaTel.Name = "AziendaTel";
            // 
            // AziendaEMail
            // 
            this.AziendaEMail.AllowNull = true;
            this.AziendaEMail.Description = "Indirizzo e-mail dell\'azienda o di un referente";
            this.AziendaEMail.Name = "AziendaEMail";
            // 
            // AziendaCell
            // 
            this.AziendaCell.AllowNull = true;
            this.AziendaCell.Description = "Numero di cellulare dell\'azienda o di un referente";
            this.AziendaCell.Name = "AziendaCell";
            // 
            // TopMargin
            // 
            this.TopMargin.Name = "TopMargin";
            // 
            // BottomMargin
            // 
            this.BottomMargin.Controls.AddRange(new DevExpress.XtraReports.UI.XRControl[] {
            this.xrLabel2,
            this.xrLabel3});
            this.BottomMargin.Name = "BottomMargin";
            // 
            // xrLabel2
            // 
            this.xrLabel2.Font = new DevExpress.Drawing.DXFont("Arial", 1.5F);
            this.xrLabel2.LocationFloat = new DevExpress.Utils.PointFloat(9.536741E-05F, 0F);
            this.xrLabel2.Multiline = true;
            this.xrLabel2.Name = "xrLabel2";
            this.xrLabel2.Padding = new DevExpress.XtraPrinting.PaddingInfo(2F, 2F, 0F, 0F, 100F);
            this.xrLabel2.SizeF = new System.Drawing.SizeF(32.98619F, 3.72917F);
            this.xrLabel2.StylePriority.UseFont = false;
            this.xrLabel2.StylePriority.UseTextAlignment = false;
            this.xrLabel2.Text = "Designed by Filippo Battaglin";
            this.xrLabel2.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleLeft;
            // 
            // xrLabel3
            // 
            this.xrLabel3.Font = new DevExpress.Drawing.DXFont("Arial", 1.5F);
            this.xrLabel3.LocationFloat = new DevExpress.Utils.PointFloat(593.7824F, 0F);
            this.xrLabel3.Multiline = true;
            this.xrLabel3.Name = "xrLabel3";
            this.xrLabel3.Padding = new DevExpress.XtraPrinting.PaddingInfo(2F, 2F, 0F, 0F, 100F);
            this.xrLabel3.SizeF = new System.Drawing.SizeF(32.98619F, 3.72917F);
            this.xrLabel3.StylePriority.UseFont = false;
            this.xrLabel3.StylePriority.UseTextAlignment = false;
            this.xrLabel3.Text = "Version 1.1.1";
            this.xrLabel3.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight;
            // 
            // Detail
            // 
            this.Detail.Controls.AddRange(new DevExpress.XtraReports.UI.XRControl[] {
            this.xrTableMovimento});
            this.Detail.HeightF = 35F;
            this.Detail.Name = "Detail";
            // 
            // xrTableMovimento
            // 
            this.xrTableMovimento.LocationFloat = new DevExpress.Utils.PointFloat(0F, 0F);
            this.xrTableMovimento.Name = "xrTableMovimento";
            this.xrTableMovimento.Padding = new DevExpress.XtraPrinting.PaddingInfo(2F, 2F, 0F, 0F, 100F);
            this.xrTableMovimento.Rows.AddRange(new DevExpress.XtraReports.UI.XRTableRow[] {
            this.xrTableRowMovimento});
            this.xrTableMovimento.SizeF = new System.Drawing.SizeF(626.7717F, 25F);
            // 
            // xrTableRowMovimento
            // 
            this.xrTableRowMovimento.Cells.AddRange(new DevExpress.XtraReports.UI.XRTableCell[] {
            this.xrTableCell4,
            this.xrTableCellDataCreato,
            this.xrTableCellRifDoc,
            this.xrTableCellDataChiuso,
            this.xrTableCellImporto,
            this.xrTableCellImportoPagato,
            this.xrTableCellIsChiuso});
            this.xrTableRowMovimento.Name = "xrTableRowMovimento";
            this.xrTableRowMovimento.Weight = 1D;
            // 
            // xrTableCell4
            // 
            this.xrTableCell4.ExpressionBindings.AddRange(new DevExpress.XtraReports.UI.ExpressionBinding[] {
            new DevExpress.XtraReports.UI.ExpressionBinding("BeforePrint", "Font.Bold", "DateDiffDay(\n\t[DataCreato], \n\tAddDays(Today(), -30)\n) > 30 && ?MovimentiApertiMes" +
                    "e"),
            new DevExpress.XtraReports.UI.ExpressionBinding("BeforePrint", "ForeColor", "Iif(\n\tDateDiffDay(\n\t\t[DataCreato], \n\t\tAddDays(Today(), -30)\n\t) > 30 && ?Movimenti" +
                    "ApertiMese, \n\t\'Red\', \n\t\'Black\'\n)\n")});
            this.xrTableCell4.Multiline = true;
            this.xrTableCell4.Name = "xrTableCell4";
            this.xrTableCell4.StylePriority.UseTextAlignment = false;
            this.xrTableCell4.Text = "[Nome]";
            this.xrTableCell4.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleCenter;
            this.xrTableCell4.Weight = 1.5389454880041447D;
            // 
            // xrTableCellDataCreato
            // 
            this.xrTableCellDataCreato.ExpressionBindings.AddRange(new DevExpress.XtraReports.UI.ExpressionBinding[] {
            new DevExpress.XtraReports.UI.ExpressionBinding("BeforePrint", "Font.Bold", "DateDiffDay(\n\t[DataCreato], \n\tAddDays(Today(), -30)\n) > 30 && ?MovimentiApertiMes" +
                    "e\n"),
            new DevExpress.XtraReports.UI.ExpressionBinding("BeforePrint", "ForeColor", "Iif(\n\tDateDiffDay(\n\t\t[DataCreato], \n\t\tAddDays(Today(), -30)\n\t) > 30 && ?Movimenti" +
                    "ApertiMese, \n\t\'Red\', \n\t\'Black\'\n)\n\n")});
            this.xrTableCellDataCreato.Multiline = true;
            this.xrTableCellDataCreato.Name = "xrTableCellDataCreato";
            this.xrTableCellDataCreato.StylePriority.UseTextAlignment = false;
            this.xrTableCellDataCreato.Text = "[DataCreato]";
            this.xrTableCellDataCreato.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleCenter;
            this.xrTableCellDataCreato.TextFormatString = "{0:dd/MM/yyyy}";
            this.xrTableCellDataCreato.Weight = 1.5389454880041447D;
            // 
            // xrTableCellRifDoc
            // 
            this.xrTableCellRifDoc.ExpressionBindings.AddRange(new DevExpress.XtraReports.UI.ExpressionBinding[] {
            new DevExpress.XtraReports.UI.ExpressionBinding("BeforePrint", "Font.Bold", "DateDiffDay(\n\t[DataCreato], \n\tAddDays(Today(), -30)\n) > 30 && ?MovimentiApertiMes" +
                    "e\n"),
            new DevExpress.XtraReports.UI.ExpressionBinding("BeforePrint", "ForeColor", "Iif(\n\tDateDiffDay(\n\t\t[DataCreato], \n\t\tAddDays(Today(), -30)\n\t) > 30 && ?Movimenti" +
                    "ApertiMese, \n\t\'Red\', \n\t\'Black\'\n)\n\n")});
            this.xrTableCellRifDoc.Multiline = true;
            this.xrTableCellRifDoc.Name = "xrTableCellRifDoc";
            this.xrTableCellRifDoc.StylePriority.UseForeColor = false;
            this.xrTableCellRifDoc.StylePriority.UseTextAlignment = false;
            this.xrTableCellRifDoc.Text = "[RifDoc]";
            this.xrTableCellRifDoc.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleCenter;
            this.xrTableCellRifDoc.Weight = 0.83510671258745117D;
            // 
            // xrTableCellDataChiuso
            // 
            this.xrTableCellDataChiuso.ExpressionBindings.AddRange(new DevExpress.XtraReports.UI.ExpressionBinding[] {
            new DevExpress.XtraReports.UI.ExpressionBinding("BeforePrint", "ForeColor", "Iif(\n\tDateDiffDay(\n\t\t[DataCreato], \n\t\tAddDays(Today(), -30)\n\t) > 30 && ?Movimenti" +
                    "ApertiMese, \n\t\'Red\', \n\t\'Black\'\n)"),
            new DevExpress.XtraReports.UI.ExpressionBinding("BeforePrint", "Font.Bold", "DateDiffDay(\n\t[DataCreato], \n\tAddDays(Today(), -30)\n) > 30 && ?MovimentiApertiMes" +
                    "e"),
            new DevExpress.XtraReports.UI.ExpressionBinding("BeforePrint", "Visible", "Iif(?IsReportFornitore, True, False)")});
            this.xrTableCellDataChiuso.Multiline = true;
            this.xrTableCellDataChiuso.Name = "xrTableCellDataChiuso";
            this.xrTableCellDataChiuso.StylePriority.UseTextAlignment = false;
            this.xrTableCellDataChiuso.Text = "[DataChiuso]";
            this.xrTableCellDataChiuso.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight;
            this.xrTableCellDataChiuso.Weight = 1.0096118288931308D;
            // 
            // xrTableCellImporto
            // 
            this.xrTableCellImporto.ExpressionBindings.AddRange(new DevExpress.XtraReports.UI.ExpressionBinding[] {
            new DevExpress.XtraReports.UI.ExpressionBinding("BeforePrint", "Text", "FormatString(\'{0:c2}\', [Importo])"),
            new DevExpress.XtraReports.UI.ExpressionBinding("BeforePrint", "Font.Bold", "DateDiffDay(\n\t[DataCreato], \n\tAddDays(Today(), -30)\n) > 30 && ?MovimentiApertiMes" +
                    "e\n"),
            new DevExpress.XtraReports.UI.ExpressionBinding("BeforePrint", "ForeColor", "Iif(\n\tDateDiffDay(\n\t\t[DataCreato], \n\t\tAddDays(Today(), -30)\n\t) > 30 && ?Movimenti" +
                    "ApertiMese, \n\t\'Red\', \n\t\'Black\'\n)\n\n")});
            this.xrTableCellImporto.Multiline = true;
            this.xrTableCellImporto.Name = "xrTableCellImporto";
            this.xrTableCellImporto.StylePriority.UseTextAlignment = false;
            this.xrTableCellImporto.Text = "[Importo]";
            this.xrTableCellImporto.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight;
            this.xrTableCellImporto.TextFormatString = "{0:c2}";
            this.xrTableCellImporto.Weight = 1.114314714813621D;
            // 
            // xrTableCellImportoPagato
            // 
            this.xrTableCellImportoPagato.ExpressionBindings.AddRange(new DevExpress.XtraReports.UI.ExpressionBinding[] {
            new DevExpress.XtraReports.UI.ExpressionBinding("BeforePrint", "Text", "FormatString(\'{0:c2}\', [ImportoPagato])"),
            new DevExpress.XtraReports.UI.ExpressionBinding("BeforePrint", "Font.Bold", "DateDiffDay(\n\t[DataCreato], \n\tAddDays(Today(), -30)\n) > 30 && ?MovimentiApertiMes" +
                    "e\n"),
            new DevExpress.XtraReports.UI.ExpressionBinding("BeforePrint", "ForeColor", "Iif(\n\tDateDiffDay(\n\t\t[DataCreato], \n\t\tAddDays(Today(), -30)\n\t) > 30 && ?Movimenti" +
                    "ApertiMese, \n\t\'Red\', \n\t\'Black\'\n)\n\n")});
            this.xrTableCellImportoPagato.Multiline = true;
            this.xrTableCellImportoPagato.Name = "xrTableCellImportoPagato";
            this.xrTableCellImportoPagato.StylePriority.UseTextAlignment = false;
            this.xrTableCellImportoPagato.Text = "[ImportoPagato]";
            this.xrTableCellImportoPagato.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight;
            this.xrTableCellImportoPagato.TextFormatString = "{0:c2}";
            this.xrTableCellImportoPagato.Weight = 1.1143148760940684D;
            // 
            // xrTableCellIsChiuso
            // 
            this.xrTableCellIsChiuso.ExpressionBindings.AddRange(new DevExpress.XtraReports.UI.ExpressionBinding[] {
            new DevExpress.XtraReports.UI.ExpressionBinding("BeforePrint", "Text", "[Importo] - [ImportoPagato]"),
            new DevExpress.XtraReports.UI.ExpressionBinding("BeforePrint", "Font.Bold", "DateDiffDay(\n\t[DataCreato], \n\tAddDays(Today(), -30)\n) > 30 && ?MovimentiApertiMes" +
                    "e\n"),
            new DevExpress.XtraReports.UI.ExpressionBinding("BeforePrint", "ForeColor", "Iif(\n\tDateDiffDay(\n\t\t[DataCreato], \n\t\tAddDays(Today(), -30)\n\t) > 30 && ?Movimenti" +
                    "ApertiMese, \n\t\'Red\', \n\t\'Black\'\n)\n\n")});
            this.xrTableCellIsChiuso.Multiline = true;
            this.xrTableCellIsChiuso.Name = "xrTableCellIsChiuso";
            this.xrTableCellIsChiuso.StylePriority.UseTextAlignment = false;
            this.xrTableCellIsChiuso.Text = "[IsChiuso]";
            this.xrTableCellIsChiuso.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight;
            this.xrTableCellIsChiuso.TextFormatString = "{0:c2}";
            this.xrTableCellIsChiuso.Weight = 1.0096118288931308D;
            // 
            // ReportHeader
            // 
            this.ReportHeader.Controls.AddRange(new DevExpress.XtraReports.UI.XRControl[] {
            this.xrLabel4,
            this.xrLabel1,
            this.pictureAziendaLogo,
            this.labelAziendaNome,
            this.labelAziendaIndirizzo,
            this.labelAziendaDatiFiscali,
            this.labelAziendaContatti,
            this.xrLine1});
            this.ReportHeader.HeightF = 183.3958F;
            this.ReportHeader.Name = "ReportHeader";
            // 
            // xrLabel4
            // 
            this.xrLabel4.ExpressionBindings.AddRange(new DevExpress.XtraReports.UI.ExpressionBinding[] {
            new DevExpress.XtraReports.UI.ExpressionBinding("BeforePrint", "Text", "Concat(\'Ordinato per \', Lower(?SortColumn), \' in ordine \', Iif(?SortOrder, \'decre" +
                    "scente\', \'crescente\'))")});
            this.xrLabel4.Font = new DevExpress.Drawing.DXFont("Arial", 8F);
            this.xrLabel4.ForeColor = System.Drawing.Color.Gray;
            this.xrLabel4.LocationFloat = new DevExpress.Utils.PointFloat(157.4978F, 160.3958F);
            this.xrLabel4.Multiline = true;
            this.xrLabel4.Name = "xrLabel4";
            this.xrLabel4.Padding = new DevExpress.XtraPrinting.PaddingInfo(2F, 2F, 0F, 0F, 100F);
            this.xrLabel4.SizeF = new System.Drawing.SizeF(469.2707F, 23F);
            this.xrLabel4.StylePriority.UseFont = false;
            this.xrLabel4.StylePriority.UseForeColor = false;
            this.xrLabel4.StylePriority.UseTextAlignment = false;
            this.xrLabel4.Text = "Ordinato per ?SortColumn in ordine ?SortOrder";
            this.xrLabel4.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleLeft;
            // 
            // xrLabel1
            // 
            this.xrLabel1.Font = new DevExpress.Drawing.DXFont("Arial", 13F, DevExpress.Drawing.DXFontStyle.Bold);
            this.xrLabel1.LocationFloat = new DevExpress.Utils.PointFloat(0F, 160.3958F);
            this.xrLabel1.Multiline = true;
            this.xrLabel1.Name = "xrLabel1";
            this.xrLabel1.Padding = new DevExpress.XtraPrinting.PaddingInfo(2F, 2F, 0F, 0F, 100F);
            this.xrLabel1.SizeF = new System.Drawing.SizeF(157.4978F, 23F);
            this.xrLabel1.StylePriority.UseFont = false;
            this.xrLabel1.Text = "Report Completo";
            // 
            // pictureAziendaLogo
            // 
            this.pictureAziendaLogo.LocationFloat = new DevExpress.Utils.PointFloat(3.178914E-05F, 0F);
            this.pictureAziendaLogo.Name = "pictureAziendaLogo";
            this.pictureAziendaLogo.SizeF = new System.Drawing.SizeF(137.7949F, 75.93746F);
            this.pictureAziendaLogo.Sizing = DevExpress.XtraPrinting.ImageSizeMode.ZoomImage;
            this.pictureAziendaLogo.BeforePrint += new DevExpress.XtraReports.UI.BeforePrintEventHandler(this.pictureAziendaLogo_BeforePrint);
            // 
            // labelAziendaNome
            // 
            this.labelAziendaNome.ExpressionBindings.AddRange(new DevExpress.XtraReports.UI.ExpressionBinding[] {
            new DevExpress.XtraReports.UI.ExpressionBinding("BeforePrint", "Text", "?AziendaNome")});
            this.labelAziendaNome.Font = new DevExpress.Drawing.DXFont("Arial", 15F, DevExpress.Drawing.DXFontStyle.Bold);
            this.labelAziendaNome.LocationFloat = new DevExpress.Utils.PointFloat(157.0663F, 11.89585F);
            this.labelAziendaNome.Multiline = true;
            this.labelAziendaNome.Name = "labelAziendaNome";
            this.labelAziendaNome.Padding = new DevExpress.XtraPrinting.PaddingInfo(2F, 2F, 0F, 0F, 100F);
            this.labelAziendaNome.SizeF = new System.Drawing.SizeF(469.7054F, 28.20833F);
            this.labelAziendaNome.StylePriority.UseFont = false;
            // 
            // labelAziendaIndirizzo
            // 
            this.labelAziendaIndirizzo.ExpressionBindings.AddRange(new DevExpress.XtraReports.UI.ExpressionBinding[] {
            new DevExpress.XtraReports.UI.ExpressionBinding("BeforePrint", "Text", "?AziendaIndirizzo")});
            this.labelAziendaIndirizzo.LocationFloat = new DevExpress.Utils.PointFloat(157.069F, 40.10418F);
            this.labelAziendaIndirizzo.Multiline = true;
            this.labelAziendaIndirizzo.Name = "labelAziendaIndirizzo";
            this.labelAziendaIndirizzo.Padding = new DevExpress.XtraPrinting.PaddingInfo(2F, 2F, 0F, 0F, 100F);
            this.labelAziendaIndirizzo.SizeF = new System.Drawing.SizeF(469.7028F, 23F);
            // 
            // labelAziendaDatiFiscali
            // 
            this.labelAziendaDatiFiscali.ExpressionBindings.AddRange(new DevExpress.XtraReports.UI.ExpressionBinding[] {
            new DevExpress.XtraReports.UI.ExpressionBinding("BeforePrint", "Text", "Concat(\'Partita IVA: \', ?AziendaPIva, \' - Codice Fiscale: \', ?AziendaCodFis, \' - " +
                    "IBAN: \', ?AziendaIban)")});
            this.labelAziendaDatiFiscali.Font = new DevExpress.Drawing.DXFont("Arial", 8F);
            this.labelAziendaDatiFiscali.LocationFloat = new DevExpress.Utils.PointFloat(3.178914E-05F, 89.39581F);
            this.labelAziendaDatiFiscali.Multiline = true;
            this.labelAziendaDatiFiscali.Name = "labelAziendaDatiFiscali";
            this.labelAziendaDatiFiscali.Padding = new DevExpress.XtraPrinting.PaddingInfo(2F, 2F, 0F, 0F, 100F);
            this.labelAziendaDatiFiscali.SizeF = new System.Drawing.SizeF(626.7686F, 23F);
            this.labelAziendaDatiFiscali.StylePriority.UseFont = false;
            // 
            // labelAziendaContatti
            // 
            this.labelAziendaContatti.ExpressionBindings.AddRange(new DevExpress.XtraReports.UI.ExpressionBinding[] {
            new DevExpress.XtraReports.UI.ExpressionBinding("BeforePrint", "Text", "Concat(\'Telefono: \', ?AziendaTel, \' - Cell: \', ?AziendaCell, \' - E-Mail: \', ?Azie" +
                    "ndaEMail)")});
            this.labelAziendaContatti.Font = new DevExpress.Drawing.DXFont("Arial", 8F);
            this.labelAziendaContatti.LocationFloat = new DevExpress.Utils.PointFloat(9.536743E-05F, 112.3958F);
            this.labelAziendaContatti.Multiline = true;
            this.labelAziendaContatti.Name = "labelAziendaContatti";
            this.labelAziendaContatti.Padding = new DevExpress.XtraPrinting.PaddingInfo(2F, 2F, 0F, 0F, 100F);
            this.labelAziendaContatti.SizeF = new System.Drawing.SizeF(626.7717F, 23F);
            this.labelAziendaContatti.StylePriority.UseFont = false;
            // 
            // xrLine1
            // 
            this.xrLine1.LineWidth = 2F;
            this.xrLine1.LocationFloat = new DevExpress.Utils.PointFloat(0F, 135.3958F);
            this.xrLine1.Name = "xrLine1";
            this.xrLine1.SizeF = new System.Drawing.SizeF(626.77F, 25F);
            // 
            // GroupHeaderSummaries
            // 
            this.GroupHeaderSummaries.Controls.AddRange(new DevExpress.XtraReports.UI.XRControl[] {
            this.xrTableHeaders,
            this.xrPageInfoPageNum});
            this.GroupHeaderSummaries.HeightF = 65.00002F;
            this.GroupHeaderSummaries.Name = "GroupHeaderSummaries";
            // 
            // xrTableHeaders
            // 
            this.xrTableHeaders.BackColor = System.Drawing.Color.Gray;
            this.xrTableHeaders.ForeColor = System.Drawing.Color.WhiteSmoke;
            this.xrTableHeaders.LocationFloat = new DevExpress.Utils.PointFloat(0F, 20.00001F);
            this.xrTableHeaders.Name = "xrTableHeaders";
            this.xrTableHeaders.Padding = new DevExpress.XtraPrinting.PaddingInfo(2F, 2F, 0F, 0F, 100F);
            this.xrTableHeaders.Rows.AddRange(new DevExpress.XtraReports.UI.XRTableRow[] {
            this.xrTableRowHeaders});
            this.xrTableHeaders.SizeF = new System.Drawing.SizeF(626.7717F, 45F);
            this.xrTableHeaders.StylePriority.UseBackColor = false;
            this.xrTableHeaders.StylePriority.UseBorders = false;
            this.xrTableHeaders.StylePriority.UseForeColor = false;
            // 
            // xrTableRowHeaders
            // 
            this.xrTableRowHeaders.Cells.AddRange(new DevExpress.XtraReports.UI.XRTableCell[] {
            this.xrTableHeaderNome,
            this.xrTableHeaderDataCreato,
            this.xrTableHeaderRifDoc,
            this.xrTableHeaderDataChiuso,
            this.xrTableHeaderImporto,
            this.xrTableHeaderImportoPagato,
            this.xrTableHeaderSaldo});
            this.xrTableRowHeaders.Font = new DevExpress.Drawing.DXFont("Arial", 9.75F, DevExpress.Drawing.DXFontStyle.Bold);
            this.xrTableRowHeaders.Name = "xrTableRowHeaders";
            this.xrTableRowHeaders.StylePriority.UseFont = false;
            this.xrTableRowHeaders.Weight = 11.5D;
            // 
            // xrTableHeaderNome
            // 
            this.xrTableHeaderNome.ExpressionBindings.AddRange(new DevExpress.XtraReports.UI.ExpressionBinding[] {
            new DevExpress.XtraReports.UI.ExpressionBinding("BeforePrint", "Font.Underline", "Iif(?SortColumn == \'Nome\', TRUE, FALSE)")});
            this.xrTableHeaderNome.Multiline = true;
            this.xrTableHeaderNome.Name = "xrTableHeaderNome";
            this.xrTableHeaderNome.StylePriority.UseTextAlignment = false;
            this.xrTableHeaderNome.Text = "Nome\r\n";
            this.xrTableHeaderNome.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleCenter;
            this.xrTableHeaderNome.Weight = 2.6381909271257218D;
            // 
            // xrTableHeaderDataCreato
            // 
            this.xrTableHeaderDataCreato.ExpressionBindings.AddRange(new DevExpress.XtraReports.UI.ExpressionBinding[] {
            new DevExpress.XtraReports.UI.ExpressionBinding("BeforePrint", "Font.Underline", "Iif(?SortColumn == \'Data\', TRUE, FALSE)")});
            this.xrTableHeaderDataCreato.Multiline = true;
            this.xrTableHeaderDataCreato.Name = "xrTableHeaderDataCreato";
            this.xrTableHeaderDataCreato.StylePriority.UseTextAlignment = false;
            this.xrTableHeaderDataCreato.Text = "Data";
            this.xrTableHeaderDataCreato.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleCenter;
            this.xrTableHeaderDataCreato.Weight = 2.6381909271257218D;
            // 
            // xrTableHeaderRifDoc
            // 
            this.xrTableHeaderRifDoc.ExpressionBindings.AddRange(new DevExpress.XtraReports.UI.ExpressionBinding[] {
            new DevExpress.XtraReports.UI.ExpressionBinding("BeforePrint", "Font.Underline", "Iif(?SortColumn == \'RifDoc\', TRUE, FALSE)\n")});
            this.xrTableHeaderRifDoc.Multiline = true;
            this.xrTableHeaderRifDoc.Name = "xrTableHeaderRifDoc";
            this.xrTableHeaderRifDoc.StylePriority.UseTextAlignment = false;
            this.xrTableHeaderRifDoc.Text = "Rif. Doc.";
            this.xrTableHeaderRifDoc.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleCenter;
            this.xrTableHeaderRifDoc.Weight = 1.431611248893274D;
            // 
            // xrTableHeaderDataChiuso
            // 
            this.xrTableHeaderDataChiuso.ExpressionBindings.AddRange(new DevExpress.XtraReports.UI.ExpressionBinding[] {
            new DevExpress.XtraReports.UI.ExpressionBinding("BeforePrint", "Font.Underline", "Iif(?SortColumn == \'DataChiuso\', TRUE, FALSE)\n\n\n"),
            new DevExpress.XtraReports.UI.ExpressionBinding("BeforePrint", "Visible", "Iif(?IsReportFornitore, True, False)")});
            this.xrTableHeaderDataChiuso.Multiline = true;
            this.xrTableHeaderDataChiuso.Name = "xrTableHeaderDataChiuso";
            this.xrTableHeaderDataChiuso.StylePriority.UseTextAlignment = false;
            this.xrTableHeaderDataChiuso.Text = "Data Chiusura";
            this.xrTableHeaderDataChiuso.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleCenter;
            this.xrTableHeaderDataChiuso.Weight = 1.7307640116552176D;
            // 
            // xrTableHeaderImporto
            // 
            this.xrTableHeaderImporto.ExpressionBindings.AddRange(new DevExpress.XtraReports.UI.ExpressionBinding[] {
            new DevExpress.XtraReports.UI.ExpressionBinding("BeforePrint", "Font.Underline", "Iif(?SortColumn == \'Importo\', TRUE, FALSE)\n\n")});
            this.xrTableHeaderImporto.Multiline = true;
            this.xrTableHeaderImporto.Name = "xrTableHeaderImporto";
            this.xrTableHeaderImporto.StylePriority.UseTextAlignment = false;
            this.xrTableHeaderImporto.Text = "Importo";
            this.xrTableHeaderImporto.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight;
            this.xrTableHeaderImporto.Weight = 1.9102544077199906D;
            // 
            // xrTableHeaderImportoPagato
            // 
            this.xrTableHeaderImportoPagato.ExpressionBindings.AddRange(new DevExpress.XtraReports.UI.ExpressionBinding[] {
            new DevExpress.XtraReports.UI.ExpressionBinding("BeforePrint", "Font.Underline", "Iif(?SortColumn == \'ImportoPagato\', TRUE, FALSE)\n\n")});
            this.xrTableHeaderImportoPagato.Multiline = true;
            this.xrTableHeaderImportoPagato.Name = "xrTableHeaderImportoPagato";
            this.xrTableHeaderImportoPagato.StylePriority.UseTextAlignment = false;
            this.xrTableHeaderImportoPagato.Text = "Importo\r\nPagato";
            this.xrTableHeaderImportoPagato.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight;
            this.xrTableHeaderImportoPagato.Weight = 1.9102546998605907D;
            // 
            // xrTableHeaderSaldo
            // 
            this.xrTableHeaderSaldo.ExpressionBindings.AddRange(new DevExpress.XtraReports.UI.ExpressionBinding[] {
            new DevExpress.XtraReports.UI.ExpressionBinding("BeforePrint", "Font.Underline", "Iif(?SortColumn == \'Saldo\', TRUE, FALSE)\n\n")});
            this.xrTableHeaderSaldo.Multiline = true;
            this.xrTableHeaderSaldo.Name = "xrTableHeaderSaldo";
            this.xrTableHeaderSaldo.StylePriority.UseTextAlignment = false;
            this.xrTableHeaderSaldo.Text = "Saldo";
            this.xrTableHeaderSaldo.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleCenter;
            this.xrTableHeaderSaldo.Weight = 1.7307640116552176D;
            // 
            // xrPageInfoPageNum
            // 
            this.xrPageInfoPageNum.Font = new DevExpress.Drawing.DXFont("Arial", 7F, DevExpress.Drawing.DXFontStyle.Bold);
            this.xrPageInfoPageNum.ForeColor = System.Drawing.Color.Gray;
            this.xrPageInfoPageNum.LocationFloat = new DevExpress.Utils.PointFloat(412.1187F, 0F);
            this.xrPageInfoPageNum.Name = "xrPageInfoPageNum";
            this.xrPageInfoPageNum.Padding = new DevExpress.XtraPrinting.PaddingInfo(2F, 2F, 0F, 0F, 100F);
            this.xrPageInfoPageNum.SizeF = new System.Drawing.SizeF(214.65F, 20F);
            this.xrPageInfoPageNum.StylePriority.UseFont = false;
            this.xrPageInfoPageNum.StylePriority.UseForeColor = false;
            this.xrPageInfoPageNum.StylePriority.UseTextAlignment = false;
            this.xrPageInfoPageNum.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight;
            this.xrPageInfoPageNum.TextFormatString = "Pagina {0} di {1}";
            // 
            // GroupFooterSummaries
            // 
            this.GroupFooterSummaries.Controls.AddRange(new DevExpress.XtraReports.UI.XRControl[] {
            this.xrTable1});
            this.GroupFooterSummaries.HeightF = 38.54167F;
            this.GroupFooterSummaries.Name = "GroupFooterSummaries";
            // 
            // xrTable1
            // 
            this.xrTable1.Borders = DevExpress.XtraPrinting.BorderSide.Top;
            this.xrTable1.Font = new DevExpress.Drawing.DXFont("Arial", 9.75F, DevExpress.Drawing.DXFontStyle.Bold);
            this.xrTable1.LocationFloat = new DevExpress.Utils.PointFloat(0F, 0F);
            this.xrTable1.Name = "xrTable1";
            this.xrTable1.Padding = new DevExpress.XtraPrinting.PaddingInfo(2F, 2F, 0F, 0F, 100F);
            this.xrTable1.Rows.AddRange(new DevExpress.XtraReports.UI.XRTableRow[] {
            this.xrTableRow1});
            this.xrTable1.SizeF = new System.Drawing.SizeF(626.7686F, 38.54167F);
            this.xrTable1.StylePriority.UseBorders = false;
            this.xrTable1.StylePriority.UseFont = false;
            this.xrTable1.StylePriority.UseTextAlignment = false;
            this.xrTable1.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleCenter;
            // 
            // xrTableRow1
            // 
            this.xrTableRow1.Cells.AddRange(new DevExpress.XtraReports.UI.XRTableCell[] {
            this.xrTableCell1,
            this.xrTableCellSummaryImporto,
            this.xrTableCellSummaryImportoPagato,
            this.xrTableCellSummaryCredito});
            this.xrTableRow1.Name = "xrTableRow1";
            this.xrTableRow1.Weight = 1D;
            // 
            // xrTableCell1
            // 
            this.xrTableCell1.Multiline = true;
            this.xrTableCell1.Name = "xrTableCell1";
            this.xrTableCell1.StylePriority.UseTextAlignment = false;
            this.xrTableCell1.Text = "Totale:";
            this.xrTableCell1.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight;
            this.xrTableCell1.Weight = 4.5156136361768819D;
            // 
            // xrTableCellSummaryImporto
            // 
            this.xrTableCellSummaryImporto.ExpressionBindings.AddRange(new DevExpress.XtraReports.UI.ExpressionBinding[] {
            new DevExpress.XtraReports.UI.ExpressionBinding("BeforePrint", "Text", "sumSum([Importo])")});
            this.xrTableCellSummaryImporto.Multiline = true;
            this.xrTableCellSummaryImporto.Name = "xrTableCellSummaryImporto";
            this.xrTableCellSummaryImporto.StylePriority.UseTextAlignment = false;
            xrSummary1.IgnoreNullValues = true;
            xrSummary1.Running = DevExpress.XtraReports.UI.SummaryRunning.Report;
            this.xrTableCellSummaryImporto.Summary = xrSummary1;
            this.xrTableCellSummaryImporto.Text = "xrTableCellSummaryImporto";
            this.xrTableCellSummaryImporto.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight;
            this.xrTableCellSummaryImporto.TextFormatString = "{0:c2}";
            this.xrTableCellSummaryImporto.Weight = 1.0221854024225023D;
            // 
            // xrTableCellSummaryImportoPagato
            // 
            this.xrTableCellSummaryImportoPagato.ExpressionBindings.AddRange(new DevExpress.XtraReports.UI.ExpressionBinding[] {
            new DevExpress.XtraReports.UI.ExpressionBinding("BeforePrint", "Text", "sumSum([ImportoPagato])")});
            this.xrTableCellSummaryImportoPagato.Multiline = true;
            this.xrTableCellSummaryImportoPagato.Name = "xrTableCellSummaryImportoPagato";
            this.xrTableCellSummaryImportoPagato.StylePriority.UseTextAlignment = false;
            xrSummary2.IgnoreNullValues = true;
            xrSummary2.Running = DevExpress.XtraReports.UI.SummaryRunning.Report;
            this.xrTableCellSummaryImportoPagato.Summary = xrSummary2;
            this.xrTableCellSummaryImportoPagato.Text = "xrTableCellSummaryImportoPagato";
            this.xrTableCellSummaryImportoPagato.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight;
            this.xrTableCellSummaryImportoPagato.TextFormatString = "{0:c2}";
            this.xrTableCellSummaryImportoPagato.Weight = 1.0221861423480385D;
            // 
            // xrTableCellSummaryCredito
            // 
            this.xrTableCellSummaryCredito.BackColor = System.Drawing.Color.Gainsboro;
            this.xrTableCellSummaryCredito.ExpressionBindings.AddRange(new DevExpress.XtraReports.UI.ExpressionBinding[] {
            new DevExpress.XtraReports.UI.ExpressionBinding("BeforePrint", "Text", "Sum([Importo]) - Sum([ImportoPagato])")});
            this.xrTableCellSummaryCredito.Multiline = true;
            this.xrTableCellSummaryCredito.Name = "xrTableCellSummaryCredito";
            this.xrTableCellSummaryCredito.StylePriority.UseBackColor = false;
            this.xrTableCellSummaryCredito.StylePriority.UseTextAlignment = false;
            this.xrTableCellSummaryCredito.Text = "Credito";
            this.xrTableCellSummaryCredito.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight;
            this.xrTableCellSummaryCredito.TextFormatString = "{0:c2}";
            this.xrTableCellSummaryCredito.Weight = 0.926103279749487D;
            // 
            // ReportCompleto
            // 
            this.Bands.AddRange(new DevExpress.XtraReports.UI.Band[] {
            this.TopMargin,
            this.BottomMargin,
            this.Detail,
            this.ReportHeader,
            this.GroupHeaderSummaries,
            this.GroupFooterSummaries});
            this.Font = new DevExpress.Drawing.DXFont("Arial", 9.75F);
            this.PageHeightF = 1169.291F;
            this.PageWidthF = 826.7717F;
            this.PaperKind = DevExpress.Drawing.Printing.DXPaperKind.A4;
            groupLayoutItem1.Items.AddRange(new DevExpress.XtraReports.Parameters.ParameterPanelLayoutItem[] {
            new DevExpress.XtraReports.Parameters.ParameterLayoutItem(this.MovimentiApertiMese, DevExpress.XtraReports.Parameters.Orientation.Horizontal),
            new DevExpress.XtraReports.Parameters.ParameterLayoutItem(this.IsReportFornitore, DevExpress.XtraReports.Parameters.Orientation.Horizontal)});
            groupLayoutItem1.ShowExpandButton = true;
            groupLayoutItem1.Title = "Impostazioni";
            groupLayoutItem2.Items.AddRange(new DevExpress.XtraReports.Parameters.ParameterPanelLayoutItem[] {
            new DevExpress.XtraReports.Parameters.ParameterLayoutItem(this.SortColumn, DevExpress.XtraReports.Parameters.Orientation.Horizontal),
            new DevExpress.XtraReports.Parameters.ParameterLayoutItem(this.SortOrder, DevExpress.XtraReports.Parameters.Orientation.Horizontal)});
            groupLayoutItem2.Title = "Sorting";
            groupLayoutItem3.Items.AddRange(new DevExpress.XtraReports.Parameters.ParameterPanelLayoutItem[] {
            new DevExpress.XtraReports.Parameters.ParameterLayoutItem(this.AziendaNome, DevExpress.XtraReports.Parameters.Orientation.Horizontal),
            new DevExpress.XtraReports.Parameters.ParameterLayoutItem(this.AziendaIndirizzo, DevExpress.XtraReports.Parameters.Orientation.Horizontal),
            new DevExpress.XtraReports.Parameters.ParameterLayoutItem(this.AziendaPIva, DevExpress.XtraReports.Parameters.Orientation.Horizontal),
            new DevExpress.XtraReports.Parameters.ParameterLayoutItem(this.AziendaCodFis, DevExpress.XtraReports.Parameters.Orientation.Horizontal),
            new DevExpress.XtraReports.Parameters.ParameterLayoutItem(this.AziendaIban, DevExpress.XtraReports.Parameters.Orientation.Horizontal),
            new DevExpress.XtraReports.Parameters.ParameterLayoutItem(this.AziendaTel, DevExpress.XtraReports.Parameters.Orientation.Horizontal),
            new DevExpress.XtraReports.Parameters.ParameterLayoutItem(this.AziendaEMail, DevExpress.XtraReports.Parameters.Orientation.Horizontal),
            new DevExpress.XtraReports.Parameters.ParameterLayoutItem(this.AziendaCell, DevExpress.XtraReports.Parameters.Orientation.Horizontal)});
            groupLayoutItem3.ShowExpandButton = true;
            groupLayoutItem3.Title = "Azienda";
            this.ParameterPanelLayoutItems.AddRange(new DevExpress.XtraReports.Parameters.ParameterPanelLayoutItem[] {
            groupLayoutItem1,
            groupLayoutItem2,
            groupLayoutItem3});
            this.Parameters.AddRange(new DevExpress.XtraReports.Parameters.Parameter[] {
            this.MovimentiApertiMese,
            this.IsReportFornitore,
            this.SortColumn,
            this.SortOrder,
            this.AziendaNome,
            this.AziendaIndirizzo,
            this.AziendaPIva,
            this.AziendaCodFis,
            this.AziendaIban,
            this.AziendaTel,
            this.AziendaEMail,
            this.AziendaCell});
            this.Version = "25.1";
            ((System.ComponentModel.ISupportInitialize)(this.xrTableMovimento)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.xrTableHeaders)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.xrTable1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this)).EndInit();

        }

        #endregion

        private DevExpress.XtraReports.UI.TopMarginBand TopMargin;
        private DevExpress.XtraReports.UI.BottomMarginBand BottomMargin;
        private DevExpress.XtraReports.UI.DetailBand Detail;
        private DevExpress.XtraReports.UI.ReportHeaderBand ReportHeader;
        private DevExpress.XtraReports.UI.XRPictureBox pictureAziendaLogo;
        private DevExpress.XtraReports.UI.XRLabel labelAziendaNome;
        private DevExpress.XtraReports.UI.XRLabel labelAziendaIndirizzo;
        private DevExpress.XtraReports.UI.XRLabel labelAziendaDatiFiscali;
        private DevExpress.XtraReports.UI.XRLabel labelAziendaContatti;
        private DevExpress.XtraReports.UI.XRLine xrLine1;
        private DevExpress.XtraReports.Parameters.Parameter AziendaNome;
        private DevExpress.XtraReports.Parameters.Parameter AziendaIndirizzo;
        private DevExpress.XtraReports.Parameters.Parameter AziendaPIva;
        private DevExpress.XtraReports.Parameters.Parameter AziendaCodFis;
        private DevExpress.XtraReports.Parameters.Parameter AziendaIban;
        private DevExpress.XtraReports.Parameters.Parameter AziendaTel;
        private DevExpress.XtraReports.Parameters.Parameter AziendaCell;
        private DevExpress.XtraReports.Parameters.Parameter AziendaEMail;
        private DevExpress.XtraReports.UI.GroupHeaderBand GroupHeaderSummaries;
        private DevExpress.XtraReports.UI.XRTable xrTableHeaders;
        private DevExpress.XtraReports.UI.XRTableRow xrTableRowHeaders;
        private DevExpress.XtraReports.UI.XRTableCell xrTableHeaderDataCreato;
        private DevExpress.XtraReports.UI.XRTableCell xrTableHeaderRifDoc;
        private DevExpress.XtraReports.UI.XRTableCell xrTableHeaderImporto;
        private DevExpress.XtraReports.UI.XRTableCell xrTableHeaderImportoPagato;
        private DevExpress.XtraReports.UI.XRTableCell xrTableHeaderSaldo;
        private DevExpress.XtraReports.UI.XRPageInfo xrPageInfoPageNum;
        private DevExpress.XtraReports.UI.XRTable xrTableMovimento;
        private DevExpress.XtraReports.UI.XRTableRow xrTableRowMovimento;
        private DevExpress.XtraReports.UI.XRTableCell xrTableCellDataCreato;
        private DevExpress.XtraReports.UI.XRTableCell xrTableCellRifDoc;
        private DevExpress.XtraReports.UI.XRTableCell xrTableCellImporto;
        private DevExpress.XtraReports.UI.XRTableCell xrTableCellImportoPagato;
        private DevExpress.XtraReports.UI.XRTableCell xrTableCellIsChiuso;
        private DevExpress.XtraReports.UI.GroupFooterBand GroupFooterSummaries;
        private DevExpress.XtraReports.UI.XRTable xrTable1;
        private DevExpress.XtraReports.UI.XRTableRow xrTableRow1;
        private DevExpress.XtraReports.UI.XRTableCell xrTableCell1;
        private DevExpress.XtraReports.UI.XRTableCell xrTableCellSummaryImporto;
        private DevExpress.XtraReports.UI.XRTableCell xrTableCellSummaryImportoPagato;
        private DevExpress.XtraReports.UI.XRTableCell xrTableCellSummaryCredito;
        private DevExpress.XtraReports.UI.XRLabel xrLabel2;
        private DevExpress.XtraReports.UI.XRLabel xrLabel3;
        private DevExpress.XtraReports.UI.XRTableCell xrTableCell4;
        private DevExpress.XtraReports.UI.XRTableCell xrTableHeaderNome;
        private DevExpress.XtraReports.Parameters.Parameter SortColumn;
        private DevExpress.XtraReports.Parameters.Parameter SortOrder;
        private DevExpress.XtraReports.UI.XRLabel xrLabel1;
        private DevExpress.XtraReports.UI.XRLabel xrLabel4;
        private DevExpress.XtraReports.Parameters.Parameter MovimentiApertiMese;
        private DevExpress.XtraReports.UI.XRTableCell xrTableCellDataChiuso;
        private DevExpress.XtraReports.UI.XRTableCell xrTableHeaderDataChiuso;
        private DevExpress.XtraReports.Parameters.Parameter IsReportFornitore;
    }
}
