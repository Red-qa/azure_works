using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WpfApp1.model
{
    public class TestIterationDetailsModel
    {
        public TestActionResultModel[] actionResults { get; set; }
        public TestCaseResultAttachmentModel[] attachments { get; set; }
        public string comment { get; set; }
        public string completedDate { get; set; }
        public long durationInMs { get; set; }
        public string errorMessage { get; set; }
        public int id { get; set; }
        public string outcome { get; set; }
        public TestResultParameterModel[] parameters { get; set; }
        public string startedDate { get; set; }
        public string url { get; set; }

    }
}
