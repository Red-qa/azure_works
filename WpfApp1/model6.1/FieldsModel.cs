using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;

namespace WpfApp1.model6._1
{
   public  class FieldsModel
    {
        [JsonProperty("System.State")]
        public string SystemState { get; set; }

        [JsonProperty("System.IterationPath")]
        public string SystemIterationPath { get; set; }

        [JsonProperty("System.Title")]
        public string SystemTitle { get; set; }

        [JsonProperty("System.CreatedBy")]
        public CreatedBy SystemCreatedBy { get; set; }

    }

   public class CreatedBy {
        [JsonProperty("displayName")]
        public string displayName { get; set; }

    }
}
