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
    public partial class UserRegistrationForm : Form
    {
        // To save user registration data in dataset and get auto ID
        Fitness_TrackerDataSet1TableAdapters.UserRegistrationTableAdapter objUser = new Fitness_TrackerDataSet1TableAdapters.UserRegistrationTableAdapter();
        DataTable dtUser = new DataTable();

        public UserRegistrationForm()
        {
            InitializeComponent();
            txtUserID.Text = getAutoID();
        }

        private String getAutoID()
        {
            // For the ID to appear automatically
            DataTable dtTemp = objUser.GetDataByUserID();
            int NoofRow = dtTemp.Rows.Count;

            if (NoofRow < 1)
            {
                return "U-00001";
            }
            else
            {
                string OldID = dtTemp.Rows[0][0].ToString();        // U-00001
                int OldNum = Convert.ToInt32(OldID.Substring(2));   // 1
                OldNum++;                                           // 1 + 1 = 2
                string NewID = "U-" + OldNum.ToString("00000");
                return NewID;
            }
        }

        private void Clear()
        {
            txtFirstName.Clear();
            txtLastName.Clear();
            txtUsername.Clear();
            txtHeight.Clear();
            txtWeight.Clear();
            txtAge.Clear();
            txtEmail.Clear();
            txtUsername.Clear();
            txtPassword.Clear();
            rdoMale.Checked = false;
            rdoFemale.Checked = false;
        }

        private void txtHeight_Enter(object sender, EventArgs e)
        {
            // To make placeholder
            if (txtHeight.Text == "0.0")
            {
                txtHeight.Text = "";
                txtHeight.ForeColor = Color.Black;
            }
        }

        private void txtHeight_Leave(object sender, EventArgs e)
        {
            // To make placeholder
            if (txtHeight.Text == "")   
            {
                txtHeight.Text = "0.0";
                txtHeight.ForeColor = Color.Silver;
            }
        }

        private void lblLogin_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            // To open the user login form
            UserLoginForm ul = new UserLoginForm();
            ul.Show();
            this.Hide();
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            Clear();
            txtUserID.Text = getAutoID();
        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            // Declare the variables to store the data
            string password = txtPassword.Text;
            string Age = txtAge.Text;
            string Weight = txtWeight.Text;
            string Height = txtHeight.Text;
            string Username = txtUsername.Text;

            try
                // To show messagebox errors if the validation is wrong
            {
                if (txtFirstName.Text == "")
                {
                    MessageBox.Show("Please enter your First Name", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    txtFirstName.Focus();
                }
                else if (txtLastName.Text == "")
                {
                    MessageBox.Show("Please enter your Last Name", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    txtLastName.Focus();
                }
                else if (txtUsername.Text == "")
                {
                    MessageBox.Show("Please enter your User Name", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    txtUsername.Focus();
                }
                else if (txtHeight.Text == "0.0")
                {
                    MessageBox.Show("Please enter your Height", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    txtHeight.Focus();
                }
                else if (txtWeight.Text == "000")
                {
                    MessageBox.Show("Please enter your Weight", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    txtWeight.Focus();
                }
                else if (txtAge.Text == "00")
                {
                    MessageBox.Show("Please enter your Age", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    txtAge.Focus();
                }
                else if (txtEmail.Text == "")
                {
                    MessageBox.Show("Please enter your Email", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    txtEmail.Focus();
                }
                else if (txtPassword.Text == "")
                {
                    MessageBox.Show("Please enter your Password", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    txtPassword.Focus();
                }
                else if (password.Length < 12 || password.Length > 20)
                {
                    MessageBox.Show("Please Password should be 12 to 20 character", "Validation Error", MessageBoxButtons.OKCancel, MessageBoxIcon.Warning);
                    txtPassword.Focus();
                }
                else if (!password.Any(char.IsUpper))
                {
                    MessageBox.Show("Please Password should contain one Upper Letter.", "Validation Error", MessageBoxButtons.OKCancel, MessageBoxIcon.Warning);
                    txtPassword.Focus();
                }
                else if (!password.Any(char.IsLower))
                {
                    MessageBox.Show("Please Password should contain one Lower Letter.", "Validation Error", MessageBoxButtons.OKCancel, MessageBoxIcon.Warning);
                    txtPassword.Focus();
                }
                else if (!password.Any(char.IsDigit))
                {
                    MessageBox.Show("Please Password should contain one Digit.", "Validation Error", MessageBoxButtons.OKCancel, MessageBoxIcon.Warning);
                    txtPassword.Focus();
                }
                else if (!Age.Any(char.IsDigit))
                {
                    MessageBox.Show("Please Age should be Number.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    txtAge.Focus();
                }
                else if (Age.Length > 2)
                {
                    MessageBox.Show("Please Age should be 2 integers", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    txtAge.Focus();
                }
                else if (!Weight.Any(char.IsDigit))
                {
                    MessageBox.Show("Please Weight should be Number.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    txtWeight.Focus();
                }
                else if (!Height.Any(char.IsDigit))
                {
                    MessageBox.Show("Please Height should be Number.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    txtHeight.Focus();
                }
                else if (!Username.Any(char.IsUpper))
                {
                    MessageBox.Show("Please Username should contain one Upper Letter.", "Validation Error", MessageBoxButtons.OKCancel, MessageBoxIcon.Warning);
                    txtUsername.Focus();
                }
                else if (!Username.Any(char.IsLower))
                {
                    MessageBox.Show("Please Username should contain one Lower Letter.", "Validation Error", MessageBoxButtons.OKCancel, MessageBoxIcon.Warning);
                    txtUsername.Focus();
                }
                else if (!Username.Any(char.IsDigit))
                {
                    MessageBox.Show("Please Username should contain Number.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    txtUsername.Focus();
                }

                else
                {
                    // To store data in SQL
                    UserModel UM = new UserModel();

                    UM._UserID = txtUserID.Text;
                    UM._FirstName = txtFirstName.Text;
                    UM._LastName = txtLastName.Text;
                    UM._UserName = txtUsername.Text;
                    UM._Email = txtEmail.Text;
                    UM._Password = txtPassword.Text;
                    UM._Height = Convert.ToDecimal(txtHeight.Text);
                    UM._Weight = Convert.ToDecimal(txtWeight.Text);
                    UM._Age = Convert.ToInt32(txtAge.Text);



                    string Gender;

                    if (rdoMale.Checked == true)
                    {
                        Gender = "Male";
                    }
                    else
                    {
                        Gender = "Female";
                    }

                    UM._Gender = Gender;

                    objUser.Insert(UM._UserID, UM._FirstName, UM._LastName, UM._UserName, UM._Email, UM._Password, UM._Height, UM._Weight, UM._Age, Gender);
                    MessageBox.Show("Sucessfully saved!", "User Register", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    txtUserID.Text = getAutoID();
                    Clear();
                }
            }
            catch (Exception)
            {
                MessageBox.Show("Something went wrong.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
         }

        private void txtWeight_Enter(object sender, EventArgs e)
        {
            // To make placeholder
            if (txtWeight.Text == "000")
            {
                txtWeight.Text = "";
                txtWeight.ForeColor = Color.Black;
            }
        }

        private void txtWeight_Leave(object sender, EventArgs e)
        {
            // To make placeholder
            if (txtWeight.Text == "")
            {
                txtWeight.Text = "000";
                txtWeight.ForeColor = Color.Silver;

            }
        }

        private void txtAge_Enter(object sender, EventArgs e)
        {
            // To make placeholder
            if (txtAge.Text == "00")
            {
                txtAge.Text = "";
                txtAge.ForeColor = Color.Black;
            }
        }

        private void btnRegister_Leave(object sender, EventArgs e)
        {
            // To make placeholder
            if (txtAge.Text == "")
            {
                txtAge.Text = "00";
                txtAge.ForeColor = Color.Silver;

            }
        }

    }
}
