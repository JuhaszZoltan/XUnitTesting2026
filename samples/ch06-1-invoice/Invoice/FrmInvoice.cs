#nullable disable
using Invoice.Core;

namespace Invoice;

// Az ablak dolga: beolvas, továbbadja a számot, kiírja az eredményt. Nem számol.
public partial class FrmInvoice : Form
{
    public FrmInvoice()
    {
        InitializeComponent();
    }

    private void BtnCalculate_Click(object sender, EventArgs e)
    {
        if (!int.TryParse(txtNet.Text, out int net) || net < 0)
        {
            MessageBox.Show("A nettó ár nemnegatív egész szám legyen!");
            return;
        }

        int vat = VatCalculator.VatOf(net, SelectedPercent());
        txtVat.Text = vat.ToString();
        txtGross.Text = (net + vat).ToString();
    }

    // a kiválasztott áfakulcs, százalékban
    private int SelectedPercent()
    {
        if (rdbVat27.Checked)
        {
            return 27;
        }
        if (rdbVat18.Checked)
        {
            return 18;
        }
        return rdbVat5.Checked ? 5 : 0;
    }
}
