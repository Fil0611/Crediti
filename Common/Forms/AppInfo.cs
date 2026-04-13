using System.Reflection;    // RELEASE
using Velopack;             // RELEASE

namespace Common.Forms {
    public partial class AppInfo : Form {
        public AppInfo() {
            InitializeComponent();

            // Imposto il numero di versione (url hard-coded perché le versioni di FO e BO coincidono sempre)
#if RELEASE
            string version = new UpdateManager("https://github.com/Fil0611/CreditiBO/releases/latest/download").CurrentVersion?.ToString() ?? Assembly.GetExecutingAssembly().GetName().Version?.ToString() ?? "";
#else
            string version = "DEBUG";
#endif
            labelAppVersion.Text = $"Versione {version}";
        }
    }
}
