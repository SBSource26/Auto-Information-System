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
    public partial class CarCategoryAdmin : Form
    {

        public CarCategoryAdmin()
        {
            InitializeComponent();
            PopulateSortOptions();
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

        private void CarCategoryAdmin_Load(object sender, EventArgs e)
        {
            // TODO: This line of code loads data into the 'car_InformationDataSet1.Car_Category' table. You can move, or remove it, as needed.
            this.car_CategoryTableAdapter.Fill(this.car_InformationDataSet1.Car_Category);

        }

        private void AddButton_Click(object sender, EventArgs e)
        {
            try
            {
                // Validate input fields
                if (string.IsNullOrWhiteSpace(textCarID.Text) || string.IsNullOrWhiteSpace(textBodyType.Text) ||
                    string.IsNullOrWhiteSpace(textNumberofSeats.Text) || string.IsNullOrWhiteSpace(textCarClass.Text))
                {
                    MessageBox.Show("Please fill in all fields!", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Parse integer values
                int Car_ID = int.Parse(textCarID.Text);
                int Number_of_Seats = int.Parse(textNumberofSeats.Text);

                // Database connection
                using (SqlConnection sqlcon = new SqlConnection(@"Data Source=DESKTOP-QP1SLK6\SEANSQLEXPRESS;Initial Catalog=Car_Information;Integrated Security=True;"))
                {
                    sqlcon.Open();
                    string query = "INSERT INTO Car_Category (Car_ID, Body_Type, Number_of_Seats, Car_Class) " +
                                   "VALUES (@Car_ID, @Body_Type, @Number_of_Seats, @Car_Class)";

                    using (SqlCommand cmd = new SqlCommand(query, sqlcon))
                    {
                        // Assign values to parameters
                        cmd.Parameters.AddWithValue("@Car_ID", Car_ID);
                        cmd.Parameters.AddWithValue("@Body_Type", textBodyType.Text);
                        cmd.Parameters.AddWithValue("@Number_of_Seats", Number_of_Seats);
                        cmd.Parameters.AddWithValue("@Car_Class", textCarClass.Text);

                        cmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Record Added Successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                // Refresh DataGridView
                LoadCarCategoryAdd();
            }
            catch (FormatException)
            {
                MessageBox.Show("Invalid input! Please enter numeric values for Car ID and Number of Seats.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Method to load all records into DataGridView 
        private void LoadCarCategoryAdd()
        {
            string connectionString = @"Data Source=DESKTOP-QP1SLK6\SEANSQLEXPRESS;Initial Catalog=Car_Information;Integrated Security=True;";

            try
            {
                using (SqlConnection sqlcon = new SqlConnection(connectionString))
                {
                    sqlcon.Open();

                    // SQL Query to fetch all records
                    string query = "SELECT * FROM Car_Category";

                    using (SqlDataAdapter adapter = new SqlDataAdapter(query, sqlcon))
                    {
                        DataTable dt = new DataTable();
                        adapter.Fill(dt);

                        // Bind data to DataGridView
                        CarCatGridView.DataSource = dt;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading data: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void UpdateButton_Click(object sender, EventArgs e)
        {
            // Ensure a row is selected
            if (CarCatGridView.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a record to update!", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Retrieve Category_ID from the selected row
            int selectedRowIndex = CarCatGridView.SelectedRows[0].Index;
            object cellValue = CarCatGridView.Rows[selectedRowIndex].Cells[0].Value; // Assuming Category_ID is in the first column

            // Validate if the value exists
            if (cellValue == null || cellValue == DBNull.Value)
            {
                MessageBox.Show("Selected row does not have a valid Category ID!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            int Category_ID = Convert.ToInt32(cellValue);

            try
            {
                // Convert Car_ID and Number_of_Seats from TextBox to Integer
                int Car_ID = int.Parse(textCarID.Text.Trim());
                int Number_of_Seats = int.Parse(textNumberofSeats.Text.Trim());

                // Retrieve updated values from input fields
                string Body_Type = textBodyType.Text.Trim();
                string Car_Class = textCarClass.Text.Trim();

                // Validate that all fields are filled
                if (string.IsNullOrWhiteSpace(Body_Type) || string.IsNullOrWhiteSpace(Car_Class))
                {
                    MessageBox.Show("All fields must be filled!", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Database connection
                using (SqlConnection sqlcon = new SqlConnection(@"Data Source=DESKTOP-QP1SLK6\SEANSQLEXPRESS;Initial Catalog=Car_Information;Integrated Security=True;"))
                {
                    sqlcon.Open();
                    using (SqlCommand cmd = new SqlCommand("UPDATE Car_Category SET Car_ID=@Car_ID, Body_Type=@BBody_Type, Number_of_Seats=@Number_of_Seats, Car_Class=@Car_Class WHERE Category_ID=@Category_ID", sqlcon))
                    {
                        // Pass values from input fields
                        cmd.Parameters.AddWithValue("@Car_ID", Car_ID);
                        cmd.Parameters.AddWithValue("@Body_Type", Body_Type);
                        cmd.Parameters.AddWithValue("@Number_of_Seats", Number_of_Seats);
                        cmd.Parameters.AddWithValue("@Car_Class", Car_Class);
                        cmd.Parameters.AddWithValue("@Category_ID", Category_ID);

                        int rowsAffected = cmd.ExecuteNonQuery();

                        if (rowsAffected > 0)
                        {
                            MessageBox.Show("Record Updated Successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            LoadCarCategoryUpdate(); 
                        }
                        else
                        {
                            MessageBox.Show("Failed to update record!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                }
            }
            catch (FormatException)
            {
                MessageBox.Show("Please enter valid numbers for Car ID and Number of Seats!", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show("An error occurred: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Function to refresh DataGridView
        private void LoadCarCategoryUpdate()
        {
            using (SqlConnection sqlcon = new SqlConnection(@"Data Source=DESKTOP-QP1SLK6\SEANSQLEXPRESS;Initial Catalog=Car_Information;Integrated Security=True;"))
            {
                sqlcon.Open();
                using (SqlDataAdapter da = new SqlDataAdapter("SELECT * FROM Car_Category", sqlcon))
                {
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    CarCatGridView.DataSource = dt;
                }
            }
        }

        private void DeleteButton_Click(object sender, EventArgs e)
        {
            // Ensure a row is selected
            if (CarCatGridView.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a record to delete!", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Retrieve Category_ID from the selected row
            int selectedRowIndex = CarCatGridView.SelectedRows[0].Index;
            object cellValue = CarCatGridView.Rows[selectedRowIndex].Cells[0].Value;

            // Validate if the value exists
            if (cellValue == null || cellValue == DBNull.Value)
            {
                MessageBox.Show("Selected row does not have a valid Category ID!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // Convert to integer
            int Category_ID;
            if (!int.TryParse(cellValue.ToString(), out Category_ID))
            {
                MessageBox.Show("Invalid Category ID!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // Confirmation before deletion
            DialogResult confirmResult = MessageBox.Show("Are you sure you want to delete this record?", "Confirm Deletion", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (confirmResult != DialogResult.Yes)
            {
                return;
            }

            // Database connection string
            string connectionString = @"Data Source=DESKTOP-QP1SLK6\SEANSQLEXPRESS;Initial Catalog=Car_Information;Integrated Security=True;";

            using (SqlConnection sqlcon = new SqlConnection(connectionString))
            {
                try
                {
                    sqlcon.Open();
                    string query = "DELETE FROM Car_Category WHERE Category_ID = @Category_ID";

                    using (SqlCommand cmd = new SqlCommand(query, sqlcon))
                    {
                        cmd.Parameters.AddWithValue("@Category_ID", Category_ID);
                        int rowsAffected = cmd.ExecuteNonQuery();

                        if (rowsAffected > 0)
                        {
                            MessageBox.Show("Record Successfully Deleted!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                            // Refresh DataGridView
                            LoadCarCategoryDelete();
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

        private void LoadCarCategoryDelete()
        {
            string connectionString = @"Data Source=DESKTOP-QP1SLK6\SEANSQLEXPRESS;Initial Catalog=Car_Information;Integrated Security=True;";

            using (SqlConnection sqlcon = new SqlConnection(connectionString))
            {
                try
                {
                    sqlcon.Open();
                    string query = "SELECT * FROM Car_Category";

                    SqlDataAdapter adapter = new SqlDataAdapter(query, sqlcon);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);

                    CarCatGridView.DataSource = dt; // Ensure your DataGridView name is correct
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error loading data: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void ClearButton_Click(object sender, EventArgs e)
        {
            textCarClass.Text = "";
            textBodyType.Text = "";
            textCarID.Text = "0";
            textNumberofSeats.Text = "0";
        }

        private void SearchButton_Click(object sender, EventArgs e)
        {
            try
            {
                using (SqlConnection sqlcon = new SqlConnection(@"Data Source=DESKTOP-QP1SLK6\SEANSQLEXPRESS;Initial Catalog=Car_Information;Integrated Security=True;"))
                {
                    sqlcon.Open();
                    string query;

                    if (string.IsNullOrWhiteSpace(textSearchBar.Text))
                    {
                        // If the search box is empty, fetch all records
                        query = "SELECT * FROM Car_Category";
                    }
                    else
                    {
                        // Search case-insensitive for Body_Type or Car_Class
                        query = "SELECT * FROM Car_Category WHERE LOWER(Body_Type) = LOWER(@search) OR LOWER(Car_Class) = LOWER(@search)";
                    }

                    SqlCommand cmd = new SqlCommand(query, sqlcon);

                    if (!string.IsNullOrWhiteSpace(textSearchBar.Text))
                    {
                        cmd.Parameters.AddWithValue("@search", textSearchBar.Text.Trim());
                    }

                    SqlDataAdapter sda = new SqlDataAdapter(cmd);
                    DataTable dtbl = new DataTable();
                    sda.Fill(dtbl);
                    CarCatGridView.DataSource = dtbl; // Update the DataGridView accordingly
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Search Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void PopulateSortOptions()
        {
            // Add sorting options to the ComboBox
            ComboBox.Items.Add("Sort by Category ID (Ascending)");
            ComboBox.Items.Add("Sort by Category ID (Descending)");
            ComboBox.Items.Add("Sort by Car Class (Ascending)");
            ComboBox.Items.Add("Sort by Car Class (Descending)");

            ComboBox.SelectedIndex = 0; // Default selection
        }

        private void comboBoxSort_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                using (SqlConnection sqlcon = new SqlConnection(@"Data Source=DESKTOP-QP1SLK6\SEANSQLEXPRESS;Initial Catalog=Car_Information;Integrated Security=True;"))
                {
                    sqlcon.Open();
                    string query = "SELECT * FROM Car_Category"; // Default query

                    // Apply sorting based on ComboBox selection
                    switch (ComboBox.SelectedIndex)
                    {
                        case 0: // Sort by Category ID (Ascending)
                            query += " ORDER BY Category_ID ASC";
                            break;
                        case 1: // Sort by Category ID (Descending)
                            query += " ORDER BY Category_ID DESC";
                            break;
                        case 2: // Sort by Car Class (Ascending)
                            query += " ORDER BY Car_Class ASC";
                            break;
                        case 3: // Sort by Car Class (Descending)
                            query += " ORDER BY Car_Class DESC";
                            break;
                    }

                    SqlCommand cmd = new SqlCommand(query, sqlcon);
                    SqlDataAdapter sda = new SqlDataAdapter(cmd);
                    DataTable dtbl = new DataTable();
                    sda.Fill(dtbl);
                    CarCatGridView.DataSource = dtbl; // Update DataGridView
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Sorting Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ApplyCriteriaButton_Click(object sender, EventArgs e)
        {
            ApplySorting();
        }

        private void ApplySorting()
        {
            try
            {
                using (SqlConnection sqlcon = new SqlConnection(@"Data Source=DESKTOP-QP1SLK6\SEANSQLEXPRESS;Initial Catalog=Car_Information;Integrated Security=True;"))
                {
                    sqlcon.Open();
                    string query = "SELECT * FROM Car_Category"; // Default query

                    // Apply sorting based on ComboBox selection
                    switch (ComboBox.SelectedIndex)
                    {
                        case 0: // Sort by Category ID (Ascending)
                            query += " ORDER BY Category_ID ASC";
                            break;
                        case 1: // Sort by Category ID (Descending)
                            query += " ORDER BY Category_ID DESC";
                            break;
                        case 2: // Sort by Car Class (Ascending)
                            query += " ORDER BY Car_Class ASC";
                            break;
                        case 3: // Sort by Car Class (Descending)
                            query += " ORDER BY Car_Class DESC";
                            break;
                    }

                    SqlCommand cmd = new SqlCommand(query, sqlcon);
                    SqlDataAdapter sda = new SqlDataAdapter(cmd);
                    DataTable dtbl = new DataTable();
                    sda.Fill(dtbl);
                    CarCatGridView.DataSource = dtbl; // Update DataGridView
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Sorting Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ResetCriteriaButton_Click(object sender, EventArgs e)
        {
            ResetData();
        }

        private void ResetData()
        {
            try
            {
                using (SqlConnection sqlcon = new SqlConnection(@"Data Source=DESKTOP-QP1SLK6\SEANSQLEXPRESS;Initial Catalog=Car_Information;Integrated Security=True;"))
                {
                    sqlcon.Open();
                    string query = "SELECT * FROM Car_Category"; // Default query without sorting

                    SqlCommand cmd = new SqlCommand(query, sqlcon);
                    SqlDataAdapter sda = new SqlDataAdapter(cmd);
                    DataTable dtbl = new DataTable();
                    sda.Fill(dtbl);
                    CarCatGridView.DataSource = dtbl; // Reset DataGridView to default data

                    // Optionally reset the ComboBox selection
                    ComboBox.SelectedIndex = 0;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Reset Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
