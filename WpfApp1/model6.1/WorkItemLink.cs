using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WpfApp1.model6._1
{
    public class WorkItemLink
    {
        public string rel { get; set; }
        public WorkItemReference source { get; set; }
        public WorkItemReference target { get; set; }
    }
}
