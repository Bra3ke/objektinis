namespace objektinis
{
    partial class AdminForm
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
            lblRole = new Label();
            txtUser = new TextBox();
            txtPass = new TextBox();
            cmbRole = new ComboBox();
            btnAddUser = new Button();
            btnDeleteUser = new Button();
            lstUsers = new ListBox();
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
            lblPass.Text = "Slaptažodis";

            txtPass.Location = new Point(20, 110);
            txtPass.Name = "txtPass";
            txtPass.Size = new Size(220, 27);

            lblRole.AutoSize = true;
            lblRole.Location = new Point(20, 150);
            lblRole.Name = "lblRole";
            lblRole.Text = "Rolė";

            cmbRole.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbRole.Items.AddRange(new object[] { "Admin", "Manager", "Member" });
            cmbRole.Location = new Point(20, 175);
            cmbRole.Name = "cmbRole";
            cmbRole.Size = new Size(220, 28);
            cmbRole.SelectedIndex = 2;

            btnAddUser.Location = new Point(20, 220);
            btnAddUser.Name = "btnAddUser";
            btnAddUser.Size = new Size(220, 35);
            btnAddUser.Text = "Pridėti vartotoją";
            btnAddUser.UseVisualStyleBackColor = true;
            btnAddUser.Click += btnAddUser_Click;

            btnDeleteUser.Location = new Point(20, 265);
            btnDeleteUser.Name = "btnDeleteUser";
            btnDeleteUser.Size = new Size(220, 35);
            btnDeleteUser.Text = "Ištrinti pasirinktą";
            btnDeleteUser.UseVisualStyleBackColor = true;
            btnDeleteUser.Click += btnDeleteUser_Click;

            lstUsers.FormattingEnabled = true;
            lstUsers.Location = new Point(270, 20);
            lstUsers.Name = "lstUsers";
            lstUsers.Size = new Size(380, 284);

            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(680, 330);
            Controls.Add(lblUser);
            Controls.Add(txtUser);
            Controls.Add(lblPass);
            Controls.Add(txtPass);
            Controls.Add(lblRole);
            Controls.Add(cmbRole);
            Controls.Add(btnAddUser);
            Controls.Add(btnDeleteUser);
            Controls.Add(lstUsers);
            Name = "AdminForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Administratoriaus langas";
            ResumeLayout(false);
            PerformLayout();
        }

        private Label lblUser;
        private Label lblPass;
        private Label lblRole;
        private TextBox txtUser;
        private TextBox txtPass;
        private ComboBox cmbRole;
        private Button btnAddUser;
        private Button btnDeleteUser;
        private ListBox lstUsers;
    }
}