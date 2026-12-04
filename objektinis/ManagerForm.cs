using System.Linq;

namespace objektinis
{
    public partial class ManagerForm : Form
    {
        public ManagerForm()
        {
            InitializeComponent();
            LoadAll();
        }
        private void btnReaders_Click(object? sender, EventArgs e)
        {
            new ReadersForm().Show();
        }
        private void LoadAll()
        {
            LoadBooks();
            LoadLoans();
        }

        private void LoadBooks()
        {
            try
            {
                lstBooks.Items.Clear();

                IEnumerable<Book> books = DatabaseHelper.GetAllBooks();

                books = cmbSort.SelectedIndex switch
                {
                    1 => books.OrderBy(b => b.Author).ThenBy(b => b.Title),
                    2 => books.OrderBy(b => b.Title),
                    _ => books.OrderBy(b => b.Year).ThenBy(b => b.Title)
                };

                foreach (Book book in books)
                {
                    lstBooks.Items.Add(book);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Klaida: " + ex.Message);
            }
        }

        private void LoadLoans()
        {
            try
            {
                lstLoans.Items.Clear();
                foreach (LoanInfo loan in LoanService.GetActiveLoans())
                {
                    lstLoans.Items.Add(loan);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Klaida: " + ex.Message);
            }
        }

        private void ClearFields()
        {
            txtTitle.Clear();
            txtAuthor.Clear();
            txtYear.Clear();
            cmbCategory.SelectedIndex = 0;
        }

        private bool ReadInput(out string title, out string author, out int year, out string category)
        {
            title = txtTitle.Text.Trim();
            author = txtAuthor.Text.Trim();
            category = cmbCategory.SelectedItem?.ToString() ?? "Knyga";
            year = 0;

            if (title == "" || author == "")
            {
                MessageBox.Show("Užpildykite pavadinimą ir autorių.");
                return false;
            }

            if (!int.TryParse(txtYear.Text, out year) || year < 1000 || year > DateTime.Now.Year)
            {
                MessageBox.Show("Įveskite teisingus metus.");
                return false;
            }

            return true;
        }

        private void cmbSort_SelectedIndexChanged(object? sender, EventArgs e)
        {
            LoadBooks();
        }

        private void lstBooks_SelectedIndexChanged(object? sender, EventArgs e)
        {
            if (lstBooks.SelectedItem is Book book)
            {
                txtTitle.Text = book.Title;
                txtAuthor.Text = book.Author;
                txtYear.Text = book.Year.ToString();
                cmbCategory.SelectedItem = book.Category;
            }
        }

        private void btnRefresh_Click(object? sender, EventArgs e)
        {
            LoadAll();
        }

        private void btnAdd_Click(object? sender, EventArgs e)
        {
            if (!ReadInput(out string title, out string author, out int year, out string category))
                return;

            try
            {
                DatabaseHelper.AddBook(title, author, year, category);
                ClearFields();
                LoadAll();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Klaida: " + ex.Message);
            }
        }

        private void btnUpdate_Click(object? sender, EventArgs e)
        {
            if (lstBooks.SelectedItem is not Book selected)
            {
                MessageBox.Show("Pirmiausia pasirinkite knygą sąraše.");
                return;
            }

            if (!ReadInput(out string title, out string author, out int year, out string category))
                return;

            try
            {
                DatabaseHelper.UpdateBook(selected.Id, title, author, year, category);
                ClearFields();
                LoadAll();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Klaida: " + ex.Message);
            }
        }

        private void btnDelete_Click(object? sender, EventArgs e)
        {
            if (lstBooks.SelectedItem is not Book selected)
            {
                MessageBox.Show("Pirmiausia pasirinkite knygą sąraše.");
                return;
            }

            var answer = MessageBox.Show($"Ištrinti knygą \"{selected.Title}\"?", "Patvirtinimas", MessageBoxButtons.YesNo);
            if (answer != DialogResult.Yes)
                return;

            try
            {
                DatabaseHelper.DeleteBook(selected.Id);
                ClearFields();
                LoadAll();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnReturn_Click(object? sender, EventArgs e)
        {
            if (lstLoans.SelectedItem is not LoanInfo loan)
            {
                MessageBox.Show("Pirmiausia pasirinkite grąžinamą knygą.");
                return;
            }

            try
            {
                decimal fine = LoanService.Return(loan.LoanId); if (fine > 0) MessageBox.Show($"Vėlavimo bauda: {fine:0.00} €");
                MessageBox.Show($"Knyga grąžinta: {loan.Title} (vartotojas {loan.Username})");
                LoadAll();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Klaida: " + ex.Message);
            }
        }
    }
}