#nullable disable
namespace Invoice;

// Áfás számla, az eredeti állapot: beolvasás, számolás és kiírás egyetlen eseménykezelőben. Így csak kattintgatva próbálható ki.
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

        double rate = 0;
        if (rdbVat27.Checked)
        {
            rate = 0.27;
        }
        else if (rdbVat18.Checked)
        {
            rate = 0.18;
        }
        else if (rdbVat5.Checked)
        {
            rate = 0.05;
        }

        // ez az egy sor a számolás; a teszt nem éri el, mert az ablakba van zárva
        int vat = (int)Math.Round(net * rate, MidpointRounding.AwayFromZero);
        txtVat.Text = vat.ToString();
        txtGross.Text = (net + vat).ToString();
    }
}
