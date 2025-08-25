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
    public partial class Activity_Registration : Form
    {
        // To link the dataset with the Activity Registration form
        Fitness_TrackerDataSet1TableAdapters.ActivityRegistrationTableAdapter UserActivity = new Fitness_TrackerDataSet1TableAdapters.ActivityRegistrationTableAdapter();
        DataTable dtUserActivity = new DataTable();
        public string UserID { get; set; }

        public Activity_Registration()
        {
            InitializeComponent();
            txtActivityID.Text = getAutoID(); // To display ID automatically

            string UserID = UserLoginForm._UserID;
            dtUserActivity = UserActivity.GetDataByUserActivity(UserID); // To display the activities of a single user in the datagridview
            dgvActivityShowData.DataSource = dtUserActivity;
            dgvActivityShowData.Refresh();

            btnUpdate.Enabled = false;
            btnDelete.Enabled = false;

            lblDisplay.Text = UserLoginForm._UserName;

        }

        private String getAutoID()
        {
            // To show ID automatically
            DataTable dtTemp = UserActivity.GetDataByActivityID();
            int NoofRow = dtTemp.Rows.Count;

            if (NoofRow < 1)
            {
                return "A-00001";
            }
            else
            {
                string OldID = dtTemp.Rows[0][0].ToString();        // A-00001
                int OldNum = Convert.ToInt32(OldID.Substring(2));   // 1
                OldNum++;                                           // 1 + 1 = 2
                string NewID = "A-" + OldNum.ToString("00000");
                return NewID;
            }
        }
        private void Clear()
        {
            txtMET.Clear();
            dgvActivityShowData.Refresh();
            txtActivityID.Text = getAutoID();
         }

        private void btnClear_Click(object sender, EventArgs e)
        {
            Clear();
        }

        private void btnRecord_Click(object sender, EventArgs e)
        {
            // Decalre the varibales to check for the validation error
            string MET = txtMET.Text;
            string ActivityName = txtActivityName.Text;

            try
            {
                // To display messagebox error if the validation is wrong
                if (txtActivityName.Text == "")
                {
                    MessageBox.Show("Please enter your Activity.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    txtActivityName.Focus();
                }
                else if (!ActivityName.Any(char.IsLetter))
                {
                    MessageBox.Show("Please Activity Name should be Letter.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    txtActivityName.Focus();
                }
                else if (txtMET.Text == "")
                {
                    MessageBox.Show("Please enter your MET.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    txtMET.Focus();
                }
                else if (!MET.Any(char.IsDigit))
                {
                    MessageBox.Show("Please MET should be Number.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    txtMET.Focus();
                }
                else if (MET.Length > 4)
                {
                    MessageBox.Show("Please MET Pound should be 4 integers and 2 decimals.", "Age Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    txtMET.Focus();
                }
                else
                {
                    // To insert data to the SQL database
                    UserModel UM = new UserModel();

                    UM._ActivityID = txtActivityID.Text;
                    UM._ActivityName = txtActivityName.Text;
                    UM._MET = Convert.ToDecimal(txtMET.Text);
                    UM._Speed = cboSpeed.Text;
                    UM._UserID = UserLoginForm._UserID;

                    UserActivity.Insert(UM._ActivityID, UM._ActivityName, UM._MET, UM._Speed, UM._UserID);
                    MessageBox.Show("Sucessfully saved!", "User Activity Registration", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    dgvActivityShowData.Refresh();

                    txtActivityID.Text = getAutoID();
                    Clear();

                }
            }

            catch (Exception)
            {
                MessageBox.Show("Something went wrong.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


        private void dgvActivityShowData_CellMouseClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            try
                // To update and delete activities
            {
                DataGridViewRow row = this.dgvActivityShowData.Rows[e.RowIndex];
                txtActivityID.Text = row.Cells[0].Value.ToString();
                txtActivityName.Text = row.Cells[1].Value.ToString();
                txtMET.Text = row.Cells[2].Value.ToString();
                cboSpeed.Text = row.Cells[3].Value.ToString();

                btnUpdate.Enabled = true;
                btnDelete.Enabled = true;
                btnRecord.Enabled = false;
            }

            catch (Exception)
            {
                MessageBox.Show("Something went wrong.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


        private void btnUpdate_Click(object sender, EventArgs e)
        {
            try
                // To update activies
            {
                UserActivity.UpdateUserActivity(txtActivityID.Text, txtActivityName.Text, Convert.ToDecimal(txtMET.Text), cboSpeed.Text);

                MessageBox.Show("Sucessfully Update!", "User Activity Registration", MessageBoxButtons.OK, MessageBoxIcon.Information);

                dgvActivityShowData.DataSource = UserActivity.GetDataByUserActivity(UserID);
                dgvActivityShowData.Refresh();
                txtActivityID.Text = getAutoID();

                Clear();

                btnUpdate.Enabled = false;
                btnDelete.Enabled = false;
                btnRecord.Enabled = true;
            }

            catch (Exception)
            {
                MessageBox.Show("Something went wrong.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            try
                // To delete activities.
            {
                UserActivity.DeleteUserActivity(txtActivityID.Text);
                MessageBox.Show("Successfully Deleted!", "User Activity Registration", MessageBoxButtons.OK, MessageBoxIcon.Information);

                dgvActivityShowData.DataSource = UserActivity.GetDataByUserActivity(UserID);
                dgvActivityShowData.Refresh();

                Clear();
                txtActivityID.Text = getAutoID();

                btnUpdate.Enabled = false;
                btnDelete.Enabled = false;
                btnRecord.Enabled = true;
            }

            catch (Exception)
            {
                MessageBox.Show("Something went wrong.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

     }
  }
