namespace BackOffice.Forms.Ordini {
    partial class ListaOrdini {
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

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent() {
            components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ListaOrdini));
            gridControl1 = new DevExpress.XtraGrid.GridControl();
            gridOrdini = new DevExpress.XtraGrid.Views.Grid.GridView();
            colID = new DevExpress.XtraGrid.Columns.GridColumn();
            colNomeCliente = new DevExpress.XtraGrid.Columns.GridColumn();
            colCellCliente = new DevExpress.XtraGrid.Columns.GridColumn();
            colDataOrdine = new DevExpress.XtraGrid.Columns.GridColumn();
            repositoryItemDateEdit1 = new DevExpress.XtraEditors.Repository.RepositoryItemDateEdit();
            colNote = new DevExpress.XtraGrid.Columns.GridColumn();
            repositoryItemMemoEdit1 = new DevExpress.XtraEditors.Repository.RepositoryItemMemoEdit();
            colIsChiuso = new DevExpress.XtraGrid.Columns.GridColumn();
            repositoryItemCheckEdit1 = new DevExpress.XtraEditors.Repository.RepositoryItemCheckEdit();
            barManager1 = new DevExpress.XtraBars.BarManager(components);
            bar = new DevExpress.XtraBars.Bar();
            barButtonAggiorna = new DevExpress.XtraBars.BarButtonItem();
            statusBar = new DevExpress.XtraBars.Bar();
            statusBarTextNumOrdini = new DevExpress.XtraBars.BarStaticItem();
            barDockControlTop = new DevExpress.XtraBars.BarDockControl();
            barDockControlBottom = new DevExpress.XtraBars.BarDockControl();
            barDockControlLeft = new DevExpress.XtraBars.BarDockControl();
            barDockControlRight = new DevExpress.XtraBars.BarDockControl();
            ((System.ComponentModel.ISupportInitialize)gridControl1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)gridOrdini).BeginInit();
            ((System.ComponentModel.ISupportInitialize)repositoryItemDateEdit1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)repositoryItemDateEdit1.CalendarTimeProperties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)repositoryItemMemoEdit1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)repositoryItemCheckEdit1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)barManager1).BeginInit();
            SuspendLayout();
            // 
            // gridControl1
            // 
            gridControl1.Dock = DockStyle.Fill;
            gridControl1.Location = new Point(0, 45);
            gridControl1.MainView = gridOrdini;
            gridControl1.Name = "gridControl1";
            gridControl1.RepositoryItems.AddRange(new DevExpress.XtraEditors.Repository.RepositoryItem[] { repositoryItemCheckEdit1, repositoryItemDateEdit1, repositoryItemMemoEdit1 });
            gridControl1.Size = new Size(1510, 644);
            gridControl1.TabIndex = 0;
            gridControl1.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] { gridOrdini });
            // 
            // gridOrdini
            // 
            gridOrdini.Columns.AddRange(new DevExpress.XtraGrid.Columns.GridColumn[] { colID, colNomeCliente, colCellCliente, colDataOrdine, colNote, colIsChiuso });
            gridOrdini.GridControl = gridControl1;
            gridOrdini.GroupPanelText = "Trascinare qui una colonna per raggruppare le righe";
            gridOrdini.Name = "gridOrdini";
            gridOrdini.OptionsCustomization.AllowSort = false;
            gridOrdini.OptionsFind.AlwaysVisible = true;
            gridOrdini.SortInfo.AddRange(new DevExpress.XtraGrid.Columns.GridColumnSortInfo[] { new DevExpress.XtraGrid.Columns.GridColumnSortInfo(colIsChiuso, DevExpress.Data.ColumnSortOrder.Ascending), new DevExpress.XtraGrid.Columns.GridColumnSortInfo(colDataOrdine, DevExpress.Data.ColumnSortOrder.Descending) });
            gridOrdini.RowStyle += gridOrdini_RowStyle;
            gridOrdini.MasterRowExpanding += gridOrdini_MasterRowExpanding;
            gridOrdini.CellValueChanging += gridOrdini_CellValueChanging;
            // 
            // colID
            // 
            colID.Caption = "ID";
            colID.FieldName = "ID";
            colID.MinWidth = 40;
            colID.Name = "colID";
            colID.OptionsColumn.AllowEdit = false;
            colID.Width = 150;
            // 
            // colNomeCliente
            // 
            colNomeCliente.Caption = "Cliente";
            colNomeCliente.FieldName = "NomeCliente";
            colNomeCliente.MinWidth = 40;
            colNomeCliente.Name = "colNomeCliente";
            colNomeCliente.OptionsColumn.AllowEdit = false;
            colNomeCliente.Visible = true;
            colNomeCliente.VisibleIndex = 0;
            colNomeCliente.Width = 377;
            // 
            // colCellCliente
            // 
            colCellCliente.Caption = "Cell";
            colCellCliente.FieldName = "CellCliente";
            colCellCliente.MinWidth = 40;
            colCellCliente.Name = "colCellCliente";
            colCellCliente.OptionsColumn.AllowEdit = false;
            colCellCliente.Visible = true;
            colCellCliente.VisibleIndex = 1;
            colCellCliente.Width = 351;
            // 
            // colDataOrdine
            // 
            colDataOrdine.Caption = "Data Ordine";
            colDataOrdine.ColumnEdit = repositoryItemDateEdit1;
            colDataOrdine.DisplayFormat.FormatString = "d";
            colDataOrdine.DisplayFormat.FormatType = DevExpress.Utils.FormatType.DateTime;
            colDataOrdine.FieldName = "DataOrdine";
            colDataOrdine.MinWidth = 40;
            colDataOrdine.Name = "colDataOrdine";
            colDataOrdine.OptionsColumn.AllowEdit = false;
            colDataOrdine.Visible = true;
            colDataOrdine.VisibleIndex = 2;
            colDataOrdine.Width = 229;
            // 
            // repositoryItemDateEdit1
            // 
            repositoryItemDateEdit1.AutoHeight = false;
            repositoryItemDateEdit1.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) });
            repositoryItemDateEdit1.CalendarTimeProperties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) });
            repositoryItemDateEdit1.MaskSettings.Set("MaskManagerType", typeof(DevExpress.Data.Mask.DateOnlyMaskManager));
            repositoryItemDateEdit1.MaskSettings.Set("MaskManagerSignature", "allowNull=False");
            repositoryItemDateEdit1.MaskSettings.Set("mask", "d");
            repositoryItemDateEdit1.MaskSettings.Set("culture", "it-IT");
            repositoryItemDateEdit1.MaskSettings.Set("spinWithCarry", true);
            repositoryItemDateEdit1.MaskSettings.Set("useAdvancingCaret", true);
            repositoryItemDateEdit1.Name = "repositoryItemDateEdit1";
            repositoryItemDateEdit1.UseMaskAsDisplayFormat = true;
            // 
            // colNote
            // 
            colNote.Caption = "Note";
            colNote.ColumnEdit = repositoryItemMemoEdit1;
            colNote.FieldName = "Note";
            colNote.MinWidth = 40;
            colNote.Name = "colNote";
            colNote.OptionsColumn.AllowEdit = false;
            colNote.Visible = true;
            colNote.VisibleIndex = 3;
            colNote.Width = 346;
            // 
            // repositoryItemMemoEdit1
            // 
            repositoryItemMemoEdit1.Name = "repositoryItemMemoEdit1";
            // 
            // colIsChiuso
            // 
            colIsChiuso.Caption = "Chiuso?";
            colIsChiuso.ColumnEdit = repositoryItemCheckEdit1;
            colIsChiuso.FieldName = "IsChiuso";
            colIsChiuso.MinWidth = 40;
            colIsChiuso.Name = "colIsChiuso";
            colIsChiuso.UnboundDataType = typeof(bool);
            colIsChiuso.Visible = true;
            colIsChiuso.VisibleIndex = 4;
            colIsChiuso.Width = 157;
            // 
            // repositoryItemCheckEdit1
            // 
            repositoryItemCheckEdit1.AutoHeight = false;
            repositoryItemCheckEdit1.Name = "repositoryItemCheckEdit1";
            repositoryItemCheckEdit1.NullStyle = DevExpress.XtraEditors.Controls.StyleIndeterminate.Unchecked;
            repositoryItemCheckEdit1.ValueGrayed = false;
            // 
            // barManager1
            // 
            barManager1.Bars.AddRange(new DevExpress.XtraBars.Bar[] { bar, statusBar });
            barManager1.DockControls.Add(barDockControlTop);
            barManager1.DockControls.Add(barDockControlBottom);
            barManager1.DockControls.Add(barDockControlLeft);
            barManager1.DockControls.Add(barDockControlRight);
            barManager1.Form = this;
            barManager1.Items.AddRange(new DevExpress.XtraBars.BarItem[] { barButtonAggiorna, statusBarTextNumOrdini });
            barManager1.MainMenu = bar;
            barManager1.MaxItemId = 2;
            barManager1.StatusBar = statusBar;
            // 
            // bar
            // 
            bar.BarName = "Main menu";
            bar.DockCol = 0;
            bar.DockRow = 0;
            bar.DockStyle = DevExpress.XtraBars.BarDockStyle.Top;
            bar.LinksPersistInfo.AddRange(new DevExpress.XtraBars.LinkPersistInfo[] { new DevExpress.XtraBars.LinkPersistInfo(barButtonAggiorna) });
            bar.OptionsBar.AllowQuickCustomization = false;
            bar.OptionsBar.DisableClose = true;
            bar.OptionsBar.DisableCustomization = true;
            bar.OptionsBar.DrawDragBorder = false;
            bar.OptionsBar.MultiLine = true;
            bar.OptionsBar.UseWholeRow = true;
            bar.Text = "Main menu";
            // 
            // barButtonAggiorna
            // 
            barButtonAggiorna.Caption = "Aggiorna";
            barButtonAggiorna.Id = 0;
            barButtonAggiorna.ImageOptions.SvgImage = (DevExpress.Utils.Svg.SvgImage)resources.GetObject("barButtonAggiorna.ImageOptions.SvgImage");
            barButtonAggiorna.ImageOptions.SvgImageSize = new Size(15, 15);
            barButtonAggiorna.Name = "barButtonAggiorna";
            barButtonAggiorna.PaintStyle = DevExpress.XtraBars.BarItemPaintStyle.CaptionGlyph;
            barButtonAggiorna.ItemClick += barButtonAggiorna_ItemClick;
            // 
            // statusBar
            // 
            statusBar.BarName = "Status bar";
            statusBar.CanDockStyle = DevExpress.XtraBars.BarCanDockStyle.Bottom;
            statusBar.DockCol = 0;
            statusBar.DockRow = 0;
            statusBar.DockStyle = DevExpress.XtraBars.BarDockStyle.Bottom;
            statusBar.LinksPersistInfo.AddRange(new DevExpress.XtraBars.LinkPersistInfo[] { new DevExpress.XtraBars.LinkPersistInfo(statusBarTextNumOrdini) });
            statusBar.OptionsBar.AllowQuickCustomization = false;
            statusBar.OptionsBar.DrawDragBorder = false;
            statusBar.OptionsBar.UseWholeRow = true;
            statusBar.Text = "Status bar";
            // 
            // statusBarTextNumOrdini
            // 
            statusBarTextNumOrdini.Caption = "0 Ordini";
            statusBarTextNumOrdini.Id = 1;
            statusBarTextNumOrdini.ImageOptions.SvgImage = (DevExpress.Utils.Svg.SvgImage)resources.GetObject("statusBarTextNumOrdini.ImageOptions.SvgImage");
            statusBarTextNumOrdini.ImageOptions.SvgImageSize = new Size(15, 15);
            statusBarTextNumOrdini.Name = "statusBarTextNumOrdini";
            statusBarTextNumOrdini.PaintStyle = DevExpress.XtraBars.BarItemPaintStyle.CaptionGlyph;
            // 
            // barDockControlTop
            // 
            barDockControlTop.CausesValidation = false;
            barDockControlTop.Dock = DockStyle.Top;
            barDockControlTop.Location = new Point(0, 0);
            barDockControlTop.Manager = barManager1;
            barDockControlTop.Size = new Size(1510, 45);
            // 
            // barDockControlBottom
            // 
            barDockControlBottom.CausesValidation = false;
            barDockControlBottom.Dock = DockStyle.Bottom;
            barDockControlBottom.Location = new Point(0, 689);
            barDockControlBottom.Manager = barManager1;
            barDockControlBottom.Size = new Size(1510, 49);
            // 
            // barDockControlLeft
            // 
            barDockControlLeft.CausesValidation = false;
            barDockControlLeft.Dock = DockStyle.Left;
            barDockControlLeft.Location = new Point(0, 45);
            barDockControlLeft.Manager = barManager1;
            barDockControlLeft.Size = new Size(0, 644);
            // 
            // barDockControlRight
            // 
            barDockControlRight.CausesValidation = false;
            barDockControlRight.Dock = DockStyle.Right;
            barDockControlRight.Location = new Point(1510, 45);
            barDockControlRight.Manager = barManager1;
            barDockControlRight.Size = new Size(0, 644);
            // 
            // ListaOrdini
            // 
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1510, 738);
            Controls.Add(gridControl1);
            Controls.Add(barDockControlLeft);
            Controls.Add(barDockControlRight);
            Controls.Add(barDockControlBottom);
            Controls.Add(barDockControlTop);
            Name = "ListaOrdini";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Lista Ordini";
            FormClosing += ListaOrdini_FormClosing;
            ((System.ComponentModel.ISupportInitialize)gridControl1).EndInit();
            ((System.ComponentModel.ISupportInitialize)gridOrdini).EndInit();
            ((System.ComponentModel.ISupportInitialize)repositoryItemDateEdit1.CalendarTimeProperties).EndInit();
            ((System.ComponentModel.ISupportInitialize)repositoryItemDateEdit1).EndInit();
            ((System.ComponentModel.ISupportInitialize)repositoryItemMemoEdit1).EndInit();
            ((System.ComponentModel.ISupportInitialize)repositoryItemCheckEdit1).EndInit();
            ((System.ComponentModel.ISupportInitialize)barManager1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DevExpress.XtraGrid.GridControl gridControl1;
        private DevExpress.XtraGrid.Views.Grid.GridView gridOrdini;
        private DevExpress.XtraBars.BarManager barManager1;
        private DevExpress.XtraBars.Bar bar;
        private DevExpress.XtraBars.Bar statusBar;
        private DevExpress.XtraBars.BarDockControl barDockControlTop;
        private DevExpress.XtraBars.BarDockControl barDockControlBottom;
        private DevExpress.XtraBars.BarDockControl barDockControlLeft;
        private DevExpress.XtraBars.BarDockControl barDockControlRight;
        private DevExpress.XtraBars.BarButtonItem barButtonAggiorna;
        private DevExpress.XtraBars.BarStaticItem statusBarTextNumOrdini;
        private DevExpress.XtraGrid.Columns.GridColumn colNomeCliente;
        private DevExpress.XtraGrid.Columns.GridColumn colCellCliente;
        private DevExpress.XtraGrid.Columns.GridColumn colDataOrdine;
        private DevExpress.XtraGrid.Columns.GridColumn colNote;
        private DevExpress.XtraGrid.Columns.GridColumn colIsChiuso;
        private DevExpress.XtraEditors.Repository.RepositoryItemCheckEdit repositoryItemCheckEdit1;
        private DevExpress.XtraEditors.Repository.RepositoryItemDateEdit repositoryItemDateEdit1;
        private DevExpress.XtraEditors.Repository.RepositoryItemMemoEdit repositoryItemMemoEdit1;
        private DevExpress.XtraGrid.Columns.GridColumn colID;
    }
}