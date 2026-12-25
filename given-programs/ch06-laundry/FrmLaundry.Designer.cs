namespace Laundry
{
    partial class FrmLaundry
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
            grpProgram = new GroupBox();
            rdb30 = new RadioButton();
            rdb60 = new RadioButton();
            rdb90 = new RadioButton();
            lblMachines = new Label();
            nudMachines = new NumericUpDown();
            lblDrying = new Label();
            nudDrying = new NumericUpDown();
            btnTotal = new Button();
            txtTotal = new TextBox();
            SuspendLayout();
            grpProgram.Location = new Point(15, 15);
            grpProgram.Name = "grpProgram";
            grpProgram.Size = new Size(290, 60);
            grpProgram.TabIndex = 0;
            grpProgram.Text = "Mosóprogram";
            rdb30.Location = new Point(12, 25);
            rdb30.Name = "rdb30";
            rdb30.Size = new Size(80, 22);
            rdb30.TabIndex = 1;
            rdb30.Text = "30 fok";
            rdb30.Checked = true;
            rdb60.Location = new Point(100, 25);
            rdb60.Name = "rdb60";
            rdb60.Size = new Size(80, 22);
            rdb60.TabIndex = 2;
            rdb60.Text = "60 fok";
            rdb90.Location = new Point(190, 25);
            rdb90.Name = "rdb90";
            rdb90.Size = new Size(80, 22);
            rdb90.TabIndex = 3;
            rdb90.Text = "90 fok";
            lblMachines.Location = new Point(15, 92);
            lblMachines.Name = "lblMachines";
            lblMachines.Size = new Size(130, 20);
            lblMachines.TabIndex = 4;
            lblMachines.Text = "Gépek száma:";
            nudMachines.Location = new Point(150, 90);
            nudMachines.Name = "nudMachines";
            nudMachines.Size = new Size(70, 23);
            nudMachines.TabIndex = 5;
            nudMachines.Minimum = 1;
            nudMachines.Maximum = 4;
            nudMachines.Value = 1;
            lblDrying.Location = new Point(15, 124);
            lblDrying.Name = "lblDrying";
            lblDrying.Size = new Size(130, 20);
            lblDrying.TabIndex = 6;
            lblDrying.Text = "Szárítás (perc):";
            nudDrying.Location = new Point(150, 122);
            nudDrying.Name = "nudDrying";
            nudDrying.Size = new Size(70, 23);
            nudDrying.TabIndex = 7;
            nudDrying.Maximum = 120;
            btnTotal.Location = new Point(15, 158);
            btnTotal.Name = "btnTotal";
            btnTotal.Size = new Size(120, 28);
            btnTotal.TabIndex = 8;
            btnTotal.Text = "Mennyit fizetek?";
            btnTotal.Click += BtnTotal_Click;
            txtTotal.Location = new Point(150, 160);
            txtTotal.Name = "txtTotal";
            txtTotal.Size = new Size(110, 23);
            txtTotal.TabIndex = 9;
            txtTotal.ReadOnly = true;
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(325, 205);
            Controls.Add(grpProgram);
            grpProgram.Controls.Add(rdb30);
            grpProgram.Controls.Add(rdb60);
            grpProgram.Controls.Add(rdb90);
            Controls.Add(lblMachines);
            Controls.Add(nudMachines);
            Controls.Add(lblDrying);
            Controls.Add(nudDrying);
            Controls.Add(btnTotal);
            Controls.Add(txtTotal);
            Name = "FrmLaundry";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Mosószalon";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private GroupBox grpProgram;
        private RadioButton rdb30;
        private RadioButton rdb60;
        private RadioButton rdb90;
        private Label lblMachines;
        private NumericUpDown nudMachines;
        private Label lblDrying;
        private NumericUpDown nudDrying;
        private Button btnTotal;
        private TextBox txtTotal;
    }
}
