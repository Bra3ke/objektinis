using System.Xml.Linq;
using static System.Net.Mime.MediaTypeNames;

namespace objektinis
{
    partial class ReadersForm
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
            lblUser = new Label();
            lblPass = new Label();
            txtUser = new TextBox();
            txtPass = new TextBox();
            btnAdd = new Button();
            btnUpdate = new Button();
            btnBlock = new Button();
            btnDelete = new Button();
            lstReaders = new ListBox();
            SuspendLayout();

            lblUser.AutoSize = true;
            lblUser.Location = new Point(20, 20);
            lblUser.Name = "lblUser";
            lblUser.Text = "Vartotojo vardas";

            txtUser.Location = new Point(20, 45);
            txtUser.Name = "txtUser";
            txtUser.Size = new Size(220, 27);

            lblPass.AutoSize = true;
            lblPass.Location = new Point(20, 85);
            lblPass.Name = "lblPass";
            lblPass.Text = "Slaptažodis (redaguojant gali palikti tuščią)";

            txtPass.Location = new Point(20, 110);
            txtPass.Name = "txtPass";
            txtPass.Size = new Size(220, 27);

            btnAdd.Location = new Point(20, 160);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(220, 35);
            btnAdd.Text = "Pridėti skaitytoją";
            btnAdd.UseVisualStyleBackColor = true;
            btnAdd.Click += btnAdd_Click;

            btnUpdate.Location = new Point(20, 205);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(220, 35);
            btnUpdate.Text = "Išsaugoti pakeitimus";
            btnUpdate.UseVisualStyleBackColor = true;
            btnUpdate.Click += btnUpdate_Click;

            btnBlock.Location = new Point(20, 250);
            btnBlock.Name = "btnBlock";
            btnBlock.Size = new Size(220, 35);
            btnBlock.Text = "Blokuoti / atblokuoti";
            btnBlock.UseVisualStyleBackColor = true;
            btnBlock.Click += btnBlock_Click;

            btnDelete.Location = new Point(20, 295);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(220, 35);
            btnDelete.Text = "Ištrinti pasirinktą";
            btnDelete.UseVisualStyleBackColor = true;
            btnDelete.Click += btnDelete_Click;

            lstReaders.FormattingEnabled = true;
            lstReaders.Location = new Point(270, 20);
            lstReaders.Name = "lstReaders";
            lstReaders.Size = new Size(400, 304);
            lstReaders.SelectedIndexChanged += lstReaders_SelectedIndexChanged;

            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(700, 350);
            Controls.Add(lblUser);
            Controls.Add(txtUser);
            Controls.Add(lblPass);
            Controls.Add(txtPass);
            Controls.Add(btnAdd);
            Controls.Add(btnUpdate);
            Controls.Add(btnBlock);
            Controls.Add(btnDelete);
            Controls.Add(lstReaders);
            Name = "ReadersForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Skaitytojų valdymas";
            ResumeLayout(false);
            PerformLayout();
        }

        private Label lblUser;
        private Label lblPass;
        private TextBox txtUser;
        private TextBox txtPass;
        private Button btnAdd;
        private Button btnUpdate;
        private Button btnBlock;
        private Button btnDelete;
        private ListBox lstReaders;
    }
}