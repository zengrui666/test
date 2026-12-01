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
using System.IO;
using System.Windows.Forms;
using System.Diagnostics;
using System.Reflection;
using System.Windows;
using System.Threading;
using MotionBase;
using System.Drawing;
using AutoBackup;
using static Cowain_AutoMotion.Infrastructure.SQLSugarHelper;
using System.ComponentModel;
using ToolTotal;
using Chart;
using Newtonsoft.Json;

namespace Cowain_AutoMotion.Machine
{
    /// <summary>
    /// 设备运行参数类：包含功能启用禁用 设备信息参数 流程控制变量等信息
    /// </summary>
    public class MachineDataDefine
    {
        /// <summary>
        /// 拍照NG原因
        /// </summary>
        public static string PhotoNGMSG = "";
        public static string PhotoMSG = "";
        public static string loginstr = "";//存储mes收发信息
        public static string str1 = "";
        public static string pdcastr = "";
        public static string str = "";
        public static bool 是否感应 = false;
        public static bool NGmac = false;
        /// <summary>
        /// 上传哈希值
        /// </summary>
        public static string hashMesstr = "";
        /// <summary>
        /// 连三不连五 给点胶机发不做料信号
        /// </summary>
        public static bool StopNG= false;
        /// <summary>
        /// Hive网卡Mac地址
        /// </summary>
        public static string hive_mac = "00:00:00:00:00:00";
        /// <summary>
        /// 界面显示数值
        /// </summary>
        public static string[] ShowPram = new string[20];
        /// <summary>
        ///界面是否可以显示数值
        /// </summary>
        public static bool ShowVaule = false;
        /// <summary>
        /// 自动备份功能集合 2022.02.21新增
        /// </summary>
        public static AutoBackupClass AutoBackup = new AutoBackupClass();
        /// <summary>
        /// 自动备份工具 2022.02.21新增
        /// </summary>
        public static BackupHelper backup;
        /// <summary>
        /// 功能启用禁用合集
        /// </summary>
        public static MachineState machineState = new MachineState();
        /// <summary>
        /// 设备信息参数合集
        /// </summary>
        public static MachineConfigClass MachineCfgS = new MachineConfigClass();

        public static HashKey hashKey = new HashKey();

        public static MaintenanceTracking maintenanceTracking = new MaintenanceTracking();

        public static SettingData settingData = new SettingData();

        public static AxisParam axisParam = new AxisParam();
        /// <summary>
        /// 窗口是否加载完成
        /// </summary>
        public static bool IsMainFormLoading = false;
        /// <summary>
        /// 设备流程
        /// </summary>
        public static MachineLightEumn MachineLightEumn = MachineLightEumn.程序待回原;
        /// <summary>
        /// 暂停
        /// </summary>
        public static bool PauseAuto = true;

        public static bool pause 
        {
            get 
            {
                return PauseAuto;
            }
            set 
            {
                PauseAuto = value;
                PauseTime = DateTime.Now;
            } 
        }

        /// <summary>
        /// 暂停时间
        /// </summary>
        public static DateTime PauseTime = DateTime.Now;
        /// <summary>
        /// 是否是自动运行状态
        /// </summary>
        public static bool IsAutoing = false;
        public static bool IsHomeComplete = false;
        public static bool IsCycleStop = false;

        public static bool IsFormOpen = false;
        /// <summary>
        /// 停止运行
        /// </summary>
        public static bool Button_Stop = false;
        /// <summary>
        /// 是否有报警
        /// </summary>
        public static bool IsAlarmShow = false;
        public static Dictionary<string, Image> ImagesDic = new Dictionary<string, Image>();
        /// <summary>
        /// 点位的站位
        /// </summary>
        public static List<StationParam> stationParams = DBContext<StationParam>.GetInstance().GetList();
        /// <summary>
        /// 点位的所有集合
        /// </summary>
        public static List<MachineData> machineDatas = DBContext<MachineData>.GetInstance().GetList();
        public static clsMachine pMachine;
        private static bool b_UseLAD1 = false;

        public static HardWareConfigClass HardwareCfg = new HardWareConfigClass();
        /// <summary>
        /// 机械手宕机信号
        /// </summary>
        public static bool RobotDownError = false;
        /// <summary>
        /// 机械手宕机弹一次弹窗
        /// </summary>
        public static bool RobotDownForm = true;
        public static bool Authorizeis = false;

        /// <summary>
        /// 报警信息
        /// </summary>
        public static string ErrorMessage = "";

        /// <summary>
        /// 一键屏蔽外部流道标志位{}
        /// </summary>
        public static bool DisuseOutrunner = false;

        /// <summary>
        ///外部流道DT标志位
        /// </summary>
        public static bool DisuseOutrunnerDT = false;

        /// <summary>
        /// 流程控制变量集合
        /// </summary>
        public static MachineControl MachineControlS = new MachineControl();
        /// <summary>
        /// 机器状态（1;允许;0:不允许）
        /// </summary>
        public static int isMachineState = 1;
        /// <summary>
        /// 是否允许前站点胶（1;允许;0:不允许）
        /// </summary>
        public static int isOkSCUD = 1;
        /// <summary>
        /// 当前lad模式结束下料
        /// </summary>
        public static bool downLad = false;
        public static string  msg = MachineDataDefine.msg = $" User:{MachineDataDefine.Login_Name} Function:{MachineDataDefine.Login_Function} UID:{MachineDataDefine.Login_CardID} Authorize:{MachineDataDefine.Authorize_Name} Function:{MachineDataDefine.Authorize_Function} UID:{MachineDataDefine.Authorize_CardID} ";
        #region 登录信息
        /// <summary>
        /// 登录者名称
        /// </summary>
        public static string Login_Name = "null";
        /// <summary>
        /// 登录者职能
        /// </summary>
        public static string Login_Function = "null";
        /// <summary>
        /// 登录者卡号 
        /// </summary>
        public static string Login_CardID = "null";
        /// <summary>
        /// 授权者名称
        /// </summary>
        public static string Authorize_Name = "null";
        /// <summary>
        /// 授权者职能
        /// </summary>
        public static string Authorize_Function = "null";
        /// <summary>
        /// 授权者卡号
        /// </summary>
        public static string Authorize_CardID = "null";
        #endregion
        public MachineDataDefine()
        {
            try
            {
                String strPath = System.IO.Directory.GetCurrentDirectory();
                String strNowPath = strPath.Replace("\\Cowain_AutoMotion\\bin\\x64\\Debug", "");
                String pictPath = strNowPath + "\\DataBaseData\\Picture";
                string[] picts = Directory.GetFiles(pictPath);
                ImagesDic.Clear();
                for (int i = 0; i < picts.Length; i++)
                {
                    using (FileStream rs = new FileStream(picts[i], FileMode.Open, FileAccess.Read))
                    {
                        Image start = Image.FromStream(rs);
                        string[] name1 = picts[i].Split('\\');
                        string[] names = name1[name1.Length - 1].Split('.');
                        if (ImagesDic.Keys.Contains(names[0]) != true)
                        {
                            ImagesDic.Add(names[0], start);
                        }
                    }
                }
                //StationImage = ImagesDic[MachineDataDefine.MachineCfgS.StrStationName];
                StationImage = ImagesDic[MachineDataDefine.settingData.Station];
            }
            catch
            {
            }
        }
        public static bool b_UseLAD
        {
            get
            {
                return b_UseLAD1;
            }
            set
            {
                if (b_UseLAD1 == false && value == true)
                {
                    MachineDataDefine.测试时间 = DateTime.Now.ToString("yyyyMMddHHmmss");
                }
                b_UseLAD1 = value;
            }
        }
        public static int LADModel = -1;
        public static int LADOPID = 1;
        public static string ZipFilePath;
        /// <summary>
        /// 加载参数
        /// </summary>
        public static void ReadParams()
        {
            #region 自动备份功能读取参数 2022.02.21新增
            AutoBackup.ReaderParams(Program.StrBaseDic, "AutoBackupClass", ref AutoBackup);
            if (AutoBackup == null)
            {
                AutoBackup = new AutoBackupClass();
                AutoBackup.ReadBufferDate(Program.StrBaseDic, "AutoBackupClass", ref AutoBackup);
            }
            AutoBackup.SetSaveFile(Program.StrBaseDic, "AutoBackupClass", AutoBackup);
            #endregion
            machineState.ReaderParams(Program.StrBaseDic, "MachineState", ref machineState);
            if (machineState == null)
            {
                machineState = new MachineState();
                machineState.ReadBufferDate(Program.StrBaseDic, "MachineState", ref machineState);
            }
            machineState.SetSaveFile(Program.StrBaseDic, "MachineState", machineState);
            HardwareCfg.ReaderParams(Program.StrBaseDic, "HardWareConfigClass", ref HardwareCfg);
            if (HardwareCfg == null)
            {
                HardwareCfg = new HardWareConfigClass();
                HardwareCfg.ReadBufferDate(Program.StrBaseDic, "HardWareConfigClass", ref HardwareCfg);
            }
            HardwareCfg.SetSaveFile(Program.StrBaseDic, "HardWareConfigClass", HardwareCfg);

            hashKey.ReaderParams(Program.StrBaseDic, "HashKey", ref hashKey);
            if (hashKey == null)
            {
                hashKey = new HashKey();
                hashKey.ReadBufferDate(Program.StrBaseDic, "HashKey", ref hashKey);
            }
            hashKey.SetSaveFile(Program.StrBaseDic, "HashKey", hashKey);

            maintenanceTracking.ReaderParams(Program.StrBaseDic, "MaintenanceTracking", ref maintenanceTracking);
            if (maintenanceTracking == null)
            {
                maintenanceTracking = new MaintenanceTracking();
                maintenanceTracking.ReadBufferDate(Program.StrBaseDic, "MaintenanceTracking", ref maintenanceTracking);
            }
            maintenanceTracking.SetSaveFile(Program.StrBaseDic, "MaintenanceTracking", maintenanceTracking);

            settingData.ReaderParams(Program.AccessControl, "SettingData", ref settingData);
            if (settingData == null)
            {
                settingData = new SettingData();
                settingData.ReadBufferDate(Program.AccessControl, "SettingData", ref settingData);
            }
            settingData.SetSaveFile(Program.AccessControl, "SettingData", settingData);

            if (MachineDataDefine.HardwareCfg.Remote == 1)
            {
                MachineDataDefine.machineState.b_UseRemoteQualification = true;
            }
            else
            {
                MachineDataDefine.machineState.b_UseRemoteQualification = false;
            }

            //2025/05/06新增映射轴参数文件
            try
            {
                string strPath11 = System.IO.Directory.GetCurrentDirectory();
                string strNowPath11 = strPath11.Replace("\\Cowain_AutoMotion\\bin\\x64\\Debug", "");
                string StrBaseDic = strNowPath11 + "\\DataBaseData\\CowainConfig\\ParamFile";
                string str = "CName,HiSpeed,LoSpeed,HiAccTime,HiDesTime,LoAccTime,LoDesTime";
                var buffer = Cowain_AutoMotion.Infrastructure.SQLSugarHelper.DBContext<object>.GetInstance($"{strNowPath11}\\DataBaseData\\Machine.mdb").Db.Queryable("Motors", "ID").AS("Motors").ToList();
                List<Dictionary<string, object>> data = new List<Dictionary<string, object>>();
                foreach (var item in buffer)
                {
                    data.Add(item.Where(it => str.Contains(it.Key)).ToDictionary(x => x.Key, x => x.Value));
                }
                axisParam.motorsParam = data;
                axisParam.machineSpeed = MachineDataDefine.machineState.machineSpeed;
                axisParam.SetSaveFile(Program.StrBaseDic, "AxisParam", axisParam);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

            //不保存的配置
            //machineState.b_UseRemoteQualification = false;
            machineState.b_RecheckModel = false;
            //------------

            MachineCfgS.ReaderParams(Program.StrBaseDic, "MachineConfigClass", ref MachineCfgS);
            if (MachineCfgS == null)
            {
                MachineCfgS = new MachineConfigClass();
                MachineCfgS.ReadBufferDate(Program.StrBaseDic, "MachineConfigClass", ref MachineCfgS);
            }
            //MachineCfgS.SpecClasss.Clear();
            //if (MachineCfgS.SpecClasss.Count == 0)
            //{
            //    SpecClass specClassOutX = new SpecClass("OutX", true, -999, 999, 0);
            //    MachineCfgS.SpecClasss.Add(specClassOutX);
            //    SpecClass specClassOutY = new SpecClass("OutY", true, -999, 999, 0);
            //    MachineCfgS.SpecClasss.Add(specClassOutY);
            //    SpecClass specClassOutR = new SpecClass("OutR", true, -999, 999, 0);
            //    MachineCfgS.SpecClasss.Add(specClassOutR);

            //    SpecClass specClassOffsetX = new SpecClass("OffsetX", true, -999, 999, 0);
            //    MachineCfgS.SpecClasss.Add(specClassOffsetX);
            //    SpecClass specClassOffsetY = new SpecClass("OffsetY", true, -999, 999, 0);
            //    MachineCfgS.SpecClasss.Add(specClassOffsetY);
            //    SpecClass specClassOffsetR = new SpecClass("OffsetR", true, -999, 999, 0);
            //    MachineCfgS.SpecClasss.Add(specClassOffsetR);

            //    SpecClass specClassP1 = new SpecClass("P1", true, -999, 999, 0);
            //    MachineCfgS.SpecClasss.Add(specClassP1);
            //    SpecClass specClassP2 = new SpecClass("P2", true, -999, 999, 0);
            //    MachineCfgS.SpecClasss.Add(specClassP2);
            //    SpecClass specClassP3 = new SpecClass("P3", true, -999, 999, 0);
            //    MachineCfgS.SpecClasss.Add(specClassP3);
            //    SpecClass specClassP4 = new SpecClass("P4", true, -999, 999, 0);
            //    MachineCfgS.SpecClasss.Add(specClassP4);
            //    SpecClass specClassP5 = new SpecClass("P5", true, -999, 999, 0);
            //    MachineCfgS.SpecClasss.Add(specClassP5);
            //    SpecClass specClassP6 = new SpecClass("P6", true, -999, 999, 0);
            //    MachineCfgS.SpecClasss.Add(specClassP6);
            //    SpecClass specClassP7 = new SpecClass("P7", true, -999, 999, 0);
            //    MachineCfgS.SpecClasss.Add(specClassP7);
            //    SpecClass specClassP8 = new SpecClass("P8", true, -999, 999, 0);
            //    MachineCfgS.SpecClasss.Add(specClassP8);

            //    SpecClass specClassShiftP1P5 = new SpecClass("ShiftP1P5", true, -999, 999, 0);
            //    MachineCfgS.SpecClasss.Add(specClassShiftP1P5);
            //    SpecClass specClassShiftP2P4 = new SpecClass("ShiftP2P6", true, -999, 999, 0);
            //    MachineCfgS.SpecClasss.Add(specClassShiftP2P4);
            //    SpecClass specClassShiftP3P7 = new SpecClass("ShiftP3P7", true, -999, 999, 0);
            //    MachineCfgS.SpecClasss.Add(specClassShiftP3P7);
            //    SpecClass specClassShiftP4P8 = new SpecClass("ShiftP4P8", true, -999, 999, 0);
            //    MachineCfgS.SpecClasss.Add(specClassShiftP4P8);

            //    SpecClass specClassBestVaule = new SpecClass("最优解1", true, -999, 999, 0);
            //    MachineCfgS.SpecClasss.Add(specClassBestVaule);

            //    SpecClass pictureQuantity = new SpecClass("picture_quantity", true, -999, 999, 0);
            //    MachineCfgS.SpecClasss.Add(pictureQuantity);
            //}
           // MachineDataDefine.MachineCfgS.RelMovePoints.Clear();
            if (MachineCfgS.RelMovePoints.Count == 0)
            {
                for (int i = 0; i < 14; i++)
                {
                    MachineCfgS.RelMovePoints.Add(new Cowain_AutoMotion.Machine.RelMovePoint(0, 0, 0));
                }
            }
            if (MachineCfgS.QiuMovePoints.Count == 0)
            {
                for (int i = 0; i < 3; i++)
                {
                    MachineCfgS.QiuMovePoints.Add(new Cowain_AutoMotion.Machine.RelMovePoint(0, 0, 0));
                }
            }
            MachineCfgS.SetSaveFile(Program.StrBaseDic, "MachineConfigClass", MachineCfgS);

        }

        /// <summary>
        /// 统计产品进入的时间与上一片下料的时间，差值大于8，则重新开始CT统计
        /// </summary>
        public static DateTime[] firstInProductTimes = new DateTime[] { DateTime.Now, DateTime.Now };
        /// <summary>
        /// 相机复检结果
        /// </summary>
        public static string StrRecheckResult = "OK";

        /// <summary>
        /// 0未进行人工复判，1人工复判OK,2人工复判NG
        /// </summary>
        public static string StrManulStatus = "0";

        /// <summary>
        /// 从下料开始统计单产品CT
        /// </summary>
        public static string StrProductCT = "0";
        /// <summary>
        /// 点击启动按钮时置为true，重新开始统计CT
        /// </summary>
        public static bool[] IsFirstInProduct = new bool[] { true, true };
        /// <summary>
        /// 记录程序主流程运行步骤
        /// </summary>
        public static int[] StrDisStAutoStep = new int[2] { -1, -1 };
        /// <summary>
        /// 记录擦胶流程运行步骤
        /// </summary>
        public static int[] StrOutGlueStep = new int[2] { -1, -1 };
        /// <summary>
        /// 三色灯相关变量1
        /// </summary>
        public static bool IsReset = false;
        /// <summary>
        /// 三色灯相关变量1
        /// </summary>
        public static bool IsUnLoading = false;
        /// <summary>
        /// 当前工站的图片
        /// </summary>
        public static Image StationImage;
        public static bool isLeft = false;
        public static bool isRight = false;
        /// <summary>
        /// 设备使用者等级
        /// </summary>
        public static Sys_Define.enPasswordType m_LoginUser;
        /// <summary>
        /// 设备使用者名称
        /// </summary>
        public static string m_LoginUserName = string.Empty;
        /// <summary>
        /// 登录用户卡号
        /// </summary>
        public static string m_LoginCardID = string.Empty;
        /// <summary>
        /// 用户卡号
        /// </summary>
        public static string m_CardID = string.Empty;
        /// <summary>
        /// 旧SN
        /// </summary>
        public static string m_OldSN = string.Empty;
        /// <summary>
        /// 新SN
        /// </summary>
        public static string m_NewSN = string.Empty;
        public static bool m_bUiTimerEnable = false;

        //-------------------------------------
        /// <summary>
        /// 语言类型
        /// </summary>
        public static int LanguageStyle = Convert.ToInt16(GetLanguage.LanguageNumber);
        /// <summary>
        /// 窗体是否已经切换过
        /// </summary>
        public static bool[] FormVisibled;
        private static object locker = new object();
        private static bool isFormChanging = false;
        /// <summary>
        /// 记录第一次作料
        /// </summary>
        public static bool FirstProduct = true;

        /// <summary>
        /// 远程记录第一次作料
        /// </summary>
        public static bool remoteFirstProduct = false;

        public static string 测试时间 = DateTime.Now.ToString("yyyyMMddHHmmss");

        /// <summary>
        /// SettingFOrm界面控件
        /// </summary>
        public static List<Control> controlSettingForm = new List<Control>();
        /// <summary>
        /// 是否正在切换界面
        /// </summary>
        public static bool IsFormChanging
        {
            get
            {
                lock (locker)
                {
                    return isFormChanging;
                }
            }
            set
            {
                lock (locker)
                {
                    isFormChanging = value;
                }
            }
        }
    }
    /// <summary>
    /// 设备信息集合
    /// </summary>
    public class MachineConfigClass : JsonHelper
    {
        [Category("1 设备相关参数"), DisplayName("工站名称"), Description("工站名称")]
        public string StrStationName { get; set; } = "H850";

        [Category("1 设备相关参数"), DisplayName("图片保存天数"), Description("图片保存天数")]
        public int IntFileSaveDays { get; set; } = 10;

        [Category("1 设备相关参数"), DisplayName("设备数量"), Description("设备数量")]
        public string QPL { get; set; } = "Line 1";
        //[Category("1 设备相关参数"), DisplayName("设备数量"), Description("设备数量")]
        //public int QPL { get; set; } = 1;
        //[Category("1 设备相关参数"), DisplayName("工站类型"), Description("工站类型")]
        //public string StationStyle { get; set; } = "E_SKU";

        [Category("2 设备调整超时时间"), DisplayName("超时时间"), Description("超时时间")]
        public double outTime { get; set; } = 100;

        [Category("3 调整轴最大调整范围"), DisplayName("X轴调整最大值"), Description("X轴调整最大值")]
        public double moveXMax { get; set; } = 1;
        [Category("3 调整轴最大调整范围"), DisplayName("Y轴调整最大值"), Description("Y轴调整最大值")]
        public double moveYMax { get; set; } = 1;
        [Category("3 调整轴最大调整范围"), DisplayName("R轴调整最大值"), Description("R轴调整最大值")]
        public double moveRMax { get; set; } = 8;

        [Category("4 设备Spec参数"), DisplayName("每个点的spec"), Description("每个点的spec")]
        public List<SpecClass> SpecClasss { get; set; } = new List<SpecClass>();
        [Category("5 设备轴标定参数"), DisplayName("相对运动点位"), Description("相对运动点位")]
        public List<RelMovePoint> RelMovePoints { get; set; } = new List<RelMovePoint>();

        [Category("6 设备球标定参数"), DisplayName("相对运动点位"), Description("相对运动点位")]
        public List<RelMovePoint> QiuMovePoints { get; set; } = new List<RelMovePoint>();

        [Category("7 视觉测试指令"), DisplayName("测试指令集合"), Description("测试指令集合")]
        public List<CCDCMD> CMDLists { get; set; } = new List<CCDCMD>();

        [Category("膨胀气缸动作次数"), DisplayName("膨胀气缸动作次数"), Description("膨胀气缸动作次数")]
        public int CylinderCount { get; set; } = 0;
        [Category("当前膨胀气缸动作次数"), DisplayName("当前膨胀气缸动作次数"), Description("当前膨胀气缸动作次数")]
        public int CurrentCylinderCount { get; set; } = 0;
        [Category("MySQL数据库"), DisplayName("MySQL数据库IP"), Description("MySQL数据库IP")]
        public string MySQLIP { get; set; } = "127.0.0.1";
        [Category("MySQL数据库"), DisplayName("MySQL数据库用户"), Description("MySQL数据库用户")]
        public string MySQLUserID { get; set; } = "root";
        [Category("MySQL数据库"), DisplayName("MySQL数据库密码"), Description("MySQL数据库密码")]
        public string MySQLPassword { get; set; } = "123456";
        [Category("MySQL数据库"), DisplayName("MySQL数据库名称"), Description("MySQL数据库名称")]
        public string MySQLDatabase { get; set; } = "cowain";
    }
    /// <summary>
    /// 设备启禁用集合
    /// </summary>
    public class MachineState : JsonHelper
    {
        /// <summary>
        /// 使用CCD
        /// </summary>
        public bool b_UseCCD = false;
        /// <summary>
        /// 使用MES
        /// </summary>
        public bool b_UseMes = false;
        /// <summary>
        /// 使用扫码枪
        /// </summary>
        public bool b_UseScaner = false;
        /// <summary>
        /// 启用空跑模式
        /// </summary>
        public bool b_UseNullRun = false;
        /// <summary>
        ///启用调机模式
        /// </summary>
        public bool b_UseTestRun = false;
        /// <summary>
        ///弹窗显示
        /// </summary>
        public bool Isdia_ShowModelShow = false;
        /// <summary>
        /// 报警次数，用于卡控报警上传至HIVE
        /// </summary>
        public int UpLoadError = 0;
        /// <summary>
        /// 报警代号
        /// </summary>
        public string ErrorCode = "";
        /// <summary>
        /// 使用Hive
        /// </summary>
        public bool b_UseHive = false;
        /// <summary>
        ///  使用PDCA上传
        /// </summary>
        public bool b_UsePDCA = false;
        /// <summary>
        ///  使用IO触发相机
        /// </summary>
        public bool b_UseIO = false;
        /// <summary>
        /// 报警不停机  启用：true  禁用： false
        /// </summary>
        public bool ErrorNOStop = false;
        /// <summary>
        ///使用门开关检查功能
        /// </summary>
        public bool b_UseDoorCheck = false;
        ///// <summary>
        ///// 是否使用MES获取登录
        ///// </summary>
        //public bool b_UseMesLogin = false;
        /// <summary>
        /// 设备的运行速度
        /// </summary>
        public int machineSpeed = 30;
        /// <summary>
        /// 是否启用远程模式
        /// </summary>
        public bool b_UseRemoteQualification = false;
        /// <summary>
        /// 启用相机复检模式
        /// </summary>
        public bool b_RecheckModel = false;
        /// <summary>
        /// 进给模式
        /// </summary>
        public bool b_ForwardModel = false;
        /// <summary>
        /// 启用外部流道
        /// </summary>
        public bool b_UseRobot = false;
        /// <summary>
        /// 启用串机
        /// </summary>
        public bool b_UseOtherMachie = false;
        /// <summary>
        /// 启用蜂鸣器
        /// </summary>
        public bool b_Usehummer = false;
        /// <summary>
        /// 启用LMI
        /// </summary>
        public bool b_UseLMI = false;
        /// <summary>
        /// 启用凌云光
        /// </summary>
        public bool b_UseLYG = false;
        /// <summary>
        /// 启用1号机
        /// </summary>
        public bool b_UseStation1 = false;
        /// <summary>
        /// 启用2号机
        /// </summary>
        public bool b_UseStation2 = false;
        /// <summary>
        /// 单机模式
        /// </summary>
        public bool b_SignalMode = false;
        /// <summary>
        /// 记录CCDio触发
        /// </summary>
        public bool b_UseRecordCCDio = false;
        /// <summary>
        /// 启用连三不连五
        /// </summary>
        public bool UseUpLoadMesErr = false;
        /// <summary>
        /// 连续失败次数
        /// </summary>
        public int ContinuousNum = 3;
        /// <summary>
        /// 一定时间内不连续失败次数
        /// </summary>
        public int NGNumInTime = 5;
        /// <summary>
        /// 时间范围（分钟）
        /// </summary>
        public int NGNumTime = 60;

        /// <summary>
        /// 是否启用缓存服务器
        /// </summary>
        public bool Usecache = false;
        /// <summary>
        /// 客户端端口号
        /// </summary>
        public int ServerPort = 9000;
        /// <summary>
        /// 超过几秒删除
        /// </summary>
        public int DeleteTime = 0;
        /// <summary>
        /// 允许缓存未进站个数
        /// </summary>
        public int NoEnter = 0;

        /// <summary>
        /// 可点胶个数
        /// </summary>
        public int wait = 0;
        /// <summary>
        /// 816到850的Wip数量1，到达这个数量时其它机台停止状态，本机上传停机状态
        /// </summary>
        public double Wip816_1 = 999;
        /// <summary>
        /// 816到850的Wip数量2，到达这个数量本机上传1状态
        /// </summary>
        public double Wip816_2 = 999;
        /// <summary>
        /// X2补偿值倍数
        /// </summary>
        public double Compensation_X  = 0;
        /// <summary>
        /// Y3补偿值倍数
        /// </summary>
        public double Compensation_Y = 0;
        /// <summary>
        /// R补偿值倍数
        /// </summary>
        public double Compensation_R = 0;

        public int Product820;
        /// <summary>
        /// 是否刷新timer
        /// </summary>
        public bool isRush = true;
        /// <summary>
        /// 点击哈希值编辑按钮
        /// </summary>
        public bool EditHash = false;
        /// <summary>
        /// PLC客户端端口号
        /// </summary>
        public int PLCServerPort = 9000;
        /// <summary>
        /// 是否启用PLC客户端
        /// </summary>
        public bool isConnectPLC = false;
        /// <summary>
        /// 是否上传照片  禁用：true  启用：false
        /// </summary>
        public bool b_UseSendPic = false;
        /// <summary>
        /// 启用XY补偿值
        /// </summary>
        public bool b_UseOffsetXY = false;
        /// <summary>
        /// 相机X偏移补偿值
        /// </summary>
        public double Offset_X = 0;
        /// <summary>
        /// 相机Y偏移补偿值
        /// </summary>
        public double Offset_Y = 0;
        /// <summary>
        /// 启用应力释放功能
        /// </summary>
        public bool b_UseUploadOffsetXY = false;
        /// <summary>
        /// 应力释放X
        /// </summary>
        public double UploadOffset_X = 0;
        /// <summary>
        /// 应力释放Y
        /// </summary>
        public double UploadOffset_Y = 0;
        /// <summary>
        /// 启用调整后静置拍照
        /// </summary>
        public bool b_UseTakePhoto1 = false;
        /// <summary>
        /// 启用不调整静置拍照
        /// </summary>
        public bool b_UseTakePhoto2 = false;
        /// <summary>
        /// 静置总时间
        /// </summary>
        public int timeTotal = 0;
        /// <summary>
        /// 静置间隔时间
        /// </summary>
        public int perTime = 0;
        /// <summary>
        /// 界面显示CT优化
        /// </summary>
        public double CT = 0;
        /// <summary>
        /// 手动获取载具码
        /// </summary>
        public string textUC = "";
        //串机相关参数
        /// <summary>
        /// 串机服务器端口号
        /// </summary>
        public int linkMachineServerPort = 8888;
    }
    public class HashKey : JsonHelper
    {
        public bool hashKeyAlarm = true;
        /// <summary>
        /// 软件哈希值
        /// </summary>
        public string MS_SHA1 = "";
        /// <summary>
        /// 软件exe路径
        /// </summary>
        public string MS_SHA1_Path = "";
        /// <summary>
        /// 视觉哈希值
        /// </summary>
        public string VS_SHA1 = "";
        /// <summary>
        /// 视觉exe路径
        /// </summary>
        public string VS_SHA1_Path = "";

        /// <summary>
        /// 镭射哈希值
        /// </summary>
        public string LS_SHA1 = "";
        /// <summary>
        /// 镭射exe路径
        /// </summary>
        public string LS_SHA1_Path = "";

        /// <summary>
        /// 机械手哈希值
        /// </summary>
        public string RS_SHA1 = "";
        /// <summary>
        /// 机械手exe路径
        /// </summary>
        public string RS_SHA1_Path = "";
        /// <summary>
        /// IDE哈希值
        /// </summary>
        public string IS_SHA1 = "";
        /// <summary>
        /// IDEexe路径
        /// </summary>
        public string IS_SHA1_Path = "";
        /// <summary>
        /// PLC哈希值
        /// </summary>
        public string PLC_SHA1 = "";
        /// <summary>
        /// PLCexe路径
        /// </summary>
        public string PLC_SHA1_Path = "";

        /// <summary>
        /// 胶路文件哈希值
        /// </summary>
        public string[] CDSHA1 = new string[40];
        /// <summary>
        /// 胶路文件exe路径
        /// </summary>
        public string[] CDSHA1_Path = new string[40];

        /// <summary>
        /// 视觉定位哈希值
        /// </summary>
        public string[] VLSHA1 = new string[20];
        /// <summary>
        /// 视觉定位exe路径
        /// </summary>
        public string[] VLSHA1_Path = new string[20];

        /// <summary>
        /// 视觉复检哈希值
        /// </summary>
        public string[] VRSHA1 = new string[20];
        /// <summary>
        /// 视觉复检exe路径
        /// </summary>
        public string[] VRSHA1_Path = new string[20];

    }
    public class MaintenanceTracking : JsonHelper
    {
        /// <summary>
        /// 设备点检数据
        /// </summary>
        public List<MaintenanceData> MaintenanceTrackingList = new List<MaintenanceData>();

    }
    public class MaintenanceData
    {
        public string Projec;
        public string LineType;
        public string HeadID;
        public string MaintItem;
        public double MaintPeriod;
        public int AlarmTriggeringThreshold;
        public DateTime LatestMaintenanceRecord;
    }
    /// <summary>
    /// 轴参数设置
    /// </summary>
    public class AxisParam:JsonHelper
    {
        public List<Dictionary<string, object>> motorsParam = new List<Dictionary<string, object>>();
        public int machineSpeed;
    }
    /// <summary>
    /// Setting配置信息
    /// </summary>
    public class SettingData : JsonHelper
    {
        /// <summary>
        /// 是否启用MES管控
        /// </summary>
        public bool AccessControlWithMES;
        /// <summary>
        ///  项目号
        /// </summary>
        public string ProjectCode;
        /// <summary>
        /// ⾃动注销登录⽤户的时间设置(分钟)
        /// </summary>
        public int AutomaticallySignOut;
        /// <summary>
        /// 项⽬所在地
        /// </summary>
        public string Site;
        /// <summary>
        ///产品类型
        /// </summary>
        public string ProdType;
        /// <summary>
        ///线体编号
        /// </summary>
        public string Line;
        /// <summary>
        /// 制程站ID
        /// </summary>
        public string Station;
        /// <summary>
        /// 机器QPL编号
        /// </summary>
        public string Machine;
        /// <summary>
        /// 语⾔
        /// </summary>
        public string Language;
        /// <summary>
        /// 选择集合
        /// </summary>
        public GeneralConfig GeneralConfig=new GeneralConfig();

    }
    public class GeneralConfig
    {
        /// <summary>
        /// 项⽬所在地
        /// </summary>
        public string[] Site;
        /// <summary>
        ///产品类型
        /// </summary>
        public string[] ProdType;
        /// <summary>
        ///线体编号
        /// </summary>
        public string[] Line;
        /// <summary>
        /// 制程站ID
        /// </summary>
        public string[] Station;
        /// <summary>
        /// 机器QPL编号
        /// </summary>
        public string[] Machine;
        /// <summary>
        /// 语⾔
        /// </summary>
        public string[] Language;

    }
    /// <summary>
    /// 获取CCD点位
    /// </summary>
    public class CCDPoint
    {
        public double X;
        public double Y;
        public double R;
        public CCDPoint(double x1, double y1, double r1)
        {
            X = x1;
            Y = y1;
            R = r1;
        }
    }
    public enum MachineStation
    {
        主监控,
        归零,
        发送机台状态
    }


    public enum MachineFactory
    {
        Goertek,
        ICTKS
    }
    public enum MachineLightEumn
    {
        程序待回原,
        程序回原中,
        程序回原成功待启动,
        程序启动中,
        程序暂停中,
        程序停止中
    }
    public enum MachineStatusEumn
    {
        待料中,
        手动点胶中,
        自动做料中,
        自动排胶中,
    }
    public enum RunnerStatusEumn
    {
        等待进料,
        有料等待作料,
        有料作料完成,
    }
    public enum CalibrationStatus
    {
        标定开始,
        标定中,
        标定结束,
    }
    public enum MesStatus
    {
        UpLoadMesOK,
        UpLoadMesNG,
        CheckSN,
        Init
    }
    public enum AxisType
    {
        汇川,
        台达,
        original
    }
    /// <summary>
    /// 物料类型
    /// </summary>
    public enum MaterialType
    {
        Normal,
        E_SKU,
        M_SKU,
        Common
    }
    /// <summary>
    /// 自动备份功能集合 2022.02.21新增
    /// </summary>
    public class AutoBackupClass : JsonHelper
    {
        /// <summary>
        /// 启用自动备份
        /// </summary>
        public bool IsBackup = true;
        /// <summary>
        /// 源文件路径
        /// </summary>
        public string RootPath = "D:/";
        /// <summary>
        /// 源文件夹名
        /// </summary>
        public string DirName = "Cowain_AutoMotion";
        /// <summary>
        /// 备份文件保存路径
        /// </summary>
        public string BackupPath = "F:/备份/";
        /// <summary>
        /// 备份间隔(H)
        /// </summary>
        public int BackupTime = 24;
        /// <summary>
        /// 保留时间(H)
        /// </summary>
        public int RemoveTime = 168;
    }
    public class RelMovePoint
    {
        public double X { get; set; } = 0;
        public double Y { get; set; } = 0;
        public double R { get; set; } = 0;
        public RelMovePoint(double X1, double Y1, double R1)
        {
            X = X1;
            Y = Y1;
            R = R1;
        }
    }
    public class SpecClass
    {
        public string name { get; set; } = "";
        public bool b_Use { get; set; } = true;
        public double LSpec { get; set; } = -999.000;
        public double USpec { get; set; } = 999.000;
        public double SValue { get; set; } = 0;
        public SpecClass(string name1, bool b_Use1, double LSpec1, double USpec1, double SValue1)
        {
            name = name1;
            b_Use = b_Use1;
            LSpec = LSpec1;
            USpec = USpec1;
            SValue = SValue1;
        }
    }
    /// <summary>
    /// 流程控制变量集合
    /// </summary>
    public class MachineControl
    {
        /// <summary>
        /// 设备UI按钮停止
        /// </summary>
        public bool Button_Stop = false;

        /// <summary>
        /// 设备IO按钮停止
        /// </summary>
        public bool Button_Stop_IO = false;
        /// <summary>
        /// 设备是否自动
        /// </summary>
        public bool IsAutoing = false;

        /// <summary>
        /// 设备是否已经回原点
        /// </summary>
        public bool IsHomeComplete = false;

        /// <summary>
        /// 设备循环停止
        /// </summary>
        public bool IsCycleStop = false;
        /// <summary>
        /// 主窗口加载完成信号
        /// </summary>
        public bool IsMainFormLoading = false;
        /// <summary>
        /// 控制面板灯的状态
        /// </summary>
        public MachineLightEumn MachineLightEumn = MachineLightEumn.程序待回原;
        /// <summary>
        /// 报警时的单例变量
        /// </summary>
        public bool IsAlarmShow = false;
        /// <summary>
        /// 判断窗口是否被打开
        /// </summary>
        public bool IsFormOpen = false;

        #region   连三不连五

        /// <summary>
        /// 连续3片NG
        /// </summary>
        public List<DateTime> continueNG_three = new List<DateTime>();
        /// <summary>
        /// 不连续的5片NG
        /// </summary>
        public List<DateTime> continueNG_five = new List<DateTime>();
        /// <summary>
        /// gross结果
        /// </summary>
        public bool gross_COF_result = true;
        #endregion
        /// <summary>
        /// 膨胀环导致数据NG
        /// </summary>
        public List<DateTime> PZH_dataNG = new List<DateTime>();
        /// <summary>
        /// 膨胀环导致数据NG结果
        /// </summary>
        public bool PZH_dataNGresult = false;
        /// <summary>
        /// 膨胀环导致调整次数NG
        /// </summary>
        public List<DateTime> PZH_countNG = new List<DateTime>();
    }
    public class CCDCMD
    {
        [Category("1 指令名称"), DisplayName("指令名称"), Description("指令名称")]
        public string name { get; set; } = "";

        [Category("2 指令字符串"), DisplayName("指令字符串"), Description("指令字符串")]
        public string CMD { get; set; } = "";
    }
    public class HardWareConfigClass : JsonHelper
    {
        /// <summary>
        /// 开启远程登录模式
        /// </summary>
        public int Remote = 0;

        public AxisType AxisTypeEnum = AxisType.original;

        public MaterialType MaterialTypeEnum = MaterialType.Normal;
    }
}
