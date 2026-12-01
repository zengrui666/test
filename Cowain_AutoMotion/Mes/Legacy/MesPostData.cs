using Cowain_AutoMotion.UI;
using Cowain_AutoMotion.Machine;
using Cowain_AutoMotion.Mes;
using Cowain_AutoMotion.Infrastructure;
using Cowain_AutoMotion.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cowain_AutoMotion.Mes
{
    public class MesPostData
    {
        public string empNo = "";
        public string terminalName = MESDataDefine.MESLXData.terminalName;
        public string serial_Number = "";
        public string machine = "";
        public string toolingNo = "";
        public string lotNo = "";
        public string kpsn = "";
        public string workOrder = "";
        public string cavity = "";
        public string testData = "";
        public string results = "";
        public string status = "";
        public string pCmd = "";
        public string defectCode = "";
    }
   

}
