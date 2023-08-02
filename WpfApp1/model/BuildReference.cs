using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WpfApp1.model
{
    public class BuildReference
    {
        public string branchName { get; set; }
        public string buildSystem { get; set; }
        public int definitionId { get; set; }
        public int id { get; set; }
        public string number { get; set; }
        public string repositoryId { get; set; }
        public string uri { get; set; }

    }
}
