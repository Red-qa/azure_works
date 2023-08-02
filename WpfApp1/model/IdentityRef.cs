using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WpfApp1.model
{
    public class IdentityRef
    {
        public ReferenceLinks _links { get; set; }
        public string descriptor { get; set; }
        public string directoryAlias { get; set; }
        public string displayName { get; set; }
        public string id { get; set; }
        public string imageUrl { get; set; }
        public bool inactive { get; set; }
        public bool isAadIdentity { get; set; }
        public bool isContainer { get; set; }
        public bool isDeletedInOrigin { get; set; }
        public string profileUrl { get; set; }
        public string uniqueName { get; set; }
        public string url { get; set; }

    }
}
