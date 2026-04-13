using Common.Utility;
using DevExpress.XtraEditors;
using System.Drawing.Imaging;
using System.IO;
using System.Text.Json;

namespace Common.Forms {
    public partial class AppSettings : Form {
        public AppSettings() {
            InitializeComponent();

            // Carico le impostazioni
            //JsonSettingsHandler settingsHandler = new();
            // - Aggiornamenti
            checkAutoUpdate.Checked = settingsHandler.settings.UpdateSettings?.AutoUpdate ?? true;

            // - Formattazione Condizionale
            checkMovimentiApertiMese.Checked = settingsHandler.settings.ConditionalFormat?.MovimentiApertiMese ?? true;
            checkMovimentiChiusi.Checked = settingsHandler.settings.ConditionalFormat?.MovimentiChiusi ?? true;

            // - Info Azienda
            textNome.Text = settingsHandler.settings.DatiAzienda?.AziendaNome ?? "";
            textIndirizzo.Text = settingsHandler.settings.DatiAzienda?.AziendaIndirizzo;
            textPIva.Text = settingsHandler.settings.DatiAzienda?.AziendaPIva;
            textCodFis.Text = settingsHandler.settings.DatiAzienda?.AziendaCodFis;
            textTel.Text = settingsHandler.settings.DatiAzienda?.AziendaTel;
            textCell.Text = settingsHandler.settings.DatiAzienda?.AziendaCell;
            textEMail.Text = settingsHandler.settings.DatiAzienda?.AziendaEMail;
            textPec.Text = settingsHandler.settings.DatiAzienda?.AziendaPec;
            textNomeBanca.Text = settingsHandler.settings.DatiAzienda?.AziendaNomeBanca;
            textIban.Text = settingsHandler.settings.DatiAzienda?.AziendaIban;
            if (File.Exists(logoFilePath)) {
                using (var fs = new FileStream(logoFilePath, FileMode.Open, FileAccess.Read)) {
                    pictureLogo.Image = Image.FromStream(fs);
                }
            }
        }

        // ATTRIBUTI
        private JsonSettingsHandler settingsHandler = new();

        public string updatePath = "";

        private string logoFilePath = Path.Combine(
            "C:",
            Properties.Settings.Default.CompanyName,
            Properties.Settings.Default.AppName,
            Properties.Settings.Default.AziendaLogoFileName
        );

        private bool didSave = false;

        // METODI
        private void SalvaImpostazioni() {
            // Salvo le impostazioni
            JsonSettingsHandler.SaveSettings(new Settings {
                DatiAzienda = new DatiAzienda {
                    AziendaNome = textNome.Text,
                    AziendaIndirizzo = textIndirizzo.Text,
                    AziendaPIva = textPIva.Text,
                    AziendaCodFis = textCodFis.Text,
                    AziendaTel = textTel.Text,
                    AziendaCell = textCell.Text,
                    AziendaEMail = textEMail.Text,
                    AziendaPec = textPec.Text,
                    AziendaIban = textIban.Text,
                    AziendaNomeBanca = textNomeBanca.Text
                },
                UpdateSettings = new UpdateSettings {
                    AutoUpdate = checkAutoUpdate.Checked
                },
                ConditionalFormat = new ConditionalFormat {
                    MovimentiApertiMese = checkMovimentiApertiMese.Checked,
                    MovimentiChiusi = checkMovimentiChiusi.Checked
                }
            });

            // Salvo il logo
            if (pictureLogo.Image != null) {
                using (var bmp = new Bitmap(pictureLogo.Image)) {
                    if (File.Exists(logoFilePath)) File.Delete(logoFilePath);
                    bmp.Save(logoFilePath, ImageFormat.Png);
                }
            }

            didSave = true;
        }

        private bool SettingsChanged() {
            Settings current = new Settings {
                DatiAzienda = new DatiAzienda {
                    AziendaNome = textNome.Text,
                    AziendaIndirizzo = textIndirizzo.Text,
                    AziendaPIva = textPIva.Text,
                    AziendaCodFis = textCodFis.Text,
                    AziendaTel = textTel.Text,
                    AziendaCell = textCell.Text,
                    AziendaEMail = textEMail.Text,
                    AziendaPec = textPec.Text,
                    AziendaIban = textIban.Text,
                    AziendaNomeBanca = textNomeBanca.Text
                },
                UpdateSettings = new UpdateSettings {
                    AutoUpdate = checkAutoUpdate.Checked
                },
                ConditionalFormat = new ConditionalFormat {
                    MovimentiApertiMese = checkMovimentiApertiMese.Checked,
                    MovimentiChiusi = checkMovimentiChiusi.Checked
                }
            };

            Settings saved = settingsHandler.settings;

            // Serializzo entrambe le impostazioni e confronto le stringhe JSON
            var options = new JsonSerializerOptions { WriteIndented = false };
            string currentJson = JsonSerializer.Serialize(settingsHandler.settings, options);
            string savedJson = JsonSerializer.Serialize(current, options);

            return !string.Equals(currentJson, savedJson, System.StringComparison.Ordinal);
        }

        // EVENTI
        private void buttonSave_Click(object sender, EventArgs e) {
            SalvaImpostazioni();

            if (XtraMessageBox.Show("Impostazioni salvate con successo", "Impostazioni", MessageBoxButtons.OK) == DialogResult.OK) this.Close();
        }

        private async void buttonCheckUpdates_Click(object sender, EventArgs e) {
            SalvaImpostazioni();

            await Updater.CheckUpdate(updatePath);
        }

        private void AppSettings_FormClosing(object sender, FormClosingEventArgs e) {
            if (!didSave) {
                if (SettingsChanged()) {
                    if (XtraMessageBox.Show("Ci sono impostazioni non salvate.\nDesidera salvarle prima di uscire?", "Impostazioni", MessageBoxButtons.YesNo) == DialogResult.Yes) {
                        SalvaImpostazioni();
                    }
                }
            }
        }
    }
}
