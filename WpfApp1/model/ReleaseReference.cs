using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WpfApp1.model
{
    public class ReleaseReference
    {
        public int attempt { get; set; }
        public string creationDate { get; set; }
        public int definitionId { get; set; }
        public string environmentCreationDate { get; set; }
        public int environmentDefinitionId { get; set; }
        public string environmentDefinitionName { get; set; }
        public int environmentId { get; set; }
        public string environmentName { get; set; }
        public int id { get; set; }
        public string name { get; set; }

    }
}
