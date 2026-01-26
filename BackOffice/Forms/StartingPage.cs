using BackOffice.Forms.Crediti;
using BackOffice.Forms.Ordini;
using Common.Utility;
using Common.Forms;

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

        private void buttonOrdini_Click(object sender, EventArgs e) {
            var FormOrdini = new ListaOrdini();
            FormOrdini.Show(this);
        }

        private async void StartingPage_Load(object sender, EventArgs e) {
            if (settingsHandler.settings.UpdateSettings.AutoUpdate) await Updater.CheckUpdate(Properties.Settings.Default.UpdatePath);
            if (!Properties.Settings.Default.IsOrdiniDBUp) {
                buttonOrdini.Enabled = false;
                labelOrdiniAvailability.Visible = true;
            } else {
                //buttonOrdini.Enabled = true;
                labelOrdiniAvailability.Visible = false;
            }
        }
    }
}
