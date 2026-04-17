using DevExpress.XtraEditors;       // RELEASE
using DevExpress.XtraSplashScreen;  // RELEASE
using DevExpress.XtraWaitForm;      // RELEASE
using System.Threading;
using System.Diagnostics;           // DEBUG
using Velopack;
using Common.Forms;                     // RELEASE

namespace Common.Utility {
    public class Updater {
        public static async Task CheckUpdate(string updatePath) {
#if !DEBUG
            UpdateManager mgr = new UpdateManager(updatePath);
            UpdateInfo? nuovaVersione;
            Action<int>? progress = p => {
                SplashScreenManager.Default.SetWaitFormDescription($"{p}%");
            };

            // Controllo se è disponibile una nuova versione
            nuovaVersione = await mgr.CheckForUpdatesAsync();
            if (nuovaVersione == null) {
                XtraMessageBox.Show("Nessun aggiornamento disponibile.", "Aggiornamento App", MessageBoxButtons.OK);
                return;     // Nessun aggiornamento disponibile
            }

            if (XtraMessageBox.Show("Nuova versione disponibile.\nDesideri aggiornare?", "Aggiornamento App", MessageBoxButtons.YesNo) == DialogResult.Yes) {
                // Mostro il WaitForm
                SplashScreenManager.ShowForm(typeof(WaitUpdateForm), true, true);
                
                // Scarico l'aggiornamento
                await mgr.DownloadUpdatesAsync(nuovaVersione!, progress);

                // Imposto DidUpdateSettingsFile a False così che ala prossima esecuzione vengano controllate per nuove impostazioni
                Properties.Settings.Default.DidUpdateSettingsFile = false;
                Properties.Settings.Default.Save();

                // Installi l'aggiornamento
                mgr.ApplyUpdatesAndRestart(nuovaVersione!);

                SplashScreenManager.CloseForm();
            } else return;
#else
            Debug.WriteLine($"Controllo Aggiornamento al percorso {updatePath}.");
#endif
        }
    }
}