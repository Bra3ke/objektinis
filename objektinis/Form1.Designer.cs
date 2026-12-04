namespace objektinis
{
    partial class Form1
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
            lblUsername = new Label();
            lblPassword = new Label();
            txtUsername = new TextBox();
            txtPassword = new TextBox();
            btnLogin = new Button();
            SuspendLayout();
            // 
            // lblUsername
            // 
            lblUsername.AutoSize = true;
            lblUsername.Location = new Point(40, 30);
            lblUsername.Name = "lblUsername";
            lblUsername.Text = "Vartotojo vardas";
            // 
            // txtUsername
            // 
            txtUsername.Location = new Point(40, 55);
            txtUsername.Name = "txtUsername";
            txtUsername.Size = new Size(220, 27);
            // 
            // lblPassword
            // 
            lblPassword.AutoSize = true;
            lblPassword.Location = new Point(40, 100);
            lblPassword.Name = "lblPassword";
            lblPassword.Text = "Slaptažodis";
            // 
            // txtPassword
            // 
            txtPassword.Location = new Point(40, 125);
            txtPassword.Name = "txtPassword";
            txtPassword.PasswordChar = '*';
            txtPassword.Size = new Size(220, 27);
            // 
            // btnLogin
            // 
            btnLogin.Location = new Point(40, 175);
            btnLogin.Name = "btnLogin";
            btnLogin.Size = new Size(220, 35);
            btnLogin.Text = "Prisijungti";
            btnLogin.UseVisualStyleBackColor = true;
            btnLogin.Click += btnLogin_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(300, 240);
            Controls.Add(lblUsername);
            Controls.Add(txtUsername);
            Controls.Add(lblPassword);
            Controls.Add(txtPassword);
            Controls.Add(btnLogin);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Prisijungimas";
            ResumeLayout(false);
            PerformLayout();
        }

        private Label lblUsername;
        private Label lblPassword;
        private TextBox txtUsername;
        private TextBox txtPassword;
        private Button btnLogin;
    }
}