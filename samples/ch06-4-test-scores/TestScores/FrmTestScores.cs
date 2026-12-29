#nullable disable
namespace TestScores;

// Az ablak beolvas és kiír; a pontszámokat a ScoreSheet objektum gyűjti.
public partial class FrmTestScores : Form
{
    private readonly ScoreSheet sheet = new();

    public FrmTestScores()
    {
        InitializeComponent();
    }

    private void BtnRecord_Click(object sender, EventArgs e)
    {
        if (txtName.Text.Trim() == "")
        {
            MessageBox.Show("Add meg a nevet!");
            return;
        }
        sheet.Record((int)nudScore.Value);
        lstScores.Items.Add($"{txtName.Text.Trim()} – {nudScore.Value} pont");
        txtName.Clear();
        nudScore.Value = 0;
    }

    private void BtnStatistics_Click(object sender, EventArgs e)
    {
        if (sheet.Count == 0)
        {
            MessageBox.Show("Még nincs rögzített pontszám.");
            return;
        }
        lblStatistics.Text = $"Átlag: {sheet.Average():F2} · legjobb: {sheet.Best}";
    }
}
