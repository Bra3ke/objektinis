namespace objektinis
{
    public partial class AdminForm : Form
    {
        private readonly User _admin;

        public AdminForm(User admin)
        {
            InitializeComponent();
            _admin = admin;
            LoadUsers();
        }

        private void LoadUsers()
        {
            try
            {
                lstUsers.Items.Clear();
                foreach (User u in DatabaseHelper.GetAllUsers())
                {
                    lstUsers.Items.Add(new UserItem(u));
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Klaida: " + ex.Message);
            }
        }

        private void btnAddUser_Click(object? sender, EventArgs e)
        {
            string username = txtUser.Text.Trim();
            string password = txtPass.Text;

            if (username == "" || password == "")
            {
                MessageBox.Show("Užpildykite vartotojo vardą ir slaptažodį.");
                return;
            }

            if (password.Length < 4)
            {
                MessageBox.Show("Slaptažodis turi būti bent 4 simbolių.");
                return;
            }

            try
            {
                DatabaseHelper.AddUser(username, password, cmbRole.SelectedItem!.ToString()!);
                txtUser.Clear();
                txtPass.Clear();
                LoadUsers();
            }
            catch (Microsoft.Data.Sqlite.SqliteException)
            {
                MessageBox.Show("Toks vartotojo vardas jau egzistuoja.");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Klaida: " + ex.Message);
            }
        }

        private void btnDeleteUser_Click(object? sender, EventArgs e)
        {
            if (lstUsers.SelectedItem is not UserItem item)
            {
                MessageBox.Show("Pirmiausia pasirinkite vartotoją.");
                return;
            }

            if (item.User.Id == _admin.Id)
            {
                MessageBox.Show("Negalite ištrinti savęs.");
                return;
            }

            try
            {
                DatabaseHelper.DeleteUser(item.User.Id);
                LoadUsers();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Nepavyko ištrinti (galbūt turi paskolų): " + ex.Message);
            }
        }

        private class UserItem
        {
            public User User { get; }
            public UserItem(User user) { User = user; }
            public override string ToString() => $"{User.Username} ({User.Role})";
        }
    }
}