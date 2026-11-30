using Cowain_AutoMotion.Flow;
using Cowain_AutoMotion.Flow.Common;
using Cowain_Form.FormView;
using Cowain_Machine;
using MotionBase;
using System;
using System.Collections.Generic;
using Cowain_AutoMotion.Flow.MySqlData;
using Cowain_AutoDispenser.MESAndHIVE;
using static Chart.ChartTime;
using Cowain_AutoMotion.Flow._2Work;

namespace Cowain_AutoMotion
{
    public class RunnerIn : Base
    {
        public RunnerIn_HomeStep currentHomeStep;
        private RunnerIn_WorkStep currentWorkStep;

        //初始化MES流程
        private IMESFlow mesFlow;
        MESFlowResult result;

        int ngTime = 0;
        public static ProductPoint product = new ProductPoint();
        /// <summary>
        /// NG抛料
        /// </summary>
        public static bool b_OutProduct = false;
        /// <summary>
        /// 连三不连五记录变量
        /// </summary>
        //public static bool gross_COF_result=true;
        /// <summary>
        /// 进料流道有料
        /// </summary>
        public static bool runInHiveProduct = false;
        public static string TestModeInputTime=string.Empty;
        /// <summary>
        /// 允许进料信号
        /// </summary>
        public static bool allowPutinPrroduct=false;    
        /// <summary>
        /// 报警
        /// </summary>
        public static event Action<string> ShowshowHealth;
        /// <summary>
        /// 显示已进站产品
        /// </summary>
        public static event Action ShowLogintoSettingTextBox1;
        /// <summary>
        /// sensor之间的超时管控
        /// </summary>
        public static DateTime overTime = DateTime.MinValue;//一号机卡料超时计时
        public static DateTime overTime2 = DateTime.MinValue;//二号机卡料超时计时

        public RunnerIn(Base parent) : base(parent, false)
        {
            //实例化MES流程
            if (MachineDataDefine.settingData.Site == "GTK")
            {
                mesFlow = new GTKMESFlow();
            }
            else
            {
                mesFlow = new ICTMESFlow();
            }
        }
        public enum RunnerIn_HomeStep
        {
            Start = 0,
            气缸回原点,
            等待气缸回原点完成,
            Completed
        }
        public enum RunnerIn_WorkStep
        {
            Start = 0,
            判断有无料,
            入料口位载具阻挡气缸缩回,
            等待载具到扫码位,
            入料口位载具阻挡气缸,
            扫码枪扫码,
            等待收到载具码,
            扫码成功,
            扫码失败,
            载具码获取产品SN,
            判断载具码获取产品结果,
            获取产品SN类型,
            判断产品SN类型,
            获取Uop结果,
            检查UOP,
            产品在当站,
            流道阻挡气缸下,
            等待载具到达顶升气缸位置,
            入料口位载具阻挡气缸出,
            入料龙门位载具顶升气缸上,
            等待把料取走,
            NG抛料,
            ThreeAndFive,
            连三不连五变量,
            等待抛料完成,
            Completed,
            获取剩余超时时间,
            获取剩余时间结果
        }
        public override void HomeCycle(ref double dbTime)
        {
            currentHomeStep = (RunnerIn_HomeStep)m_nHomeStep;
            switch (currentHomeStep)
            {
                case RunnerIn_HomeStep.Start:
                    b_OutProduct = false;
                    m_bHomeCompleted = false;
                    m_nHomeStep = (int)RunnerIn_HomeStep.气缸回原点;
                    break;
                case RunnerIn_HomeStep.气缸回原点:
                    IOConvert.getValve(EnumParam_Valve.一号机入料载具阻挡气缸).Open();
                    IOConvert.getValve(EnumParam_Valve.一号机流道阻挡气缸).Open();
                    IOConvert.getValve(EnumParam_Valve.一号机入料载具顶升气缸上).Close();
                    m_nHomeStep = (int)RunnerIn_HomeStep.等待气缸回原点完成;
                    break;
                case RunnerIn_HomeStep.等待气缸回原点完成:
                    if (IOConvert.getValve(EnumParam_Valve.一号机入料载具阻挡气缸).isIDLE()
                        && IOConvert.getValve(EnumParam_Valve.一号机流道阻挡气缸).isIDLE()
                        && IOConvert.getValve(EnumParam_Valve.一号机入料载具顶升气缸上).isIDLE())
                    {
                        m_nHomeStep = (int)RunnerIn_HomeStep.Completed;
                    }
                    break;
                case RunnerIn_HomeStep.Completed:
                    m_bHomeCompleted = true;
                    LogAuto.Notify("流道进料工位复位完成！", (int)MachineStation.主监控, LogLevel.Info);
                    m_Status = 狀態.待命;
                    break;
            }
        }
        public override void StepCycle(ref double dbTime)
        {
            currentWorkStep = (RunnerIn_WorkStep)m_nStep;
            if (MachineDataDefine.pause)
            {
                switch (currentWorkStep)
                {
                    case RunnerIn_WorkStep.Start:
                        {
                            RunnerIn.product = new ProductPoint();
                            LogAuto.Notify("判断有无料！", (int)MachineStation.主监控, LogLevel.Info);
                            m_nStep = (int)RunnerIn_WorkStep.判断有无料;
                        }
                        break;
                    case RunnerIn_WorkStep.判断有无料:
                        if (IOConvert.getInputIO(EnumParam_InputIO.一号机扫码到位信号).GetValue())
                        {
                            LogAuto.Notify("等待载具到扫码位！", (int)MachineStation.主监控, LogLevel.Info);
                            m_nStep = (int)RunnerIn_WorkStep.等待载具到扫码位;
                        }
                        else
                        {
                            LogAuto.Notify("入料口位有料！", (int)MachineStation.主监控, LogLevel.Info);
                            m_nStep = (int)RunnerIn_WorkStep.入料口位载具阻挡气缸缩回;
                        }
                        break;
                    case RunnerIn_WorkStep.入料口位载具阻挡气缸缩回:
                        if (!IOConvert.getInputIO(EnumParam_InputIO.一号机扫码到位信号).GetValue() && MachineDataDefine.machineState.b_UseStation1
                            && !MachineDataDefine.machineState.b_UseNullRun)
                        {
                            LogAuto.Notify("一号机触发PLC要料信号！", (int)MachineStation.主监控, LogLevel.Info);
                            HardWareControl.getOutputIO(EnumParam_OutputIO.一号机流道入料要料信号).SetIO(true);
                        }
                        LogAuto.Notify("入料口位载具阻挡气缸回！", (int)MachineStation.主监控, LogLevel.Info);
                        IOConvert.getValve(EnumParam_Valve.一号机入料载具阻挡气缸).Close();
                        timerDelay.Enabled = false;
                        timerDelay.Interval = 1500;
                        timerDelay.Start();
                        m_nStep = (int)RunnerIn_WorkStep.等待载具到扫码位;
                        break;
                    case RunnerIn_WorkStep.等待载具到扫码位:
                        if ((IOConvert.getInputIO(EnumParam_InputIO.一号机扫码到位信号).GetValue() && timerDelay.Enabled == false) || MachineDataDefine.machineState.b_UseNullRun)
                        {
                            timerDelay.Enabled = false;
                            timerDelay.Interval = 1000;
                            timerDelay.Start();
                            m_nStep = (int)RunnerIn_WorkStep.入料口位载具阻挡气缸;
                        }
                        else
                        {
                            if(PlcRunnerIn.PlcInComplete && MachineDataDefine.machineState.b_UseStation1)
                            {
                                if (overTime.AddSeconds(10) < DateTime.Now && timerDelay.Enabled == false)
                                {
                                    overTime = DateTime.Now;
                                    ShowshowHealth("入料载具感应处到扫码位，物料超时报警");
                                }
                            }
                            else if (OutPlcRunnerIn.PlcInComplete && MachineDataDefine.machineState.b_UseStation2)
                            {
                                if (overTime2.AddSeconds(10) < DateTime.Now && timerDelay.Enabled == false)
                                {
                                    overTime2 = DateTime.Now;
                                    ShowshowHealth("入料载具感应处到扫码位，物料超时报警");
                                }
                            }
                        }
                        break;
                    case RunnerIn_WorkStep.入料口位载具阻挡气缸:
                        if (timerDelay.Enabled == false)
                        {
                            overTime = DateTime.MinValue;
                            overTime2 = DateTime.MinValue;
                            LogAuto.Notify("入料口位载具阻挡气缸出！", (int)MachineStation.主监控, LogLevel.Info);
                            IOConvert.getValve(EnumParam_Valve.一号机入料载具阻挡气缸).Open();//载具阻挡气缸伸出
                            TestModeInputTime = PlcRunnerIn.TestModeInputTime;//空跑载具，入料开始时间传递
                            PlcRunnerIn.PlcInComplete = false;
                            OutPlcRunnerIn.PlcInComplete=false;
                            m_nStep = (int)RunnerIn_WorkStep.扫码枪扫码;
                        }
                        break;
                    case RunnerIn_WorkStep.扫码枪扫码:
                        if (MachineDataDefine.machineState.b_UseNullRun || MachineDataDefine.machineState.b_UseScaner != true)
                        {
                            LogAuto.Notify("空跑或者不启用扫码枪！", (int)MachineStation.主监控, LogLevel.Info);
                            RunnerIn.product.SN = "TEST" + DateTime.Now.ToString("HHmmss") + "12345678";
                            RunnerIn.product.scannerTime = DateTime.Now;
                            m_nStep = (int)RunnerIn_WorkStep.流道阻挡气缸下;
                            break;
                        }
                        if (MachineDataDefine.machineState.b_UseScaner)
                        {
                            LogAuto.Notify("启用扫码枪！", (int)MachineStation.主监控, LogLevel.Info);
                            ConnectionControl.getRS232Control(EnumParam_ConnectionName.扫码枪).strRecData = "";
                            ConnectionControl.getRS232Control(EnumParam_ConnectionName.扫码枪).SetWriteDataBYTE();
                            //ConnectionControl.getRS232Control(EnumParam_ConnectionName.扫码枪).SetWriteData("0A");
                            timerDelay.Enabled = false;
                            timerDelay.Interval = 3000;
                            timerDelay.Start();
                            m_nStep = (int)RunnerIn_WorkStep.等待收到载具码;
                            break;
                        }
                        break;
                    case RunnerIn_WorkStep.等待收到载具码:
                        if (ConnectionControl.getRS232Control(EnumParam_ConnectionName.扫码枪).strRecData != ""
                            && ConnectionControl.getRS232Control(EnumParam_ConnectionName.扫码枪).strRecData.ToLower() != "ng")
                        {
                            LogAuto.Notify("扫码枪成功！", (int)MachineStation.主监控, LogLevel.Info);
                            m_nStep = (int)RunnerIn_WorkStep.扫码成功;
                        }
                        else if (timerDelay.Enabled == false)
                        {
                            LogAuto.Notify("扫码枪失败！", (int)MachineStation.主监控, LogLevel.Info);
                            m_nStep = (int)RunnerIn_WorkStep.扫码失败;
                        }
                        break;
                    case RunnerIn_WorkStep.扫码成功:
                        LogAuto.Notify("载具码获取产品SN！", (int)MachineStation.主监控, LogLevel.Info);
                        RunnerIn.product.UC = ConnectionControl.getRS232Control(EnumParam_ConnectionName.扫码枪).strRecData.Trim();
                        //m_nStep = (int)RunnerIn_WorkStep.载具码获取产品SN;
                        if (MachineDataDefine.machineState.b_UseMes)
                        {
                            LogAuto.Notify("启用mes！", (int)MachineStation.主监控, LogLevel.Info);
                            m_nStep = (int)RunnerIn_WorkStep.载具码获取产品SN;
                        }
                        else if (MachineDataDefine.b_UseLAD && MachineDataDefine.LADModel == 2)
                        {
                            LogAuto.Notify("启用mes！", (int)MachineStation.主监控, LogLevel.Info);
                            m_nStep = (int)RunnerIn_WorkStep.载具码获取产品SN;
                        }
                        else
                        {
                            LogAuto.Notify("未启用mes！", (int)MachineStation.主监控, LogLevel.Info);
                            RunnerIn.product.SN = "TEST" + DateTime.Now.ToString("HHmmss") + "12345678";
                            m_nStep = (int)RunnerIn_WorkStep.流道阻挡气缸下;
                        }
                        break;
                    case RunnerIn_WorkStep.扫码失败:
                        // MachineDataDefine.MachineControlS.gross_COF_result = false;
                        ngTime++;
                        if (ngTime > 3)
                        {
                            ngTime = 0;
                            ShowshowHealth("扫码失败！");
                            LogAuto.SaveNGData("扫码失败！");
                            LogAuto.Notify("扫码失败！", (int)MachineStation.主监控, LogLevel.Info);
                            m_nStep = (int)RunnerIn_WorkStep.NG抛料;
                        }
                        else
                        {
                            LogAuto.Notify("重新扫码！", (int)MachineStation.主监控, LogLevel.Info);
                            m_nStep = (int)RunnerIn_WorkStep.扫码枪扫码;
                        }
                        break;
                    case RunnerIn_WorkStep.载具码获取产品SN:
                        LogAuto.Notify("载具码获取产品SN！", (int)MachineStation.主监控, LogLevel.Info);
                        Dictionary<string, string> dir = new Dictionary<string, string>();
                        if (MachineDataDefine.settingData.Site == "GTK")
                        {
                            dir.Add("线体", MESDataDefine.MESLXData.GTK_线体);
                            dir.Add("工站", MESDataDefine.MESLXData.GTK_工站);
                            dir.Add("工位", MESDataDefine.MESLXData.GTK_工位);
                            dir.Add("工装码", RunnerIn.product.UC);
                            dir.Add("令牌", MESDataDefine.StrCMD);
                        }
                        else
                        {
                            dir.Add("工站", MESDataDefine.MESLXData.terminalName);
                            dir.Add("载具编号", RunnerIn.product.UC);
                        }
                        mesFlow.Action(MESAndHIVEType.MES.方法.UC获取SN, dir);
                        result = mesFlow.GetMESFlowResult(MESAndHIVEType.MES.方法.UC获取SN, 3000);

                        if (MachineDataDefine.b_UseLAD)
                        {
                            LogAuto.Notify("启用LAD模式！", (int)MachineStation.主监控, LogLevel.Info);
                            if (MachineDataDefine.LADModel == 2)
                            {
                                LogAuto.Notify("LAD模式下GRR不检查Uop！", (int)MachineStation.主监控, LogLevel.Info);
                                m_nStep = (int)RunnerIn_WorkStep.判断载具码获取产品结果;
                            }
                            else
                            {
                                LogAuto.Notify("LAD模式下CPK/SCS检查Uop！", (int)MachineStation.主监控, LogLevel.Info);
                                m_nStep = (int)RunnerIn_WorkStep.判断载具码获取产品结果;
                            }
                            break;
                        }
                        m_nStep = (int)RunnerIn_WorkStep.判断载具码获取产品结果;
                        break;
                    case RunnerIn_WorkStep.判断载具码获取产品结果:
                        if (mesFlow.IsIdle(MESAndHIVEType.MES.方法.UC获取SN))
                        {
                            if (result.flowRunStatus != MESFlowResult.FlowRunStatus.success)
                            {
                                if (!MachineDataDefine.machineState.b_UseMes)
                                {
                                    RunnerIn.product.SN = "TEST" + DateTime.Now.ToString("HHmmss") + "12345678";
                                    m_nStep = (int)RunnerIn_WorkStep.流道阻挡气缸下;
                                }
                                else if (result.errorInfo.Contains("步骤结果超时"))
                                {
                                    LogAuto.Notify("UC获取SN 反馈超时！", (int)MachineStation.主监控, LogLevel.Info);
                                    string str = "" + "," + RunnerIn.product.UC + "," + "UC获取SN 反馈超时";
                                    LogAuto.SaveNGData(str);
                                    ShowshowHealth("Mes反馈超时");
                                    m_nStep = (int)RunnerIn_WorkStep.NG抛料;
                                }
                                else
                                {
                                    LogAuto.Notify("UC获取SN 反馈NG！", (int)MachineStation.主监控, LogLevel.Info);
                                    string strMesResult = result.requestMap[MESAndHIVEType.MES.方法.UC获取SN.ToString()].returnData;
                                    string str = "" + "," + RunnerIn.product.UC + "," + strMesResult;
                                    ShowshowHealth("获取产品SN失败:" + strMesResult);
                                    LogAuto.SaveNGData(str);
                                    m_nStep = (int)RunnerIn_WorkStep.NG抛料;
                                }
                            }
                            else
                            {
                                //if (!MachineDataDefine.machineState.b_UseMes && !MachineDataDefine.b_UseLAD && MachineDataDefine.LADModel != 2 || frm_Main.formData?.ChartTime1.RunStatus == MachineStatus.engineering)
                                //{
                                //    ShowshowHealth("UC获取SN OK  当前为调机模式，请确认是否为正常物料");
                                //    m_nStep = (int)RunnerIn_WorkStep.NG抛料;
                                //    break;
                                //}

                                LogAuto.Notify("UC获取SN OK！", (int)MachineStation.主监控, LogLevel.Info);
                                //拿到产品SN
                                RunnerIn.product.SN = result.outParameters["产品码"];

                                #region 数据库串机 取消
                                //try
                                //{
                                //    NoEnterHolderCaChe noEnterHolderCaChe = MySqlSQLSugar.mDb.Queryable<NoEnterHolderCaChe>().First(t => t.SN == RunnerIn.product.SN);
                                //    if (noEnterHolderCaChe != null)
                                //    {
                                //        HolderCaChe holderCaChe = new HolderCaChe();
                                //        holderCaChe.SN = noEnterHolderCaChe.SN;
                                //        holderCaChe.UCID = noEnterHolderCaChe.UCID;
                                //        holderCaChe.GlueTime = noEnterHolderCaChe.GlueTime;
                                //        holderCaChe.EnterTime = DateTime.Now;
                                //        //MySqlSQLSugar.mDb.BeginTran();
                                //        LogAuto.Notify("将数据记录到已进站数据库！！！", (int)MachineStation.主监控, LogLevel.Info);
                                //        MySqlSQLSugar.mDb.Insertable(holderCaChe).ExecuteCommand();
                                //        LogAuto.Notify("将数据在未进站数据库中删除！！！", (int)MachineStation.主监控, LogLevel.Info);
                                //        MySqlSQLSugar.mDb.Deleteable<NoEnterHolderCaChe>(new NoEnterHolderCaChe { SN = RunnerIn.product.SN }).ExecuteCommandHasChange();
                                //        // MySqlSQLSugar.mDb.CommitTran();
                                //        ShowLogintoSettingTextBox1();
                                //    }
                                //}
                                //catch (Exception ex)
                                //{
                                //    LogAuto.SaveMySqlErrLog("MySql数据库异常 SN:" + RunnerIn.product.SN + " 结果" + ex.Message);
                                //}
                                #endregion

                                if (MachineDataDefine.b_UseLAD && MachineDataDefine.LADModel == 2)
                                {
                                    m_nStep = (int)RunnerIn_WorkStep.流道阻挡气缸下;
                                }
                                else
                                {
                                    m_nStep = (int)RunnerIn_WorkStep.获取Uop结果;
                                }
                            }
                        }
                        break;
                    case RunnerIn_WorkStep.获取Uop结果:
                        Dictionary<string, string> dir1 = new Dictionary<string, string>();
                        if (MachineDataDefine.settingData.Site == "GTK")
                        {
                            dir1.Add("令牌", MESDataDefine.StrCMD);
                            dir1.Add("线体", MESDataDefine.MESLXData.GTK_线体);
                            dir1.Add("工站", MESDataDefine.MESLXData.GTK_工站);
                            dir1.Add("工位", MESDataDefine.MESLXData.GTK_工位);
                            dir1.Add("产品条码", RunnerIn.product.SN);
                        }
                        else
                        {
                            dir1.Add("工站", MESDataDefine.MESLXData.terminalName);
                            dir1.Add("产品码", RunnerIn.product.SN);
                            dir1.Add("载具编号", RunnerIn.product.UC);
                        }

                        //20250211
                        mesFlow.Action(MESAndHIVEType.MES.方法.UOP产品SN, dir1);
                        result = mesFlow.GetMESFlowResult(MESAndHIVEType.MES.方法.UOP产品SN, 4000);
                        m_nStep = (int)RunnerIn_WorkStep.产品在当站;
                        break;
                    case RunnerIn_WorkStep.产品在当站:
                        if (mesFlow.IsIdle(MESAndHIVEType.MES.方法.UOP产品SN))
                        {
                            if (result.flowRunStatus != MESFlowResult.FlowRunStatus.success)
                            {
                                if (result.errorInfo.Contains("步骤结果超时"))
                                {
                                    LogAuto.Notify("检查UOP 反馈超时！", (int)MachineStation.主监控, LogLevel.Info);
                                    string str = RunnerIn.product.SN + "," + RunnerIn.product.UC + "," + "检查UOP 反馈超时！";
                                    LogAuto.SaveNGData(str);
                                    ShowshowHealth("Mes反馈超时");
                                    m_nStep = (int)RunnerIn_WorkStep.NG抛料;
                                }
                                else
                                {
                                    LogAuto.Notify("检查UOP NG！反馈NG！", (int)MachineStation.主监控, LogLevel.Info);
                                    string strMesResult = result.requestMap[MESAndHIVEType.MES.方法.UOP产品SN.ToString()].returnData;
                                    string str = RunnerIn.product.SN + "," + RunnerIn.product.UC + "," + strMesResult;
                                    ShowshowHealth("检查UOP失败:" + strMesResult);
                                    LogAuto.SaveNGData(str);
                                    m_nStep = (int)RunnerIn_WorkStep.NG抛料;
                                }
                            }
                            else
                            {
                                LogAuto.Notify("检查UOP OK！", (int)MachineStation.主监控, LogLevel.Info);
                                m_nStep = (int)RunnerIn_WorkStep.获取剩余超时时间;
                            }
                        }
                        break;
                    case RunnerIn_WorkStep.获取剩余超时时间:
                        Dictionary<string, string> dir2 = new Dictionary<string, string>();
                        if (MachineDataDefine.settingData.Site == "GTK")
                        {
                            dir2.Add("令牌", MESDataDefine.StrCMD);
                            dir2.Add("线体", MESDataDefine.MESLXData.GTK_线体);
                            dir2.Add("工站", MESDataDefine.MESLXData.GTK_工站);
                            dir2.Add("工位", MESDataDefine.MESLXData.GTK_工位);
                            dir2.Add("产品条码", RunnerIn.product.SN);
                        }
                        else
                        {
                            dir2.Add("工站", MESDataDefine.MESLXData.terminalName);
                            dir2.Add("产品码", RunnerIn.product.SN);
                            dir2.Add("载具编号", RunnerIn.product.UC);
                        }

                        //20250211
                        mesFlow.Action(MESAndHIVEType.MES.方法.检测前站开始时间, dir2);
                        result = mesFlow.GetMESFlowResult(MESAndHIVEType.MES.方法.检测前站开始时间, 4000);
                        m_nStep = (int)RunnerIn_WorkStep.获取剩余时间结果;
                        break;
                    case RunnerIn_WorkStep.获取剩余时间结果:
                        if (mesFlow.IsIdle(MESAndHIVEType.MES.方法.检测前站开始时间))
                        {
                            if (result.flowRunStatus != MESFlowResult.FlowRunStatus.success)
                            {
                                if (result.errorInfo.Contains("步骤结果超时"))
                                {
                                    LogAuto.Notify("检测前站开始时间 反馈超时！", (int)MachineStation.主监控, LogLevel.Info);
                                    string str = RunnerIn.product.SN + "," + RunnerIn.product.UC + "," + "检测前站开始时间 反馈超时！";
                                    LogAuto.SaveNGData(str);
                                    ShowshowHealth("Mes反馈超时");
                                    product.BIN = "N/A";
                                    m_nStep = (int)RunnerIn_WorkStep.流道阻挡气缸下;
                                }
                                else
                                {
                                    LogAuto.Notify("检测前站开始时间 NG！反馈NG！", (int)MachineStation.主监控, LogLevel.Info);
                                    string strMesResult = result.requestMap[MESAndHIVEType.MES.方法.检测前站开始时间.ToString()].returnData;
                                    string str = RunnerIn.product.SN + "," + RunnerIn.product.UC + "," + strMesResult;
                                    ShowshowHealth("检测前站开始时间失败:" + strMesResult);
                                    LogAuto.SaveNGData(str);
                                    product.BIN = "N/A";
                                    m_nStep = (int)RunnerIn_WorkStep.流道阻挡气缸下;
                                }
                            }
                            else
                            {
                                LogAuto.Notify("检测前站开始时间 OK！", (int)MachineStation.主监控, LogLevel.Info);
                                double time = (DateTime.Now - Convert.ToDateTime(result.outParameters["前站过站时间"])).TotalSeconds;
                                if (time>600 && time<720)
                                {
                                    product.BIN = "BinB";
                                }
                                else
                                {
                                    product.BIN = "BinA";
                                }
                                m_nStep = (int)RunnerIn_WorkStep.流道阻挡气缸下;
                            }
                        }
                        break;
                    case RunnerIn_WorkStep.流道阻挡气缸下:
                        LogAuto.Notify("流道阻挡气缸关闭！", (int)MachineStation.主监控, LogLevel.Info);
                        overTime=DateTime.Now;
                        IOConvert.getValve(EnumParam_Valve.一号机流道阻挡气缸).Close();
                        m_nStep = (int)RunnerIn_WorkStep.等待载具到达顶升气缸位置;
                        break;
                    case RunnerIn_WorkStep.等待载具到达顶升气缸位置:
                        if (IOConvert.getInputIO(EnumParam_InputIO.一号机入料载具顶升感应信号).GetValue() || MachineDataDefine.machineState.b_UseNullRun)
                        {
                            LogAuto.Notify("顶升位1感应信号触发！", (int)MachineStation.主监控, LogLevel.Info);
                            timerDelay.Enabled = false;
                            timerDelay.Interval = 1000;
                            timerDelay.Start();
                            m_nStep = (int)RunnerIn_WorkStep.入料口位载具阻挡气缸出;
                        }
                        else
                        {
                            if (overTime.AddSeconds(10)<DateTime.Now)
                            {
                                ShowshowHealth("入料载具顶升位，物料到位超时报警");
                                m_nStep = (int)RunnerIn_WorkStep.流道阻挡气缸下;
                            }
                        }
                        break;
                    case RunnerIn_WorkStep.入料口位载具阻挡气缸出:
                        if (timerDelay.Enabled == false && IOConvert.getValve(EnumParam_Valve.一号机流道阻挡气缸).isIDLE())
                        {
                            LogAuto.Notify("流道阻挡气缸开&&入料龙门位载具顶升气缸上！", (int)MachineStation.主监控, LogLevel.Info);
                            IOConvert.getValve(EnumParam_Valve.一号机流道阻挡气缸).Open();
                            IOConvert.getValve(EnumParam_Valve.一号机入料载具顶升气缸上).Open();
                            m_nStep = (int)RunnerIn_WorkStep.入料龙门位载具顶升气缸上;
                        }
                        break;
                    case RunnerIn_WorkStep.入料龙门位载具顶升气缸上:
                        if (IOConvert.getValve(EnumParam_Valve.一号机入料载具顶升气缸上).isIDLE())
                        {
                            LogAuto.Notify("入料龙门位载具顶升气缸上到位，等待龙门取料！", (int)MachineStation.主监控, LogLevel.Info);
                            RunnerIn.runInHiveProduct = true;
                            m_nStep = (int)RunnerIn_WorkStep.等待把料取走;
                            LogAuto.Notify("流道进料完成！", (int)MachineStation.主监控, LogLevel.Info);
                        }
                        break;
                    case RunnerIn_WorkStep.等待把料取走:
                        if (RunnerIn.runInHiveProduct != true)
                        {
                            LogAuto.Notify("龙门取料完成--入料龙门位载具顶升气缸下！", (int)MachineStation.主监控, LogLevel.Info);
                            IOConvert.getValve(EnumParam_Valve.一号机入料载具顶升气缸上).Close();
                            m_nStep = (int)RunnerIn_WorkStep.Start;
                        }
                        break;
                    case RunnerIn_WorkStep.NG抛料:
                        LogAuto.Notify("NG抛料！", (int)MachineStation.主监控, LogLevel.Info);
                        b_OutProduct = true;
                        // gross_COF_result = false;
                        //timerDelay.Enabled = false;
                        //timerDelay.Interval = 3000;
                        //timerDelay.Start();
                        m_nStep = (int)RunnerIn_WorkStep.流道阻挡气缸下;
                        break;
                }
            }
        }
        public override void Stop()
        {
            //gross_COF_result = true;
            PlcRunnerIn.PlcInComplete = false;
            OutPlcRunnerIn.PlcInComplete = false;
            b_OutProduct = false;
            //RunnerIn.holderSN = "";
            //RunnerIn.SN = "";
            base.Stop();
        }
    }
}
