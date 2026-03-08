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
    public partial class OrderManagment : Form
    {
        public OrderManagment()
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
                int phoneNumber = int.Parse(textBox4.Text.Trim());
                string address = textBox3.Text.Trim();
                string product = textBox5.Text.Trim();
                int quantity = int.Parse(textBox6.Text.Trim());
                decimal weight = decimal.Parse(textBox7.Text.Trim());
                decimal unitprice = decimal.Parse(textBox8.Text.Trim());
                decimal totalprice = decimal.Parse(textBox9.Text.Trim());

                string query = @"INSERT INTO [Order] (OrderId, CustomerName, PhoneNumber, Address, Product, Quantity, Weight, UnitPrice,TotalPrice) 
                 VALUES (@OrderId, @CustomerName, @PhoneNumber, @Address, @Product, @Quantity, @Weight, @UnitPrice,@TotalPrice)";

                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@OrderId", orderId);
                    cmd.Parameters.AddWithValue("@CustomerName", customerName);
                    cmd.Parameters.AddWithValue("@PhoneNumber", phoneNumber);
                    cmd.Parameters.AddWithValue("@Address", address);
                    cmd.Parameters.AddWithValue("@Product", product);
                    cmd.Parameters.AddWithValue("@Quantity", quantity);
                    cmd.Parameters.AddWithValue("@Weight", weight);
                    cmd.Parameters.AddWithValue("@UnitPrice", unitprice);
                    cmd.Parameters.AddWithValue("@TotalPrice", totalprice);

                    con.Open();
                    cmd.ExecuteNonQuery();
                    con.Close();

                    MessageBox.Show("Order Added Successfully!");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
            finally
            {
                // Error එක වුනත් නැතත් සැමවිටම clear කරන්න
                ClearForm();
            }
        }

// Clear Form Method
private void ClearForm()
{
    textBox1.Text = "";
    textBox2.Text = "";
    textBox3.Text = "";
    textBox4.Text = "";
    textBox5.Text = "";
    textBox6.Text = "";
    textBox7.Text = "";
    textBox8.Text = "";
    textBox9.Text = "";
    
    // Focus එක පළමු textbox එකට දෙන්න
    textBox1.Focus();
}

private void button2_Click(object sender, EventArgs e)
{
     //Search Query
            try
            {
                string orderId = textBox1.Text.Trim();
                string query = "SELECT * FROM [Order] WHERE OrderId=@OrderId";

                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@OrderId", orderId);

                    con.Open();
                    SqlDataReader reader = cmd.ExecuteReader();

                    if (reader.Read())
                    {
                        textBox2.Text = reader["CustomerName"].ToString();
                        textBox3.Text = reader["PhoneNumber"].ToString();
                        textBox4.Text = reader["Address"].ToString();
                        textBox5.Text = reader["Product"].ToString();
                        textBox6.Text = reader["Quantity"].ToString();
                        textBox7.Text = reader["Weight"].ToString();
                        textBox8.Text = reader["UnitPrice"].ToString();
                        textBox9.Text = reader["TotalPrice"].ToString();
                    }
                    else
                    {
                        MessageBox.Show("No order found with this ID!");
                    }

                    reader.Close();
                    con.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

private void button3_Click(object sender, EventArgs e)
{
     try
            {
                string orderId = textBox1.Text.Trim();
                string customerName = textBox2.Text.Trim();
                int phoneNumber = int.Parse(textBox3.Text.Trim());
                string address = textBox4.Text.Trim();
                string product = textBox5.Text.Trim();
                int quantity = int.Parse(textBox6.Text.Trim());
                decimal weight = decimal.Parse(textBox7.Text.Trim());
                decimal unitprice = decimal.Parse(textBox8.Text.Trim());
                decimal totalprice = decimal.Parse(textBox9.Text.Trim());

                string query = @"UPDATE [Order] 
                     SET CustomerName=@CustomerName, PhoneNumber=@PhoneNumber, Address=@Address, 
                         Product=@Product, Quantity=@Quantity, Weight=@Weight, UnitPrice=@UnitPrice,TotalPrice=@TotalPrice 
                     WHERE OrderId=@OrderId";

                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@OrderId", orderId);
                    cmd.Parameters.AddWithValue("@CustomerName", customerName);
                    cmd.Parameters.AddWithValue("@PhoneNumber", phoneNumber);
                    cmd.Parameters.AddWithValue("@Address", address);
                    cmd.Parameters.AddWithValue("@Product", product);
                    cmd.Parameters.AddWithValue("@Quantity", quantity);
                    cmd.Parameters.AddWithValue("@Weight", weight);
                    cmd.Parameters.AddWithValue("@UnitPrice", unitprice);
                    cmd.Parameters.AddWithValue("@TotalPrice", totalprice);


                    con.Open();
                    int rows = cmd.ExecuteNonQuery();
                    con.Close();

                    if (rows > 0)
                        MessageBox.Show("Order Updated Successfully!");
                    else
                        MessageBox.Show("Order ID not found!");

                    textBox1.Text = "";
                    textBox2.Text = "";
                    textBox3.Text = "";
                    textBox4.Text = "";
                    textBox5.Text = "";
                    textBox6.Text = "";
                    textBox7.Text = "";
                    textBox8.Text = "";
                    textBox9.Text = "";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

private void button4_Click(object sender, EventArgs e)
{
    //Delete Query
            try
            {
                string orderId = textBox1.Text.Trim();

                if (string.IsNullOrEmpty(orderId))
                {
                    MessageBox.Show("Enter Order ID to delete.");
                    return;
                }

                string query = "DELETE FROM [Order] WHERE OrderId=@OrderId";

                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@OrderId", orderId);

                    con.Open();
                    int rows = cmd.ExecuteNonQuery();
                    con.Close();

                    if (rows > 0)
                        MessageBox.Show("Order Deleted Successfully!");
                    else
                        MessageBox.Show("Order ID not found!");

                    textBox1.Text = "";
                    textBox2.Text = "";
                    textBox3.Text = "";
                    textBox4.Text = "";
                    textBox5.Text = "";
                    textBox6.Text = "";
                    textBox7.Text = "";
                    textBox8.Text = "";
                    textBox9.Text = "";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

private void button5_Click(object sender, EventArgs e)
{
     try
            {
                string query = "SELECT * FROM [Order] ORDER BY OrderId";

                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    dataGridView1.DataSource = dt;

                    // Optional: Customize column headers and widths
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
                    dataGridView1.Columns["Quantity"].Width = 60;

                    dataGridView1.Columns["Weight"].HeaderText = "Weight";
                    dataGridView1.Columns["Weight"].Width = 80;

                    dataGridView1.Columns["UnitPrice"].HeaderText = "Unit Price";
                    dataGridView1.Columns["UnitPrice"].Width = 80;

                    dataGridView1.Columns["TotalPrice"].HeaderText = "Total Price";
                    dataGridView1.Columns["TotalPrice"].Width = 80;
                    // Format currency for Price column
                    dataGridView1.Columns["UnitPrice"].DefaultCellStyle.Format = "C2";
                    dataGridView1.Columns["TotalPrice"].DefaultCellStyle.Format = "C2";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

private void button6_Click(object sender, EventArgs e)
{
    // ---- OPEN CHANGE PASSWORD FORM ----
    StaffHome staffhomeForm = new StaffHome();
    staffhomeForm.Show();
    this.Hide();// non-modal
}

private void OrderManagment_Load(object sender, EventArgs e)
{

}

}

}



    


