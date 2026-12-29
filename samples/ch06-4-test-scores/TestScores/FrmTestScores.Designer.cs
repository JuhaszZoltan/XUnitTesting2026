namespace TestScores
{
    partial class FrmTestScores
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
            lblName = new Label();
            txtName = new TextBox();
            lblScore = new Label();
            nudScore = new NumericUpDown();
            btnRecord = new Button();
            lstScores = new ListBox();
            btnStatistics = new Button();
            lblStatistics = new Label();
            SuspendLayout();
            lblName.Location = new Point(15, 18);
            lblName.Name = "lblName";
            lblName.Size = new Size(80, 20);
            lblName.TabIndex = 0;
            lblName.Text = "Név:";
            txtName.Location = new Point(100, 15);
            txtName.Name = "txtName";
            txtName.Size = new Size(180, 23);
            txtName.TabIndex = 1;
            lblScore.Location = new Point(15, 50);
            lblScore.Name = "lblScore";
            lblScore.Size = new Size(80, 20);
            lblScore.TabIndex = 2;
            lblScore.Text = "Pontszám:";
            nudScore.Location = new Point(100, 47);
            nudScore.Name = "nudScore";
            nudScore.Size = new Size(80, 23);
            nudScore.TabIndex = 3;
            btnRecord.Location = new Point(200, 46);
            btnRecord.Name = "btnRecord";
            btnRecord.Size = new Size(80, 26);
            btnRecord.TabIndex = 4;
            btnRecord.Text = "Rögzít";
            btnRecord.Click += BtnRecord_Click;
            lstScores.Location = new Point(15, 85);
            lstScores.Name = "lstScores";
            lstScores.Size = new Size(265, 95);
            lstScores.TabIndex = 5;
            btnStatistics.Location = new Point(15, 190);
            btnStatistics.Name = "btnStatistics";
            btnStatistics.Size = new Size(90, 26);
            btnStatistics.TabIndex = 6;
            btnStatistics.Text = "Statisztika";
            btnStatistics.Click += BtnStatistics_Click;
            lblStatistics.Location = new Point(115, 195);
            lblStatistics.Name = "lblStatistics";
            lblStatistics.Size = new Size(220, 20);
            lblStatistics.TabIndex = 7;
            lblStatistics.Text = "";
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(345, 230);
            Controls.Add(lblName);
            Controls.Add(txtName);
            Controls.Add(lblScore);
            Controls.Add(nudScore);
            Controls.Add(btnRecord);
            Controls.Add(lstScores);
            Controls.Add(btnStatistics);
            Controls.Add(lblStatistics);
            Name = "FrmTestScores";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Dolgozatpontok";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblName;
        private TextBox txtName;
        private Label lblScore;
        private NumericUpDown nudScore;
        private Button btnRecord;
        private ListBox lstScores;
        private Button btnStatistics;
        private Label lblStatistics;
    }
}
