using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Common.Forms {
    public partial class DateRangePicker : Form {
        public DateRangePicker() {
            InitializeComponent();
        }

        public DateOnly? dataDa, dataA;

        private void buttonConferma_Click(object sender, EventArgs e) {
            if (dataDa == null && dataA == null) this.DialogResult = DialogResult.Cancel;
            else this.DialogResult = DialogResult.Continue;
            this.Close();
        }

        private void dateEditDa_EditValueChanged(object sender, EventArgs e) {
            this.dataDa = (DateOnly?)dateEditDa.EditValue;
        }

        private void dateEditA_EditValueChanged(object sender, EventArgs e) {
            this.dataA = (DateOnly?)dateEditA.EditValue;
        }
    }
}
