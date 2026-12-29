namespace Coffee
{
    partial class FrmCoffee
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null)
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            grpDrinks = new GroupBox();
            rdbCoffee = new RadioButton();
            rdbCocoa = new RadioButton();
            rdbTea = new RadioButton();
            grpExtras = new GroupBox();
            chkSugar = new CheckBox();
            chkMilk = new CheckBox();
            chkLemon = new CheckBox();
            lblTotal = new Label();
            txtTotal = new TextBox();
            SuspendLayout();
            grpDrinks.Location = new Point(15, 15);
            grpDrinks.Name = "grpDrinks";
            grpDrinks.Size = new Size(150, 110);
            grpDrinks.TabIndex = 0;
            grpDrinks.Text = "Italok";
            rdbCoffee.Location = new Point(12, 22);
            rdbCoffee.Name = "rdbCoffee";
            rdbCoffee.Size = new Size(120, 22);
            rdbCoffee.TabIndex = 1;
            rdbCoffee.Text = "Kávé";
            rdbCoffee.Checked = true;
            rdbCoffee.CheckedChanged += RdbDrink_CheckedChanged;
            rdbCocoa.Location = new Point(12, 48);
            rdbCocoa.Name = "rdbCocoa";
            rdbCocoa.Size = new Size(120, 22);
            rdbCocoa.TabIndex = 2;
            rdbCocoa.Text = "Kakaó";
            rdbCocoa.CheckedChanged += RdbDrink_CheckedChanged;
            rdbTea.Location = new Point(12, 74);
            rdbTea.Name = "rdbTea";
            rdbTea.Size = new Size(120, 22);
            rdbTea.TabIndex = 3;
            rdbTea.Text = "Tea";
            rdbTea.CheckedChanged += RdbDrink_CheckedChanged;
            grpExtras.Location = new Point(180, 15);
            grpExtras.Name = "grpExtras";
            grpExtras.Size = new Size(190, 110);
            grpExtras.TabIndex = 4;
            grpExtras.Text = "Hozzávalók";
            chkSugar.Location = new Point(12, 22);
            chkSugar.Name = "chkSugar";
            chkSugar.Size = new Size(170, 22);
            chkSugar.TabIndex = 5;
            chkSugar.Text = "Cukor";
            chkSugar.CheckedChanged += ChkExtra_CheckedChanged;
            chkMilk.Location = new Point(12, 48);
            chkMilk.Name = "chkMilk";
            chkMilk.Size = new Size(170, 22);
            chkMilk.TabIndex = 6;
            chkMilk.Text = "Tej";
            chkMilk.CheckedChanged += ChkExtra_CheckedChanged;
            chkLemon.Location = new Point(12, 74);
            chkLemon.Name = "chkLemon";
            chkLemon.Size = new Size(170, 22);
            chkLemon.TabIndex = 7;
            chkLemon.Text = "Citrom (csak teához)";
            chkLemon.CheckedChanged += ChkExtra_CheckedChanged;
            lblTotal.Location = new Point(15, 145);
            lblTotal.Name = "lblTotal";
            lblTotal.Size = new Size(80, 20);
            lblTotal.TabIndex = 8;
            lblTotal.Text = "Fizetendő:";
            txtTotal.Location = new Point(100, 142);
            txtTotal.Name = "txtTotal";
            txtTotal.Size = new Size(100, 23);
            txtTotal.TabIndex = 9;
            txtTotal.ReadOnly = true;
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(390, 185);
            Controls.Add(grpDrinks);
            grpDrinks.Controls.Add(rdbCoffee);
            grpDrinks.Controls.Add(rdbCocoa);
            grpDrinks.Controls.Add(rdbTea);
            Controls.Add(grpExtras);
            grpExtras.Controls.Add(chkSugar);
            grpExtras.Controls.Add(chkMilk);
            grpExtras.Controls.Add(chkLemon);
            Controls.Add(lblTotal);
            Controls.Add(txtTotal);
            Name = "FrmCoffee";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Kávéautomata";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private GroupBox grpDrinks;
        private RadioButton rdbCoffee;
        private RadioButton rdbCocoa;
        private RadioButton rdbTea;
        private GroupBox grpExtras;
        private CheckBox chkSugar;
        private CheckBox chkMilk;
        private CheckBox chkLemon;
        private Label lblTotal;
        private TextBox txtTotal;
    }
}
