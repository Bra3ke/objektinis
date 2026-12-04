namespace objektinis
{
    partial class ManagerForm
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
            lblTitle = new Label();
            lblAuthor = new Label();
            lblYear = new Label();
            lblLoans = new Label();
            txtTitle = new TextBox();
            txtAuthor = new TextBox();
            txtYear = new TextBox();
            btnAdd = new Button();
            btnRefresh = new Button();
            btnReturn = new Button();
            lstBooks = new ListBox();
            lstLoans = new ListBox();
            cmbSort = new ComboBox();
            SuspendLayout();

            lblTitle.AutoSize = true;
            lblTitle.Location = new Point(20, 20);
            lblTitle.Name = "lblTitle";
            lblTitle.Text = "Pavadinimas";

            txtTitle.Location = new Point(20, 45);
            txtTitle.Name = "txtTitle";
            txtTitle.Size = new Size(220, 27);

            lblAuthor.AutoSize = true;
            lblAuthor.Location = new Point(20, 85);
            lblAuthor.Name = "lblAuthor";
            lblAuthor.Text = "Autorius";

            txtAuthor.Location = new Point(20, 110);
            txtAuthor.Name = "txtAuthor";
            txtAuthor.Size = new Size(220, 27);

            lblYear.AutoSize = true;
            lblYear.Location = new Point(20, 150);
            lblYear.Name = "lblYear";
            lblYear.Text = "Metai";

            txtYear.Location = new Point(20, 175);
            txtYear.Name = "txtYear";
            txtYear.Size = new Size(220, 27);

            btnAdd.Location = new Point(20, 220);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(220, 35);
            btnAdd.Text = "Pridėti knygą";
            btnAdd.UseVisualStyleBackColor = true;
            btnAdd.Click += btnAdd_Click;

            cmbSort.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbSort.Items.AddRange(new object[] { "Rūšiuoti pagal metus", "Rūšiuoti pagal autorių", "Rūšiuoti pagal pavadinimą" });
            cmbSort.Location = new Point(20, 275);
            cmbSort.Name = "cmbSort";
            cmbSort.Size = new Size(220, 28);
            cmbSort.SelectedIndex = 0;
            cmbSort.SelectedIndexChanged += cmbSort_SelectedIndexChanged;

            btnRefresh.Location = new Point(20, 320);
            btnRefresh.Name = "btnRefresh";
            btnRefresh.Size = new Size(220, 35);
            btnRefresh.Text = "Atnaujinti sąrašus";
            btnRefresh.UseVisualStyleBackColor = true;
            btnRefresh.Click += btnRefresh_Click;

            lstBooks.FormattingEnabled = true;
            lstBooks.Location = new Point(270, 20);
            lstBooks.Name = "lstBooks";
            lstBooks.Size = new Size(480, 224);

            lblLoans.AutoSize = true;
            lblLoans.Location = new Point(270, 260);
            lblLoans.Name = "lblLoans";
            lblLoans.Text = "Pasiskolintos knygos (kas pasiskolinęs)";

            lstLoans.FormattingEnabled = true;
            lstLoans.Location = new Point(270, 285);
            lstLoans.Name = "lstLoans";
            lstLoans.Size = new Size(480, 164);

            btnReturn.Location = new Point(270, 455);
            btnReturn.Name = "btnReturn";
            btnReturn.Size = new Size(480, 35);
            btnReturn.Text = "Grąžinti pasirinktą knygą (už vartotoją)";
            btnReturn.UseVisualStyleBackColor = true;
            btnReturn.Click += btnReturn_Click;

            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(780, 510);
            Controls.Add(lblTitle);
            Controls.Add(txtTitle);
            Controls.Add(lblAuthor);
            Controls.Add(txtAuthor);
            Controls.Add(lblYear);
            Controls.Add(txtYear);
            Controls.Add(btnAdd);
            Controls.Add(cmbSort);
            Controls.Add(btnRefresh);
            Controls.Add(lstBooks);
            Controls.Add(lblLoans);
            Controls.Add(lstLoans);
            Controls.Add(btnReturn);
            Name = "ManagerForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Vadybininko langas";
            ResumeLayout(false);
            PerformLayout();
        }

        private Label lblTitle;
        private Label lblAuthor;
        private Label lblYear;
        private Label lblLoans;
        private TextBox txtTitle;
        private TextBox txtAuthor;
        private TextBox txtYear;
        private Button btnAdd;
        private Button btnRefresh;
        private ListBox lstBooks;
        private ListBox lstLoans;
        private ComboBox cmbSort;
        private Button btnReturn;
    }
}