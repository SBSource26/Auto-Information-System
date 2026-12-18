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
    public partial class MainMenuUser : Form
    {
        public MainMenuUser()
        {
            InitializeComponent();
        }

        private void CarsListButton_Click(object sender, EventArgs e)
        {
            CarsListUser form = new CarsListUser();
            this.Hide();
            form.Show();
        }

        private void CarSpecificationsButton_Click(object sender, EventArgs e)
        {
            CarSpecificationsUser form = new CarSpecificationsUser();
            this.Hide();
            form.Show();
        }

        private void CarCategoryButton_Click(object sender, EventArgs e)
        {
            CarCategoryUser form = new CarCategoryUser();
            this.Hide();
            form.Show();
        }

        private void CarReviewsButton_Click(object sender, EventArgs e)
        {
            CarReviewsUser form = new CarReviewsUser();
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
