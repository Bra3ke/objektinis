namespace objektinis
{
    public partial class ReadersForm : Form
    {
        public ReadersForm()
        {
            InitializeComponent();
            LoadReaders();
        }

        private void LoadReaders()
        {
            try
            {
                lstReaders.Items.Clear();
                foreach (ReaderInfo r in ReaderRepository.GetAll())
                {
                    lstReaders.Items.Add(r);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Klaida: " + ex.Message);
            }
        }

        private void ClearFields()
        {
            txtUser.Clear();
            txtPass.Clear();
        }

        private void lstReaders_SelectedIndexChanged(object? sender, EventArgs e)
        {
            if (lstReaders.SelectedItem is ReaderInfo r)
            {
                txtUser.Text = r.Username;
                txtPass.Clear();
            }
        }

        private void btnAdd_Click(object? sender, EventArgs e)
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
                ReaderRepository.Add(username, password);
                ClearFields();
                LoadReaders();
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

        private void btnUpdate_Click(object? sender, EventArgs e)
        {
            if (lstReaders.SelectedItem is not ReaderInfo r)
            {
                MessageBox.Show("Pirmiausia pasirinkite skaitytoją.");
                return;
            }

            string username = txtUser.Text.Trim();
            string password = txtPass.Text;

            if (username == "")
            {
                MessageBox.Show("Įveskite vartotojo vardą.");
                return;
            }

            if (password != "" && password.Length < 4)
            {
                MessageBox.Show("Slaptažodis turi būti bent 4 simbolių.");
                return;
            }

            try
            {
                ReaderRepository.Update(r.Id, username, password);
                ClearFields();
                LoadReaders();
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

        private void btnBlock_Click(object? sender, EventArgs e)
        {
            if (lstReaders.SelectedItem is not ReaderInfo r)
            {
                MessageBox.Show("Pirmiausia pasirinkite skaitytoją.");
                return;
            }

            try
            {
                ReaderRepository.SetBlocked(r.Id, !r.IsBlocked);
                LoadReaders();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Klaida: " + ex.Message);
            }
        }

        private void btnDelete_Click(object? sender, EventArgs e)
        {
            if (lstReaders.SelectedItem is not ReaderInfo r)
            {
                MessageBox.Show("Pirmiausia pasirinkite skaitytoją.");
                return;
            }

            var answer = MessageBox.Show($"Ištrinti skaitytoją \"{r.Username}\"?", "Patvirtinimas", MessageBoxButtons.YesNo);
            if (answer != DialogResult.Yes)
                return;

            try
            {
                ReaderRepository.Delete(r.Id);
                ClearFields();
                LoadReaders();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
    }
}