#nullable disable
using Coffee.Core;

namespace Coffee;

// Az ablak minden eseménye két dolgot tesz: átadja a változást a rendelésnek, aztán megmutatja, milyen lett.
public partial class FrmCoffee : Form
{
    private readonly CoffeeOrder order = new();

    public FrmCoffee()
    {
        InitializeComponent();
        RefreshView();
    }

    private void RdbDrink_CheckedChanged(object sender, EventArgs e)
    {
        if (rdbCoffee.Checked)
        {
            order.ChooseDrink(Drink.Coffee);
        }
        else if (rdbCocoa.Checked)
        {
            order.ChooseDrink(Drink.Cocoa);
        }
        else
        {
            order.ChooseDrink(Drink.Tea);
        }
        RefreshView();
    }

    private void ChkExtra_CheckedChanged(object sender, EventArgs e)
    {
        order.HasSugar = chkSugar.Checked;
        order.HasMilk = chkMilk.Checked;
        order.SetLemon(chkLemon.Checked);
        RefreshView();
    }

    private void RefreshView()                     // az ablak azt mutatja, amit a rendelés tud magáról
    {
        chkLemon.Enabled = order.CanHaveLemon;
        chkLemon.Checked = order.HasLemon;
        txtTotal.Text = order.Total.ToString();
    }
}
