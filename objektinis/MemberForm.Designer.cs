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
            lstBooks = new ListBox();
            btnBorrow = new Button();
            SuspendLayout();

            lstBooks.FormattingEnabled = true;
            lstBooks.Location = new Point(20, 20);
            lstBooks.Name = "lstBooks";
            lstBooks.Size = new Size(420, 244);

            btnBorrow.Location = new Point(20, 280);
            btnBorrow.Name = "btnBorrow";
            btnBorrow.Size = new Size(420, 35);
            btnBorrow.Text = "Pasiskolinti pasirinktą knygą";
            btnBorrow.UseVisualStyleBackColor = true;
            btnBorrow.Click += btnBorrow_Click;

            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(460, 340);
            Controls.Add(lstBooks);
            Controls.Add(btnBorrow);
            Name = "MemberForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Vartotojo langas";
            ResumeLayout(false);
        }

        private ListBox lstBooks;
        private Button btnBorrow;
    }
}