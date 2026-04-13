using BackOffice.Forms.Crediti;
using BackOffice.Forms.Ordini;
using Common.Utility;
using Common.Forms;
using System.Threading.Tasks;
using DevExpress.XtraEditors;

namespace BackOffice.Forms {
    public partial class StartingPage : Form {
        public StartingPage() {
            InitializeComponent();
        }

        // ATTRIBUTI
        private JsonSettingsHandler settingsHandler = new();

        // EVENTI
        private void buttonCrediti_Click(object sender, EventArgs e) {
            var FormCrediti = new ListaClienti();
            FormCrediti.Show(this);
        }

        private async void buttonOrdini_Click(object sender, EventArgs e) {
            var WIP = new WIP();
            //WIP.Show(this);
            //return;

            // Secondo controllo di sicurezza per verificare se il servizio ordini è disponibile
            if (!await OrdiniHandler.IsDBUp()) {
                Common.Properties.Settings.Default.IsOrdiniDBUp = false;
                XtraMessageBox.Show("La gestione degli ordini al momento non è disponibile.\nContatta l'operatore per sistemare il problema.", "Errore Gestione Ordini", MessageBoxButtons.OK);
                buttonOrdini.Enabled = false;
                labelOrdiniAvailability.Visible = true;

                return;
            }

            Common.Properties.Settings.Default.IsOrdiniDBUp = true;
            var FormOrdini = new ListaOrdini();
            FormOrdini.Show(this);
        }

        private async void StartingPage_Load(object sender, EventArgs e) {
            if (settingsHandler.settings.UpdateSettings?.AutoUpdate ?? true) await Updater.CheckUpdate(Properties.Settings.Default.UpdatePath);
            if (!Common.Properties.Settings.Default.IsOrdiniDBUp) {
                buttonOrdini.Enabled = false;
                labelOrdiniAvailability.Visible = true;
            } else {
                //buttonOrdini.Enabled = true;
                labelOrdiniAvailability.Visible = false;
            }
        }
    }
}
