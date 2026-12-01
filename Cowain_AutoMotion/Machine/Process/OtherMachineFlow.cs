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
using System.Threading;
using Chart;
using System.Diagnostics.Tracing;

namespace Cowain_AutoMotion.Machine
{
    public class OtherMachineFlow
    {
        public OtherMachineFlow()
        {
            timerDelay = new System.Timers.Timer(1000);
            timerDelay.Elapsed += new System.Timers.ElapsedEventHandler(OnTimedEvent);
            if (MachineDataDefine.settingData.Site == "GTK")
            {
                mesFlow = new GTKMESFlow();
            }
            else
            {
                mesFlow = new ICTMESFlow(); 
            }
            Task.Run(async () =>
            {
                while (true)
                {
                    await Task.Delay(100);
                    try
                    {
                        if(MachineDataDefine.pMachine.pfrmMain.FlowIsOpen)
                        {
                            BackThread();
                        }
                    }
                    catch (Exception ex)
                    {
                        LogAuto.SaveSoftWareFlashLog(ex.ToString(), LogLevel.Alarm);
                    }
                }
            });
            //WIP_StopCount1 = MachineDataDefine.machineState.Wip816_1;
            //WIP_StopCount2 = MachineDataDefine.machineState.Wip816_2;
        }
        //初始化MES流程
        private IMESFlow mesFlow;

        //private MESFlowResult result;
        /// <summary>
        /// 流程执行步骤
        /// </summary>
        private Step _step = Step.Start;
        /// <summary>
        /// 机台状态发送时间
        /// </summary>
        private DateTime SendStateTime = DateTime.Now;
        /// <summary>
        /// 发送机台状态
        /// </summary>
        int m_state = 2;
        /// <summary>
        /// 其他机台状态
        /// </summary>
        string OtherMachineState = "1";
        /// <summary>
        /// wip数量，达到时上传0或1;
        /// </summary>
        int WIP_StopCount = (int)MachineDataDefine.machineState.Wip816_2;
        /// <summary>
        /// 延时
        /// </summary>
        public System.Timers.Timer timerDelay;
        private void OnTimedEvent(object source, System.Timers.ElapsedEventArgs e) { timerDelay.Enabled = false; }
        private enum Step
        {
            Start,
            判断本机状态,
            获取它机状态,
            处理其它机台状态,
            获取WIP,
            处理WIP数据,
            发送机台状态,
        }
        private void BackThread()
        {
            switch(_step) 
            { 
                case Step.Start:
                    if (SendStateTime.AddSeconds(5)<DateTime.Now)
                    {
                        SendStateTime = DateTime.Now;
                        _step = Step.判断本机状态;
                    }
                    break;
                case Step.判断本机状态:
                    if (!MachineDataDefine.IsAutoing)
                    {
                        m_state = 0;
                        _step =Step.发送机台状态;
                    }
                    else if(frm_Maintenance.isOnlineProcessing || MachineDataDefine.machineState.b_UseNullRun)
                    {
                        m_state = 0;
                        _step = Step.发送机台状态;
                    }
                    else if(!MachineDataDefine.pause && MachineDataDefine.PauseTime.AddMinutes(2) < DateTime.Now)
                    {
                        m_state = 0;
                        _step = Step.发送机台状态;
                    }
                    else
                    {
                        _step = Step.获取它机状态;
                    }
                    break;
                case Step.获取它机状态:
                    if (MachineDataDefine.machineState.Wip816_1 >= 999)//大于999表示禁用
                    {
                        WIP_StopCount = (int)MachineDataDefine.machineState.Wip816_2;
                        _step = Step.获取WIP;
                    }
                    else 
                    {
                        Dictionary<string, string> dirGetState = new Dictionary<string, string>();
                        dirGetState.Add("机台号", MESDataDefine.MESLXData.terminalName);
                        dirGetState.Add("机台ID", MESDataDefine.MESLXData.terminalName);
                        mesFlow.Action(MESAndHIVEType.MES.方法.获取其他机台状态, dirGetState);
                        timerDelay.Enabled = false;
                        timerDelay.Interval = 3500;
                        timerDelay.Start();
                        _step = Step.处理其它机台状态;
                    }
                    break;
                case Step.处理其它机台状态:
                    if (mesFlow.IsIdle(MESAndHIVEType.MES.方法.获取其他机台状态))
                    {
                        OtherMachineState = "1";
                        MESFlowResult result = mesFlow.GetMESFlowResult(MESAndHIVEType.MES.方法.获取其他机台状态);
                        if(result==null)
                        {
                            LogAuto.SaveUpMahineStateToMes($"未获取到其他机台状态");
                            WIP_StopCount = (int)MachineDataDefine.machineState.Wip816_1;
                            _step = Step.获取WIP;
                        }
                        string SelfStation = MESDataDefine.MESLXData.terminalName.Split('_')[2];
                        switch (SelfStation)
                        {
                            case "1":
                                result.outParameters.TryGetValue("850#2",out OtherMachineState);
                                break; 
                            case "2":
                                result.outParameters.TryGetValue("850#1",out OtherMachineState);
                                break; 
                            case "3":
                                result.outParameters.TryGetValue("850#4",out OtherMachineState);
                                break; 
                            case "4":
                                result.outParameters.TryGetValue("850#3",out OtherMachineState);
                                break; 
                        }
                        if (OtherMachineState == "0")
                        {
                            WIP_StopCount = (int)MachineDataDefine.machineState.Wip816_1;
                        }
                        else
                        {
                            WIP_StopCount = (int)MachineDataDefine.machineState.Wip816_2;
                        }
                        _step = Step.获取WIP;
                    }
                    else if (timerDelay.Enabled == false)
                    {
                        LogAuto.SaveUpMahineStateToMes($"获取其他机台状态超时");
                        WIP_StopCount = (int)MachineDataDefine.machineState.Wip816_1;
                        _step = Step.获取WIP;
                    }
                    break;
                case Step.获取WIP:
                    if (MachineDataDefine.machineState.Wip816_2 >= 999) //大于999表示禁用
                    {
                        m_state = 2;
                        _step = Step.发送机台状态;
                        break;
                    }
                    Dictionary<string, string> dirSendWip = new Dictionary<string, string>();
                    dirSendWip.Add("机台号", MESDataDefine.MESLXData.terminalName);
                    dirSendWip.Add("机台ID", MESDataDefine.MESLXData.terminalName);
                    mesFlow.Action(MESAndHIVEType.MES.方法.获取Wip数量, dirSendWip);
                    timerDelay.Enabled = false;
                    timerDelay.Interval = 3500;
                    timerDelay.Start();
                    _step = Step.处理WIP数据;
                    break;
                case Step.处理WIP数据:
                    if(mesFlow.IsIdle(MESAndHIVEType.MES.方法.获取Wip数量))
                    {
                        MESFlowResult result = mesFlow.GetMESFlowResult(MESAndHIVEType.MES.方法.获取Wip数量);
                        if(result == null || result.flowRunStatus != MESFlowResult.FlowRunStatus.success) 
                        {
                            LogAuto.SaveUpMahineStateToMes("未获取到WIP数据");
                            m_state = 1;
                        }
                        else
                        {
                            int wipResult = ConvertHelper.GetDef_Int(result.outParameters["WIP数量"]);
                            if(wipResult>= WIP_StopCount)
                            {
                                m_state = 1;
                            }
                            else
                            {
                                m_state = 2;
                            }
                        }
                        _step = Step.发送机台状态;
                    }
                    else if(timerDelay.Enabled == false)
                    {
                        LogAuto.SaveUpMahineStateToMes("获取到WIP数据超时");
                        m_state = 1;
                        _step = Step.发送机台状态;
                    }
                    break;
                case Step.发送机台状态:
                    Dictionary<string, string> dirSendState = new Dictionary<string, string>();
                    dirSendState.Add("机台号", MESDataDefine.MESLXData.terminalName);
                    string str11 = "STATUS=" + m_state + "$MACHINE=H850-" + MachineDataDefine.settingData.Line + "-" + MachineDataDefine.settingData.Machine;
                    dirSendState.Add("机台状态", str11);
                    mesFlow.Action(MESAndHIVEType.MES.方法.串机上传机台状态, dirSendState);
                    _=mesFlow.GetMESFlowResult(MESAndHIVEType.MES.方法.串机上传机台状态, 1000);
                    _step = Step.Start;
                    break;
            }
        }
    }
}
