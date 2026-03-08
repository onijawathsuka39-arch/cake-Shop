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
    public partial class StaffHome : Form
    {
        public StaffHome()
        {
            InitializeComponent();
        }


                SqlConnection con = new SqlConnection(@"Data Source=(LocalDB)\v11.0;AttachDbFilename=C:\Users\User\Documents\CakaOrderingSystem.mdf;Integrated Security=True;Connect Timeout=30");


        private void button5_Click(object sender, EventArgs e)
        {

        }

        private void button9_Click(object sender, EventArgs e)
        {
            // Create an instance of the new form
            OrderManagment newForm = new OrderManagment();

            // Display the new form
            newForm.Show();
            this.Hide();
        }

        private void button8_Click(object sender, EventArgs e)
        {
             // Create an instance of the new form
            OrderPlaceManagment newForm = new OrderPlaceManagment();

            // Display the new form
            newForm.Show();
            this.Hide();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                string query =
                    "SELECT OrderID, CustomerName, Phone, CakeName, Weight, Quantity, OrderDate FROM Orders";

                SqlDataAdapter da = new SqlDataAdapter(query, con);
                DataTable dt = new DataTable();

                da.Fill(dt);

                dgvOrders.DataSource = dt; // Display data
            }
            catch (SqlException sqlEx)
            {
                MessageBox.Show("Database Error: " + sqlEx.Message);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading orders: " + ex.Message);
            }
        }

        private void StaffHome_Load(object sender, EventArgs e)
        {

        }
    }
}
        
    

