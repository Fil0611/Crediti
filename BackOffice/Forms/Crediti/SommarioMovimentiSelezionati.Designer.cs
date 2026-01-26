namespace BackOffice.Forms.Crediti {
    partial class SommarioMovimentiSelezionati {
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
            tablePanel1 = new DevExpress.Utils.Layout.TablePanel();
            separatorControl1 = new DevExpress.XtraEditors.SeparatorControl();
            labelTextTotSaldi = new DevExpress.XtraEditors.LabelControl();
            labelTextTotImportiPagati = new DevExpress.XtraEditors.LabelControl();
            labelTextTotImporti = new DevExpress.XtraEditors.LabelControl();
            labelTotSaldi = new DevExpress.XtraEditors.LabelControl();
            labelTotImporti = new DevExpress.XtraEditors.LabelControl();
            labelTotImportiPagati = new DevExpress.XtraEditors.LabelControl();
            buttonSalda = new DevExpress.XtraEditors.SimpleButton();
            textImportoPagato = new DevExpress.XtraEditors.CalcEdit();
            ((System.ComponentModel.ISupportInitialize)tablePanel1).BeginInit();
            tablePanel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)separatorControl1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)textImportoPagato.Properties).BeginInit();
            SuspendLayout();
            // 
            // tablePanel1
            // 
            tablePanel1.Columns.AddRange(new DevExpress.Utils.Layout.TablePanelColumn[] { new DevExpress.Utils.Layout.TablePanelColumn(DevExpress.Utils.Layout.TablePanelEntityStyle.Relative, 20F), new DevExpress.Utils.Layout.TablePanelColumn(DevExpress.Utils.Layout.TablePanelEntityStyle.Relative, 20F), new DevExpress.Utils.Layout.TablePanelColumn(DevExpress.Utils.Layout.TablePanelEntityStyle.Relative, 2F), new DevExpress.Utils.Layout.TablePanelColumn(DevExpress.Utils.Layout.TablePanelEntityStyle.Relative, 20F) });
            tablePanel1.Controls.Add(separatorControl1);
            tablePanel1.Controls.Add(labelTextTotSaldi);
            tablePanel1.Controls.Add(labelTextTotImportiPagati);
            tablePanel1.Controls.Add(labelTextTotImporti);
            tablePanel1.Controls.Add(labelTotSaldi);
            tablePanel1.Controls.Add(labelTotImporti);
            tablePanel1.Controls.Add(labelTotImportiPagati);
            tablePanel1.Controls.Add(buttonSalda);
            tablePanel1.Controls.Add(textImportoPagato);
            tablePanel1.Dock = DockStyle.Fill;
            tablePanel1.Location = new Point(0, 0);
            tablePanel1.Margin = new Padding(4, 2, 4, 2);
            tablePanel1.Name = "tablePanel1";
            tablePanel1.Rows.AddRange(new DevExpress.Utils.Layout.TablePanelRow[] { new DevExpress.Utils.Layout.TablePanelRow(DevExpress.Utils.Layout.TablePanelEntityStyle.Relative, 20F), new DevExpress.Utils.Layout.TablePanelRow(DevExpress.Utils.Layout.TablePanelEntityStyle.Relative, 20F), new DevExpress.Utils.Layout.TablePanelRow(DevExpress.Utils.Layout.TablePanelEntityStyle.Relative, 5F), new DevExpress.Utils.Layout.TablePanelRow(DevExpress.Utils.Layout.TablePanelEntityStyle.Relative, 20F) });
            tablePanel1.Size = new Size(914, 198);
            tablePanel1.TabIndex = 0;
            tablePanel1.UseSkinIndents = true;
            // 
            // separatorControl1
            // 
            tablePanel1.SetColumn(separatorControl1, 2);
            separatorControl1.Dock = DockStyle.Fill;
            separatorControl1.LineOrientation = Orientation.Vertical;
            separatorControl1.LineThickness = 4;
            separatorControl1.Location = new Point(587, 22);
            separatorControl1.Margin = new Padding(4, 2, 4, 2);
            separatorControl1.Name = "separatorControl1";
            tablePanel1.SetRow(separatorControl1, 0);
            tablePanel1.SetRowSpan(separatorControl1, 2);
            separatorControl1.Size = new Size(20, 92);
            separatorControl1.TabIndex = 8;
            // 
            // labelTextTotSaldi
            // 
            labelTextTotSaldi.Appearance.Options.UseTextOptions = true;
            labelTextTotSaldi.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            tablePanel1.SetColumn(labelTextTotSaldi, 3);
            labelTextTotSaldi.Dock = DockStyle.Fill;
            labelTextTotSaldi.Location = new Point(615, 70);
            labelTextTotSaldi.Margin = new Padding(4, 2, 4, 2);
            labelTextTotSaldi.Name = "labelTextTotSaldi";
            tablePanel1.SetRow(labelTextTotSaldi, 1);
            labelTextTotSaldi.Size = new Size(273, 44);
            labelTextTotSaldi.TabIndex = 7;
            labelTextTotSaldi.Text = "0,00 €";
            // 
            // labelTextTotImportiPagati
            // 
            labelTextTotImportiPagati.Appearance.Options.UseTextOptions = true;
            labelTextTotImportiPagati.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            tablePanel1.SetColumn(labelTextTotImportiPagati, 1);
            labelTextTotImportiPagati.Dock = DockStyle.Fill;
            labelTextTotImportiPagati.Location = new Point(307, 70);
            labelTextTotImportiPagati.Margin = new Padding(4, 2, 4, 2);
            labelTextTotImportiPagati.Name = "labelTextTotImportiPagati";
            tablePanel1.SetRow(labelTextTotImportiPagati, 1);
            labelTextTotImportiPagati.Size = new Size(273, 44);
            labelTextTotImportiPagati.TabIndex = 6;
            labelTextTotImportiPagati.Text = "0,00 €";
            // 
            // labelTextTotImporti
            // 
            labelTextTotImporti.Appearance.Options.UseTextOptions = true;
            labelTextTotImporti.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            tablePanel1.SetColumn(labelTextTotImporti, 0);
            labelTextTotImporti.Dock = DockStyle.Fill;
            labelTextTotImporti.Location = new Point(26, 70);
            labelTextTotImporti.Margin = new Padding(4, 2, 4, 2);
            labelTextTotImporti.Name = "labelTextTotImporti";
            tablePanel1.SetRow(labelTextTotImporti, 1);
            labelTextTotImporti.Size = new Size(273, 44);
            labelTextTotImporti.TabIndex = 5;
            labelTextTotImporti.Text = "0,00 €";
            // 
            // labelTotSaldi
            // 
            labelTotSaldi.Appearance.Font = new Font("Tahoma", 7.875F, FontStyle.Bold);
            labelTotSaldi.Appearance.Options.UseFont = true;
            labelTotSaldi.Appearance.Options.UseTextOptions = true;
            labelTotSaldi.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            tablePanel1.SetColumn(labelTotSaldi, 3);
            labelTotSaldi.Dock = DockStyle.Fill;
            labelTotSaldi.Location = new Point(615, 22);
            labelTotSaldi.Margin = new Padding(4, 2, 4, 2);
            labelTotSaldi.Name = "labelTotSaldi";
            tablePanel1.SetRow(labelTotSaldi, 0);
            labelTotSaldi.Size = new Size(273, 44);
            labelTotSaldi.TabIndex = 4;
            labelTotSaldi.Text = "Tot. Saldi";
            // 
            // labelTotImporti
            // 
            labelTotImporti.Appearance.Font = new Font("Tahoma", 7.875F, FontStyle.Bold);
            labelTotImporti.Appearance.Options.UseFont = true;
            labelTotImporti.Appearance.Options.UseTextOptions = true;
            labelTotImporti.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            tablePanel1.SetColumn(labelTotImporti, 0);
            labelTotImporti.Dock = DockStyle.Fill;
            labelTotImporti.Location = new Point(26, 22);
            labelTotImporti.Margin = new Padding(4, 2, 4, 2);
            labelTotImporti.Name = "labelTotImporti";
            tablePanel1.SetRow(labelTotImporti, 0);
            labelTotImporti.Size = new Size(273, 44);
            labelTotImporti.TabIndex = 2;
            labelTotImporti.Text = "Tot. Importi";
            // 
            // labelTotImportiPagati
            // 
            labelTotImportiPagati.Appearance.Font = new Font("Tahoma", 7.875F, FontStyle.Bold);
            labelTotImportiPagati.Appearance.Options.UseFont = true;
            labelTotImportiPagati.Appearance.Options.UseTextOptions = true;
            labelTotImportiPagati.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            tablePanel1.SetColumn(labelTotImportiPagati, 1);
            labelTotImportiPagati.Dock = DockStyle.Fill;
            labelTotImportiPagati.Location = new Point(307, 22);
            labelTotImportiPagati.Margin = new Padding(4, 2, 4, 2);
            labelTotImportiPagati.Name = "labelTotImportiPagati";
            tablePanel1.SetRow(labelTotImportiPagati, 0);
            labelTotImportiPagati.Size = new Size(273, 44);
            labelTotImportiPagati.TabIndex = 3;
            labelTotImportiPagati.Text = "Tot. Importi Pagati";
            // 
            // buttonSalda
            // 
            tablePanel1.SetColumn(buttonSalda, 3);
            buttonSalda.Cursor = Cursors.Hand;
            buttonSalda.Dock = DockStyle.Fill;
            buttonSalda.Location = new Point(615, 130);
            buttonSalda.Margin = new Padding(4, 2, 4, 2);
            buttonSalda.Name = "buttonSalda";
            tablePanel1.SetRow(buttonSalda, 3);
            buttonSalda.Size = new Size(273, 44);
            buttonSalda.TabIndex = 0;
            buttonSalda.Text = "Salda Tutti";
            buttonSalda.Click += buttonSalda_Click;
            // 
            // textImportoPagato
            // 
            tablePanel1.SetColumn(textImportoPagato, 0);
            tablePanel1.SetColumnSpan(textImportoPagato, 2);
            textImportoPagato.Location = new Point(26, 132);
            textImportoPagato.Margin = new Padding(4, 2, 4, 2);
            textImportoPagato.Name = "textImportoPagato";
            textImportoPagato.Properties.AllowNullInput = DevExpress.Utils.DefaultBoolean.False;
            textImportoPagato.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) });
            textImportoPagato.Properties.MaskSettings.Set("mask", "c");
            textImportoPagato.Properties.MaskSettings.Set("culture", "it-IT");
            textImportoPagato.Properties.MaskSettings.Set("valueAfterDelete", null);
            textImportoPagato.Properties.MaskSettings.Set("valueType", typeof(float));
            textImportoPagato.Properties.NullValuePrompt = "Inserire l'Importo Pagato se minore di Tot. Importi";
            textImportoPagato.Properties.UseMaskAsDisplayFormat = true;
            tablePanel1.SetRow(textImportoPagato, 3);
            textImportoPagato.Size = new Size(554, 40);
            textImportoPagato.TabIndex = 1;
            textImportoPagato.EditValueChanging += textImportoPagato_EditValueChanging;
            // 
            // SommarioMovimentiSelezionati
            // 
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.Control;
            ClientSize = new Size(914, 198);
            Controls.Add(tablePanel1);
            FormBorderStyle = FormBorderStyle.None;
            Margin = new Padding(4, 2, 4, 2);
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "SommarioMovimentiSelezionati";
            ShowIcon = false;
            ShowInTaskbar = false;
            Text = "SommarioMovimentiSelezionati";
            ((System.ComponentModel.ISupportInitialize)tablePanel1).EndInit();
            tablePanel1.ResumeLayout(false);
            tablePanel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)separatorControl1).EndInit();
            ((System.ComponentModel.ISupportInitialize)textImportoPagato.Properties).EndInit();
            ResumeLayout(false);
        }

        #endregion
        private DevExpress.XtraEditors.SimpleButton buttonSalda;
        private DevExpress.XtraEditors.LabelControl labelTotImporti;
        private DevExpress.XtraEditors.LabelControl labelTotSaldi;
        private DevExpress.XtraEditors.LabelControl labelTotImportiPagati;
        private DevExpress.XtraEditors.CalcEdit textImportoPagato;
        private DevExpress.XtraEditors.LabelControl labelTextTotSaldi;
        private DevExpress.XtraEditors.LabelControl labelTextTotImportiPagati;
        private DevExpress.XtraEditors.LabelControl labelTextTotImporti;
        private DevExpress.XtraEditors.SeparatorControl separatorControl1;
        public DevExpress.Utils.Layout.TablePanel tablePanel1;
    }
}