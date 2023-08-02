using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WpfApp1.model6._1
{
    public class RunStatistic
    {
        public int count { get; set; }
        public string outcome { get; set; }
        public TestResolutionState resolutionState { get; set; }
        public ResultMetadata resultMetadata { get; set; }
        public string state { get; set; }

    }
}
