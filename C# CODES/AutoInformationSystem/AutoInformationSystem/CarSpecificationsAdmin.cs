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
    public partial class CarSpecificationsAdmin : Form
    {
        public CarSpecificationsAdmin()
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

        private void CarSpecificationsAdmin_Load(object sender, EventArgs e)
        {
            // TODO: This line of code loads data into the 'car_InformationDataSet3.Car_Specifications' table. You can move, or remove it, as needed.
            this.car_SpecificationsTableAdapter.Fill(this.car_InformationDataSet3.Car_Specifications);

        }

        private void AddButton_Click(object sender, EventArgs e)
        {
            try
            {
                // Validate input fields
                if (string.IsNullOrWhiteSpace(textCarID.Text) || string.IsNullOrWhiteSpace(textEngineName.Text) ||
                    string.IsNullOrWhiteSpace(textEngineLayout.Text) || string.IsNullOrWhiteSpace(textFuelType.Text) ||
                    string.IsNullOrWhiteSpace(textTransmissionType.Text) || string.IsNullOrWhiteSpace(textNumberofGears.Text) ||
                    string.IsNullOrWhiteSpace(textDrivetrainType.Text))
                {
                    MessageBox.Show("Please fill in all fields!", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Parse integer values
                int Car_ID = int.Parse(textCarID.Text);
                int Number_of_Gears = int.Parse(textNumberofGears.Text);

                // Database connection
                using (SqlConnection sqlcon = new SqlConnection(@"Data Source=DESKTOP-QP1SLK6\SEANSQLEXPRESS;Initial Catalog=Car_Information;Integrated Security=True;"))
                {
                    sqlcon.Open();
                    string query = "INSERT INTO Car_Specifications (Car_ID, Engine, Engine_Layout, Fuel_Type, Transmission_Type, Number_of_Gears, Drivetrain_Type) " +
                                   "VALUES (@Car_ID, @Engine, @Engine_Layout, @Fuel_Type, @Transmission_Type, @Number_of_Gears, @Drivetrain_Type)";

                    using (SqlCommand cmd = new SqlCommand(query, sqlcon))
                    {
                        // Assign values to parameters
                        cmd.Parameters.AddWithValue("@Car_ID", Car_ID);
                        cmd.Parameters.AddWithValue("@Engine", textEngineName.Text);
                        cmd.Parameters.AddWithValue("@Engine_Layout", textEngineLayout.Text);
                        cmd.Parameters.AddWithValue("@Fuel_Type", textFuelType.Text);
                        cmd.Parameters.AddWithValue("@Transmission_Type", textTransmissionType.Text);
                        cmd.Parameters.AddWithValue("@Number_of_Gears", Number_of_Gears);
                        cmd.Parameters.AddWithValue("@Drivetrain_Type", textDrivetrainType.Text);

                        cmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Record Added Successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                // Refresh DataGridView
                LoadCarSpecificationsAdd();
            }
            catch (FormatException)
            {
                MessageBox.Show("Invalid input! Please enter numeric values for Car ID and Number of Gears.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Method to load all records into DataGridView
        private void LoadCarSpecificationsAdd()
        {
            string connectionString = @"Data Source=DESKTOP-QP1SLK6\SEANSQLEXPRESS;Initial Catalog=Car_Information;Integrated Security=True;";

            try
            {
                using (SqlConnection sqlcon = new SqlConnection(connectionString))
                {
                    sqlcon.Open();

                    // SQL Query to fetch all records
                    string query = "SELECT * FROM Car_Specifications";

                    using (SqlDataAdapter adapter = new SqlDataAdapter(query, sqlcon))
                    {
                        DataTable dt = new DataTable();
                        adapter.Fill(dt);

                        // Bind data to DataGridView
                        CarSpecGridView.DataSource = dt;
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
            if (CarSpecGridView.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a record to update!", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Retrieve Spec_ID from the selected row
            int selectedRowIndex = CarSpecGridView.SelectedRows[0].Index;
            object cellValue = CarSpecGridView.Rows[selectedRowIndex].Cells[0].Value; // Assuming Spec_ID is in the first column

            // Validate if the value exists
            if (cellValue == null || cellValue == DBNull.Value)
            {
                MessageBox.Show("Selected row does not have a valid Spec ID!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            int Spec_ID = Convert.ToInt32(cellValue);

            try
            {
                // Convert Car_ID and Number_of_Gears from TextBoxes to Integer
                int Car_ID = int.Parse(textCarID.Text.Trim());
                int Number_of_Gears = int.Parse(textNumberofGears.Text.Trim());

                // Retrieve updated values from input fields
                string Engine = textEngineName.Text.Trim();
                string Engine_Layout = textEngineLayout.Text.Trim();
                string Fuel_Type = textFuelType.Text.Trim();
                string Transmission_Type = textTransmissionType.Text.Trim();
                string Drivetrain_Type = textDrivetrainType.Text.Trim();

                // Validate that all fields are filled
                if (string.IsNullOrWhiteSpace(Engine) || string.IsNullOrWhiteSpace(Engine_Layout) ||
                    string.IsNullOrWhiteSpace(Fuel_Type) || string.IsNullOrWhiteSpace(Transmission_Type) ||
                    string.IsNullOrWhiteSpace(Drivetrain_Type))
                {
                    MessageBox.Show("All fields must be filled!", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Database connection
                using (SqlConnection sqlcon = new SqlConnection(@"Data Source=DESKTOP-QP1SLK6\SEANSQLEXPRESS;Initial Catalog=Car_Information;Integrated Security=True;"))
                {
                    sqlcon.Open();
                    using (SqlCommand cmd = new SqlCommand("UPDATE Car_Specifications SET Car_ID=@Car_ID, Engine=@Engine, Engine_Layout=@Engine_Layout, Fuel_Type=@Fuel_Type, Transmission_Type=@Transmission_Type, Number_of_Gears=@Number_of_Gears, Drivetrain_Type=@Drivetrain_Type WHERE Spec_ID=@Spec_ID", sqlcon))
                    {
                        // Pass values from input fields
                        cmd.Parameters.AddWithValue("@Car_ID", Car_ID);
                        cmd.Parameters.AddWithValue("@Engine", Engine);
                        cmd.Parameters.AddWithValue("@Engine_Layout", Engine_Layout);
                        cmd.Parameters.AddWithValue("@Fuel_Type", Fuel_Type);
                        cmd.Parameters.AddWithValue("@Transmission_Type", Transmission_Type);
                        cmd.Parameters.AddWithValue("@Number_of_Gears", Number_of_Gears);
                        cmd.Parameters.AddWithValue("@Drivetrain_Type", Drivetrain_Type);
                        cmd.Parameters.AddWithValue("@Spec_ID", Spec_ID);

                        int rowsAffected = cmd.ExecuteNonQuery();

                        if (rowsAffected > 0)
                        {
                            MessageBox.Show("Record Updated Successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            LoadCarSpecificationsUpdate();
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
                MessageBox.Show("Please enter valid numbers for Car ID and Number of Gears!", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show("An error occurred: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Function to refresh DataGridView
        private void LoadCarSpecificationsUpdate()
        {
            using (SqlConnection sqlcon = new SqlConnection(@"Data Source=DESKTOP-QP1SLK6\SEANSQLEXPRESS;Initial Catalog=Car_Information;Integrated Security=True;"))
            {
                sqlcon.Open();
                using (SqlDataAdapter da = new SqlDataAdapter("SELECT * FROM Car_Specifications", sqlcon))
                {
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    CarSpecGridView.DataSource = dt;
                }
            }
        }

        private void DeleteButton_Click(object sender, EventArgs e)
        {
            // Ensure a row is selected
            if (CarSpecGridView.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a record to delete!", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Retrieve Spec_ID from the selected row
            int selectedRowIndex = CarSpecGridView.SelectedRows[0].Index;
            object cellValue = CarSpecGridView.Rows[selectedRowIndex].Cells[0].Value;

            // Validate if the value exists
            if (cellValue == null || cellValue == DBNull.Value)
            {
                MessageBox.Show("Selected row does not have a valid Spec ID!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // Convert to integer
            int Spec_ID;
            if (!int.TryParse(cellValue.ToString(), out Spec_ID))
            {
                MessageBox.Show("Invalid Spec ID!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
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
                    string query = "DELETE FROM Car_Specifications WHERE Spec_ID = @Spec_ID";

                    using (SqlCommand cmd = new SqlCommand(query, sqlcon))
                    {
                        cmd.Parameters.AddWithValue("@Spec_ID", Spec_ID);
                        int rowsAffected = cmd.ExecuteNonQuery();

                        if (rowsAffected > 0)
                        {
                            MessageBox.Show("Record Successfully Deleted!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                            // Refresh DataGridView
                            LoadCarSpecificationsDelete();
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

        // Function to refresh DataGridView
        private void LoadCarSpecificationsDelete()
        {
            string connectionString = @"Data Source=DESKTOP-QP1SLK6\SEANSQLEXPRESS;Initial Catalog=Car_Information;Integrated Security=True;";

            using (SqlConnection sqlcon = new SqlConnection(connectionString))
            {
                try
                {
                    sqlcon.Open();
                    string query = "SELECT * FROM Car_Specifications";

                    SqlDataAdapter adapter = new SqlDataAdapter(query, sqlcon);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);

                    CarSpecGridView.DataSource = dt; // Ensure your DataGridView name is correct
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error loading data: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void ClearButton_Click(object sender, EventArgs e)
        {
            textCarID.Text = "0";
            textNumberofGears.Text = "0";
            textEngineName.Text = "";
            textEngineLayout.Text = "";
            textFuelType.Text = "";
            textTransmissionType.Text = "";
            textDrivetrainType.Text = "";
        }

        private void SearchButton_Click(object sender, EventArgs e)
        {
            try
            {
                using (SqlConnection sqlcon = new SqlConnection(@"Data Source=DESKTOP-QP1SLK6\SEANSQLEXPRESS;Initial Catalog=Car_Information;Integrated Security=True;"))
                {
                    sqlcon.Open();
                    string query;

                    // Get search input from the TextBox and trim whitespace
                    string searchText = textSearchBar.Text.Trim();

                    if (string.IsNullOrWhiteSpace(searchText))
                    {
                        // If search bar is empty, fetch all records
                        query = "SELECT * FROM Car_Specifications";
                    }
                    else
                    {
                        // Case-insensitive search for Fuel_Type OR Drivetrain_Type
                        query = "SELECT * FROM Car_Specifications WHERE LOWER(Fuel_Type) = LOWER(@search) OR LOWER(Drivetrain_Type) = LOWER(@search)";
                    }

                    using (SqlCommand cmd = new SqlCommand(query, sqlcon))
                    {
                        if (!string.IsNullOrWhiteSpace(searchText))
                        {
                            cmd.Parameters.AddWithValue("@search", searchText);
                        }

                        SqlDataAdapter sda = new SqlDataAdapter(cmd);
                        DataTable dtbl = new DataTable();
                        sda.Fill(dtbl);
                        CarSpecGridView.DataSource = dtbl; // Update the DataGridView
                    }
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
            ComboBox.Items.Add("Sort by Specification ID (Ascending)");
            ComboBox.Items.Add("Sort by Specification ID (Descending)");
            ComboBox.Items.Add("Sort by Engine Name (Ascending)");
            ComboBox.Items.Add("Sort by Engine Name (Descending)");

            ComboBox.SelectedIndex = 0; // Default selection
        }

        private void comboBoxSort_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                using (SqlConnection sqlcon = new SqlConnection(@"Data Source=DESKTOP-QP1SLK6\SEANSQLEXPRESS;Initial Catalog=Car_Information;Integrated Security=True;"))
                {
                    sqlcon.Open();
                    string query = "SELECT * FROM Car_Specifications"; // Default query

                    // Apply sorting based on ComboBox selection
                    switch (ComboBox.SelectedIndex)
                    {
                        case 0: // Sort by Specification ID (Ascending)
                            query += " ORDER BY Spec_ID ASC";
                            break;
                        case 1: // Sort by Specification ID (Descending)
                            query += " ORDER BY Spec_ID DESC";
                            break;
                        case 2: // Sort by Engine Name (Ascending)
                            query += " ORDER BY Engine ASC";
                            break;
                        case 3: // Sort by Engine Name (Descending)
                            query += " ORDER BY Engine DESC";
                            break;
                    }

                    SqlCommand cmd = new SqlCommand(query, sqlcon);
                    SqlDataAdapter sda = new SqlDataAdapter(cmd);
                    DataTable dtbl = new DataTable();
                    sda.Fill(dtbl);
                    CarSpecGridView.DataSource = dtbl; // Update DataGridView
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
                    string query = "SELECT * FROM Car_Specifications"; // Default query

                    // Apply sorting based on ComboBox selection
                    switch (ComboBox.SelectedIndex)
                    {
                        case 0: // Sort by Specification ID (Ascending)
                            query += " ORDER BY Spec_ID ASC";
                            break;
                        case 1: // Sort by Specification ID (Descending)
                            query += " ORDER BY Spec_ID DESC";
                            break;
                        case 2: // Sort by Engine Name (Ascending)
                            query += " ORDER BY Engine ASC";
                            break;
                        case 3: // Sort by Engine Name (Descending)
                            query += " ORDER BY Engine DESC";
                            break;
                    }

                    SqlCommand cmd = new SqlCommand(query, sqlcon);
                    SqlDataAdapter sda = new SqlDataAdapter(cmd);
                    DataTable dtbl = new DataTable();
                    sda.Fill(dtbl);
                    CarSpecGridView.DataSource = dtbl; // Update DataGridView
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
                    string query = "SELECT * FROM Car_Specifications"; // Default query without sorting

                    SqlCommand cmd = new SqlCommand(query, sqlcon);
                    SqlDataAdapter sda = new SqlDataAdapter(cmd);
                    DataTable dtbl = new DataTable();
                    sda.Fill(dtbl);
                    CarSpecGridView.DataSource = dtbl; // Reset DataGridView to default data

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
