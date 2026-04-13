namespace Common.Forms {
    partial class DateRangePicker {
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(DateRangePicker));
            layoutControl1 = new DevExpress.XtraLayout.LayoutControl();
            labelControl2 = new DevExpress.XtraEditors.LabelControl();
            labelControl1 = new DevExpress.XtraEditors.LabelControl();
            buttonAnnulla = new DevExpress.XtraEditors.SimpleButton();
            buttonConferma = new DevExpress.XtraEditors.SimpleButton();
            dateEditA = new DevExpress.XtraEditors.DateEdit();
            dateEditDa = new DevExpress.XtraEditors.DateEdit();
            Root = new DevExpress.XtraLayout.LayoutControlGroup();
            layoutControlItem1 = new DevExpress.XtraLayout.LayoutControlItem();
            layoutControlItem2 = new DevExpress.XtraLayout.LayoutControlItem();
            layoutControlItem3 = new DevExpress.XtraLayout.LayoutControlItem();
            layoutControlItem4 = new DevExpress.XtraLayout.LayoutControlItem();
            layoutControlItem5 = new DevExpress.XtraLayout.LayoutControlItem();
            layoutControlItem6 = new DevExpress.XtraLayout.LayoutControlItem();
            emptySpaceItem1 = new DevExpress.XtraLayout.EmptySpaceItem();
            ((System.ComponentModel.ISupportInitialize)layoutControl1).BeginInit();
            layoutControl1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dateEditA.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dateEditA.Properties.CalendarTimeProperties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dateEditDa.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dateEditDa.Properties.CalendarTimeProperties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)Root).BeginInit();
            ((System.ComponentModel.ISupportInitialize)layoutControlItem1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)layoutControlItem2).BeginInit();
            ((System.ComponentModel.ISupportInitialize)layoutControlItem3).BeginInit();
            ((System.ComponentModel.ISupportInitialize)layoutControlItem4).BeginInit();
            ((System.ComponentModel.ISupportInitialize)layoutControlItem5).BeginInit();
            ((System.ComponentModel.ISupportInitialize)layoutControlItem6).BeginInit();
            ((System.ComponentModel.ISupportInitialize)emptySpaceItem1).BeginInit();
            SuspendLayout();
            // 
            // layoutControl1
            // 
            layoutControl1.Controls.Add(labelControl2);
            layoutControl1.Controls.Add(labelControl1);
            layoutControl1.Controls.Add(buttonAnnulla);
            layoutControl1.Controls.Add(buttonConferma);
            layoutControl1.Controls.Add(dateEditA);
            layoutControl1.Controls.Add(dateEditDa);
            layoutControl1.Dock = DockStyle.Fill;
            layoutControl1.Location = new Point(0, 0);
            layoutControl1.Margin = new Padding(4, 2, 4, 2);
            layoutControl1.Name = "layoutControl1";
            layoutControl1.Root = Root;
            layoutControl1.Size = new Size(619, 269);
            layoutControl1.TabIndex = 0;
            layoutControl1.Text = "layoutControl1";
            // 
            // labelControl2
            // 
            labelControl2.Appearance.Options.UseTextOptions = true;
            labelControl2.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            labelControl2.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.Vertical;
            labelControl2.Location = new Point(24, 59);
            labelControl2.Name = "labelControl2";
            labelControl2.Size = new Size(571, 25);
            labelControl2.StyleController = layoutControl1;
            labelControl2.TabIndex = 6;
            labelControl2.Text = "È possibile specificare anche solo uno dei due campi";
            // 
            // labelControl1
            // 
            labelControl1.Appearance.Font = new Font("Tahoma", 8.25F, FontStyle.Bold);
            labelControl1.Appearance.Options.UseFont = true;
            labelControl1.Appearance.Options.UseTextOptions = true;
            labelControl1.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            labelControl1.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.Vertical;
            labelControl1.Location = new Point(24, 24);
            labelControl1.Margin = new Padding(6);
            labelControl1.Name = "labelControl1";
            labelControl1.Size = new Size(571, 27);
            labelControl1.StyleController = layoutControl1;
            labelControl1.TabIndex = 1;
            labelControl1.Text = "Specifica l'intervallo di date per generare il report";
            // 
            // buttonAnnulla
            // 
            buttonAnnulla.Cursor = Cursors.Hand;
            buttonAnnulla.Location = new Point(24, 201);
            buttonAnnulla.Margin = new Padding(4, 2, 4, 2);
            buttonAnnulla.Name = "buttonAnnulla";
            buttonAnnulla.Size = new Size(281, 44);
            buttonAnnulla.StyleController = layoutControl1;
            buttonAnnulla.TabIndex = 3;
            buttonAnnulla.Text = "Annulla";
            // 
            // buttonConferma
            // 
            buttonConferma.Appearance.Font = new Font("Tahoma", 7.875F, FontStyle.Bold);
            buttonConferma.Appearance.Options.UseFont = true;
            buttonConferma.Cursor = Cursors.Hand;
            buttonConferma.Location = new Point(313, 201);
            buttonConferma.Margin = new Padding(4, 2, 4, 2);
            buttonConferma.Name = "buttonConferma";
            buttonConferma.Size = new Size(282, 44);
            buttonConferma.StyleController = layoutControl1;
            buttonConferma.TabIndex = 4;
            buttonConferma.Text = "Conferma";
            buttonConferma.Click += buttonConferma_Click;
            // 
            // dateEditA
            // 
            dateEditA.EditValue = null;
            dateEditA.Location = new Point(108, 153);
            dateEditA.Margin = new Padding(4, 2, 4, 2);
            dateEditA.Name = "dateEditA";
            dateEditA.Properties.AllowNullInput = DevExpress.Utils.DefaultBoolean.True;
            dateEditA.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) });
            dateEditA.Properties.CalendarTimeProperties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) });
            dateEditA.Properties.MaskSettings.Set("MaskManagerType", typeof(DevExpress.Data.Mask.DateOnlyMaskManager));
            dateEditA.Properties.MaskSettings.Set("MaskManagerSignature", "allowNull=False");
            dateEditA.Properties.MaskSettings.Set("mask", "d");
            dateEditA.Properties.MaskSettings.Set("culture", "it-IT");
            dateEditA.Properties.MaskSettings.Set("spinWithCarry", true);
            dateEditA.Properties.MaskSettings.Set("useAdvancingCaret", true);
            dateEditA.Properties.UseMaskAsDisplayFormat = true;
            dateEditA.Size = new Size(487, 40);
            dateEditA.StyleController = layoutControl1;
            dateEditA.TabIndex = 2;
            dateEditA.EditValueChanged += dateEditA_EditValueChanged;
            // 
            // dateEditDa
            // 
            dateEditDa.EditValue = null;
            dateEditDa.Location = new Point(108, 105);
            dateEditDa.Margin = new Padding(4, 2, 4, 2);
            dateEditDa.Name = "dateEditDa";
            dateEditDa.Properties.AllowNullInput = DevExpress.Utils.DefaultBoolean.True;
            dateEditDa.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) });
            dateEditDa.Properties.CalendarTimeProperties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) });
            dateEditDa.Properties.MaskSettings.Set("MaskManagerType", typeof(DevExpress.Data.Mask.DateOnlyMaskManager));
            dateEditDa.Properties.MaskSettings.Set("MaskManagerSignature", "allowNull=False");
            dateEditDa.Properties.MaskSettings.Set("mask", "d");
            dateEditDa.Properties.MaskSettings.Set("culture", "it-IT");
            dateEditDa.Properties.MaskSettings.Set("useAdvancingCaret", true);
            dateEditDa.Properties.MaskSettings.Set("spinWithCarry", true);
            dateEditDa.Properties.UseMaskAsDisplayFormat = true;
            dateEditDa.Size = new Size(487, 40);
            dateEditDa.StyleController = layoutControl1;
            dateEditDa.TabIndex = 0;
            dateEditDa.EditValueChanged += dateEditDa_EditValueChanged;
            // 
            // Root
            // 
            Root.EnableIndentsWithoutBorders = DevExpress.Utils.DefaultBoolean.True;
            Root.GroupBordersVisible = false;
            Root.Items.AddRange(new DevExpress.XtraLayout.BaseLayoutItem[] { layoutControlItem1, layoutControlItem2, layoutControlItem3, layoutControlItem4, layoutControlItem5, layoutControlItem6, emptySpaceItem1 });
            Root.Name = "Root";
            Root.Size = new Size(619, 269);
            Root.TextVisible = false;
            // 
            // layoutControlItem1
            // 
            layoutControlItem1.Control = dateEditDa;
            layoutControlItem1.ImageOptions.SvgImage = (DevExpress.Utils.Svg.SvgImage)resources.GetObject("layoutControlItem1.ImageOptions.SvgImage");
            layoutControlItem1.ImageOptions.SvgImageSize = new Size(15, 15);
            layoutControlItem1.Location = new Point(0, 81);
            layoutControlItem1.Name = "layoutControlItem1";
            layoutControlItem1.Size = new Size(579, 48);
            layoutControlItem1.Text = "Da";
            layoutControlItem1.TextSize = new Size(60, 30);
            // 
            // layoutControlItem2
            // 
            layoutControlItem2.Control = dateEditA;
            layoutControlItem2.ImageOptions.SvgImage = (DevExpress.Utils.Svg.SvgImage)resources.GetObject("layoutControlItem2.ImageOptions.SvgImage");
            layoutControlItem2.ImageOptions.SvgImageSize = new Size(15, 15);
            layoutControlItem2.Location = new Point(0, 129);
            layoutControlItem2.Name = "layoutControlItem2";
            layoutControlItem2.Size = new Size(579, 48);
            layoutControlItem2.Text = "A";
            layoutControlItem2.TextSize = new Size(60, 30);
            // 
            // layoutControlItem3
            // 
            layoutControlItem3.Control = buttonConferma;
            layoutControlItem3.Location = new Point(289, 177);
            layoutControlItem3.Name = "layoutControlItem3";
            layoutControlItem3.Size = new Size(290, 52);
            layoutControlItem3.TextVisible = false;
            // 
            // layoutControlItem4
            // 
            layoutControlItem4.Control = buttonAnnulla;
            layoutControlItem4.Location = new Point(0, 177);
            layoutControlItem4.Name = "layoutControlItem4";
            layoutControlItem4.Size = new Size(289, 52);
            layoutControlItem4.TextVisible = false;
            // 
            // layoutControlItem5
            // 
            layoutControlItem5.Control = labelControl1;
            layoutControlItem5.Location = new Point(0, 0);
            layoutControlItem5.Name = "layoutControlItem5";
            layoutControlItem5.Size = new Size(579, 35);
            layoutControlItem5.TextVisible = false;
            // 
            // layoutControlItem6
            // 
            layoutControlItem6.Control = labelControl2;
            layoutControlItem6.Location = new Point(0, 35);
            layoutControlItem6.Name = "layoutControlItem6";
            layoutControlItem6.Size = new Size(579, 33);
            layoutControlItem6.TextVisible = false;
            // 
            // emptySpaceItem1
            // 
            emptySpaceItem1.Location = new Point(0, 68);
            emptySpaceItem1.Name = "emptySpaceItem1";
            emptySpaceItem1.Size = new Size(579, 13);
            // 
            // DateRangePicker
            // 
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            CancelButton = buttonAnnulla;
            ClientSize = new Size(619, 269);
            Controls.Add(layoutControl1);
            FormBorderStyle = FormBorderStyle.None;
            Margin = new Padding(4, 2, 4, 2);
            Name = "DateRangePicker";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Scegli Range Date";
            ((System.ComponentModel.ISupportInitialize)layoutControl1).EndInit();
            layoutControl1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dateEditA.Properties.CalendarTimeProperties).EndInit();
            ((System.ComponentModel.ISupportInitialize)dateEditA.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)dateEditDa.Properties.CalendarTimeProperties).EndInit();
            ((System.ComponentModel.ISupportInitialize)dateEditDa.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)Root).EndInit();
            ((System.ComponentModel.ISupportInitialize)layoutControlItem1).EndInit();
            ((System.ComponentModel.ISupportInitialize)layoutControlItem2).EndInit();
            ((System.ComponentModel.ISupportInitialize)layoutControlItem3).EndInit();
            ((System.ComponentModel.ISupportInitialize)layoutControlItem4).EndInit();
            ((System.ComponentModel.ISupportInitialize)layoutControlItem5).EndInit();
            ((System.ComponentModel.ISupportInitialize)layoutControlItem6).EndInit();
            ((System.ComponentModel.ISupportInitialize)emptySpaceItem1).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private DevExpress.XtraLayout.LayoutControl layoutControl1;
        private DevExpress.XtraEditors.SimpleButton buttonConferma;
        private DevExpress.XtraEditors.DateEdit dateEditA;
        private DevExpress.XtraEditors.DateEdit dateEditDa;
        private DevExpress.XtraLayout.LayoutControlGroup Root;
        private DevExpress.XtraLayout.LayoutControlItem layoutControlItem1;
        private DevExpress.XtraLayout.LayoutControlItem layoutControlItem2;
        private DevExpress.XtraLayout.LayoutControlItem layoutControlItem3;
        private DevExpress.XtraEditors.SimpleButton buttonAnnulla;
        private DevExpress.XtraLayout.LayoutControlItem layoutControlItem4;
        private DevExpress.XtraEditors.LabelControl labelControl1;
        private DevExpress.XtraLayout.LayoutControlItem layoutControlItem5;
        private DevExpress.XtraEditors.LabelControl labelControl2;
        private DevExpress.XtraLayout.LayoutControlItem layoutControlItem6;
        private DevExpress.XtraLayout.EmptySpaceItem emptySpaceItem1;
    }
}