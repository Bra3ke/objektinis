namespace objektinis
{
    public partial class MemberForm : Form
    {
        private readonly User _user;

        public MemberForm(User user)
        {
            InitializeComponent();
            _user = user;
            LoadBooks();
        }

        private void LoadBooks()
        {
            try
            {
                lstBooks.Items.Clear();
                foreach (Book book in DatabaseHelper.GetAllBooks())
                {
                    if (book.IsAvailable)
                        lstBooks.Items.Add(book);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Klaida: " + ex.Message);
            }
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
                DatabaseHelper.BorrowBook(_user.Id, book.Id);
                MessageBox.Show("Knyga pasiskolinta: " + book.Title);
                LoadBooks();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Klaida: " + ex.Message);
            }
        }
    }
}