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
    public partial class Users : Form
    {
        public Users()
        {
            InitializeComponent();
        }

        private void ExitButton_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("Do you want to exit to the Main Menu?", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {
                this.Hide();
                MainMenuAdmin form = new MainMenuAdmin();
                form.Show();
            }
            else if (result == DialogResult.No)
            {

            }
        }

        private void Users_Load(object sender, EventArgs e)
        {
            // TODO: This line of code loads data into the 'car_InformationDataSet4.Users' table. You can move, or remove it, as needed.
            this.usersTableAdapter.Fill(this.car_InformationDataSet4.Users);
            LoadUserDataAdd();

            // Populate sorting options in the combo box
            ComboBox.Items.Add("Order by Users ID (Ascending)");
            ComboBox.Items.Add("Order by Users ID (Descending)");
            ComboBox.Items.Add("Order by Last Name (Ascending)");
            ComboBox.Items.Add("Order by Last Name (Descending)");

            ComboBox.SelectedIndex = 0; // Default selection
        }

        private void comboBoxSort_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                using (SqlConnection sqlcon = new SqlConnection(@"Data Source=DESKTOP-QP1SLK6\SEANSQLEXPRESS;Database=Car_Information;Integrated Security=True;"))
                {
                    sqlcon.Open();
                    string query = "SELECT * FROM Users"; // Default query

                    // Apply sorting based on ComboBox selection
                    switch (ComboBox.SelectedIndex)
                    {
                        case 0: // Order by Users ID (Ascending)
                            query += " ORDER BY Users_ID ASC";
                            break;
                        case 1: // Order by Users ID (Descending)
                            query += " ORDER BY Users_ID DESC";
                            break;
                        case 2: // Order by Last Name (Ascending)
                            query += " ORDER BY Last_Name ASC";
                            break;
                        case 3: // Order by Last Name (Descending)
                            query += " ORDER BY Last_Name DESC";
                            break;
                    }

                    SqlCommand cmd = new SqlCommand(query, sqlcon);
                    SqlDataAdapter sda = new SqlDataAdapter(cmd);
                    DataTable dtbl = new DataTable();
                    sda.Fill(dtbl);
                    UsersGridView.DataSource = dtbl; // Update DataGridView
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Sorting Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void AddButton_Click(object sender, EventArgs e)
        {
            // Database connection string
            string connectionString = @"Data Source=DESKTOP-QP1SLK6\SEANSQLEXPRESS;Database=Car_Information;Integrated Security=True;";

            // Retrieve and trim user input
            string Username = textUsername.Text.Trim();
            string User_Password = textUserPassword.Text.Trim();
            string Last_Name = textLastName.Text.Trim();
            string First_Name = textFirstName.Text.Trim();
            string Middle_Initial = textMiddleInitial.Text.Trim();

            // Validate that all fields are filled
            if (string.IsNullOrWhiteSpace(Username) ||
                string.IsNullOrWhiteSpace(User_Password) ||
                string.IsNullOrWhiteSpace(Last_Name) ||
                string.IsNullOrWhiteSpace(First_Name) ||
                string.IsNullOrWhiteSpace(Middle_Initial))
            {
                MessageBox.Show("All fields must be filled!", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (SqlConnection sqlcon = new SqlConnection(connectionString))
                {
                    sqlcon.Open();

                    // SQL Query to insert data into Users table
                    string query = "INSERT INTO Users (Username, User_Password, Last_Name, First_Name, Middle_Initial) " +
                                   "VALUES (@Username, @User_Password, @Last_Name, @First_Name, @Middle_Initial)";

                    using (SqlCommand cmd = new SqlCommand(query, sqlcon))
                    {
                        // Bind parameters to prevent SQL Injection
                        cmd.Parameters.AddWithValue("@Username", Username);
                        cmd.Parameters.AddWithValue("@User_Password", User_Password);
                        cmd.Parameters.AddWithValue("@Last_Name", Last_Name);
                        cmd.Parameters.AddWithValue("@First_Name", First_Name);
                        cmd.Parameters.AddWithValue("@Middle_Initial", Middle_Initial);

                        // Execute query
                        int rowsAffected = cmd.ExecuteNonQuery();

                        if (rowsAffected > 0)
                        {
                            MessageBox.Show("Record added successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            LoadUserDataAdd(); // Refresh DataGridView after insertion
                        }
                        else
                        {
                            MessageBox.Show("Failed to add record!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Database Error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Method to load all records into DataGridView
        private void LoadUserDataAdd()
        {
            string connectionString = @"Data Source=DESKTOP-QP1SLK6\SEANSQLEXPRESS;Database=Car_Information;Integrated Security=True;";

            try
            {
                using (SqlConnection sqlcon = new SqlConnection(connectionString))
                {
                    sqlcon.Open();

                    // SQL Query to fetch all records
                    string query = "SELECT * FROM Users";

                    using (SqlDataAdapter adapter = new SqlDataAdapter(query, sqlcon))
                    {
                        DataTable dt = new DataTable();
                        adapter.Fill(dt);

                        // Bind data to DataGridView
                        UsersGridView.DataSource = dt;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading data: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }

        private void ClearButton_Click(object sender, EventArgs e)
        {
            textUsername.Text = "";
            textUserPassword.Text = "";
            textLastName.Text = "";
            textFirstName.Text = "";
            textMiddleInitial.Text = "";
        }

        private void DeleteButton_Click(object sender, EventArgs e)
        {
            // Ensure a row is selected
            if (UsersGridView.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a record to delete!", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Retrieve Users_ID from the selected row
            int selectedRowIndex = UsersGridView.SelectedRows[0].Index;
            object cellValue = UsersGridView.Rows[selectedRowIndex].Cells[0].Value;

            // Validate if the value exists
            if (cellValue == null || cellValue == DBNull.Value)
            {
                MessageBox.Show("Selected row does not have a valid User ID!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // Convert to integer
            int Users_ID; // Declare the variable before using it
            if (cellValue == null || !int.TryParse(cellValue.ToString(), out Users_ID))
            {
                MessageBox.Show("Invalid Users ID!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            DialogResult confirmResult = MessageBox.Show("Are you sure you want to delete this record?", "Confirm Deletion", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (confirmResult != DialogResult.Yes)
            {
                return;
            }

            // Database connection string
            string connectionString = @"Data Source=DESKTOP-QP1SLK6\SEANSQLEXPRESS;Database=Car_Information;Integrated Security=True;";

            using (SqlConnection sqlcon = new SqlConnection(connectionString))
            {
                try
                {
                    sqlcon.Open();
                    string query = "DELETE FROM Users WHERE Users_ID = @Users_ID";

                    using (SqlCommand cmd = new SqlCommand(query, sqlcon))
                    {
                        cmd.Parameters.AddWithValue("@Users_ID", Users_ID);
                        int rowsAffected = cmd.ExecuteNonQuery();

                        if (rowsAffected > 0)
                        {
                            MessageBox.Show("Record Successfully Deleted!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                            // Refresh DataGridView
                            LoadUserDataDelete();
                        }
                        else
                        {
                            MessageBox.Show("No matching record found!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        // Method to refresh the DataGridView
        private void LoadUserDataDelete()
        {
            string connectionString = @"Data Source=DESKTOP-QP1SLK6\SEANSQLEXPRESS;Database=Car_Information;Integrated Security=True;";

            using (SqlConnection sqlcon = new SqlConnection(connectionString))
            {
                try
                {
                    sqlcon.Open();
                    string query = "SELECT * FROM Users"; // Update table name if necessary

                    SqlDataAdapter adapter = new SqlDataAdapter(query, sqlcon);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);

                    UsersGridView.DataSource = dt; // Ensure your DataGridView name is correct
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error loading data: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }

            }

        }

        private void UpdateButton_Click(object sender, EventArgs e)
        {
            // Ensure a row is selected
            if (UsersGridView.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a record to update!", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Retrieve Users_ID from the selected row
            int selectedRowIndex = UsersGridView.SelectedRows[0].Index;
            object cellValue = UsersGridView.Rows[selectedRowIndex].Cells[0].Value;

            // Validate if the value exists
            if (cellValue == null || cellValue == DBNull.Value)
            {
                MessageBox.Show("Selected row does not have a valid Users ID!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            int Users_Id = Convert.ToInt32(cellValue);

            // Database connection
            using (SqlConnection sqlcon = new SqlConnection(@"Data Source=DESKTOP-QP1SLK6\SEANSQLEXPRESS;Initial Catalog=Car_Information;Integrated Security=True;"))
            {
                sqlcon.Open();
                using (SqlCommand cmd = new SqlCommand("UPDATE Users SET Username=@Username, User_Password=@User_Password, Last_Name=@Last_Name, First_Name=@First_Name, Middle_Initial=@Middle_Initial WHERE Users_ID=@Users_ID", sqlcon))
                {
                    // Pass values from input fields
                    cmd.Parameters.AddWithValue("@Username", textUsername.Text);
                    cmd.Parameters.AddWithValue("@User_Password", textUserPassword.Text);
                    cmd.Parameters.AddWithValue("@Last_Name", textLastName.Text);
                    cmd.Parameters.AddWithValue("@First_Name", textFirstName.Text);
                    cmd.Parameters.AddWithValue("@Middle_Initial", textMiddleInitial.Text);
                    cmd.Parameters.AddWithValue("@Users_Id", Users_Id);

                    cmd.ExecuteNonQuery();
                }
            }

            MessageBox.Show("Record Updated Successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

            // Refresh the DataGridView
            LoadUserDataUpdate();
        }

        // Function to refresh data
        private void LoadUserDataUpdate()
        {
            using (SqlConnection sqlcon = new SqlConnection(@"Data Source=DESKTOP-QP1SLK6\SEANSQLEXPRESS;Database=Car_Information;Integrated Security=True;"))
            {
                sqlcon.Open();
                using (SqlDataAdapter da = new SqlDataAdapter("SELECT * FROM Users", sqlcon))
                {
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    UsersGridView.DataSource = dt;
                }
            }
        }

        private void SearchButton_Click(object sender, EventArgs e)
        {
            try
            {
                using (SqlConnection sqlcon = new SqlConnection(@"Data Source=DESKTOP-QP1SLK6\SEANSQLEXPRESS;Database=Car_Information;Integrated Security=True;"))
                {
                    sqlcon.Open();
                    string query;

                    if (string.IsNullOrWhiteSpace(textSearchBar.Text))
                    {
                        // If the search box is empty, fetch all records
                        query = "SELECT * FROM Users";
                    }
                    else
                    {
                        // Search case-insensitive for Username or Last_Name
                        query = "SELECT * FROM Users WHERE LOWER(Username) = LOWER(@search) OR LOWER(Last_Name) = LOWER(@search)";
                    }

                    SqlCommand cmd = new SqlCommand(query, sqlcon);

                    if (!string.IsNullOrWhiteSpace(textSearchBar.Text))
                    {
                        cmd.Parameters.AddWithValue("@search", textSearchBar.Text.Trim());
                    }

                    SqlDataAdapter sda = new SqlDataAdapter(cmd);
                    DataTable dtbl = new DataTable();
                    sda.Fill(dtbl);
                    UsersGridView.DataSource = dtbl;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Search Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ApplyCriteriaButton_Click(object sender, EventArgs e)
        {
            try
            {
                using (SqlConnection sqlcon = new SqlConnection(@"Data Source=DESKTOP-QP1SLK6\SEANSQLEXPRESS;Database=Car_Information;Integrated Security=True;"))
                {
                    sqlcon.Open();
                    string query = "SELECT * FROM Users"; // Default query

                    // Apply sorting based on selected ComboBox item
                    switch (ComboBox.SelectedIndex)
                    {
                        case 0: // Order by Users ID (Ascending)
                            query += " ORDER BY Users_ID ASC";
                            break;
                        case 1: // Order by Users ID (Descending)
                            query += " ORDER BY Users_ID DESC";
                            break;
                        case 2: // Order by Last Name (Ascending)
                            query += " ORDER BY Last_Name ASC";
                            break;
                        case 3: // Order by Last Name (Descending)
                            query += " ORDER BY Last_Name DESC";
                            break;
                        default:
                            MessageBox.Show("Please select a sorting option.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return;
                    }

                    SqlCommand cmd = new SqlCommand(query, sqlcon);
                    SqlDataAdapter sda = new SqlDataAdapter(cmd);
                    DataTable dtbl = new DataTable();
                    sda.Fill(dtbl);
                    UsersGridView.DataSource = dtbl; // Update DataGridView
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Sorting Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ResetCriteriaButton_Click(object sender, EventArgs e)
        {
            try
            {
                using (SqlConnection sqlcon = new SqlConnection(@"Data Source=DESKTOP-QP1SLK6\SEANSQLEXPRESS;Database=Car_Information;Integrated Security=True;"))
                {
                    sqlcon.Open();
                    string query = "SELECT * FROM Users"; // Reset to show all data

                    SqlCommand cmd = new SqlCommand(query, sqlcon);
                    SqlDataAdapter sda = new SqlDataAdapter(cmd);
                    DataTable dtbl = new DataTable();
                    sda.Fill(dtbl);
                    UsersGridView.DataSource = dtbl; // Reset DataGridView

                    ComboBox.SelectedIndex = -1; // Clear ComboBox selection
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Reset Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
