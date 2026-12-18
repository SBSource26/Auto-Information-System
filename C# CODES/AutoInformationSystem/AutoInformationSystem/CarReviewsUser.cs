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
    public partial class CarReviewsUser : Form
    {
        public CarReviewsUser()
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
                MainMenuUser form = new MainMenuUser();
                form.Show();
            }
            else if (result == DialogResult.No)
            {

            }
        }

        private void CarReviewsUser_Load(object sender, EventArgs e)
        {
            // TODO: This line of code loads data into the 'car_InformationDataSet2.Car_Reviews' table. You can move, or remove it, as needed.
            this.car_ReviewsTableAdapter.Fill(this.car_InformationDataSet2.Car_Reviews);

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
    }
}
