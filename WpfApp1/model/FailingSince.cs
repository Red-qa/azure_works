using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WpfApp1.model
{
    public class FailingSince
    {
        public BuildReference build { get; set; }
        public string date { get; set; }
        public ReleaseReference release { get; set; }

    }
}
