using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WpfApp1.model;

namespace WpfApp1.model6._1
{
    public class BuildConfiguration
    {
        public string branchName { get; set; }
        public int buildDefinitionId { get; set; }
        public string buildSystem { get; set; }
        public string creationDate { get; set; }
        public string flavor { get; set; }
        public int id { get; set; }
        public string number { get; set; }
        public string platform { get; set; }
        public ShallowReference project { get; set; }
        public string repositoryGuid { get; set; }
        public string repositoryType { get; set; }
        public string sourceVersion { get; set; }
        public string targetBranchName { get; set; }
        public string uri { get; set; }

    }
}
