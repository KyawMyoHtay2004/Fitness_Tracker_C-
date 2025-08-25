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
    public partial class UserLoginForm : Form
    {   
        //To link dataset in order to login
        Fitness_TrackerDataSet1TableAdapters.UserRegistrationTableAdapter user = new Fitness_TrackerDataSet1TableAdapters.UserRegistrationTableAdapter();
        DataTable dtUser = new DataTable();

        private int LoginCount = 0;
        public static string _UserID, _UserName; // Declare the variables to load the UserID and Username data when logging in
        public static decimal _Weight;  // Decalre the variable to load the Weight data when logging in

        public UserLoginForm()
        {
            InitializeComponent();
        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            UserRegistrationForm sr = new UserRegistrationForm();
            sr.Show();
            this.Hide();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            try
            {
                // To count the number of wrong logins
                if (LoginCount == 3)
                {
                    MessageBox.Show("Login Failed 3 times! You have reacheded your limit", "Login", MessageBoxButtons.OKCancel, MessageBoxIcon.Warning);
                }
                    // To show messageboxeerror if the validation is wrong
                else if (txtUsername.Text == "")
                {
                    MessageBox.Show("Please Enter your Username", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    txtUsername.Focus();
                }
                else if (txtPassword.Text == "")
                {
                    MessageBox.Show("Please Enter your Password", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                else
                {
                    // To save the data in the SQL database
                    DataTable dt = new DataTable();

                    dt = user.User_Login(txtUsername.Text, txtPassword.Text);

                    if (dt.Rows.Count == 1)
                    {
                        MessageBox.Show("Login Successful", "Login", MessageBoxButtons.OK, MessageBoxIcon.Information);

                        dgvUserData.DataSource = dt;

                        _UserID = dgvUserData[0, 0].Value.ToString();
                        _UserName = dgvUserData[3, 0].Value.ToString();
                        _Weight = decimal.Parse(dgvUserData[7, 0].Value.ToString());

                        Fitness_Tracker_Home h = new Fitness_Tracker_Home();
                        h.Show();
                        this.Hide();
                    }
                    else
                        // To show messagebox if login is wrong.
                    {
                        LoginCount += 1;
                        MessageBox.Show("Invalid login! login attempt;" + LoginCount, "Login Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }

                }
            }

            catch (Exception)
            {
                MessageBox.Show("Something went wrong.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }
    }
}
