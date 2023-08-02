using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WpfApp1.model6._1
{
    public class PipelineReference
    {
        public JobReference jobReference { get; set; }
        public PhaseReference phaseReference { get; set; }
        public int pipelineId { get; set; }
        public StageReference stageReference { get; set; }

    }
}
