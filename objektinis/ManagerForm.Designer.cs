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
            txtTitle = new TextBox();
            txtAuthor = new TextBox();
            txtYear = new TextBox();
            btnAdd = new Button();
            lstBooks = new ListBox();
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

            lstBooks.FormattingEnabled = true;
            lstBooks.Location = new Point(270, 20);
            lstBooks.Name = "lstBooks";
            lstBooks.Size = new Size(380, 324);

            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(680, 370);
            Controls.Add(lblTitle);
            Controls.Add(txtTitle);
            Controls.Add(lblAuthor);
            Controls.Add(txtAuthor);
            Controls.Add(lblYear);
            Controls.Add(txtYear);
            Controls.Add(btnAdd);
            Controls.Add(lstBooks);
            Name = "ManagerForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Vadybininko langas";
            ResumeLayout(false);
            PerformLayout();
        }

        private Label lblTitle;
        private Label lblAuthor;
        private Label lblYear;
        private TextBox txtTitle;
        private TextBox txtAuthor;
        private TextBox txtYear;
        private Button btnAdd;
        private ListBox lstBooks;
    }
}