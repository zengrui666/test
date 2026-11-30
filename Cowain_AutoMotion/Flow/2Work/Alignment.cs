using Chart;
using Cowain_AutoMotion.Flow;
using Cowain_AutoMotion.FormView._4弹窗;
using Cowain_Form.FormView;
using Cowain_Machine;
using Cowain_Machine.Flow;
using MotionBase;
using Post;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using static Cowain_AutoMotion.SQLSugarHelper;
using static Cowain_Machine.Flow.MErrorDefine;
using System.Windows.Forms;
using Cowain;
using System.Diagnostics;
using static Cowain_AutoMotion.Flow.Common.MySqlSQLSugar;
using Cowain_AutoMotion.Flow.Common;
using Cowain_AutoMotion.Flow.MySqlData;
using System.IO;
using DevExpress.XtraPrinting;
using Cowain_AutoDispenser.MESAndHIVE;
using MySqlX.XDevAPI.Common;
using static Cowain_AutoMotion.RunnerIn;
using System.Data;
using Cowain_AutoDispenser.MESAndHIVE.Flow.HIVE;
using Newtonsoft.Json;
using System.Net;
using System.Net.Sockets;
using static Chart.ChartTime;
using Cowain_AutoMotion.Flow._2Work;

namespace Cowain_AutoMotion
{
    public class Alignment : Base
    {

        private IMESFlow mesFlow;
        MESFlowResult result;

        //初始化HIVE流程
        private IMESFlow hiveFlow;
        public Alignment(Base parent) : base(parent, false)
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

            //实例化hive报警流程
            hiveFlow = new HIVEFlow();
            axisCalibration = new Cowain_AutoMotion.AxisCalibration(this);
            AddBase(ref axisCalibration.m_NowAddress);
            nullModelStep = new List<double[]>();
            nullModelStep.Add(new double[] { 0.2, 0.2, 1 });
            nullModelStep.Add(new double[] { 0.1, 0.1, 0.5 });
            nullModelStep.Add(new double[] { -0.2, -0.2, -1 });
            nullModelStep.Add(new double[] { -0.1, -0.1, -0.5 });
            nullModelStep.Add(new double[] { 0.2, 0.2, -0.5 });
        }
        public static bool Photoretry = false;
        public static string[] PhotoNGmsg;
        private AlignmentMode_WorkStep currentWorkStep;
        int index = 0;
        double speed = 30;
        public static bool b_Result = true;

        public int Resetcount = 0;
        /// <summary>
        /// 下料检查拍照
        /// </summary>
        public bool b_DownloadCheck = false;
        public Dictionary<string, string> datas = new Dictionary<string, string>();
        public Dictionary<string, string> datas1 = new Dictionary<string, string>();
        public AlignmentMode_HomeStep currentHomeStep;
        public MachineData alignmengPoint = null;
        public AxisCalibration axisCalibration;
       // public static string holderSN = "";
        //public static string SN = "";
        /// <summary>
        /// alignment数据
        /// </summary>
        private string alignData1 = "";
        private string alignData3 = "";
        /// <summary>
        /// 插拔数据
        /// </summary>
        private string alignData2 = "";
        MachineDataDefine define = new MachineDataDefine();
        /// <summary>
        /// 调整位要料信号
        /// </summary>
        public static bool alignAskProduct = false;
        /// <summary>
        /// 调整位做料完成
        /// </summary>
        public static bool alignProductCompelet = false;
        /// <summary>
        /// 空跑的测试运动
        /// </summary>
        public List<double[]> nullModelStep = new List<double[]>();
        /// <summary>
        /// 插拔测试
        /// </summary>
        public bool b_InAndOutModel = false;
        /// <summary>
        /// 测数据模式
        /// </summary>
        public bool b_DataModel = false;
        /// <summary>
        /// 测试数据模式循环3次
        /// </summary>
        private int DataIndex = 0;
        /// <summary>
        /// 统计作料数量
        /// </summary>
        public int productCount = 0;
        /// <summary>
        /// 插拔计数代替SN
        /// </summary>
        public int num = 0;
        /// <summary>
        /// opentime时间（单位：秒）
        /// </summary>
        public int opentime = 0;
        /// <summary>
        /// 复检指令
        /// </summary>
        string strCheck;
        string alignTimeOK;
        string dataStrOK;
        public string starttime;
        public string endtime;
        /// <summary>
        /// sn界面显示事件
        /// </summary>
        // public delegate void SNShowDelegate(string showMsg, bool ok);
        public delegate void SNShowDelegate(string sn, bool ok);
        public event SNShowDelegate SNShowEvent;
        public int cylinerstate = 0;
        /// <summary>
        /// 复检后重新调整
        /// </summary>
        public bool Rework = false;
        /// <summary>
        /// 记录每次rework数据
        /// </summary>
        string strmsg = "";
        string strmsg1 = "";
        string strmsg2 = "";
        string strmsg3 = "";
        /// <summary>
        /// 产品重整次数
        /// </summary>
        public string ReAlmentNum = "";
        /// <summary>
        /// 产品最优解
        /// </summary>
        public string BestValve = "";
        /// <summary>
        /// 每次rework调整次数
        /// </summary>
        public int reworknum = 0;
        /// <summary>
        /// 每次rework调整次数
        /// </summary>
        public int reworknum1 = 0;
        /// <summary>
        /// 每次rework调整次数
        /// </summary>
        public int reworknum2 = 0;
        /// <summary>
        /// 每次rework调整次数
        /// </summary>
        public int reworknum3 = 0;
        /// <summary>
        /// 记录膨胀气缸动作次数
        /// </summary>
        public int cylinderCount = 0;
        /// <summary>
        /// 残胶抛料统计
        /// </summary>
        public static int NGCount = 0;
        /// <summary>
        /// 超限NG下料
        /// </summary>
        //  public static bool SendFail = false;
        public static bool 下料 = false;
        public static string TestModeInputTime = string.Empty;
        public static ProductPoint productlast = new ProductPoint();
        public static ProductPoint product = new ProductPoint();
        /// <summary>
        /// 手动作料过站
        /// </summary>
        public bool b_ManuallyModel = false;

        // public static bool NG拍照下料显示 = false;

        //初始化MES流程

        public static bool NG下料 = false;

        public static 调整位要料信号 调整要料信号 = 调整位要料信号.中转;
        /// <summary>
        /// 中转NG抛料
        /// </summary>
        public static bool 流道NG抛料 = false;

        /// <summary>
        /// 二次CheckUop
        /// </summary>
        public static bool isCheckUop = false;

        public Stopwatch sw = new Stopwatch();
        public string time;
        /// <summary>
        /// LAD模式下GRR次数
        /// </summary>
        public int LadNum = 0;

        /// <summary>
        /// 显示已进站产品
        /// </summary>
        public static event Action ShowLogintoSettingTextBox11;


        /// <summary>
        /// 报警
        /// </summary>
        public static event Action<string> ShowshowHealth;

        public string ZIPName;
        public string fullFileName;

        //记录相机上一次X,Y偏移值
        public double lastOffsetX = 0.0;
        public double lastOffsetY = 0.0;

        public static bool 膨胀顶升气缸报警 = false;

        int count1 = 0;
        int count2 = 0;

        //存储每次XY的调整量栈
        private Stack<Double> ccdAdjustValueX = new Stack<Double>();
        private Stack<Double> ccdAdjustValueY = new Stack<Double>();

        Dictionary<string, string> checkData1=new Dictionary<string, string>();
        Dictionary<string, string> checkData2=new Dictionary<string, string>();
        Dictionary<string, string> checkData3 = new Dictionary<string, string>();

        private bool errorData = false;

        public enum 调整位要料信号
        {
            要料,
            不要料,
            中转
        }
        public enum AlignmentMode_HomeStep
        {
            Start = 0,
            调整位定位销固定顶升气缸上1,
            调整位膨胀气缸回,
            X1轴回原,
            调整位膨胀顶升气缸下,
            调整位压板限位气缸回,
            横移轴回原点,
            横移轴移动到待命位延时,
            横移轴移动到待命位,
            R轴回原点,
            R轴回原完成,
            X轴和Y轴回原点,
            X轴回原点延时,
            X轴回原点到位延时,
            调整位定位销固定顶升气缸下1,
            Completed
        }
        public enum AlignmentMode_WorkStep
        {
            Start = 0,
            调整位运动到调整原点,
            横移X轴待待命位,
            置位要料信号,
            等待有料,
            横移X运动到拍照位,
            调整位压板限位气缸出,
            调整位定位销固定顶升气缸上,
            调整位膨胀顶升气缸上,
            调整位膨胀气缸膨胀,
            调整位定位销固定顶升气缸下,
            触发相机拍照,
            相机重连,
            相机NG抛料,
            NG抛料,
            置位相机触发IOTrue,
            等待延时,
            置位相机触发IOFalse,
            等待相机反馈,
            判断超时时间,
            CheckUop,
            产品在当站,
            运动引导点位,
            等待引导点位运动完成,
            调整位膨胀气缸回,
            调整位膨胀气缸到位,
            调整位膨胀顶升气缸下,
            调整位膨胀顶升气缸到位,
            调整位定位销固定顶升气缸下1,
            调整位压板限位气缸缩回,
            等待调整位压板限位气缸缩回,
            做料完成,
            判断膨胀环状态,
            等待做料完成信号置位,
            上传数据,
            MES上传图片完成,
            提交过站,
            上传失败下料,
            等待提交过站完成,
            上传HIVE,
            上传PDCA,
            等待PDCA上传完成,
            调整位顶升气缸抬,
            LAD等待延时,
            LAD等待延时1,
            ThreeAndFive,
            连三不连五变量,
            Completed,
            压缩图片,
            等待MES上传数据完成,
            检查追溯,
            等待检查追溯完成,
            MES上传图片,
            载具码获取产品SN,
            检查UOP,
            判断UOP,
            应力释放,
            应力释放结束,
            异常数据上传MES,
            等待异常数据上传完成,
            等待NG载具上传完成
        }
        public override void HomeCycle(ref double dbTime)
        {
            currentHomeStep = (AlignmentMode_HomeStep)m_nHomeStep;
            switch (currentHomeStep)
            {
                case AlignmentMode_HomeStep.Start:
                    MachineDataDefine.StopNG = false;
                    m_bHomeCompleted = false;
                    下料 = false;
                    Alignment.product = new ProductPoint();
                    流道NG抛料 = false;
                    Photoretry = false;
                    Resetcount = 0;
                    Rework = false;
                    errorData = false;
                    m_nHomeStep = (int)AlignmentMode_HomeStep.调整位定位销固定顶升气缸上1;
                    break;
                case AlignmentMode_HomeStep.调整位定位销固定顶升气缸上1:
                    HardWareControl.getValve(EnumParam_Valve.调整位定位销固定顶升气缸上).Open();
                    m_nHomeStep = (int)AlignmentMode_HomeStep.调整位膨胀气缸回;
                    break;
                case AlignmentMode_HomeStep.调整位膨胀气缸回:
                    if (HardWareControl.getValve(EnumParam_Valve.调整位定位销固定顶升气缸上).isIDLE())
                    {
                        HardWareControl.getValve(EnumParam_Valve.调整位膨胀气缸).Close();
                        HardWareControl.getMotor(EnumParam_Axis.X1).DoHome();
                        timerDelay.Enabled = false;
                        timerDelay.Interval = 500;
                        timerDelay.Start();
                        m_nHomeStep = (int)AlignmentMode_HomeStep.调整位膨胀顶升气缸下;
                    }
                    break;
                case AlignmentMode_HomeStep.调整位膨胀顶升气缸下:
                    if (HardWareControl.getValve(EnumParam_Valve.调整位膨胀气缸).isIDLE() && timerDelay.Enabled == false)
                    {
                        HardWareControl.getValve(EnumParam_Valve.调整位膨胀顶升气缸).Close();
                        m_nHomeStep = (int)AlignmentMode_HomeStep.横移轴移动到待命位延时;
                    }
                    break;
                case AlignmentMode_HomeStep.横移轴移动到待命位延时:
                    if (HardWareControl.getMotor(EnumParam_Axis.X1).isHomeCompleted() && HardWareControl.getMotor(EnumParam_Axis.X1).isIDLE())
                    {
                        timerDelay.Enabled = false;
                        timerDelay.Interval = 500;
                        timerDelay.Start();
                        m_nHomeStep = (int)AlignmentMode_HomeStep.横移轴移动到待命位;
                    }
                    break;
                case AlignmentMode_HomeStep.横移轴移动到待命位:
                    if (timerDelay.Enabled == false)
                    {
                        HardWareControl.movePoint(EnumParam_Point.横移X轴待待命位);
                        m_nHomeStep = (int)AlignmentMode_HomeStep.R轴回原点;
                    }
                    break;
                case AlignmentMode_HomeStep.R轴回原点:
                    if (HardWareControl.getValve(EnumParam_Valve.调整位膨胀顶升气缸).isIDLE())
                    {
                        HardWareControl.getMotor(EnumParam_Axis.R).DoHome();
                        m_nHomeStep = (int)AlignmentMode_HomeStep.X轴和Y轴回原点;
                    }
                    break;
                case AlignmentMode_HomeStep.X轴和Y轴回原点:
                    if (HardWareControl.getMotor(EnumParam_Axis.R).isHomeCompleted())
                    {
                        HardWareControl.getMotor(EnumParam_Axis.X2).DoHome();
                        HardWareControl.getMotor(EnumParam_Axis.Y3).DoHome();
                        timerDelay.Enabled = false;
                        timerDelay.Interval = 500;
                        timerDelay.Start();
                        m_nHomeStep = (int)AlignmentMode_HomeStep.X轴回原点延时;
                    }
                    break;
                case AlignmentMode_HomeStep.X轴回原点延时:
                    if (timerDelay.Enabled == false)
                    {
                        m_nHomeStep = (int)AlignmentMode_HomeStep.X轴回原点到位延时;
                    }
                    break;
                case AlignmentMode_HomeStep.X轴回原点到位延时:
                    if (HardWareControl.getMotor(EnumParam_Axis.X2).isHomeCompleted() && HardWareControl.getMotor(EnumParam_Axis.Y3).isHomeCompleted() 
                        && HardWareControl.getMotor(EnumParam_Axis.X2).isIDLE() && HardWareControl.getMotor(EnumParam_Axis.Y3).isIDLE())
                    {
                        HardWareControl.movePoint(EnumParam_Point.调整原点);
                        timerDelay.Enabled = false;
                        timerDelay.Interval = 500;
                        timerDelay.Start();
                        m_nHomeStep = (int)AlignmentMode_HomeStep.调整位定位销固定顶升气缸下1;
                    }
                    break;
                case AlignmentMode_HomeStep.调整位定位销固定顶升气缸下1:
                    if (timerDelay.Enabled == false && HardWareControl.getPointIdel(EnumParam_Point.调整原点))
                    {
                        HardWareControl.getValve(EnumParam_Valve.调整位定位销固定顶升气缸上).Close();
                        m_nHomeStep = (int)AlignmentMode_HomeStep.调整位压板限位气缸回;
                    }
                    break;
                case AlignmentMode_HomeStep.调整位压板限位气缸回:
                    if (HardWareControl.getValve(EnumParam_Valve.调整位定位销固定顶升气缸上).isIDLE())
                    {
                        HardWareControl.getValve(EnumParam_Valve.调整位压板限位气缸).Close();
                        m_nHomeStep = (int)AlignmentMode_HomeStep.Completed;
                    }
                    break;
                case AlignmentMode_HomeStep.Completed:
                    if (HardWareControl.getValve(EnumParam_Valve.调整位压板限位气缸).isIDLE() 
                        && HardWareControl.getPointIdel(EnumParam_Point.横移X轴待待命位))
                    {
                        m_bHomeCompleted = true;
                        m_Status = 狀態.待命;
                    }
                    break;
            }
            base.HomeCycle(ref dbTime);
        }
        public override void StepCycle(ref double dbTime)
        {
            currentWorkStep = (AlignmentMode_WorkStep)m_nStep;
            if (MachineDataDefine.pause)
            {
                switch (currentWorkStep)
                {
                    case AlignmentMode_WorkStep.Start:
                        DataIndex = 0;
                        index = 0;
                        reworknum = 0;
                        reworknum1 = 0;
                        reworknum2 = 0;
                        reworknum3 = 0;
                        Resetcount = 0;
                        b_Result = true;
                        b_DownloadCheck = false;
                        count1 = 0;
                        count2 = 0;
                        ccdAdjustValueX.Clear();
                        ccdAdjustValueY.Clear();
                        MachineDataDefine.MachineControlS.PZH_dataNGresult = false;
                        ReAlmentNum =  "";
                        BestValve = "";
                        MachineDataDefine.remoteFirstProduct = false;
                        HardWareControl.getOutputIO(EnumParam_OutputIO.CCD相机触发拍照).SetIO(false);
                        foreach (var item in MachineDataDefine.machineDatas)
                        {
                            if (item.CName == EnumParam_Point.调整原点.ToString())
                            {
                                alignmengPoint = item;
                                break;
                            }
                        }
                        LogAuto.Notify("调整位调整原点！", (int)MachineStation.主监控, LogLevel.Info);
                        HardWareControl.movePoint(EnumParam_Point.调整原点);
                        m_nStep = (int)AlignmentMode_WorkStep.调整位运动到调整原点;
                        break;
                    case AlignmentMode_WorkStep.调整位运动到调整原点:
                        if (HardWareControl.getPointIdel(EnumParam_Point.调整原点))
                        {
                            LogAuto.Notify("到达调整位原点！", (int)MachineStation.主监控, LogLevel.Info);
                            m_nStep = (int)AlignmentMode_WorkStep.横移X轴待待命位;
                        }
                        break;
                    case AlignmentMode_WorkStep.横移X轴待待命位:
                        if (HardWareControl.getMotor(EnumParam_Axis.X2).isIDLE())
                        {
                            LogAuto.Notify("X2轴处于闲置状态！", (int)MachineStation.主监控, LogLevel.Info);
                            m_nStep = (int)AlignmentMode_WorkStep.置位要料信号;
                        }
                        break;
                    case AlignmentMode_WorkStep.置位要料信号:
                        LogAuto.Notify("置位要料信号！", (int)MachineStation.主监控, LogLevel.Info);
                        m_nStep = (int)AlignmentMode_WorkStep.等待有料;
                        break;
                    case AlignmentMode_WorkStep.等待有料:
                        if ((Alignment.调整要料信号 == 调整位要料信号.不要料 && Alignment.alignProductCompelet == false)
                            || b_InAndOutModel || b_DataModel || b_ManuallyModel)
                        {
                            Alignment.调整要料信号 = 调整位要料信号.中转;
                            LogAuto.Notify("前龙门放料完成或插拔测试或数据测试模式下横移X轴移动到拍照位！", (int)MachineStation.主监控, LogLevel.Info);
                            Alignment.product = AxisTakeIn.product;
                            Alignment.流道NG抛料 = AxisTakeIn.runnerNG;

                            TestModeInputTime = AxisTakeIn.TestModeInputTime;//空跑载具，入料开始时间传递

                            if (AxisTakeIn.runnerNG)
                            {
                                AxisTakeIn.runnerNG = false;
                            }

                            if (b_InAndOutModel || b_DataModel)
                            {
                                Alignment.product.SN = "TEST" + DateTime.Now.ToString("yyyyMMddHHmmss");
                            }

                            HardWareControl.movePoint(EnumParam_Point.横移X轴拍照位);
                            if (!MachineDataDefine.b_UseLAD)
                            {
                                Alignment.product.startTime = DateTime.Now;
                            }
                            m_nStep = (int)AlignmentMode_WorkStep.横移X运动到拍照位;
                        }
                        break;
                    case AlignmentMode_WorkStep.横移X运动到拍照位:
                        if (HardWareControl.getPointIdel(EnumParam_Point.横移X轴拍照位))
                        {
                            isCheckUop = true;
                            m_nStep = (int)AlignmentMode_WorkStep.调整位压板限位气缸出;
                            break;
                        }
                        break;
                    case AlignmentMode_WorkStep.调整位压板限位气缸出:
                        LogAuto.Notify("横移X轴移动到拍照位调整位压板限位气缸定位！", (int)MachineStation.主监控, LogLevel.Info);
                        HardWareControl.getValve(EnumParam_Valve.调整位压板限位气缸).Open();
                        m_nStep = (int)AlignmentMode_WorkStep.调整位定位销固定顶升气缸上;
                        break;
                    case AlignmentMode_WorkStep.调整位定位销固定顶升气缸上:
                        if (HardWareControl.getValve(EnumParam_Valve.调整位压板限位气缸).isIDLE())
                        {
                            LogAuto.Notify("调整位定位销固定顶升气缸上！", (int)MachineStation.主监控, LogLevel.Info);
                            HardWareControl.getValve(EnumParam_Valve.调整位定位销固定顶升气缸上).Open();
                            m_nStep = (int)AlignmentMode_WorkStep.调整位膨胀顶升气缸上;
                        }
                        break;
                    case AlignmentMode_WorkStep.调整位膨胀顶升气缸上:
                        if (HardWareControl.getValve(EnumParam_Valve.调整位定位销固定顶升气缸上).isIDLE())
                        {
                            if (b_DataModel)
                            {
                                LogAuto.Notify("测试模式下横移X轴移动到待命位！", (int)MachineStation.主监控, LogLevel.Info);
                                m_nStep = (int)AlignmentMode_WorkStep.触发相机拍照;
                                HardWareControl.movePoint(EnumParam_Point.横移X轴待待命位);
                                break;
                            }
                            LogAuto.Notify("横移X轴移动到待命位！", (int)MachineStation.主监控, LogLevel.Info);
                            HardWareControl.movePoint(EnumParam_Point.横移X轴待待命位);
                            if (MachineDataDefine.machineState.b_RecheckModel)
                            {
                                LogAuto.Notify("复投模式！", (int)MachineStation.主监控, LogLevel.Info);
                                dia_AddNewMSG dia_AddNewMSG1 = new dia_AddNewMSG();
                                dia_AddNewMSG1.ShowDialog();
                                Alignment.product.SN = dia_AddNewMSG1.MSG;
                                Alignment.调整要料信号 = 调整位要料信号.要料;
                                m_nStep = (int)AlignmentMode_WorkStep.触发相机拍照;
                                break;
                            }
                            else if (MachineDataDefine.b_UseLAD)
                            {
                                if (MachineDataDefine.LADModel == 2)
                                {
                                    Alignment.product.startTime = DateTime.Now;
                                    LogAuto.Notify("LAD GRR模式拍照第一次！", (int)MachineStation.主监控, LogLevel.Info);
                                    LadNum++;
                                    if (LadNum > 1)
                                    {
                                        #region
                                        // LogAuto.Notify("LAD GRR模式拍照大于第一次！", (int)MachineStation.主监控, LogLevel.Info);
                                        // if(LadNum==2)
                                        // {
                                        //     TimeManages.addTimeManage(Alignment.SN);
                                        //     //   TimeManages.getTimeManage(Alignment.SN).productInstartTime.refreshTime(HIVE.HIVEInstance.hivestarttime[0]);
                                        //     TimeManages.getTimeManage(Alignment.SN).holderSN = Alignment.holderSN;
                                        //     TimeManages.getTimeManage(Alignment.SN).alignmentStartTime.refreshTime();
                                        //     starttime = DateTime.Now.AddSeconds(1).ToString("HH:mm:ss.fff");
                                        // }
                                        //else if (LadNum == 3)
                                        // {
                                        //     TimeManages.addTimeManage(Alignment.SN);
                                        //     //   TimeManages.getTimeManage(Alignment.SN).productInstartTime.refreshTime(HIVE.HIVEInstance.hivestarttime[0]);
                                        //     TimeManages.getTimeManage(Alignment.SN).holderSN = Alignment.holderSN;
                                        //     TimeManages.getTimeManage(Alignment.SN).alignmentStartTime.refreshTime();
                                        //     starttime = DateTime.Now.AddSeconds(1).ToString("HH:mm:ss.fff");
                                        // }
                                        #endregion
                                        m_nStep = (int)AlignmentMode_WorkStep.触发相机拍照;
                                    }
                                    else
                                    {
                                        //TimeManages.addTimeManage(Alignment.SN);
                                        //TimeManages.getTimeManage(Alignment.SN).productInstartTime.refreshTime(HIVE.HIVEInstance.hivestarttime[0]);
                                        //TimeManages.getTimeManage(Alignment.SN).holderSN = Alignment.holderSN;
                                        //TimeManages.getTimeManage(Alignment.SN).alignmentStartTime.refreshTime();
                                        //starttime = DateTime.Now.AddSeconds(1).ToString("HH:mm:ss.fff");
                                        //LogAuto.Notify("LAD GRR模式拍照第一次！", (int)MachineStation.主监控, LogLevel.Info);
                                        //Alignment.调整要料信号 = 调整位要料信号.要料;
                                        m_nStep = (int)AlignmentMode_WorkStep.触发相机拍照;
                                    }
                                    break;
                                }
                            }
                            else
                            {
                                if (!Rework)
                                {
                                    Alignment.调整要料信号 = 调整位要料信号.要料;
                                }

                                if (流道NG抛料)
                                {
                                    // 流道NG抛料 = false;
                                    m_nStep = (int)AlignmentMode_WorkStep.调整位定位销固定顶升气缸下1;
                                    break;
                                }
                                LogAuto.Notify("调整位膨胀顶升气缸上！", (int)MachineStation.主监控, LogLevel.Info);
                                if (!MachineDataDefine.machineState.b_UseNullRun && MachineDataDefine.machineState.b_UseCCD)
                                {
                                    //判断是否启用不调整拍照功能
                                    if (MachineDataDefine.machineState.b_UseTakePhoto2)
                                    {
                                        if (count2 < MachineDataDefine.machineState.timeTotal)
                                        {
                                            if (count2==0)
                                            {
                                                HardWareControl.getOutputIO(EnumParam_OutputIO.CCD相机触发拍照).SetIO(true);
                                                Thread.Sleep(50);
                                            }
                                            count2+= MachineDataDefine.machineState.perTime;
                                            LogAuto.Notify("开始40分钟！", (int)MachineStation.主监控, LogLevel.Info);
                                            HardWareControl.getOutputIO(EnumParam_OutputIO.CCD相机触发拍照).SetIO(false);
                                            Thread.Sleep(MachineDataDefine.machineState.perTime*60000);
                                            HardWareControl.getOutputIO(EnumParam_OutputIO.CCD相机触发拍照).SetIO(true);
                                            break;
                                        }
                                        else
                                        {
                                            count2 = 0;
                                            m_nStep = (int)AlignmentMode_WorkStep.调整位定位销固定顶升气缸下1;
                                            break;
                                        }
                                    }
                                    else
                                    {
                                        HardWareControl.getValve(EnumParam_Valve.调整位膨胀顶升气缸).Open();
                                    }
                                }
                                m_nStep = (int)AlignmentMode_WorkStep.调整位膨胀气缸膨胀;
                                break;
                            }
                        }
                        break;
                    case AlignmentMode_WorkStep.调整位膨胀气缸膨胀:
                        if (HardWareControl.getValve(EnumParam_Valve.调整位膨胀顶升气缸).isIDLE())
                        { 
                            //判断CCDtcp是否断连,如果断连，就重新连接
                            try
                            {
                                if (ConnectionControl.getSocketControl(EnumParam_ConnectionName.CCD).strConnectionOK != "OK")
                                {
                                    LogAuto.Notify("CCD连接处于断连状态，开始重连！", (int)MachineStation.主监控, LogLevel.Info);
                                    ConnectionControl.getSocketControl(EnumParam_ConnectionName.CCD).Start();
                                    Thread.Sleep(3000);
                                }
                            }
                            catch (Exception)
                            {
                            }
                            if (MachineDataDefine.machineState.b_UseCCD)
                            {
                                sw.Restart();
                            }
                            //IO触发提前
                            if (MachineDataDefine.machineState.b_UseCCD && MachineDataDefine.machineState.b_UseIO)
                            {
                                LogAuto.Notify("使用CCD！", (int)MachineStation.主监控, LogLevel.Info);
                                ConnectionControl.getSocketControl(EnumParam_ConnectionName.CCD).StrBack = "";

                                string model1 = "Adjustment";
                                if (MachineDataDefine.machineState.b_UseLYG)
                                {
                                    if (Rework)
                                    {
                                        model1 = "ReAdjustment";
                                        LogAuto.Notify("ReAdjustment模式触发拍照！", (int)MachineStation.主监控, LogLevel.Info);
                                    }
                                }
                                LogAuto.Notify("Adjustment模式触发拍照！", (int)MachineStation.主监控, LogLevel.Info);
                                ConnectionControl.getSocketControl(EnumParam_ConnectionName.CCD).SendMsg("@,start," + model1 + "," + Alignment.product.SN + "," + index.ToString() + ",#");
                                LogAuto.Notify("向CCD发送指令:" + "@,start," + model1 + "," + Alignment.product.SN + "," + index.ToString() + ",#", (int)MachineStation.主监控, LogLevel.Info);
                            }
                            if (!MachineDataDefine.machineState.b_UseNullRun && MachineDataDefine.machineState.b_UseCCD)
                            {
                                HardWareControl.getValve(EnumParam_Valve.调整位膨胀气缸).Open();
                                MachineDataDefine.MachineCfgS.CurrentCylinderCount++;
                            }

                            m_nStep = (int)AlignmentMode_WorkStep.调整位定位销固定顶升气缸下;
                        }
                        break;
                    case AlignmentMode_WorkStep.调整位定位销固定顶升气缸下:
                        if (HardWareControl.getValve(EnumParam_Valve.调整位膨胀气缸).isIDLE() || MachineDataDefine.machineState.b_UseNullRun)
                        {
                            LogAuto.Notify($"当前膨胀环使用次数{MachineDataDefine.MachineCfgS.CurrentCylinderCount}", (int)MachineStation.主监控, LogLevel.Info);
                            if (MachineDataDefine.MachineCfgS.CurrentCylinderCount >= MachineDataDefine.MachineCfgS.CylinderCount)
                            {
                            }
                            else if (MachineDataDefine.MachineCfgS.CurrentCylinderCount == 35000)
                            {
                            }
                            if (!Rework)
                            {
                                Alignment.product.alignmentStartTime = DateTime.Now;
                            }
                            if (MachineDataDefine.machineState.b_ForwardModel)
                            {
                                LogAuto.Notify("进给模式！", (int)MachineStation.主监控, LogLevel.Info);
                                axisCalibration.Action();
                                m_nStep = (int)AlignmentMode_WorkStep.调整位膨胀气缸回;
                                break;
                            }
                            m_nStep = (int)AlignmentMode_WorkStep.触发相机拍照;
                        }
                        break;
                    case AlignmentMode_WorkStep.触发相机拍照:
                        #region 空跑
                        if (MachineDataDefine.machineState.b_UseNullRun)
                        {
                            LogAuto.Notify("空跑模式！", (int)MachineStation.主监控, LogLevel.Info);
                            if (index >= nullModelStep.Count)
                            {
                                LogAuto.Notify("空跑模式调整次数！" + index, (int)MachineStation.主监控, LogLevel.Info);
                                m_nStep = (int)AlignmentMode_WorkStep.调整位膨胀气缸回;
                                break;
                            }
                            else
                            {
                                m_nStep = (int)AlignmentMode_WorkStep.运动引导点位;
                                break;
                            }
                        }
                        #endregion

                        #region 不使用CCD
                        if (MachineDataDefine.machineState.b_UseCCD != true)
                        {
                            //if (string.IsNullOrWhiteSpace(Alignment.SN))
                            //{
                            //    //Alignment.SN = "TEST" + DateTime.Now.ToString("HHmmss");                         
                            //}
                            LogAuto.Notify("不启用CCD！", (int)MachineStation.主监控, LogLevel.Info);
                            m_nStep = (int)AlignmentMode_WorkStep.调整位膨胀气缸回;
                            break;
                        }
                        #endregion

                        ConnectionControl.getSocketControl(EnumParam_ConnectionName.CCD).StrBack = "";
                        if (b_DataModel)
                        {
                            ConnectionControl.getSocketControl(EnumParam_ConnectionName.CCD).SendMsg("@,start," + "Adjustment" + "," + Alignment.product.SN + "," + index.ToString() + ",#");
                            LogAuto.Notify("向CCD发送指令:" + "@,start," + "Adjustment" + "," + Alignment.product.SN + "," + index.ToString() + ",#", (int)MachineStation.主监控, LogLevel.Info);
                            timerDelay.Enabled = false;
                            timerDelay.Interval = 50;
                            timerDelay.Start();
                        }
                        else if (b_DownloadCheck)
                        {
                            LogAuto.Notify("复检！", (int)MachineStation.主监控, LogLevel.Info);
                            string SN = "";
                            if (frm_Maintenance.isOnlineProcessing)
                            {
                                LogAuto.Notify("调机模式下复检！", (int)MachineStation.主监控, LogLevel.Info);
                                if (MachineDataDefine.machineState.b_UseMes)
                                {
                                    SN = Alignment.product.SN;
                                }
                                else
                                {
                                    SN = Alignment.product.SN;// "TEST" + DateTime.Now.ToString("HHmmss");
                                }

                            }
                            else
                            {
                                LogAuto.Notify("正常生产模式下复检！", (int)MachineStation.主监控, LogLevel.Info);
                                SN = Alignment.product.SN;
                            }
                            LogAuto.Notify("发送复检拍照指令！", (int)MachineStation.主监控, LogLevel.Info);
                            string model = "Check";
                            if (MachineDataDefine.machineState.b_UseLYG)
                            {
                                if (Rework)
                                {
                                    model = "Check1";
                                    LogAuto.Notify("Check1模式触发拍照！", (int)MachineStation.主监控, LogLevel.Info);
                                }
                            }
                            ConnectionControl.getSocketControl(EnumParam_ConnectionName.CCD).SendMsg("@,start," + model + "," + SN + "," + index.ToString() + ",#");
                            LogAuto.Notify("向CCD发送指令:" + "@,start," + model + "," + SN + "," + index.ToString() + ",#", (int)MachineStation.主监控, LogLevel.Info);
                            timerDelay.Enabled = false;
                            timerDelay.Interval = 50;
                            timerDelay.Start();
                        }
                        else if (MachineDataDefine.machineState.b_RecheckModel)//复投
                        {
                            LogAuto.Notify("发送复投拍照指令！", (int)MachineStation.主监控, LogLevel.Info);
                            string model = "Recheck";
                            ConnectionControl.getSocketControl(EnumParam_ConnectionName.CCD).SendMsg("@,start," + model + "," + Alignment.product.SN + "," + index.ToString() + ",#");
                            LogAuto.Notify("向CCD发送指令:" + "@,start," + model + "," + Alignment.product.SN + "," + index.ToString() + ",#", (int)MachineStation.主监控, LogLevel.Info);
                            timerDelay.Enabled = false;
                            timerDelay.Interval = 50;
                            timerDelay.Start();
                        }
                        else if (MachineDataDefine.b_UseLAD)
                        {
                            if (MachineDataDefine.LADModel == 2)
                            {
                                LogAuto.Notify("发送LAD拍照指令！", (int)MachineStation.主监控, LogLevel.Info);
                                string model = "Recheck";
                                ConnectionControl.getSocketControl(EnumParam_ConnectionName.CCD).SendMsg("@,start," + model + "," + Alignment.product.SN + "," + index.ToString() + ",#");
                                LogAuto.Notify("向CCD发送指令:" + "@,start," + model + "," + Alignment.product.SN + "," + index.ToString() + ",#", (int)MachineStation.主监控, LogLevel.Info);
                                timerDelay.Enabled = false;
                                timerDelay.Interval = 50;
                                timerDelay.Start();
                            }
                        }
                        else if (!MachineDataDefine.machineState.b_UseIO)
                        {
                            LogAuto.Notify("使用CCD！", (int)MachineStation.主监控, LogLevel.Info);
                            ConnectionControl.getSocketControl(EnumParam_ConnectionName.CCD).StrBack = "";
                            string model1 = "Adjustment";
                            if (MachineDataDefine.machineState.b_UseLYG)
                            {
                                if (Rework)
                                {
                                    model1 = "ReAdjustment";
                                    LogAuto.Notify("ReAdjustment模式触发拍照！", (int)MachineStation.主监控, LogLevel.Info);
                                }
                            }
                            LogAuto.Notify("Adjustment模式触发拍照！", (int)MachineStation.主监控, LogLevel.Info);
                            ConnectionControl.getSocketControl(EnumParam_ConnectionName.CCD).SendMsg("@,start," + model1 + "," + Alignment.product.SN + "," + index.ToString() + ",#");
                            LogAuto.Notify("向CCD发送指令:" + "@,start," + model1 + "," + Alignment.product.SN + "," + index.ToString() + ",#", (int)MachineStation.主监控, LogLevel.Info);
                            timerDelay.Enabled = false;
                            timerDelay.Interval = 20000;
                            timerDelay.Start();
                            m_nStep = (int)AlignmentMode_WorkStep.等待相机反馈;
                            break;
                        }
                        if (Photoretry)
                        {
                            timerDelay.Enabled = false;
                            timerDelay.Interval = 50;
                            timerDelay.Start();
                        }

                        m_nStep = (int)AlignmentMode_WorkStep.置位相机触发IOTrue;
                        break;
                    case AlignmentMode_WorkStep.置位相机触发IOTrue:
                        if (b_DownloadCheck)
                        {
                            LogAuto.Notify("复检模式触发拍照不适用io！", (int)MachineStation.主监控, LogLevel.Info);
                            if (timerDelay.Enabled)
                            {
                                break;
                            }
                        }
                        if (Photoretry)
                        {
                            if (timerDelay.Enabled)
                            {
                                Photoretry = false;
                                break;
                            }
                        }
                        LogAuto.Notify("io触发拍照！", (int)MachineStation.主监控, LogLevel.Info);
                        HardWareControl.getOutputIO(EnumParam_OutputIO.CCD相机触发拍照).SetIO(true);
                        timerDelay.Enabled = false;
                        timerDelay.Interval = 50;
                        timerDelay.Start();
                        m_nStep = (int)AlignmentMode_WorkStep.等待延时;
                        break;
                    case AlignmentMode_WorkStep.等待延时:
                        if (timerDelay.Enabled == false)
                        {
                            m_nStep = (int)AlignmentMode_WorkStep.置位相机触发IOFalse;
                        }
                        break;
                    case AlignmentMode_WorkStep.置位相机触发IOFalse:
                        LogAuto.Notify("关闭io触发拍照指令！", (int)MachineStation.主监控, LogLevel.Info);
                        HardWareControl.getOutputIO(EnumParam_OutputIO.CCD相机触发拍照).SetIO(false);
                        timerDelay.Enabled = false;
                        timerDelay.Interval = 20000;
                        timerDelay.Start();
                        m_nStep = (int)AlignmentMode_WorkStep.等待相机反馈;
                        break;
                    case AlignmentMode_WorkStep.等待相机反馈:
                        if (ConnectionControl.getSocketControl(EnumParam_ConnectionName.CCD).StrBack != "")
                        {
                            LogAuto.Notify("相机返回结果！" + ConnectionControl.getSocketControl(EnumParam_ConnectionName.CCD).StrBack, (int)MachineStation.主监控, LogLevel.Info);
                            try
                            {
                                string[] result = ConnectionControl.getSocketControl(EnumParam_ConnectionName.CCD).StrBack.Split(',');
                                //string s=ConnectionControl.getSocketControl(EnumParam_ConnectionName.CCD).StrBack;
                                //byte[] bytes=Encoding.Default.GetBytes(s);
                                //string utf = Encoding.UTF8.GetString(bytes);
                                //string[] result = utf.Split(',');
                                //   if (result[2].ToLower() == "ng")//ng不上传数据
                                if (result[2].ToLower().Contains("ng"))
                                {
                                    //1;1;1;1;1
                                    //result[3].ToString("uft-8");
                                    MachineDataDefine.PhotoMSG = result[3];
                                    PhotoNGmsg = result[3].Split(';');
                                    //byte[] bytes = Encoding.GetEncoding("GBK").GetBytes(PhotoNGmsg[1]);
                                    //MachineDataDefine.PhotoNGMSG = Encoding.GetEncoding("UTF-8").GetString(bytes);
                                    LogAuto.Notify("拍照NG！", (int)MachineStation.主监控, LogLevel.Info);
                                    b_Result = false;
                                    下料 = true;
                                    if (Alignment.PhotoNGmsg[0] == "G3D_Run_Error")
                                    {
                                        ShowshowHealth(Alignment.PhotoNGmsg[0] + ";" + "拍照NG");/*+";"+ Cowain_AutoMotion.Alignment.PhotoNGmsg[1]*/
                                    }
                                    else if (Alignment.PhotoNGmsg[0] == "Proucts_NG")
                                    {
                                        ShowshowHealth(Alignment.PhotoNGmsg[0] + ";" + "产品NG");/*+";"+ Cowain_AutoMotion.Alignment.PhotoNGmsg[1]*/
                                    }
                                    else if (Alignment.PhotoNGmsg[0] == "Acq_Overtime")
                                    {
                                        ShowshowHealth(Alignment.PhotoNGmsg[0] + ";" + "取相NG");/*+";"+ Cowain_AutoMotion.Alignment.PhotoNGmsg[1]*/
                                    }
                                    else
                                    {
                                        ShowshowHealth(Alignment.PhotoNGmsg[0] + ";" + "");
                                    }
                                    b_DownloadCheck = false;
                                    string str = Alignment.product.SN + "," + Alignment.product.UC + "," + "拍照NG！" + ":" + MachineDataDefine.PhotoMSG;
                                    LogAuto.SaveNGData(str);
                                    if (PhotoNGmsg[0] == "G3D_Run_Error" || PhotoNGmsg[0] == "Proucts_NG")
                                    {
                                        NGCount++;
                                        LogAuto.Save3DNGData(str);
                                    }
                                    m_nStep = (int)AlignmentMode_WorkStep.调整位膨胀气缸回;
                                    break;
                                }
                                else if (result[2].Contains("Retry"))
                                {
                                    Photoretry = true;
                                    LogAuto.Notify("CCD未返回数据重新拍照获取！", (int)MachineStation.主监控, LogLevel.Info);
                                    // string model1 = "Adjustment";
                                    LogAuto.Notify("Adjustment模式触发拍照！", (int)MachineStation.主监控, LogLevel.Info);
                                    ConnectionControl.getSocketControl(EnumParam_ConnectionName.CCD).SendMsg("@,start," + "Adjustment" + "," + Alignment.product.SN + "," + index.ToString() + ",#");
                                    LogAuto.Notify("向CCD发送指令:" + "@,start," + "Adjustment" + "," + Alignment.product.SN + "," + index.ToString() + ",#", (int)MachineStation.主监控, LogLevel.Info);
                                    m_nStep = (int)AlignmentMode_WorkStep.触发相机拍照;
                                }
                                else if (result[2].Contains("ReAdjust"))  //复检后是否重拍
                                {
                                    Rework = true;
                                    //sw.Restart();
                                    LogAuto.Notify("开始ReAdjust", (int)MachineStation.主监控, LogLevel.Info);
                                    Resetcount++;
                                    //if (Resetcount > 3)
                                    //{
                                    //    Resetcount = 0;
                                    //}
                                    b_DownloadCheck = false;
                                    if (MachineDataDefine.machineState.b_UseLMI)
                                    {
                                        index = 1;
                                    }
                                    else if (MachineDataDefine.machineState.b_UseLYG)
                                    {
                                        index = 0;
                                    }
                                    LogAuto.Notify("CCD未返回ReAdjust数据重新插拔拍照！", (int)MachineStation.主监控, LogLevel.Info);
                                    m_nStep = (int)AlignmentMode_WorkStep.调整位膨胀顶升气缸上;
                                }
                                else
                                {
                                    if (result[2].Contains("Station_Warn"))
                                    {
                                        //  下料 = true;
                                        ShowshowHealth("调整超时下料");
                                    }
                                    LogAuto.Notify("将相机结果添加到键值对！", (int)MachineStation.主监控, LogLevel.Info);
                                    datas.Clear();
                                    datas.Add("OutX", result[4]);
                                    datas.Add("OutY", result[5]);
                                    datas.Add("OutR", result[6]);
                                    datas.Add("OffsetX", result[7]);
                                    datas.Add("OffsetY", result[8]);
                                    datas.Add("OffsetR", result[9]);

                                    datas.Add("P1", result[10]);
                                    datas.Add("P2", result[11]);
                                    datas.Add("P3", result[12]);
                                    datas.Add("P4", result[13]);
                                    datas.Add("P5", result[14]);
                                    datas.Add("P6", result[15]);
                                    datas.Add("P7", result[16]);
                                    datas.Add("P8", result[17]);

                                    datas.Add("ShiftP1P5", result[18]);
                                    datas.Add("ShiftP2P6", result[19]);
                                    datas.Add("ShiftP3P7", result[20]);
                                    datas.Add("ShiftP4P8", result[21]);
                                    datas.Add("最优解", result[22]);
                                    if (MachineDataDefine.machineState.b_RecheckModel || MachineDataDefine.b_UseLAD || b_DataModel)//静止后复拍，不调整
                                    {
                                        LogAuto.Notify("复投或者GRR或者数据测试模式保存数据！", (int)MachineStation.主监控, LogLevel.Info);
                                        DataIndex++;
                                        string dataStr = ConnectionControl.getSocketControl(EnumParam_ConnectionName.CCD).StrBack;
                                        LogAuto.Notify(dataStr, (int)MachineStation.主监控, LogLevel.Info);
                                        // string alignTime = (DateTime.Now - TimeManages.getTimeManage(Alignment.SN).alignmentStartTime.time22).TotalSeconds.ToString();
                                        string str = Alignment.product.SN + "," + Alignment.product.UC + "," + Alignment.product.alignmentStartTime + "," + DateTime.Now.ToString() + "," + index.ToString() + "," + dataStr;
                                        LogAuto.SaveCCDData(str, CCDDataType.复检数据);
                                        if (b_DataModel)
                                        {
                                            if (DataIndex >= 9)
                                            {
                                                m_nStep = (int)AlignmentMode_WorkStep.调整位定位销固定顶升气缸下1;
                                                break;
                                            }
                                            else
                                            {
                                                m_nStep = (int)AlignmentMode_WorkStep.触发相机拍照;
                                                break;
                                            }
                                        }
                                        else
                                        {
                                            timerDelay.Enabled = false;
                                            timerDelay.Interval = 2000;
                                            timerDelay.Start();
                                            m_nStep = (int)AlignmentMode_WorkStep.LAD等待延时1;
                                            break;
                                        }
                                    }
                                    //判断是否是复检
                                    if (b_DownloadCheck)//调整后复拍
                                    {
                                        LogAuto.Notify("复检模式保存数据！", (int)MachineStation.主监控, LogLevel.Info);
                                        string dataStr = ConnectionControl.getSocketControl(EnumParam_ConnectionName.CCD).StrBack;
                                        LogAuto.Notify($"复检视觉回复消息！{dataStr}", (int)MachineStation.主监控, LogLevel.Info);
                                        string[] ReCheckresult = ConnectionControl.getSocketControl(EnumParam_ConnectionName.CCD).StrBack.Split(',');
                                        if (double.Parse(ReCheckresult[16]) > 0.07 || double.Parse(ReCheckresult[17]) > 0.07)
                                        {
                                            MachineDataDefine.MachineControlS.PZH_dataNGresult = true;
                                        }
                                        // string alignTime = (DateTime.Now - TimeManages.getTimeManage(Alignment.SN).alignmentStartTime.time22).TotalSeconds.ToString();
                                        string alignTime = (DateTime.Now - Alignment.product.alignmentStartTime).TotalSeconds.ToString();
                                        strCheck = dataStr;
                                        //LogAuto.SaveCCDData(alignData1 + strCheck, CCDDataType.Alignment数据);

                                        //保存处理复检的CAP15	CAP26	CAP37	CAP48	HSG15	HSG26	HSG37	HSG48
                                        checkData3.Clear();
                                        checkData3.Add("CAP15", ReCheckresult[23]);
                                        checkData3.Add("CAP26", ReCheckresult[24]);
                                        checkData3.Add("CAP37", ReCheckresult[25]);
                                        checkData3.Add("CAP48", ReCheckresult[26]);
                                        checkData3.Add("HSG15", ReCheckresult[27]);
                                        checkData3.Add("HSG26", ReCheckresult[28]);
                                        checkData3.Add("HSG37", ReCheckresult[29]);
                                        checkData3.Add("HSG48", ReCheckresult[30]);
                                        String saveMsg =product.SN+","+product.UC+","+ ReCheckresult[23] + "," + ReCheckresult[24] + "," + ReCheckresult[25] + "," + ReCheckresult[26] + "," + ReCheckresult[27] + "," + ReCheckresult[28] + "," + ReCheckresult[29] + "," + ReCheckresult[30];
                                        LogAuto.SaveGapHsgData(saveMsg);

                                        if (b_InAndOutModel)
                                        {
                                            b_DownloadCheck = false;
                                            LogAuto.SaveCCDData(alignData2 + strCheck, CCDDataType.插拔数据);
                                            m_nStep = (int)AlignmentMode_WorkStep.调整位膨胀气缸回;
                                            break;
                                        }

                                        b_DownloadCheck = false;
                                        timerDelay.Enabled = false;
                                        timerDelay.Interval = 100;
                                        timerDelay.Start();
                                        if (result[2].Contains("Station_Stop"))
                                        {
                                            MachineDataDefine.StopNG = true;
                                            Error pError = new Error(ref this.m_NowAddress, "连续三次调整超时！请清料停机检查！！！", "", (int)MErrorCode.CCD获取数据异常);
                                            pError.AddErrSloution("连续三次调整超时", (int)AlignmentMode_WorkStep.调整位定位销固定顶升气缸下1);
                                            pError.ErrorHappen(ref pError, Error.ErrorType.錯誤);
                                        }
                                        else
                                        {
                                            if (MachineDataDefine.machineState.b_UseTakePhoto1)
                                            {
                                                m_nStep = (int)AlignmentMode_WorkStep.做料完成;
                                                break;
                                            }
                                            //根据视觉结果，判断进给是否异常
                                            if (Convert.ToInt32(ReCheckresult[31].Split('.')[0]) == 1 )
                                            {
                                                LogAuto.Notify($"SN:{product.SN}调整时进给异常!", (int)MachineStation.主监控, LogLevel.Info);
                                                LogAuto.SaveErrorData(product.SN+","+ product.UC);
                                                //errorData = true;
                                                m_nStep = (int)AlignmentMode_WorkStep.异常数据上传MES;
                                                break;
                                            }
                                            
                                            m_nStep = (int)AlignmentMode_WorkStep.调整位定位销固定顶升气缸下1;
                                        }
                                        break;
                                    }
                                    else
                                    {
                                        // LogAuto.Notify("正常模式保存数据！", (int)MachineStation.主监控, LogLevel.Info);
                                        if (result[3] == "1")//1 允许下料,0 不允许下料
                                        {
                                            LogAuto.Notify("相机反馈下料结果！", (int)MachineStation.主监控, LogLevel.Info);
                                            dataStrOK = ConnectionControl.getSocketControl(EnumParam_ConnectionName.CCD).StrBack;
                                            LogAuto.Notify(dataStrOK, (int)MachineStation.主监控, LogLevel.Info);
                                            // alignTimeOK = (DateTime.Now - TimeManages.getTimeManage(Alignment.SN).alignmentStartTime.time22).TotalSeconds.ToString();
                                            alignTimeOK = (DateTime.Now - Alignment.product.alignmentStartTime).TotalSeconds.ToString();
                                            LogAuto.Notify("第一次时间！" + alignTimeOK, (int)MachineStation.主监控, LogLevel.Info);
                                            string str = Alignment.product.SN + "," + Alignment.product.UC + "," + Alignment.product.alignmentStartTime + "," + DateTime.Now.ToString() + "," + index.ToString() + "," + alignTimeOK + "," + dataStrOK;
                                            //string str = Alignment.SN + "," + Alignment.holderSN + "," + TimeManages.getTimeManage(Alignment.SN).alignmentStartTime.time22 + "," + DateTime.Now.ToString() + "," + index.ToString() + "," + alignTimeOK + "," + dataStrOK;
                                            alignData2 = str + ",";
                                            LogAuto.Notify("将相机拍照最后一次结果添加到键值对！", (int)MachineStation.主监控, LogLevel.Info);
                                            datas1.Clear();
                                            datas1.Add("OutX", result[4]);
                                            datas1.Add("OutY", result[5]);
                                            datas1.Add("OutR", result[6]);
                                            datas1.Add("OffsetX", result[7]);
                                            datas1.Add("OffsetY", result[8]);
                                            datas1.Add("OffsetR", result[9]);

                                            datas1.Add("P1", result[10]);
                                            datas1.Add("P2", result[11]);
                                            datas1.Add("P3", result[12]);
                                            datas1.Add("P4", result[13]);
                                            datas1.Add("P5", result[14]);
                                            datas1.Add("P6", result[15]);
                                            datas1.Add("P7", result[16]);
                                            datas1.Add("P8", result[17]);

                                            datas1.Add("ShiftP1P5", result[18]);
                                            datas1.Add("ShiftP2P6", result[19]);
                                            datas1.Add("ShiftP3P7", result[20]);
                                            datas1.Add("ShiftP4P8", result[21]);
                                            datas1.Add("最优解", result[22]);
                                            checkData2.Clear();
                                            checkData2.Add("CAP15", result[23]);
                                            checkData2.Add("CAP26", result[24]);
                                            checkData2.Add("CAP37", result[25]);
                                            checkData2.Add("CAP48", result[26]);
                                            checkData2.Add("HSG15", result[27]);
                                            checkData2.Add("HSG26", result[28]);
                                            checkData2.Add("HSG37", result[29]);
                                            checkData2.Add("HSG48", result[30]);
                                            datas1.Add("P1_EXCEPT", result[32]);
                                            datas1.Add("P2_EXCEPT", result[33]);
                                            datas1.Add("P3_EXCEPT", result[34]);
                                            datas1.Add("P4_EXCEPT", result[35]);
                                            datas1.Add("P5_EXCEPT", result[36]);
                                            datas1.Add("P6_EXCEPT", result[37]);
                                            datas1.Add("P7_EXCEPT", result[38]);
                                            datas1.Add("P8_EXCEPT", result[39]);
                                            datas1.Add("position", result[40]);
                                            BestValve = result[22];
                                            for (int i = 1; i < MachineDataDefine.ShowPram.Length; i++)
                                            {
                                                MachineDataDefine.ShowPram[i] = result[i + 3];
                                            }
                                            MachineDataDefine.ShowVaule = true;
                                            b_DownloadCheck = true;
                                            sw.Stop();
                                            time = (sw.ElapsedMilliseconds / 1000.0).ToString("0.0");
                                           // string str2 = Alignment.SN + "," + Alignment.holderSN + "," + Resetcount + "," + time;
                                            string str2 = Alignment.product.SN + "," + Alignment.product.UC + "," + Resetcount + "," + time;
                                            LogAuto.Notify("结束readjust", (int)MachineStation.主监控, LogLevel.Info);
                                            LogAuto.SaveCCDReWorkData(str2);
                                            if (Rework)
                                            {
                                                if (Resetcount == 1)
                                                {
                                                    strmsg1 = reworknum1 + "," + time;
                                                    ReAlmentNum = "1";
                                                    //reworknum = 0;
                                                }
                                                else if (Resetcount == 2)
                                                {
                                                    strmsg2 = reworknum2 + "," + time;
                                                    ReAlmentNum = "2";
                                                    // strmsg1 = "" + "," + "";
                                                    // strmsg3 = "" + "," + "";
                                                    //reworknum2 = 0;
                                                }
                                                else if (Resetcount == 3)
                                                {
                                                    strmsg3 = reworknum3 + "," + time;
                                                    ReAlmentNum = "3";
                                                    //strmsg1 = "" + "," + "";
                                                    //strmsg2 = "" + "," + "";
                                                    //reworknum3 = 0;
                                                }
                                            }
                                            else
                                            {
                                                reworknum = index;
                                                #region
                                                //if (Resetcount == 1)
                                                //{
                                                //    strmsg1 = reworknum + "," + time;
                                                //    strmsg2 = "" + "," + "";
                                                //    strmsg3 = "" + "," + "";
                                                //    reworknum = 0;
                                                //}
                                                //else if (Resetcount == 2)
                                                //{
                                                //    strmsg1 = reworknum + "," + time;
                                                //    strmsg2 = reworknum + "," + time;
                                                //    // strmsg1 = "" + "," + "";
                                                //    // strmsg3 = "" + "," + "";
                                                //    reworknum = 0;
                                                //}
                                                //else if (Resetcount == 3)
                                                //{
                                                //    strmsg1 = reworknum + "," + time;
                                                //    strmsg2 = reworknum + "," + time;
                                                //    strmsg3 = reworknum + "," + time;
                                                //    //strmsg1 = "" + "," + "";
                                                //    //strmsg2 = "" + "," + "";
                                                //    reworknum = 0;
                                                //}
                                                //else
                                                //{
                                                //if(Resetcount<1)
                                                //{
                                                #endregion
                                                strmsg = reworknum + "," + time;
                                                strmsg1 = "" + "," + "";
                                                strmsg2 = "" + "," + "";
                                                strmsg3 = "" + "," + "";
                                            }

                                            //m_nStep = (int)AlignmentMode_WorkStep.调整位膨胀气缸回;
                                            m_nStep = (int)AlignmentMode_WorkStep.应力释放;
                                        }
                                        else
                                        {

                                            m_nStep = (int)AlignmentMode_WorkStep.判断超时时间;
                                            //}

                                        }
                                    }
                                }
                            }
                            catch (Exception ex)
                            {
                                b_Result = false;
                                下料 = true;
                                ShowshowHealth("相机反馈数据异常" + "\r\nmay anh phan hoi du lieu bat thuong");
                                b_DownloadCheck = false;
                                string str = Alignment.product.SN + "," + Alignment.product.UC + "," + "相机反馈数据异常！" + ":" + ex.Message;
                                LogAuto.SaveNGData(str);
                                m_nStep = (int)AlignmentMode_WorkStep.调整位膨胀气缸回;
                                break;
                            }
                        }
                        else if (timerDelay.Enabled == false)
                        {
                            LogAuto.Notify("CCD未返回数据!&&相机连接失败下料", (int)MachineStation.主监控, LogLevel.Info);
                            Error pError = new Error(ref this.m_NowAddress, "CCD未返回数据", "", (int)MErrorCode.CCD获取数据异常);
                            pError.AddErrSloution("Retry", (int)AlignmentMode_WorkStep.相机重连);
                            pError.AddErrSloution("相机连接失败下料", (int)AlignmentMode_WorkStep.相机NG抛料);
                            pError.ErrorHappen(ref pError, Error.ErrorType.錯誤);
                        }
                        break;
                    case AlignmentMode_WorkStep.判断超时时间:
                        //时间计算异常导致一直超时，暂时屏蔽超时逻辑 Modify by 范
                        // double totalTime = (DateTime.Now - TimeManages.getTimeManage(Alignment.SN).alignmentStartTime.time22).TotalSeconds;
                        double totalTime = (DateTime.Now - Alignment.product.alignmentStartTime).TotalSeconds;
                        if (MachineDataDefine.MachineCfgS.outTime < totalTime)//超时，则下料
                        {
                            LogAuto.Notify("拍照超时！", (int)MachineStation.主监控, LogLevel.Info);
                            b_DownloadCheck = true;
                            下料 = true;
                            ShowshowHealth("调整超时下料显示" + "\r\nDieu chinh vuot qua thoi gian");
                            m_nStep = (int)AlignmentMode_WorkStep.调整位膨胀气缸回;
                        }
                        else
                        {
                            if (isCheckUop && MachineDataDefine.machineState.b_UseMes)
                            {
                                LogAuto.Notify("准备二次检查UOP！", (int)MachineStation.主监控, LogLevel.Info);
                                isCheckUop = false;
                                m_nStep = (int)AlignmentMode_WorkStep.CheckUop;
                                break;
                            }
                            else
                            {
                                m_nStep = (int)AlignmentMode_WorkStep.运动引导点位;
                            }
                        }
                        break;
                    case AlignmentMode_WorkStep.CheckUop:
                        LogAuto.Notify("开始二次检查UOP ！", (int)MachineStation.主监控, LogLevel.Info);
                        Dictionary<string, string> dir = new Dictionary<string, string>();
                        if (MachineDataDefine.settingData.Site == "GTK")
                        {
                            dir.Add("线体", MESDataDefine.MESLXData.GTK_线体);
                            dir.Add("工站", MESDataDefine.MESLXData.GTK_工站);
                            dir.Add("工位", MESDataDefine.MESLXData.GTK_工位);
                            dir.Add("产品条码", Alignment.product.SN);
                            dir.Add("令牌", MESDataDefine.StrCMD);
                        }
                        else
                        {
                            dir.Add("工站", MESDataDefine.MESLXData.terminalName);
                            dir.Add("产品码", Alignment.product.SN);
                            dir.Add("载具编号", Alignment.product.UC);
                        }
                        mesFlow.Action(MESAndHIVEType.MES.方法.二次UOP产品SN, dir);
                        result = mesFlow.GetMESFlowResult(MESAndHIVEType.MES.方法.二次UOP产品SN, 4000);
                        m_nStep = (int)AlignmentMode_WorkStep.产品在当站;
                        break;
                    case AlignmentMode_WorkStep.产品在当站:
                        if (mesFlow.IsIdle(MESAndHIVEType.MES.方法.二次UOP产品SN))
                        {
                            if (result.flowRunStatus != MESFlowResult.FlowRunStatus.success)
                            {
                                if (result.errorInfo.Contains("步骤结果超时"))
                                {
                                    LogAuto.Notify("开始二次检查UOP 超时！", (int)MachineStation.主监控, LogLevel.Info);
                                    string str = Alignment.product.SN + "," + Alignment.product.UC + "," + "开始二次检查UOP 超时！";
                                    LogAuto.SaveNGData(str);
                                    ShowshowHealth("Mes反馈超时" + "\r\nMes khong phan hoi du lieu");
                                    m_nStep = (int)AlignmentMode_WorkStep.NG抛料;
                                }
                                else
                                {
                                    LogAuto.Notify("开始二次检查UOP NG！", (int)MachineStation.主监控, LogLevel.Info);
                                    string strMesResult = result.requestMap[MESAndHIVEType.MES.方法.二次UOP产品SN.ToString()].returnData;
                                    string str = Alignment.product.SN + "," + Alignment.product.UC + "," + strMesResult;
                                    LogAuto.SaveNGData(str);
                                    ShowshowHealth("检查UOP失败:" + strMesResult + "\r\nkiem tra UOP that bai");
                                    m_nStep = (int)AlignmentMode_WorkStep.NG抛料;
                                }
                            }
                            else
                            {
                                LogAuto.Notify("二次检查UOP OK！", (int)MachineStation.主监控, LogLevel.Info);
                                m_nStep = (int)AlignmentMode_WorkStep.运动引导点位;
                            }
                        }
                        break;
                    case AlignmentMode_WorkStep.运动引导点位:
                        if (MachineDataDefine.machineState.b_UseNullRun)
                        {
                            LogAuto.Notify("空跑模式走固定次数和点位！", (int)MachineStation.主监控, LogLevel.Info);
                            double stepX = nullModelStep[index][0];
                            double stepY = nullModelStep[index][1];
                            double stepR = nullModelStep[index][2];
                            HardWareControl.getMotor(EnumParam_Axis.X2).RevMove(stepX, speed);
                            HardWareControl.getMotor(EnumParam_Axis.Y3).RevMove(stepY, speed);
                            HardWareControl.getMotor(EnumParam_Axis.R).RevMove(stepR, speed);
                            m_nStep = (int)AlignmentMode_WorkStep.等待引导点位运动完成;
                            break;
                        }

                        //如果当前点位，超过了设定的运动范围,则报警下料
                        double difX = Math.Abs(HardWareControl.getMotor(EnumParam_Axis.X2).GetPosition() - alignmengPoint.Data1);
                        double difY = Math.Abs(HardWareControl.getMotor(EnumParam_Axis.Y3).GetPosition() - alignmengPoint.Data2);
                        double difR = Math.Abs(HardWareControl.getMotor(EnumParam_Axis.R).GetPosition() - alignmengPoint.Data4);

                        double offsetX = Convert.ToDouble(datas["OutX"]);
                        double offsetY = Convert.ToDouble(datas["OutY"]);
                        double offsetR = Convert.ToDouble(datas["OutR"]);
                        offsetX += offsetX * MachineDataDefine.machineState.Compensation_X;
                        offsetY += offsetY * MachineDataDefine.machineState.Compensation_Y;
                        offsetR += offsetR * MachineDataDefine.machineState.Compensation_R;

                        bool b_True = true;
                        if (difX > MachineDataDefine.MachineCfgS.moveXMax || offsetX > MachineDataDefine.MachineCfgS.moveXMax)
                        {
                            b_True = false;
                            LogAuto.Notify("调整X轴调整范围超限！" + "difX值:" + difX + "offsetX值:" + offsetX + "moveXMax值" + MachineDataDefine.MachineCfgS.moveXMax, (int)MachineStation.主监控, LogLevel.Alarm);
                        }
                        if (difY > MachineDataDefine.MachineCfgS.moveYMax || offsetY > MachineDataDefine.MachineCfgS.moveYMax)
                        {
                            b_True = false;
                            LogAuto.Notify("调整Y轴调整范围超限！" + "difY值:" + difY + "offsetY值:" + offsetY + "moveYMax值" + MachineDataDefine.MachineCfgS.moveYMax, (int)MachineStation.主监控, LogLevel.Alarm);
                        }
                        if (difR > MachineDataDefine.MachineCfgS.moveRMax || offsetR > MachineDataDefine.MachineCfgS.moveRMax)
                        {
                            b_True = false;
                            LogAuto.Notify("调整R轴调整范围超限！" + "difR值:" + difR + "offsetR值:" + offsetR + "moveRMax值" + MachineDataDefine.MachineCfgS.moveRMax, (int)MachineStation.主监控, LogLevel.Alarm);
                        }
                        if (b_True != true)
                        {
                            下料 = true;
                            ShowshowHealth("调整位置超出设定范围!" + "\r\nngoai pham vi hieu chinh");
                            string str = Alignment.product.SN + "," + Alignment.product.UC + "," + "调整位置超出设定范围！";
                            LogAuto.SaveNGData(str);
                            //Error pError = new Error(ref this.m_NowAddress, "调整位置超出设定范围！", "", (int)MErrorCode.调整位置超出设定范围);
                            //pError.AddErrSloution("下料", (int)AlignmentMode_WorkStep.调整位定位销固定顶升气缸上1);
                            //pError.ErrorHappen(ref pError, Error.ErrorType.錯誤);
                            //b_Result = false;
                            m_nStep = (int)AlignmentMode_WorkStep.调整位膨胀气缸回;
                            break;
                        }
                        if (MachineDataDefine.machineState.b_UseIO)
                        {
                            string model11 = "Adjustment";
                            if (MachineDataDefine.machineState.b_UseLYG)
                            {
                                if (Rework)
                                {
                                    model11 = "ReAdjustment";
                                    LogAuto.Notify("ReAdjustment模式触发拍照！", (int)MachineStation.主监控, LogLevel.Info);
                                }
                            }
                            LogAuto.Notify("Adjustment模式触发拍照！", (int)MachineStation.主监控, LogLevel.Info);
                            ConnectionControl.getSocketControl(EnumParam_ConnectionName.CCD).SendMsg("@,start," + model11 + "," + Alignment.product.SN  + "," + (index + 1).ToString() + ",#");
                            LogAuto.Notify("向CCD发送指令:" + "@,start," + model11 + "," + Alignment.product.SN + "," + (index + 1).ToString() + ",#", (int)MachineStation.主监控, LogLevel.Info);

                        }

                        //保存处理第一次的CAP15	CAP26	CAP37	CAP48	HSG15	HSG26	HSG37	HSG48
                        if (index==0)
                        {
                            string[] result = ConnectionControl.getSocketControl(EnumParam_ConnectionName.CCD).StrBack.Split(',');
                            checkData1.Clear();
                            checkData1.Add("P1", result[10]);
                            checkData1.Add("P2", result[11]);
                            checkData1.Add("P3", result[12]);
                            checkData1.Add("P4", result[13]);
                            checkData1.Add("P5", result[14]);
                            checkData1.Add("P6", result[15]);
                            checkData1.Add("P7", result[16]);
                            checkData1.Add("P8", result[17]);
                            checkData1.Add("CAP15", result[23]);
                            checkData1.Add("CAP26", result[24]);
                            checkData1.Add("CAP37", result[25]);
                            checkData1.Add("CAP48", result[26]);
                            checkData1.Add("HSG15", result[27]);
                            checkData1.Add("HSG26", result[28]);
                            checkData1.Add("HSG37", result[29]);
                            checkData1.Add("HSG48", result[30]);
                            String saveMsg = product.SN + "," + product.UC + "," + result[23] + "," + result[24] + "," + result[25] 
                                + "," + result[26] + "," + result[27] + "," + result[28] + "," + result[29] + "," + result[30];
                            LogAuto.SaveGapHsgData(saveMsg);
                        }

                        //判断是否启用XY机械间隙补偿
                        if (MachineDataDefine.machineState.b_UseOffsetXY)
                        {
                            //当前X,Y偏移值与上次X,Y偏移值进行+，-比较
                            if ((lastOffsetX < 0 && offsetX < 0) || (lastOffsetX > 0 && offsetX > 0) || offsetX == 0.005 || offsetX == -0.005 || index == 0)
                            {
                                LogAuto.SaveCDDOffsetLog($"第{index + 1}次调整,X调整偏移值：{offsetX}");
                                HardWareControl.getMotor(EnumParam_Axis.X2).RevMove(offsetX, speed);
                            }
                            else
                            {
                                //上次X调整值为正，本次调整值为负，补偿值往负方向进行补偿
                                if (lastOffsetX > 0 && offsetX < 0)
                                {
                                    LogAuto.SaveCDDOffsetLog($"第{index + 1}次调整,X调整偏移值：{offsetX},负方向调整偏移值+补偿值：{offsetX - MachineDataDefine.machineState.Offset_X}");
                                    HardWareControl.getMotor(EnumParam_Axis.X2).RevMove(offsetX - MachineDataDefine.machineState.Offset_X, speed);
                                }
                                //上次X调整值为负，本次调整值为正，补偿值往正方向进行补偿
                                else if (lastOffsetX < 0 && offsetX > 0)
                                {
                                    LogAuto.SaveCDDOffsetLog($"第{index + 1}次调整,X调整偏移值：{offsetX},正方向调整偏移值+补偿值：{offsetX + MachineDataDefine.machineState.Offset_X}");
                                    HardWareControl.getMotor(EnumParam_Axis.X2).RevMove(offsetX + MachineDataDefine.machineState.Offset_X, speed);
                                }
                            }

                            if ((lastOffsetY < 0 && offsetY < 0) || (lastOffsetY > 0 && offsetY > 0) || offsetY == 0.005 || offsetY == -0.005 || index == 0)
                            {
                                LogAuto.SaveCDDOffsetLog($"第{index + 1}次调整,Y调整偏移值：{offsetY}");
                                HardWareControl.getMotor(EnumParam_Axis.Y3).RevMove(offsetY, speed);
                            }
                            else
                            {
                                //上次Y调整值为正，本次调整值为负，补偿值往负方向进行补偿
                                if (lastOffsetY > 0 && offsetY < 0)
                                {
                                    LogAuto.SaveCDDOffsetLog($"第{index + 1}次调整,Y调整偏移值：{offsetY},负方向调整偏移值+补偿值：{offsetY - MachineDataDefine.machineState.Offset_Y}");
                                    HardWareControl.getMotor(EnumParam_Axis.Y3).RevMove(offsetY - MachineDataDefine.machineState.Offset_Y, speed);
                                }
                                //上次Y调整值为负，本次调整值为正，补偿值往正方向进行补偿
                                else if (lastOffsetY < 0 && offsetY > 0)
                                {
                                    LogAuto.SaveCDDOffsetLog($"第{index + 1}次调整,Y调整偏移值：{offsetY},正方向调整偏移值+补偿值：{offsetY + MachineDataDefine.machineState.Offset_Y}");
                                    HardWareControl.getMotor(EnumParam_Axis.Y3).RevMove(offsetY + MachineDataDefine.machineState.Offset_Y, speed);
                                }
                            }

                            HardWareControl.getMotor(EnumParam_Axis.R).RevMove(offsetR, speed);

                            //更新上次X,Y偏移值
                            lastOffsetX = offsetX;
                            lastOffsetY = offsetY;
                        }
                        else
                        {
                            LogAuto.Notify("轴调整第！" + (index + 1) + "次！", (int)MachineStation.主监控, LogLevel.Info);
                            HardWareControl.getMotor(EnumParam_Axis.X2).RevMove(offsetX, speed);
                            HardWareControl.getMotor(EnumParam_Axis.Y3).RevMove(offsetY, speed);
                            HardWareControl.getMotor(EnumParam_Axis.R).RevMove(offsetR, speed);
                        }

                        //存储每次XY的调整偏移量
                        ccdAdjustValueX.Push(offsetX);
                        ccdAdjustValueY.Push(offsetY);

                        m_nStep = (int)AlignmentMode_WorkStep.等待引导点位运动完成;
                        break;
                    case AlignmentMode_WorkStep.等待引导点位运动完成:
                        if (HardWareControl.getMotor(EnumParam_Axis.X2).isIDLE() && HardWareControl.getMotor(EnumParam_Axis.Y3).isIDLE()
                            && HardWareControl.getMotor(EnumParam_Axis.R).isIDLE())
                        {
                            LogAuto.Notify("记录轴调整次数！", (int)MachineStation.主监控, LogLevel.Info);
                           // if (index == 0)
                            {
                                LogAuto.Notify("记录index次数！" + index, (int)MachineStation.主监控, LogLevel.Info);
                              //  TimeManages.getTimeManage(Alignment.SN).alignmentEndTime.refreshTime3();
                            }
                           // if (Rework)
                            {
                                if (Resetcount == 1)
                                {

                                    reworknum1++;
                                    LogAuto.Notify("记录rework次数！" + reworknum1, (int)MachineStation.主监控, LogLevel.Info);
                                }
                                else if (Resetcount == 2)
                                {
                                    reworknum2++;
                                    LogAuto.Notify("记录rework次数！" + reworknum2, (int)MachineStation.主监控, LogLevel.Info);
                                }
                                else if (Resetcount == 3)
                                {
                                    reworknum3++;
                                    LogAuto.Notify("记录rework次数！" + reworknum3, (int)MachineStation.主监控, LogLevel.Info);
                                }

                                //LogAuto.Notify("记录rework次数！" + reworknum, (int)MachineStation.主监控, LogLevel.Info);
                            }

                            index++;//调整次数加1
                            m_nStep = (int)AlignmentMode_WorkStep.触发相机拍照;
                        }
                        break;
                    case AlignmentMode_WorkStep.应力释放:
                        {
                            try
                            {
                                if (MachineDataDefine.machineState.b_UseUploadOffsetXY)
                                {
                                    double x = 0;
                                    double y = 0;
                                    //进行最后两次X方向调整偏移总量的方向判断
                                    if (ccdAdjustValueX.Count >= 2)
                                    {
                                        for (int i = 0; i < 2; i++)
                                        {
                                            x += ccdAdjustValueX.Pop();
                                        }
                                        //x不为0时，进行应力释放
                                        if (x > 0 || x < 0)
                                        {
                                            LogAuto.Notify($"X调整总次数{ccdAdjustValueX.Count}，X方向最后两次调整总量{x}", (int)MachineStation.主监控, LogLevel.Info);
                                            if ((x > 0 && MachineDataDefine.machineState.UploadOffset_X > 0) || (x < 0 && MachineDataDefine.machineState.UploadOffset_X < 0))
                                            {
                                                MachineDataDefine.machineState.UploadOffset_X = MachineDataDefine.machineState.UploadOffset_X * -1;
                                            }
                                            HardWareControl.getMotor(EnumParam_Axis.X2).RevMove(MachineDataDefine.machineState.UploadOffset_X, speed);
                                            LogAuto.Notify($"X应力释放量{MachineDataDefine.machineState.UploadOffset_X}", (int)MachineStation.主监控, LogLevel.Info);
                                        }
                                    }
                                    //进行最后两次Y方向调整偏移总量的方向判断
                                    if (ccdAdjustValueY.Count >= 2)
                                    {
                                        for (int i = 0; i < 2; i++)
                                        {
                                            y += ccdAdjustValueY.Pop();
                                        }
                                        //y不为0时，进行应力释放
                                        if (y > 0 || y < 0)
                                        {
                                            LogAuto.Notify($"Y调整总次数{ccdAdjustValueY.Count}，Y方向最后两次调整总量{y}", (int)MachineStation.主监控, LogLevel.Info);
                                            if ((y > 0 && MachineDataDefine.machineState.UploadOffset_Y > 0) || (y < 0 && MachineDataDefine.machineState.UploadOffset_Y < 0))
                                            {
                                                MachineDataDefine.machineState.UploadOffset_Y = MachineDataDefine.machineState.UploadOffset_Y * -1;
                                            }
                                            HardWareControl.getMotor(EnumParam_Axis.Y3).RevMove(MachineDataDefine.machineState.UploadOffset_Y, speed);
                                            LogAuto.Notify($"Y应力释放量{MachineDataDefine.machineState.UploadOffset_Y}", (int)MachineStation.主监控, LogLevel.Info);
                                        }
                                    }
                                    m_nStep = (int)AlignmentMode_WorkStep.应力释放结束;
                                    break;
                                }
                                else
                                {
                                    m_nStep = (int)AlignmentMode_WorkStep.调整位膨胀气缸回;
                                    break;
                                }
                            }
                            catch (Exception ex)
                            {
                                LogAuto.Notify($"应力释放流程抛异常！{ex.Message}", (int)MachineStation.主监控, LogLevel.Info);
                            }
                        }
                        break;
                    case AlignmentMode_WorkStep.应力释放结束:
                        if (HardWareControl.getMotor(EnumParam_Axis.X2).isIDLE() && HardWareControl.getMotor(EnumParam_Axis.Y3).isIDLE())
                        {
                            LogAuto.Notify("应力释放流程结束！", (int)MachineStation.主监控, LogLevel.Info);
                            m_nStep = (int)AlignmentMode_WorkStep.调整位膨胀气缸回;
                        }
                        break;
                    case AlignmentMode_WorkStep.调整位膨胀气缸回:
                        if (HardWareControl.getValve(EnumParam_Valve.调整位定位销固定顶升气缸上).isIDLE())
                        {
                            LogAuto.Notify("调整位膨胀气缸关闭！", (int)MachineStation.主监控, LogLevel.Info);
                            if (!MachineDataDefine.machineState.b_UseNullRun && MachineDataDefine.machineState.b_UseCCD)
                            {
                                if (HardWareControl.getValve(EnumParam_Valve.调整位膨胀气缸).isIDLE())
                                    HardWareControl.getValve(EnumParam_Valve.调整位膨胀气缸).Close();
                                else
                                    break;
                            }
                            m_nStep = (int)AlignmentMode_WorkStep.调整位膨胀气缸到位;
                        }
                        break;
                    case AlignmentMode_WorkStep.调整位膨胀气缸到位:
                        if (HardWareControl.getValve(EnumParam_Valve.调整位膨胀气缸).isIDLE())
                        {
                            LogAuto.Notify("调整位膨胀气缸关闭到位！", (int)MachineStation.主监控, LogLevel.Info);
                            timerDelay.Enabled = false;
                            timerDelay.Interval = 300;
                            timerDelay.Start();
                            m_nStep = (int)AlignmentMode_WorkStep.调整位膨胀顶升气缸下;
                        }
                        break;
                    case AlignmentMode_WorkStep.调整位膨胀顶升气缸下:
                        if (timerDelay.Enabled == false || MachineDataDefine.machineState.b_UseNullRun)
                        {
                            LogAuto.Notify("调整位膨胀顶升气缸下！", (int)MachineStation.主监控, LogLevel.Info);
                            if (!MachineDataDefine.machineState.b_UseNullRun && MachineDataDefine.machineState.b_UseCCD)
                            {
                                HardWareControl.getValve(EnumParam_Valve.调整位膨胀顶升气缸).Close();
                            }
                            m_nStep = (int)AlignmentMode_WorkStep.调整位膨胀顶升气缸到位;
                        }
                        break;
                    case AlignmentMode_WorkStep.调整位膨胀顶升气缸到位:
                        if (HardWareControl.getValve(EnumParam_Valve.调整位膨胀顶升气缸).isIDLE())
                        {
                            LogAuto.Notify("调整位膨胀顶升气缸下到位！", (int)MachineStation.主监控, LogLevel.Info);
                            if (b_DownloadCheck)
                            {
                                LogAuto.Notify("复检模式下再次触发拍照！", (int)MachineStation.主监控, LogLevel.Info);
                                m_nStep = (int)AlignmentMode_WorkStep.触发相机拍照;
                                break;
                            }
                            else
                            {
                                LogAuto.Notify("不复检直接下料", (int)MachineStation.主监控, LogLevel.Info);
                                m_nStep = (int)AlignmentMode_WorkStep.调整位定位销固定顶升气缸下1; 
                            }
                        }
                        break;
                    case AlignmentMode_WorkStep.调整位定位销固定顶升气缸下1:
                        if (MachineDataDefine.machineState.b_UseTakePhoto1)
                        {
                            if (count1 < MachineDataDefine.machineState.timeTotal)
                            {
                                count1+= MachineDataDefine.machineState.perTime;
                                LogAuto.Notify("开始40分钟！", (int)MachineStation.主监控, LogLevel.Info);
                                HardWareControl.getOutputIO(EnumParam_OutputIO.CCD相机触发拍照).SetIO(false);
                                Thread.Sleep(MachineDataDefine.machineState.perTime* 1000);
                                ConnectionControl.getSocketControl(EnumParam_ConnectionName.CCD).SendMsg("@,start," + "Check" + ",TEST" + DateTime.Now.ToString("HHmmss") + "," + index.ToString() + ",#");
                                Thread.Sleep(50);
                                HardWareControl.getOutputIO(EnumParam_OutputIO.CCD相机触发拍照).SetIO(true);
                                Thread.Sleep(50);
                                break;
                            }
                            else
                            {
                                count1 = 0;
                                LogAuto.Notify("调整位定位销固定顶升气缸下", (int)MachineStation.主监控, LogLevel.Info);
                                HardWareControl.getValve(EnumParam_Valve.调整位定位销固定顶升气缸上).Close();
                                m_nStep = (int)AlignmentMode_WorkStep.调整位压板限位气缸缩回;
                                break;
                            }
                        }
                        else
                        {
                            if (MachineDataDefine.machineState.b_UseTakePhoto1)
                            {
                                Thread.Sleep(1000);
                            }
                            if (HardWareControl.getValve(EnumParam_Valve.调整位膨胀顶升气缸).isIDLE() && HardWareControl.getPointIdel(EnumParam_Point.横移X轴待待命位))
                            {
                                LogAuto.Notify("调整位定位销固定顶升气缸下", (int)MachineStation.主监控, LogLevel.Info);
                                HardWareControl.getValve(EnumParam_Valve.调整位定位销固定顶升气缸上).Close();

                                if (MachineDataDefine.b_UseLAD)
                                {
                                    if (MachineDataDefine.LADModel == 2)
                                    {
                                        if (LadNum < 3 && !下料)
                                        {
                                            LogAuto.Notify("LAD模式下GRR作料" + LadNum, (int)MachineStation.主监控, LogLevel.Info);
                                            m_nStep = (int)AlignmentMode_WorkStep.做料完成;
                                        }
                                        else
                                        {
                                            LogAuto.Notify("LAD模式下GRR第三次拍照结束" + LadNum, (int)MachineStation.主监控, LogLevel.Info);
                                            m_nStep = (int)AlignmentMode_WorkStep.调整位压板限位气缸缩回;
                                        }
                                        break;
                                    }
                                }
                                else
                                {
                                    m_nStep = (int)AlignmentMode_WorkStep.调整位压板限位气缸缩回;
                                    break;
                                }
                            }
                        }
                        break;
                    case AlignmentMode_WorkStep.调整位压板限位气缸缩回:
                        if (HardWareControl.getValve(EnumParam_Valve.调整位定位销固定顶升气缸上).isIDLE())
                        {

                            LogAuto.Notify("调整位压板限位气缸回", (int)MachineStation.主监控, LogLevel.Info);
                            HardWareControl.getValve(EnumParam_Valve.调整位压板限位气缸).Close();
                            m_nStep = (int)AlignmentMode_WorkStep.等待调整位压板限位气缸缩回;
                        }
                        break;
                    case AlignmentMode_WorkStep.等待调整位压板限位气缸缩回:
                        if (HardWareControl.getValve(EnumParam_Valve.调整位压板限位气缸).isIDLE())
                        {
                            if (MachineDataDefine.machineState.b_UseTakePhoto1)
                            {
                                Alignment.alignProductCompelet = true;
                            }
                            if (HardWareControl.getPointIdel(EnumParam_Point.横移X轴待待命位))
                            {
                                if (b_InAndOutModel || b_DataModel)
                                {
                                    b_DataModel = false;
                                    m_nStep = (int)AlignmentMode_WorkStep.Completed;
                                    break;
                                }
                                if (MachineDataDefine.machineState.b_UseTakePhoto1)
                                {
                                    m_nStep = (int)AlignmentMode_WorkStep.Start;
                                    break;
                                }
                                m_nStep = (int)AlignmentMode_WorkStep.做料完成;
                                break;
                            }
                        }
                        break;
                    case AlignmentMode_WorkStep.调整位顶升气缸抬:
                        if (HardWareControl.getValve(EnumParam_Valve.调整位定位销固定顶升气缸上).isIDLE())
                        {

                            m_nStep = (int)AlignmentMode_WorkStep.做料完成;
                        }
                        break;
                    case AlignmentMode_WorkStep.做料完成:
                        Rework = false;
                        Alignment.product.endTime = DateTime.Now.AddSeconds(3);
                        Alignment.product.ct = (Alignment.product.endTime - Alignment.product.startTime).TotalSeconds;
                        if (!MachineDataDefine.machineState.b_RecheckModel && !下料 && !流道NG抛料 && MachineDataDefine.machineState.b_UseCCD)
                        {
                            Alignment.product.AlignmentTimes = (reworknum + reworknum1 + reworknum2 + reworknum3).ToString();
                            Alignment.product.alignTimeOK = alignTimeOK;
                            //string str1 = Alignment.product.SN + "," + Alignment.product.UC + "," + Alignment.product.startTime.ToString("yyyy-MM-dd HH:mm:ss") + "," + Alignment.product.endTime.ToString("yyyy-MM-dd HH:mm:ss") + "," + (reworknum + reworknum1 + reworknum2 + reworknum3).ToString() + "," + alignTimeOK + "," + Alignment.product.ct + "," + strmsg + "," + strmsg1 + "," + strmsg2 + "," + strmsg3 + "," + dataStrOK;
                            string str1 = strmsg + "," + strmsg1 + "," + strmsg2 + "," + strmsg3 + "," + dataStrOK;
                            Alignment.product.CCDInfo = str1 + ","+ strCheck;
                            //LogAuto.SaveCCDData(alignData1 + strCheck, CCDDataType.Alignment数据);
                            string str2 = Alignment.product.SN + "," + Alignment.product.UC + "," + Alignment.product.startTime.ToString("yyyy-MM-dd HH:mm:ss") + "," + Alignment.product.endTime.ToString("yyyy-MM-dd HH:mm:ss") + "," + (reworknum + reworknum1 + reworknum2 + reworknum3).ToString() + "," + alignTimeOK + "," + Alignment.product.ct + "," + dataStrOK;
                            alignData3 = str2 + ",";
                            LogAuto.SaveCCDData(alignData3, CCDDataType.Plugout数据);
                            strmsg1 = "" + "," + "";
                            strmsg2 = "" + "," + "";
                            strmsg3 = "" + "," + "";
                        }
                        if (MachineDataDefine.b_UseLAD && MachineDataDefine.LADModel == 2)
                        {
                            if (LadNum < 3 && !下料)
                            {
                                LogAuto.Notify("GRR模式下拍照小于3次不要料", (int)MachineStation.主监控, LogLevel.Info);
                            }
                            else
                            {
                                LogAuto.Notify("GRR模式下拍照第3次要料", (int)MachineStation.主监控, LogLevel.Info);
                                Alignment.alignProductCompelet = true;
                            }
                        }
                        else
                        {
                            if (!MachineDataDefine.machineState.b_UseTakePhoto1)
                            {
                                Alignment.alignProductCompelet = true;
                            }
                                
                        }
                        if (MachineDataDefine.FirstProduct)
                        {
                            MachineDataDefine.FirstProduct = false;
                            Alignment.product.output_ct = 0;
                        }
                        else
                        {
                            double outputCT = (Alignment.product.startTime - Alignment.productlast.startTime).TotalSeconds;
                            if (outputCT > 3600)
                            {
                                outputCT = 3600;
                            }
                            Alignment.product.output_ct = outputCT;
                        }
                        CTUnit.CT_new = Alignment.product.output_ct.ToString("0.000");
                        Alignment.productlast = Alignment.product;
                        // Alignment.alignProductCompelet = true;
                        //HIVE.HIVEInstance.lastStoptime[0] = HIVE.HIVEInstance.hivestoptime[0];
                        //if (MachineDataDefine.FirstProduct)
                        //{
                        //    if (MachineDataDefine.machineState.b_UseHive || MachineDataDefine.machineState.b_UseRemoteQualification)
                        //    {
                        //        MachineDataDefine.FirstProduct = false;
                        //    }
                        //    HIVE.HIVEInstance.lastStoptime[0] = DateTime.Now;
                        //}
                        //HIVE.HIVEInstance.hivestoptime[0] = DateTime.Now;
                        //HIVE.HIVEInstance.HIVEStoptime[0] = DateTime.Now.ToString(TimeTool.GetHIVETimeFormat());
                        //CTUnit.CT_new = (HIVE.HIVEInstance.hivestoptime[0] - HIVE.HIVEInstance.lastStoptime[0]).TotalSeconds.ToString("f3");
                        //if (Convert.ToDouble(CTUnit.CT_new) > 3600)
                        //{
                        //    CTUnit.CT_new = "3600";
                        //}

                        //string ct = (Convert.ToDateTime(TimeManages.getTimeManage(Alignment.SN).alignmentEndTime.timeForStr) - Convert.ToDateTime(TimeManages.getTimeManage(Alignment.SN).alignmentStartTime.timeForStr)).TotalSeconds.ToString();
                        //frm_Main.formData.CTUnit1.EndDoLeft("Test123", ct);
                        productCount++;
                        //frm_Main.formData.CTUnit1.EndDoLeft("1234567890", 10.ToString());

                        #region  LAD模式禁用
                        //if (MachineDataDefine.b_UseLAD)
                        //{
                        //    LogAuto.Notify("使用LAD模式", (int)MachineStation.主监控, LogLevel.Info);
                        //    if (MachineDataDefine.LADModel == 1)//CPK
                        //    {
                        //        LogAuto.Notify("进入CPK模式", (int)MachineStation.主监控, LogLevel.Info);
                        //        if (productCount == 32)
                        //        {
                        //            LogAuto.Notify("已做完32片料", (int)MachineStation.主监控, LogLevel.Info);
                        //            MachineDataDefine.LADOPID = 1;
                        //            //  dia_ChooseFrm dia = new FormView._4弹窗.dia_ChooseFrm();
                        //            //dia.ShowDialog();
                        //            //if (dia.DialogResult == System.Windows.Forms.DialogResult.OK)
                        //            //{
                        //            //    productCount = 0;
                        //            //}
                        //            //else
                        //            //{
                        //            //    //frm_Main.formData?.ChartTime1.SetRunStatus(Chart.ChartTime.MachineStatus.idle);
                        //            //    MachineDataDefine.b_UseLAD = false;
                        //            //}
                        //            Thread th = new Thread(new ThreadStart(() =>
                        //            {
                        //                dia_ChooseFrm dia = new FormView._4弹窗.dia_ChooseFrm(this);
                        //                Application.Run(dia);

                        //            }));
                        //        }
                        //    }
                        //    else if (MachineDataDefine.LADModel == 2)//GRR
                        //    {
                        //        LogAuto.Notify("进入GRR模式", (int)MachineStation.主监控, LogLevel.Info);
                        //        if (productCount == 30)
                        //        {
                        //            LogAuto.Notify("已做完30片料", (int)MachineStation.主监控, LogLevel.Info);
                        //            //dia_ChooseFrm dia = new FormView._4弹窗.dia_ChooseFrm();
                        //            //dia.ShowDialog();
                        //            //if (dia.DialogResult == System.Windows.Forms.DialogResult.OK)
                        //            //{
                        //            //    productCount = 0;
                        //            //    MachineDataDefine.LADOPID = 1;
                        //            //}
                        //            //else
                        //            //{
                        //            //    MachineDataDefine.LADOPID = 2;
                        //            //}
                        //            Thread th = new Thread(new ThreadStart(() =>
                        //            {
                        //                dia_ChooseFrm dia = new FormView._4弹窗.dia_ChooseFrm(this);
                        //                Application.Run(dia);

                        //            }));
                        //        }
                        //        else if (productCount == 60)
                        //        {
                        //            LogAuto.Notify("已做完60片料", (int)MachineStation.主监控, LogLevel.Info);
                        //            //dia_ChooseFrm dia = new FormView._4弹窗.dia_ChooseFrm();
                        //            //dia.ShowDialog();
                        //            //if (dia.DialogResult == System.Windows.Forms.DialogResult.OK)
                        //            //{
                        //            //    productCount = 30;
                        //            //    MachineDataDefine.LADOPID = 2;
                        //            //}
                        //            //else
                        //            //{
                        //            //    MachineDataDefine.LADOPID = 3;
                        //            //}
                        //            Thread th = new Thread(new ThreadStart(() =>
                        //            {
                        //                dia_ChooseFrm dia = new FormView._4弹窗.dia_ChooseFrm(this);
                        //                Application.Run(dia);

                        //            }));
                        //        }
                        //        else if (productCount == 90)
                        //        {
                        //            LogAuto.Notify("已做完90片料", (int)MachineStation.主监控, LogLevel.Info);
                        //            //dia_ChooseFrm dia = new FormView._4弹窗.dia_ChooseFrm();
                        //            //dia.ShowDialog();
                        //            //if (dia.DialogResult == System.Windows.Forms.DialogResult.OK)
                        //            //{
                        //            //    productCount = 60;
                        //            //    MachineDataDefine.LADOPID = 3;
                        //            //}
                        //            //else
                        //            //{
                        //            //   // frm_Main.formData?.ChartTime1.SetRunStatus(Chart.ChartTime.MachineStatus.idle); frm_Main.formData?.ChartTime1.SetRunStatus(Chart.ChartTime.MachineStatus.idle);
                        //            //    MachineDataDefine.b_UseLAD = false;
                        //            //}
                        //            Thread th = new Thread(new ThreadStart(() =>
                        //            {
                        //                dia_ChooseFrm dia = new FormView._4弹窗.dia_ChooseFrm(this);
                        //                Application.Run(dia);

                        //            }));
                        //        }
                        //    }
                        //    else if (MachineDataDefine.LADModel == 3)//SCS
                        //    {
                        //        if (productCount == 10)
                        //        {
                        //            LogAuto.Notify("已做完10片料", (int)MachineStation.主监控, LogLevel.Info);
                        //            MachineDataDefine.LADOPID = 1;
                        //            //dia_ChooseFrm dia = new FormView._4弹窗.dia_ChooseFrm();
                        //            //dia.ShowDialog();
                        //            //if (dia.DialogResult == System.Windows.Forms.DialogResult.OK)
                        //            //{
                        //            //    productCount = 0;
                        //            //}
                        //            //else
                        //            //{
                        //            //    //frm_Main.formData?.ChartTime1.SetRunStatus(Chart.ChartTime.MachineStatus.idle);
                        //            //    MachineDataDefine.b_UseLAD = false;
                        //            //}
                        //            Thread th = new Thread(new ThreadStart(() =>
                        //            {
                        //                dia_ChooseFrm dia = new FormView._4弹窗.dia_ChooseFrm(this);
                        //                Application.Run(dia);

                        //            }));
                        //        }
                        //    }
                        //}
                        #endregion

                        if (index > 25 || MachineDataDefine.MachineControlS.PZH_dataNGresult)
                        {
                            LogAuto.Notify("判断膨胀环状态", (int)MachineStation.主监控, LogLevel.Info);
                            m_nStep = (int)AlignmentMode_WorkStep.判断膨胀环状态;
                            break;
                        }
                        m_nStep = (int)AlignmentMode_WorkStep.等待做料完成信号置位;
                        break;
                    case AlignmentMode_WorkStep.判断膨胀环状态:
                        if (index > 25)
                        {
                            LogAuto.Notify("膨胀环调整次数NG加一", (int)MachineStation.主监控, LogLevel.Info);
                            MachineDataDefine.MachineControlS.PZH_countNG.Add(DateTime.Now); 
                            TimeSpan timecount = MachineDataDefine.MachineControlS.PZH_countNG.Last() - MachineDataDefine.MachineControlS.PZH_countNG[0];
                            if (timecount.TotalSeconds > MachineDataDefine.machineState.NGNumTime * 60)  //1个小时
                            {
                                MachineDataDefine.MachineControlS.PZH_countNG.Remove(MachineDataDefine.MachineControlS.PZH_countNG[0]);
                            }
                            if (MachineDataDefine.MachineControlS.PZH_countNG.Count >= 10)
                            {
                                ShowshowHealth("一小时内出现10次调整次数大于25次的，请尽快停机更换膨胀环");
                                MachineDataDefine.MachineControlS.PZH_countNG.Clear();
                            }
                        }
                        if (MachineDataDefine.MachineControlS.PZH_dataNGresult)
                        {
                            LogAuto.Notify("膨胀环点位NG加一", (int)MachineStation.主监控, LogLevel.Info);
                            MachineDataDefine.MachineControlS.PZH_dataNG.Add(DateTime.Now);
                            TimeSpan timedata = MachineDataDefine.MachineControlS.PZH_dataNG.Last() - MachineDataDefine.MachineControlS.PZH_dataNG[0];
                            if (timedata.TotalSeconds > MachineDataDefine.machineState.NGNumTime * 60)  //1个小时
                            {
                                MachineDataDefine.MachineControlS.PZH_dataNG.Remove(MachineDataDefine.MachineControlS.PZH_dataNG[0]);
                            }
                            if (MachineDataDefine.MachineControlS.PZH_dataNG.Count >= 10)
                            {
                                ShowshowHealth("一小时内出现10次G点H点大于0.07的，请尽快停机更换膨胀环");
                                MachineDataDefine.MachineControlS.PZH_dataNG.Clear();
                            }
                        }
                        m_nStep = (int)AlignmentMode_WorkStep.等待做料完成信号置位;
                        break;
                    case AlignmentMode_WorkStep.等待做料完成信号置位:

                        #region 数据库串机，取消
                        //try
                        //{
                        //    holderCaChe = MySqlSQLSugar.mDb.Queryable<HolderCaChe>().Where(t => t.SN == Alignment.product.SN).First();
                        //}
                        //catch (Exception e)
                        //{
                        //    LogAuto.SaveMySqlErrLog("获取数据库异常 SN:" + Alignment.product.SN + " 结果" + e.Message);
                        //}

                        //if (holderCaChe != null)
                        //{
                        //    try
                        //    {
                        //        opentime = Convert.ToInt32((holderCaChe.EnterTime - holderCaChe.GlueTime).TotalSeconds);
                        //    }
                        //    catch (Exception)
                        //    {
                        //        opentime = 0;
                        //    }
                        //}
                        //else
                        //{
                        //    opentime = 0;
                        //}
                        ////作料结束，清除数据库
                        //try
                        //{
                        //    MySqlSQLSugar.mDb.Deleteable<HolderCaChe>(new HolderCaChe { SN = Alignment.product.SN }).ExecuteCommandHasChange();
                        //    ShowLogintoSettingTextBox11();
                        //}
                        //catch (Exception e)
                        //{
                        //    LogAuto.SaveMySqlErrLog("清除数据库异常 SN:" + Alignment.product.SN + " 结果" + e.Message);
                        //}
                        #endregion

                        if (流道NG抛料)
                        {
                            流道NG抛料 = false;
                            // NG下料 = true;
                            //  m_nStep = (int)AlignmentMode_WorkStep.Start;
                            //MachineDataDefine.MachineControlS.gross_COF_result = false;
                            m_nStep = (int)AlignmentMode_WorkStep.Start;
                            break;
                        }
                        else if (下料)
                        {
                            下料 = false;
                            if (b_DataModel || b_ManuallyModel)
                            {
                                b_ManuallyModel = false;
                                m_nStep = (int)AlignmentMode_WorkStep.Completed;
                                break;
                            }
                            //m_nStep = (int)AlignmentMode_WorkStep.Start;
                            //   MachineDataDefine.MachineControlS.gross_COF_result = false;
                            m_nStep = (int)AlignmentMode_WorkStep.连三不连五变量;
                            break;
                        }
                        else if (NG下料 || b_ManuallyModel)
                        {
                            NG下料 = false;
                            b_ManuallyModel = false;
                            //m_nStep = (int)AlignmentMode_WorkStep.Start;
                            //MachineDataDefine.MachineControlS.gross_COF_result = false;
                            m_nStep = (int)AlignmentMode_WorkStep.连三不连五变量;
                            break;
                        }
                        else
                        {
                            b_ManuallyModel = false;
                            if (MachineDataDefine.machineState.b_UseHive || MachineDataDefine.machineState.b_UseRemoteQualification)
                            {

                            }
                            if (MachineDataDefine.machineState.b_UseNullRun ||frm_Maintenance.isOnlineProcessing)
                            {
                                MachineDataDefine.MachineControlS.gross_COF_result = true;
                                MachineDataDefine.MachineControlS.continueNG_three.Clear();
                                if (MachineDataDefine.machineState.b_UseHive || MachineDataDefine.machineState.b_UseRemoteQualification)
                                {
                                    LogAuto.Notify("空跑或者调机模式下启用HIVE", (int)MachineStation.主监控, LogLevel.Info);
                                    timerDelay.Enabled = false;
                                    timerDelay.Interval = 1000;
                                    timerDelay.Start();
                                    m_nStep = (int)AlignmentMode_WorkStep.压缩图片;
                                    break;
                                }
                                else
                                {
                                    SNShowEvent(Alignment.product.SN, true);
                                    m_nStep = (int)AlignmentMode_WorkStep.Start;
                                    break;
                                }
                            }
                            else
                            {
                                if (MachineDataDefine.machineState.b_UseMes)
                                {
                                    LogAuto.Notify("正常模式下启用MES", (int)MachineStation.主监控, LogLevel.Info);


                                        m_nStep = (int)AlignmentMode_WorkStep.上传数据;
                                    
                                }
                                else if (MachineDataDefine.machineState.b_UseHive)
                                {
                                    timerDelay.Enabled = false;
                                    timerDelay.Interval = 1000;
                                    timerDelay.Start();
                                    m_nStep = (int)AlignmentMode_WorkStep.压缩图片;
                                }

                                #region Cancel
                                //else if (MachineDataDefine.machineState.b_UsePDCA)
                                //{
                                //    m_nStep = (int)AlignmentMode_WorkStep.上传PDCA;
                                //}

                                #endregion
                            }
                        }
                        break;
                    case AlignmentMode_WorkStep.上传数据:
                        if (MachineDataDefine.machineState.b_UseMes)
                        {
                            LogAuto.Notify("上传mes数据", (int)MachineStation.主监控, LogLevel.Info);
                            Dictionary<string, string> datas11 = new Dictionary<string, string>();
                            if (MachineDataDefine.settingData.Site == "GTK")
                            {
                                if (frm_ModeSelect.UC_Dry_Run)
                                {
                                    #region GTK上传数据
                                    datas11.Add("令牌", MESDataDefine.StrCMD);
                                    datas11.Add("线体", MESDataDefine.MESLXData.GTK_线体);
                                    datas11.Add("工站", MESDataDefine.MESLXData.GTK_工站);
                                    datas11.Add("工位", MESDataDefine.MESLXData.GTK_工位);
                                    datas11.Add("产品条码", Alignment.product.SN);
                                    datas11.Add("OffsetX值", "999");
                                    datas11.Add("OffsetY值", "999");
                                    datas11.Add("OffsetR值", "999");
                                    datas11.Add("OffsetX_1值", "999");
                                    datas11.Add("OffsetY_1值", "999");
                                    datas11.Add("OffsetR_1值", "999");
                                    datas11.Add("段差值1", "999");
                                    datas11.Add("段差值2", "999");
                                    datas11.Add("段差值3", "999");
                                    datas11.Add("段差值4", "999");
                                    datas11.Add("段差值5", "999");
                                    datas11.Add("段差值6", "999");
                                    datas11.Add("段差值7", "999");
                                    datas11.Add("段差值8", "999");
                                    datas11.Add("段差_1值", "999");
                                    datas11.Add("段差_2值", "999");
                                    datas11.Add("段差_3值", "999");
                                    datas11.Add("段差_4值", "999");
                                    datas11.Add("段差_5值", "999");
                                    datas11.Add("段差_6值", "999");
                                    datas11.Add("段差_7值", "999");
                                    datas11.Add("段差_8值", "999");
                                    datas11.Add("最优解值", "999");
                                    datas11.Add("最优解3", "999");
                                    datas11.Add("ShiftP1P5值", "999");
                                    datas11.Add("ShiftP2P6值", "999");
                                    datas11.Add("ShiftP3P7值", "999");
                                    datas11.Add("ShiftP4P8值", "999");
                                    datas11.Add("ShiftP11P15值", "999");
                                    datas11.Add("ShiftP12P16值", "999");
                                    datas11.Add("ShiftP13P17值", "999");
                                    datas11.Add("ShiftP14P18值", "999");
                                    datas11.Add("open_time时间", opentime.ToString());
                                    datas11.Add("CAP15值1", "999");
                                    datas11.Add("CAP26值1", "999");
                                    datas11.Add("CAP37值1", "999");
                                    datas11.Add("CAP48值1", "999");
                                    datas11.Add("HSG15值1", "999");
                                    datas11.Add("HSG26值1", "999");
                                    datas11.Add("HSG37值1", "999");
                                    datas11.Add("HSG48值1", "999");
                                    datas11.Add("CAP15值3", "999");
                                    datas11.Add("CAP26值3", "999");
                                    datas11.Add("CAP37值3", "999");
                                    datas11.Add("CAP48值3", "999");
                                    datas11.Add("HSG15值3", "999");
                                    datas11.Add("HSG26值3", "999");
                                    datas11.Add("HSG37值3", "999");
                                    datas11.Add("HSG48值3", "999");
                                    #endregion
                                }
                                else
                                {
                                    #region GTK上传数据
                                    datas11.Add("令牌", MESDataDefine.StrCMD);
                                    datas11.Add("线体", MESDataDefine.MESLXData.GTK_线体);
                                    datas11.Add("工站", MESDataDefine.MESLXData.GTK_工站);
                                    datas11.Add("工位", MESDataDefine.MESLXData.GTK_工位);
                                    datas11.Add("产品条码", Alignment.product.SN);
                                    datas11.Add("剩余时间", product.BIN);
                                    datas11.Add("OffsetX值", datas["OffsetX"]);
                                    datas11.Add("OffsetY值", datas["OffsetY"]);
                                    datas11.Add("OffsetR值", datas["OffsetR"]);
                                    datas11.Add("OffsetX_1值", datas["OffsetX"]);
                                    datas11.Add("OffsetY_1值", datas["OffsetY"]);
                                    datas11.Add("OffsetR_1值", datas["OffsetR"]);
                                    datas11.Add("段差值1", datas1["P1"]);
                                    datas11.Add("段差值2", datas1["P2"]);
                                    datas11.Add("段差值3", datas1["P3"]);
                                    datas11.Add("段差值4", datas1["P4"]);
                                    datas11.Add("段差值5", datas1["P5"]);
                                    datas11.Add("段差值6", datas1["P6"]);
                                    datas11.Add("段差值7", datas1["P7"]);
                                    datas11.Add("段差值8", datas1["P8"]);
                                    datas11.Add("段差_1值", datas["P1"]);
                                    datas11.Add("段差_2值", datas["P2"]);
                                    datas11.Add("段差_3值", datas["P3"]);
                                    datas11.Add("段差_4值", datas["P4"]);
                                    datas11.Add("段差_5值", datas["P5"]);
                                    datas11.Add("段差_6值", datas["P6"]);
                                    datas11.Add("段差_7值", datas["P7"]);
                                    datas11.Add("段差_8值", datas["P8"]);
                                    datas11.Add("最优解值", datas1["最优解"]);
                                    datas11.Add("最优解3", datas["最优解"]);
                                    datas11.Add("ShiftP1P5值", datas1["ShiftP1P5"]);
                                    datas11.Add("ShiftP2P6值", datas1["ShiftP2P6"]);
                                    datas11.Add("ShiftP3P7值", datas1["ShiftP3P7"]);
                                    datas11.Add("ShiftP4P8值", datas1["ShiftP4P8"]);
                                    datas11.Add("ShiftP11P15值", datas["ShiftP1P5"]);
                                    datas11.Add("ShiftP12P16值", datas["ShiftP2P6"]);
                                    datas11.Add("ShiftP13P17值", datas["ShiftP3P7"]);
                                    datas11.Add("ShiftP14P18值", datas["ShiftP4P8"]);
                                    datas11.Add("open_time时间", opentime.ToString());
                                    datas11.Add("CAP15值1", checkData1["CAP15"]);
                                    datas11.Add("CAP26值1", checkData1["CAP26"]);
                                    datas11.Add("CAP37值1", checkData1["CAP37"]);
                                    datas11.Add("CAP48值1", checkData1["CAP48"]);
                                    datas11.Add("HSG15值1", checkData1["HSG15"]);
                                    datas11.Add("HSG26值1", checkData1["HSG26"]);
                                    datas11.Add("HSG37值1", checkData1["HSG37"]);
                                    datas11.Add("HSG48值1", checkData1["HSG48"]);
                                    datas11.Add("CAP15值3", checkData3["CAP15"]);
                                    datas11.Add("CAP26值3", checkData3["CAP26"]);
                                    datas11.Add("CAP37值3", checkData3["CAP37"]);
                                    datas11.Add("CAP48值3", checkData3["CAP48"]);
                                    datas11.Add("HSG15值3", checkData3["HSG15"]);
                                    datas11.Add("HSG26值3", checkData3["HSG26"]);
                                    datas11.Add("HSG37值3", checkData3["HSG37"]);
                                    datas11.Add("HSG48值3", checkData3["HSG48"]);
                                    #endregion
                                }
                            }
                            else
                            {
                                #region ICT上传数据
                                datas11.Add("工站", MESDataDefine.MESLXData.terminalName);
                                datas11.Add("产品SN", Alignment.product.SN);
                                datas11.Add("载具号", Alignment.product.UC);
                                datas11.Add("结果", "PASS");
                                datas11.Add("开始时间", Alignment.product.startTime.ToString("yyyy-MM-dd HH:mm:ss")); //TimeManages.getTimeManage(Alignment.SN).alignmentStartTime.timeForStr);
                                datas11.Add("结束时间", Alignment.product.endTime.ToString("yyyy-MM-dd HH:mm:ss")); //TimeManages.getTimeManage(Alignment.SN).alignmentEndTime.timeForStraddTime);
                                datas11.Add("软件版本", MESDataDefine.MESLXData.SW_Version);
                                datas11.Add("OffsetX值", datas1["OffsetX"]);
                                datas11.Add("OffsetY值", datas1["OffsetY"]);
                                datas11.Add("OffsetR值", datas1["OffsetR"]);
                                datas11.Add("P1值", datas1["P1"]);
                                datas11.Add("P2值", datas1["P2"]);
                                datas11.Add("P3值", datas1["P3"]);
                                datas11.Add("P4值", datas1["P4"]);
                                datas11.Add("P5值", datas1["P5"]);
                                datas11.Add("P6值", datas1["P6"]);
                                datas11.Add("P7值", datas1["P7"]);
                                datas11.Add("P8值", datas1["P8"]);
                                datas11.Add("ShiftP15值", datas1["ShiftP1P5"]);
                                datas11.Add("ShiftP26值", datas1["ShiftP2P6"]);
                                datas11.Add("ShiftP37值", datas1["ShiftP3P7"]);
                                datas11.Add("ShiftP48值", datas1["ShiftP4P8"]);
                                datas11.Add("最优解值", datas1["最优解"]);
                                datas11.Add("OffsetX_1值", datas["OffsetX"]);
                                datas11.Add("OffsetY_1值", datas["OffsetY"]);
                                datas11.Add("OffsetR_1值", datas["OffsetR"]);
                                datas11.Add("P1_1值", datas["P1"]);
                                datas11.Add("P2_1值", datas["P2"]);
                                datas11.Add("P3_1值", datas["P3"]);
                                datas11.Add("P4_1值", datas["P4"]);
                                datas11.Add("P5_1值", datas["P5"]);
                                datas11.Add("P6_1值", datas["P6"]);
                                datas11.Add("P7_1值", datas["P7"]);
                                datas11.Add("P8_1值", datas["P8"]);
                                datas11.Add("ShiftP15_1值", datas["ShiftP1P5"]);
                                datas11.Add("ShiftP26_1值", datas["ShiftP2P6"]);
                                datas11.Add("ShiftP37_1值", datas["ShiftP3P7"]);
                                datas11.Add("ShiftP48_1值", datas["ShiftP4P8"]);
                                //datas11.Add("最优3", datas["最优解"]);
                                //string ctmes = (Convert.ToDateTime(TimeManages.getTimeManage(Alignment.SN).alignmentEndTime.timeForStradd) - Convert.ToDateTime(TimeManages.getTimeManage(Alignment.SN).alignmentStartTime.timeForStr)).TotalSeconds.ToString();
                                datas11.Add("设备CT", Alignment.product.ct.ToString("0.000"));//ctmes);
                                datas11.Add("调整次数", index.ToString());
                                datas11.Add("重调次数", ReAlmentNum);
                                datas11.Add("膨胀环次数", MachineDataDefine.MachineCfgS.CurrentCylinderCount.ToString()); 
                                #endregion
                            }
                            mesFlow.Action(MESAndHIVEType.MES.方法.上传MES数据, datas11);
                            result = mesFlow.GetMESFlowResult(MESAndHIVEType.MES.方法.上传MES数据, 3000);
                            m_nStep = (int)AlignmentMode_WorkStep.等待MES上传数据完成;
                        }
                        break;
                    case AlignmentMode_WorkStep.等待MES上传数据完成:
                        if (mesFlow.IsIdle(MESAndHIVEType.MES.方法.上传MES数据))
                        {
                            if (result.flowRunStatus != MESFlowResult.FlowRunStatus.success)
                            {
                                if (result.errorInfo.Contains("步骤结果超时"))
                                {
                                    SNShowEvent(Alignment.product.SN, false);
                                    string str = Alignment.product.SN + "," + Alignment.product.UC + "," + "上传mes数据反馈超时";
                                    LogAuto.SaveNGData(str);
                                    ShowshowHealth("Mes反馈超时");
                                    LogAuto.Notify("上传mes数据反馈超时", (int)MachineStation.主监控, LogLevel.Info);
                                    m_nStep = (int)AlignmentMode_WorkStep.连三不连五变量;
                                }
                                else
                                {
                                    SNShowEvent(Alignment.product.SN, false);
                                    string strMesResult = result.requestMap[MESAndHIVEType.MES.方法.上传MES数据.ToString()].returnData;
                                    string str = Alignment.product.SN + "," + Alignment.product.UC+ "," + strMesResult;
                                    LogAuto.SaveNGData(str);
                                    ShowshowHealth("上传数据给MES失败:" + strMesResult);
                                    LogAuto.Notify("上传数据给MES失败", (int)MachineStation.主监控, LogLevel.Info);
                                    m_nStep = (int)AlignmentMode_WorkStep.连三不连五变量;
                                }
                            }
                            else
                            {
                                if (MachineDataDefine.settingData.Site == "GTK")
                                {
                                    LogAuto.Notify("上传mes数据OK，开始检查数据完整性，SN：" + Alignment.product.SN, (int)MachineStation.主监控, LogLevel.Info);
                                    Dictionary<string, string> datas = new Dictionary<string, string>();
                                    datas.Add("令牌", MESDataDefine.StrCMD);
                                    datas.Add("线体", MESDataDefine.MESLXData.GTK_线体);
                                    datas.Add("工站", MESDataDefine.MESLXData.GTK_工站);
                                    datas.Add("工位", MESDataDefine.MESLXData.GTK_工位);
                                    datas.Add("产品条码", Alignment.product.SN);
                                    LogAuto.Notify("开始检查追溯信息，SN：" + Alignment.product.SN, (int)MachineStation.主监控, LogLevel.Info);
                                    mesFlow.Action(MESAndHIVEType.MES.方法.检查追溯, datas);
                                    result = mesFlow.GetMESFlowResult(MESAndHIVEType.MES.方法.检查追溯, 5000);
                                    m_nStep = (int)AlignmentMode_WorkStep.等待检查追溯完成;
                                }
                                else
                                {
                                    LogAuto.Notify("上传mes数据OK", (int)MachineStation.主监控, LogLevel.Info);
                                    timerDelay.Enabled = false;
                                    timerDelay.Interval = 1000;
                                    timerDelay.Start();
                                    m_nStep = (int)AlignmentMode_WorkStep.压缩图片;
                                }
                            }
                        }
                        break;
                    case AlignmentMode_WorkStep.等待检查追溯完成:
                        if (mesFlow.IsIdle(MESAndHIVEType.MES.方法.检查追溯))
                        {
                            if (result.flowRunStatus != MESFlowResult.FlowRunStatus.success)
                            {
                                if (result.errorInfo.Contains("步骤结果超时"))
                                {
                                    SNShowEvent(Alignment.product.SN, false);
                                    string str = Alignment.product.SN + "," + Alignment.product.UC + "," + "检查追溯反馈超时";
                                    LogAuto.SaveNGData(str);
                                    ShowshowHealth("Mes反馈超时");
                                    LogAuto.Notify("检查追溯反馈超时", (int)MachineStation.主监控, LogLevel.Info);
                                    m_nStep = (int)AlignmentMode_WorkStep.连三不连五变量;
                                }
                                else
                                {
                                    SNShowEvent(Alignment.product.SN, false);
                                    string strMesResult = result.requestMap[MESAndHIVEType.MES.方法.检查追溯.ToString()].returnData;
                                    string str = Alignment.product.SN + "," + Alignment.product.UC + "," + strMesResult;
                                    LogAuto.SaveNGData(str);
                                    ShowshowHealth("检查追溯给MES失败:" + strMesResult);
                                    LogAuto.Notify("检查追溯给MES失败", (int)MachineStation.主监控, LogLevel.Info);
                                    m_nStep = (int)AlignmentMode_WorkStep.连三不连五变量;
                                }
                            }
                            else
                            {
                                LogAuto.Notify("上传mes数据OK", (int)MachineStation.主监控, LogLevel.Info);
                                timerDelay.Enabled = false;
                                timerDelay.Interval = 1000;
                                timerDelay.Start();
                                m_nStep = (int)AlignmentMode_WorkStep.压缩图片;
                            }
                        }
                        break;
                    case AlignmentMode_WorkStep.压缩图片:
                        if (timerDelay.Enabled == false)
                        {
                            DateTime date = DateTime.Now;
                            ZIPName = Alignment.product.SN + "_" + MachineDataDefine.settingData.ProjectCode + "_" + MESDataDefine.MESLXData.StrMacName+"_"
                                + MachineDataDefine.settingData.Station + "_" + MachineDataDefine.settingData.Machine + "_" + date.ToString("yyyyMMddHHmmss") + ".zip";
                            fullFileName = MESDataDefine.MESLXData.StrLocalPictureZipPath + "\\" + date.ToString("yyyy-MM-dd") + "\\" + ZIPName;
                            MachineDataDefine.ZipFilePath = MESDataDefine.MESLXData.StrLocalPictureZipPathName + "//" + date.ToString("yyyy-MM-dd") + "//" + ZIPName;
                            string errMSG = "";
                            int photoCount = Directory.GetFiles(MESDataDefine.MESLXData.StrCCDPicturePath).Length;
                            MachineDataDefine.ShowPram[0] = photoCount.ToString();
                            //foreach (SpecClass item in MachineDataDefine.MachineCfgS.SpecClasss)
                            //{
                            //    if (item.name == "picture_quantity" && item.b_Use && MachineDataDefine.machineState.b_UseCCD)
                            //    {
                            //        LogAuto.photoCountData(date, Alignment.product.SN, photoCount, item);
                            //        if (photoCount < item.LSpec || photoCount > item.LSpec)
                            //        {
                            //            MachineDataDefine.isOkSCUD = 0;
                            //            string err = "SN=" + Alignment.product.SN + ", ⽬标图像数量" + item.LSpec.ToString() + "张\n\r"
                            //                + "检测到压缩包中图像数量 < ⽬标数量。请检查确认。\n\r"
                            //                + "重要提醒: 异常排除后请与AME/FE确认以恢复点胶控制为允许点胶状态。";
                            //            ShowSignificant?.BeginInvoke(err,null,null);
                            //        }
                            //        break;
                            //    }
                            //}
                            Thread.Sleep(100);
                            ZIPHelper.myZIPHelper.ZIP(MESDataDefine.MESLXData.StrCCDPicturePath, fullFileName, ref errMSG);
                            m_nStep = (int)AlignmentMode_WorkStep.上传HIVE;
                        }
                        break;
                    case AlignmentMode_WorkStep.上传HIVE:
                        #region 上传HIVE
                        //if (MachineDataDefine.machineState.b_UseHive)
                        //{
                        LogAuto.Notify("上传HIVE数据", (int)MachineStation.主监控, LogLevel.Info);
                        Dictionary<string, string> dataDir = new Dictionary<string, string>();
                        dataDir.Add("产品SN", Alignment.product.SN);
                        dataDir.Add("工站", MESDataDefine.MESLXData.terminalName);
                        dataDir.Add("mac地址", MachineDataDefine.hive_mac);
                        dataDir.Add("载具号", Alignment.product.UC);
                        dataDir.Add("结果", "true");
                        dataDir.Add("剩余时间", product.BIN);
                        dataDir.Add("开始时间", product.startTime.ToString(TimeTool.GetHIVETimeFormat())); //TimeManages.getTimeManage(Alignment.SN).alignmentStartTime.timeForJ8);
                        dataDir.Add("结束时间", product.endTime.ToString(TimeTool.GetHIVETimeFormat())); //TimeManages.getTimeManage(Alignment.SN).alignmentEndTime.timeForJ81addTime);
                        dataDir.Add("软件版本", MESDataDefine.MESLXData.SW_Version);
                        dataDir.Add("极限版本", MESDataDefine.MESLXData.limits_version);
                        string[] temp = MESDataDefine.MESLXData.SW_Version.Replace(".", "").Split('_');
                        double ver_dig = Convert.ToDouble(temp[1] + "." + temp[2]);
                        dataDir.Add("verdig值", ver_dig.ToString());
                        dataDir.Add("open_time时间", opentime.ToString());
                        if (!MachineDataDefine.machineState.b_UseCCD)
                        {
                            // datas.Clear();
                            dataDir.Add("OffsetX值", "999");
                            dataDir.Add("OffsetY值", "999");
                            dataDir.Add("OffsetR值", "999");
                            dataDir.Add("段差值1", "0");
                            dataDir.Add("段差值2", "0");
                            dataDir.Add("段差值3", "0");
                            dataDir.Add("段差值4", "0");
                            dataDir.Add("段差值5", "0");
                            dataDir.Add("段差值6", "0");
                            dataDir.Add("段差值7", "0");
                            dataDir.Add("段差值8", "0");
                            dataDir.Add("ShiftP1P5值", "0");
                            dataDir.Add("ShiftP2P6值", "0");
                            dataDir.Add("ShiftP3P7值", "0");
                            dataDir.Add("ShiftP4P8值", "0");
                            dataDir.Add("最优解值", "0");
                            dataDir.Add("OffsetX_1值", "999");
                            dataDir.Add("OffsetY_1值", "999");
                            dataDir.Add("OffsetR_1值", "999");
                            dataDir.Add("段差_1值", "0");
                            dataDir.Add("段差_2值", "0");
                            dataDir.Add("段差_3值", "0");
                            dataDir.Add("段差_4值", "0");
                            dataDir.Add("段差_5值", "0");
                            dataDir.Add("段差_6值", "0");
                            dataDir.Add("段差_7值", "0");
                            dataDir.Add("段差_8值", "0");
                            dataDir.Add("ShiftP11P15值", "999");
                            dataDir.Add("ShiftP12P16值", "999");
                            dataDir.Add("ShiftP13P17值", "999");
                            dataDir.Add("ShiftP14P18值", "999");
                            dataDir.Add("最优解3", "0");
                            dataDir.Add("调整次数", index.ToString());
                            dataDir.Add("P1_Init值", "999");
                            dataDir.Add("P2_Init值", "999");
                            dataDir.Add("P3_Init值", "999");
                            dataDir.Add("P4_Init值", "999");
                            dataDir.Add("P5_Init值", "999");
                            dataDir.Add("P6_Init值", "999");
                            dataDir.Add("P7_Init值", "999");
                            dataDir.Add("P8_Init值", "999");
                            dataDir.Add("CAP15值1", "999");
                            dataDir.Add("CAP26值1", "999");
                            dataDir.Add("CAP37值1", "999");
                            dataDir.Add("CAP48值1", "999");
                            dataDir.Add("HSG15值1", "999");
                            dataDir.Add("HSG26值1", "999");
                            dataDir.Add("HSG37值1", "999");
                            dataDir.Add("HSG48值1", "999");
                            dataDir.Add("CAP15值2", "999");
                            dataDir.Add("CAP26值2", "999");
                            dataDir.Add("CAP37值2", "999");
                            dataDir.Add("CAP48值2", "999");
                            dataDir.Add("HSG15值2", "999");
                            dataDir.Add("HSG26值2", "999");
                            dataDir.Add("HSG37值2", "999");
                            dataDir.Add("HSG48值2", "999");
                            dataDir.Add("CAP15值3", "999");
                            dataDir.Add("CAP26值3", "999");
                            dataDir.Add("CAP37值3", "999");
                            dataDir.Add("CAP48值3", "999");
                            dataDir.Add("HSG15值3", "999");
                            dataDir.Add("HSG26值3", "999");
                            dataDir.Add("HSG37值3", "999");
                            dataDir.Add("HSG48值3", "999");
                            dataDir.Add("点位值", "999");
                            dataDir.Add("模拟值1", "999");
                            dataDir.Add("模拟值2", "999");
                            dataDir.Add("模拟值3", "999");
                            dataDir.Add("模拟值4", "999");
                            dataDir.Add("模拟值5", "999");
                            dataDir.Add("模拟值6", "999");
                            dataDir.Add("模拟值7", "999");
                            dataDir.Add("模拟值8", "999");
                        }
                        else
                        {
                            dataDir.Add("OffsetX_1值", datas["OffsetX"]);
                            dataDir.Add("OffsetY_1值", datas["OffsetY"]);
                            dataDir.Add("OffsetR_1值", datas["OffsetR"]);
                            dataDir.Add("段差_1值", datas["P1"]);
                            dataDir.Add("段差_2值", datas["P2"]);
                            dataDir.Add("段差_3值", datas["P3"]);
                            dataDir.Add("段差_4值", datas["P4"]);
                            dataDir.Add("段差_5值", datas["P5"]);
                            dataDir.Add("段差_6值", datas["P6"]);
                            dataDir.Add("段差_7值", datas["P7"]);
                            dataDir.Add("段差_8值", datas["P8"]);
                            dataDir.Add("ShiftP11P15值", datas["ShiftP1P5"]);
                            dataDir.Add("ShiftP12P16值", datas["ShiftP2P6"]);
                            dataDir.Add("ShiftP13P17值", datas["ShiftP3P7"]);
                            dataDir.Add("ShiftP14P18值", datas["ShiftP4P8"]);

                            if (MachineDataDefine.b_UseLAD || b_DataModel)
                            {
                                if (MachineDataDefine.LADModel == 2)
                                {
                                    dataDir.Add("OffsetX值", "0");
                                    dataDir.Add("OffsetY值", "0");
                                    dataDir.Add("OffsetR值", "0");
                                    dataDir.Add("段差值1", "0");
                                    dataDir.Add("段差值2", "0");
                                    dataDir.Add("段差值3", "0");
                                    dataDir.Add("段差值4", "0");
                                    dataDir.Add("段差值5", "0");
                                    dataDir.Add("段差值6", "0");
                                    dataDir.Add("段差值7", "0");
                                    dataDir.Add("段差值8", "0");
                                    dataDir.Add("ShiftP1P5值", "0");
                                    dataDir.Add("ShiftP2P6值", "0");
                                    dataDir.Add("ShiftP3P7值", "0");
                                    dataDir.Add("ShiftP4P8值", "0");
                                    dataDir.Add("最优解值", "0");
                                }
                                else if (b_DataModel)
                                {
                                    dataDir.Add("OffsetX值", "0");
                                    dataDir.Add("OffsetY值", "0");
                                    dataDir.Add("OffsetR值", "0");
                                    dataDir.Add("段差值1", "0");
                                    dataDir.Add("段差值2", "0");
                                    dataDir.Add("段差值3", "0");
                                    dataDir.Add("段差值4", "0");
                                    dataDir.Add("段差值5", "0");
                                    dataDir.Add("段差值6", "0");
                                    dataDir.Add("段差值7", "0");
                                    dataDir.Add("段差值8", "0");
                                    dataDir.Add("ShiftP1P5值", "0");
                                    dataDir.Add("ShiftP2P6值", "0");
                                    dataDir.Add("ShiftP3P7值", "0");
                                    dataDir.Add("ShiftP4P8值", "0");
                                    dataDir.Add("最优解值", "0");
                                }
                            }
                            else
                            {
                                dataDir.Add("OffsetX值", datas1["OffsetX"]);
                                dataDir.Add("OffsetY值", datas1["OffsetY"]);
                                dataDir.Add("OffsetR值", datas1["OffsetR"]);
                                dataDir.Add("段差值1", datas1["P1"]);
                                dataDir.Add("段差值2", datas1["P2"]);
                                dataDir.Add("段差值3", datas1["P3"]);
                                dataDir.Add("段差值4", datas1["P4"]);
                                dataDir.Add("段差值5", datas1["P5"]);
                                dataDir.Add("段差值6", datas1["P6"]);
                                dataDir.Add("段差值7", datas1["P7"]);
                                dataDir.Add("段差值8", datas1["P8"]);
                                dataDir.Add("ShiftP1P5值", datas1["ShiftP1P5"]);
                                dataDir.Add("ShiftP2P6值", datas1["ShiftP2P6"]);
                                dataDir.Add("ShiftP3P7值", datas1["ShiftP3P7"]);
                                dataDir.Add("ShiftP4P8值", datas1["ShiftP4P8"]);
                                dataDir.Add("最优解值", datas1["最优解"]);
                            }
                            dataDir.Add("P1_Init值", checkData1["P1"]);
                            dataDir.Add("P2_Init值", checkData1["P2"]);
                            dataDir.Add("P3_Init值", checkData1["P3"]);
                            dataDir.Add("P4_Init值", checkData1["P4"]);
                            dataDir.Add("P5_Init值", checkData1["P5"]);
                            dataDir.Add("P6_Init值", checkData1["P6"]);
                            dataDir.Add("P7_Init值", checkData1["P7"]);
                            dataDir.Add("P8_Init值", checkData1["P8"]);
                            dataDir.Add("CAP15值1", checkData1["CAP15"]);
                            dataDir.Add("CAP26值1", checkData1["CAP26"]);
                            dataDir.Add("CAP37值1", checkData1["CAP37"]);
                            dataDir.Add("CAP48值1", checkData1["CAP48"]);
                            dataDir.Add("HSG15值1", checkData1["HSG15"]);
                            dataDir.Add("HSG26值1", checkData1["HSG26"]);
                            dataDir.Add("HSG37值1", checkData1["HSG37"]);
                            dataDir.Add("HSG48值1", checkData1["HSG48"]);
                            dataDir.Add("CAP15值2", checkData2["CAP15"]);
                            dataDir.Add("CAP26值2", checkData2["CAP26"]);
                            dataDir.Add("CAP37值2", checkData2["CAP37"]);
                            dataDir.Add("CAP48值2", checkData2["CAP48"]);
                            dataDir.Add("HSG15值2", checkData2["HSG15"]);
                            dataDir.Add("HSG26值2", checkData2["HSG26"]);
                            dataDir.Add("HSG37值2", checkData2["HSG37"]);
                            dataDir.Add("HSG48值2", checkData2["HSG48"]);
                            dataDir.Add("CAP15值3", checkData3["CAP15"]);
                            dataDir.Add("CAP26值3", checkData3["CAP26"]);
                            dataDir.Add("CAP37值3", checkData3["CAP37"]);
                            dataDir.Add("CAP48值3", checkData3["CAP48"]);
                            dataDir.Add("HSG15值3", checkData3["HSG15"]);
                            dataDir.Add("HSG26值3", checkData3["HSG26"]);
                            dataDir.Add("HSG37值3", checkData3["HSG37"]);
                            dataDir.Add("HSG48值3", checkData3["HSG48"]);
                            dataDir.Add("点位值", datas1["position"]);
                            dataDir.Add("模拟值1", datas1["P1_EXCEPT"]);
                            dataDir.Add("模拟值2", datas1["P2_EXCEPT"]);
                            dataDir.Add("模拟值3", datas1["P3_EXCEPT"]);
                            dataDir.Add("模拟值4", datas1["P4_EXCEPT"]);
                            dataDir.Add("模拟值5", datas1["P5_EXCEPT"]);
                            dataDir.Add("模拟值6", datas1["P6_EXCEPT"]);
                            dataDir.Add("模拟值7", datas1["P7_EXCEPT"]);
                            dataDir.Add("模拟值8", datas1["P8_EXCEPT"]);

                            dataDir.Add("调整次数", index.ToString());
                        }
                        //double timehive = Convert.ToDouble((HIVE.HIVEInstance.hivestoptime[0] - HIVE.HIVEInstance.lastStoptime[0]).TotalSeconds.ToString("f4"));
                        //if (timehive > 3600)
                        //{
                        //    timehive = 3600;
                        //}
                        dataDir.Add("产品CT", Alignment.product.output_ct.ToString("0.000"));//timehive.ToString());
                      //  string ct = (Convert.ToDateTime(TimeManages.getTimeManage(Alignment.SN).alignmentEndTime.timeForStraddTime) - Convert.ToDateTime(TimeManages.getTimeManage(Alignment.SN).alignmentStartTime.timeForStr)).TotalSeconds.ToString();
                        dataDir.Add("整体CT", Alignment.product.ct.ToString("0.000"));//ct);

                        //if (string.IsNullOrWhiteSpace(Alignment.SN))
                        //{
                        //    Alignment.SN = "TEST" + DateTime.Now.ToString("HHmmss");
                        //}
                        //Alignment.SN = Alignment.SN.PadLeft(10, '0');
                        //dataDir["产品SN"] = Alignment.SN;
                        dataDir.Add("压缩包路径", fullFileName);
                        dataDir.Add("压缩包名称", ZIPName);
                        MESAndHIVEType.运行阶段 hiveType = MESAndHIVEType.运行阶段.HIVE_上传MachineData;
                        if (MachineDataDefine.b_UseLAD)
                        {
                            dataDir.Add("LAD类型", MachineDataDefine.LADModel.ToString());
                            dataDir.Add("操作员序列号", MachineDataDefine.LADOPID.ToString());
                            // dataDir.Add("测试时间", DateTime.Now.ToString("yyyyMMddHHmmss"));
                            dataDir.Add("测试时间", MachineDataDefine.测试时间);
                            hiveType = MESAndHIVEType.运行阶段.HIVE_上传MachineData_LAD;
                        }
                        if (MachineDataDefine.machineState.b_UseRemoteQualification)
                        {
                            //Add20250211
                            dataDir.Add("远程模式", "true");
                            LogAuto.Notify("开启远程模式,保存HIVELog！", (int)MachineStation.主监控, LogLevel.Info);
                            hiveFlow.Action(hiveType, dataDir);
                            result = hiveFlow.GetMESFlowResult(hiveType, 3000);

                        }
                        if (MachineDataDefine.machineState.b_UseHive)
                        {
                            //Add20250211
                            if (dataDir.ContainsKey("远程模式"))
                            {
                                dataDir["远程模式"] = "true";
                            }
                            else
                            {
                                dataDir.Add("远程模式", "false");
                            }
                            hiveFlow.Action(hiveType, dataDir);
                            result = hiveFlow.GetMESFlowResult(hiveType, 5000);
                            if (!result.requestMap.ContainsKey(hiveType.ToString()) ||!result.requestMap[hiveType.ToString()].returnData.Contains("Success machinedata logged"))
                            {
                                string str = Alignment.product.SN + "," + Alignment.product.UC + "," + result;
                                LogAuto.SaveNGData(str);
                                ShowshowHealth("Hive上传失败");
                                m_nStep = (int)AlignmentMode_WorkStep.连三不连五变量;
                                break;
                            }
                        }

                        //调机模式下，空跑载具记录FAT数据
                        if (frm_Maintenance.isOnlineProcessing)
                        {
                            LogAuto.SaveFATData(TestModeInputTime + "," + MESDataDefine.MESLXData.terminalName + "," + Alignment.product.UC + ",1," + Alignment.product.output_ct.ToString("0.000") + ",UC Pass Station");
                        }

                        //}
                        //if (MachineDataDefine.machineState.b_UseRemoteQualification)
                        //{
                        //    //Add20250211
                        //    LogAuto.Notify("开启远程模式,保存HIVELog！", (int)MachineStation.主监控, LogLevel.Info);
                        //    hiveFlow.Action(MESAndHIVEType.运行阶段.HIVE_上传MachineData, dataDir);
                        //    result = hiveFlow.GetMESFlowResult(MESAndHIVEType.运行阶段.HIVE_上传MachineData);
                        //}

                        #region  LAD模式

                        // frm_Main.formData.CTUnit1.EndDoLeft("1234567890", 10.ToString());
                        if (MachineDataDefine.b_UseLAD)
                        {
                            LogAuto.Notify("使用LAD模式", (int)MachineStation.主监控, LogLevel.Info);
                            if (MachineDataDefine.LADModel == 1)//CPK
                            {
                                LogAuto.Notify("进入CPK模式", (int)MachineStation.主监控, LogLevel.Info);
                                if (productCount == 32)
                                {
                                    LogAuto.Notify("已做完32片料", (int)MachineStation.主监控, LogLevel.Info);
                                    MachineDataDefine.LADOPID = 1;
                                    #region  禁用
                                    //if (dia.DialogResult == System.Windows.Forms.DialogResult.OK)
                                    //{
                                    //    productCount = 0;
                                    //}
                                    //else
                                    //{
                                    //    //frm_Main.formData?.ChartTime1.SetRunStatus(Chart.ChartTime.MachineStatus.idle);
                                    //    MachineDataDefine.b_UseLAD = false;
                                    //}
                                    //Thread th = new Thread(new ThreadStart(() =>
                                    //{
                                    //    dia_ChooseFrm dia = new FormView._4弹窗.dia_ChooseFrm(this);
                                    //    Application.Run(dia);

                                    //}));
                                    #endregion
                                }
                            }
                            else if (MachineDataDefine.LADModel == 2)//GRR
                            {
                                LogAuto.Notify("进入GRR模式", (int)MachineStation.主监控, LogLevel.Info);
                                //  if (productCount ==30)
                                if (productCount == 30)
                                {
                                    LogAuto.Notify("已做完30片料", (int)MachineStation.主监控, LogLevel.Info);
                                    #region  禁用
                                    //if (dia.DialogResult == System.Windows.Forms.DialogResult.OK)
                                    //{
                                    //    productCount = 0;
                                    //    MachineDataDefine.LADOPID = 1;
                                    //}
                                    //else
                                    //{
                                    //    MachineDataDefine.LADOPID = 2;
                                    //}
                                    //Thread th = new Thread(new ThreadStart(() =>
                                    //{
                                    //    dia_ChooseFrm dia = new FormView._4弹窗.dia_ChooseFrm(this);

                                    //    Application.Run(dia);
                                    //    dia.ShowDialog();

                                    //}));
                                    #endregion
                                }
                                // else if (productCount == 60)
                                else if (productCount == 60)
                                {
                                    LogAuto.Notify("已做完60片料", (int)MachineStation.主监控, LogLevel.Info);
                                    #region  禁用
                                    //if (dia.DialogResult == System.Windows.Forms.DialogResult.OK)
                                    //{
                                    //    productCount = 30;
                                    //    MachineDataDefine.LADOPID = 2;
                                    //}
                                    //else
                                    //{
                                    //    MachineDataDefine.LADOPID = 3;
                                    //}
                                    //Thread th = new Thread(new ThreadStart(() =>
                                    //{
                                    //    dia_ChooseFrm dia = new FormView._4弹窗.dia_ChooseFrm(this);
                                    //    Application.Run(dia);

                                    //}));
                                    #endregion
                                }
                                //  else if (productCount == 90)
                                else if (productCount == 90)
                                {
                                    LogAuto.Notify("已做完90片料", (int)MachineStation.主监控, LogLevel.Info);
                                    #region 禁用
                                    //if (dia.DialogResult == System.Windows.Forms.DialogResult.OK)
                                    //{
                                    //    productCount = 60;
                                    //    MachineDataDefine.LADOPID = 3;
                                    //}
                                    //else
                                    //{
                                    //   // frm_Main.formData?.ChartTime1.SetRunStatus(Chart.ChartTime.MachineStatus.idle); frm_Main.formData?.ChartTime1.SetRunStatus(Chart.ChartTime.MachineStatus.idle);
                                    //    MachineDataDefine.b_UseLAD = false;
                                    //}
                                    //Thread th = new Thread(new ThreadStart(() =>
                                    //{
                                    //    dia_ChooseFrm dia = new FormView._4弹窗.dia_ChooseFrm(this);
                                    //    Application.Run(dia);

                                    //}));
                                    #endregion
                                }
                                if (MachineDataDefine.downLad)
                                {
                                    LadNum = 0;
                                    MachineDataDefine.downLad = false;
                                    // Alignment.alignProductCompelet = true;
                                    m_nStep = (int)AlignmentMode_WorkStep.Start;
                                    break;
                                }
                                else
                                {
                                    if (LadNum < 3 && !下料)
                                    {
                                        timerDelay.Enabled = false;
                                        timerDelay.Interval = 1500;
                                        timerDelay.Start();
                                        m_nStep = (int)AlignmentMode_WorkStep.LAD等待延时;
                                        break;
                                    }
                                    else
                                    {
                                        LadNum = 0;
                                        m_nStep = (int)AlignmentMode_WorkStep.Start;
                                        break;
                                    }
                                }
                            }
                            else if (MachineDataDefine.LADModel == 3)//SCS
                            {
                                if (productCount == 10)
                                {
                                    LogAuto.Notify("已做完10片料", (int)MachineStation.主监控, LogLevel.Info);
                                }
                            }
                        }
                        #endregion

                        #region 取消PDCA上传数据，直接重回start
                        //if (MachineDataDefine.machineState.b_UsePDCA)
                        //{
                        //    m_nStep = (int)AlignmentMode_WorkStep.上传PDCA;
                        //}
                        //else
                        //{
                        #endregion

                        #endregion

                        if (MachineDataDefine.machineState.b_UseMes)//判断是否走mes流程
                        {
                            if (MachineDataDefine.machineState.b_UseSendPic)
                            {
                                m_nStep = (int)AlignmentMode_WorkStep.MES上传图片;
                            }
                            else
                            {
                                m_nStep = (int)AlignmentMode_WorkStep.提交过站;
                            }
                        }
                        else
                        {
                            if (MachineDataDefine.machineState.b_UseTakePhoto1)
                            {
                                m_nStep = (int)AlignmentMode_WorkStep.调整位定位销固定顶升气缸下1;
                                break;
                            }
                            m_nStep = (int)AlignmentMode_WorkStep.Start;
                        }
                        break;
                    case AlignmentMode_WorkStep.MES上传图片:
                        if (MachineDataDefine.machineState.b_UseCCD)
                        {
                            try
                            {
                                Dictionary<string, string> param = new Dictionary<string, string>();
                                if (MachineDataDefine.settingData.Site == "GTK")
                                {
                                    //GTK参数组合
                                    param.Add("MES图片文件夹地址", fullFileName.Replace(".zip", ""));
                                    param.Add("产品条码", Alignment.product.SN);
                                    param.Add("工位", MESDataDefine.MESLXData.GTK_工位);
                                    param.Add("图片类型", "1");
                                }
                                else
                                {
                                    param.Add("设备ID", MESDataDefine.MESLXData.terminalName);
                                    param.Add("产品码", Alignment.product.SN);
                                    param.Add("文件名", ZIPName);
                                    param.Add("设备名称", MESDataDefine.MESLXData.StrStationID);
                                    byte[] Imgdatas = File.ReadAllBytes(fullFileName);
                                    param.Add("文件数据", Convert.ToBase64String(Imgdatas));
                                }

                                //发送请求
                                mesFlow.Action(MESAndHIVEType.MES.方法.MES上传图片, param);
                                result = mesFlow.GetMESFlowResult(MESAndHIVEType.MES.方法.MES上传图片, 5000);
                                m_nStep = (int)AlignmentMode_WorkStep.提交过站;
                            }
                            catch (Exception)
                            {
                                ShowshowHealth("上传图片失败:" + result.errorInfo + "\r\nTải hình ảnh lên không thành công.");
                                LogAuto.Notify("上传图片失败", (int)MachineStation.主监控, LogLevel.Info);
                                m_nStep = (int)AlignmentMode_WorkStep.提交过站;
                            }
                            break;
                        }
                        else
                        {
                            m_nStep = (int)AlignmentMode_WorkStep.提交过站;
                        }
                        break;
                    case AlignmentMode_WorkStep.提交过站:
                        {
                            Dictionary<string, string> datas = new Dictionary<string, string>();
                            if (MachineDataDefine.settingData.Site == "GTK")
                            {
                                datas.Add("令牌", MESDataDefine.StrCMD);
                                datas.Add("线体", MESDataDefine.MESLXData.GTK_线体);
                                datas.Add("工站", MESDataDefine.MESLXData.GTK_工站);
                                datas.Add("工位", MESDataDefine.MESLXData.GTK_工位);
                                datas.Add("产品条码", Alignment.product.SN);
                            }
                            else
                            {
                                datas.Add("工站", MESDataDefine.MESLXData.terminalName);
                                datas.Add("产品码", Alignment.product.SN);
                                datas.Add("载具编号", Alignment.product.UC);
                            }
                            mesFlow.Action(MESAndHIVEType.MES.方法.提交过站, datas);
                            result = mesFlow.GetMESFlowResult(MESAndHIVEType.MES.方法.提交过站, 3000);
                            m_nStep = (int)AlignmentMode_WorkStep.等待提交过站完成;
                        }
                        break;
                    case AlignmentMode_WorkStep.等待提交过站完成:
                        if (mesFlow.IsIdle(MESAndHIVEType.MES.方法.提交过站))
                        {
                            if (result.flowRunStatus != MESFlowResult.FlowRunStatus.success)
                            {
                                if (result.errorInfo.Contains("步骤结果超时"))
                                {
                                    string str = Alignment.product.SN + "," + Alignment.product.UC + "," + "mes过站反馈超时";
                                    LogAuto.SaveNGData(str);
                                    ShowshowHealth("mes过站反馈超时");
                                    LogAuto.Notify("mes过站反馈超时", (int)MachineStation.主监控, LogLevel.Info);
                                    m_nStep = (int)AlignmentMode_WorkStep.连三不连五变量;
                                }
                                else
                                {
                                    string strMesResult = result.requestMap[MESAndHIVEType.MES.方法.提交过站.ToString()].returnData;
                                    string str = Alignment.product.SN + "," + Alignment.product.UC + "," + strMesResult;
                                    LogAuto.SaveNGData(str);
                                    ShowshowHealth("提交过站失败:" + strMesResult);
                                    LogAuto.Notify("提交过站失败", (int)MachineStation.主监控, LogLevel.Info);
                                    m_nStep = (int)AlignmentMode_WorkStep.连三不连五变量;
                                }
                            }
                            else
                            {
                                LogAuto.Notify("MES过站OK", (int)MachineStation.主监控, LogLevel.Info);
                                MachineDataDefine.MachineControlS.continueNG_three.Clear();
                                if (MachineDataDefine.machineState.b_UseTakePhoto1)
                                {
                                    m_nStep = (int)AlignmentMode_WorkStep.调整位定位销固定顶升气缸下1;
                                    break;
                                }
                                if (errorData)
                                {
                                    errorData = false;
                                    m_nStep = (int)AlignmentMode_WorkStep.连三不连五变量;
                                    break;
                                }
                                m_nStep = (int)AlignmentMode_WorkStep.Start;
                            }
                        }
                        break;
                    case AlignmentMode_WorkStep.上传PDCA:
                        if (true)
                        {
                            LogAuto.Notify("上传PDCA！", (int)MachineStation.主监控, LogLevel.Info);
                            Dictionary<string, string> datas11 = new Dictionary<string, string>();
                            datas11.Add("产品SN", Alignment.product.SN);
                            datas11.Add("开始时间", Alignment.product.startTime.ToString("yyyy-MM-dd HH:mm:ss"));//TimeManages.getTimeManage(Alignment.SN).alignmentStartTime.timeForStr);
                            datas11.Add("结束时间", Alignment.product.endTime.ToString("yyyy-MM-dd HH:mm:ss"));//TimeManages.getTimeManage(Alignment.SN).alignmentEndTime.timeForStraddTime);
                            datas11.Add("软件版本", MESDataDefine.MESLXData.SW_Version);
                            datas11.Add("载具号", Alignment.product.UC);// Alignment.holderSN);
                            datas11.Add("OffsetX值", datas1["OffsetX"]);
                            datas11.Add("OffsetY值", datas1["OffsetY"]);
                            datas11.Add("OffsetR值", datas1["OffsetR"]);
                            datas11.Add("P1值", datas1["P1"]);
                            datas11.Add("P2值", datas1["P2"]);
                            datas11.Add("P3值", datas1["P3"]);
                            datas11.Add("P4值", datas1["P4"]);
                            datas11.Add("P5值", datas1["P5"]);
                            datas11.Add("P6值", datas1["P6"]);
                            datas11.Add("P7值", datas1["P7"]);
                            datas11.Add("P8值", datas1["P8"]);
                            datas11.Add("Shift1值", datas1["ShiftP1P5"]);
                            datas11.Add("Shift2值", datas1["ShiftP2P6"]);
                            datas11.Add("Shift3值", datas1["ShiftP3P7"]);
                            datas11.Add("Shift4值", datas1["ShiftP4P8"]);
                            datas11.Add("最优解值", datas1["最优解"]);
                            datas11.Add("OffsetX_1值", datas["OffsetX"]);
                            datas11.Add("OffsetY_1值", datas["OffsetY"]);
                            datas11.Add("OffsetR_1值", datas["OffsetR"]);
                            datas11.Add("P1_1值", datas["P1"]);
                            datas11.Add("P2_1值", datas["P2"]);
                            datas11.Add("P3_1值", datas["P3"]);
                            datas11.Add("P4_1值", datas["P4"]);
                            datas11.Add("P5_1值", datas["P5"]);
                            datas11.Add("P6_1值", datas["P6"]);
                            datas11.Add("P7_1值", datas["P7"]);
                            datas11.Add("P8_1值", datas["P8"]);
                            datas11.Add("Shift1_1值", datas["ShiftP1P5"]);
                            datas11.Add("Shift2_1值", datas["ShiftP2P6"]);
                            datas11.Add("Shift3_1值", datas["ShiftP3P7"]);
                            datas11.Add("Shift4_1值", datas["ShiftP4P8"]);
                            datas11.Add("最优解3", datas["最优解"]);
                            datas11.Add("调整次数", index.ToString());
                           // string ctpdca = (Convert.ToDateTime(TimeManages.getTimeManage(Alignment.SN).alignmentEndTime.timeForStradd) - Convert.ToDateTime(TimeManages.getTimeManage(Alignment.SN).alignmentStartTime.timeForStr)).TotalSeconds.ToString();
                            datas11.Add("设备CT", Alignment.product.ct.ToString("0.000"));// ctpdca);
                            datas11.Add("压缩图片路径", MESDataDefine.MESLXData.StrPDCAImagePath + MachineDataDefine.ZipFilePath);
                            datas11.Add("电脑名称", MESDataDefine.MESLXData.StrUser);
                            datas11.Add("电脑密码", MESDataDefine.MESLXData.StrPassWord);

                            Post.POSTClass.AddCMD(0, Post.CMDStep.上传PDCA, datas11);
                            timerDelay.Enabled = false;
                            timerDelay.Interval = 8000;
                            timerDelay.Start();
                            m_nStep = (int)AlignmentMode_WorkStep.等待PDCA上传完成;

                        }
                        break;
                    case AlignmentMode_WorkStep.等待PDCA上传完成:
                        if (Post.POSTClass.getResult(0, CMDStep.上传PDCA).Result == "OK")
                        {
                            LogAuto.Notify("上传PDCA OK！", (int)MachineStation.主监控, LogLevel.Info);
                            //string ct = (Convert.ToDateTime(TimeManages.getTimeManage(Alignment.SN).alignmentEndTime.timeForStradd) - Convert.ToDateTime(TimeManages.getTimeManage(Alignment.SN).alignmentStartTime.timeForStr)).ToString("0.00");
                            MachineDataDefine.MachineControlS.gross_COF_result = true;
                            MachineDataDefine.MachineControlS.continueNG_three.Clear();
                            m_nStep = (int)AlignmentMode_WorkStep.Start;
                        }
                        else if (timerDelay.Enabled == false)
                        {
                            LogAuto.Notify("上传数据给PDCA反馈超时！", (int)MachineStation.主监控, LogLevel.Info);
                            string str = Alignment.product.SN + "," + Alignment.product.UC + "," + "上传数据给PDCA反馈超时！";
                            LogAuto.SaveNGData(str);
                            ShowshowHealth("PDCA反馈超时");
                            //Error pError = new Error(ref this.m_NowAddress, "上传数据给PDCA反馈超时！", "", (int)MErrorCode.MES上传参数信息失败);
                            //pError.AddErrSloution("Retry", (int)AlignmentMode_WorkStep.上传PDCA);
                            //pError.AddErrSloution("下料", (int)AlignmentMode_WorkStep.上传失败下料);
                            //pError.ErrorHappen(ref pError, Error.ErrorType.錯誤);
                            m_nStep = (int)AlignmentMode_WorkStep.连三不连五变量;

                        }
                        else if (Post.POSTClass.getResult(0, CMDStep.上传PDCA).Result == "NG")
                        {
                            LogAuto.Notify("上传数据给PDCA失败！", (int)MachineStation.主监控, LogLevel.Info);
                            string str = Alignment.product.SN + "," + Alignment.product.UC + "," + "上传数据给PDCA失败！";
                            LogAuto.SaveNGData(str);
                            ShowshowHealth("上传PDCA失败");
                            m_nStep = (int)AlignmentMode_WorkStep.连三不连五变量;
                        }
                        break;
                    case AlignmentMode_WorkStep.上传失败下料:
                        //SendFail = true;
                        timerDelay.Enabled = false;
                        timerDelay.Interval = 3000;
                        timerDelay.Start();
                        m_nStep = (int)AlignmentMode_WorkStep.Start;
                        break;
                    case AlignmentMode_WorkStep.相机重连:
                        try
                        {
                            if (ConnectionControl.getSocketControl(EnumParam_ConnectionName.CCD).strConnectionOK != "OK")
                            {
                                ConnectionControl.getSocketControl(EnumParam_ConnectionName.CCD).Start();
                            }
                        }
                        catch (Exception ex)
                        {
                        }
                        m_nStep = (int)AlignmentMode_WorkStep.触发相机拍照;
                        break;
                    case AlignmentMode_WorkStep.相机NG抛料:
                        b_Result = false;
                        下料 = true;
                        b_DownloadCheck = false;
                        string str12 = Alignment.product.SN + "," + Alignment.product.UC + "," + "CCD未返回数据！";
                        LogAuto.SaveNGData(str12);
                        m_nStep = (int)AlignmentMode_WorkStep.调整位膨胀气缸回;
                        break;
                    case AlignmentMode_WorkStep.NG抛料:
                        if (膨胀顶升气缸报警)
                        {
                            膨胀顶升气缸报警=false;
                            ShowshowHealth("膨胀顶升气缸报警后  NG抛料");
                        }
                        LogAuto.Notify("NG抛料！", (int)MachineStation.主监控, LogLevel.Info);
                        NG下料 = true;
                        //timerDelay.Enabled = false;
                        //timerDelay.Interval = 3000;
                        //timerDelay.Start();
                        m_nStep = (int)AlignmentMode_WorkStep.调整位膨胀气缸回;
                        break;
                    case AlignmentMode_WorkStep.LAD等待延时:
                        if (timerDelay.Enabled == false)
                        {
                            m_nStep = m_nStep = (int)AlignmentMode_WorkStep.调整位定位销固定顶升气缸上;
                        }
                        break;
                    case AlignmentMode_WorkStep.LAD等待延时1:
                        if (timerDelay.Enabled == false)
                        {
                            m_nStep = m_nStep = m_nStep = (int)AlignmentMode_WorkStep.调整位定位销固定顶升气缸下1;
                        }
                        break;
                    case AlignmentMode_WorkStep.Completed:
                        m_Status = 狀態.待命;
                        break;
                    case AlignmentMode_WorkStep.ThreeAndFive:
                        {
                            if (MachineDataDefine.machineState.UseUpLoadMesErr)  //是否启用连三不连五
                            {
                                if (!MachineDataDefine.MachineControlS.gross_COF_result)
                                {
                                    //Alignment.gross_COF_result = true;
                                    #region  连3不练5
                                    MachineDataDefine.MachineControlS.continueNG_three.Add(DateTime.Now);
                                    MachineDataDefine.MachineControlS.continueNG_five.Add(DateTime.Now);
                                    TimeSpan time35 = MachineDataDefine.MachineControlS.continueNG_five.Last() - MachineDataDefine.MachineControlS.continueNG_five[0];
                                    if (time35.TotalSeconds > MachineDataDefine.machineState.NGNumTime * 60)  //1个小时
                                    {
                                        MachineDataDefine.MachineControlS.continueNG_five.Remove(MachineDataDefine.MachineControlS.continueNG_five[0]);
                                    }
                                    if (MachineDataDefine.MachineControlS.continueNG_three.Count >= MachineDataDefine.machineState.ContinuousNum || MachineDataDefine.MachineControlS.continueNG_five.Count >= MachineDataDefine.machineState.NGNumInTime)
                                    {
                                        string strShowMessage = "";
                                        if (MachineDataDefine.MachineControlS.continueNG_three.Count >= 3)
                                        {
                                            strShowMessage = "连续报警3次";
                                        }
                                        else if (MachineDataDefine.MachineControlS.continueNG_five.Count >= 5)
                                        {
                                            strShowMessage = "一小时不连续报警5次";
                                        }
                                        MachineDataDefine.MachineControlS.continueNG_three.Clear();
                                        MachineDataDefine.MachineControlS.continueNG_five.Clear();
                                        Error pError = new Error(ref this.m_NowAddress, strShowMessage, "", (int)MErrorCode.连续3次NG报警);
                                        pError.AddErrSloution("确认OK,继续生产", (int)AlignmentMode_WorkStep.Start);
                                        pError.ErrorHappen(ref pError, Error.ErrorType.錯誤);
                                    }
                                    #endregion
                                }
                            }
                        }
                        m_nStep = (int)AlignmentMode_WorkStep.Start;
                        break;
                    case AlignmentMode_WorkStep.连三不连五变量:
                        LogAuto.Notify("连三不连五变量NG变量记录！", (int)MachineStation.主监控, LogLevel.Info);
                        MachineDataDefine.MachineControlS.gross_COF_result = false;
                        m_nStep = (int)AlignmentMode_WorkStep.ThreeAndFive;
                        break;
                    case AlignmentMode_WorkStep.异常数据上传MES:
                        //后续增加MES上传内容
                        if (MachineDataDefine.machineState.b_UseMes && MachineDataDefine.settingData.Site == "GTK")//判断是否走mes流程
                        {
                            Dictionary<string, string> datas = new Dictionary<string, string>();
                            datas.Add("令牌", MESDataDefine.StrCMD);
                            datas.Add("线体", MESDataDefine.MESLXData.GTK_线体);
                            datas.Add("工站", MESDataDefine.MESLXData.GTK_工站);
                            datas.Add("工位", MESDataDefine.MESLXData.GTK_工位);
                            datas.Add("产品条码", Alignment.product.SN);
                            mesFlow.Action(MESAndHIVEType.MES.方法.NG载具上传, datas);
                            result = mesFlow.GetMESFlowResult(MESAndHIVEType.MES.方法.NG载具上传, 3000);
                            m_nStep = (int)AlignmentMode_WorkStep.等待NG载具上传完成;

                        }
                        else
                        {
                            m_nStep = (int)AlignmentMode_WorkStep.调整位定位销固定顶升气缸下1;
                        }
                        break;
                    case AlignmentMode_WorkStep.等待NG载具上传完成:
                        if (mesFlow.IsIdle(MESAndHIVEType.MES.方法.NG载具上传))
                        {
                            if (result.flowRunStatus != MESFlowResult.FlowRunStatus.success)
                            {
                                if (result.errorInfo.Contains("步骤结果超时"))
                                {
                                    string str = Alignment.product.SN + "," + Alignment.product.UC + "," + "mes过站反馈超时";
                                    LogAuto.SaveNGData(str);
                                    ShowshowHealth("NG载具上传反馈超时");
                                    LogAuto.Notify("NG载具上传反馈超时", (int)MachineStation.主监控, LogLevel.Info);
                                    //m_nStep = (int)AlignmentMode_WorkStep.连三不连五变量;
                                }
                                else
                                {
                                    string strMesResult = result.requestMap[MESAndHIVEType.MES.方法.NG载具上传.ToString()].returnData;
                                    string str = Alignment.product.SN + "," + Alignment.product.UC + "," + strMesResult;
                                    LogAuto.SaveNGData(str);
                                    ShowshowHealth("NG载具上传失败:" + strMesResult);
                                    LogAuto.Notify("NG载具上传失败", (int)MachineStation.主监控, LogLevel.Info);
                                    //m_nStep = (int)AlignmentMode_WorkStep.连三不连五变量;
                                }
                            }
                            else
                            {
                                LogAuto.Notify("NG载具上传OK", (int)MachineStation.主监控, LogLevel.Info);
                                MachineDataDefine.MachineControlS.continueNG_three.Clear();
                            }
                            m_nStep = (int)AlignmentMode_WorkStep.调整位定位销固定顶升气缸下1;
                        }
                        break;
                    #region //手动做料模式下的流程
                    case AlignmentMode_WorkStep.载具码获取产品SN:
                        LogAuto.Notify("手动做料模式下，载具码获取产品SN！", (int)MachineStation.主监控, LogLevel.Info);
                        Alignment.product.UC = MachineDataDefine.machineState.textUC;
                        Dictionary<string, string> dir1 = new Dictionary<string, string>();
                        if (MachineDataDefine.settingData.Site == "GTK")
                        {
                            dir1.Add("线体", MESDataDefine.MESLXData.GTK_线体);
                            dir1.Add("工站", MESDataDefine.MESLXData.GTK_工站);
                            dir1.Add("工位", MESDataDefine.MESLXData.GTK_工位);
                            dir1.Add("工装码", Alignment.product.UC);
                            dir1.Add("令牌", MESDataDefine.StrCMD);
                        }
                        else
                        {
                            dir1.Add("工站", MESDataDefine.MESLXData.terminalName);
                            dir1.Add("载具编号", Alignment.product.UC);
                        }
                        mesFlow.Action(MESAndHIVEType.MES.方法.UC获取SN, dir1);
                        result = mesFlow.GetMESFlowResult(MESAndHIVEType.MES.方法.UC获取SN, 5000);
                        m_nStep = (int)AlignmentMode_WorkStep.检查UOP;
                        break;
                    case AlignmentMode_WorkStep.检查UOP:
                        if (mesFlow.IsIdle(MESAndHIVEType.MES.方法.UC获取SN))
                        {
                            if (result.flowRunStatus != MESFlowResult.FlowRunStatus.success)
                            {
                                if (result.errorInfo.Contains("步骤结果超时"))
                                {
                                    LogAuto.Notify("UC获取SN 反馈超时！", (int)MachineStation.主监控, LogLevel.Info);
                                    string str = "" + "," + Alignment.product.UC + "," + "UC获取SN 反馈超时";
                                    LogAuto.SaveNGData(str);
                                    Error pError = new Error(ref this.m_NowAddress, "获取SN类型！反馈超时", "", (int)MErrorCode.载具获取产品SN类型失败);
                                    pError.AddErrSloution("Retry", (int)AlignmentMode_WorkStep.载具码获取产品SN);
                                    pError.ErrorHappen(ref pError, Error.ErrorType.錯誤);
                                }
                                else
                                {
                                    LogAuto.Notify("UC获取SN 反馈NG！", (int)MachineStation.主监控, LogLevel.Info);
                                    Error pError = new Error(ref this.m_NowAddress, "获取SN类型！反馈超时", "", (int)MErrorCode.载具获取产品SN类型失败);
                                    pError.AddErrSloution("Retry", (int)AlignmentMode_WorkStep.载具码获取产品SN);
                                    pError.ErrorHappen(ref pError, Error.ErrorType.錯誤);
                                }
                            }
                            else
                            {
                                LogAuto.Notify("UC获取SN OK！", (int)MachineStation.主监控, LogLevel.Info);
                                //拿到产品SN
                                Alignment.product.SN = result.outParameters["产品码"];
                                Dictionary<string, string> dir11 = new Dictionary<string, string>();
                                if (MachineDataDefine.settingData.Site == "GTK")
                                {
                                    dir11.Add("令牌", MESDataDefine.StrCMD);
                                    dir11.Add("线体", MESDataDefine.MESLXData.GTK_线体);
                                    dir11.Add("工站", MESDataDefine.MESLXData.GTK_工站);
                                    dir11.Add("工位", MESDataDefine.MESLXData.GTK_工位);
                                    dir11.Add("产品条码", Alignment.product.SN);
                                }
                                else
                                {
                                    dir11.Add("工站", MESDataDefine.MESLXData.terminalName);
                                    dir11.Add("产品码", Alignment.product.SN);
                                    dir11.Add("载具编号", Alignment.product.UC);
                                }

                                mesFlow.Action(MESAndHIVEType.MES.方法.UOP产品SN, dir11);
                                result = mesFlow.GetMESFlowResult(MESAndHIVEType.MES.方法.UOP产品SN, 5000);
                                m_nStep = (int)AlignmentMode_WorkStep.检查UOP;
                            }
                        }
                        break;
                    case AlignmentMode_WorkStep.判断UOP:
                        if (mesFlow.IsIdle(MESAndHIVEType.MES.方法.UOP产品SN))
                        {
                            if (result.flowRunStatus != MESFlowResult.FlowRunStatus.success)
                            {
                                if (result.errorInfo.Contains("步骤结果超时"))
                                {
                                    LogAuto.Notify("检查UOP 反馈超时！", (int)MachineStation.主监控, LogLevel.Info);
                                    Error pError = new Error(ref this.m_NowAddress, "获取SN类型！反馈超时", "", (int)MErrorCode.载具获取产品SN类型失败);
                                    pError.AddErrSloution("Retry", (int)AlignmentMode_WorkStep.载具码获取产品SN);
                                    pError.ErrorHappen(ref pError, Error.ErrorType.錯誤);
                                }
                                else
                                {
                                    LogAuto.Notify("检查UOP NG！反馈NG！", (int)MachineStation.主监控, LogLevel.Info);
                                    string str = Alignment.product.SN + "," + Alignment.product.UC + "," + result.requestMap["UOP产品SN"].returnData;
                                    LogAuto.SaveNGData(str);
                                    Error pError = new Error(ref this.m_NowAddress, "获取SN类型！反馈超时", "", (int)MErrorCode.载具获取产品SN类型失败);
                                    pError.AddErrSloution("Retry", (int)AlignmentMode_WorkStep.载具码获取产品SN);
                                    pError.ErrorHappen(ref pError, Error.ErrorType.錯誤);
                                }
                            }
                            else
                            {
                                LogAuto.Notify("检查UOP OK！", (int)MachineStation.主监控, LogLevel.Info);
                                m_nStep = (int)AlignmentMode_WorkStep.Start;
                            }
                        }
                        break;
                        #endregion
                }
            }
        }
        public bool Action()
        {
            productCount = 0;
            MachineDataDefine.LADOPID = 1;
            m_Status = 狀態.動作中;
            m_nStep = (int)AlignmentMode_WorkStep.Start;
            return base.DoStep(m_nStep);
        }
        public bool Action1()
        {
            productCount = 0;
            MachineDataDefine.LADOPID = 1;
            m_Status = 狀態.動作中;
            Alignment.product = new ProductPoint();
            m_nStep = (int)AlignmentMode_WorkStep.载具码获取产品SN;
            return base.DoStep(m_nStep);
        }
        public bool Action2()
        {
            productCount = 0;
            MachineDataDefine.LADOPID = 1;
            m_Status = 狀態.動作中;
            m_nStep = (int)AlignmentMode_WorkStep.NG抛料;
            return base.DoStep(m_nStep);
        }
        public override void Stop()
        {
            reworknum = 0;
            reworknum1 = 0;
            reworknum2 = 0;
            reworknum3 = 0;
            productCount = 0;
            LadNum = 0;

            ReAlmentNum = "";
            BestValve = "";

            MachineDataDefine.downLad = false;
            MachineDataDefine.StopNG = false;
            b_DownloadCheck = false;
            DataIndex = 0;
            b_DataModel = false;
            b_InAndOutModel = false;
            下料 = false;
          //  Alignment.holderSN = "";
           // Alignment.SN = "";
            流道NG抛料 = false;
            // Alignment.NG下料 = false;
            Photoretry = false;
            //m_bHomeCompleted = true;
            Resetcount = 0;
            Rework = false;
            MachineDataDefine.remoteFirstProduct = false;
            膨胀顶升气缸报警 = false;
            axisCalibration.Stop();
            HardWareControl.getMotor(EnumParam_Axis.X2).Stop();
            HardWareControl.getMotor(EnumParam_Axis.Y3).Stop();
            HardWareControl.getMotor(EnumParam_Axis.R).Stop();
            HardWareControl.getMotor(EnumParam_Axis.X1).Stop();
            base.Stop();
        }
        public override bool DoHomeStep(int iHomeStep)
        {
            m_Status = 狀態.回HOME中;
            m_nHomeStep = (int)AlignmentMode_HomeStep.Start;
            return base.DoHomeStep(0);
        }
        public string GoPassPic(Dictionary<string, string> data11)
        {
            string serial_Number_temp = data11["产品SN"]; //"HY5H5D0002K0000RNY";
            string filePath_temp = data11["FilePath"];// @"F:\Image\2024-04-25";
            string fileName_temp = data11["图片名称"]; //"HY5H5D0002K0000RNY_134308.zip";
            string terminal_Name_temp = data11["工站"];// "ITBG_E02-1FT-03A_1_STATION130";
            string equipmentName_temp = data11["设备名称"];//RH850 OR LH850

            try
            {
                byte[] datas = File.ReadAllBytes(filePath_temp + @"\" + fileName_temp);

                var obj = new
                {
                    terminal_Name = terminal_Name_temp,
                    serial_Number = serial_Number_temp,
                    fileName = fileName_temp,
                    equipmentName = equipmentName_temp,
                    bytes = datas
                };

                string jsonStr = JsonConvert.SerializeObject(obj, Newtonsoft.Json.Formatting.None);

                //http://10.171.30.102/api/File/UploadFile
                string result = ImageHttpPost(jsonStr, data11["goUrl"]);
                return result;
            }
            catch
            {
                return "";
            }
        }

        public static string ImageHttpPost(string cmd, string url, Dictionary<string, string> header = null)
        {
            try
            {
                string result = string.Empty;
                Encoding encoding = Encoding.UTF8;
                HttpWebRequest request = (HttpWebRequest)WebRequest.Create(url);
                request.Method = "POST";
                request.Accept = "text/html, application/xhtml+xml, */*";
                request.ContentType = "application/json";
                if (header != null)
                {
                    foreach (KeyValuePair<string, string> item in header)
                    {
                        request.Headers.Add(item.Key, item.Value);
                    }
                }
                if (!string.IsNullOrWhiteSpace(cmd))
                {
                    byte[] buffer = encoding.GetBytes(cmd);
                    request.ContentLength = buffer.Length;
                    request.GetRequestStream().Write(buffer, 0, buffer.Length);
                }
                HttpWebResponse response = (HttpWebResponse)request.GetResponse();
                using (StreamReader reader = new StreamReader(response.GetResponseStream(), Encoding.UTF8))
                {
                    result = reader.ReadToEnd();
                }
                response.Close();

                return result;
            }
            catch (WebException ex)
            {
                string result = string.Empty;
                HttpWebResponse resp = ex.Response as HttpWebResponse;
                if (resp != null)
                {
                    using (StreamReader reader = new StreamReader(resp.GetResponseStream(), Encoding.UTF8))
                    {
                        result = reader.ReadToEnd();
                        reader.Close();
                    }
                }
                return "Error:" + ex.Message + ":" + result;
            }
            catch (Exception ex)
            {
                return ex.Message;
            }
        }
    }
}
