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
    public partial class CarsListAdmin : Form
    {
        // Connection string 
        private string connectionString = "Server=DESKTOP-QP1SLK6\\SEANSQLEXPRESS;Database=Car_Information;Integrated Security=True;";

        public CarsListAdmin()
        {
            InitializeComponent();
            LoadCarData(); // Load data on form load
            CarsListGridView.SelectionChanged += CarsListGridView_SelectionChanged; // Event to handle row selection
        }

        private void CarsListAdmin_Load(object sender, EventArgs e)
        {
            LoadCarMakes();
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

        private void AddButton_Click(object sender, EventArgs e)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    SqlTransaction transaction = conn.BeginTransaction();

                    try
                    {
                        // 1. Insert into Cars_List (Main Table)
                        string insertCarQuery = @"
                            INSERT INTO Cars_List (Car_Make, Car_Model, Production_Year, Car_Price, Car_Picture)
                            VALUES (@Make, @Model, @Year, @Price, @Picture);
                            SELECT SCOPE_IDENTITY();"; // Get the newly inserted Car_ID

                        int newCarID;
                        using (SqlCommand cmd = new SqlCommand(insertCarQuery, conn, transaction))
                        {
                            cmd.Parameters.AddWithValue("@Make", textCarMake.Text);
                            cmd.Parameters.AddWithValue("@Model", textCarModel.Text);
                            cmd.Parameters.AddWithValue("@Year", int.Parse(textProductionYear.Text));
                            cmd.Parameters.AddWithValue("@Price", decimal.Parse(textCarPrice.Text));

                            // Convert image to byte array
                            byte[] imageBytes = CarPictureBox.Image != null ? ImageToByteArray(CarPictureBox.Image) : null;
                            cmd.Parameters.AddWithValue("@Picture", (object)imageBytes ?? DBNull.Value);

                            // Execute and retrieve the new Car_ID
                            newCarID = Convert.ToInt32(cmd.ExecuteScalar());
                        }

                        // 2. Insert into Car_Colors
                        string insertColorQuery = @"
                            INSERT INTO Car_Colors (Car_ID, Car_Color)
                            VALUES (@CarID, @Color);";

                        using (SqlCommand cmd = new SqlCommand(insertColorQuery, conn, transaction))
                        {
                            cmd.Parameters.AddWithValue("@CarID", newCarID);
                            cmd.Parameters.AddWithValue("@Color", textCarColor.Text);
                            cmd.ExecuteNonQuery();
                        }

                        // 3. Insert into Car_Features
                        string insertFeatureQuery = @"
                            INSERT INTO Car_Features (Car_ID, Feature_Name)
                            VALUES (@CarID, @Feature);";

                        using (SqlCommand cmd = new SqlCommand(insertFeatureQuery, conn, transaction))
                        {
                            cmd.Parameters.AddWithValue("@CarID", newCarID);
                            cmd.Parameters.AddWithValue("@Feature", textSpecialFeature.Text);
                            cmd.ExecuteNonQuery();
                        }

                        // 4. Insert into Car_Origin
                        string insertOriginQuery = @"
                            INSERT INTO Car_Origin (Car_ID, Country, Continent)
                            VALUES (@CarID, @Country, @Continent);";

                        using (SqlCommand cmd = new SqlCommand(insertOriginQuery, conn, transaction))
                        {
                            cmd.Parameters.AddWithValue("@CarID", newCarID);
                            cmd.Parameters.AddWithValue("@Country", textCountry.Text);
                            cmd.Parameters.AddWithValue("@Continent", textContinent.Text);
                            cmd.ExecuteNonQuery();
                        }

                        // Commit transaction
                        transaction.Commit();

                        MessageBox.Show("New car record added successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LoadCarData(); // Refresh DataGridView
                    }
                    catch (Exception ex)
                    {
                        transaction.Rollback();
                        MessageBox.Show("Error: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Convert Image to Byte Array
        private byte[] ImageToByteArray(Image image)
        {
            using (MemoryStream ms = new MemoryStream())
            {
                image.Save(ms, System.Drawing.Imaging.ImageFormat.Png);
                return ms.ToArray();
            }
        }

        private void AddPictureButton_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog
            {
                Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp"
            };

            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                CarPictureBox.Image = Image.FromFile(openFileDialog.FileName);
            }
        }

        private void UpdateButton_Click(object sender, EventArgs e)
       {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    SqlTransaction transaction = conn.BeginTransaction();

                    try
                    {
                        if (CarsListGridView.SelectedRows.Count == 0)
                        {
                            MessageBox.Show("Please select a record to update.", "Update", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return;
                        }

                        int carID = Convert.ToInt32(CarsListGridView.SelectedRows[0].Cells["Car ID"].Value);

                        // Convert production year and price safely
                        int productionYear;
                        object productionYearValue = int.TryParse(textProductionYear.Text, out productionYear) ? (object)productionYear : DBNull.Value;

                        int carPrice;
                        object carPriceValue = int.TryParse(textCarPrice.Text, out carPrice) ? (object)carPrice : DBNull.Value;

                        // Update Cars_List table
                        string updateCarQuery = @"
                            UPDATE Cars_List 
                            SET Car_Make = COALESCE(NULLIF(@Make, ''), Car_Make), 
                                Car_Model = COALESCE(NULLIF(@Model, ''), Car_Model), 
                                Production_Year = COALESCE(@Year, Production_Year), 
                                Car_Price = COALESCE(@Price, Car_Price),
                                Car_Picture = COALESCE(@Picture, Car_Picture)
                            WHERE Car_ID = @CarID;";
                
                        using (SqlCommand cmd = new SqlCommand(updateCarQuery, conn, transaction))
                        {
                            cmd.Parameters.AddWithValue("@Make", string.IsNullOrWhiteSpace(textCarMake.Text) ? (object)DBNull.Value : textCarMake.Text);
                            cmd.Parameters.AddWithValue("@Model", string.IsNullOrWhiteSpace(textCarModel.Text) ? (object)DBNull.Value : textCarModel.Text);
                            cmd.Parameters.AddWithValue("@Year", productionYearValue);
                            cmd.Parameters.AddWithValue("@Price", carPriceValue);

                            if (CarPictureBox.Image != null)
                            {
                                using (MemoryStream ms = new MemoryStream())
                                {
                                    CarPictureBox.Image.Save(ms, System.Drawing.Imaging.ImageFormat.Png);
                                    cmd.Parameters.AddWithValue("@Picture", ms.ToArray());
                                }
                            }
                            else
                            {
                                cmd.Parameters.AddWithValue("@Picture", DBNull.Value);
                            }

                            cmd.Parameters.AddWithValue("@CarID", carID);
                            cmd.ExecuteNonQuery();
                        }

                        // Update Car_Colors table
                        if (!string.IsNullOrWhiteSpace(textCarColor.Text))
                        {
                            string updateColorQuery = "UPDATE Car_Colors SET Car_Color = @Color WHERE Car_ID = @CarID";
                            using (SqlCommand cmd = new SqlCommand(updateColorQuery, conn, transaction))
                            {
                                cmd.Parameters.AddWithValue("@Color", textCarColor.Text);
                                cmd.Parameters.AddWithValue("@CarID", carID);
                                cmd.ExecuteNonQuery();
                            }
                        }

                        // Update Car_Features table
                        if (!string.IsNullOrWhiteSpace(textSpecialFeature.Text))
                        {
                            string updateFeatureQuery = "UPDATE Car_Features SET Feature_Name = @Features WHERE Car_ID = @CarID";
                            using (SqlCommand cmd = new SqlCommand(updateFeatureQuery, conn, transaction))
                            {
                                cmd.Parameters.AddWithValue("@Features", textSpecialFeature.Text);
                                cmd.Parameters.AddWithValue("@CarID", carID);
                                cmd.ExecuteNonQuery();
                            }
                        }

                        // Update Car_Origin table
                        if (!string.IsNullOrWhiteSpace(textCountry.Text) || !string.IsNullOrWhiteSpace(textContinent.Text))
                        {
                            string updateOriginQuery = "UPDATE Car_Origin SET Country = COALESCE(NULLIF(@Country, ''), Country), Continent = COALESCE(NULLIF(@Continent, ''), Continent) WHERE Car_ID = @CarID";
                            using (SqlCommand cmd = new SqlCommand(updateOriginQuery, conn, transaction))
                            {
                                cmd.Parameters.AddWithValue("@Country", string.IsNullOrWhiteSpace(textCountry.Text) ? (object)DBNull.Value : textCountry.Text);
                                cmd.Parameters.AddWithValue("@Continent", string.IsNullOrWhiteSpace(textContinent.Text) ? (object)DBNull.Value : textContinent.Text);
                                cmd.Parameters.AddWithValue("@CarID", carID);
                                cmd.ExecuteNonQuery();
                            }
                        }

                        // Commit transaction
                        transaction.Commit();
                        MessageBox.Show("Record updated successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LoadCarData(); // Refresh DataGridView
                    }
                    catch (Exception ex)
                    {
                        transaction.Rollback();
                        MessageBox.Show("Error: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ClearButton_Click(object sender, EventArgs e)
        {
            textProductionYear.Text = "0";
            textCarPrice.Text = "0";
            textCarMake.Text = "";
            textCarModel.Text = "";
            textCarColor.Text = "";
            textSpecialFeature.Text = "";
            textCountry.Text = "";
            textContinent.Text = "";
        }

        private void DeleteButton_Click(object sender, EventArgs e)
        {
            try
            {
                if (CarsListGridView.SelectedRows.Count == 0)
                {
                    MessageBox.Show("Please select a record to delete.", "Delete", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                int carID = Convert.ToInt32(CarsListGridView.SelectedRows[0].Cells["Car ID"].Value);

                // Confirmation before deleting
                DialogResult result = MessageBox.Show("Are you sure you want to delete this record?", "Confirm Delete",
                                                      MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (result == DialogResult.No)
                {
                    return;
                }

                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    SqlTransaction transaction = conn.BeginTransaction();

                    try
                    {
                        // Delete from Car_Colors
                        string deleteColorQuery = "DELETE FROM Car_Colors WHERE Car_ID = @CarID;";
                        using (SqlCommand cmd = new SqlCommand(deleteColorQuery, conn, transaction))
                        {
                            cmd.Parameters.AddWithValue("@CarID", carID);
                            cmd.ExecuteNonQuery();
                        }

                        // Delete from Car_Features
                        string deleteFeatureQuery = "DELETE FROM Car_Features WHERE Car_ID = @CarID;";
                        using (SqlCommand cmd = new SqlCommand(deleteFeatureQuery, conn, transaction))
                        {
                            cmd.Parameters.AddWithValue("@CarID", carID);
                            cmd.ExecuteNonQuery();
                        }

                        // Delete from Car_Origin
                        string deleteOriginQuery = "DELETE FROM Car_Origin WHERE Car_ID = @CarID;";
                        using (SqlCommand cmd = new SqlCommand(deleteOriginQuery, conn, transaction))
                        {
                            cmd.Parameters.AddWithValue("@CarID", carID);
                            cmd.ExecuteNonQuery();
                        }

                        // Finally, delete from Cars_List (Main Table)
                        string deleteCarQuery = "DELETE FROM Cars_List WHERE Car_ID = @CarID;";
                        using (SqlCommand cmd = new SqlCommand(deleteCarQuery, conn, transaction))
                        {
                            cmd.Parameters.AddWithValue("@CarID", carID);
                            cmd.ExecuteNonQuery();
                        }

                        // Commit the transaction if all queries succeed
                        transaction.Commit();

                        MessageBox.Show("Record deleted successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LoadCarData(); // Refresh DataGridView
                    }
                    catch (Exception ex)
                    {
                        transaction.Rollback();
                        MessageBox.Show("Error: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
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
