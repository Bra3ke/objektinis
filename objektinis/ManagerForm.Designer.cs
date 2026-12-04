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
            lblCategory = new Label();
            lblLoans = new Label();
            txtTitle = new TextBox();
            txtAuthor = new TextBox();
            txtYear = new TextBox();
            cmbCategory = new ComboBox();
            btnAdd = new Button();
            btnUpdate = new Button();
            btnDelete = new Button();
            btnRefresh = new Button();
            btnReturn = new Button();
            btnReaders = new Button();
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

            lblCategory.AutoSize = true;
            lblCategory.Location = new Point(20, 215);
            lblCategory.Name = "lblCategory";
            lblCategory.Text = "Kategorija";

            cmbCategory.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbCategory.Items.AddRange(new object[] { "Knyga", "Vadovėlis", "Žurnalas" });
            cmbCategory.Location = new Point(20, 240);
            cmbCategory.Name = "cmbCategory";
            cmbCategory.Size = new Size(220, 28);
            cmbCategory.SelectedIndex = 0;

            btnAdd.Location = new Point(20, 285);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(220, 35);
            btnAdd.Text = "Pridėti knygą";
            btnAdd.UseVisualStyleBackColor = true;
            btnAdd.Click += btnAdd_Click;

            btnUpdate.Location = new Point(20, 330);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(220, 35);
            btnUpdate.Text = "Išsaugoti pakeitimus";
            btnUpdate.UseVisualStyleBackColor = true;
            btnUpdate.Click += btnUpdate_Click;

            btnDelete.Location = new Point(20, 375);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(220, 35);
            btnDelete.Text = "Ištrinti pasirinktą knygą";
            btnDelete.UseVisualStyleBackColor = true;
            btnDelete.Click += btnDelete_Click;

            cmbSort.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbSort.Items.AddRange(new object[] { "Rūšiuoti pagal metus", "Rūšiuoti pagal autorių", "Rūšiuoti pagal pavadinimą" });
            cmbSort.Location = new Point(20, 425);
            cmbSort.Name = "cmbSort";
            cmbSort.Size = new Size(220, 28);
            cmbSort.SelectedIndex = 0;
            cmbSort.SelectedIndexChanged += cmbSort_SelectedIndexChanged;

            btnRefresh.Location = new Point(20, 465);
            btnRefresh.Name = "btnRefresh";
            btnRefresh.Size = new Size(220, 35);
            btnRefresh.Text = "Atnaujinti sąrašus";
            btnRefresh.UseVisualStyleBackColor = true;
            btnRefresh.Click += btnRefresh_Click;

            lstBooks.FormattingEnabled = true;
            lstBooks.Location = new Point(270, 20);
            lstBooks.Name = "lstBooks";
            lstBooks.Size = new Size(480, 224);
            lstBooks.SelectedIndexChanged += lstBooks_SelectedIndexChanged;

            lblLoans.AutoSize = true;
            lblLoans.Location = new Point(270, 260);
            lblLoans.Name = "lblLoans";
            lblLoans.Text = "Pasiskolintos knygos (kas pasiskolinęs)";

            lstLoans.FormattingEnabled = true;
            lstLoans.Location = new Point(270, 285);
            lstLoans.Name = "lstLoans";
            lstLoans.Size = new Size(480, 164);

            btnReturn.Location = new Point(270, 465);
            btnReturn.Name = "btnReturn";
            btnReturn.Size = new Size(480, 35);
            btnReturn.Text = "Grąžinti pasirinktą knygą (už vartotoją)";
            btnReturn.UseVisualStyleBackColor = true;
            btnReturn.Click += btnReturn_Click;

            btnReaders.Location = new Point(270, 510);
            btnReaders.Name = "btnReaders";
            btnReaders.Size = new Size(480, 35);
            btnReaders.Text = "Skaitytojų valdymas";
            btnReaders.UseVisualStyleBackColor = true;
            btnReaders.Click += btnReaders_Click;

            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(780, 565);
            Controls.Add(lblTitle);
            Controls.Add(txtTitle);
            Controls.Add(lblAuthor);
            Controls.Add(txtAuthor);
            Controls.Add(lblYear);
            Controls.Add(txtYear);
            Controls.Add(lblCategory);
            Controls.Add(cmbCategory);
            Controls.Add(btnAdd);
            Controls.Add(btnUpdate);
            Controls.Add(btnDelete);
            Controls.Add(cmbSort);
            Controls.Add(btnRefresh);
            Controls.Add(lstBooks);
            Controls.Add(lblLoans);
            Controls.Add(lstLoans);
            Controls.Add(btnReturn);
            Controls.Add(btnReaders);
            Name = "ManagerForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Bibliotekininko langas";
            ResumeLayout(false);
            PerformLayout();
        }

        private Label lblTitle;
        private Label lblAuthor;
        private Label lblYear;
        private Label lblCategory;
        private Label lblLoans;
        private TextBox txtTitle;
        private TextBox txtAuthor;
        private TextBox txtYear;
        private ComboBox cmbCategory;
        private Button btnAdd;
        private Button btnUpdate;
        private Button btnDelete;
        private Button btnRefresh;
        private Button btnReturn;
        private Button btnReaders;
        private ListBox lstBooks;
        private ListBox lstLoans;
        private ComboBox cmbSort;

    }
}
