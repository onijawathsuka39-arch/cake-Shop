using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CakeShop
{
    public partial class OrderPlaceManagment : Form
    {
        public OrderPlaceManagment()
        {
            InitializeComponent();
        }


        SqlConnection con = new SqlConnection(@"Data Source=(LocalDB)\v11.0;AttachDbFilename=C:\Users\User\Documents\CakaOrderingSystem.mdf;Integrated Security=True;Connect Timeout=30");


        private void button1_Click(object sender, EventArgs e)
        {
            try
    {
        string orderId = textBox1.Text.Trim();
        string customerName = textBox2.Text.Trim();
        string phoneNumber = textBox3.Text.Trim();
        string address = textBox4.Text.Trim();
        string product = textBox5.Text.Trim();
        int quantity = int.Parse(textBox6.Text.Trim());
        decimal weight = decimal.Parse(textBox7.Text.Trim());
        decimal unitPrice = decimal.Parse(textBox8.Text.Trim());
        
        // Auto Calculate Total Price
        decimal totalPrice = quantity * unitPrice;
        textBox9.Text = totalPrice.ToString("F2");

        string query = @"INSERT INTO [OrderPlace] 
                        (OrderId, CustomerName, PhoneNumber, Address, Product, Quantity, Weight, UnitPrice, TotalPrice, OrderDate, Status) 
                        VALUES 
                        (@OrderId, @CustomerName, @PhoneNumber, @Address, @Product, @Quantity, @Weight, @UnitPrice, @TotalPrice, GETDATE(), 'Pending')";

        using (SqlCommand cmd = new SqlCommand(query, con))
        {
            cmd.Parameters.AddWithValue("@OrderId", orderId);
            cmd.Parameters.AddWithValue("@CustomerName", customerName);
            cmd.Parameters.AddWithValue("@PhoneNumber", phoneNumber);
            cmd.Parameters.AddWithValue("@Address", address);
            cmd.Parameters.AddWithValue("@Product", product);
            cmd.Parameters.AddWithValue("@Quantity", quantity);
            cmd.Parameters.AddWithValue("@Weight", weight);
            cmd.Parameters.AddWithValue("@UnitPrice", unitPrice);
            cmd.Parameters.AddWithValue("@TotalPrice", totalPrice);

            con.Open();
            int result = cmd.ExecuteNonQuery();
            con.Close();

            if (result > 0)
            {
                MessageBox.Show("Order Added Successfully!", "Success", 
                              MessageBoxButtons.OK, MessageBoxIcon.Information);
                
                // Clear form - මෙතන ClearForm() method එක call කරන්න
                ClearForm();
            }
        }
    }
    catch (SqlException sqlEx)
    {
        MessageBox.Show("Database Error: " + sqlEx.Message, "Error", 
                      MessageBoxButtons.OK, MessageBoxIcon.Error);
    }
    catch (FormatException)
    {
        MessageBox.Show("Please check number fields (Quantity, Weight, Unit Price)!", "Error", 
                      MessageBoxButtons.OK, MessageBoxIcon.Error);
    }
    catch (Exception ex)
    {
        MessageBox.Show("Error: " + ex.Message, "Error", 
                      MessageBoxButtons.OK, MessageBoxIcon.Error);
    }
    finally
    {
        // Connection close බලාපොරොත්තු වුනත් නැතිනම් අවශ්‍යයි
        if (con.State == ConnectionState.Open)
            con.Close();
    }
}

// Clear Form Method එක
private void ClearForm()
{
    try
    {
        // TextBox සියල්ල clear කිරීම
        textBox1.Clear();
        textBox2.Clear();
        textBox3.Clear();
        textBox4.Clear();
        textBox5.Clear();
        textBox6.Clear();
        textBox7.Clear();
        textBox8.Clear();
        textBox9.Clear();
        
        // ComboBox තිබ්බොත්
        // comboBox1.SelectedIndex = -1;
        
        // DateTimePicker තිබ්බොත්
        // dateTimePicker1.Value = DateTime.Now;
        
        // Focus එක ආරම්භක TextBox එකට දෙන්න
        textBox1.Focus();
    }
    catch (Exception ex)
    {
        MessageBox.Show("Error clearing form: " + ex.Message, "Error", 
                      MessageBoxButtons.OK, MessageBoxIcon.Warning);
    }
}

private void button2_Click(object sender, EventArgs e)
{
try
            {
                string orderId = textBox1.Text.Trim();

                if (string.IsNullOrEmpty(orderId))
                {
                    MessageBox.Show("Please enter Order ID to search!", "Input Required", 
                                  MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                string query = "SELECT * FROM [OrderPlace] WHERE OrderId = @OrderId";

                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@OrderId", orderId);

                    con.Open();
                    SqlDataReader reader = cmd.ExecuteReader();

                    if (reader.Read())
                    {
                        // Fill textboxes with data from database
                        textBox2.Text = reader["CustomerName"].ToString();
                        textBox3.Text = reader["PhoneNumber"].ToString();
                        textBox4.Text = reader["Address"].ToString();
                        textBox5.Text = reader["Product"].ToString();
                        textBox6.Text = reader["Quantity"].ToString();
                        textBox7.Text = reader["Weight"].ToString();
                        textBox8.Text = reader["UnitPrice"].ToString();
                        textBox9.Text = reader["TotalPrice"].ToString();
                        
                        MessageBox.Show("Order found successfully!", "Success", 
                                      MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    else
                    {
                        MessageBox.Show("No order found with ID: " + orderId, "Not Found", 
                                      MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        
                    }

                    reader.Close();
                    con.Close();
                }
            }
            catch (SqlException sqlEx)
            {
                MessageBox.Show("Database Error: " + sqlEx.Message, "Error", 
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Error", 
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

private void button3_Click(object sender, EventArgs e)
{
     try
            {
                string orderId = textBox1.Text.Trim();
                string customerName = textBox2.Text.Trim();
                string phoneNumber = textBox3.Text.Trim();
                string address = textBox4.Text.Trim();
                string product = textBox5.Text.Trim();
                int quantity = int.Parse(textBox6.Text.Trim());
                decimal weight = decimal.Parse(textBox7.Text.Trim());
                decimal unitPrice = decimal.Parse(textBox8.Text.Trim());
                decimal totalPrice = decimal.Parse(textBox9.Text.Trim());

                string query = @"UPDATE [OrderPlace] 
                                 SET CustomerName = @CustomerName, 
                                     PhoneNumber = @PhoneNumber, 
                                     Address = @Address, 
                                     Product = @Product, 
                                     Quantity = @Quantity, 
                                     Weight = @Weight, 
                                     UnitPrice = @UnitPrice, 
                                     TotalPrice = @TotalPrice 
                                 WHERE OrderId = @OrderId";

                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@OrderId", orderId);
                    cmd.Parameters.AddWithValue("@CustomerName", customerName);
                    cmd.Parameters.AddWithValue("@PhoneNumber", phoneNumber);
                    cmd.Parameters.AddWithValue("@Address", address);
                    cmd.Parameters.AddWithValue("@Product", product);
                    cmd.Parameters.AddWithValue("@Quantity", quantity);
                    cmd.Parameters.AddWithValue("@Weight", weight);
                    cmd.Parameters.AddWithValue("@UnitPrice", unitPrice);
                    cmd.Parameters.AddWithValue("@TotalPrice", totalPrice);

                    con.Open();
                    int rows = cmd.ExecuteNonQuery();
                    con.Close();

                    if (rows > 0)
                    {
                        MessageBox.Show("Order Updated Successfully!", "Success", 
                                      MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    else
                    {
                        MessageBox.Show("Order ID not found!", "Error", 
                                      MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            catch (SqlException sqlEx)
            {
                MessageBox.Show("Database Error: " + sqlEx.Message, "Error", 
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (FormatException)
            {
                MessageBox.Show("Please check number fields (Quantity, Weight, Unit Price, Total Price)!", "Error", 
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Error", 
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

private void button4_Click(object sender, EventArgs e)
{
    try
            {
                string orderId = textBox1.Text.Trim();

                if (string.IsNullOrEmpty(orderId))
                {
                    MessageBox.Show("Please enter Order ID to delete!", "Input Required",
                                  MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                string query = "DELETE FROM [OrderPlace] WHERE OrderId = @OrderId";

                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@OrderId", orderId);

                    con.Open();
                    int rows = cmd.ExecuteNonQuery();
                    con.Close();

                    if (rows > 0)
                    {
                        MessageBox.Show("Order Deleted Successfully!", "Success",
                                      MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    else
                    {
                        MessageBox.Show("Order ID not found!", "Error",
                                      MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            catch (SqlException sqlEx)
            {
                MessageBox.Show("Database Error: " + sqlEx.Message, "Error",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Error",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

private void button5_Click(object sender, EventArgs e)
{
    try
            {
                string query = "SELECT * FROM [OrderPlace] ORDER BY OrderDate DESC";

                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    dataGridView1.DataSource = dt;

                    // Customize column headers and widths
                    if (dataGridView1.Columns.Count > 0)
                    {
                        dataGridView1.Columns["OrderId"].HeaderText = "Order ID";
                        dataGridView1.Columns["OrderId"].Width = 80;

                        dataGridView1.Columns["CustomerName"].HeaderText = "Customer Name";
                        dataGridView1.Columns["CustomerName"].Width = 120;

                        dataGridView1.Columns["PhoneNumber"].HeaderText = "Phone Number";
                        dataGridView1.Columns["PhoneNumber"].Width = 100;

                        dataGridView1.Columns["Address"].HeaderText = "Address";
                        dataGridView1.Columns["Address"].Width = 150;

                        dataGridView1.Columns["Product"].HeaderText = "Product";
                        dataGridView1.Columns["Product"].Width = 120;

                        dataGridView1.Columns["Quantity"].HeaderText = "Qty";
                        dataGridView1.Columns["Quantity"].Width = 50;

                        dataGridView1.Columns["Weight"].HeaderText = "Weight";
                        dataGridView1.Columns["Weight"].Width = 70;

                        dataGridView1.Columns["UnitPrice"].HeaderText = "Unit Price";
                        dataGridView1.Columns["UnitPrice"].Width = 80;
                        dataGridView1.Columns["UnitPrice"].DefaultCellStyle.Format = "N2";

                        dataGridView1.Columns["TotalPrice"].HeaderText = "Total Price";
                        dataGridView1.Columns["TotalPrice"].Width = 90;
                        dataGridView1.Columns["TotalPrice"].DefaultCellStyle.Format = "N2";

                        dataGridView1.Columns["OrderDate"].HeaderText = "Order Date";
                        dataGridView1.Columns["OrderDate"].Width = 120;
                        dataGridView1.Columns["OrderDate"].DefaultCellStyle.Format = "yyyy-MM-dd HH:mm";

                        dataGridView1.Columns["Status"].HeaderText = "Status";
                        dataGridView1.Columns["Status"].Width = 80;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Error",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

private void button6_Click(object sender, EventArgs e)
{
      try
            {
                string orderId = textBox1.Text.Trim();

                if (string.IsNullOrEmpty(orderId))
                {
                    MessageBox.Show("Please enter Order ID to cancel!", "Input Required",
                                  MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                string query = "UPDATE [OrderPlace] SET Status = 'Cancelled' WHERE OrderId = @OrderId";

                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@OrderId", orderId);

                    con.Open();
                    int rows = cmd.ExecuteNonQuery();
                    con.Close();

                    if (rows > 0)
                    {
                        MessageBox.Show("Order Cancelled Successfully!", "Success",
                                      MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    else
                    {
                        MessageBox.Show("Order ID not found!", "Error",
                                      MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            catch (SqlException sqlEx)
            {
                MessageBox.Show("Database Error: " + sqlEx.Message, "Error",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Error",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

private void button7_Click(object sender, EventArgs e)
{
    try
            {
                string orderId = textBox1.Text.Trim();

                if (string.IsNullOrEmpty(orderId))
                {
                    MessageBox.Show("Please enter Order ID to cancel!", "Input Required",
                                  MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                string query = "UPDATE [OrderPlace] SET Status = 'Completed' WHERE OrderId = @OrderId";

                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@OrderId", orderId);

                    con.Open();
                    int rows = cmd.ExecuteNonQuery();
                    con.Close();

                    if (rows > 0)
                    {
                        MessageBox.Show("Order Completed Successfully!", "Success",
                                      MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    else
                    {
                        MessageBox.Show("Order ID not found!", "Error",
                                      MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            catch (SqlException sqlEx)
            {
                MessageBox.Show("Database Error: " + sqlEx.Message, "Error",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Error",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

private void button9_Click(object sender, EventArgs e)
{
    // ---- OPEN CHANGE PASSWORD FORM ----
    StaffHome staffhomeForm = new StaffHome();
    staffhomeForm.Show();
    this.Hide();// non-modal
}

private void OrderPlaceManagment_Load(object sender, EventArgs e)
{

}
}

}







        
    

