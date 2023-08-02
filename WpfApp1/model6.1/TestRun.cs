using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;
using WpfApp1.model;

namespace WpfApp1.model6._1
{
    class TestRun : INotifyPropertyChanged
    {
        public ShallowReference build { get; set; }
        public BuildConfiguration buildConfiguration { get; set; }
        public string comment { get; set; }
        public string completedDate { get; set; }
        public string controller { get; set; }
        public string createdDate { get; set; }
        public CustomTestField[] customFields { get; set; }
        public string dropLocation { get; set; }
        public ShallowReference dtlAutEnvironment { get; set; }
        public ShallowReference dtlEnvironment { get; set; }
        public DtlEnvironmentDetails dtlEnvironmentCreationDetails { get; set; }
        public string dueDate { get; set; }
        public string errorMessage { get; set; }
        public RunFilter filter { get; set; }
        public int id { get; set; }

        public int incompleteTests { get; set; }
        public bool isAutomated { get; set; }
        public string iteration { get; set; }
        public IdentityRef lastUpdatedBy { get; set; }
        public string lastUpdatedDate { get; set; }
        public string name { get; set; }
        public int notApplicableTests { get; set; }
        public IdentityRef owner { get; set; }
        public int passedTests { get; set; }
        public string phase { get; set; }
        public PipelineReference pipelineReference { get; set; }
        public ShallowReference plan { get; set; }
        public string postProcessState { get; set; }
        public ShallowReference project { get; set; }
        public ReleaseReference release { get; set; }
        public string releaseEnvironmentUri { get; set; }
        public string releaseUri { get; set; }
        public int revision { get; set; }
        public RunStatistic[] runStatistics { get; set; }
        public string startedDate { get; set; }
        public string state { get; set; }
        public TestRunSubstate substate { get; set; }
        public TestTag[] tags { get; set; }
        public TestEnvironment testEnvironment { get; set; }
        public int testMessageLogId { get; set; }
        public ShallowReference testSettings { get; set; }
        public int totalTests { get; set; }
        public int unanalyzedTests { get; set; }
        public string url { get; set; }
        public string webAccessUrl { get; set; }
        private void OnPropertyChanged([CallerMemberName] string prop = "")
        {
            if (PropertyChanged != null)
                PropertyChanged(this, new PropertyChangedEventArgs(prop));
        }
        public event PropertyChangedEventHandler PropertyChanged;
    }
}
