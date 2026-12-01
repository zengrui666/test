using Cowain_AutoMotion.UI;
using Cowain_AutoMotion.Machine;
using Cowain_AutoMotion.Mes;
using Cowain_AutoMotion.Infrastructure;
using Cowain_AutoMotion.Shared;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using System.Timers;
using static Cowain_AutoMotion.Mes.MESAndHIVEType;

namespace Cowain_AutoMotion.Mes
{
    /// <summary>
    /// ICT PDCA读内码流程
    /// </summary>
    public class PDCAFlow_PDCAReadCode : MESFlowBase
    {
        /// <summary>
        /// 构造方法
        /// 同步执行父类构造
        /// </summary>
        /// <param name="mesRequest">MES请求类</param>
        public PDCAFlow_PDCAReadCode(HTTPRequest mesRequest) : base()
        {
            this.httpRequest = mesRequest;

            //初始化定时器
            tmDelay = new Timer();
            tmDelay.Elapsed += new System.Timers.ElapsedEventHandler(OnTimedEvent_DelayTimeOut);
        }

        /// <summary>
        /// MES步骤
        /// </summary>
        public enum MESStep
        {
            开始PDCA读内码,
            建立PDCA连接,
            发送PDCA数据,
            接受PDCA数据,
            待命,
        }

        //流程执行结果
        public MESFlowResult mesFlowResult;
        //MES请求类
        HTTPRequest httpRequest;
        //当前运行步骤
        public MESStep mesStep=MESStep.待命;
        //用于步骤中的定时器
        System.Timers.Timer tmDelay;
        private void OnTimedEvent_DelayTimeOut(object source, System.Timers.ElapsedEventArgs e) { tmDelay.Enabled = false; }
        
        /// <summary>
        /// 启动流程
        /// </summary>
        public void Action(Dictionary<string, string> parameters)
        {
            //更新参数
            this.parameters = parameters;
            //初始化流程执行结果
            mesFlowResult = new MESFlowResult(运行阶段.PDCA_读内码流程, parameters);
            //初始化步骤
            mesStep = MESStep.开始PDCA读内码;
        }

        /// <summary>
        /// 判断流程是否执行完成
        /// </summary>
        override public bool IsIdle()
        {
            return mesStep == MESStep.待命;
        }

        /// <summary>
        /// 循环执行步骤
        /// </summary>
        override public void StepLoop()
        {
            switch (mesStep)
            {
                case MESStep.开始PDCA读内码:
                    {
                        mesStep = MESStep.建立PDCA连接;
                    }
                    break;
                case MESStep.建立PDCA连接:
                    {
                        string[] ipAndPort = httpRequest.RequestDataMap[parameters["接口文件"]].url.Split(':');
                        string ipStr = ipAndPort[0].Trim();
                        int port = int.Parse(ipAndPort[1].Trim());
                        if (PDCAClient==null)
                        {
                            //创建TCPClient连接
                            PDCAClient = new BaseNettyTCPClient();
                            PDCAClient.key = "ReadCode";
                            //设置接收消息委托
                            PDCAClient.SetDelegate_ReadMsg(PDCA_ReadMsg);
                            //启动客户端链接
                            bool temp = PDCAClient.Start(ipStr.Trim(), port, true, Encoding.Default);
                            if (temp)
                            {
                                //延时100毫秒后再发送消息
                                System.Threading.Thread.Sleep(100);
                                mesStep = MESStep.发送PDCA数据;
                                break;
                            }
                            else
                            {
                                //设置流程异常
                                mesFlowResult.SetError("建立PDCA连接步骤失败," + ipStr + ":" + port);
                                mesStep = MESStep.待命;
                            }
                        }
                        else
                        {
                            mesStep = MESStep.发送PDCA数据;
                            break;
                        }
                    }
                    break;
                case MESStep.发送PDCA数据:
                    {
                        //初始化读取PDCA回馈消息方法
                        InitReadPDCAStatus(true);
                        //发送PDCA数据
                        PDCAClient.SendMsg(parameters["发送消息"]);
                        string str = parameters["发送消息"];
                        LogAuto.Notify("发送"+ str, (int)MachineStation.主监控, LogLevel.Info);
                        //进入接受PDCA数据步骤
                        tmDelay.Stop();
                        tmDelay.Interval = 30000;
                        tmDelay.Start();
                        mesStep = MESStep.接受PDCA数据;
                    }
                    break;
                case MESStep.接受PDCA数据:
                    {
                        //等待停止接受消息
                        if (!startRead)
                        {
                            if (CheckPDCAMsgStatus == "OK")
                            {
                                //将PDCA回馈消息存储进入流程结果输出参数中
                                mesFlowResult.outParameters.Add("PDCA反馈", PDCAMsg);
                                //设置流程执行成功
                                mesFlowResult.SetSuccess();
                                //结束流程
                                mesStep = MESStep.待命;
                                //PDCAClient.Stop();
                                break;
                            }
                            else if(CheckPDCAMsgStatus == "NG")
                            {
                                //设置流程异常
                                mesFlowResult.SetError("接受PDCA数据步骤异常,数据:" + PDCAMsg);
                                mesStep = MESStep.待命;
                                //PDCAClient.Stop();
                            }
                        }
                        //超时
                        else if (!tmDelay.Enabled)
                        {
                            //设置流程异常
                            mesFlowResult.SetError("接受PDCA数据步骤超时,临时数据:" + tempPDCAMsg);
                            mesStep = MESStep.待命;
                            //PDCAClient.Stop();
                        }
                    }
                    break;
            }
        }

        #region PDCA通讯相关代码

        //PDCA客户端链接
        BaseNettyTCPClient PDCAClient;
        //接受消息锁
        public object readKey = new object();
        //临时消息
        public string tempPDCAMsg = "";
        //PDCA读取的消息
        public string PDCAMsg = "";
        //PDCA消息状态
        public string CheckPDCAMsgStatus = "";
        //是否启动读取
        public bool startRead = false;

        /// <summary>
        /// 消息回调
        /// </summary>
        private void PDCA_ReadMsg(string key, string msg)
        {
            lock (readKey)
            {
                //过滤空白内容
                if (msg == "")
                    return;

                //开始接收PDCA消息
                if (startRead)
                {
                    //获取消息
                    tempPDCAMsg = msg.Trim();

                    //分割接收字符串
                    string[] str = tempPDCAMsg.Split(',');

                    //还原接收状态
                    InitReadPDCAStatus(false);

                    try
                    {
                        //设置读取状态
                        CheckPDCAMsgStatus = str[2].ToUpper() == "OK" ? "OK" : "NG";
                    }
                    catch (Exception)
                    {
                        CheckPDCAMsgStatus = "NG";
                    }

                    LogAuto.Notify("接收" + msg, (int)MachineStation.主监控, LogLevel.Info);
                }
            }
        }

        /// <summary>
        /// 初始化读取PDCA状态
        /// </summary>
        /// <param name="status">true 初始化为读取 false 初始化为不读取</param>
        public void InitReadPDCAStatus(bool status)
        {
            //是否开始接收消息
            startRead = status;

            if (status)
            {
                //清空数据
                tempPDCAMsg = "";
                PDCAMsg = "";
                //将状态设置未暂无消息
                CheckPDCAMsgStatus = "";
            }
            else
            {
                //将消息传递给正式数据
                PDCAMsg = tempPDCAMsg;
                //清空临时接收数据
                tempPDCAMsg = "";
            }
        }
        #endregion
    }
}
