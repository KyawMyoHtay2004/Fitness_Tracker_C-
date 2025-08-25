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
    public partial class SearchDailyActivityDate : Form
    {
        // To connet to the DailyActivity_Record database table.
        Fitness_TrackerDataSet1TableAdapters.DailyActivity_RecordTableAdapter DA = new Fitness_TrackerDataSet1TableAdapters.DailyActivity_RecordTableAdapter();
        DataTable dtDailyActivity = new DataTable();
        
        public SearchDailyActivityDate()
        {
            InitializeComponent();
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            // To show User's DailyActivityData with Date
            dtDailyActivity = DA.SearchBy_DailyActivityDate(dtpDate.Text, UserLoginForm._UserName);
            dgvShowData.DataSource = dtDailyActivity;
            dgvShowData.Refresh();
        }

        private void btnShowAll_Click(object sender, EventArgs e)
        {
            // To show all User's DailyActivityData
            dtDailyActivity = DA.ShowAll_DailyActivityData(UserLoginForm._UserName);
            dgvShowData.DataSource = dtDailyActivity;
            dgvShowData.Refresh();
        }
    }
}
