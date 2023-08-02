using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WpfApp1.model
{
    public class TestResultParameterModel
    {
        public string actionPath { get; set; }
        public int iterationId { get; set; }
        public string parameterName { get; set; }
        public string stepIdentifier { get; set; }
        public string url { get; set; }
        public string value { get; set; }

    }
}
