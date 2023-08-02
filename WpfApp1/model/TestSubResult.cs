using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WpfApp1.model
{
    public class TestSubResult
    {
        public string comment { get; set; }
        public string completedDate { get; set; }
        public string computerName { get; set; }
        public ShallowReference configuration { get; set; }
        public CustomTestField[] customFields { get; set; }
        public string displayName { get; set; }
        public int durationInMs { get; set; }
        public string errorMessage { get; set; }
        public int id { get; set; }
        public string lastUpdatedDate { get; set; }
        public string outcome { get; set; }
        public int parentId { get; set; }
        public ResultGroupType resultGroupType { get; set; }
        public int sequenceId { get; set; }
        public string stackTrace { get; set; }
        public string startedDate { get; set; }
        public TestSubResult[] subResults { get; set; }
        public TestCaseResultIdentifier testResult { get; set; }
        public string url { get; set; }

    }
}
