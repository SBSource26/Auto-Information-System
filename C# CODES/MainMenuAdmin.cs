using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AutoInformationSystem
{
    public partial class MainMenuAdmin : Form
    {
        public MainMenuAdmin()
        {
            InitializeComponent();
        }

        private void CarsListButton_Click(object sender, EventArgs e)
        {
            CarsListAdmin form = new CarsListAdmin();
            this.Hide();
            form.Show();
        }

        private void CarSpecificationsButton_Click(object sender, EventArgs e)
        {
            CarSpecificationsAdmin form = new CarSpecificationsAdmin();
            this.Hide();
            form.Show();
        }

        private void CarCategoryButton_Click(object sender, EventArgs e)
        {
            CarCategoryAdmin form = new CarCategoryAdmin();
            this.Hide();
            form.Show();
        }

        private void CarReviewsbutton_Click(object sender, EventArgs e)
        {
            CarReviewsAdmin form = new CarReviewsAdmin();
            this.Hide();
            form.Show();
        }

        private void AdminsButton_Click(object sender, EventArgs e)
        {
            Admins form = new Admins();
            this.Hide();
            form.Show();
        }

        private void UsersButton_Click(object sender, EventArgs e)
        {
            Users form = new Users();
            this.Hide();
            form.Show();
        }

        private void LogoutButton_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("Do you want to exit the system?", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {
                this.Hide();
                LoginPage form = new LoginPage();
                form.Show();
            }
            else if (result == DialogResult.No)
            {
                
            }
        }
    }
}
