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
    public partial class CarReviewsAdmin : Form
    {
        public CarReviewsAdmin()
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

        private void panel5_Paint(object sender, PaintEventArgs e)
        {

        }

        private void CarReviewsAdmin_Load(object sender, EventArgs e)
        {
            // TODO: This line of code loads data into the 'car_InformationDataSet2.Car_Reviews' table. You can move, or remove it, as needed.
            this.car_ReviewsTableAdapter.Fill(this.car_InformationDataSet2.Car_Reviews);

        }

        private void AddButton_Click(object sender, EventArgs e)
        {
            try
            {
                // Validate input fields
                if (string.IsNullOrWhiteSpace(textCarID.Text) || string.IsNullOrWhiteSpace(textReviewerName.Text) ||
                    string.IsNullOrWhiteSpace(textRating.Text) || string.IsNullOrWhiteSpace(textComment.Text))
                {
                    MessageBox.Show("Please fill in all fields!", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Parse integer values
                int Car_ID = int.Parse(textCarID.Text);
                int Rating = int.Parse(textRating.Text);
                DateTime Review_Date = ReviewDatePicker.Value; // Date from DateTimePicker

                // Database connection
                using (SqlConnection sqlcon = new SqlConnection(@"Data Source=DESKTOP-QP1SLK6\SEANSQLEXPRESS;Initial Catalog=Car_Information;Integrated Security=True;"))
                {
                    sqlcon.Open();
                    string query = "INSERT INTO Car_Reviews (Car_ID, Reviewer_Name, Rating, Comment, Review_Date) " +
                                   "VALUES (@Car_ID, @Reviewer_Name, @Rating, @Comment, @Review_Date)";

                    using (SqlCommand cmd = new SqlCommand(query, sqlcon))
                    {
                        // Assign values to parameters
                        cmd.Parameters.AddWithValue("@Car_ID", Car_ID);
                        cmd.Parameters.AddWithValue("@Reviewer_Name", textReviewerName.Text);
                        cmd.Parameters.AddWithValue("@Rating", Rating);
                        cmd.Parameters.AddWithValue("@Comment", textComment.Text);
                        cmd.Parameters.AddWithValue("@Review_Date", Review_Date);

                        cmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Record Added Successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                // Refresh DataGridView
                LoadCarReviewsAdd();
            }
            catch (FormatException)
            {
                MessageBox.Show("Invalid input! Please enter numeric values for Car ID and Rating.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Method to load all records into DataGridView
        private void LoadCarReviewsAdd()
        {
            string connectionString = @"Data Source=DESKTOP-QP1SLK6\SEANSQLEXPRESS;Initial Catalog=Car_Information;Integrated Security=True;";

            try
            {
                using (SqlConnection sqlcon = new SqlConnection(connectionString))
                {
                    sqlcon.Open();

                    // SQL Query to fetch all records
                    string query = "SELECT * FROM Car_Reviews";

                    using (SqlDataAdapter adapter = new SqlDataAdapter(query, sqlcon))
                    {
                        DataTable dt = new DataTable();
                        adapter.Fill(dt);

                        // Bind data to DataGridView
                        CarReviewGridView.DataSource = dt;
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
            if (CarReviewGridView.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a record to update!", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Retrieve Review_ID from the selected row
            int selectedRowIndex = CarReviewGridView.SelectedRows[0].Index;
            object cellValue = CarReviewGridView.Rows[selectedRowIndex].Cells[0].Value; // Assuming Review_ID is in the first column

            // Validate if the value exists
            if (cellValue == null || cellValue == DBNull.Value)
            {
                MessageBox.Show("Selected row does not have a valid Review ID!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            int Review_ID = Convert.ToInt32(cellValue);

            try
            {
                // Convert Car_ID and Rating from TextBoxes to Integer
                int Car_ID = int.Parse(textCarID.Text.Trim());
                int Rating = int.Parse(textRating.Text.Trim());
                DateTime Review_Date = ReviewDatePicker.Value; // Get date from DateTimePicker

                // Retrieve updated values from input fields
                string Reviewer_Name = textReviewerName.Text.Trim();
                string Comment = textComment.Text.Trim();

                // Validate that all fields are filled
                if (string.IsNullOrWhiteSpace(Reviewer_Name) || string.IsNullOrWhiteSpace(Comment))
                {
                    MessageBox.Show("All fields must be filled!", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Database connection
                using (SqlConnection sqlcon = new SqlConnection(@"Data Source=DESKTOP-QP1SLK6\SEANSQLEXPRESS;Initial Catalog=Car_Information;Integrated Security=True;"))
                {
                    sqlcon.Open();
                    using (SqlCommand cmd = new SqlCommand("UPDATE Car_Reviews SET Car_ID=@Car_ID, Reviewer_Name=@Reviewer_Name, Rating=@Rating, Comment=@Comment, Review_Date=@Review_Date WHERE Review_ID=@Review_ID", sqlcon))
                    {
                        // Assign values from input fields
                        cmd.Parameters.AddWithValue("@Car_ID", Car_ID);
                        cmd.Parameters.AddWithValue("@Reviewer_Name", Reviewer_Name);
                        cmd.Parameters.AddWithValue("@Rating", Rating);
                        cmd.Parameters.AddWithValue("@Comment", Comment);
                        cmd.Parameters.AddWithValue("@Review_Date", Review_Date);
                        cmd.Parameters.AddWithValue("@Review_ID", Review_ID);

                        int rowsAffected = cmd.ExecuteNonQuery();

                        if (rowsAffected > 0)
                        {
                            MessageBox.Show("Record Updated Successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            LoadCarReviewsUpdate(); // Refresh DataGridView after update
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
                MessageBox.Show("Please enter valid numbers for Car ID and Rating!", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show("An error occurred: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Function to refresh DataGridView
        private void LoadCarReviewsUpdate()
        {
            using (SqlConnection sqlcon = new SqlConnection(@"Data Source=DESKTOP-QP1SLK6\SEANSQLEXPRESS;Initial Catalog=Car_Information;Integrated Security=True;"))
            {
                sqlcon.Open();
                using (SqlDataAdapter da = new SqlDataAdapter("SELECT * FROM Car_Reviews", sqlcon))
                {
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    CarReviewGridView.DataSource = dt;
                }
            }
        }

        private void DeleteButton_Click(object sender, EventArgs e)
        {
            // Ensure a row is selected
            if (CarReviewGridView.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a record to delete!", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Retrieve Review_ID from the selected row
            int selectedRowIndex = CarReviewGridView.SelectedRows[0].Index;
            object cellValue = CarReviewGridView.Rows[selectedRowIndex].Cells[0].Value;

            // Validate if the value exists
            if (cellValue == null || cellValue == DBNull.Value)
            {
                MessageBox.Show("Selected row does not have a valid Review ID!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // Convert to integer
            int Review_ID;
            if (!int.TryParse(cellValue.ToString(), out Review_ID))
            {
                MessageBox.Show("Invalid Review ID!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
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
                    string query = "DELETE FROM Car_Reviews WHERE Review_ID = @Review_ID";

                    using (SqlCommand cmd = new SqlCommand(query, sqlcon))
                    {
                        cmd.Parameters.AddWithValue("@Review_ID", Review_ID);
                        int rowsAffected = cmd.ExecuteNonQuery();

                        if (rowsAffected > 0)
                        {
                            MessageBox.Show("Record Successfully Deleted!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                            // Refresh DataGridView
                            LoadCarReviewsDelete();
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
        private void LoadCarReviewsDelete()
        {
            string connectionString = @"Data Source=DESKTOP-QP1SLK6\SEANSQLEXPRESS;Initial Catalog=Car_Information;Integrated Security=True;";

            using (SqlConnection sqlcon = new SqlConnection(connectionString))
            {
                try
                {
                    sqlcon.Open();
                    string query = "SELECT * FROM Car_Reviews";

                    SqlDataAdapter adapter = new SqlDataAdapter(query, sqlcon);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);

                    CarReviewGridView.DataSource = dt; // Ensure your DataGridView name is correct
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
            textRating.Text = "0";
            textReviewerName.Text = "";
            textComment.Text = "";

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
                        query = "SELECT * FROM Car_Reviews";
                    }
                    else
                    {
                        // Search by Reviewer_Name (case insensitive) OR Rating (exact match)
                        query = "SELECT * FROM Car_Reviews WHERE LOWER(Reviewer_Name) LIKE LOWER(@search) OR Rating = @searchRating";
                    }

                    using (SqlCommand cmd = new SqlCommand(query, sqlcon))
                    {
                        if (!string.IsNullOrWhiteSpace(searchText))
                        {
                            cmd.Parameters.AddWithValue("@search", "%" + searchText + "%"); // Enables partial matching
                            int searchRating;
                            if (int.TryParse(searchText, out searchRating))
                            {
                                cmd.Parameters.AddWithValue("@searchRating", searchRating);
                            }
                            else
                            {
                                cmd.Parameters.AddWithValue("@searchRating", DBNull.Value);
                            }
                        }

                        SqlDataAdapter sda = new SqlDataAdapter(cmd);
                        DataTable dtbl = new DataTable();
                        sda.Fill(dtbl);
                        CarReviewGridView.DataSource = dtbl; // Update the DataGridView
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
            ComboBox.Items.Add("Sort by Review ID (Ascending)");
            ComboBox.Items.Add("Sort by Review ID (Descending)");
            ComboBox.Items.Add("Sort by Comment (Ascending)");
            ComboBox.Items.Add("Sort by Comment (Descending)");

            ComboBox.SelectedIndex = 0; // Default selection
        }

        private void comboBoxSort_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                using (SqlConnection sqlcon = new SqlConnection(@"Data Source=DESKTOP-QP1SLK6\SEANSQLEXPRESS;Initial Catalog=Car_Information;Integrated Security=True;"))
                {
                    sqlcon.Open();
                    string query = "SELECT * FROM Car_Reviews"; // Default query

                    // Apply sorting based on ComboBox selection
                    switch (ComboBox.SelectedIndex)
                    {
                        case 0: // Sort by Review ID (Ascending)
                            query += " ORDER BY Review_ID ASC";
                            break;
                        case 1: // Sort by Review ID (Descending)
                            query += " ORDER BY Review_ID DESC";
                            break;
                        case 2: // Sort by Comment (Ascending)
                            query += " ORDER BY Comment ASC";
                            break;
                        case 3: // Sort by Comment (Descending)
                            query += " ORDER BY Comment DESC";
                            break;
                    }

                    SqlCommand cmd = new SqlCommand(query, sqlcon);
                    SqlDataAdapter sda = new SqlDataAdapter(cmd);
                    DataTable dtbl = new DataTable();
                    sda.Fill(dtbl);
                    CarReviewGridView.DataSource = dtbl; // Update DataGridView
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
                    string query = "SELECT * FROM Car_Reviews"; // Default query

                    // Apply sorting based on ComboBox selection
                    switch (ComboBox.SelectedIndex)
                    {
                        case 0: // Sort by Review ID (Ascending)
                            query += " ORDER BY Review_ID ASC";
                            break;
                        case 1: // Sort by Review ID (Descending)
                            query += " ORDER BY Review_ID DESC";
                            break;
                        case 2: // Sort by Comment (Ascending)
                            query += " ORDER BY Comment ASC";
                            break;
                        case 3: // Sort by Comment (Descending)
                            query += " ORDER BY Comment DESC";
                            break;
                    }

                    SqlCommand cmd = new SqlCommand(query, sqlcon);
                    SqlDataAdapter sda = new SqlDataAdapter(cmd);
                    DataTable dtbl = new DataTable();
                    sda.Fill(dtbl);
                    CarReviewGridView.DataSource = dtbl; // Update DataGridView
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
                    string query = "SELECT * FROM Car_Reviews"; // Default query without sorting

                    SqlCommand cmd = new SqlCommand(query, sqlcon);
                    SqlDataAdapter sda = new SqlDataAdapter(cmd);
                    DataTable dtbl = new DataTable();
                    sda.Fill(dtbl);
                    CarReviewGridView.DataSource = dtbl; // Reset DataGridView to default data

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
