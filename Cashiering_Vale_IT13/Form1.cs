using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace Cashiering_Vale_IT13
{
    public partial class Form1 : Form
    {
        string connectionString = ConfigurationManager.ConnectionStrings["CashieringDB"].ConnectionString;

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            LoadItems();
        }

        private void LoadItems()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    SqlDataAdapter da = new SqlDataAdapter("SELECT * FROM Items", conn);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    dgvItems.DataSource = dt;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading items: " + ex.Message);
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    string query = "INSERT INTO Items (ItemName, Description, Quantity, Price) VALUES (@name, @desc, @qty, @price)";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@name", txtName.Text);
                    cmd.Parameters.AddWithValue("@desc", txtDescription.Text);
                    cmd.Parameters.AddWithValue("@qty", int.Parse(txtQuantity.Text));
                    cmd.Parameters.AddWithValue("@price", decimal.Parse(txtPrice.Text));
                    conn.Open();
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Item added successfully!");
                    LoadItems();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error adding item: " + ex.Message);
            }
        }

        private void btnView_Click(object sender, EventArgs e)
        {
            LoadItems();
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            try
            {
                if (!int.TryParse(txtID.Text, out int itemId))
                {
                    MessageBox.Show("Please enter a valid numeric Item ID.");
                    return;
                }

                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    string query = "UPDATE Items SET ItemName=@name, Description=@desc, Quantity=@qty, Price=@price WHERE ItemID=@id";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@id", itemId);
                    cmd.Parameters.AddWithValue("@name", txtName.Text);
                    cmd.Parameters.AddWithValue("@desc", txtDescription.Text);
                    cmd.Parameters.AddWithValue("@qty", int.Parse(txtQuantity.Text));
                    cmd.Parameters.AddWithValue("@price", decimal.Parse(txtPrice.Text));
                    conn.Open();
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Item updated successfully!");
                    LoadItems();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error updating item: " + ex.Message);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            try
            {
                if (!int.TryParse(txtID.Text, out int itemId))
                {
                    MessageBox.Show("Please enter a valid numeric Item ID.");
                    return;
                }

                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    string query = "DELETE FROM Items WHERE ItemID=@id";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@id", itemId);
                    conn.Open();
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Item deleted successfully!");
                    LoadItems();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error deleting item: " + ex.Message);
            }
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            try
            {
                if (!int.TryParse(txtID.Text, out int itemId))
                {
                    MessageBox.Show("Please enter a valid numeric Item ID.");
                    return;
                }

                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    string query = "SELECT * FROM Items WHERE ItemID=@id";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@id", itemId);
                    conn.Open();
                    SqlDataReader reader = cmd.ExecuteReader();
                    if (reader.Read())
                    {
                        txtName.Text = reader["ItemName"].ToString();
                        txtDescription.Text = reader["Description"].ToString();
                        txtQuantity.Text = reader["Quantity"].ToString();
                        txtPrice.Text = reader["Price"].ToString();
                    }
                    else
                    {
                        MessageBox.Show("Item not found.");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error searching item: " + ex.Message);
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            txtID.Clear();
            txtName.Clear();
            txtDescription.Clear();
            txtQuantity.Clear();
            txtPrice.Clear();
        }
    }
}