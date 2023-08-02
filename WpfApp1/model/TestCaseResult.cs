using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;
using WpfApp1.model;

namespace WpfApp1
{
    public class TestCaseResult : INotifyPropertyChanged
    {
        public int afnStripId { get; set; }
        public ShallowReference area { get; set; }
        public ShallowReference[] associatedBugs { get; set; }
        public string automatedTestId { get; set; }
        public string automatedTestName { get; set; }
        public string automatedTestStorage { get; set; }
        public string automatedTestType { get; set; }
        public string automatedTestTypeId { get; set; }
        public ShallowReference build { get; set; }
        public BuildReference buildReference { get; set; }
        public string comment { get; set; }
        public string completedDate { get; set; }
        public string computerName { get; set; }
        public ShallowReference configuration { get; set; }
        public string createdDate { get; set; }
        public CustomTestField[] customFields { get; set; }
        public long durationInMs { get; set; }
        public string errorMessage { get; set; }
        public FailingSince failingSince { get; set; }
        public string failureType { get; set; }

        public int id { get; set; }

        public TestIterationDetailsModel[] iterationDetails { get; set; }
        public IdentityRef lastUpdatedBy { get; set; }
        public string lastUpdatedDate { get; set; }
        public string outcome { get; set; }
        public IdentityRef owner { get; set; }
        public int priority { get; set; }
        public ShallowReference project { get; set; }
        public ShallowReference release { get; set; }
        public ReleaseReference releaseReference { get; set; }
        public int resetCount { get; set; }
        public string resolutionState { get; set; }
        public int resolutionStateId { get; set; }
        public ResultGroupType resultGroupType { get; set; }
        public int revision { get; set; }
        public IdentityRef runBy { get; set; }
        public string stackTrace { get; set; }
        public string startedDate { get; set; }

       public string state { get; set; }
       
        public  TestSubResult[] subResults { get; set; }
        public  ShallowReference testCase { get; set; }
        public int testCaseReferenceId { get; set; }
        public int testCaseRevision { get; set; }

        public string testCaseTitle { get; set; }
        public  ShallowReference testPlan { get; set; }
        public  ShallowReference testPoint { get; set; }
        public  ShallowReference testRun { get; set; }
        public  ShallowReference testSuite { get; set; }
        public string url { get; set; }


        private void OnPropertyChanged([CallerMemberName] string prop = "")
        {
            if (PropertyChanged != null)
                PropertyChanged(this, new PropertyChangedEventArgs(prop));
        }

        public event PropertyChangedEventHandler PropertyChanged;
    }
}
