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
                foreach (LoanInfo loan in DatabaseHelper.GetActiveLoans())
                {
                    lstLoans.Items.Add(loan);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Klaida: " + ex.Message);
            }
        }

        private void cmbSort_SelectedIndexChanged(object? sender, EventArgs e)
        {
            LoadBooks();
        }

        private void btnRefresh_Click(object? sender, EventArgs e)
        {
            LoadAll();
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
                DatabaseHelper.ReturnBook(loan.LoanId, loan.BookId);
                MessageBox.Show($"Knyga grąžinta: {loan.Title} (vartotojas {loan.Username})");
                LoadAll();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Klaida: " + ex.Message);
            }
        }
        private void btnAdd_Click(object? sender, EventArgs e)
        {
            string title = txtTitle.Text.Trim();
            string author = txtAuthor.Text.Trim();

            if (title == "" || author == "")
            {
                MessageBox.Show("Užpildykite pavadinimą ir autorių.");
                return;
            }

            if (!int.TryParse(txtYear.Text, out int year) || year < 1000 || year > DateTime.Now.Year)
            {
                MessageBox.Show("Įveskite teisingus metus.");
                return;
            }

            try
            {
                DatabaseHelper.AddBook(title, author, year);
                txtTitle.Clear();
                txtAuthor.Clear();
                txtYear.Clear();
                LoadAll();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Klaida: " + ex.Message);
            }
        }
    }
}