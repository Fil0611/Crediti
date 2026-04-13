using Common.Utility;
using DevExpress.XtraEditors;
using DevExpress.XtraSplashScreen;
using FrontOffice.Forms.Ordini;
using System.Diagnostics;
using System.Globalization;
using System.IO;    // RELEASE
using Velopack;     // RELEASE

namespace FrontOffice {
    internal static class Program {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>

        [STAThread]
        static void Main() {
#if !DEBUG
            VelopackApp.Build().Run();
#endif

            // Imposto cultura della UI DevExpress
            CultureInfo culture = CultureInfo.CreateSpecificCulture("it-IT");
            Thread.CurrentThread.CurrentUICulture = culture;
            Thread.CurrentThread.CurrentCulture = culture;

            CultureInfo.DefaultThreadCurrentCulture = culture;
            CultureInfo.DefaultThreadCurrentUICulture = culture;

            // Controllo preventivamente impostazioni utente per prevenire errori fatali
            if (!Common.Properties.Settings.Default.DidUpdateSettingsFile) {
                JsonSettingsHandler settingsHandler = new();
            }

            // To customize application configuration such as set high DPI settings or default font,
            // see https://aka.ms/applicationconfiguration.
            ApplicationConfiguration.Initialize();

            DevExpress.XtraEditors.WindowsFormsSettings.SetPerMonitorDpiAware();

            // Imposto e mostro lo Splash Screen
            FluentSplashScreenOptions op = new();
            op.Title = "Front Office";
            op.Subtitle = "Gestisci al meglio la tua attività";
            op.RightFooter = "Avvio...";
            op.LeftFooter = "Copyright © 2026 Filippo Battaglin" + Environment.NewLine + "Tutti i diritti riservati.";
            op.LoadingIndicatorType = FluentLoadingIndicatorType.Dots;
            op.OpacityColor = Color.FromArgb(38, 68, 112);
            op.Opacity = 130;
            op.LogoImageOptions.SvgImage = Common.Properties.Resources.logoname;
            op.LogoImageOptions.SvgImageSize = new Size(95, 35);

            SplashScreenManager.ShowFluentSplashScreen(
                op,
                useFadeIn: true,
                useFadeOut: true
            );

            Task.Delay(2000).GetAwaiter().GetResult();

            // Controllo lo stato del DB Ordini
            op = new();
            op.RightFooter = "Controllo lo stato del servizio Ordini...";
            SplashScreenManager.Default.SendCommand(FluentSplashScreenCommand.UpdateOptions, op);

            if (OrdiniHandler.IsDBUp().GetAwaiter().GetResult()) {
                Task.Delay(2000).GetAwaiter().GetResult();

                Common.Properties.Settings.Default.IsOrdiniDBUp = true;

                // Controllo l'esistenza della chiave dell'utente in ENV
                Debug.WriteLine("DB Ordini in funzione!");

                string userID = UserIdRegistryHandler.GetOrCreateUserId().GetAwaiter().GetResult();
                Debug.WriteLine($"ID Utente: {userID}");
            } else {
                Common.Properties.Settings.Default.IsOrdiniDBUp = false;

                XtraMessageBox.Show("La gestione degli ordini al momento non è disponibile.\nContatta l'operatore per sistemare il problema.", "Errore Gestione Ordini", MessageBoxButtons.OK);
                return;
            }

            // Chiudo lo Splash Screen
            SplashScreenManager.CloseForm();

            Application.Run(new NuovoOrdine());
        }
    }
}