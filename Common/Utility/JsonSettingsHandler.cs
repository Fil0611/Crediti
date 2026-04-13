using DevExpress.XtraEditors;
using DevExpress.XtraReports.Native;
using System.Diagnostics;
using System.IO;
using System.Text.Json;
using System.Text.Json.Nodes;

namespace Common.Utility {
    public class JsonSettingsHandler {
        // ATTRIBUTI
        private static string settingsFilepath = Path.Combine(
            "C:",
            Properties.Settings.Default.CompanyName,
            Properties.Settings.Default.AppName,
            Properties.Settings.Default.SettingsFileName
        );

        public Settings settings = FetchSettings() ?? new();

        // METODI
        public static Settings? FetchSettings() {
            // Se il file esiste leggo le impostazioni, sennò lo creo senza contenuto
            if (File.Exists(settingsFilepath)) {
                string jsonString = File.ReadAllText(settingsFilepath);
                Settings? fetchedSettings;

                try {
                    fetchedSettings = JsonSerializer.Deserialize<Settings>(jsonString);
                } catch (JsonException e) {
                    XtraMessageBox.Show("Le impostazioni utente sono corrotte.\nVerranno ripristinati i valori default.\nPer favore recarsi nelle impostazioni e reimpostarle.", "Errore Impostazioni Utente", MessageBoxButtons.OK);
                    fetchedSettings = null;
                }

                SaveSettings(fetchedSettings ?? new());

                return fetchedSettings;
            } else {
                File.Create(settingsFilepath).Close();

                string jsonString = JsonSerializer.Serialize(new Settings(), new JsonSerializerOptions { WriteIndented = true });
                File.WriteAllText(settingsFilepath, jsonString);

                return null;
            }
        }

        public static void SaveSettings(Settings settings) {
            string jsonString = JsonSerializer.Serialize(settings, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(settingsFilepath, jsonString);

            Console.WriteLine(File.ReadAllText(settingsFilepath));
        }

        public static void UpdateSettingsFile() {
            Settings? currentSettings = FetchSettings();
            Debug.WriteLine(currentSettings?.ToString());
        }
    }

    public class Settings {
        // ATTRIBUTI
        public DatiAzienda DatiAzienda { get; set; } = new();
        public UpdateSettings UpdateSettings { get; set; } = new();
        public ConditionalFormat ConditionalFormat { get; set; } = new();

        // METODI
        override public string ToString() {
            return $"""
                Dati Azienda:
                    Nome: {DatiAzienda?.AziendaNome},
                    P. IVA: {DatiAzienda?.AziendaPIva},
                    C. F.: {DatiAzienda?.AziendaCodFis},
                    Indirizzo: {DatiAzienda?.AziendaIndirizzo},
                    Cell.: {DatiAzienda?.AziendaCell},
                    Tel.: {DatiAzienda?.AziendaTel},
                    E-mail: {DatiAzienda?.AziendaEMail},
                    Pec: {DatiAzienda?.AziendaPec},
                    IBAN: {DatiAzienda?.AziendaIban},
                    Banca: {DatiAzienda?.AziendaNomeBanca}
                Aggiornamenti:
                    Auto-update: {UpdateSettings?.AutoUpdate}
                Formattazione Condizionale:
                    30gg+: {ConditionalFormat?.MovimentiApertiMese},
                    Chiusi: {ConditionalFormat?.MovimentiChiusi}
            """;
        }
    }

    public class DatiAzienda {
        public string? AziendaNome { get; set; } = null;
        public string? AziendaPIva { get; set; } = null;
        public string? AziendaCodFis { get; set; } = null;
        public string? AziendaIndirizzo { get; set; } = null;
        public string? AziendaCell { get; set; } = null;
        public string? AziendaTel { get; set; } = null;
        public string? AziendaEMail { get; set; } = null;
        public string? AziendaPec { get; set; } = null;
        public string? AziendaIban { get; set; } = null;
        public string? AziendaNomeBanca { get; set; } = null;
    }

    public class UpdateSettings {
        public bool AutoUpdate { get; set; } = true;
    }

    public class ConditionalFormat {
        public bool MovimentiApertiMese { get; set; } = true;
        public bool MovimentiChiusi { get; set; } = true;
    }
}
