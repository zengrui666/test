using Chart;
using Cowain_AutoMotion.Flow;
using Cowain_AutoMotion.Flow.Common;
using Cowain_AutoMotion.Flow.MESAndHIVE.Control;
using Cowain_AutoMotion.Flow.MySqlData;
using Cowain_Form.FormView;
using Cowain_Machine;
using Cowain_Machine.Flow;
using MotionBase;
using Newtonsoft.Json;
using Post;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using static Chart.ChartTime;
using static Cowain_AutoMotion.SQLSugarHelper;
using static Cowain_Machine.Flow.MErrorDefine;

namespace Cowain_AutoMotion
{
    public class PLCConnection:Base
    {
        //Thread thread;
        public SocketSever socketSever = new SocketSever();
        /// <summary>
        /// 将SN显示到Designer页面即Vendor页面
        /// </summary>
        //public static event Action<string> ShowLogintoSettingEvent;

        public PLCConnection(Base parent) : base(parent, false)
        {
            socketSever.ReceiveMessageEvent += work;

        }
        public void work(string msg, TcpClient tcpClient)
        {
            char[] c= msg.ToCharArray();
            for (int i = 0; i < c.Length/2; i++)
            {
                char a = c[2*i];
                c[2 * i] = c[2 * i + 1];
                c[2 * i + 1] = a;
            }
            string str = "";
            foreach (var item in c)
            {
                str = str + item;
            }
            //ShowLogintoSettingEvent(DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss:fff") + ":" + "从客户端" + tcpClient.Client.RemoteEndPoint.ToString() + "接收" + ":" + msg);
            LogAuto.SaveConnetLog("从客户端" + tcpClient.Client.RemoteEndPoint.ToString() + "接收" + ":" + str);
            if (str.Contains("ERR"))
            {
                string[] arrs = str.Split(',');
                if (MachineDataDefine.machineState.isConnectPLC)
                {
                    if (arrs[1].Contains("C-"))
                    {
                        Error pError = new Error(ref this.m_NowAddress, "外部流道气缸报警:" + arrs[2].Trim(), "", (int)MErrorCode.外部流道气缸报警);
                        pError.AddErrSloution("确定", 1);
                        pError.ErrorHappen(ref pError, Error.ErrorType.錯誤);
                    }
                    else if (arrs[1].Contains("F-"))
                    {
                        Error pError = new Error(ref this.m_NowAddress, "外部流道安全报警:" + arrs[2].Trim(), "", (int)MErrorCode.外部流道安全报警);
                        pError.AddErrSloution("确定", 1);
                        pError.ErrorHappen(ref pError, Error.ErrorType.錯誤);
                    }
                    else if (arrs[1].Contains("S-"))
                    {
                        Error pError = new Error(ref this.m_NowAddress, "外部流道传感器报警:" + arrs[2].Trim(), "", (int)MErrorCode.外部流道传感器报警);
                        pError.AddErrSloution("确定", 1);
                        pError.ErrorHappen(ref pError, Error.ErrorType.錯誤);
                    }
                }
                else
                {
                    string errCode = arrs[1];
                    string errMessage = arrs[2];
                    string errType = "";
                    if (arrs[1].Contains("C-"))
                    {
                        errCode = "C-00SSCY-01-01";
                        errMessage = "External Runner Cylinder Error";
                        errType = "Cylinder Error";
                    }
                    else if (arrs[1].Contains("F-"))
                    {
                        errCode = "F-00OOOO-01-01";
                        errMessage = "External Runner Safety Error";
                        errType = "Safety Error";
                    }
                    else if (arrs[1].Contains("S-"))
                    {
                        errCode = "S-00OOOO-01-01";
                        errMessage = "External Runner Sensor Error";
                        errType = "Sensor Error";
                    }
                    if (HIVEControl.GetInstance().HIVESendPLCMachinestate(5, errCode, errMessage, errType,DateTime.Now, false))
                    {
                        ChartTime.PLCrunStatus = MachineStatus.error_down;
                    }
                    
                }
               
                //Error pError = new Error(ref this.m_NowAddress, "外部流道报警:"+arrs[2].Trim(), "", (int)MErrorCode.急停);
                //pError.AddErrSloution("确定",1);
                //pError.ErrorHappen(ref pError, Error.ErrorType.錯誤);
                //LogAuto.Notify("急停被按下", (int)MachineStation.主监控, LogLevel.Alarm);
                //
                //HIVEControl.GetInstance().HIVESendMachineState(5, arrs[1], arrs[2].Trim(), "Safety Error", MachineDataDefine.m_CardID);
                //HIVEControl.GetInstance().HIVESendPLCMachinestate(5, arrs[1], arrs[2].Trim(), "", false);
            }
            //HIVEControl.GetInstance().HIVESendPLCMachinestate(5, "", "", "", false);
            //HIVEControl.GetInstance().HIVESendPLCMachinestate((int)ChartTime.runStatus, "", "", "", false);
        }
    }
}
