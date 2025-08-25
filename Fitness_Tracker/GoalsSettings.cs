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
    public partial class GoalsSettings : Form
    {
        // link to the dataset to get ID automatically and insert goals data into SQL
        Fitness_TrackerDataSet1TableAdapters.Goals_TableTableAdapter UserGoals = new Fitness_TrackerDataSet1TableAdapters.Goals_TableTableAdapter();
        DataTable dtUserGoals = new DataTable();
        DataTable dbUserGoals = new DataTable();

        public static decimal Target_Calories,Target_Pound; // Declare the variable to carry Target Calories, Target Pound data
        public string UserID { get; set; } // To display only one user's data in the datagridview

        public GoalsSettings()
        {
            InitializeComponent();
            dgvGoalsShowData.DataSourceChanged += dgvGoalsShowData_DataSourceChanged; 

            txtGoalsID.Text = getAutoID();

            string UserID = UserLoginForm._UserID;
            dbUserGoals = UserGoals.GetDataByUserGoals2(UserID);// To display a user's goals data in the datagridview.

            dgvGoalsShowData.DataSource = dbUserGoals;
            dgvGoalsShowData.Refresh();

            btnUpdate.Enabled = false;
            btnDelete.Enabled = false;
            
            txtUsername.Text = UserLoginForm._UserName;
        }

        private void dgvGoalsShowData_DataSourceChanged(object sender, EventArgs e)
        {
            // For the user to add only one goal
            if (dgvGoalsShowData.Rows.Count > 1)
            {
                btnSave.Enabled = false; // Disable Save
                btnClear.Enabled = false; // Disable Clear
            }
            else
            {
                btnSave.Enabled = true; // Enable Save
                btnClear.Enabled = true; // Enable Clear
            }
        }

        public void TargetCalories()
        {
            // To display a user's target calorie and target pound on the daily activity record form
            string UserID = UserLoginForm._UserID;
            dtUserGoals = UserGoals.GetDataByUserGoals(UserID);

            if (dtUserGoals.Rows.Count == 1)
            {
                Target_Calories = Convert.ToDecimal(dtUserGoals.Rows[0]["TargetCalories(Day)"]);
                Target_Pound = Convert.ToDecimal(dtUserGoals.Rows[0]["TargetPound(Month)"]);
                     
            }
            else
            {
                Target_Calories = 0;
                Target_Pound = 0;
            }
        }

        private String getAutoID()
        {
            // To display the ID automatically
            DataTable dtTemp = UserGoals.GetDataByGoalsID();
            int NoofRow = dtTemp.Rows.Count;

            if (NoofRow < 1)
            {
                return "G-0001";
            }
            else
            {
                string OldID = dtTemp.Rows[0][0].ToString();        // G-0001
                int OldNum = Convert.ToInt32(OldID.Substring(3));   // 1
                OldNum++;                                           // 1 + 1 = 2
                string NewID = "G-" + OldNum.ToString("0000");
                return NewID;
            }
        }
        private void Clear()
        {
            txtTargetCalories.Clear();
            txtTargetPound.Clear();
            dgvGoalsShowData.Refresh();
            dgvGoalsShowData.Refresh();
            txtGoalsID.Text = getAutoID();
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            Clear();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            // Declare the variables to display the messageboxes if the target calorie and target pound validation is incorrect.
            string TargetCalories = txtTargetCalories.Text;
            string TargetPound = txtTargetPound.Text;

            try
                // To show the messagebox if the validation is wrong
            {
                if (txtTargetCalories.Text == "")
            {
                MessageBox.Show("Please enter your Target Calories.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtTargetCalories.Focus();
            }
                else if (txtTargetPound.Text == "")
            {
                MessageBox.Show("Please enter your Target Pound.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtTargetPound.Focus();
            }
                else if (!TargetCalories.Any(char.IsDigit))
            {
                MessageBox.Show("Please Target Calories should be Number.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtTargetCalories.Focus();
            }
                else if (!TargetPound.Any(char.IsDigit))
            {
                MessageBox.Show("Please Target Pound should be Number.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtTargetPound.Focus();
            }
                else if (TargetCalories.Length > 4)
            {
                MessageBox.Show("Please Target Calories should be 4 integers and 2 decimals.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtTargetCalories.Focus();
            }           
                else if (TargetPound.Length > 4)
            {
                MessageBox.Show("Please Target Pound should be 4 integers and 2 decimals.","Validation Error",MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtTargetPound.Focus();
            }
                else
                    // To insert the data to the SQL database.
            {
                UserModel UM = new UserModel();

                UM._UserID = UserLoginForm._UserID;
                UM._GoalsID = txtGoalsID.Text;
                UM._TargetCalories = Convert.ToDecimal(txtTargetCalories.Text);
                UM._TargetPound = Convert.ToDecimal(txtTargetPound.Text);

                UserGoals.Insert(UM._GoalsID, UM._TargetCalories,UM._TargetPound,UM._UserID);
                MessageBox.Show("Sucessfully saved! Now let's calculate your Activity.", "User Goals", MessageBoxButtons.OK, MessageBoxIcon.Information);

                dgvGoalsShowData.Refresh();
                
                Clear();

                
            }
        }
    
            catch (Exception)
            {
                MessageBox.Show("Something went wrong.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
}


        private void dgvGoalsShowData_CellMouseClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            try
            {
                // To edit and delete goals
                DataGridViewRow row = this.dgvGoalsShowData.Rows[e.RowIndex];
                txtGoalsID.Text = row.Cells[0].Value.ToString();
                txtTargetCalories.Text = row.Cells[1].Value.ToString();
                txtTargetPound.Text = row.Cells[2].Value.ToString();

                btnUpdate.Enabled = true;
                btnDelete.Enabled = true;
                btnSave.Enabled = false;
            }
            catch (Exception)
            {
                MessageBox.Show("Something went wrong.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            try
                // To update goals
            {
                UserGoals.UpdateUserGoals(txtGoalsID.Text, Convert.ToDecimal(txtTargetCalories.Text), Convert.ToDecimal(txtTargetPound.Text));

                MessageBox.Show("Sucessfully Update!", "Goals Settings", MessageBoxButtons.OK, MessageBoxIcon.Information);


                dgvGoalsShowData.DataSource = UserGoals.GetDataByUserGoals2(UserID);
                dgvGoalsShowData.Refresh();

                Clear();

                btnUpdate.Enabled = false;
                btnDelete.Enabled = false;
                btnSave.Enabled = true;
            }
            catch (Exception)
            {
                MessageBox.Show("Something went wrong.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            try
            {
                // To delete goals
                UserGoals.DeleteUserGoals(txtGoalsID.Text);
                MessageBox.Show("Successfully Deleted!", "Goals Settings", MessageBoxButtons.OK, MessageBoxIcon.Information);

                
                dgvGoalsShowData.DataSource = UserGoals.GetDataByUserGoals2(UserID);
                dgvGoalsShowData.Refresh();
               
                Clear();
                txtGoalsID.Text = getAutoID();

                btnUpdate.Enabled = false;
                btnDelete.Enabled = false;
                btnSave.Enabled = true;
            }
            catch (Exception)
            {
                MessageBox.Show("Something went wrong.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }
    }
}
