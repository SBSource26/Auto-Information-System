using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace AutoInformationSystem
{
    public partial class CarsListUser : Form
    {
        // Connection string 
        private string connectionString = "Server=DESKTOP-QP1SLK6\\SEANSQLEXPRESS;Database=Car_Information;Integrated Security=True;";

        public CarsListUser()
        {
            InitializeComponent();
            LoadCarData(); // Load data on form load
            CarsListGridView.SelectionChanged += CarsListGridView_SelectionChanged; // Event to handle row selection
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

        private void SearchButton_Click(object sender, EventArgs e)
        {
            LoadCarData(textSearchBar.Text.Trim().ToLower()); // Pass search text to LoadCarData
        }

        private void LoadCarData(string carMake = "")
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    string query = @"
                SELECT 
                    Cars_List.Car_ID AS 'Car ID',  
                    Cars_List.Car_Make AS 'Make',
                    Cars_List.Car_Model AS 'Model',
                    Car_Colors.Car_Color AS 'Color',
                    Car_Features.Feature_Name AS 'Features',
                    Cars_List.Production_Year AS 'Year',
                    Cars_List.Car_Price AS 'Price ($)',
                    Car_Origin.Country AS 'Country',
                    Car_Origin.Continent AS 'Continent',
                    Cars_List.Car_Picture AS 'Picture'
                FROM Cars_List
                INNER JOIN Car_Colors ON Cars_List.Car_ID = Car_Colors.Car_ID
                INNER JOIN Car_Features ON Cars_List.Car_ID = Car_Features.Car_ID
                INNER JOIN Car_Origin ON Cars_List.Car_ID = Car_Origin.Car_ID";

                    if (!string.IsNullOrEmpty(carMake))
                    {
                        query += " WHERE Cars_List.Car_Make = @CarMake";
                    }

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        if (!string.IsNullOrEmpty(carMake))
                        {
                            cmd.Parameters.AddWithValue("@CarMake", carMake);
                        }

                        SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                        DataTable dt = new DataTable();
                        adapter.Fill(dt);

                        CarsListGridView.DataSource = dt;

                        CarsListGridView.Columns["Picture"].Visible = false;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ApplyCriteriaButton_Click(object sender, EventArgs e)
        {
            if (CarMakeBox.SelectedItem != null)
            {
                string selectedCarMake = CarMakeBox.SelectedItem.ToString();
                LoadCarData(selectedCarMake);
            }
            else
            {
                MessageBox.Show("Please select a Car Make from the list.", "Selection Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void ResetCriteriaButton_Click(object sender, EventArgs e)
        {
            try
            {
                // Clear the selected value in the filter combo box
                CarMakeBox.SelectedIndex = -1;

                // Reload all car data without filtering
                LoadCarData();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error resetting filter: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void CarsListUser_Load(object sender, EventArgs e)
        {
            LoadCarMakes();
        }

        private void LoadCarData()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    string query = @"
                SELECT 
                    Cars_List.Car_ID AS 'Car ID',  
                    Cars_List.Car_Make AS 'Make',
                    Cars_List.Car_Model AS 'Model',
                    Car_Colors.Car_Color AS 'Color',
                    Car_Features.Feature_Name AS 'Features',
                    Cars_List.Production_Year AS 'Year',
                    Cars_List.Car_Price AS 'Price ($)',
                    Car_Origin.Country AS 'Country',
                    Car_Origin.Continent AS 'Continent',
                    Cars_List.Car_Picture AS 'Picture' -- Image column
                FROM Cars_List
                INNER JOIN Car_Colors ON Cars_List.Car_ID = Car_Colors.Car_ID
                INNER JOIN Car_Features ON Cars_List.Car_ID = Car_Features.Car_ID
                INNER JOIN Car_Origin ON Cars_List.Car_ID = Car_Origin.Car_ID";

                    SqlDataAdapter adapter = new SqlDataAdapter(query, conn);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);

                    // Bind data to DataGridView
                    CarsListGridView.DataSource = dt;

                    // Hide the Picture column
                    CarsListGridView.Columns["Picture"].Visible = false;

                    // Set column headers
                    CarsListGridView.Columns["Car ID"].HeaderText = "Car ID";
                    CarsListGridView.Columns["Make"].HeaderText = "Car Brand";
                    CarsListGridView.Columns["Model"].HeaderText = "Car Model";
                    CarsListGridView.Columns["Color"].HeaderText = "Car Color";
                    CarsListGridView.Columns["Features"].HeaderText = "Special Feature";
                    CarsListGridView.Columns["Year"].HeaderText = "Production Year";
                    CarsListGridView.Columns["Price ($)"].HeaderText = "Price (USD)";
                    CarsListGridView.Columns["Country"].HeaderText = "Country of Origin";
                    CarsListGridView.Columns["Continent"].HeaderText = "Continent";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void CarsListGridView_SelectionChanged(object sender, EventArgs e)
        {
            if (CarsListGridView.SelectedRows.Count > 0)
            {
                var selectedRow = CarsListGridView.SelectedRows[0];

                // Ensure the selected row is valid
                if (selectedRow.DataBoundItem != null && selectedRow.DataBoundItem is DataRowView)
                {
                    DataRowView row = (DataRowView)selectedRow.DataBoundItem;

                    // Check if the "Picture" column exists and is not null
                    if (row.Row.Table.Columns.Contains("Picture") && row["Picture"] != DBNull.Value)
                    {
                        try
                        {
                            byte[] imageData = (byte[])row["Picture"];
                            CarPictureBox.Image = ByteArrayToImage(imageData);
                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show("Error loading image: " + ex.Message, "Image Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            CarPictureBox.Image = null;
                        }
                    }
                    else
                    {
                        CarPictureBox.Image = null; // Clear image if no picture
                    }
                }
                else
                {
                    CarPictureBox.Image = null; // Clear if row is invalid
                }
            }
            else
            {
                CarPictureBox.Image = null; // No selection, clear picture
            }
        }

        private Image ByteArrayToImage(byte[] byteArrayIn)
        {
            using (MemoryStream ms = new MemoryStream(byteArrayIn))
            {
                return Image.FromStream(ms);
            }
        }

        private void LoadCarMakes()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string query = "SELECT DISTINCT Car_Make FROM Cars_List ORDER BY Car_Make";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            CarMakeBox.Items.Clear(); // Clear existing items

                            while (reader.Read())
                            {
                                CarMakeBox.Items.Add(reader["Car_Make"].ToString());
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading Car Makes: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Event Handler when ComboBox selection changes
        private void CarMakeBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            string selectedMake = CarMakeBox.SelectedItem.ToString();

            if (selectedMake == "All")
            {
                LoadCarData(); // Reload all data if "All" is selected
            }
            else
            {
                FilterCarDataByMake(selectedMake);
            }
        }

        // Method to filter data by selected Car Make
        private void FilterCarDataByMake(string carMake)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    string query = @"
            SELECT 
                Cars_List.Car_ID AS 'Car ID',  
                Cars_List.Car_Make AS 'Make',
                Cars_List.Car_Model AS 'Model',
                Car_Colors.Car_Color AS 'Color',
                Car_Features.Feature_Name AS 'Features',
                Cars_List.Production_Year AS 'Year',
                Cars_List.Car_Price AS 'Price ($)',
                Car_Origin.Country AS 'Country',
                Car_Origin.Continent AS 'Continent',
                Cars_List.Car_Picture AS 'Picture' -- Image column
            FROM Cars_List
            INNER JOIN Car_Colors ON Cars_List.Car_ID = Car_Colors.Car_ID
            INNER JOIN Car_Features ON Cars_List.Car_ID = Car_Features.Car_ID
            INNER JOIN Car_Origin ON Cars_List.Car_ID = Car_Origin.Car_ID
            WHERE LOWER(Cars_List.Car_Make) = LOWER(@CarMake)";

                    SqlDataAdapter adapter = new SqlDataAdapter(query, conn);
                    adapter.SelectCommand.Parameters.AddWithValue("@CarMake", carMake);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);

                    // Bind data to DataGridView
                    CarsListGridView.DataSource = dt;

                    // Hide the Picture column
                    CarsListGridView.Columns["Picture"].Visible = false;

                    // Set column headers
                    CarsListGridView.Columns["Car ID"].HeaderText = "Car ID";
                    CarsListGridView.Columns["Make"].HeaderText = "Car Brand";
                    CarsListGridView.Columns["Model"].HeaderText = "Car Model";
                    CarsListGridView.Columns["Color"].HeaderText = "Car Color";
                    CarsListGridView.Columns["Features"].HeaderText = "Special Feature";
                    CarsListGridView.Columns["Year"].HeaderText = "Production Year";
                    CarsListGridView.Columns["Price ($)"].HeaderText = "Price (USD)";
                    CarsListGridView.Columns["Country"].HeaderText = "Country of Origin";
                    CarsListGridView.Columns["Continent"].HeaderText = "Continent";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error filtering data: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
