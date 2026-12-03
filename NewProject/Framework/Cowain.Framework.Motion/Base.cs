using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Threading;
using System.Xml;
using MotionBase;
using Inovance.InoMotionCotrollerShop.InoServiceContract.EtherCATConfigApi;
using OpenOffice_Connect;
using System.IO;
using System.Reflection;
using Cowain_AutoMachine.Flow.IO_Cylinder;
using System.Windows.Forms;

namespace MotionBase
{
    /// <summary>
    /// 所有流程节点（机器、工位、轴、阀……）的基类。
    ///
    /// 核心模型：
    /// 1. 每个节点有父节点和 ChildList，形成一棵流程树；
    /// 2. 状态：初始化 / 待命 / 動作中 / 回HOME中 / 錯誤發生 等；
    /// 3. DoStep(i) 进入自动步骤，DoHomeStep(i) 进入回 Home 步骤；
    /// 4. Cycle() 根据状态把控制权交给 StepCycle() 或 HomeCycle()；
    /// 5. 具体工位通过重写 StepCycle/HomeCycle 实现自己的状态机。
    ///
    /// 注意：
    /// - StepCycle/HomeCycle 每次只推进一步，不要在里面写死循环；
    /// - 旧项目使用 StartInitial() + 每节点一个线程；
    /// - 新骨架可以使用自己的调度器，只复用本类提供的状态模型。
    /// </summary>
    public class Base
    {
        #region Base建構式&解構式
        /// <summary>
        /// 创建根节点（没有父节点）。
        /// 根节点负责启动初始化线程和整棵流程树。
        /// </summary>
        public Base()
        {
            //----------------
            mTimer = new System.Timers.Timer(1000);
            mTimer.Elapsed += new System.Timers.ElapsedEventHandler(OnTimedEvent);
            timerDelay = new System.Timers.Timer(1000);
            timerDelay.Elapsed += new System.Timers.ElapsedEventHandler(OnTimedEvent1);
            //----------------
            m_NowAddress = this;
            m_Parent = null;
            m_nID = m_SolutionID = 0;
            m_nErrCodeBase = 0;
            m_nRetCode = (int)ErrorDefine.enErrorCode.程式未Initial;
            m_bisEStop = m_bisInterLock = false;
            m_Status = 狀態.初始化;
        }
        /// <summary>
        /// 创建子节点。
        /// </summary>
        /// <param name="parent">父节点。</param>
        /// <param name="bAddBaseAddress">
        /// true 时自动把自己加入父节点的 ChildList；
        /// false 时需要父节点手动 AddBase（旧代码多采用这种写法）。
        /// </param>
        public Base(Base parent, bool bAddBaseAddress = false)
        {
            //----------------
            mTimer = new System.Timers.Timer(1000);
            mTimer.Elapsed += new System.Timers.ElapsedEventHandler(OnTimedEvent);

            timerDelay = new System.Timers.Timer(1000);
            timerDelay.Elapsed += new System.Timers.ElapsedEventHandler(OnTimedEvent1);
            //----------------
            m_NowAddress = this;
            m_Parent = parent;
            m_nID = m_SolutionID = 0;
            m_nErrCodeBase = 0;
            m_bisEStop = m_bisInterLock = false;
            //-----------------
            if (bAddBaseAddress)
                AddBase(ref m_NowAddress);
            //-----------------
            m_Status = 狀態.初始化;
        }
        /// <summary>
        /// 创建子节点，并指定该节点的错误码基准值。
        /// 节点抛错时，最终错误码通常由 ErrCodeBase + 内部偏移组成。
        /// </summary>
        /// <param name="parent">父节点。</param>
        /// <param name="ErrCodeBase">错误码基准值。</param>
        public Base(Base parent, int ErrCodeBase = 0)
        {
            //----------------
            mTimer = new System.Timers.Timer(1000);
            mTimer.Elapsed += new System.Timers.ElapsedEventHandler(OnTimedEvent);
            //----------------
            m_NowAddress = this;
            m_Parent = parent;
            m_nID = m_SolutionID = 0;
            m_nErrCodeBase = ErrCodeBase;
            m_bisEStop = m_bisInterLock = false;
            m_Status = 狀態.初始化;
        }
        /// <summary>
        /// 创建带站号、数据库表名和中文名的子节点。
        /// 常用于电机、气缸等需要从 Machine.mdb 读取参数的硬件节点。
        /// </summary>
        /// <param name="parent">父节点。</param>
        /// <param name="nStation">站号。</param>
        /// <param name="TableName">Machine.mdb 中的表名。</param>
        /// <param name="strCName">中文显示名。</param>
        /// <param name="bAddBaseAddress">是否自动加入父节点 ChildList。</param>
        public Base(Base parent, int nStation, String TableName, String strCName, bool bAddBaseAddress = false)
        {
            //----------------
            mTimer = new System.Timers.Timer(1000);
            mTimer.Elapsed += new System.Timers.ElapsedEventHandler(OnTimedEvent);
            //----------------
            m_NowAddress = this;
            m_Parent = parent;
            m_nID = m_SolutionID = 0;
            m_nStation = nStation;
            m_nErrCodeBase = 0;
            m_TableName = TableName;
            m_strCName = strCName;
            m_bisEStop = m_bisInterLock = false;
            //-----------------
            if (bAddBaseAddress)
                AddBase(ref m_NowAddress);
            //-----------------
            m_Status = 狀態.初始化;
        }
        /// <summary>
        /// 创建带站号和错误码基准的子节点。
        /// 表名/中文名使用空字符串。
        /// </summary>
        public Base(Base parent, int nStation, int ErrCodeBase = 0)
        {
            //----------------
            mTimer = new System.Timers.Timer(1000);
            mTimer.Elapsed += new System.Timers.ElapsedEventHandler(OnTimedEvent);
            //----------------
            m_NowAddress = this;
            m_Parent = parent;
            m_nID = m_SolutionID = 0;
            m_nStation = nStation;
            m_nErrCodeBase = ErrCodeBase;
            m_TableName = "";
            m_strCName = "";
            m_bisEStop = m_bisInterLock = false;
            m_Status = 狀態.初始化;
        }
        /// <summary>
        /// 创建完整的子节点：站号 + 表名 + 中文名 + 错误码基准。
        /// 旧项目工位类通常使用这个重载。
        /// </summary>
        public Base(Base parent, int nStation, String TableName, String strCName, int ErrCodeBase = 0)
        {
            //----------------
            mTimer = new System.Timers.Timer(1000);
            mTimer.Elapsed += new System.Timers.ElapsedEventHandler(OnTimedEvent);
            //----------------
            m_NowAddress = this;
            m_Parent = parent;
            m_nID = m_SolutionID = 0;
            m_nStation = nStation;
            m_nErrCodeBase = ErrCodeBase;
            m_TableName = TableName;
            m_strCName = strCName;
            m_bisEStop = m_bisInterLock = false;
            m_Status = 狀態.初始化;
        }

        /// <summary>
        /// 析构：标记释放并清空子节点列表，让初始化线程退出。
        /// </summary>
        ~Base()
        {
            ReleaseChilds();
        }
        #endregion

        //↓↓↓↓↓↓↓↓↓↓↓↓↓↓↓↓↓↓↓↓↓↓↓↓↓↓↓↓↓↓↓↓↓↓↓↓↓↓

        /// <summary>
        /// 根节点的初始化线程（由 StartInitial 创建）。
        /// 只属于根节点，负责：建卡、读 MDB、给子节点建步骤线程、进入 Cycle。
        /// </summary>
        private static Thread CycleThread = null;

        /// <summary>Access 数据库操作对象（读取 Machine.mdb）。</summary>
        protected Sys_DataBase oDB = null;

        /// <summary>MDB 加载辅助对象（AddMDBMachineData），Init 阶段创建。</summary>
        protected static AddMDBMachineData oDB_load = null;

        /// <summary>子节点列表：key 为父节点内部分配的序号。</summary>
        public Dictionary<int, Base> ChildList = new Dictionary<int, Base>();

        /// <summary>上一次 Cycle 的耗时（毫秒），用于负载/扫描时间统计。</summary>
        private double m_dbScanTime;

        /// <summary>指向自身的引用。AddBase(ref m_NowAddress) 需要传引用。</summary>
        public Base m_NowAddress;

        /// <summary>EtherCAT 轴卡对象，由初始化线程创建。</summary>
        DrvECatCard m_Card0;

        /// <summary>初始化线程 DoThread 当前所处的步骤（0=初始化，5=正常循环，100+=重启卡）。</summary>
        int iStep = 0;

        /// <summary>Base.Stop() 时短暂置 true；Cycle 看到它会提前返回。</summary>
        private bool m_isStop = false;

        /// <summary>对象释放标记，析构时置 true，初始化线程看到后退出。</summary>
        private bool m_isRelease = false;

        /// <summary>硬件/数据初始化是否已完成。</summary>
        private bool m_bisInitCompleted = false;

        /// <summary>父节点；根节点为 null。</summary>
        protected Base m_Parent;

        /// <summary>Machine.mdb 表名、中文名、英文名（用于数据库/日志）。</summary>
        protected String m_TableName, m_strCName, m_strEName;

        /// <summary>子节点内部序号、方案 ID。</summary>
        protected int m_nID, m_SolutionID;

        /// <summary>站号；m_nCheckCount 为历史遗留计数，当前基本未使用。</summary>
        protected int m_nStation, m_nCheckCount = 0;

        /// <summary>错误码基准值、当前初始化返回码。</summary>
        protected int m_nErrCodeBase, m_nRetCode;

        /// <summary>自动流程当前步骤、回 Home 当前步骤。</summary>
        protected int m_nStep, m_nHomeStep;

        /// <summary>急停/互锁标记。为 true 时 DoStep/DoHomeStep 会被拒绝。</summary>
        protected bool m_bisEStop, m_bisInterLock;

        /// <summary>工作数据路径、Machine.mdb 路径、MDB 机器数据路径。</summary>
        protected String m_strWorkPath = "", m_strMachinePath = "", m_strMDBMachinePath = "";

        /// <summary>一次性定时器，初始化阶段用于控制步骤间隔。</summary>
        System.Timers.Timer mTimer;

        /// <summary>公开的一次性延时定时器，工位流程常用它做“等待 N 毫秒”。</summary>
        public System.Timers.Timer timerDelay;

        /// <summary>mTimer 到时后自动停止。</summary>
        private void OnTimedEvent(object source, System.Timers.ElapsedEventArgs e) { mTimer.Enabled = false; }

        /// <summary>timerDelay 到时后自动停止。</summary>
        private void OnTimedEvent1(object source, System.Timers.ElapsedEventArgs e) { timerDelay.Enabled = false; }

        /// <summary>全局错误栈：子节点抛错会一路向上，最终压到根节点这里。</summary>
        private static Stack<Error> ErrorStack = new Stack<Error>();

        /// <summary>全局错误文本栈（ErrorMessage 使用）。</summary>
        private static Stack<String> ErrorMessageStack = new Stack<String>();

        /// <summary>硬件节点计数器（历史统计用途）。</summary>
        protected static int m_nMotoCount = 0, m_nValveCount = 0, m_nTimerCount = 0, m_nIOCount = 0;

        /// <summary>电机列表：按名称索引，LoadMachineData 时填满。</summary>
        public static Dictionary<string, DrvMotor> MotorList = new Dictionary<string, DrvMotor>();

        /// <summary>气缸/阀列表：按名称索引。</summary>
        protected static Dictionary<string, DrvValve> ValveList = new Dictionary<string, DrvValve>();

        /// <summary>定时器节点列表：按序号索引。</summary>
        protected static Dictionary<int, Base> TimerList = new Dictionary<int, Base>();

        /// <summary>全部 IO 列表：按序号索引。</summary>
        protected static Dictionary<int, DrvIO> IOList = new Dictionary<int, DrvIO>();

        /// <summary>输入 IO：按名称索引（X 点）。</summary>
        protected static Dictionary<string, DrvIO> InputsIOList = new Dictionary<string, DrvIO>();

        /// <summary>输出 IO：按名称索引（Y 点）。</summary>
        protected static Dictionary<string, DrvIO> OutputsIOList = new Dictionary<string, DrvIO>();

        /// <summary>数据库访问锁，避免多线程同时打开 Access 连接。</summary>
        private static object obj = new object();

        /// <summary>
        /// 确认安全门已经打开。
        /// 由安全门/门锁逻辑维护，供流程判断设备是否处于安全状态。
        /// </summary>
        public static bool KnowDoorOpen = false;

        //↑↑↑↑↑↑↑↑↑↑↑↑↑↑↑↑↑↑↑↑↑↑↑↑↑↑↑↑↑↑↑↑↑↑↑↑↑↑

        /// <summary>
        /// 节点状态。
        ///
        /// 典型流转：
        /// 初始化 --Init()--> 待命
        /// 待命 --DoStep()--> 動作中 --StepCycle 完成--> 待命
        /// 待命 --DoHomeStep()--> 回HOME中 --HomeCycle 完成--> 待命
        /// 任意状态 --ErrorHappen()--> 錯誤發生 / ALARM
        /// 急停、暫停由上层安全/暂停逻辑设置。
        /// </summary>
        public enum 狀態  //狀態
        {
            初始化,
            待命,
            準備動作中,
            動作中,
            回HOME中,
            錯誤發生,
            ALARM,
            急停,
            暫停,
        }

        /// <summary>运行模式：自动 / 手动 / 维护 / 未知。</summary>
        public enum enMode
        {
            自動,
            手動,
            維護,
            未知,
        }

        /// <summary>参数存储方式：Access MDB 或文本/XML。</summary>
        public enum enSystemDataBaseType
        {
            enMDB,
            enTXT,
        }

        /// <summary>当前节点使用的参数存储方式。</summary>
        public enSystemDataBaseType m_SystemDataBaseType = enSystemDataBaseType.enMDB;

        /// <summary>
        /// 初始化时是否为每个子节点创建独立步骤线程。
        /// 旧架构为 true；新单线程框架在调用 StartInitial 前设为 false，
        /// 由根节点的 Cycle 递归 Tick 所有子节点。
        /// </summary>
        public bool CreateChildStepThreads = true;

        /// <summary>当前节点状态，决定 Cycle() 调 StepCycle 还是 HomeCycle。</summary>
        public 狀態 m_Status;

        /// <summary>当前运行模式。</summary>
        public enMode m_Mode;

        /// <summary>回 Home 是否完成；根节点用它汇总整棵树的回 Home 状态。</summary>
        public bool m_bHomeCompleted = false;

        /// <summary>测试模式标记（旧项目/调试用）。</summary>
        public bool m_bTestMode = false;

        /// <summary>当前登录用户权限（由登录流程设置）。</summary>
        public Sys_Define.enPasswordType m_LoginUser;

        /// <summary>轴卡名称与版本，初始化时由 ImcApi 读取。</summary>
        public string StrCardName = "汇川";
        public string StrCardVersion = "None";

        /// <summary>ImcApi 返回的版本号数组。</summary>
        private Int16[] pVersion = new Int16[7];

        /// <summary>
        /// 把子节点加入当前节点的 ChildList。
        /// 注意：传入的是 ref，内部会把子节点的 m_NowAddress 存下来。
        /// 旧代码通常写成：parent.AddBase(ref child.m_NowAddress);
        /// </summary>
        /// <param name="BaseAddress">子节点引用。</param>
        /// <returns>成功返回 true。</returns>
        public bool AddBase(ref Base BaseAddress)
        {
            try
            {
                ChildList.Add(m_nID, BaseAddress);
                m_nID++;
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }

        /// <summary>
        /// 释放子节点：置释放标记、清空 ChildList、重置序号。
        /// 初始化线程看到 m_isRelease 后会退出。
        /// </summary>
        void ReleaseChilds()
        {
            m_isRelease = true;
            ChildList.Clear();
            //MotorList.Clear();
            m_nMotoCount = m_nID = 0;
        }
        //*****************************************

        /// <summary>返回站号。</summary>
        public int GetStationNo() { return m_nStation; }

        /// <summary>返回中文名（日志/界面使用）。</summary>
        internal string GetCName() { return m_strCName; }

        /// <summary>返回 Machine.mdb 表名。</summary>
        internal string GetTableName() { return m_TableName; }

        /// <summary>返回英文名。</summary>
        internal string GetEName() { return m_strEName; }
        //-----------------------------------------

        /// <summary>回 Home 是否完成。</summary>
        public bool GetHomeCompleted() { return m_bHomeCompleted; }

        /// <summary>返回当前节点状态。</summary>
        public 狀態 GetStatus() { return m_Status; }

        /// <summary>
        /// 判断当前节点及其所有子节点是否都空闲。
        /// 条件：自身状态为“待命”、无急停/互锁，并且所有子节点 isIDLE 为 true。
        /// </summary>
        public bool isIDLE()
        {
            bool ret = true;
            int iCount = ChildList.Count;
            if (m_Status == 狀態.待命 && !m_bisEStop && !m_bisInterLock)
            {
                for (int i = 0; i < iCount; i++)
                {
                    bool bCheck = ChildList[i].isIDLE();
                    if (!bCheck)
                    {
                        ret = false;
                        break;
                    }
                }
            }
            else
            {
                ret = false;
            }
            return ret;
        }
        /// <summary>
        /// 直接修改自动步骤号（不改变状态）。
        /// 状态机内可用它跳步；正常启动流程仍应使用 DoStep()。
        /// </summary>
        public void SetNextStep(int iStep) { m_nStep = iStep; }

        /// <summary>直接修改回 Home 步骤号（不改变状态）。</summary>
        public void SetNextHomeStep(int iHomeStep) { m_nHomeStep = iHomeStep; }
        //******************************************

        /// <summary>把全局电机列表的存储类型同步到当前节点（历史逻辑）。</summary>
        private bool AllMotorAddToChild()
        {
            if (MotorList.Count != 0)
            {
                for (int i = 0; i < MotorList.Count; i++)
                {
                    MotorList[MotorList.Keys.ToList()[i]].m_SystemDataBaseType = m_SystemDataBaseType;
                   // Base pBase = MotorList[MotorList.Keys.ToList()[i]].m_Parent;
                  //  pBase.AddBase(ref MotorList[MotorList.Keys.ToList()[i]].m_NowAddress);
                }
                return true;
            }
            else
            {
                return false;
            }
        }
        /// <summary>把全局阀列表的存储类型同步到当前节点（历史逻辑）。</summary>
        private bool AllValveAddToChild()
        {
            if (ValveList.Count != 0)
            {
                for (int i = 0; i < ValveList.Count; i++)
                {
                    ValveList[ValveList.Keys.ToList()[i]].m_SystemDataBaseType = m_SystemDataBaseType;
                  //  Base pBase = ValveList[ValveList.Keys.ToList()[i]].m_Parent;
                 //   pBase.AddBase(ref ValveList[ValveList.Keys.ToList()[i]].m_NowAddress);
                }
                return true;
            }
            else
            {
                return false;
            }
        }
        /// <summary>把全局定时器列表的存储类型同步到当前节点（历史逻辑）。</summary>
        private bool AllTimerAddToChild()
        {
            if (TimerList.Count != 0)
            {
                for (int i = 0; i < TimerList.Count; i++)
                {
                    TimerList[i].m_SystemDataBaseType = m_SystemDataBaseType;
                  //  Base pBase = TimerList[i].m_Parent;
                 //   pBase.AddBase(ref TimerList[i].m_NowAddress);
                }
                return true;
            }
            else
            {
                return false;
            }
        }

        /// <summary>
        /// 根据阀配置里的 IO 名称，在 InputsIOList/OutputsIOList 中找到对应 DrvIO，
        /// 并绑定到阀的 OpenSR/CloseSR/OpenIO/CloseIO 字段。
        /// 初始化阶段调用一次，之后阀动作不再按名称查找。
        /// </summary>
        private void SearchValveUseIO()
        {
            DrvValve pValve;
            DrvIO pIO;
            if (ValveList.Count != 0)
            {
                foreach (var item in ValveList)
                {
                    pValve = (DrvValve)(item.Value).m_NowAddress;
                    foreach (var item11 in InputsIOList)
                    {
                        pIO = (DrvIO)(item11.Value).m_NowAddress;
                        string strID = pIO.GetID();
                        if (strID == pValve.m_strOpenSR)
                        {
                            pValve.m_OpenSR = pIO;
                        }
                        else if (strID == pValve.m_strCloseSR)
                        {
                            pValve.m_CloseSR = pIO;
                        }
                    }
                    foreach (var item22 in OutputsIOList)
                    {
                        pIO = (DrvIO)(item22.Value).m_NowAddress;
                        string strID = pIO.GetID();
                        //----------------------
                        if (strID == pValve.m_strOpenIO)
                        {
                            pValve.m_OpenIO = pIO;
                        }
                        else if (strID == pValve.m_strCloseIO)
                        {
                            pValve.m_CloseIO = pIO;
                        }
                    }
                }
            }
        }
        //---------------------------------
        // 以下静态方法用于从外部（UI/工位）访问初始化时加载的硬件列表。
        // 返回的是原字典引用，调用方应只读，不要直接清空。

        /// <summary>获取全部电机（按名称）。</summary>
        public static Dictionary<string, DrvMotor> GetMotorList() { return MotorList; }
        public static Dictionary<string, DrvValve> GetValveList() { return ValveList; }
        public static Dictionary<int, Base> GetTimerList() { return TimerList; }
        public static Dictionary<int, DrvIO> GetIOList() { return IOList; }
        public static Dictionary<string, DrvIO> GetInputsIOList() { return InputsIOList; }
        public static Dictionary<string, DrvIO> GetOutputsIOList() { return OutputsIOList; }


        /// <summary>打开 Machine.mdb 的加载辅助对象。</summary>
        private void openMDB(string strMachinePath)
        {
            oDB_load = new AddMDBMachineData(strMachinePath);
        }

        /// <summary>关闭 Machine.mdb 连接。</summary>
        private void closeMDB(string strMachinePath)
        {
            //oRs = null;
            oDB_load.DisConnect();
        }

        //*******************************************
        /// <summary>
        /// 节点周期入口。
        ///
        /// 根据状态分派：
        /// - 動作中 -> StepCycle()（自动流程）
        /// - 回HOME中 -> HomeCycle()（回 Home 流程）
        /// - 其它状态 -> 不做任何事
        ///
        /// 注意：本版本不会自动遍历 ChildList；旧项目由每节点线程分别调用，
        /// 新骨架由 MachineRoot.Tick 递归调用。
        /// </summary>
        virtual public void Cycle(ref double dbTime)
        {

            //int iCount = ChildList.Count;
            if (m_Status == 狀態.動作中 && !m_bisEStop) //&& m_Mode != enMode.未知
            {
                StepCycle(ref dbTime);
            }
            else if (m_Status == 狀態.回HOME中 && !m_bisEStop) //&& m_Mode != enMode.未知
            {
                HomeCycle(ref dbTime);
            }
            //---------------------------
            if (m_isStop)
                return;

            //for (int i = 0; i < iCount; i++)
            //    ChildList[i].Cycle(ref dbTime);
        }

        /// <summary>
        /// 请求进入自动流程。
        /// 只有在“待命/準備動作中”且无急停、无互锁时才成功；
        /// 成功后 m_nStep=iStep、状态变为“動作中”，下一轮 Cycle 会调用 StepCycle。
        /// </summary>
        /// <param name="iStep">起始步骤号。</param>
        /// <returns>成功进入自动流程返回 true。</returns>
        virtual public bool DoStep(int iStep)
        {
            if ((m_Status == 狀態.待命 || m_Status == 狀態.準備動作中) && !m_bisEStop && !m_bisInterLock)  //&& m_Mode!= enMode.未知
            {
                m_nStep = iStep;
                m_Status = 狀態.動作中;
                return true;
            }
            else
            {
                return false;
            }
        }
        /// <summary>
        /// 自动流程状态机（由子类重写）。
        /// 每次只推进一步：读 IO/标志、切换步骤或回到待命，不要阻塞。
        /// </summary>
        virtual public void StepCycle(ref double dbTime)
        {
        }

        /// <summary>
        /// 请求进入回 Home 流程。
        /// 条件与 DoStep 相同：待命/準備動作中、无急停、无互锁。
        /// 成功后 m_nHomeStep=iHomeStep、状态变为“回HOME中”。
        /// </summary>
        /// <param name="iHomeStep">回 Home 起始步骤号。</param>
        /// <returns>成功进入回 Home 返回 true。</returns>
        virtual public bool DoHomeStep(int iHomeStep)
        {
            if ((m_Status == 狀態.待命 || m_Status == 狀態.準備動作中) && !m_bisEStop && !m_bisInterLock)
            {
                m_nHomeStep = iHomeStep;
                m_Status = 狀態.回HOME中;
                return true;
            }
            else
            {
                return false;
            }
        }
        /// <summary>
        /// 回 Home 状态机（由子类重写）。
        /// 通常先复位输出，再按 Home 步骤驱动气缸/轴回原点，最后置待命。
        /// </summary>
        virtual public void HomeCycle(ref double dbTime)
        {
        }
        //*****************************************

        /// <summary>
        /// 错误上报。
        /// 子节点不直接弹窗，而是沿父链一路向上，最终压到根节点的 ErrorStack，
        /// 由主界面/报警流程统一处理。
        /// </summary>
        virtual public void ErrorHappen(ref Error pError)
        {
            if (m_Parent == null)
                ErrorStack.Push(pError);
            else
                m_Parent.ErrorHappen(ref pError);
        }
        /// <summary>
        /// 只上报错误文本（不带错误码），压入全局 ErrorMessageStack。
        /// </summary>
        virtual public void ErrorMessage(string strMessage)
        {
            ErrorMessageStack.Push(strMessage);
        }
        //*****************************************

        /// <summary>
        /// 初始化当前节点及所有子节点：状态置为“待命”。
        /// 子类可重写以复位自己的输出/步骤。
        /// </summary>
        virtual public bool Init()
        {
            bool bRet = true;
            m_Status = 狀態.待命;
            //---------------------------
            for (int i = 0; i < ChildList.Count; i++)
            {
                bRet = ChildList[i].Init();
                if (!bRet)
                {
                    //---------------拋出Init之錯誤訊息
                    return false;
                }
            }
            return bRet;
        }

        /// <summary>
        /// 停止当前节点：状态回到“待命”。
        /// 本版本不递归子节点；旧 clsMachine 会自行遍历子节点调用 Stop。
        /// </summary>
        virtual public void Stop()
        {
            m_isStop = true;
         
            //for (int i = 0; i < 3; i++)
            //{
            //    Thread.Sleep(1);
            //    for (int j = 0; j < ChildList.Count; j++)
            //    {
            //        ChildList[j].Stop();
            //    }
            //}
            m_Status = 狀態.待命;
            m_isStop = false;
        }
        /// <summary>设置 Machine.mdb 路径，后续初始化/加载会使用它。</summary>
        public void SetMachineDataPath(String strMachinePath) { m_strMachinePath = strMachinePath; }

        /// <summary>
        /// 加载机器数据：递归让所有子节点从 MDB 读取自己的参数。
        /// </summary>
        virtual public bool LoadMachineData(String strMachinePath)
        {
            m_strMachinePath = strMachinePath;
            int i = 0;
            bool bRet;
            for (i = 0; i < ChildList.Count; i++)
            {
                //   Thread.Sleep(50);
                bRet = ChildList[i].LoadMachineData(strMachinePath);
                if (!bRet)
                    return false;
            }
            return true;
        }
        /// <summary>
        /// 加载 IO 数据：
        /// 从 clsIO_Ports.IOList 中筛出 X（输入）/Y（输出）点，
        /// 建立 InputsIOList / OutputsIOList，再让每个 IO 节点加载自己的 MDB 参数。
        /// </summary>
        virtual public bool LoadIOMachineData(String strMachinePath)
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
                if(!InputsIOList.Keys.Contains(inputArray1[j].GetCName()))
                {
                    InputsIOList.Add(inputArray1[j].GetCName(), inputArray1[j]);
                }
            }
            for (int j = 0; j < outputArray.Length; j++)
            {
                if (!OutputsIOList.Keys.Contains(outputArray[j].GetCName()))
                {
                    OutputsIOList.Add(outputArray[j].GetCName(), outputArray[j]);
                }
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

















            int i = 0;
            bool bRet;
            for (i = 0; i < IOList.Count; i++)
            {
                // Thread.Sleep(50);
                IOList[IOList.Keys.ToList()[i]].m_SystemDataBaseType = m_SystemDataBaseType;
                bRet = IOList[IOList.Keys.ToList()[i]].LoadMachineData(strMachinePath);
                if (!bRet)
                    return false;
            }
            return true;
        }
        /// <summary>加载所有电机的 MDB 参数。</summary>
        virtual public bool LoadMotorMachineData(String strMachinePath)
        {
            m_strMachinePath = strMachinePath;
            int i = 0;
            bool bRet;
            for (i = 0; i < MotorList.Count; i++)
            {
                // Thread.Sleep(50);
                MotorList[MotorList.Keys.ToList()[i]].m_SystemDataBaseType = m_SystemDataBaseType;
                bRet = MotorList[MotorList.Keys.ToList()[i]].LoadMachineData(strMachinePath);
                if (!bRet)
                    return false;
            }
            return true;
        }
        /// <summary>加载工作数据：递归让子节点读取 WorkData（点位/配方等）。</summary>
        virtual public bool LoadWorkData(String strWorkPath)
        {
            m_strWorkPath = strWorkPath;
            bool bRet;
            for (int i = 0; i < ChildList.Count; i++)
            {
                bRet = ChildList[i].LoadWorkData(strWorkPath);
                if (!bRet)
                    return false;
            }
            return true;
        }
        //****************************************

        /// <summary>
        /// Access MDB 数据读写工具。
        /// 核心是下面私有的 object 版本；带 bool/int/double/string 的重载只负责类型转换。
        /// </summary>
        #region DataBaseType: MDB , GetData & SaveData
        /// <summary>
        /// 查询
        /// </summary>
        /// <param name="strPath">路径</param>
        /// <param name="strTable">表格名称</param>
        /// <param name="strIDName">列表头</param>
        /// <param name="strItemName">指定行</param>
        /// <param name="strDataType">指定列</param>
        /// <param name="retValue">查到的值</param>
        /// <returns></returns>
        /// <summary>
        /// 从 Access MDB 查询单个值。
        /// 32 位/64 位使用不同的 SQL 拼接方式（64 位字符串需要单引号）。
        /// </summary>
        /// <param name="strPath">MDB 路径。</param>
        /// <param name="strTable">表名。</param>
        /// <param name="strIDName">用于定位行的列名。</param>
        /// <param name="strItemName">定位行的值。</param>
        /// <param name="strDataType">要读取的列。</param>
        /// <param name="retValue">返回的值。</param>
        private bool GetDataBaseData(String strPath, String strTable, String strIDName, String strItemName, String strDataType, ref object retValue)
        {
            lock(obj)
            {
                bool ret = false;
                System.Data.Common.DbDataReader oRs = null;
                oDB = new Sys_DataBase(strPath);
                try
                {
                    string sSQL = "", strType = "";

                    if (IntPtr.Size == 4)
                        sSQL = "Select * From " + strTable + " Where " + strIDName + "=" + strItemName;
                    if (IntPtr.Size == 8)
                        sSQL = "Select * From " + strTable + " Where " + strIDName + "=" + "'" + strItemName + "' ";
                    //-------------
                    ret = oDB.Fun_RsSQL(sSQL, ref oRs);

                    if (ret == false) return false;
                    if (oRs.Read() == false) return false;

                    retValue = oRs[strDataType];
                    //**************
                    //oDB.Fun_CloseRS(ref oRs);
                    //oRs = null;
                    oDB.Fun_CloseDB();
                    oDB = null;
                    return true;
                }
                catch (Exception ex)
                {
                    oDB_load.Fun_CloseRS(ref oRs);
                    //oRs = null;
                    //oDB.Fun_CloseDB();
                    //oDB = null;
                    return false;
                }
                //return ret;
            }
        }
        // 以下 GetDataBaseData 重载：调用上面的核心查询，再把结果转换成具体类型。

        public bool GetDataBaseData(String strPath, String strTable, String strIDName, String strItemName, String strDataType, ref bool retValue)
        {
            try
            {
                object retobj = new object();
                bool ret = GetDataBaseData(strPath, strTable, strIDName, strItemName, strDataType, ref retobj);
                retValue = Convert.ToBoolean(retobj);
                retobj = null;
                return ret;
            }
            catch
            {
                return false;
            }
        }
        public bool GetDataBaseData(String strPath, String strTable, String strIDName, String strItemName, String strDataType, ref int retValue)
        {
            try
            {
                object retobj = new object();
                bool ret = GetDataBaseData(strPath, strTable, strIDName, strItemName, strDataType, ref retobj);
                retValue = Convert.ToInt32(retobj);
                return ret;
            }
            catch
            {
                return false;
            }
        }
        public bool GetDataBaseData(String strPath, String strTable, String strIDName, String strItemName, String strDataType, ref double retValue)
        {
            try
            {
                object retobj = new object();
                bool ret = GetDataBaseData(strPath, strTable, strIDName, strItemName, strDataType, ref retobj);
                retValue = Convert.ToDouble(retobj);
                retobj = null;
                return ret;
            }
            catch
            {
                return false;
            }
        }
        public bool GetDataBaseData(String strPath, String strTable, String strIDName, String strItemName, String strDataType, ref string retValue)
        {
            try
            {
                object retobj = new object();
                bool ret = GetDataBaseData(strPath, strTable, strIDName, strItemName, strDataType, ref retobj);
                retValue = retobj.ToString();
                retobj = null;
                return ret;
            }
            catch
            {
                return false;
            }
        }
        public bool GetDataBaseData(String strPath, String strTable, String strIDName, String strItemName, String strDataType, ref ushort retValue)
        {
            try
            {
                object retobj = new object();
                bool ret = GetDataBaseData(strPath, strTable, strIDName, strItemName, strDataType, ref retobj);
                retValue = Convert.ToUInt16(retobj);
                retobj = null;
                return ret;
            }
            catch
            {
                return false;
            }
        }
        public bool GetDataBaseData(String strPath, String strTable, String strIDName, String strItemName, String strDataType, ref uint retValue)
        {
            try
            {
                object retobj = new object();
                bool ret = GetDataBaseData(strPath, strTable, strIDName, strItemName, strDataType, ref retobj);
                retValue = Convert.ToUInt32(retobj);
                retobj = null;
                return ret;
            }
            catch
            {
                return false;
            }
        }
        /// <summary>
        /// 保存数据
        /// </summary>
        /// <param name="strPath">路径</param>
        /// <param name="strTable">表格名</param>
        /// <param name="strIDName">查询列表头</param>
        /// <param name="strItemName">查询列中特定行</param>
        /// <param name="strDataType">行中某一项</param>
        /// <param name="strSetValue">修改值</param>
        /// <returns></returns>
        public bool SaveToDataBase(String strPath, String strTable, String strIDName, String strItemName, String strDataType, string strSetValue)
        {
            oDB = new Sys_DataBase(strPath);
            try
            {
                string sSQL;
                bool ret;

                sSQL = "Update " + strTable + " Set " + strDataType + " ='" + strSetValue + "' Where " + strIDName + "= '" + strItemName + "'";

                //sSQL = sSQL + "Path= '" + strPath.ToString() + "' ,";
                //sSQL = sSQL + " Where ID_NAME= 'WorkPath' ";
                ret = oDB.Fun_ExecSQL(sSQL);
                oDB.Fun_CloseDB();
                oDB = null;
                return ret;
            }
            catch (Exception ex)
            {
                oDB.Fun_CloseDB();
                oDB = null;
                return false;
            }

        }

        #endregion
        //------------------

        /// <summary>
        /// XML 数据读写工具。
        /// 支持“子节点文本”和“属性值”两种结构；核心是 GetXmlData/SaveXmlData。
        /// </summary>
        #region DataBaseType: XML , GetData & SaveData
        /// <summary>
        /// 获取XLM数据
        /// </summary>
        /// <param name="strFilePath">路径</param>
        /// <param name="strXmlNodeName">根名</param>
        /// <param name="strXmlNodeItem">节点</param>
        /// <param name="retValue">获取的值</param>
        /// <returns></returns>
        private bool GetXmlData(String strFilePath, String strXmlNodeName, String strXmlNodeItem, ref object retValue)
        {
            bool ret = false;
            string strGetValue = "";
            try
            {
                XmlDocument xmlDoc = new XmlDocument();
                xmlDoc.Load(strFilePath);  //Load Xml檔案
                //------------------------------------
                int iCount = 0;
                XmlNode root = xmlDoc.SelectSingleNode(strXmlNodeName);
                XmlNodeList NodeLists = xmlDoc.SelectNodes(strXmlNodeName);
                //-------------
                int iCountMax = root.ChildNodes.Count;
                if (iCountMax != 0)  //iCount>0, 使用 SelectSigleNode取得資料 ; iCount=0 , SelectNodes取得資料 
                {
                    foreach (XmlElement elm in root.ChildNodes)
                    {
                        if (elm.Name == strXmlNodeItem)
                            retValue = elm.InnerText;
                    }
                }
                else
                {
                    foreach (XmlNode OneNode in NodeLists)
                    {
                        retValue = OneNode.Attributes[strXmlNodeItem].Value;
                    }
                }

                return true;
            }
            catch (Exception ex)
            {
                return false;
            }
            return ret;
        }

        // 以下 GetXmlData 重载：调用核心版本，再把结果转换成具体类型。

        public bool GetXmlData(String strFilePath, String strXmlNodeName, String strXmlNodeItem, ref bool retValue)
        {
            try
            {
                object retobj = new object();
                bool ret = GetXmlData(strFilePath, strXmlNodeName, strXmlNodeItem, ref retobj);
                int iRetValue = Convert.ToInt16(retobj);
                retValue = Convert.ToBoolean(iRetValue);
                retobj = null;
                return true;
            }
            catch (Exception ex)
            {
                return false;
            }
        }
        public bool GetXmlData(String strFilePath, String strXmlNodeName, String strXmlNodeItem, ref int retValue)
        {
            try
            {
                object retobj = new object();
                bool ret = GetXmlData(strFilePath, strXmlNodeName, strXmlNodeItem, ref retobj);
                retValue = Convert.ToInt32(retobj);
                retobj = null;
                return true;
            }
            catch (Exception ex)
            {
                return false;
            }
        }
        public bool GetXmlData(String strFilePath, String strXmlNodeName, String strXmlNodeItem, ref double retValue)
        {
            try
            {
                object retobj = new object();
                bool ret = GetXmlData(strFilePath, strXmlNodeName, strXmlNodeItem, ref retobj);
                retValue = Convert.ToDouble(retobj);
                retobj = null;
                return true;
            }
            catch (Exception ex)
            {
                return false;
            }
        }
        public bool GetXmlData(String strFilePath, String strXmlNodeName, String strXmlNodeItem, ref string retValue)
        {
            try
            {
                object retobj = new object();
                bool ret = GetXmlData(strFilePath, strXmlNodeName, strXmlNodeItem, ref retobj);
                retValue = Convert.ToString(retobj);
                retobj = null;
                return true;
            }
            catch (Exception ex)
            {
                return false;
            }
        }
        public bool GetXmlData(String strFilePath, String strXmlNodeName, String strXmlNodeItem, ref ushort retValue)
        {
            try
            {
                object retobj = new object();
                bool ret = GetXmlData(strFilePath, strXmlNodeName, strXmlNodeItem, ref retobj);
                retValue = Convert.ToUInt16(retobj);
                retobj = null;
                return true;
            }
            catch (Exception ex)
            {
                return false;
            }
        }
        public bool GetXmlData(String strFilePath, String strXmlNodeName, String strXmlNodeItem, ref uint retValue)
        {
            try
            {
                object retobj = new object();
                bool ret = GetXmlData(strFilePath, strXmlNodeName, strXmlNodeItem, ref retobj);
                retValue = Convert.ToUInt32(retobj);
                retobj = null;
                return true;
            }
            catch (Exception ex)
            {
                return false;
            }
        }

        /// <summary>
        /// 修改 XML 中的节点文本或属性值，并保存文件。
        /// </summary>
        public bool SaveXmlData(String strFilePath, String strXmlNodeName, String strXmlNodeItem, string strSetValue)
        {
            bool ret = false;
            try
            {
                XmlDocument xmlDoc = new XmlDocument();
                xmlDoc.Load(strFilePath);  //Load Xml檔案
                //------------------------------------
                int iCount = 0;
                XmlNode root = xmlDoc.SelectSingleNode(strXmlNodeName);
                XmlNodeList NodeLists = xmlDoc.SelectNodes(strXmlNodeName);
                //-------------
                int iCountMax = root.ChildNodes.Count;
                if (iCountMax != 0)  //iCount>0, 使用 SelectSigleNode取得資料 ; iCount=0 , SelectNodes取得資料 
                {
                    foreach (XmlElement elm in root.ChildNodes)
                    {
                        if (elm.Name == strXmlNodeItem)
                            elm.InnerText = strSetValue;
                    }
                }
                else
                {
                    foreach (XmlNode OneNode in NodeLists)
                    {
                        OneNode.Attributes[strXmlNodeItem].Value = strSetValue;
                    }
                }
                xmlDoc.Save(strFilePath);

                return true;
            }
            catch (Exception ex)
            {
                //oDB_load.Fun_CloseDB();
                //oDB_load = null;
                return false;
            }

        }

        #endregion
        //------------------

        //*****************************************
        /// <summary>
        /// 安全检查。
        /// 默认沿父链向上询问，根节点默认返回 true；
        /// 具体机器可重写它，检查安全门/急停/互锁后再允许动作。
        /// </summary>
        virtual public bool isSafe(ref Base pBase, ref string strCDiscript, ref string strEDiscript, ref int ErrorCode)
        {
            if (m_Parent != null)
            {
                return m_Parent.isSafe(ref pBase, ref strCDiscript, ref strEDiscript, ref ErrorCode);       //向上層詢問是否安全
            }
            return true;
        }
        //*****************************************
        /// <summary>返回上一次 Cycle 的耗时（毫秒）。</summary>
        public double GetScanTime()
        {
            return m_dbScanTime;
        }

        /// <summary>初始化是否完成。</summary>
        public bool GetInitCompleted() { return m_bisInitCompleted; }

        /// <summary>设置初始化完成标记（由初始化流程调用）。</summary>
        public void SetInitCompleted(bool bCompleted)
        {
            m_bisInitCompleted = bCompleted;
        }
        /// <summary>
        /// 启动根节点的初始化线程（通常整个程序只调用一次）。
        ///
        /// 线程工作：
        /// 1. 创建 EtherCAT 卡；
        /// 2. 读取 Machine.mdb（IO/电机/阀/点位/工作数据）；
        /// 3. 为所有子节点递归创建步骤线程；
        /// 4. 调用 Init()/Stop() 进入待命；
        /// 5. 进入 15ms 的正常 Cycle 循环。
        ///
        /// 返回值：首次启动成功为 true；线程已存在返回 false。
        /// </summary>
        public bool StartInitial()
        {
            if (CycleThread == null)
            {
                CycleThread = new Thread(DoThread);
                CycleThread.Priority = ThreadPriority.Highest;
                CycleThread.IsBackground = true;
                CycleThread.Start();
                return true;
            }
            else
            {
                return false;
            }
        }
        /// <summary>
        /// 查询初始化是否成功，并返回当前初始化返回码。
        /// </summary>
        public bool GetInitialStatus(ref int iRetCode)
        {
            iRetCode = m_nRetCode;
            if (m_nRetCode == (int)ErrorDefine.enErrorCode.Initial成功)
                return true;
            else
                return false;
        }
        /// <summary>
        /// 根节点初始化线程主体。
        ///
        /// 状态机：
        /// - case 0   ：建卡、读 MDB、启动子节点线程、Init/Stop；
        /// - case 5   ：正常循环，每 15ms 调用一次 Cycle；
        /// - case 100 ：执行轴卡重启；
        /// - case 105 ：轮询重启是否完成；
        /// - case 110 ：关闭轴卡；
        /// - case 115 ：结束初始化线程。
        /// </summary>
        private void DoThread()
        {
            DateTime dtOld = DateTime.Now;
            DateTime dtNow;
            iStep = 0;
            int iCheckVerifyCount = 0, iCheckPasswrodCount = 0;
            m_nRetCode = (int)ErrorDefine.enErrorCode.Initial中;
            while (!m_isRelease)
            {
                switch (iStep)
                {
                    #region Init
                    case 0: // Init
                        {
                            // 创建轴卡对象；后续通过 m_Card0.CardisOpen() 判断是否打开成功。
                            m_nRetCode = (int)ErrorDefine.enErrorCode.CardOPen;
                            m_Card0 = new DrvECatCard(this, "EtherCat Card0", "Ether軸卡0", 0, true, 0);
                            if (m_strMachinePath != "" && File.Exists(m_strMachinePath))
                            {
                                AllMotorAddToChild();  //Motor加入Child
                                AllValveAddToChild();  //Valve加入Child
                                AllTimerAddToChild();  //Timer加入Child
                                                       //-------------------
                                m_nRetCode = (int)ErrorDefine.enErrorCode.LoadingData;
                                openMDB(m_strMachinePath);
                                LoadIOMachineData(m_strMachinePath);
                                LoadMotorMachineData(m_strMachinePath);
                                LoadMachineData(m_strMachinePath);
                                closeMDB(m_strMachinePath);
                                LoadWorkData(m_strWorkPath);
                                //-------------------
                                m_nRetCode = (int)ErrorDefine.enErrorCode.CheckVerifykey;
                                SearchValveUseIO();    //取得Valve IO Address


                                if (CreateChildStepThreads)
                                {
                                    int iCount = ChildList.Count;
                                    for (int i = 0; i < iCount; i++)
                                    {
                                        StartStepCycle(ChildList[i]);
                                        getChild(ChildList[i]);
                                    }
                                }
                                Init();
                                Stop();
                                SetInitCompleted(true);
                                if (m_Card0.CardisOpen())
                                {
                                    m_nRetCode = (int)ErrorDefine.enErrorCode.CheckPassword;
                                    mTimer.Interval = Sys_Define.m_iRecordCardLoadRatioTimer;
                                    mTimer.Start();
                                    iStep = 5;
                                    ImcApi.IMC_GetVersion(Sys_Define.m_cardHandle, pVersion);
                                    try
                                    {
                                        StrCardVersion = pVersion[5].ToString() + "/" + pVersion[4].ToString() +
                                   "/" + pVersion[3].ToString() + "  V" + pVersion[2].ToString() + "." + pVersion[1].ToString() + "." + pVersion[0].ToString();
                                    }
                                    catch
                                    {


                                    }


                                }
                                else
                                {
                                    m_nRetCode = (int)ErrorDefine.enErrorCode.Initial失敗;
                                    CycleThread.Abort(); //軸卡開卡失敗 , 則結束Thread 
                                }
                            }
                            else
                            {
                                this.Cycle(ref m_dbScanTime);
                                Thread.Sleep(10);
                                if (m_bisInitCompleted == true)
                                    iStep = 5;  //Security_Check
                            }
                        }
                        break;
                    #endregion
                    //******************
                    #region Cycle 
                    case 5: //StartCycleRun
                        {
                            // 初始化成功，进入正常循环：每 15ms 调用一次根节点 Cycle。
                            m_nRetCode = (int)ErrorDefine.enErrorCode.Initial成功;
                            dtNow = DateTime.Now;
                            TimeSpan total = dtNow.Subtract(dtOld);
                            m_dbScanTime = Convert.ToDouble(total.Milliseconds);
                            dtOld = dtNow;
                            this.Cycle(ref m_dbScanTime);
                            Thread.Sleep(15);

                            UInt32 m_retRtn;
                            //------------------------------
                            double dbLoadRatio = 0;
                            try
                            {
                                if (mTimer.Enabled == false && Sys_Define.m_bRecordCardLoadRatio)
                                {
                                    m_retRtn = ImcApi.IMC_GetCalcLoadRatio(Sys_Define.m_cardHandle, ref dbLoadRatio);
                                    string strLoadRatio = "Card_LoadRatio=" + dbLoadRatio.ToString();
                                    Sys_Define.RecordMessageLog("CardLoadRaito", strLoadRatio);
                                    //------------
                                    mTimer.Start();
                                }
                            }
                            catch
                            {
                                Sys_Define.RecordMessageLog("CardLoadRaito", "API DataFail!");
                            }
                        }
                        break;
                    #endregion
                    //--------
                    #region Reboot Card
                    case 100: //Start Reboot Card
                        {
                            // 收到 ReBootCard() 请求：调用 ImcApi 重启轴卡。
                            UInt32 m_retRtn = ImcApi.IMC_RebootCard(Sys_Define.m_cardHandle);
                            if (m_retRtn != ImcApi.EXE_SUCCESS)
                                Sys_Define.RecordMessageLog("API_ErrorRecord", "dllAPI : IMC_RebootCard  Fail, NG_Code: 0x" + m_retRtn.ToString("x8"));
                            else
                            {
                                mTimer.Stop();
                                mTimer.Interval = 100;
                                mTimer.Start();
                                iStep = 105;
                            }
                        }
                        break;
                    case 105: //Get Reboot Status
                        // 定时轮询重启状态；uStatus == 0 表示重启完成，进入 110 关闭卡。
                        if (mTimer.Enabled == false)
                        {
                            uint uStatus = 0;
                            UInt32 m_retRtn = ImcApi.IMC_GetRebootCardFinish(Sys_Define.m_cardHandle, ref uStatus);
                            if (m_retRtn != ImcApi.EXE_SUCCESS)
                                Sys_Define.RecordMessageLog("API_ErrorRecord", "dllAPI : IMC_GetRebootCardFinish  Fail, NG_Code: 0x" + m_retRtn.ToString("x8"));
                            else
                            {
                                if (uStatus == 0) //uStatus=0 , 代表Reboot完成
                                {
                                    mTimer.Interval = 500;
                                    mTimer.Start();
                                    iStep = 110;
                                }
                                else
                                {
                                    mTimer.Interval = 50;
                                    mTimer.Start();
                                }
                            }
                        }
                        break;
                    case 110: //Get Reboot Status
                        // 重启完成后关闭卡对象，进入 115 结束初始化线程。
                        if (mTimer.Enabled == false && m_Card0.CardisOpen())
                        {
                            bool bCardClose = m_Card0.CloseCard();
                            if (bCardClose)
                            {
                                mTimer.Interval = 100;
                                mTimer.Start();
                                iStep = 115;
                            }
                        }
                        break;
                    case 115:
                        // 轴卡重启结束，结束初始化线程（由外部重新 StartInitial）。
                        if (mTimer.Enabled == false)
                        {
                            CycleThread.Abort(); //軸卡Reboot結束 , 則結束Thread
                        }
                        break;
                        #endregion
                }
            }
        }

        /// <summary>
        /// 请求重启轴卡。
        /// 只有根节点有效；把初始化线程的 iStep 切到 100，由 DoThread 执行重启流程。
        /// </summary>
        public void ReBootCard()
        {
            if (m_Parent == null && iStep < 100)
                iStep = 100;
        }

        /// <summary>上一次子节点 Cycle 的耗时（毫秒），调试用。</summary>
        double StepScanTime = 0;

        /// <summary>
        /// 为指定节点启动一个独立的步骤线程。
        /// 旧模型的并发基础：每个节点一个线程，各自循环调用 Cycle()。
        /// 注意：新骨架 MachineRoot 使用单线程 Tick，不调用这里。
        /// </summary>
        public bool StartStepCycle(Base parent)
        {
            Thread StepCycleThread = new Thread(new ParameterizedThreadStart(DoStepThread));
            StepCycleThread.Priority = ThreadPriority.Normal;
            StepCycleThread.IsBackground = true;
            //
            StepCycleThread.Start(parent);
            return true;
        }
        /// <summary>
        /// 递归为整棵子树启动步骤线程。
        /// 先给直接子节点建线程，再继续深入孙节点。
        /// </summary>
        private void getChild(Base child)
        {
            int iCount = child.ChildList.Count;
            for (int i = 0; i < iCount; i++)
            {
                StartStepCycle(child.ChildList[i]);
                if (child.ChildList[i].ChildList.Count > 0)
                {
                    getChild(child.ChildList[i]);
                }
            }
        }
        /// <summary>
        /// 子节点步骤线程主体。
        ///
        /// 每个节点一个线程，循环：
        /// 1. 计算与上次调用之间的时间差；
        /// 2. Sleep 10ms；
        /// 3. 调用该节点的 Cycle()。
        ///
        /// 这就是旧项目“各工位并发推进”的来源。
        /// 线程没有退出条件（随进程结束）；新骨架改用单线程 Tick。
        /// </summary>
        public void DoStepThread(Object ChildBase)
        {
          //  try
          //  {
                //Queue<string> que = new Queue<string>();
                //bool m_One = false;
                double m_dbStepScanTime = 0;
                DateTime dtOld = DateTime.Now;
                DateTime dtNow;
                while (true)
                {
                    dtNow = DateTime.Now;
                    TimeSpan total = dtNow.Subtract(dtOld);
                    Base Child = (Base)ChildBase;

                    m_dbStepScanTime = Convert.ToDouble(total.Milliseconds);

                    StepScanTime = m_dbStepScanTime;


                    dtOld = dtNow;
                    Thread.Sleep(10);

                    Child.Cycle(ref m_dbStepScanTime);


                }
            //}
            //catch(Exception e)
            //{
            //    MessageBox.Show("程序发生异常，请重新启动"+ e.Message);
            //}
        }
    }
}
