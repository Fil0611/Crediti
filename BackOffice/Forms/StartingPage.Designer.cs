namespace BackOffice.Forms {
    partial class StartingPage {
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(StartingPage));
            buttonCrediti = new DevExpress.XtraEditors.SimpleButton();
            buttonOrdini = new DevExpress.XtraEditors.SimpleButton();
            pictureLogo = new PictureBox();
            labelOrdiniAvailability = new DevExpress.XtraEditors.LabelControl();
            ((System.ComponentModel.ISupportInitialize)pictureLogo).BeginInit();
            SuspendLayout();
            // 
            // buttonCrediti
            // 
            buttonCrediti.Appearance.BackColor = Color.FromArgb(38, 68, 112);
            buttonCrediti.Appearance.Font = new Font("Tahoma", 7.875F, FontStyle.Bold);
            buttonCrediti.Appearance.Options.UseBackColor = true;
            buttonCrediti.Appearance.Options.UseFont = true;
            buttonCrediti.Cursor = Cursors.Hand;
            buttonCrediti.Location = new Point(12, 182);
            buttonCrediti.Name = "buttonCrediti";
            buttonCrediti.Size = new Size(275, 100);
            buttonCrediti.TabIndex = 0;
            buttonCrediti.Text = "Crediti";
            buttonCrediti.Click += buttonCrediti_Click;
            // 
            // buttonOrdini
            // 
            buttonOrdini.Appearance.BackColor = Color.FromArgb(38, 68, 112);
            buttonOrdini.Appearance.Font = new Font("Tahoma", 7.875F, FontStyle.Bold);
            buttonOrdini.Appearance.Options.UseBackColor = true;
            buttonOrdini.Appearance.Options.UseFont = true;
            buttonOrdini.Enabled = false;
            buttonOrdini.Location = new Point(325, 182);
            buttonOrdini.Name = "buttonOrdini";
            buttonOrdini.Size = new Size(275, 100);
            buttonOrdini.TabIndex = 2;
            buttonOrdini.Text = "Ordini";
            buttonOrdini.Click += buttonOrdini_Click;
            // 
            // pictureLogo
            // 
            pictureLogo.Image = (Image)resources.GetObject("pictureLogo.Image");
            pictureLogo.Location = new Point(204, 12);
            pictureLogo.Name = "pictureLogo";
            pictureLogo.Size = new Size(217, 147);
            pictureLogo.SizeMode = PictureBoxSizeMode.Zoom;
            pictureLogo.TabIndex = 3;
            pictureLogo.TabStop = false;
            // 
            // labelOrdiniAvailability
            // 
            labelOrdiniAvailability.Appearance.BackColor = Color.FromArgb(38, 68, 112);
            labelOrdiniAvailability.Appearance.BorderColor = Color.Transparent;
            labelOrdiniAvailability.Appearance.Font = new Font("Tahoma", 7.5F, FontStyle.Bold);
            labelOrdiniAvailability.Appearance.ForeColor = Color.Tomato;
            labelOrdiniAvailability.Appearance.Options.UseBackColor = true;
            labelOrdiniAvailability.Appearance.Options.UseBorderColor = true;
            labelOrdiniAvailability.Appearance.Options.UseFont = true;
            labelOrdiniAvailability.Appearance.Options.UseForeColor = true;
            labelOrdiniAvailability.Appearance.Options.UseTextOptions = true;
            labelOrdiniAvailability.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            labelOrdiniAvailability.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.None;
            labelOrdiniAvailability.Location = new Point(372, 185);
            labelOrdiniAvailability.Name = "labelOrdiniAvailability";
            labelOrdiniAvailability.Size = new Size(180, 30);
            labelOrdiniAvailability.TabIndex = 4;
            labelOrdiniAvailability.Text = "Non disponibile";
            labelOrdiniAvailability.UseMnemonic = false;
            labelOrdiniAvailability.Visible = false;
            // 
            // StartingPage
            // 
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(75, 128, 194);
            ClientSize = new Size(612, 294);
            Controls.Add(labelOrdiniAvailability);
            Controls.Add(pictureLogo);
            Controls.Add(buttonCrediti);
            Controls.Add(buttonOrdini);
            Name = "StartingPage";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Home Page";
            Load += StartingPage_Load;
            ((System.ComponentModel.ISupportInitialize)pictureLogo).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private DevExpress.XtraEditors.SimpleButton buttonCrediti;
        private DevExpress.XtraEditors.SimpleButton buttonOrdini;
        private PictureBox pictureLogo;
        private DevExpress.XtraEditors.LabelControl labelOrdiniAvailability;
    }
}