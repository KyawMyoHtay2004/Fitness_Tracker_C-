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
    public partial class DailyActivityRecord : Form
    {   
        // To link the daily activity reord form to the data set
        Fitness_TrackerDataSet1TableAdapters.ActivityRegistrationTableAdapter UserActivity = new Fitness_TrackerDataSet1TableAdapters.ActivityRegistrationTableAdapter();
        Fitness_TrackerDataSet1TableAdapters.DailyActivityRecordDetailsTableAdapter DailyActivityDetails = new Fitness_TrackerDataSet1TableAdapters.DailyActivityRecordDetailsTableAdapter();    
        Fitness_TrackerDataSet1TableAdapters.DailyActivity_RecordTableAdapter DailyActivity = new Fitness_TrackerDataSet1TableAdapters.DailyActivity_RecordTableAdapter();
        
        DataTable dtDailyActivity = new DataTable();

        DataTable dt = new DataTable();
        DataRow dr;

        public DailyActivityRecord()
        {
            InitializeComponent();
            txtDailyActivityID.Text = getAutoID(); // To show ID automatically
            setActivityName();

            GoalsSettings goal = new GoalsSettings();  
            goal.TargetCalories();

            txtTargetCalories.Text = Convert.ToString(GoalsSettings.Target_Calories); // To appear target calorie from the goals settings form
            txtTargetPound.Text = Convert.ToString(GoalsSettings.Target_Pound); // To appear target pound from the goals settings form

            dtDailyActivity = DailyActivity.GetData();

            txtWeight1.Text = UserLoginForm._Weight.ToString(); // To display the weight from the user login form
            txtUsername.Text = UserLoginForm._UserName; // To display the username from the user login form

            // Adding columns to the datagridview
            dt.Columns.Add("ActivityID", typeof(string));
            dt.Columns.Add("ActivityName", typeof(string));
            dt.Columns.Add("MET", typeof(string));
            dt.Columns.Add("Distance", typeof(string));
            dt.Columns.Add("Weight", typeof(string));
            dt.Columns.Add("Duration", typeof(string));
            dt.Columns.Add("CalculatedCalories", typeof(string));
            dt.Columns.Add("CalculatedPound", typeof(string));
        }

        private void setActivityName()
        {
            // To show the activities from the activity registration form in the combo box ActivityName
            dtDailyActivity = UserActivity.GetData();
            cboActivityName.Items.Add("Choose your Activity");
            cboActivityName.SelectedIndex = 0;
            
            for (int x = 0; x < dtDailyActivity.Rows.Count; x++)
            {
                // To show the activities from the activity registration form in cboActivityName.
                cboActivityName.Items.Add(dtDailyActivity.Rows[x][1].ToString());
            }
        }



        private String getAutoID()
        {
            // To show ID automatically
            DataTable dtTemp = DailyActivity.GetDataByDailyActivityID();
            int NoofRow = dtTemp.Rows.Count;

            if (NoofRow < 1)
            {
                return "DA-0001";
            }
            else
            {
                string OldID = dtTemp.Rows[0][0].ToString();        // DA-0001
                int OldNum = Convert.ToInt32(OldID.Substring(3));   // 1
                OldNum++;                                           // 1 + 1 = 2
                string NewID = "DA-" + OldNum.ToString("0000");
                return NewID;
            }
        }

        private void cboActivityName_SelectedIndexChanged(object sender, EventArgs e)
        {
            // When select an activity, to display the MET of that activity.
            DataTable dtDailyActivity = new DataTable();
            dtDailyActivity = UserActivity.GetDataByActivity_Name(cboActivityName.SelectedItem.ToString());

            for(int i = 0; i < dtDailyActivity.Rows.Count; i++)
            {
                txtActivityID.Text = dtDailyActivity.Rows[i][0].ToString();
                txtMET.Text = dtDailyActivity.Rows[i][2].ToString();
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            // Declare the variables for validation
            string Duration= txtDuration.Text;
            string Weight = txtWeight2.Text;
            try
            {
                // To display messagebox error if the validation is wrong
                if (cboActivityName.SelectedIndex == 0)
                {
                    MessageBox.Show("Please choose your Activity.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                } 
                else if (txtDuration.Text == "0.00")
                {
                    MessageBox.Show("Please enter your Duration.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    txtDuration.Focus();
                }
                else if (txtWeight2.Text == "00.00")
                {
                    MessageBox.Show("Please enter your Weight.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    txtWeight2.Focus();
                }
                else if (!Duration.Any(char.IsDigit))
                {
                    MessageBox.Show("Please Target Calories should be Number.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    txtTargetCalories.Focus();
                }
                else if (!Weight.Any(char.IsDigit))
                {
                    MessageBox.Show("Please Target Pound should be Number.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    txtTargetPound.Focus();
                }
                else
                {
                    string searchValue = txtActivityID.Text;
                    bool isRowExist = false;

                    foreach (DataGridViewRow row in dgvActivityDetails.Rows)
                    {
                        if (row.Cells[0].Value != null && row.Cells[0].Value.ToString().Equals(searchValue))
                        {
                            isRowExist = true;
                            break;
                        }
                    }

                    if (isRowExist) //check it true?
                    {
                        MessageBox.Show("Activity Already Exist.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                    else
                    {
                        // To insert data to the Datagridview
                        decimal MET = Convert.ToDecimal(txtMET.Text);
                        decimal weight = Convert.ToDecimal(txtWeight2.Text);
                        decimal duration = Convert.ToDecimal(txtDuration.Text);
                        

                        decimal calculatedCalories = MET * weight * duration; // To calculate Calories

                        txtCalculatedCalories.Text = calculatedCalories.ToString();

                        dr = dt.NewRow();
                        dr["ActivityID"] = txtActivityID.Text;
                        dr["ActivityName"] = cboActivityName.SelectedItem.ToString();
                        dr["MET"] = txtMET.Text;
                        dr["Distance"] = txtDistance.Text;
                        dr["Weight"] = txtWeight2.Text;
                        dr["Duration"] = txtDuration.Text;
                        dr["CalculatedCalories"] = Convert.ToDecimal(txtMET.Text) * Convert.ToDecimal(txtWeight2.Text) * Convert.ToDecimal(txtDuration.Text);
                        dr["CalculatedPound"] = Convert.ToDecimal(txtCalculatedCalories.Text) / 3500;
                        
                        dt.Rows.Add(dr);
                        dgvActivityDetails.DataSource = dt;
                        
                        CalculateTotalCalories();

                        CalculateTotalPound();

                        cboActivityName.SelectedIndex = 0;
                        txtMET.Clear();
                        txtDistance.Clear();
                        txtWeight2.Clear();
                        txtDuration.Clear();
                    }
                }
            }
            catch (Exception)
            {
                MessageBox.Show("Something went wrong.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void CalculateTotalPound()
        {
            ///Calculate TotalPound---------------------
            decimal TotalPound = 0;

            foreach (DataGridViewRow row in dgvActivityDetails.Rows)
            {
                decimal amount;
                if (decimal.TryParse(row.Cells["CalculatedPound"].Value.ToString(), out amount))
                {
                    TotalPound += amount;
                }
            }
                txtTotalPound.Text = TotalPound.ToString();
            }
        private void CalculateTotalCalories()
        {

            //Calculate TotalCalories-----------------
            decimal TotalCalories = 0;

            foreach (DataGridViewRow row in dgvActivityDetails.Rows)
            {
                decimal amount;
                if (decimal.TryParse(row.Cells["CalculatedCalories"].Value.ToString(), out amount))
                {
                    TotalCalories += amount;
                }
            }
            txtTotalCalories.Text = TotalCalories.ToString();
            ///--------------------------------------------------------------------------
        }

        private void btnRemove_Click(object sender, EventArgs e)
        {
            if (dgvActivityDetails.SelectedRows.Count > 0) //Check of any row is Selected
            {
                int rowIndex = dgvActivityDetails.SelectedRows[0].Index; //Get the index of the selected row   
                dgvActivityDetails.Rows.RemoveAt(rowIndex); //Remove the row from the Datagridview

                CalculateTotalCalories();
                CalculateTotalPound();
            }
            else
            {
                MessageBox.Show("Please select a row to remove.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnSubmit_Click(object sender, EventArgs e)
        {
            decimal TargetCalories = Convert.ToDecimal(txtTargetCalories.Text);
            decimal TotalCalories = Convert.ToDecimal(txtTotalCalories.Text);

            // To insert data to the SQL database
            UserModel UM = new UserModel();

            if (TargetCalories > TotalCalories)
            {
                txtGoalsStatus.Text = "No";
            }

            else
            {
                txtGoalsStatus.Text = "Yes";
            }
            try
            {
                UM._DailyActivityID = txtDailyActivityID.Text;
                UM._UserName = UserLoginForm._UserName;
                UM._Weight = UserLoginForm._Weight;
                UM._TargetCalories = Convert.ToDecimal(txtTargetCalories.Text);
                UM._TargetPound = Convert.ToDecimal(txtTargetPound.Text);
                UM._TotalCalories = Convert.ToDecimal(txtTotalCalories.Text);
                UM._TotalPound = Convert.ToDecimal(txtTotalPound.Text);
                UM._ActivityDate = DateTime.Parse(dtpActivityDate.Text);
                UM._GoalsStatus = txtGoalsStatus.Text;


                DailyActivity.Insert(UM._DailyActivityID, UM._UserName, UM._Weight, UM._TargetCalories, UM._TargetPound, Convert.ToDecimal(txtTotalCalories.Text), Convert.ToDecimal(txtTotalPound.Text), DateTime.Parse(dtpActivityDate.Text), UM._GoalsStatus);

                for (int i = 0; i < dgvActivityDetails.Rows.Count; i++)
                {
                    string ActivityID = dgvActivityDetails.Rows[i].Cells[0].Value.ToString();
                    string DailyActivityName = dgvActivityDetails.Rows[i].Cells[1].Value.ToString();
                    string MET = dgvActivityDetails.Rows[i].Cells[2].Value.ToString();
                    string Distance = dgvActivityDetails.Rows[i].Cells[3].Value.ToString();
                    string Weight = dgvActivityDetails.Rows[i].Cells[4].Value.ToString();
                    string Duration = dgvActivityDetails.Rows[i].Cells[5].Value.ToString();
                    string CalculatedCalories = dgvActivityDetails.Rows[i].Cells[6].Value.ToString();
                    string CalculatedPound = dgvActivityDetails.Rows[i].Cells[7].Value.ToString();

                    UM._ActivityID = ActivityID;
                    UM._DailyActivityID = txtDailyActivityID.Text;
                    UM._MET = Convert.ToDecimal(MET);
                    UM._Distance = Convert.ToDecimal(Distance);
                    UM._Weight = Convert.ToDecimal(Weight);
                    UM._Duration = Convert.ToDecimal(Duration);
                    UM._CalculatedCalories = Convert.ToDecimal(CalculatedCalories);
                    UM._CalculatedPound = Convert.ToDecimal(CalculatedPound);

                    DailyActivityDetails.Insert(UM._ActivityID, UM._DailyActivityID, UM._MET, UM._Distance, UM._Duration, UM._Weight, UM._CalculatedCalories, UM._CalculatedPound);
                }

                decimal TargetCalories1 = Convert.ToDecimal(txtTargetCalories.Text);
                decimal TotalCalories1 = Convert.ToDecimal(txtTotalCalories.Text);

                if (TargetCalories1 > TotalCalories1)
                {
                    MessageBox.Show("TargetCalories:" + TargetCalories + "\nTotalCalories:" + TotalCalories + "\n\nYour Activity today did not meet the Target Calories. Try to do better next time.", "Daily Activity", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    txtDailyActivityID.Text = getAutoID();
                    txtTotalCalories.Clear();
                    txtTotalPound.Clear();
                    this.Hide();
                }

                else
                {
                    MessageBox.Show("TargetCalories:" + TargetCalories + "\nTotalCalories:" + TotalCalories + "\n\nYour Activity today has met the Target Calories. Congratulation!!!", "Daily Activity", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    txtDailyActivityID.Text = getAutoID();
                    txtTotalCalories.Clear();
                    txtTotalPound.Clear();
                    this.Hide();
                }
            }
            catch
            {
                MessageBox.Show("Your Value is Out of Range", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void txtDistance_Enter(object sender, EventArgs e)
        {   
            // To make placeholder
            if (txtDistance.Text == "00.00")
            {
                txtDistance.Text = "";
                txtDistance.ForeColor = Color.Black;
            }
        }

        private void txtDistance_Leave(object sender, EventArgs e)
        {
            // To make placeholder
            if (txtDistance.Text == "")
            {
                txtDistance.Text = "00.00";
                txtDistance.ForeColor = Color.Silver;
            }
        }

        private void txtDuration_Enter(object sender, EventArgs e)
        {
            // To make placeholder
            if (txtDuration.Text == "0.00")
            {
                txtDuration.Text = "";
                txtDuration.ForeColor = Color.Black;
            }
        }

        private void txtDuration_Leave(object sender, EventArgs e)
        {
            // To make placeholder
            if (txtDuration.Text == "")
            {
                txtDuration.Text = "0.00";
                txtDuration.ForeColor = Color.Silver;
            }
        }

        private void txtWeight2_Enter(object sender, EventArgs e)
        {
            // To make placeholder
            if (txtWeight2.Text == "00.00")
            {
                txtWeight2.Text = "";
                txtWeight2.ForeColor = Color.Black;
            }
        }

        private void txtWeight2_Leave(object sender, EventArgs e)
        {
            // To make placeholder
            if (txtWeight2.Text == "")
            {
                txtWeight2.Text = "00.00";
                txtWeight2.ForeColor = Color.Silver;
            }
        }
    }
}
