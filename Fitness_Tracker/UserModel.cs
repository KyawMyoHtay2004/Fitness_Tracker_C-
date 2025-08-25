using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Fitness_Tracker
{
    class UserModel
    {
        private string UserID;

        public string _UserID
        {
            set { UserID = value; }     //data in
            get { return UserID; }      //data out
        }
        private string FirstName;

        public string _FirstName
        {
            get { return FirstName; }
            set { FirstName = value; }
        }
        private string LastName;

        public string _LastName
        {
            get { return LastName; }
            set { LastName = value; }
        }

        private string UserName;

        public string _UserName
        {
            get { return UserName; }
            set { UserName = value; }
        }

        private decimal Height;

        public decimal _Height
        {
            get { return Height; }
            set { Height = value; }
        }

        private decimal Weight;

        public decimal _Weight
        {
            get { return Weight; }
            set { Weight = value; }
        }

        private int Age;

        public int _Age
        {
            get { return Age; }
            set { Age = value; }
        }

        private string Password;

        public string _Password
        {
            get { return Password; }
            set { Password = value; }
        }

        private string Email;

        public string _Email
        {
            get { return Email; }
            set { Email = value; }
        }

        private string Gender;

        public string _Gender
        {
            get { return Gender; }
            set { Gender = value; }
        }
        private string GoalsID;

        public string _GoalsID
        {
            get { return GoalsID; }
            set { GoalsID = value; }
        }
        private decimal TargetCalories;

        public decimal _TargetCalories
        {
            get { return TargetCalories; }
            set { TargetCalories = value; }
        }
        private decimal TargetPound;

        public decimal _TargetPound
        {
            get { return TargetPound; }
            set { TargetPound = value; }
        }
        private decimal Duration;

        public decimal _Duration
        {
            get { return Duration; }
            set { Duration = value; }
        }

        private decimal MET;

        public decimal _MET
        {
            get { return MET; }
            set { MET = value; }
        }

        private string ActivityName;

        public string _ActivityName
        {
            get { return ActivityName; }
            set { ActivityName = value; }
        }

        private string ActivityID;

        public string _ActivityID
        {
            get { return ActivityID; }
            set { ActivityID = value; }
        }

        private string Speed;

        public string _Speed
        {
            get { return Speed; }
            set { Speed = value; }
        }

        private string DailyActivityID;

        public string _DailyActivityID
        {
            get { return DailyActivityID; }
            set { DailyActivityID = value; }
        }

        private DateTime ActivityDate;

        public DateTime _ActivityDate
        {
            get { return ActivityDate; }
            set { ActivityDate = value; }
        }

        private decimal TotalCalories;

        public decimal _TotalCalories
        {
            get { return TotalCalories; }
            set { TotalCalories = value; }
        }

        private decimal TotalPound;

        public decimal _TotalPound
        {
            get { return TotalPound; }
            set { TotalPound = value; }
        }

        private decimal Distance;

        public decimal _Distance
        {
            get { return Distance; }
            set { Distance = value; }
        }

        private decimal CalculatedCalories;

        public decimal _CalculatedCalories
        {
            get { return CalculatedCalories; }
            set { CalculatedCalories = value; }
        }

        private decimal CalculatedPound;

        public decimal _CalculatedPound
        {
            get { return CalculatedPound; }
            set { CalculatedPound = value; }
        }

        private string GoalsStatus;

        public string _GoalsStatus
        {
            get { return GoalsStatus; }
            set { GoalsStatus = value; }
        }
    }
}
