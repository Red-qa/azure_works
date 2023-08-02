using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WpfApp1.model6._1
{
    public class TestRunSubstate
    {
        public string abortedBySystem { get; set; }
        public string analyzed { get; set; }
        public string canceledByUser { get; set; }
        public string cancellationInProgress { get; set; }
        public string creatingEnvironment { get; set; }
        public string none { get; set; }
        public string pendingAnalysis { get; set; }
        public string runningTests { get; set; }
        public string timedOut { get; set; }

    }
}
