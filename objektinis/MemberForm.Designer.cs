namespace objektinis
{
    partial class MemberForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            lblBooks = new Label();
            lblLoans = new Label();
            cmbSort = new ComboBox();
            lstBooks = new ListBox();
            btnBorrow = new Button();
            lstLoans = new ListBox();
            btnReturn = new Button();
            SuspendLayout();

            lblBooks.AutoSize = true;
            lblBooks.Location = new Point(20, 20);
            lblBooks.Name = "lblBooks";
            lblBooks.Text = "Laisvos knygos";

            cmbSort.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbSort.Items.AddRange(new object[] { "Rūšiuoti pagal metus", "Rūšiuoti pagal autorių", "Rūšiuoti pagal pavadinimą" });
            cmbSort.Location = new Point(20, 45);
            cmbSort.Name = "cmbSort";
            cmbSort.Size = new Size(420, 28);
            cmbSort.SelectedIndex = 0;
            cmbSort.SelectedIndexChanged += cmbSort_SelectedIndexChanged;

            lstBooks.FormattingEnabled = true;
            lstBooks.Location = new Point(20, 85);
            lstBooks.Name = "lstBooks";
            lstBooks.Size = new Size(420, 244);

            btnBorrow.Location = new Point(20, 345);
            btnBorrow.Name = "btnBorrow";
            btnBorrow.Size = new Size(420, 35);
            btnBorrow.Text = "Pasiskolinti pasirinktą knygą";
            btnBorrow.UseVisualStyleBackColor = true;
            btnBorrow.Click += btnBorrow_Click;

            lblLoans.AutoSize = true;
            lblLoans.Location = new Point(470, 20);
            lblLoans.Name = "lblLoans";
            lblLoans.Text = "Mano pasiskolintos knygos";

            lstLoans.FormattingEnabled = true;
            lstLoans.Location = new Point(470, 45);
            lstLoans.Name = "lstLoans";
            lstLoans.Size = new Size(420, 284);

            btnReturn.Location = new Point(470, 345);
            btnReturn.Name = "btnReturn";
            btnReturn.Size = new Size(420, 35);
            btnReturn.Text = "Grąžinti pasirinktą knygą";
            btnReturn.UseVisualStyleBackColor = true;
            btnReturn.Click += btnReturn_Click;

            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(910, 405);
            Controls.Add(lblBooks);
            Controls.Add(cmbSort);
            Controls.Add(lstBooks);
            Controls.Add(btnBorrow);
            Controls.Add(lblLoans);
            Controls.Add(lstLoans);
            Controls.Add(btnReturn);
            Name = "MemberForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Vartotojo langas";
            ResumeLayout(false);
            PerformLayout();
        }

        private Label lblBooks;
        private Label lblLoans;
        private ComboBox cmbSort;
        private ListBox lstBooks;
        private Button btnBorrow;
        private ListBox lstLoans;
        private Button btnReturn;
    }
}