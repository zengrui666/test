using Cowain_AutoMotion.UI;
using Cowain_AutoMotion.Machine;
using Cowain_AutoMotion.Mes;
using Cowain_AutoMotion.Infrastructure;
using Cowain_AutoMotion.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Cowain_AutoMotion.Machine
{
    public class LinkMachine
    {
        public BaseNettyTCPServer socketSever;
        public Dictionary<string, string> clientCount = new Dictionary<string, string>();

        /// <summary>
        /// 将SN显示到Designer页面即Vendor页面
        /// </summary>
        public static event Action<string> ShowLogintoSettingEvent;
        public LinkMachine()
        {
            socketSever = new BaseNettyTCPServer();
            socketSever.Start(MachineDataDefine.machineState.linkMachineServerPort, Encoding.Default);
            //设置上下线委托
            socketSever.SetDelegate_ONOFFStatus(OnOffStatusServer);
            //设置接收消息委托
            socketSever.SetDelegate_ReadMsg(ReadMsgServer);
            //设置发送消息委托
            socketSever.SetDelegate_SendMsg(SendMsgServer);
        }

        /// <summary>
        /// 接收消息
        /// </summary>
        public void ReadMsgServer(string ipStr, string msg)
        {
            try
            {
                ShowLogintoSettingEvent(DateTime.Now.ToString() + ":" + "[" + ipStr + "] [Read] " + msg);

                if (msg.Contains("Request_Work"))
                {
                }
                else
                {
                    socketSever.SendMsg(ipStr, "NG");
                }
            }
            catch (Exception ex)
            {
                ShowLogintoSettingEvent(ex.Message);
            }
        }

        public void ReadMsgClient(string ipStr, string msg)
        {
            ShowLogintoSettingEvent(DateTime.Now.ToString() + ":" + "[" + ipStr + "] [Read] " + msg);
        }

        /// <summary>
        /// 发送消息
        /// </summary>
        public void SendMsgServer(string ipStr, string msg)
        {
            ShowLogintoSettingEvent(DateTime.Now.ToString() + ":" + "[" + ipStr + "] [Send] " + msg);
        }

        /// <summary>
        /// 上下线
        /// </summary>
        public void OnOffStatusServer(string ipStr, bool status)
        {
            ShowLogintoSettingEvent(DateTime.Now.ToString() + ":" + "[" + ipStr + "客户端" + "]" + (status ? "上线" : "下线"));
            if (!clientCount.ContainsKey(ipStr))
            {
                if (status)
                {
                    clientCount.Add(ipStr,"上线");
                }
            }
            else
            {
                if (!status)
                {
                    clientCount.Remove(ipStr);
                }
            }
        }
    }
}
