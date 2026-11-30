using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cowain_AutoMotion.Flow.Hive
{
    public class HiveMachineState
    {
        public int machine_state;
        public string state_change_time;
        public Dictionary<string, object> data;
    }
}
