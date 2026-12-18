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
    public partial class CarCategoryUser : Form
    {
        public CarCategoryUser()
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

        private void CarCategoryUser_Load(object sender, EventArgs e)
        {
            // TODO: This line of code loads data into the 'car_InformationDataSet1.Car_Category' table. You can move, or remove it, as needed.
            this.car_CategoryTableAdapter.Fill(this.car_InformationDataSet1.Car_Category);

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
