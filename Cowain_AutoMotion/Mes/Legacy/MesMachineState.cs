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
    public class MesMachineState
    {
        //public string uniqueID= MachineDataDefine.MachineCfgS.StrStationName+"_"+DateTime.Now.ToString("yyyyMMddHHmmssfff");
        public string uniqueID = MachineDataDefine.settingData.Station + "_" + DateTime.Now.ToString("yyyyMMddHHmmssfff");
        public string terminal_Name = MESDataDefine.MESLXData.terminalName;
        public string machine_Name = MachineDataDefine.settingData.Station;         //MachineDataDefine.MachineCfgS.StrStationName;
        public string machine_State = "";
        public string state_Change_Time = "";
        public string message = "";
        public string code = "";
        public string serverity = "";
        public string occurrence_Time = "";
        public string resolved_Time = "";
        public string vendor = "COWAIN";
        public string uid = "";
        public string pdline_name = MachineDataDefine.settingData.Line;
        public ErrData data=new ErrData();
    }
    public class ErrData
    {
        public string sW_Version = MESDataDefine.MESLXData.SW_Version;
        public string sequence = "0";
        public string code = "";
        public string error_Detail = "";
        public string mS_SHA1 = HIVEDataDefine.Get_SHA1(MachineDataDefine.hashKey.MS_SHA1_Path);
        public string vS_SHA1 = HIVEDataDefine.Get_SHA1(MachineDataDefine.hashKey.VS_SHA1_Path);
        public string cD_SHA1 = "";
    }
}


