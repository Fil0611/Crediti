using DevExpress.XtraEditors;   // RELEASE
using DevExpress.XtraSplashScreen;
using DevExpress.XtraWaitForm;
using System.Diagnostics;
using Velopack;                 // RELEASE

namespace Common.Utility {
    public class Updater {
        public static async Task CheckUpdate(string updatePath) {
#if !DEBUG
            UpdateManager mgr = new UpdateManager(updatePath);
            UpdateInfo? nuovaVersione;
            Action<int> progress = p => {
                SplashScreenManager.Default
                    ?.SetWaitFormCaption($"Scaricamento aggiornamento...");

                SplashScreenManager.Default
                    ?.SetWaitFormDescription($"{p}% completato");
            };

            // Controllo se è disponibile una nuova versione
            nuovaVersione = await mgr.CheckForUpdatesAsync();
            if (nuovaVersione == null) {
                XtraMessageBox.Show("Nessun aggiornamento disponibile.", "Aggiornamento App", MessageBoxButtons.OK);
                return;     // Nessun aggiornamento disponibile
            }

            if (XtraMessageBox.Show("Nuova versione disponibile.\nDesideri aggiornare?", "Aggiornamento App", MessageBoxButtons.YesNo) == DialogResult.Yes) {
                // Mostro waiting form
                SplashScreenManager.ShowForm(
                    Application.OpenForms[0], 
                    typeof(WaitForm), 
                    true, 
                    true
                );
                
                // Scarico l'aggiornamento
                await mgr.DownloadUpdatesAsync(nuovaVersione!, progress);

                // Chiudo waiting form
                try { SplashScreenManager.CloseForm(); }
                finally { if (SplashScreenManager.Default != null) SplashScreenManager.CloseForm(false); }

                // Imposto DidUpdateSettingsFile a False così che ala prossima esecuzione vengano controllate per nuove impostazioni
                Properties.Settings.Default.DidUpdateSettingsFile = false;
                Properties.Settings.Default.Save();

                // Installi l'aggiornamento
                mgr.ApplyUpdatesAndRestart(nuovaVersione!);
            } else return;
#else
            Debug.WriteLine($"Controllo Aggiornamento al percorso {updatePath}.");
#endif
        }
    }
}