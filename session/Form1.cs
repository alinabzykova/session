using session.Services;
using session.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;


namespace session
{
    public partial class Form1 : Form
    {
        private IBookService bookService;

        public Form1()
        {
            InitializeComponent();

            dataGridViewBooks.AutoGenerateColumns = true;
            bookService = new BookService();
            LoadBooks();
        }

        private void LoadBooks()
        {
            dataGridViewBooks.DataSource = null;
            dataGridViewBooks.DataSource = bookService.GetAll();
        }

        private void ClearInputs()
        {
            txtTitle.Clear();
            txtAuthor.Clear();
            txtYear.Clear();
            txtGenre.Clear();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtYear.Text, out int year))
            {
                MessageBox.Show("Год должен быть числом");
                return;
            }

            var book = new Book
            {
                Title = txtTitle.Text,
                Author = txtAuthor.Text,
                Year = year,
                Genre = txtGenre.Text
            };

            bookService.Add(book);
            LoadBooks();
            ClearInputs();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dataGridViewBooks.SelectedRows.Count == 0)
                return;

            var book = (Book)dataGridViewBooks.SelectedRows[0].DataBoundItem;
            bookService.Delete(book.Id);
            LoadBooks();
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadBooks();
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (dataGridViewBooks.SelectedRows.Count == 0)
                return;

            if (!int.TryParse(txtYear.Text, out int year))
            {
                MessageBox.Show("Год должен быть числом");
                return;
            }

            var book = (Book)dataGridViewBooks.SelectedRows[0].DataBoundItem;

            book.Title = txtTitle.Text;
            book.Author = txtAuthor.Text;
            book.Year = year;
            book.Genre = txtGenre.Text;

            bookService.Update(book);
            LoadBooks();
            ClearInputs();
        }

        private void btnSort_Click(object sender, EventArgs e)
        {
            dataGridViewBooks.DataSource = bookService.SortByYear();
        }

        private void dataGridViewBooks_SelectionChanged(object sender, EventArgs e)
        {
            if (dataGridViewBooks.SelectedRows.Count == 0)
                return;

            var book = (Book)dataGridViewBooks.SelectedRows[0].DataBoundItem;

            txtTitle.Text = book.Title;
            txtAuthor.Text = book.Author;
            txtYear.Text = book.Year.ToString();
            txtGenre.Text = book.Genre;
        }
    }
}
