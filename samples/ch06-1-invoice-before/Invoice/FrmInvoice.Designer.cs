namespace Invoice
{
    partial class FrmInvoice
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
            grpVatRate = new GroupBox();
            rdbVat27 = new RadioButton();
            rdbVat18 = new RadioButton();
            rdbVat5 = new RadioButton();
            rdbVat0 = new RadioButton();
            lblNet = new Label();
            txtNet = new TextBox();
            lblVat = new Label();
            txtVat = new TextBox();
            lblGross = new Label();
            txtGross = new TextBox();
            btnCalculate = new Button();
            SuspendLayout();
            grpVatRate.Location = new Point(20, 15);
            grpVatRate.Name = "grpVatRate";
            grpVatRate.Size = new Size(330, 60);
            grpVatRate.TabIndex = 0;
            grpVatRate.Text = "Áfakulcs";
            rdbVat27.Location = new Point(12, 25);
            rdbVat27.Name = "rdbVat27";
            rdbVat27.Size = new Size(70, 22);
            rdbVat27.TabIndex = 1;
            rdbVat27.Text = "27%";
            rdbVat27.Checked = true;
            rdbVat18.Location = new Point(90, 25);
            rdbVat18.Name = "rdbVat18";
            rdbVat18.Size = new Size(70, 22);
            rdbVat18.TabIndex = 2;
            rdbVat18.Text = "18%";
            rdbVat5.Location = new Point(168, 25);
            rdbVat5.Name = "rdbVat5";
            rdbVat5.Size = new Size(70, 22);
            rdbVat5.TabIndex = 3;
            rdbVat5.Text = "5%";
            rdbVat0.Location = new Point(246, 25);
            rdbVat0.Name = "rdbVat0";
            rdbVat0.Size = new Size(70, 22);
            rdbVat0.TabIndex = 4;
            rdbVat0.Text = "0%";
            lblNet.Location = new Point(20, 95);
            lblNet.Name = "lblNet";
            lblNet.Size = new Size(90, 20);
            lblNet.TabIndex = 5;
            lblNet.Text = "Nettó ár:";
            txtNet.Location = new Point(120, 92);
            txtNet.Name = "txtNet";
            txtNet.Size = new Size(150, 23);
            txtNet.TabIndex = 6;
            lblVat.Location = new Point(20, 130);
            lblVat.Name = "lblVat";
            lblVat.Size = new Size(90, 20);
            lblVat.TabIndex = 7;
            lblVat.Text = "Áfa érték:";
            txtVat.Location = new Point(120, 127);
            txtVat.Name = "txtVat";
            txtVat.Size = new Size(150, 23);
            txtVat.TabIndex = 8;
            txtVat.ReadOnly = true;
            lblGross.Location = new Point(20, 165);
            lblGross.Name = "lblGross";
            lblGross.Size = new Size(90, 20);
            lblGross.TabIndex = 9;
            lblGross.Text = "Bruttó ár:";
            txtGross.Location = new Point(120, 162);
            txtGross.Name = "txtGross";
            txtGross.Size = new Size(150, 23);
            txtGross.TabIndex = 10;
            txtGross.ReadOnly = true;
            btnCalculate.Location = new Point(120, 200);
            btnCalculate.Name = "btnCalculate";
            btnCalculate.Size = new Size(100, 28);
            btnCalculate.TabIndex = 11;
            btnCalculate.Text = "Számol";
            btnCalculate.Click += BtnCalculate_Click;
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(370, 245);
            Controls.Add(grpVatRate);
            grpVatRate.Controls.Add(rdbVat27);
            grpVatRate.Controls.Add(rdbVat18);
            grpVatRate.Controls.Add(rdbVat5);
            grpVatRate.Controls.Add(rdbVat0);
            Controls.Add(lblNet);
            Controls.Add(txtNet);
            Controls.Add(lblVat);
            Controls.Add(txtVat);
            Controls.Add(lblGross);
            Controls.Add(txtGross);
            Controls.Add(btnCalculate);
            Name = "FrmInvoice";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Áfás számla";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private GroupBox grpVatRate;
        private RadioButton rdbVat27;
        private RadioButton rdbVat18;
        private RadioButton rdbVat5;
        private RadioButton rdbVat0;
        private Label lblNet;
        private TextBox txtNet;
        private Label lblVat;
        private TextBox txtVat;
        private Label lblGross;
        private TextBox txtGross;
        private Button btnCalculate;
    }
}
