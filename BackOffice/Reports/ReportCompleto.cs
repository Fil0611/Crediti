using DevExpress.XtraReports.UI;
using System;
using System.Collections;
using System.ComponentModel;
using System.IO;
using System.Drawing;

namespace BackOffice.Reports {
    public partial class ReportCompleto : DevExpress.XtraReports.UI.XtraReport {
        public ReportCompleto() {
            InitializeComponent();
        }

        // EVENTI
        private void pictureAziendaLogo_BeforePrint(object sender, CancelEventArgs e) {
            string logoPath = Path.Combine(
                "C:",
                Common.Properties.Settings.Default.CompanyName,
                Common.Properties.Settings.Default.AppName,
                Common.Properties.Settings.Default.AziendaLogoFileName
            );
            pictureAziendaLogo.ImageUrl = logoPath;
        }
    }
}
