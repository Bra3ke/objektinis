namespace objektinis
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnLogin_Click(object? sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text;

            if (username == "" || password == "")
            {
                MessageBox.Show("Įveskite vartotojo vardą ir slaptažodį.");
                return;
            }

            try
            {
                User? user = DatabaseHelper.Login(username, password);

                if (user == null)
                {
                    MessageBox.Show("Neteisingas vartotojo vardas arba slaptažodis.");
                    return;
                }

                MessageBox.Show(user.GetWelcomeMessage());

                if (user is Manager)
                {
                    new ManagerForm().Show();
                }
                if (user is Member)
                {
                    new MemberForm(user).Show();
                }
                if (user is Admin)
                {
                    new AdminForm(user).Show();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Klaida: " + ex.Message);
            }
        }
    }
}