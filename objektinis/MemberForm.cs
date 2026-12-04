using System.Linq;

namespace objektinis
{
    public partial class MemberForm : Form
    {
        private readonly User _user;

        public MemberForm(User user)
        {
            InitializeComponent();
            _user = user;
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

                IEnumerable<Book> books = DatabaseHelper.GetAllBooks().Where(b => b.IsAvailable);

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
                foreach (LoanInfo loan in LoanService.GetActiveLoans(_user.Id))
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

        private void btnBorrow_Click(object? sender, EventArgs e)
        {
            if (lstBooks.SelectedItem is not Book book)
            {
                MessageBox.Show("Pirmiausia pasirinkite knygą.");
                return;
            }

            try
            {
                LoanService.Borrow(_user.Id, book.Id);
                MessageBox.Show("Knyga pasiskolinta: " + book.Title);
                LoadAll();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Klaida: " + ex.Message);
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
                MessageBox.Show("Knyga grąžinta: " + loan.Title);
                LoadAll();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Klaida: " + ex.Message);
            }
        }
    }
}