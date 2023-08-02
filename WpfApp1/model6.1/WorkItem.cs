using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WpfApp1.model6._1
{
   public class WorkItem
    {
       public ReferenceLinks _links { get; set; }
       public WorkItemCommentVersionRef commentVersionRef { get; set; }
       public object fields { get; set; }
       public int id { get; set; }
       public WorkItemRelation[] relations { get; set; }
       public int rev { get; set; }
       public string url { get; set; }

    }
}
