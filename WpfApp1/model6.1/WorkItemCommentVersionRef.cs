using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WpfApp1.model6._1
{
    public class WorkItemCommentVersionRef
    {
        public int commentId { get;set;}
        public int createdInRevision { get;set;}
        public bool isDeleted { get;set;}
        public string text { get;set;}
        public string url { get;set;}
        public int version { get;set;}
    }
}
