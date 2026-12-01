using Cowain_AutoMotion.UI;
using Cowain_AutoMotion.Machine;
using Cowain_AutoMotion.Mes;
using Cowain_AutoMotion.Infrastructure;
using Cowain_AutoMotion.Shared;
using Chart;
using MotionBase;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using static Chart.ChartTime;
using static Cowain_AutoMotion.Infrastructure.SQLSugarHelper;
using static Cowain_AutoMotion.Machine.MErrorDefine;

namespace Cowain_AutoMotion.Infrastructure
{
    public class CacheConnection
    {
        //Thread thread;
        public SocketSever socketSever = new SocketSever();
        /// <summary>
        /// 将SN显示到Designer页面即Vendor页面
        /// </summary>
        public static event Action<string> ShowLogintoSettingEvent;

        public CacheConnection()
        {
            socketSever.ReceiveMessageEvent += work;

        }
        public void work(string msg, TcpClient tcpClient)
        {
            ShowLogintoSettingEvent(DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss:fff") + ":" + "从客户端" + tcpClient.Client.RemoteEndPoint.ToString() + "接收" + ":" + msg);
            LogAuto.SaveConnetLog("从客户端" + tcpClient.Client.RemoteEndPoint.ToString() + "接收" + ":" + msg);
            if (msg.Contains("Request_Work"))//接收客户端点胶请求  Request_Work,UCID（载具码和SN）
            {
                string sss = "";
                try
                {
                    //接收到820请求信号查询未进站表是否有超时SN,有超时删掉
                    SNCheckOpentime();
                    //读取未进站数据库里有多少个数据
                    int NoSNCount = NoEndGetListCount();//2
                                                        //读取已进站数据库里有多少个数据
                    int SNCount = GetListCount();//1
                    int CountSum = NoSNCount + SNCount;
                    
                    if (CountSum < MachineDataDefine.machineState.NoEnter&& ChartTime.runStatus != MachineStatus.error_down&& MachineDataDefine.isOkSCUD==1)//进到850里和在流道上的总数与界面设置的允许未进站数据（可缓存的总数）对比小于
                    {
                        string[] str = msg.Split(',');
                        string UCSNID = str[1] + "," + str[2];
                        int a = 0;
                        //回复可点胶并且记录到数据库
                        NoEnterHolderCaChe noholderCaChe = new NoEnterHolderCaChe();
                        noholderCaChe.UCID = str[1];
                        noholderCaChe.SN = str[2];
                        noholderCaChe.GlueTime = DateTime.Now;
                        if (MySqlSQLSugar.mDb.Queryable<NoEnterHolderCaChe>().Where(t => t.SN == noholderCaChe.SN).First() == null)
                        {
                            a = MySqlSQLSugar.mDb.Insertable(noholderCaChe).ExecuteCommand();
                        }
                        else
                        {
                            a = MySqlSQLSugar.mDb.Updateable(noholderCaChe).ExecuteCommand();
                        }

                        if (a > 0)
                        {
                            sss = UCSNID + ",OK";
                        }
                        else
                        {
                            sss = UCSNID + ",NG";
                        }
                        

                    }
                    else
                    {
                        string[] str = msg.Split(',');
                        string UCSNID = str[1] + "," + str[2];
                        //回复是否点胶  UCID
                        sss = UCSNID + ",NG";
                    }
                }
                catch (Exception ex)
                {
                    sss = "NG";
                    LogAuto.SaveConnetLog("异常记录：" + ex.Message.ToString());
                }
                socketSever.Send(sss, tcpClient);
                ShowLogintoSettingEvent(DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss:fff") + ":" + "给客户端" + tcpClient.Client.RemoteEndPoint.ToString() + "发送:" + sss);
                LogAuto.SaveConnetLog("给客户端" + tcpClient.Client.RemoteEndPoint.ToString() + "发送:" + sss);
            }
            if (msg.Contains("DJ|"))//接收客户端点胶请求  Request_Work,UCID（载具码和SN）
            {
                string str = "";
                string[] msgs = msg.Split('|');
                try
                {
                    NoEnterHolderCaChe noholderCaChe = new NoEnterHolderCaChe();
                    noholderCaChe = JsonConvert.DeserializeAnonymousType<NoEnterHolderCaChe>(msgs[1], noholderCaChe);
                    //DateTime time = noholderCaChe.GlueTime;
                    int a=MySqlSQLSugar.mDb.Updateable(noholderCaChe).ExecuteCommand();
                    if (a>0)
                    {
                        str = noholderCaChe.UCID + ",Information_Received";
                    }
                    else
                    {
                        str = noholderCaChe.UCID + ",Information_Received_Error";
                    }
                    
                }
                catch (Exception ex)
                {
                    str = "Information_Received_Error";
                    LogAuto.SaveConnetLog("异常记录：" + ex.Message.ToString());
                }
                //  TCP服务器答复
                socketSever.Send(str, tcpClient);
                ShowLogintoSettingEvent(DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss:fff") + ":" + "给客户端" + tcpClient.Client.RemoteEndPoint.ToString() + "发送:" + str);
                LogAuto.SaveConnetLog("给客户端" + tcpClient.Client.RemoteEndPoint.ToString() + "发送:" + str);
            }
            if (msg.Contains("Clear"))
            {
                string[] ucid = msg.Split(',');
                bool b = false;
                string finished = "";
                try
                {
                    //MySqlSQLSugar.mDb.Deleteable<NoEnterHolderCaChe>().Where(t=>t.SN== ucid[4]).ExecuteCommand();
                    b = MySqlSQLSugar.mDb.Deleteable<NoEnterHolderCaChe>(new NoEnterHolderCaChe { SN = ucid[4] }).ExecuteCommandHasChange();
                }
                catch (Exception ex)
                {
                    LogAuto.SaveConnetLog("异常记录："+ex.Message.ToString());
                }
                if (b)
                {
                    //清除数据库成功回复清除完成 
                    finished = msg.Replace("Clear", "Clear_Finished");
                }
                else
                {
                    //清除数据库失败回复清除失败
                    finished = msg.Replace("Clear", "Clear_Failed");
                 }
                socketSever.Send(finished, tcpClient);
                ShowLogintoSettingEvent(DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss:fff") + ":" + "给客户端" + tcpClient.Client.RemoteEndPoint.ToString() + "发送:" + finished);
                LogAuto.SaveConnetLog("给客户端" + tcpClient.Client.RemoteEndPoint.ToString() + "发送:" + finished);
            }
        }


        /// <summary>
        /// 删除超时的未进站产品
        /// </summary>
        /// <returns></returns>
        public void SNCheckOpentime()
        {
            List<NoEnterHolderCaChe> noEnterHolderCaChes = MySqlSQLSugar.mDb.Queryable<NoEnterHolderCaChe>().ToList();
            foreach (NoEnterHolderCaChe item in noEnterHolderCaChes)
            {
                DateTime s = item.GlueTime;
                DateTime d = DateTime.Now;
                if ((d - s).TotalSeconds > MachineDataDefine.machineState.DeleteTime)
                {
                    MySqlSQLSugar.mDb.Deleteable<NoEnterHolderCaChe>(new NoEnterHolderCaChe { SN = item.SN }).ExecuteCommandHasChange();
                }
            }
        }
        /// <summary>
        /// 读取已进站数据库里有多少个数据
        /// </summary>
        /// <returns></returns>
        public int GetListCount()
        {
            return MySqlSQLSugar.mDb.Queryable<HolderCaChe>().Count();
        }
        /// <summary>
        /// 读取未进站数据库里有多少个数据
        /// </summary>
        /// <returns></returns>
        public int NoEndGetListCount()
        {
            return MySqlSQLSugar.mDb.Queryable<NoEnterHolderCaChe>().Count();
        }
    }
}
