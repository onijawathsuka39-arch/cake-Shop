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
    public partial class Login : Form
    {
        public Login()
        {
            InitializeComponent();
        }


        SqlConnection con = new SqlConnection(@"Data Source=(LocalDB)\v11.0;AttachDbFilename=C:\Users\Onija Wathsuka\Documents\Visual Studio 2012\Projects\CakeShop\CakeShop\CakeShop.mdf;Integrated Security=True");


        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                string search = textBox1.Text;
                string query_select = "select * from Login where UserName,Password = '" + search + "'";

                SqlCommand cnn = new SqlCommand(query_select, con);
                con.Open();
                SqlDataReader r = cnn.ExecuteReader();

                if (r.Read())
                {
                    string X = r[0].ToString();
                    string Y = r[2].ToString();

                    string UserName = textBox1.Text;
                    string Password = textBox2.Text;

                    if (UserName == "Admin")
                    {
                        MessageBox.Show("Login Success");
                        textBox1.Text = "";
                        textBox2.Text = "";

                        Admin admin = new Admin();
                        this.Hide();
                        admin.Show();
                    }
                    else if (UserName == "Staff")
                    {
                        MessageBox.Show("Login Success");
                        textBox1.Text = "";
                        textBox2.Text = "";

                       StaffHome staffhome = new StaffHome();
                        this.Hide();
                        staffhome.Show();
                    }
                    else
                    {
                        MessageBox.Show("Login Success");
                        textBox1.Text = "";
                        textBox2.Text = "";

                        Home customer = new Home();
                        this.Hide();
                        customer.Show();
                    }
                }
                else
                {
                    MessageBox.Show("Login not Success");
                    textBox1.Text = "";
                    textBox2.Text = "";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("error while searching" + ex);
            }
            finally
            {
                con.Close();
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {

            // ---- OPEN CHANGE PASSWORD FORM ----
            CreateAccount createaccountForm = new CreateAccount();
            createaccountForm.Show();   // non-modal
        }

        private void button3_Click(object sender, EventArgs e)
        {
            // ---- OPEN CHANGE PASSWORD FORM ----
            ChangePassword changepasswordForm = new ChangePassword();
            changepasswordForm.Show();   // non-modal
        }

        private void Login_Load(object sender, EventArgs e)
        {

        }

        }
    }

