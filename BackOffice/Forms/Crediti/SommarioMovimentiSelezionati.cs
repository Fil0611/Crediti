using Common.Utility;
using DevExpress.CodeParser;
using DevExpress.XtraEditors;
using System.Configuration;
using System.Diagnostics;
using System.Globalization;

namespace BackOffice.Forms.Crediti {
    public partial class SommarioMovimentiSelezionati : Form {
        public SommarioMovimentiSelezionati() {
            InitializeComponent();
        }

        protected override bool ShowWithoutActivation => true;

        // ATTRIBUTI
        float totImporti = 0;
        float? totImportiPagati, totSaldi;

        private float? val {
            get => _val;
            set {
                if (value != null) _val = MathF.Round(value.Value, 2);
            }
        }
        private float? _val;

        public List<Movimento> movimenti {
            get => _movimenti;
            set {
                _movimenti = value;
                if (value != null) {
                    totImporti = value.Sum(mov => mov.Importo);
                    totImportiPagati = value.Sum(mov => mov.ImportoPagato);
                    totSaldi = totImporti - totImportiPagati;

                    Debug.WriteLine($"{totImporti} - {totImportiPagati} - {totSaldi}");

                    labelTextTotImporti.Text = FormatToCurrencyString(totImporti);
                    labelTextTotImportiPagati.Text = FormatToCurrencyString(totImportiPagati);
                    labelTextTotSaldi.Text = FormatToCurrencyString(totSaldi);

                    Debug.WriteLine($"TOTSALDITEXT: {labelTotSaldi.Text}");
                }
            }
        }
        private List<Movimento> _movimenti = [];

        private bool saldaTutto = true;

        public List<DeltaMovimento> deltaMovimenti = [];

        // METODI
        private string FormatToCurrencyString(float? val) {
            if (val != null) return $"{val.Value.ToString("C", CultureInfo.CurrentCulture)}";
            else return "0,00 €";
        }

        // EVENTI
        private void textImportoPagato_EditValueChanging(object sender, DevExpress.XtraEditors.Controls.ChangingEventArgs e) {
            string? stringVal = e.NewValue.ToString();
            if (stringVal == null) return;
            val = Convert.ToSingle(e.NewValue.ToString()!.Replace('.', ','));

            if (val == null || val == 0 || val == totSaldi) {
                buttonSalda.Text = "Salda Tutti";
                saldaTutto = true;
            } else {
                buttonSalda.Text = "Salda (più vecchio prima)";
                saldaTutto = false;
            }
        }

        private void buttonSalda_Click(object sender, EventArgs e) {
            if (totSaldi < 0) {
                if (XtraMessageBox.Show("Il saldo totale è negativo.\nGli importi pagati esistenti verranno sovrascritti.\nSei sicuro di voler saldare i movimenti?", "Chiusura Movimenti", MessageBoxButtons.YesNo) == DialogResult.No) {
                    return;
                }
            }

            if (saldaTutto) {
                foreach (Movimento mov in _movimenti) {
                    deltaMovimenti.Add(new(mov.ID, dataChiuso: dateDataChiuso.DateOnly, isChiuso: true));
                }
            } else {
                // Ordino i movimento per data di apertura (più vecchio prima)
                movimenti = movimenti.OrderBy(mov => mov.DataCreato).ToList();
                //foreach (var mov in _movimenti) Debug.WriteLine($"{mov.ID} - {mov.Importo}/{mov.ImportoPagato} - {mov.DataCreato}");

                Debug.WriteLine($"Chiudo per: {val} €");

                foreach (Movimento mov in _movimenti) {
                    float saldoMov = mov.Importo - (mov.ImportoPagato ?? 0);

                    // Se è l'ultimo elemento, gli attribuisco tutto il restante
                    if (mov == _movimenti.Last()) {
                        float impPagato = (mov.ImportoPagato ?? 0) + val!.Value;
                        bool isChiuso = impPagato > saldoMov ? true : false;
                        deltaMovimenti.Add(new(mov.ID, impPagato, isChiuso ? dateDataChiuso.DateOnly : null, isChiuso));
                        break;
                    }

                    if (val >= saldoMov) {
                        deltaMovimenti.Add(new(mov.ID, dataChiuso: dateDataChiuso.DateOnly, isChiuso: true));
                    } else if (val < saldoMov) {
                        deltaMovimenti.Add(new(mov.ID, val, null, false));
                        break;
                    }

                    val -= saldoMov;
                }
            }
            this.Close();
        }
    }

    public class DeltaMovimento(
        int ID,
        float? importoPagato = null,
        DateOnly? dataChiuso = null,
        bool isChiuso = false
    ) {
        public int ID { get; set; } = ID;
        public float? importoPagato { get; set; } = importoPagato;
        public DateOnly? dataChiuso { get; set; } = dataChiuso;
        public bool isChiuso { get; set; } = isChiuso;
    }
}
