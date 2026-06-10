using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace LibraryApp
{
    public partial class Form1 : Form
    {
        string connectionString = "server=localhost;database=librarydb;uid=root;pwd=root123;";
        public Form1()
        {
            InitializeComponent();
            LoadBooks();
        }

        private void btnBooks_Click(object sender, EventArgs e)
        {
            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                conn.Open();

                string sql = "SELECT * FROM books";

                MySqlDataAdapter adapter = new MySqlDataAdapter(sql, conn);

                DataTable table = new DataTable();

                adapter.Fill(table);

                dataGridView1.DataSource = table;


            }
        }

        private void btnAuthors_Click(object sender, EventArgs e)
        {
            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                conn.Open();

                string sql = "SELECT * FROM authors";

                MySqlDataAdapter adapter = new MySqlDataAdapter(sql, conn);

                DataTable table = new DataTable();

                adapter.Fill(table);

                dataGridView1.DataSource = table;
            }
        }

        private void btnGenres_Click(object sender, EventArgs e)
        {
            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                conn.Open();

                string sql = "SELECT * FROM genres";

                MySqlDataAdapter adapter = new MySqlDataAdapter(sql, conn);

                DataTable table = new DataTable();

                adapter.Fill(table);

                dataGridView1.DataSource = table;
            }
        }

        private void btnReaders_Click(object sender, EventArgs e)
        {
            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                conn.Open();

                string sql = "SELECT * FROM readers";

                MySqlDataAdapter adapter = new MySqlDataAdapter(sql, conn);

                DataTable table = new DataTable();

                adapter.Fill(table);

                dataGridView1.DataSource = table;
            }
        }

        private void btnQuery1_Click(object sender, EventArgs e)
        {
            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                conn.Open();

                string sql = @"SELECT books.title AS 'Книга',
                              authors.fullname AS 'Автор'
                       FROM books
                       JOIN authors
                       ON books.author_id = authors.id";

                MySqlDataAdapter adapter = new MySqlDataAdapter(sql, conn);

                DataTable table = new DataTable();

                adapter.Fill(table);

                dataGridView1.DataSource = table;
            }
        }

        private void btnQuery2_Click(object sender, EventArgs e)
        {
            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                conn.Open();

                string sql =
                    "SELECT title, year_publish FROM books WHERE year_publish > 1900";

                MySqlDataAdapter adapter = new MySqlDataAdapter(sql, conn);

                DataTable table = new DataTable();

                adapter.Fill(table);

                dataGridView1.DataSource = table;
            }
        }

        private void btnQuery3_Click(object sender, EventArgs e)
        {
            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                conn.Open();

                string sql = @"
            SELECT genres.name AS 'Жанр',
                   COUNT(*) AS 'Кількість книг'
            FROM books
            JOIN genres ON books.genre_id = genres.id
            GROUP BY genres.name";

                MySqlDataAdapter adapter = new MySqlDataAdapter(sql, conn);

                DataTable table = new DataTable();

                adapter.Fill(table);

                dataGridView1.DataSource = table;
            }
        }

        private void btnQuery4_Click(object sender, EventArgs e)
        {
            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                conn.Open();

                string sql = @"
            SELECT books.id,
                   books.title,
                   authors.fullname,
                   genres.name,
                   books.year_publish
            FROM books
            JOIN authors ON books.author_id = authors.id
            JOIN genres ON books.genre_id = genres.id";

                MySqlDataAdapter adapter = new MySqlDataAdapter(sql, conn);

                DataTable table = new DataTable();

                adapter.Fill(table);

                dataGridView1.DataSource = table;
            }
        }

        

        private void btnDelete_Click(object sender, EventArgs e)
        {
            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                conn.Open();

                string sql = "DELETE FROM books WHERE id=@id";

                MySqlCommand cmd = new MySqlCommand(sql, conn);

                cmd.Parameters.AddWithValue("@id", txtDeleteId.Text);

                int rows = cmd.ExecuteNonQuery();

                if (rows > 0)
                    MessageBox.Show("Книгу видалено");
                else
                    MessageBox.Show("Книгу не знайдено");
            }
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                conn.Open();

                string sql = @"SELECT *
                       FROM books
                       WHERE title LIKE @title";

                MySqlDataAdapter adapter =
                    new MySqlDataAdapter(sql, conn);

                adapter.SelectCommand.Parameters.AddWithValue(
                    "@title",
                    "%" + txtSearch.Text + "%");

                DataTable table = new DataTable();

                adapter.Fill(table);

                dataGridView1.DataSource = table;
            }
        }

        private void LoadBooks()
        {
            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                conn.Open();

                MySqlDataAdapter adapter =
                    new MySqlDataAdapter("SELECT * FROM books", conn);

                DataTable table = new DataTable();

                adapter.Fill(table);

                dataGridView1.DataSource = table;
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                conn.Open();

                int authorId;
                int genreId;


                string sqlAuthor =
                    "SELECT id FROM authors WHERE fullname=@name";

                MySqlCommand cmdAuthor =
                    new MySqlCommand(sqlAuthor, conn);

                cmdAuthor.Parameters.AddWithValue("@name", txtAuthor.Text);

                object result = cmdAuthor.ExecuteScalar();

                if (result == null)
                {
                    MySqlCommand insertAuthor =
                        new MySqlCommand(
                            "INSERT INTO authors(fullname) VALUES(@name)",
                            conn);

                    insertAuthor.Parameters.AddWithValue(
                        "@name",
                        txtAuthor.Text);

                    insertAuthor.ExecuteNonQuery();

                    authorId = (int)insertAuthor.LastInsertedId;
                }
                else
                {
                    authorId = Convert.ToInt32(result);
                }

                
                string sqlGenre =
                    "SELECT id FROM genres WHERE name=@name";

                MySqlCommand cmdGenre =
                    new MySqlCommand(sqlGenre, conn);

                cmdGenre.Parameters.AddWithValue("@name", txtGenre.Text);

                result = cmdGenre.ExecuteScalar();

                if (result == null)
                {
                    MySqlCommand insertGenre =
                        new MySqlCommand(
                            "INSERT INTO genres(name) VALUES(@name)",
                            conn);

                    insertGenre.Parameters.AddWithValue(
                        "@name",
                        txtGenre.Text);

                    insertGenre.ExecuteNonQuery();

                    genreId = (int)insertGenre.LastInsertedId;
                }
                else
                {
                    genreId = Convert.ToInt32(result);
                }

                
                string sqlBook = @"
            INSERT INTO books
            (title, author_id, genre_id, year_publish)
            VALUES
            (@title,@author,@genre,@year)";

                MySqlCommand cmdBook =
                    new MySqlCommand(sqlBook, conn);

                cmdBook.Parameters.AddWithValue("@title", txtTitle.Text);
                cmdBook.Parameters.AddWithValue("@author", authorId);
                cmdBook.Parameters.AddWithValue("@genre", genreId);
                cmdBook.Parameters.AddWithValue("@year", txtYear.Text);

                cmdBook.ExecuteNonQuery();

                LoadBooks();

                MessageBox.Show("Книгу додано");
            }
        }


        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

     
        

       private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void label5_Click(object sender, EventArgs e)
        {

        }
    }


}
