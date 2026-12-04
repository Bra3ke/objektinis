namespace objektinis
{
    public partial class ManagerForm : Form
    {
        public ManagerForm()
        {
            InitializeComponent();
            LoadBooks();
        }

        private void LoadBooks()
        {
            try
            {
                lstBooks.Items.Clear();
                foreach (Book book in DatabaseHelper.GetAllBooks())
                {
                    lstBooks.Items.Add(book);
                }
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
                LoadBooks();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Klaida: " + ex.Message);
            }
        }
    }
}