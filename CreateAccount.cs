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
    public partial class CreateAccount : Form
    {
        public CreateAccount()
        {
            InitializeComponent();
        }


        SqlConnection con = new SqlConnection(@"Data Source=(LocalDB)\v11.0;AttachDbFilename=C:\Users\User\Documents\CakaOrderingSystem.mdf;Integrated Security=True;Connect Timeout=30");


        private void button1_Click(object sender, EventArgs e)
        {
            try
                {
                    string username = textBox1.Text.Trim();
                    string password = textBox2.Text;
                    string confirmPassword = textBox3.Text;

                    // Validation Check
                    if (string.IsNullOrEmpty(username))
                    {
                        MessageBox.Show("Please enter username", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        textBox1.Focus();
                        return;
                    }

                    if (string.IsNullOrEmpty(password))
                    {
                        MessageBox.Show("Please enter password", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        textBox2.Focus();
                        return;
                    }

                    if (password.Length < 4)
                    {
                        MessageBox.Show("Password must be at least 4 characters", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        textBox2.Focus();
                        return;
                    }

                    if (password != confirmPassword)
                    {
                        MessageBox.Show("Passwords do not match!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        textBox2.Text = "";
                        textBox3.Text = "";
                        textBox2.Focus();
                        return;
                    }

                    // Database Connection
                    string connectionString = @"Data Source=(LocalDB)\v11.0;AttachDbFilename=C:\Users\User\Documents\CakaOrderingSystem.mdf;Integrated Security=True;Connect Timeout=30";

                    using (SqlConnection con = new SqlConnection(connectionString))
                    {
                        con.Open();

                        // Check if username already exists
                        string checkUser = "SELECT COUNT(*) FROM Login WHERE UserName = @UserName";
                        SqlCommand checkCmd = new SqlCommand(checkUser, con);
                        checkCmd.Parameters.AddWithValue("@UserName", username);

                        int userCount = (int)checkCmd.ExecuteScalar();

                        if (userCount > 0)
                        {
                            MessageBox.Show("Username already exists! Please choose a different username.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            con.Close();
                            return;
                        }

                        // Insert new user
                        string insertQuery = "INSERT INTO Login (UserName, Password, ComfirmPassword) VALUES (@UserName, @Password, @ComfirmPassword)";
                        SqlCommand insertCmd = new SqlCommand(insertQuery, con);
                        insertCmd.Parameters.AddWithValue("@UserName", username);
                        insertCmd.Parameters.AddWithValue("@Password", password);
                        insertCmd.Parameters.AddWithValue("@ComfirmPassword", confirmPassword);

                        int rowsAffected = insertCmd.ExecuteNonQuery();
                        con.Close();

                        if (rowsAffected > 0)
                        {
                            MessageBox.Show("Account created successfully!Go To Login Page", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                            // Clear all textboxes
                            textBox1.Text = "";
                            textBox2.Text = "";
                            textBox3.Text = "";

                            // Optional: Go to login page
                            // this.Hide();
                            // LoginForm login = new LoginForm();
                            // login.Show();
                        }
                        else
                        {
                            MessageBox.Show("Failed to create account!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }

        private void button2_Click(object sender, EventArgs e)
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
                this.Close(); // Form එක close කිරීම
            }
        }
        else
        {
            this.Close(); // Form එක close කිරීම
        }
    }
    catch (Exception ex)
    {
        MessageBox.Show("Error: " + ex.Message);
    }
}

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            
            textBox1.Font = new Font(textBox1.Font, FontStyle.Bold);

           
            textBox1.Font = new Font("Rockwell", 18, FontStyle.Bold);
        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {
            textBox2.Font = new Font(textBox2.Font, FontStyle.Bold);

           
            textBox2.Font = new Font("Rockwell", 18, FontStyle.Bold);
        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {
           
            textBox3.Font = new Font(textBox3.Font, FontStyle.Bold);

            
            textBox3.Font = new Font("Rockwell", 18, FontStyle.Bold);
        }

        private void CreateAccount_Load(object sender, EventArgs e)
        {

        }

        }
        }
        
    

