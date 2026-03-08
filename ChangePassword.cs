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
    public partial class ChangePassword : Form
    {
        public ChangePassword()
        {
            InitializeComponent();
        }


        SqlConnection con = new SqlConnection(@"Data Source=(LocalDB)\v11.0;AttachDbFilename=C:\Users\User\Documents\CakaOrderingSystem.mdf;Integrated Security=True;Connect Timeout=30");


        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            // TextBox එකේ Text Bold කිරීම
            textBox1.Font = new Font(textBox1.Font, FontStyle.Bold);

            // Specific Font සමග Bold කිරීම
            textBox1.Font = new Font("Rockwell", 18, FontStyle.Bold);
        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {
            // TextBox එකේ Text Bold කිරීම
            textBox2.Font = new Font(textBox2.Font, FontStyle.Bold);

            // Specific Font සමග Bold කිරීම
            textBox2.Font = new Font("Rockwell", 18, FontStyle.Bold);
        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {
            // TextBox එකේ Text Bold කිරීම
            textBox3.Font = new Font(textBox3.Font, FontStyle.Bold);

            // Specific Font සමග Bold කිරීම
            textBox3.Font = new Font("Rockwell", 18, FontStyle.Bold);
        }

        private void button2_Click(object sender, EventArgs e)
        {
              try
            {
                string UserName = textBox1.Text.Trim();
                string Password = textBox2.Text;
                string ComfirmPassword = textBox3.Text;

                // Validation
                if (string.IsNullOrEmpty(UserName))
                {
                    MessageBox.Show("Please enter username");
                    return;
                }

                if (Password != ComfirmPassword)
                {
                    MessageBox.Show("Passwords do not match!");
                    return;
                }

                // SQL query with CORRECT column names
                string updatesql = "UPDATE Login SET Password = @Password, ComfirmPassword = @ComfirmPassword WHERE UserName = @UserName";

                using (SqlConnection con = new SqlConnection(@"Data Source=(LocalDB)\v11.0;AttachDbFilename=C:\Users\User\Documents\CakaOrderingSystem.mdf;Integrated Security=True;Connect Timeout=30"))
                using (SqlCommand cmnd = new SqlCommand(updatesql, con))
                {
                    // Use parameters to prevent SQL injection
                    cmnd.Parameters.AddWithValue("@UserName", UserName);
                    cmnd.Parameters.AddWithValue("@Password", Password);
                    cmnd.Parameters.AddWithValue("@ComfirmPassword", ComfirmPassword);

                    con.Open();
                    int rowsAffected = cmnd.ExecuteNonQuery();

                    if (rowsAffected > 0)
                    {
                        MessageBox.Show("Password Updated Successfully!");
                        textBox1.Text = "";
                        textBox2.Text = "";
                        textBox3.Text = "";
                    }
                    else
                    {
                        MessageBox.Show("Username not found!");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
             try
    {
        if (!string.IsNullOrEmpty(textBox1.Text) || !string.IsNullOrEmpty(textBox2.Text) || !string.IsNullOrEmpty(textBox3.Text))
        {
            DialogResult result = MessageBox.Show(
                "Registration not completed. Are you sure you want to cancel?", 
                "Cancel Registration", 
                MessageBoxButtons.YesNo, 
                MessageBoxIcon.Warning
            );

            if (result == DialogResult.Yes)
            {
                // Clear and close
                textBox1.Text = textBox2.Text = textBox3.Text = "";
                this.Close(); 
            }
        }
        else
        {
            this.Close(); 
        }
    }
    catch (Exception ex)
    {
        MessageBox.Show("Error: " + ex.Message);
    }
}

        private void ChangePassword_Load(object sender, EventArgs e)
        {

        }
        }
    }


        

    
