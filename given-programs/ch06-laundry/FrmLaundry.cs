#nullable disable
// Mosószalon
// Egy mosás ára: 30 fokon 900 Ft, 60 fokon 1100 Ft, 90 fokon 1300 Ft; egyszerre 1-4 gép használható.
// Szárítás: minden megkezdett 10 perc 150 Ft; 0 perc is választható.
// 3000 Ft-tól (a 3000 Ft is) 10% kedvezmény jár az egész összegre.

namespace Laundry;

public partial class FrmLaundry : Form
{
    public FrmLaundry()
    {
        InitializeComponent();
    }

    private void BtnTotal_Click(object sender, EventArgs e)
    {
        int price = 900;
        if (rdb60.Checked)
        {
            price = 1100;
        }
        if (rdb90.Checked)
        {
            price = 1300;
        }

        int total = price * (int)nudMachines.Value;
        int minutes = (int)nudDrying.Value;
        total += (minutes / 10 + 1) * 150;

        if (total > 3000)
        {
            total = total * 90 / 100;
        }
        txtTotal.Text = total + " Ft";
    }
}
