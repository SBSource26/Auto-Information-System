using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace AutoInformationSystem
{
    public partial class LoginPage : Form
    {
        public LoginPage()
        {
            InitializeComponent();
        }

        SqlConnection connection = new SqlConnection("Data Source=DESKTOP-QP1SLK6\\SEANSQLEXPRESS;Initial Catalog=Car_Information;Integrated Security=True");
        SqlDataReader db_reader; 

        private void LoginButton_Click(object sender, EventArgs e)
        {
            string Username = txtUN.Text.Trim();
            string Password = txtPW.Text.Trim();

            if (string.IsNullOrEmpty(Username) || string.IsNullOrEmpty(Password))
            {
                MessageBox.Show("All Fields Required!", "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return; // Stop execution
            }

            SqlCommand newcommand;
            SqlDataReader db_reader;

            try
            {
                connection.Open();

                if (comboBox1.SelectedItem != null && comboBox1.SelectedItem.ToString() == "User")
                {
                    newcommand = new SqlCommand("SELECT * FROM Users WHERE Username=@Username AND User_Password=@User_Password", connection);
                    newcommand.Parameters.AddWithValue("@Username", Username);
                    newcommand.Parameters.AddWithValue("@User_Password", Password);

                    db_reader = newcommand.ExecuteReader();

                    if (db_reader.HasRows)
                    {
                        MessageBox.Show("Login Successful!", "Login", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        this.Hide();
                        MainMenuUser form = new MainMenuUser();
                        form.Show();
                        connection.Close();
                        return; // Stop execution after successful login
                    }

                    db_reader.Close();
                }
                else if (comboBox1.SelectedItem != null && comboBox1.SelectedItem.ToString() == "Admin")
                {
                    newcommand = new SqlCommand("SELECT * FROM Admins WHERE Username=@Username AND Admin_Password=@Admin_Password", connection);
                    newcommand.Parameters.AddWithValue("@Username", Username);
                    newcommand.Parameters.AddWithValue("@Admin_Password", Password);

                    db_reader = newcommand.ExecuteReader();

                    if (db_reader.HasRows)
                    {
                        MessageBox.Show("Login Successful!", "Login", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        this.Hide();
                        MainMenuAdmin form = new MainMenuAdmin();
                        form.Show();
                        connection.Close();
                        return; // Stop execution after successful login
                    }

                    db_reader.Close();
                }

                // If login is not successful for both User and Admin
                MessageBox.Show("Login Failed!", "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtUN.Clear();
                txtPW.Clear();
            }
            catch (Exception ex)
            {
                MessageBox.Show("An error occurred: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                connection.Close();
            }
        }

        private void ClearButton_Click(object sender, EventArgs e)
        {
            comboBox1.Text = "";
            txtUN.Text = "";
            txtPW.Text = "";
        }

        private void LoginPage_Load(object sender, EventArgs e)
        {

        }
    }
}
