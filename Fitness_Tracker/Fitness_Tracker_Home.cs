using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Fitness_Tracker
{
    public partial class Fitness_Tracker_Home : Form
    {
        public Fitness_Tracker_Home()
        {
            InitializeComponent();
            lblDisplay2.Text = UserLoginForm._UserName;
        }

        private void Fitness_Tracker_Home_Load(object sender, EventArgs e) 
            // To make the panel appear lighter in color.
        {
            panel1.BackColor = Color.FromArgb(100, 0, 0, 0);
        }

        private void btnGoalsSettings_Click(object sender, EventArgs e)
        {
            // To open GoalsSettings form
            GoalsSettings gs = new GoalsSettings();
            gs.Show();
        }

        private void btnActivityRegistration_Click(object sender, EventArgs e)
        {
            // To open Activity Registration Form
            Activity_Registration ar = new Activity_Registration();
            ar.Show();
        }

        private void btnDaillyActivityRecords_Click(object sender, EventArgs e)
        {
            // To open Daily Activity Records form
            DailyActivityRecord da = new DailyActivityRecord();
            da.Show();
        }

        private void mnu_Login_Click(object sender, EventArgs e)
        {
            // To open User Login Form
            UserLoginForm ul = new UserLoginForm();
            ul.Show();
            this.Hide();
        }

        private void mnu_Registration_Click(object sender, EventArgs e)
        {
            // To open User Registratin form
            UserRegistrationForm sr = new UserRegistrationForm();
            sr.Show();
            this.Hide();
        }

        private void btnDailyActivitySearch_Click(object sender, EventArgs e)
        {
            // To open Search Daily Activity Date form
            SearchDailyActivityDate sd = new SearchDailyActivityDate();
            sd.Show();
        }









 
    }
}
