using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Runtime.InteropServices;
using MotionBase;
using Cowain_Form.FormView;
using ToolTotal_1;
using Cowain_AutoMotion.Flow;
using System.Threading.Tasks;
using Chart;
using System.Windows.Forms;
using Cowain;
using Cowain_AutoMotion.FormView;
using static Cowain_Machine.Flow.MErrorDefine;
using System.Threading;
using Cowain_AutoMotion.Flow.Hive;
using System.Net.NetworkInformation;
using Cowain_AutoMotion;
using Cowain_AutoMachine.Flow.IO_Cylinder_Motor;
using Cowain_AutoMachine.Flow.IO_Cylinder;
using OpenOffice_Connect;
using System.Reflection;
using DevExpress.ReportServer.IndexedCache;
using Cowain_AutoMotion.Flow.MESAndHIVE.Control;
using static Chart.ChartTime;
using static Cowain_Form.FormView.frm_Main;
using Cowain_AutoMotion.Flow._2Work;

namespace Cowain_Machine.Flow
{
    public class clsMachine : Base
    {
        #region Machine建構式&解構式
        public RunnerIn workProcess_RunnerIn;
        public AxisTakeIn workProcess_AxisTakeIn;
        public Alignment workProcess_AlignmentMode;
        public AxisTakeOut workProcess_AxisTakeOut;
        public clsPointsMoveManage clsPointsMoveManage;
        public RunnerManager workProcess_RunnerManager;

        public CacheConnection otherMachine = new CacheConnection();//串机
        public PLCConnection plcConnection;// = new PLCConnection();//串机
        public LinkMachine linkMachine= new LinkMachine();
        public clsMachine() : base()
        {
            //******* 2021.01.16新增, 讀取SystemParm   ********
            String strPath = System.IO.Directory.GetCurrentDirectory();
            String strNowPath = strPath.Replace("\\bin\\x64\\Debug", "");
            //  String strSysIniPath = strNowPath + "\\SystemParameter.ini";
            //-----------
            //MSystemParameter.m_SysParm.Initial();
            //MSystemParameter.m_SysParm.LoadParameter(strSysIniPath);
            //*************************************************
            String strBasePath = strNowPath + "\\DataSet.xml";
            m_strLogBaseDirectory = strNowPath;
            GetWorkAndMachinePath(ref strBasePath);
            //-----------------------------
            SetMachineDataPath(m_strMachinePath);
            //-----------------------------
            m_SgTower = new clsMSignalTower(this, 0, "SignalTower", "三色燈", 1000);
            AddBase(ref m_SgTower.m_NowAddress);


            //加载硬件配置
            clsMotors clsMotor = new clsMotors(this, 0, m_strMachinePath, "", 2000);
            AddBase(ref clsMotor.m_NowAddress);
            clsCylinders clsCylinder = new clsCylinders(this, 0, m_strMachinePath, "", 2000);
            AddBase(ref clsCylinder.m_NowAddress);
            clsIO_Ports clsPort = new clsIO_Ports(this, 0, m_strMachinePath, "", 2000);
            AddBase(ref clsPort.m_NowAddress);
            //加载点位的管理
            clsPointsMoveManage = new clsPointsMoveManage();
            AddBase(ref clsPointsMoveManage.m_NowAddress);
            //-----------------------------                     
            StartInitial();
            string path11 = System.IO.Directory.GetCurrentDirectory().Replace("\\Cowain_AutoMotion\\bin\\x64\\Debug", "");
            loadIO(path11 + "\\DataBaseData\\Machine.mdb");
            SetIOs();
            m_SgTower.SetIOSignal(ref m_LightTowerR, ref m_LightTowerY, ref m_LightTowerG, ref m_Buzzer);
            //-----------------------------
            m_InitStep = enInitStep.StartLoading;
            m_isShutDown = false;
            thLight = new Thread(refreshLightAndCheckController);
            thLight.Priority = ThreadPriority.Lowest;
            thLight.IsBackground = true;
            thLight.Start();

            //加载workProcess
            workProcess_RunnerIn = new RunnerIn(this);
            AddBase(ref workProcess_RunnerIn.m_NowAddress);
            workProcess_AxisTakeIn = new AxisTakeIn(this);
            AddBase(ref workProcess_AxisTakeIn.m_NowAddress);
            workProcess_AlignmentMode = new Alignment(this);
            AddBase(ref workProcess_AlignmentMode.m_NowAddress);
            workProcess_AxisTakeOut = new AxisTakeOut(this);
            AddBase(ref workProcess_AxisTakeOut.m_NowAddress);

            if (MachineDataDefine.machineState.b_UseStation2)
            {
                workProcess_RunnerManager = new RunnerManager(this, "2");
            }
            else
            {
                workProcess_RunnerManager = new RunnerManager(this, "1");
            }
            AddBase(ref workProcess_RunnerManager.m_NowAddress);

            plcConnection = new PLCConnection(this);//串机
        }
        public bool loadIO(String strMachinePath)
        {
            m_strMachinePath = strMachinePath;
            AddMDBMachineData MDB = new AddMDBMachineData(strMachinePath);
            //----------加载IO
            var inputArray1 = (from port in clsIO_Ports.IOList where port.Key.Contains("X") select port.Value).Cast<DrvIO>().
                                 OrderBy(x => (x as DrvECatIO).GetType().GetField("m_strID", BindingFlags.Instance | BindingFlags.NonPublic).GetValue(x) as IComparable).ToArray();
            var outputArray = (from port in clsIO_Ports.IOList where port.Key.Contains("Y") select port.Value).Cast<DrvIO>().
                                OrderBy(x => (x as DrvECatIO).GetType().GetField("m_strID", BindingFlags.Instance | BindingFlags.NonPublic).GetValue(x) as IComparable).ToArray();

            for (int j = 0; j < inputArray1.Length; j++)
            {
                DrvIO.tyIO_Parameter parameter = new DrvIO.tyIO_Parameter();
                inputArray1[j].GetParameter(ref parameter);
                InputsIOList.Add(parameter.strCName, inputArray1[j]);
            }
            for (int j = 0; j < outputArray.Length; j++)
            {
                DrvIO.tyIO_Parameter parameter = new DrvIO.tyIO_Parameter();
                outputArray[j].GetParameter(ref parameter);
                OutputsIOList.Add(parameter.strCName, outputArray[j]);
            }
            ////----------------加载轴
            //MDB.ReadTables("Motors");
            //for (int j = 0; j < MDB.List_Msg.Count; j++)
            //{
            //    string[] str = MDB.List_Msg[j].Split(',');
            //    if (!MotorList.Keys.Contains(str[2]))
            //    {
            //        DrvMotor M = new DrvECatMotor(this, 0, str[1], "", str[2]);
            //        MotorList.Add(str[2], M);
            //    }
            //}
            //int i = 0;
            //bool bRet;
            //for (i = 0; i < IOList.Count; i++)
            //{
            //    IOList[IOList.Keys.ToList()[i]].m_SystemDataBaseType = m_SystemDataBaseType;
            //    bRet = IOList[IOList.Keys.ToList()[i]].LoadMachineData(strMachinePath);
            //    if (!bRet)
            //        return false;
            //}
            return true;
        }
        ~clsMachine()
        {
            m_isShutDown = true;
        }
        #endregion

        //***************************
        public frm_Main pfrmMain;
        Thread thLight;
        /// <summary>
        /// 用于主页用户刷新
        /// </summary>
        public bool NeedRef = false;

        [DllImport("User32.dll")]
        public static extern int PostMessage(IntPtr hWnd, int Msg, int wParam, int lParam);
        //***************************
        public enum enHomeStep
        {
            StartHome = 0,
            判断安全位,
            前后龙门回原,
            把夹爪松开,
            等待夹爪松开,
            Work_HomeCompleted,
            HomeCompleted,
        }
        enHomeStep m_HomeStep;
        public enum enStep
        {
            StartAuto = 0,
            调整位膨胀气缸初始状态回,
            调整位膨胀顶升气缸初始状态下,
            调整位定位销固定顶升气缸初始状态下1,
            调整位压板限位气缸初始状态缩回,
            调整位压板限位气缸缩回到位,
            ToSafePos,
            AllStAuto,
            Autoing,
            //--------------
            //--------------
            CheckOnlyNextLens,
            PickAutoing,
            AutoStop,
            HoldTrayReset,
            Pausing,

        }
        enStep m_Step;
        public enum enInitStep
        {
            StartLoading,
            載入Machine_Data,
            載入Work_Data,
            系統資料Init,
            系統Init完成,
            enMax,
        }
        enInitStep m_InitStep;
        //**********************
        public DrvIO m_EmgIO, m_AirOk, m_DoorSR1, m_DoorSR2, m_DoorSR3, m_DoorSR4;   //Input I/O
        public DrvIO m_Start, m_Stop, m_Reset;
        public DrvIO m_inSafety, m_OutSafety;
        //******************************
        public DrvIO m_LightTowerR, m_LightTowerG, m_LightTowerY, m_Buzzer;   //Output I/O
        public DrvIO m_LightStart, m_LightStop, m_LightReset;
        /// <summary>
        /// 外部触发循环停止
        /// </summary>
        public DrvIO Isstop;
        //******************************
        public clsMSignalTower m_SgTower = null;
        //public clsCCDSystem m_VisionSystem;

        public bool m_bAutoing = false, m_bPausing = false, b_iSafeDoorShow = true;
        public bool m_CacheConnectState = false;
        bool m_bisEmg = false, m_bAirInsufficient = false;
        public bool m_bCycleStop = false;
        //----------------------
        private double m_dbSpeed;
        public double m_dbAutoingSpeed = 50;
        /// <summary>
        /// 门检查功能
        /// </summary>
        public bool m_bCheckDoorSR = false;

        //  public bool m_checkTestMode = false;
        /// <summary>
        /// 检查软件版本变量
        /// </summary>
        public bool b_Version = true;
        //----------------------

        //**********************
        public Stack<Error> myErrorStack = new Stack<Error>();

        bool m_isShutDown, m_isErrorHappen;
        String m_strWorkDirectory, m_strDataSetPath;
        String m_strLogBaseDirectory;

        狀態[] m_NowStatus = new 狀態[5];
        //************************
        public void ReMoveEmgStatus() { m_bisEmg = false; }
        public void ReMoveAirInsufficient() { m_bAirInsufficient = false; }
        public bool GetisAutoing() { return m_bAutoing; }
        public bool GetisPausing() { return m_bPausing; }
        public String GetWorkDataDirectory() { return m_strWorkDirectory; }
        public String GetWorkDataPath() { return m_strWorkPath; }
        public String GetMachineDataPath() { return m_strMachinePath; }

        //******************************
        private bool GetWorkAndMachinePath(ref string path)
        {
            m_strDataSetPath = path;
            m_strMachinePath = m_strWorkPath = m_strWorkDirectory = "";
            //-----------------
            m_strMachinePath = Application.StartupPath.Replace(@"Cowain_AutoMotion\bin\x64\Debug", @"DataBaseData\Machine.mdb");
            m_strWorkDirectory = Application.StartupPath.Replace(@"Cowain_AutoMotion\bin\x64\Debug", @"DataBaseData\WorkData\");
            m_strWorkPath = Application.StartupPath.Replace(@"Cowain_AutoMotion\bin\x64\Debug", @"DataBaseData\WorkData\MYTEST.xml");
            //GetXmlData(path, "DataSet/PathData", "MachinePath", ref m_strMachinePath);
            //GetXmlData(path, "DataSet/PathData", "WorkDirectory", ref m_strWorkDirectory);
            //GetXmlData(path, "DataSet/PathData", "WorkPath", ref m_strWorkPath);
            return true;
        }
        public bool SaveWorkPath(string strPath)
        {
            //bool bRet=SaveToDataBase(m_strDataSetPath, "Path", "ID_NAME", "WorkPath", "Path", strPath);
            bool bRet = SaveXmlData(m_strDataSetPath, "DataSet/PathData", "WorkPath", strPath);
            return bRet;
        }

        public override void ErrorHappen(ref Error pError)  //異常發生
        {

            myErrorStack.Push(pError);

            //PostMessage(pfrmMain.Handle, frm_Main.WM_ShowErrorDlg, 0, 0);
        }
        //*****************************
        public override void Stop()
        {
            //气缸停止
            HardWareControl.stopGetValve();

            //运行线程停止
            workProcess_RunnerIn.Stop();
            workProcess_AxisTakeIn.Stop();
            //workProcess_AlignmentMode.Stop();
            workProcess_AlignmentMode.Stop();
            workProcess_AxisTakeOut.Stop();
            clsPointsMoveManage.Stop();
            workProcess_RunnerManager.Stop();

            //标志位复位
            MachineDataDefine.StopNG = false;
            RunnerIn.runInHiveProduct = false;
            AxisTakeIn.AxisTakeInHaveProduct = false;
            MachineDataDefine.RobotDownError = false;
            Alignment.调整要料信号 = Alignment.调整位要料信号.中转;
            Alignment.alignProductCompelet = false;
            RunnerOut.outputDownProduct = true;
            OutRunnerOut.outputDownProduct = true;
            AxisTakeIn.runnerNG1 = false;
            AxisTakeIn.runnerNG = false;
            MachineDataDefine.machineState.Isdia_ShowModelShow = false;
            //MachineDataDefine.FirstProduct = true;
            MachineDataDefine.remoteFirstProduct = false;
            IOConvert.getOutputIO(EnumParam_OutputIO.一号机询问流道下料).SetIO(false);
            IOConvert.getOutputIO(EnumParam_OutputIO.二号机询问流道下料).SetIO(false);
            RunnerOut.first = true;
            bool NextStop = false;
            MachineDataDefine.NGmac = false;
            MachineDataDefine.pause = true;//暂停功能
            MachineDataDefine.MachineControlS.continueNG_three.Clear();
            MachineDataDefine.MachineControlS.continueNG_five.Clear();
            if (!m_bisEmg && !MachineDataDefine.machineState.b_UseNullRun && !frm_Maintenance.isOnlineProcessing)
            {
                MachineDataDefine.IsCycleStop = true;
            }
            if (!NextStop)
            {
                m_bCycleStop = false;
                myErrorStack.Clear();
                //-----------------
                m_bAutoing = false;
                m_bPausing = false;
                MachineDataDefine.IsReset = false;
                MachineDataDefine.IsCycleStop = false;
                MachineDataDefine.IsAutoing = false;
                //-----------------
                m_SgTower.Stop();
                m_SgTower.SetLightStatus(false, true, false, false);//停止-黄灯亮
                m_SgTower.TowerLight(clsMSignalTower.enTowerMode.enStop);
                //-----------------
                base.Stop();
            }
        }
        public void IsDoorStop()
        {
            if (MachineDataDefine.IsAutoing)
            {
                if (MachineDataDefine.settingData.Site=="ITKS")
                {
                    MachineDataDefine.pause = false;
                    PauseAuto(false);
                }
                else
                {
                    LogAuto.Notify("安全门打开，设备停止", (int)MachineStation.主监控, LogLevel.Hint);
                    m_bCycleStop = false;
                    myErrorStack.Clear();
                    //-----------------
                    m_bAutoing = false;
                    m_bPausing = false;
                    MachineDataDefine.IsReset = false;
                    MachineDataDefine.IsCycleStop = false;
                    base.Stop();
                }
            }
            else
            {
                Stop();
                LogAuto.Notify("安全门打开，设备停止", (int)MachineStation.主监控, LogLevel.Hint);
                m_bCycleStop = false;
                myErrorStack.Clear();
                m_bAutoing = false;
                m_bPausing = false;
                MachineDataDefine.IsReset = false;
                MachineDataDefine.IsCycleStop = false;
            }
        }
        public override bool LoadMachineData(string strMachinePath)
        {
            return base.LoadMachineData(strMachinePath);
        }
        public override bool LoadWorkData(string strWorkPath)
        {
            m_strWorkPath = strWorkPath;

            int iCheckDoor = 0, iTestMode = 0, m_iCheckTest = 0;
            //-----------------
            GetXmlData(strWorkPath, "WorkData/Machine_Parm", "RunSpeed", ref m_dbAutoingSpeed);
            ////-------
            //GetXmlData(strWorkPath, "WorkData/Machine_Parm", "TestMode", ref iTestMode);
            //m_bTestMode = (iTestMode == 1) ? true : false;
            // MachineDataDefine.m_bTestMode = (iTestMode == 1) ? true : false;
            //---------
            GetXmlData(strWorkPath, "WorkData/Machine_Parm", "CheckDoor", ref iCheckDoor);
            // m_bCheckDoorSR = (iCheckDoor == 1) ? true : false;
            //---------
            //默认是正常工作模式，不再加载测试模式
            //  GetXmlData(strWorkPath, "WorkData/Machine_Parm", "CheckTestMode", ref m_iCheckTest);
            //  m_checkTestMode = (m_iCheckTest == 1) ? true : false;
            return base.LoadWorkData(strWorkPath);
        }
        public bool SaveWorkData(string strWorkPath)
        {
            //-----------------
            SaveXmlData(strWorkPath, "WorkData/Machine_Parm", "RunSpeed", m_dbAutoingSpeed.ToString());
            ////-------
            //   int iTestMode = (m_bTestMode) ? 1 : 0;
            int iTestMode = (m_bTestMode) ? 0 : 0;
            SaveXmlData(strWorkPath, "WorkData/Machine_Parm", "TestMode", iTestMode.ToString());
            //---------
            int iCheckDoor = (m_bCheckDoorSR) ? 1 : 0;
            SaveXmlData(strWorkPath, "WorkData/Machine_Parm", "CheckDoor", iCheckDoor.ToString());
            return true;
        }
        public override void Cycle(ref double dbTime)
        {
            if (MachineDataDefine.IsMainFormLoading != true)
            {
                return;
            }
            #region 急停
            if (!m_bisEmg)
            {
                if (!m_EmgIO.GetValue() && pfrmMain.GetShowViewOK())
                {
                    Thread.Sleep(100);
                    if (!m_EmgIO.GetValue() && pfrmMain.GetShowViewOK())
                    {
                        m_bisEmg = true;
                        m_bHomeCompleted = false;  //設備回Home完成  = false;             
                                                   //----------------------
                        Stop();
                        // PostMessage(pfrmMain.Handle, frm_Main.WM_ShowEMGDlg, 0, 0);
                        StopAuto();

                        Error pError = new Error(ref this.m_NowAddress, "急停被摁下", "", (int)MErrorCode.急停);
                        pError.ErrorHappen(ref pError, Error.ErrorType.錯誤);
                        LogAuto.Notify("急停被按下", (int)MachineStation.主监控, LogLevel.Alarm);

                    }
                }
            }
            #endregion

            #region Door檢知
            if (pfrmMain.GetShowViewOK())
            {
                if (CheckDoors.openDoor() && MachineDataDefine.IsAutoing)
                {
                    IsDoorStop();
                    PostMessage(pfrmMain.Handle, frm_Main.WM_DoorisNotClosed, 0, 0);
                    LogAuto.Notify("安全门报警,设备暂停", (int)MachineStation.主监控, LogLevel.Alarm);
                }
            }
            #endregion
            if (MachineDataDefine.machineState.b_UseHive && !HIVE.HIVEInstance.HIVE_Reveice_Status && !HIVE.HIVEInstance.HIVE_Error)
            {
                HIVE.HIVEInstance.HIVE_Error = true;
                PostMessage(pfrmMain.Handle, frm_Main.WM_HIVEReveiceFail, 0, 0);
                HIVE.HIVEInstance.SaveDateHIVE("HIVE回复失败,设备停止!", HIVE.HiveLogType.Other);
            }
            #region 启动按钮
            if (m_Start.GetValue() && MachineDataDefine.pause && !MachineDataDefine.IsAutoing && GetHomeCompleted() 
                && !MachineDataDefine.machineState.Isdia_ShowModelShow)//考虑在自动排胶中的情况
            {
                LogAuto.Notify("启动按钮按下", (int)MachineStation.主监控, LogLevel.Info);
                if (MachineDataDefine.IsFormOpen)
                {
                    MessageBox.Show(JudgeLanguage.JudgeLag("请检查设备安全门是否已全部关闭！"), JudgeLanguage.JudgeLag("提示"), MessageBoxButtons.OK,
                       MessageBoxIcon.Warning, MessageBoxDefaultButton.Button1, MessageBoxOptions.ServiceNotification);
                    LogAuto.Notify("设备安全门存在未关闭状况！", (int)MachineStation.主监控, LogLevel.Alarm);
                    return;
                }
                if (MachineDataDefine.machineState.b_UseHive)
                {
                    if (new Ping().Send(MESDataDefine.MESLXData.StrHIVEIP, 3000).Status.ToString().Trim() != "Success")
                    {
                        HIVE.HIVEInstance.HIVE_Reveice_Status = false;
                        return;
                    }
                }

                LogAuto.Notify("启动前检查扫码枪通讯状态", (int)MachineStation.主监控, LogLevel.Info);
                if (!pfrmMain.CheckScanerStatus())
                {
                    return;
                }

                StateChoose();
            }
            if (!MachineDataDefine.pause && m_Start.GetValue() && GetHomeCompleted())
            {

                //pfrmMain.ChangeRunPic(enRunstate.enRunning);
                MachineDataDefine.pause = true;
                MachineDataDefine.pMachine.m_LightStart.SetIO(true);
                MachineDataDefine.pMachine.m_LightStop.SetIO(false);
                MachineDataDefine.pMachine.m_LightReset.SetIO(false);
                LogAuto.Notify("设备启动", (int)MachineStation.主监控, LogLevel.Hint);
            }
            #endregion
            #region 停止按钮
            if (m_Stop.GetValue())
            {
                LogAuto.Notify("停止按钮按下", (int)MachineStation.主监控, LogLevel.Hint);
                MachineDataDefine.Button_Stop = true;
                StopAuto();
            }
            #endregion
            #region 复位按钮
            if (m_Reset.GetValue() && !MachineDataDefine.IsAutoing)
            {
                LogAuto.Notify("复位按钮按下", (int)MachineStation.归零, LogLevel.Hint);
                string strShowMessage = "归原";
                DoHome();
            }
            #endregion
            base.Cycle(ref dbTime);
        }
        public override void HomeCycle(ref double dbTime)
        {
            m_HomeStep = (enHomeStep)m_nHomeStep;
            try
            {
                switch (m_HomeStep)
                {
                    case enHomeStep.StartHome:
                        {
                            MachineDataDefine.StopNG = false;
                            MachineDataDefine.RobotDownError = false;
                            MachineDataDefine.NGmac = false;
                            MachineDataDefine.MachineControlS.continueNG_three.Clear();
                            MachineDataDefine.MachineControlS.continueNG_five.Clear();
                            //MachineDataDefine.FirstProduct = true;
                            m_nHomeStep = (int)enHomeStep.判断安全位;
                        }
                        break;
                    case enHomeStep.判断安全位:
                        if (HardWareControl.getInputIO(EnumParam_InputIO.入料龙门夹爪气缸动点).GetValue() || HardWareControl.getInputIO(EnumParam_InputIO.出料龙门夹爪气缸动点).GetValue()
                            || IOConvert.getInputIO(EnumParam_InputIO.一号机入料载具顶升感应信号).GetValue())//判断夹爪是否是松开状态
                        {
                            string str = string.Empty;
                            if (HardWareControl.getInputIO(EnumParam_InputIO.入料龙门夹爪气缸动点).GetValue())
                            {
                                str += "入料龙门夹爪未松开!\n";
                            }
                            if (HardWareControl.getInputIO(EnumParam_InputIO.出料龙门夹爪气缸动点).GetValue())
                            {
                                str += "出料龙门夹爪未松开!\n";
                            }
                            if (IOConvert.getInputIO(EnumParam_InputIO.一号机入料载具顶升感应信号).GetValue())
                            {
                                str += "流线顶升位1有料!\n";
                            }
                            DialogResult dr = MessageBox.Show(JudgeLanguage.JudgeLag(str), JudgeLanguage.JudgeLag("警告"), MessageBoxButtons.OKCancel);
                            if (dr == DialogResult.OK)
                            {
                                m_nHomeStep = (int)enHomeStep.判断安全位;
                                break;
                            }
                            else
                            {
                                StopAuto();
                            }
                            //Error pError = new Error(ref this.m_NowAddress, "回原失败！夹爪气缸未松开或流线顶升位1有料，可能存在载具，请确认", "", (int)MErrorCode.回原警告);
                            //pError.AddErrSloution("确认没有载具", (int)enHomeStep.把夹爪松开);
                            //pError.ErrorHappen(ref pError, Error.ErrorType.錯誤);
                        }
                        else
                        {
                            //if (workProcess_AlignmentMode.isIDLE())
                            //{
                            LogAuto.Notify("开始回原", (int)MachineStation.归零, LogLevel.Info);
                            m_bHomeCompleted = false;
                            m_SgTower.TowerLight(clsMSignalTower.enTowerMode.enDoHome);
                            RunnerIn.runInHiveProduct = false;
                            AxisTakeIn.AxisTakeInHaveProduct = false;
                            //  Alignment.alignAskProduct = false;
                            Alignment.调整要料信号 = Alignment.调整位要料信号.中转;
                            Alignment.alignProductCompelet = false;
                            RunnerOut.outputDownProduct = true;
                            RunnerOut.outputDownProduct = true;
                            OutRunnerOut.outputDownProduct = true;

                            workProcess_RunnerIn.DoHomeStep(0);
                            // workProcess_AxisTakeIn.DoHomeStep(0);
                            workProcess_AlignmentMode.DoHomeStep(0);
                            // workProcess_AxisTakeOut.DoHomeStep(0);
                            workProcess_RunnerManager.DoHomeStep(0);
                            m_nHomeStep = (int)enHomeStep.前后龙门回原;
                            //}
                        }
                        break;
                    case enHomeStep.前后龙门回原:
                        if (workProcess_AlignmentMode.GetHomeCompleted())
                        {
                            workProcess_AxisTakeIn.DoHomeStep(0);
                            workProcess_AxisTakeOut.DoHomeStep(0);
                            m_nHomeStep = (int)enHomeStep.Work_HomeCompleted;
                        }
                        break;
                    case enHomeStep.把夹爪松开:
                        HardWareControl.getValve(EnumParam_Valve.入料龙门取料夹爪气缸).Close();
                        HardWareControl.getValve(EnumParam_Valve.出料龙门夹爪气缸).Close();
                        m_nHomeStep = (int)enHomeStep.等待夹爪松开;
                        break;
                    case enHomeStep.等待夹爪松开:
                        if (HardWareControl.getValve(EnumParam_Valve.入料龙门取料夹爪气缸).isIDLE() && HardWareControl.getValve(EnumParam_Valve.出料龙门夹爪气缸).isIDLE())
                        {
                            m_nHomeStep = (int)enHomeStep.判断安全位;
                        }
                        break;
                    case enHomeStep.Work_HomeCompleted:
                        if (workProcess_RunnerIn.GetHomeCompleted()
                            && workProcess_AxisTakeIn.GetHomeCompleted()
                            && workProcess_AlignmentMode.GetHomeCompleted()
                            && workProcess_AxisTakeOut.GetHomeCompleted()
                            && workProcess_RunnerManager.GetHomeCompleted())
                        {
                            m_nHomeStep = (int)enHomeStep.HomeCompleted;
                        }
                        break;
                    case enHomeStep.HomeCompleted:
                        {
                            m_bHomeCompleted = true;
                            LogAuto.Notify("三色灯为待命状态---黄灯亮", (int)MachineStation.归零, LogLevel.Info);
                            m_SgTower.Stop();
                            m_SgTower.SetLightStatus(false, true, false, false);//归原完成-黄灯亮
                            PostMessage(pfrmMain.Handle, frm_Main.WM_HomeCompleted, 0, 0);
                            m_Status = 狀態.待命;
                            MachineDataDefine.MachineLightEumn = MachineLightEumn.程序回原成功待启动;
                            LogAuto.Notify("归零---", (int)MachineStation.归零, LogLevel.Hint);
                        }
                        break;
                }
            }
            catch
            {
                m_bHomeCompleted = false;
                LogAuto.Notify("归原失败:" + m_HomeStep, (int)MachineStation.归零, LogLevel.Alarm);
            }
            base.HomeCycle(ref dbTime);
        }
        public override void StepCycle(ref double dbTime)
        {
            m_Step = (enStep)m_nStep;
            if (MachineDataDefine.pause)
            {
                switch (m_Step)
                {
                    //---------------------------
                    #region   Auto
                    case enStep.StartAuto:
                        {
                            // MachineDataDefine.machineState.UpLoadError = 0;
                            //新增内容


                            //if (frm_Main.formData.ChartTime1.RunStatus == ChartTime.MachineStatus.error_down)
                            //{
                            //    pError = new Error(ref this.m_NowAddress, "无法从DownTime直接切换到Running,请手动切换到Running或Engineering!", "", (int)MErrorDefine.MErrorCode.HIVE通讯失败);
                            //    pError.ErrorHappen(ref pError, Error.ErrorType.錯誤);

                            //}
                            //else
                            //{
                            //frm_Main.formData.ChartTime1.StartRun();
                            //frm_Main.formData.ChartTime1.Start();
                            //m_SgTower.TowerLight(clsMSignalTower.enTowerMode.enAutoRuning);
                            HardWareControl.movePoint(EnumParam_Point.调整原点);
                            HardWareControl.movePoint(EnumParam_Point.横移X轴待待命位);
                            HardWareControl.movePoint(EnumParam_Point.前龙门取料位);
                            //HardWareControl.movePoint(EnumParam_Point.后龙门取料待命位);
                            HardWareControl.movePoint(EnumParam_Point.后龙门取料位);
                            IOConvert.getValve(EnumParam_Valve.一号机入料载具阻挡气缸).Open();
                            IOConvert.getValve(EnumParam_Valve.一号机流道阻挡气缸).Open();
                            IOConvert.getValve(EnumParam_Valve.一号机入料载具顶升气缸上).Close();
                            IOConvert.getValve(EnumParam_Valve.一号机出料前顶升气缸上).Open();
                            //HardWareControl.getValve(EnumParam_Valve.外侧出料口位后顶升气缸上).Close();
                            //HardWareControl.getValve(EnumParam_Valve.外侧出料口位后顶升气缸上).Open();
                            m_nStep = (int)enStep.调整位膨胀气缸初始状态回;
                            //}
                        }
                        break;
                    case enStep.调整位膨胀气缸初始状态回:

                        LogAuto.Notify("调整位膨胀气缸关闭！", (int)MachineStation.主监控, LogLevel.Info);
                        HardWareControl.getValve(EnumParam_Valve.调整位膨胀气缸).Close();
                        //timerDelay.Enabled = false;
                        //timerDelay.Interval = 100;
                        //timerDelay.Start();
                        m_nStep = (int)enStep.调整位膨胀顶升气缸初始状态下;

                        break;
                    case enStep.调整位膨胀顶升气缸初始状态下:
                        if (HardWareControl.getValve(EnumParam_Valve.调整位膨胀气缸).isIDLE())
                        {
                            LogAuto.Notify("调整位膨胀顶升气缸下！", (int)MachineStation.主监控, LogLevel.Info);
                            HardWareControl.getValve(EnumParam_Valve.调整位膨胀顶升气缸).Close();
                            m_nStep = (int)enStep.调整位定位销固定顶升气缸初始状态下1;
                        }
                        break;
                    case enStep.调整位定位销固定顶升气缸初始状态下1:
                        if (HardWareControl.getValve(EnumParam_Valve.调整位膨胀顶升气缸).isIDLE())
                        {
                            LogAuto.Notify("调整位定位销固定顶升气缸下", (int)MachineStation.主监控, LogLevel.Info);
                            HardWareControl.getValve(EnumParam_Valve.调整位定位销固定顶升气缸上).Close();
                            m_nStep = (int)enStep.调整位压板限位气缸初始状态缩回;
                        }
                        break;
                    case enStep.调整位压板限位气缸初始状态缩回:
                        if (HardWareControl.getValve(EnumParam_Valve.调整位定位销固定顶升气缸上).isIDLE())
                        {
                            LogAuto.Notify("调整位压板限位气缸回", (int)MachineStation.主监控, LogLevel.Info);
                            HardWareControl.getValve(EnumParam_Valve.调整位压板限位气缸).Open();
                            m_nStep = (int)enStep.调整位压板限位气缸缩回到位;
                        }
                        break;
                    case enStep.调整位压板限位气缸缩回到位:
                        if (HardWareControl.getValve(EnumParam_Valve.调整位压板限位气缸).isIDLE())
                        {
                            LogAuto.Notify("调整位压板限位气缸回到位", (int)MachineStation.主监控, LogLevel.Info);
                            // HardWareControl.getValve(EnumParam_Valve.调整位压板限位气缸).Close();
                            m_nStep = (int)enStep.ToSafePos;
                        }
                        break;

                    case enStep.ToSafePos:
                        if (HardWareControl.getPointIdel(EnumParam_Point.调整原点) && HardWareControl.getPointIdel(EnumParam_Point.横移X轴待待命位)
                            && HardWareControl.getPointIdel(EnumParam_Point.前龙门待命位) && HardWareControl.getPointIdel(EnumParam_Point.后龙门待命位))
                        {
                            //clsDispenser pDis = m_DispenserAuto.m_DispenserSt.m_Dispenser;
                            //if (pDis.m_motZ.isIDLE())   
                            // Alignment.alignAskProduct = true;
                            Alignment.流道NG抛料 = false;
                            Alignment.下料 = false;
                            Alignment.NG下料 = false;
                            RunnerIn.b_OutProduct = false;
                            m_CacheConnectState = true;
                            Alignment.调整要料信号 = Alignment.调整位要料信号.要料;
                            m_nStep = (int)enStep.AllStAuto;
                        }
                        break;
                    case enStep.AllStAuto:
                        //设备开始工作
                        //if (m_DispenserAuto.isIDLE())
                        //{
                        //    if (m_RunnerAuto != null)
                        //        m_RunnerAuto.RunnerStartAuto();
                        //    //-------------
                        //    m_DispenserAuto.DispenserStationAuto(m_dbAutoingSpeed);
                        //    m_nStep = (int)enStep.Autoing;
                        //}
                        //else
                        //{
                        //    m_DispenserAuto.Stop();
                        //}
                        if (workProcess_RunnerIn.isIDLE())
                        {
                            workProcess_RunnerIn.DoStep(0);
                        }
                        if (workProcess_AxisTakeIn.isIDLE())
                        {
                            workProcess_AxisTakeIn.DoStep(0);
                        }
                        if (workProcess_AxisTakeOut.isIDLE())
                        {
                            workProcess_AxisTakeOut.DoStep(0);
                        }
                        if (workProcess_AlignmentMode.isIDLE())
                        {
                            workProcess_AlignmentMode.DoStep(0);
                        }
                        if (workProcess_RunnerManager.isIDLE())
                        {
                            workProcess_RunnerManager.DoStep(0);
                        }
                        m_nStep = (int)enStep.Autoing;
                        break;
                    case enStep.Autoing:
                        if (MachineDataDefine.IsAutoing == false)
                        {
                            //循环停止
                            //frm_Main.formData.ChartTime1.StartRun(); 2022-04-27
                            //設備停止
                            m_nStep = (int)enStep.AutoStop;
                        }
                        break;
                    //#endregion
                    case enStep.AutoStop:
                        //新增内容
                        //frm_Main.formData.ChartTime1.StartWait();
                        // MachineDataDefine.MachineControlS.IsAutoing = false;
                        MachineDataDefine.IsCycleStop = false;
                        //MDataDefine.m_bPastingHeadReady = true;
                        //  MachineDataDefine.MachineControlS.m_StationStop = false;
                        Stop();
                        m_bAutoing = false;
                        m_CacheConnectState = false;
                        m_Status = 狀態.待命;
                        break;
                    #endregion
                    //--------------------------------
                    case enStep.Pausing:
                        {
                            //m_pickAutoRun[0].m_Status = 狀態.暫停;
                            //m_pickAutoRun[1].m_Status = 狀態.暫停;
                            //m_pickAutoRun[0].m_pPickSt.m_Status = 狀態.暫停;
                            //m_pickAutoRun[1].m_pPickSt.m_Status = 狀態.暫停;
                            //m_pDisUvAuto.m_Status = 狀態.暫停;
                        }
                        break;
                }
                base.StepCycle(ref dbTime);
            }
        }

        bool light = false;
        int indexLight = 0;
        int indexLight1 = 0;
        int indexLight2 = 0;
        //线程  刷新面板三个按钮和胶水报警等内容
        private void refreshLightAndCheckController()
        {
            while (true)
            {
                if (MachineDataDefine.MachineLightEumn == MachineLightEumn.程序回原成功待启动)
                {//回原结束，待启动
                    m_LightReset.SetIO(false);
                    m_LightStop.SetIO(false);
                    indexLight++;
                    if (indexLight > 6)
                    {
                        indexLight = 0;
                        light = !light;
                        if (light)
                            m_LightStart.SetIO(true);
                        else
                            m_LightStart.SetIO(false);
                    }
                }
                if (MachineDataDefine.MachineLightEumn == MachineLightEumn.程序待回原)
                {//程序开始时
                    m_LightStart.SetIO(false);
                    m_LightStop.SetIO(false);
                    indexLight1++;
                    if (indexLight1 > 6)
                    {
                        indexLight1 = 0;
                        light = !light;
                        if (light)
                            m_LightReset.SetIO(true);
                        else
                            m_LightReset.SetIO(false);
                    }
                }

                if (MachineDataDefine.MachineLightEumn == MachineLightEumn.程序回原中)
                {//程序开始时
                    m_LightStart.SetIO(false);
                    m_LightStop.SetIO(false);
                    m_LightReset.SetIO(true);
                }

                if (MachineDataDefine.MachineLightEumn == MachineLightEumn.程序启动中)
                {//程序开始时
                    m_LightStart.SetIO(true);
                    m_LightStop.SetIO(false);
                    m_LightReset.SetIO(false);
                }
                if (MachineDataDefine.MachineLightEumn == MachineLightEumn.程序停止中)
                {//程序开始时
                    m_LightStart.SetIO(false);
                    m_LightStop.SetIO(true);
                    m_LightReset.SetIO(false);
                }

                //700ms刷一次
                if (GetHomeCompleted())
                {
                    indexLight2++;
                    if (indexLight2 > 7)
                    {
                        indexLight2 = 0;
                    }
                }
                Thread.Sleep(100);
            }
        }
        //******************************
        private void SetIOs()
        {
            #region Input I/O
            m_EmgIO = HardWareControl.getInputIO(EnumParam_InputIO.急停按钮);
            m_Start = HardWareControl.getInputIO(EnumParam_InputIO.启动按钮);
            m_Stop = HardWareControl.getInputIO(EnumParam_InputIO.停止按钮);
            m_Reset = HardWareControl.getInputIO(EnumParam_InputIO.复位按钮);
            //  m_inSafety = StaticParam.InputDictionary1["安全光栅"];
            m_LightTowerR = HardWareControl.getOutputIO(EnumParam_OutputIO.三色灯_红灯);
            m_LightTowerY = HardWareControl.getOutputIO(EnumParam_OutputIO.三色灯_黄灯);
            m_LightTowerG = HardWareControl.getOutputIO(EnumParam_OutputIO.三色灯_绿灯);
            m_Buzzer = HardWareControl.getOutputIO(EnumParam_OutputIO.三色灯_蜂鸣器);
            //--------------------
            m_LightStop = HardWareControl.getOutputIO(EnumParam_OutputIO.停止灯);
            m_LightReset = HardWareControl.getOutputIO(EnumParam_OutputIO.复位灯);
            m_LightStart = HardWareControl.getOutputIO(EnumParam_OutputIO.启动灯);
            #endregion
            //*******************************************************
        }
        public void StateChoose()
        {
            if (!MachineDataDefine.machineState.Isdia_ShowModelShow)
            {
                if (MachineDataDefine.b_UseLAD)
                {
                    if (MachineDataDefine.LADModel == 2)
                    {
                        MachineDataDefine.machineState.b_UseMes = false;
                        MachineDataDefine.machineState.b_UsePDCA = false;
                        MachineDataDefine.machineState.b_UseHive = true;
                    }
                    else
                    {
                        MachineDataDefine.machineState.b_UseMes = true;
                        MachineDataDefine.machineState.b_UsePDCA = true;
                        MachineDataDefine.machineState.b_UseHive = true;
                    }
                }
                MachineDataDefine.machineState.Isdia_ShowModelShow = true;
                //m_SgTower.TowerLight(clsMSignalTower.enTowerMode.enAutoRuning);
                PostMessage(pfrmMain.Handle, frm_Main.WM_AutoStart, 0, 0);
            }
        }
        public void StartAuto(double dbSpeed = 100)
        {
            HIVE.HIVEInstance.CanReadGluePathCount = false;
            //当读胶路速度时不获取行数
            HIVE.HIVEInstance.CanReadGluePathCount = true;
            HIVE.HIVEInstance.last_one_time = DateTime.Now;
            //如果是正常作料，判断CCD与PDCA是否连上，
            MachineDataDefine.MachineLightEumn = MachineLightEumn.程序启动中;
            LogAuto.Notify("自动运行----开启", (int)MachineStation.主监控, LogLevel.Hint);
            Stop();
            //LogAuto.Notify("自动流程开启", (int)MachineStation.主);
            MachineDataDefine.IsCycleStop = false;

            //MESDataDefine.StrCarryBarCodeS[1] = "";
            //------------------
            MachineDataDefine.IsAutoing = true;
            MachineDataDefine.IsAlarmShow = false;
            m_bAutoing = true;
            MachineDataDefine.IsReset = false;
            m_Mode = enMode.自動;
            m_dbSpeed = dbSpeed;
            int doStep = (int)enStep.StartAuto;
            bool bRet = DoStep(doStep);
            if (bRet)
            {
                frm_Main.m_OnError = false;
            }
            MachineDataDefine.MachineLightEumn = MachineLightEumn.程序启动中;
            b_iSafeDoorShow = false;
            //return bRet;
        }

        /// <summary>
        /// 停止
        /// </summary>
        public void StopAuto(bool stop = true)
        {
            if (stop)
            {
                PostMessage(pfrmMain.Handle, frm_Main.WM_MalStop, 0, 0);
            }

            MachineDataDefine.MachineLightEumn = MachineLightEumn.程序停止中;
            m_LightStart.SetIO(false);
            m_LightStop.SetIO(true);
            m_LightReset.SetIO(false);


            MachineDataDefine.IsAutoing = false;
            Stop();
            LogAuto.Notify("设备停止", (int)MachineStation.主监控, LogLevel.Hint);
            m_CacheConnectState = false;
            NeedRef = true;
        }

        /// <summary>
        /// 归零
        /// </summary>
        /// <returns></returns>
        public bool DoHome()
        {
            DialogResult result = MessageBox.Show(JudgeLanguage.JudgeLag("设备即将归零，检查是否清空载具"), JudgeLanguage.JudgeLag("提示"), MessageBoxButtons.OKCancel,
                MessageBoxIcon.Warning, MessageBoxDefaultButton.Button1, MessageBoxOptions.ServiceNotification);
            if (result != DialogResult.OK)
            {
                return false;
            }
            MachineDataDefine.IsReset = false;
            MachineDataDefine.MachineLightEumn = MachineLightEumn.程序回原中;
            m_bHomeCompleted = false;
            //  Stop();
            //  workProcess_AlignmentMode.Stop();
            int doStep = (int)enHomeStep.StartHome;
            bool bRet = DoHomeStep(doStep);
            if (bRet)
            {
                frm_Main.m_OnError = false;
            }
            return bRet;
        }
        /// <summary>
        /// 暂停
        /// </summary>
        public void PauseAuto(bool stop = true)
        {
            if (stop)
            {
                PostMessage(pfrmMain.Handle, frm_Main.WM_MalPause, 0, 0);
            }
            else
            {
                MachineDataDefine.pMachine.m_LightStart.SetIO(false);
                MachineDataDefine.pMachine.m_LightStop.SetIO(true);
                MachineDataDefine.pMachine.m_LightReset.SetIO(false);
                IOConvert.getOutputIO(EnumParam_OutputIO.一号机入料流道步进运行).SetIO(false);
                IOConvert.getOutputIO(EnumParam_OutputIO.一号机中间流道步进运行).SetIO(false);
                IOConvert.getOutputIO(EnumParam_OutputIO.一号机出料流道步进运行).SetIO(false);
            }
            MachineDataDefine.MachineLightEumn = MachineLightEumn.程序暂停中;
            m_bAutoing = false;
            if (!MachineDataDefine.machineState.b_Usehummer)//蜂鸣器未禁用
            {
                MachineDataDefine.pMachine.m_SgTower.SetBuzzerOff();
            }
            //m_LightStart.SetIO(false);
            //m_LightStop.SetIO(false);
            //m_LightReset.SetIO(true);
        }
        public void EnablePause()
        {
            m_bPausing = true;
        }
        public void DisablePause()
        {
            m_bPausing = false;
            pfrmMain.ChangeRunPic(enRunstate.enPause);
        }
        /// <summary>
        /// 将界面切换到Alarm界面
        /// </summary>
        private void ChangeToAlarm()
        {
            PostMessage(pfrmMain.Handle, frm_Main.WM_ChangeToAlarming, 0, 0);
        }

        internal bool ResServer()
        {
            if (MachineDataDefine.machineState.Usecache)
            {
                try
                {
                    if (otherMachine.socketSever._listener != null)
                    {
                        otherMachine.socketSever.Close();//关闭当前的TcpListener
                        otherMachine.socketSever._listener = null;//释放资源
                    }
                    return otherMachine.socketSever.Start(MachineDataDefine.machineState.ServerPort.ToString());
                }
                catch
                {
                    return false;
                }
            }
            return false;
        }

        internal bool CloseServer()
        {
            try
            {
                otherMachine.socketSever.Close();
                otherMachine.socketSever._listener = null;//释放资源
                return true;
            }
            catch
            {
                return false;
            }
        }

        public void ErrorToMes(string msg)
        {
            Error pError = new Error(ref this.m_NowAddress, msg, "", (int)MErrorCode.软件版本与MES要求使用的版本不符合);
            pError.ErrorHappen(ref pError, Error.ErrorType.錯誤);
        }
    }
}
