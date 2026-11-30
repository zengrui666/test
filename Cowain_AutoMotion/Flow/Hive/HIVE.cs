using Chart;
using Cowain_AutoMotion;
using Cowain_AutoMotion.Flow;
using Cowain_AutoMotion.Flow._3MESAndPDCA;
using Cowain_AutoMotion.Flow.Hive;
using Cowain_AutoMotion.Flow.MESAndHIVE.Control;
using Cowain_Form.FormView;
using Cowain_Machine.Flow;
using DevExpress.Utils.VisualEffects;
using lixun_upload_HIVE;
using Newtonsoft.Json;
using Post;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.NetworkInformation;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Xml;
using ToolTotal;
using static Chart.ChartTime;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace Cowain_Machine.Flow
{
    public class HIVE
    {
        private static object obj = new object();
        public HIVE()
        {

        }
        private static HIVE instance = null;
        public static string lastMessage = ""; //上一次的报警信息
        public static string lastCode = "";  //上一次的报警定义
        public static string lastErrorDetail = "";  //上一次的报警定义
        public static DateTime lastOccurrence_Time;  //上一次的报警时间
        public static HIVE HIVEInstance
        {
            get
            {
                if (instance == null)
                {
                    lock (obj)
                    {
                        if (instance == null)
                        {
                            instance = new HIVE();
                        }
                    }
                }
                return instance;
            }
        }
        /// <summary>
        /// 记录进料时间  用于HIVE
        /// </summary>
        public string[] HIVEStarttime = new string[2];//记录进料时间  用于HIVE
        /// <summary>
        /// 记录出料料时间  用于HIVE
        /// </summary>
        public string[] HIVEStoptime = new string[2];//记录出料料时间  用于HIVE

        /// <summary>
        /// 记录进料时间  用于计算HIVE CT
        /// </summary>
        public DateTime[] hivestarttime = new DateTime[2];

        /// <summary>
        /// 记录出料料时间  用于计算HIVE CT
        /// </summary>
        public DateTime[] hivestoptime = new DateTime[2];
        /// <summary>
        /// 记录上次出料时间
        /// </summary>
        public DateTime[] lastStoptime = new DateTime[2];

        /// <summary>
        /// 记录出料料时间  用于计算HIVE CT
        /// </summary>
        public double[] CT = { 15, 16 };
        /// <summary>
        /// 是否正在发送Chronos
        /// </summary>
        public bool HiveSendChronos_IsRunning = false;
        /// <summary>
        /// 用于计算HIVE 产品间隔CT
        /// </summary>
        public double CT_VAL = 10;
        /// <summary>
        /// 胶路是否读取成功
        /// </summary>
        public bool getGlueSpeed_IsOK = false;
        /// <summary>
        /// 允许读角度的行数
        /// </summary>
        public bool CanReadGluePathCount = false;
        /// <summary>
        /// 用于hive---条码枪扫的SN或者是MES获取到的SN，在下次流道进料后会被覆盖
        /// </summary>
        public string[] StrSNS = new string[2] { "", "" };

        /// <summary>
        /// 用于hive---条码枪扫的UC，在下次流道进料后会被覆盖
        /// </summary>
        public string[] StrUCS = new string[2] { "", "" };

        /// <summary>
        /// 记录上一片料流出时间  用于计算HIVE 产品间隔CT
        /// </summary>
        public DateTime last_one_time = new DateTime();
        /// <summary>
        /// 记录HIVE反馈状态
        /// </summary>
        private bool hive_reveice_status = true;
        public bool HIVE_Reveice_Status
        {
            get { return hive_reveice_status; }
            set
            {
                hive_reveice_status = value;
                if (!hive_reveice_status)
                {
                    SaveErrorHIVE("HIVE Receive Data Fail!");
                }
            }
        }
        public bool HIVE_Error = false;
        /// <summary>
        /// 不上传HIVE的ErrorMessage集合
        /// </summary>
        public List<string> NotUploadErrorMessageList = new List<string>()
        {
            "",
            "NULL",
            //"Drop Material",
            //"Left Carry in Error" , 
            //"Right Carry in Error" , 
            //"Left Carry out Error" , 
            //"Right Carry out Error" , 
            //"CCD1 Data Exception" , 
            //"CCD2 Data Exception" , 
            //"Glue1 Check Error" , 
            //"Glue2 Check Error" ,
            //"Left BarCode Reader1 is Error",
            //"LeftBarCode Reader2 is Error",
            //"Right BarCode Reader1 is Error",
            //"Right BarCode Reader2 is Error",
            //"FileExis NOT Found",
        };
        HttpWebRequest Web = null;
        HttpWebResponse Res = null;

        HttpWebRequest Web1 = null;
        HttpWebResponse Res1 = null;
        //IniFile myIniFile;
        // int DisType = 0;
        public string SendStr_mes = "";
        //string path;
        private object locker = new object();
        private object locker1 = new object();
        /// <summary>
        /// 上一次HIVE发送状态
        /// </summary>
        public static int PreviousState = 1;
        /// <summary>
        /// 上传图片到HIVE
        /// </summary>
        /// <param name="sn">产品sn码</param>
        /// <param name="input_time"></param>
        /// <param name="output_time"></param>
        /// <param name="output_ct"></param>
        /// <param name="filePaths">图片文件路径list<></param>
        /// <returns></returns>
        public string HiveSendMACHINEDATA(string sn, string uc, int no, string hiveValue, string hiveLimit, Dictionary<string, string> dataDir, bool isremote)
        {
            string res = "";
            try
            {
                HiveLogType hiveType = HiveLogType.MachineData;
                string[] temp = MESDataDefine.MESLXData.SW_Version.Replace(".", "").Split('_');
                double ver_dig = Convert.ToDouble(temp[1] + "." + temp[2]);
                dataDir.Add("verdig值", ver_dig.ToString());
                if (MachineDataDefine.b_UseLAD)
                {
                    dataDir.Add("LAD类型", MachineDataDefine.LADModel.ToString());
                    dataDir.Add("操作员序列号", MachineDataDefine.LADOPID.ToString());
                    // dataDir.Add("测试时间", DateTime.Now.ToString("yyyyMMddHHmmss"));
                    dataDir.Add("测试时间", MachineDataDefine.测试时间);
                    hiveType = HiveLogType.MachineData_LAD;
                }
                if (string.IsNullOrWhiteSpace(sn))
                {
                    sn = "TEST" + DateTime.Now.ToString("HHmmss");
                }
                sn = sn.PadLeft(10, '0');
                dataDir["产品SN"] = sn;
                double outct = 0;
                if (dataDir.Keys.Contains("产品CT") != true)
                {
                    dataDir.Add("产品CT", "0");
                }
                //if (lastStoptime[no] != null && lastStoptime[no] != DateTime.Parse("0001-1-1"))
                //{
                //    outct = (hivestoptime[no] - lastStoptime[no]).TotalSeconds;
                //    dataDir["产品CT"] = outct.ToString();
                //}

                if (MachineDataDefine.FirstProduct)
                {
                    outct = 0;
                    dataDir["产品CT"] = outct.ToString();
                    if (MachineDataDefine.remoteFirstProduct)
                    {
                        MachineDataDefine.remoteFirstProduct = false;
                        MachineDataDefine.FirstProduct = false;
                    }

                }
                if (outct >= 3600)
                {
                    outct = 3600;
                    dataDir["产品CT"] = outct.ToString();
                }
                string value = formatData(hiveType, dataDir, isremote);
                string fullFileName = dataDir["压缩包全路径"];
                var filePaths = new List<string>() { fullFileName };
                if (!File.Exists(fullFileName))
                {
                    fullFileName = "";
                    filePaths = new List<string>() { };
                }

                // SaveDateHIVE("发送数据MACHINEDATA：" + value, HiveLogType.MachineData);

                //if (MachineDataDefine.machineState.b_UseRemoteQualification)
                if (isremote)
                {
                    Remote.RemoteInstance.SaveDateRemote(value, Remote.RemoteLogType.MachineData);
                    return "";//远程模式下，只保存数据到本地
                }
                else
                {
                    SaveDateHIVE("发送数据MACHINEDATA：" + value, HiveLogType.MachineData);
                }
                // SaveDateHIVE("发送数据MACHINEDATA：" + value, HiveLogType.MachineData);
                var uploadTool = new UploadToHive("http://10.0.0.2:5008/v5/capture/machinedata");
                lixun_upload_HIVE.Models.HiveResponse uploadRes = null;
                res = string.Empty;

                uploadRes = uploadTool.MultipartFormDataContentTest(value, filePaths);
                res = JsonConvert.SerializeObject(uploadRes);
            }
            catch (Exception err)
            {
                SaveDateHIVE(err.Message, HiveLogType.Other);
                res = err.Message;
            }

            SaveDateHIVE("接收数据MACHINEDATA：" + res, HiveLogType.MachineData);
            return res;
        }

        /// <summary>
        ///  HIVE系统发送errorcode
        /// </summary>
        /// <param name="errorcode">报警码</param>
        /// <param name="messgae">报警信息</param>
        /// <param name="occurrence_time">报警开始时间</param>
        /// <param name="resolved_time">报警结束时间</param>
        /// <param name="isauto">true表示自动运行时调用此函数</param>
        /// <returns></returns>
        public string HiveSendERRORDATA(string errorcode, string errtype, string messgae, DateTime occurrence_time, DateTime resolved_time, long Start_time, long Stop_time, bool isremote, string badge = "")
        {
            try
            {
                lock (locker1)
                {
                    Thread.Sleep(100);
                    //保存上一次的错误信息
                    //lastMessage = errtype;
                    //lastCode = errorcode;
                    //lastOccurrence_Time = occurrence_time;
                    //lastErrorDetail = messgae;
                    if (!isremote)
                    {
                        MESSendMACHINESTATE(5, errorcode, messgae, errtype, resolved_time, occurrence_time, badge);
                    }

                    SendStr_mes = "";
                    Dictionary<string, string> dataDir = new Dictionary<string, string>();
                    dataDir.Add("错误类型", errtype);
                    dataDir.Add("错误代码", errorcode);
                    dataDir.Add("错误开始时间", occurrence_time.ToString(TimeTool.GetHIVETimeFormat()));
                    dataDir.Add("解决时间", resolved_time.ToString(TimeTool.GetHIVETimeFormat()));
                    dataDir.Add("错误内容", messgae);
                    dataDir.Add("类型", "Error");
                    string value = formatData(HiveLogType.MachineError, dataDir, isremote);
                    // if (MachineDataDefine.machineState.b_UseRemoteQualification)
                    if (isremote)
                    {
                        Remote.RemoteInstance.SaveDateRemote(value, Remote.RemoteLogType.MachineError);
                        return "";//远程模式下，只保存数据到本地
                    }
                    string url = "http://10.0.0.2:5008/v5/capture/errordata";
                    Web = (HttpWebRequest)WebRequest.Create(url);
                    Web.Method = "POST";
                    Web.ContentType = "multipart/form-data";
                    Web.Timeout = 200;
                    string dat = value;
                    SaveDateHIVE("发送数据ERRORDATA：" + dat, HiveLogType.MachineError);
                    SendStr_mes = dat;
                    string str = "";
                    for (int i = 0; i < 3; i++)
                    {
                        try
                        {
                            byte[] data = Encoding.UTF8.GetBytes(dat);
                            Web.ContentLength = data.Length;
                            using (var stream = Web.GetRequestStream())
                            {
                                stream.Write(data, 0, data.Length);
                            }

                            Res = (HttpWebResponse)Web.GetResponse();
                            using (StreamReader sr = new StreamReader(Res.GetResponseStream(), Encoding.UTF8))
                            {
                                str = sr.ReadToEnd();
                            }
                        }
                        catch (Exception ex)
                        {
                            if (i == 0 || i == 2)
                            {
                                SaveDateHIVE("接受HIVE数据反馈失败：" + ex.ToString(), HiveLogType.Other);
                            }
                            continue;
                        }
                        if (str != "")
                        {
                            SaveDateHIVE("接收数据ERRORDATA：" + str, HiveLogType.MachineError);
                            HIVE_Reveice_Status = true;
                            return str;
                        }
                    }
                    HIVE_Reveice_Status = false;
                    return "";
                }
            }
            catch (Exception ex)
            {
                SaveDateHIVE(ex.Message, HiveLogType.Other);
                HIVE_Reveice_Status = false;
                return "";
            }
        }

        public void HiveSend(string errorcode, string errtype, string messgae, DateTime starttime, DateTime stoptime, long Starterror_time, long Stoperror_time, string badge = "")
        {

        }
        //wsd
        /// <summary>
        /// PlanDownTime的情况下HIVE发送errorcode
        /// </summary>
        /// <param name="errorcode">报警码</param>
        /// <param name="messgae">报警信息</param>
        /// <param name="occurrence_time">报警开始时间</param>
        /// <param name="resolved_time">报警结束时间</param>
        /// <param name="isauto">true表示自动运行时调用此函数</param>
        /// <returns></returns>
        public string HiveSendERRORDATA(string errorcode, string errtype, string messgae, DateTime occurrence_time, DateTime resolved_time, bool ISREMOTE, string badge = "")
        {
            try
            {
                lock (locker1)
                {
                    //保存上一次的错误信息
                    //lastMessage = errtype;
                    //lastCode = errorcode;
                    //lastOccurrence_Time = occurrence_time;
                    //lastErrorDetail = messgae;
                    if (!ISREMOTE)
                    {
                        MESSendMACHINESTATE(4, errorcode, messgae, errtype, resolved_time, occurrence_time, badge);
                    }


                    SendStr_mes = "";
                    Dictionary<string, string> dataDir = new Dictionary<string, string>();
                    dataDir.Add("错误类型", errtype);
                    dataDir.Add("错误代码", errorcode);
                    dataDir.Add("错误开始时间", occurrence_time.ToString(TimeTool.GetHIVETimeFormat()));
                    dataDir.Add("解决时间", resolved_time.ToString(TimeTool.GetHIVETimeFormat()));
                    dataDir.Add("错误内容", messgae);
                    dataDir.Add("类型", "Planned");
                    string value = formatData(HiveLogType.MachineError, dataDir, ISREMOTE);
                    if (ISREMOTE)
                    {
                        Remote.RemoteInstance.SaveDateRemote(value, Remote.RemoteLogType.MachineError);
                        return "";//远程模式下，只保存数据到本地
                    }
                    string url = "http://10.0.0.2:5008/v5/capture/errordata";
                    Web = (HttpWebRequest)WebRequest.Create(url);
                    Web.Method = "POST";
                    Web.ContentType = "multipart/form-data";
                    Web.Timeout = 200;
                    string dat = value;
                    SaveDateHIVE("发送数据ERRORDATA：" + dat, HiveLogType.MachineError);

                    byte[] data = Encoding.UTF8.GetBytes(dat);
                    Web.ContentLength = data.Length;

                    SendStr_mes = dat;
                    string str = "";
                    for (int i = 0; i < 3; i++)
                    {
                        try
                        {
                            using (var stream = Web.GetRequestStream())
                            {
                                stream.Write(data, 0, data.Length);
                            }

                            Res = (HttpWebResponse)Web.GetResponse();

                            using (StreamReader sr = new StreamReader(Res.GetResponseStream(), Encoding.UTF8))
                            {
                                str = sr.ReadToEnd();
                            }
                        }
                        catch (Exception ex)
                        {
                            if (i == 0 || i == 2)
                            {
                                SaveDateHIVE("接受HIVE数据反馈失败：" + ex.ToString(), HiveLogType.Other);
                            }
                            continue;
                        }
                        if (str != "")
                        {
                            SaveDateHIVE("接收数据ERRORDATA：" + str, HiveLogType.MachineError);
                            HIVE_Reveice_Status = true;
                            return str;
                        }
                    }
                    HIVE_Reveice_Status = false;
                    return "";
                }
            }
            catch (Exception ex)
            {
                SaveDateHIVE(ex.Message, HiveLogType.Other);
                HIVE_Reveice_Status = false;
                return "";
            }
        }

        /// <summary>
        /// HIVE系统发送设备状态
        /// </summary>
        /// <param name="sataus">1:running 2：idle 3：engineering 4：planned downtime 5：error_down</param>
        /// <param name="errorcode">sataus为5时传值</param>
        /// <param name="messgae">sataus为5时传值</param>
        /// <returns></returns>
        public string HiveSendMACHINESTATE(int sataus, string errorcode, string messgae, string errtype, bool isremote, string badge = "")
        {
            try
            {
                lock (locker1)
                {
                    if (sataus != 4 && !isremote)
                    {
                        Task.Run(() =>
                        {
                            MESSendMACHINESTATE(sataus, errorcode, messgae, errtype, DateTime.Now, DateTime.Now, badge);
                        });
                    }

                    SendStr_mes = "";
                    string value = "";
                    if (sataus == PreviousState)
                    {
                        return "";
                    }
                    HiveLogType hiveLogType = HiveLogType.MachineState1;
                    if (sataus == 2)
                    {
                        hiveLogType = HiveLogType.MachineState2;
                    }
                    else if (sataus == 3)
                    {
                        hiveLogType = HiveLogType.MachineState3;
                    }
                    else if (sataus == 4)
                    {
                        hiveLogType = HiveLogType.MachineState4;
                    }
                    else if (sataus == 5)
                    {
                        hiveLogType = HiveLogType.MachineState5;
                    }
                    HiveMachineState hiveMachineState = new HiveMachineState();
                    hiveMachineState.machine_state = sataus;
                    hiveMachineState.state_change_time = DateTime.Now.ToString(TimeTool.GetHIVETimeFormat());
                    Dictionary<string, object> dataDir = new Dictionary<string, object>();
                    dataDir.Add("previous state", PreviousState);
                    dataDir.Add("sw_version", MESDataDefine.MESLXData.SW_Version);
                    dataDir.Add("sequence", 0);
                    if (hiveLogType == HiveLogType.MachineState4 || hiveLogType == HiveLogType.MachineState5)
                    {
                        dataDir.Add("error_message", errtype);
                        dataDir.Add("error_detail", messgae);
                        dataDir.Add("code", errorcode);
                    }
                    if (isremote)
                    {
                        dataDir.Add("u_id", "1234567890");
                    }
                    else
                    {
                        dataDir.Add("u_id", badge);
                    }
                    Get_Load_SHA1(ref dataDir);
                    hiveMachineState.data = dataDir;
                    value = JsonConvert.SerializeObject(hiveMachineState);
                    //不考虑发送成功与否
                    PreviousState = sataus;
                    // if (MachineDataDefine.machineState.b_UseRemoteQualification)
                    if (isremote)
                    {
                        Remote.RemoteInstance.SaveDateRemote(value, Remote.RemoteLogType.MachineState);
                        return "";//远程模式下，只保存数据到本地
                    }
                    string url = "http://10.0.0.2:5008/v5/capture/machinestate";//"
                    Web = (HttpWebRequest)WebRequest.Create(url);
                    Web.Method = "POST";
                    Web.ContentType = "application/json"; //"multipart/form-data";
                    Web.Timeout = 200;
                    string dat = value;
                    SaveDateHIVE("发送数据MACHINESTATE：" + dat, HiveLogType.MachineState);

                    SendStr_mes = dat;
                    byte[] data = Encoding.UTF8.GetBytes(dat);
                    Web.ContentLength = data.Length;

                    string str = "";
                    for (int i = 0; i < 3; i++)
                    {
                        try
                        {
                            using (var stream = Web.GetRequestStream())
                            {
                                stream.Write(data, 0, data.Length);
                            }

                            Res = (HttpWebResponse)Web.GetResponse();

                            using (StreamReader sr = new StreamReader(Res.GetResponseStream(), Encoding.UTF8))
                            {
                                str = sr.ReadToEnd();
                            }
                        }
                        catch (Exception ex)
                        {
                            if (i == 0 || i == 2)
                            {
                                SaveDateHIVE("接受HIVE数据反馈失败：" + ex.ToString(), HiveLogType.Other);
                            }
                            continue;
                        }
                        if (str != "")
                        {
                            SaveDateHIVE("接收数据MACHINESTATE：" + str, HiveLogType.MachineState);
                            HIVE_Reveice_Status = true;
                            return str;
                        }
                    }
                    HIVE_Reveice_Status = false;
                    return "";
                }
            }
            catch (Exception ex)
            {
                SaveDateHIVE(ex.Message, HiveLogType.Other);
                HIVE_Reveice_Status = false;
                return "";
            }
        }

        /// <summary>
        /// MES系统发送设备状态
        /// </summary>
        /// <param name="sataus">1:running 2：idle 3：engineering 4：planned downtime 5：error_down</param>
        /// <param name="errorcode">sataus为5时传值</param>
        /// <param name="messgae">sataus为5时传值</param>
        /// <returns></returns>
        public void MESSendMACHINESTATE(int sataus, string errorcode, string messgae, string errtype, DateTime changeTime, DateTime occurrenceTime, string badge = "")
        {
            try
            {
                MesMachineState mesMachineState = new MesMachineState();
                mesMachineState.machine_State = sataus.ToString();
                mesMachineState.state_Change_Time = changeTime.ToString("yyyy-MM-dd HH:mm:ss");
                mesMachineState.uid = badge;

                if (sataus == 2)
                {
                    mesMachineState.occurrence_Time = changeTime.ToString("yyyy-MM-dd HH:mm:ss");
                    POSTClass.UploadMachineState(mesMachineState);
                }
                else if (sataus == 1 || sataus == 3)
                {
                    if (ChartTime.lastRunStatus == MachineStatus.planned_downtime || ChartTime.lastRunStatus == MachineStatus.error_down)
                    {
                        mesMachineState.message = lastMessage;
                        mesMachineState.code = lastCode;
                        mesMachineState.serverity = "error";
                        mesMachineState.occurrence_Time = lastOccurrence_Time.ToString("yyyy-MM-dd HH:mm:ss");
                        mesMachineState.resolved_Time = changeTime.ToString("yyyy-MM-dd HH:mm:ss");
                        mesMachineState.data.code = lastCode;
                        mesMachineState.data.error_Detail = lastErrorDetail;
                    }
                    else
                    {
                        mesMachineState.occurrence_Time = changeTime.ToString("yyyy-MM-dd HH:mm:ss");
                    }
                    POSTClass.UploadMachineState(mesMachineState);
                }
                else if (sataus == 4 || sataus == 5)
                {
                    mesMachineState.message = errtype;
                    mesMachineState.code = errorcode;
                    mesMachineState.serverity = "error";
                    mesMachineState.occurrence_Time = changeTime.ToString("yyyy-MM-dd HH:mm:ss");
                    lastMessage = errtype;
                    lastCode = errorcode;
                    lastOccurrence_Time = changeTime;
                    lastErrorDetail = messgae;
                    //mesMachineState.resolved_Time = changeTime.ToString("yyyy-MM-dd HH:mm:ss");
                    mesMachineState.data.code = errorcode;
                    mesMachineState.data.error_Detail = messgae;
                    POSTClass.UploadMachineState(mesMachineState);
                }

            }
            catch (Exception ex)
            {
                //SaveDateHIVE(ex.Message, HiveLogType.Other);
                //HIVE_Reveice_Status = false;
                return;
            }
        }

        public string HiveSendMACHINESTATE_Error(int sataus, string errorcode, string messgae, string errtype, bool isremote, string badge)
        {
            try
            {
                lock (locker1)
                {

                    SendStr_mes = "";
                    string value = "";
                    if (sataus != 5)
                    {
                        return "";
                    }
                    HiveLogType hiveLogType = HiveLogType.MachineState5;
                    HiveMachineState hiveMachineState = new HiveMachineState();
                    hiveMachineState.machine_state = sataus;
                    hiveMachineState.state_change_time = DateTime.Now.ToString(TimeTool.GetHIVETimeFormat());
                    Dictionary<string, object> dataDir = new Dictionary<string, object>();
                    dataDir.Add("previous_state", PreviousState);
                    dataDir.Add("sw_version", MESDataDefine.MESLXData.SW_Version);
                    dataDir.Add("error_message", errtype);
                    dataDir.Add("error_detail", messgae);
                    dataDir.Add("code", errorcode);
                    if (isremote)
                    {
                        dataDir.Add("u_id", "1234567890");
                    }
                    else
                    {
                        dataDir.Add("u_id", badge);
                    }
                    Get_Load_SHA1(ref dataDir);
                    hiveMachineState.data = dataDir;
                    value = JsonConvert.SerializeObject(hiveMachineState);
                    //Dictionary<string, string> dataDir = new Dictionary<string, string>();
                    //    dataDir.Add("当前状态", sataus.ToString());
                    //    dataDir.Add("状态改变时间", DateTime.Now.ToString(TimeTool.GetHIVETimeFormat()));
                    //    dataDir.Add("以前状态", PreviousState.ToString());
                    //    dataDir.Add("软件版本", MESDataDefine.MESLXData.SW_Version);
                    //    dataDir.Add("MS哈希值", HIVEDataDefine.HIVE_sha1_Data.Main_SW_SHA1_Name.ToString());
                    //    //dataDir.Add("其他哈希值", Get_Load_SHA1());
                    //    dataDir.Add("错误信息", errtype);
                    //    dataDir.Add("报错明细", messgae);
                    //    //if (MachineDataDefine.machineState.b_UseRemoteQualification)
                    //    if (isremote)
                    //    {
                    //        dataDir.Add("卡号", "1234567890");
                    //    }
                    //    else
                    //    {
                    //        dataDir.Add("卡号", badge);
                    //    }
                    //    value = formatData(hiveLogType, dataDir, isremote);

                    //不考虑发送成功与否
                    PreviousState = sataus;
                    // if (MachineDataDefine.machineState.b_UseRemoteQualification)
                    if (isremote)
                    {
                        Remote.RemoteInstance.SaveDateRemote(value, Remote.RemoteLogType.MachineState);
                        return "";//远程模式下，只保存数据到本地
                    }
                    string url = "http://10.0.0.2:5008/v5/capture/machinestate";//"
                    Web = (HttpWebRequest)WebRequest.Create(url);
                    Web.Method = "POST";
                    Web.ContentType = "multipart/json";
                    Web.Timeout = 200;
                    string dat = value;
                    SaveDateHIVE("发送数据MACHINESTATE：" + dat, HiveLogType.MachineState);

                    SendStr_mes = dat;
                    byte[] data = Encoding.UTF8.GetBytes(dat);
                    Web.ContentLength = data.Length;

                    string str = "";
                    for (int i = 0; i < 3; i++)
                    {
                        try
                        {
                            using (var stream = Web.GetRequestStream())
                            {
                                stream.Write(data, 0, data.Length);
                            }

                            Res = (HttpWebResponse)Web.GetResponse();

                            using (StreamReader sr = new StreamReader(Res.GetResponseStream(), Encoding.UTF8))
                            {
                                str = sr.ReadToEnd();
                            }
                        }
                        catch (Exception ex)
                        {
                            if (i == 0 || i == 2)
                            {
                                SaveDateHIVE("接受HIVE数据反馈失败：" + ex.ToString(), HiveLogType.Other);
                            }
                            continue;
                        }
                        if (str != "")
                        {
                            SaveDateHIVE("接收数据MACHINESTATE：" + str, HiveLogType.MachineState);
                            HIVE_Reveice_Status = true;
                            return str;
                        }
                    }
                    HIVE_Reveice_Status = false;
                    return "";
                }
            }
            catch (Exception ex)
            {
                SaveDateHIVE(ex.Message, HiveLogType.Other);
                HIVE_Reveice_Status = false;
                return "";
            }
        }
        public enum HiveLogType
        {
            MachineState,
            MachineError,
            MachineData,
            MachineData_LAD,
            MachineState1,
            MachineState2,
            MachineState3,
            MachineState4,
            MachineState5,
            Other
        }
        public void SaveDateHIVE(string result, HiveLogType type)
        {
            try
            {
                lock (locker)
                {
                    string fileName = "";
                    if (type == HiveLogType.MachineState)
                    {
                        fileName = string.Format("{0}.txt", DateTime.Now.ToString("yyyyMMdd"));
                    }
                    else
                    {
                        fileName = string.Format("hour_{0}.txt", DateTime.Now.ToString("HH"));
                    }


                    string outputPath = @"D:\DATA\HIVE Log\";
                    if (type == HiveLogType.MachineState)
                    {
                        outputPath += "Machine State";
                    }
                    else if (type == HiveLogType.MachineError)
                    {
                        outputPath += "Machine Error";
                    }
                    else if (type == HiveLogType.MachineData)
                    {
                        outputPath += "Machine Data";
                    }
                    else
                    {
                        outputPath = @"D:\DATA\H other log";
                    }
                    if (type == HiveLogType.MachineState)
                    {

                    }
                    else
                    {
                        outputPath += @"\" + DateTime.Now.ToString("yyyyMMdd");
                    }


                    if (!Directory.Exists(outputPath))
                    {
                        Directory.CreateDirectory(outputPath);
                    }
                    string fullFileName = Path.Combine(outputPath, fileName);
                    System.IO.FileStream fs;
                    //StreamWriter sw = new StreamWriter(fs, System.Text.Encoding.Default);
                    StreamWriter sw;
                    if (!File.Exists(fullFileName))
                    {
                        fs = new System.IO.FileStream(fullFileName, System.IO.FileMode.Append, System.IO.FileAccess.Write, FileShare.Read);
                        //StreamWriter sw = new StreamWriter(fs, System.Text.Encoding.Default);
                        sw = new StreamWriter(fs, System.Text.Encoding.Default);
                        sw.WriteLine(DateTime.Now.ToString("HH:mm:ss") + result + "");
                        sw.Close();
                        fs.Close();
                    }
                    else
                    {
                        fs = new System.IO.FileStream(fullFileName, System.IO.FileMode.Append, System.IO.FileAccess.Write, FileShare.Read);
                        //StreamWriter sw = new StreamWriter(fs, System.Text.Encoding.Default);
                        sw = new StreamWriter(fs, System.Text.Encoding.Default);
                        sw.WriteLine(DateTime.Now.ToString("HH:mm:ss") + result + "");
                        sw.Close();
                        fs.Close();
                    }
                }
            }
            catch { }
        }
        public void SaveErrorHIVE(string result)
        {
            try
            {
                lock (locker)
                {
                    string fileName;
                    fileName = string.Format("{0}.txt", DateTime.Now.ToString("yyyy_MM_dd"));
                    string outputPath = @"D:\DATA\HIVE记录\HIVE异常记录";
                    if (!Directory.Exists(outputPath))
                    {
                        Directory.CreateDirectory(outputPath);
                    }
                    string fullFileName = Path.Combine(outputPath, fileName);
                    System.IO.FileStream fs;
                    //StreamWriter sw = new StreamWriter(fs, System.Text.Encoding.Default);
                    StreamWriter sw;
                    if (!File.Exists(fullFileName))
                    {
                        fs = new System.IO.FileStream(fullFileName, System.IO.FileMode.Append, System.IO.FileAccess.Write, FileShare.Read);
                        //StreamWriter sw = new StreamWriter(fs, System.Text.Encoding.Default);
                        sw = new StreamWriter(fs, System.Text.Encoding.Default);
                        sw.WriteLine(DateTime.Now.ToString("HH:mm:ss") + result + "");
                        sw.Close();
                        fs.Close();
                    }
                    else
                    {
                        fs = new System.IO.FileStream(fullFileName, System.IO.FileMode.Append, System.IO.FileAccess.Write, FileShare.Read);
                        //StreamWriter sw = new StreamWriter(fs, System.Text.Encoding.Default);
                        sw = new StreamWriter(fs, System.Text.Encoding.Default);
                        sw.WriteLine(DateTime.Now.ToString("HH:mm:ss") + result + "");
                        sw.Close();
                        fs.Close();
                    }
                }
            }
            catch
            {
            }
        }

        //   MESLXData mESLXData;
        private void Get_Load_SHA1(ref Dictionary<string, object> dataDir)
        {

            try
            {
                if (MachineDataDefine.hashKey.MS_SHA1_Path != "")
                {
                    dataDir.Add("MS_SHA1", MachineDataDefine.hashKey.MS_SHA1);
                }
                if (MachineDataDefine.hashKey.VS_SHA1_Path != "")
                {
                    dataDir.Add("VS_SHA1", MachineDataDefine.hashKey.VS_SHA1);
                }
                if (MachineDataDefine.hashKey.PLC_SHA1_Path != "")
                {
                    dataDir.Add("PLC_SHA1", MachineDataDefine.hashKey.PLC_SHA1);
                }
                if (MachineDataDefine.hashKey.LS_SHA1_Path != "")
                {
                    dataDir.Add("LS_SHA1", MachineDataDefine.hashKey.LS_SHA1);
                }
                if (MachineDataDefine.hashKey.IS_SHA1_Path != "")
                {
                    dataDir.Add("IS_SHA1", MachineDataDefine.hashKey.IS_SHA1);
                }
                if (MachineDataDefine.hashKey.RS_SHA1_Path != "")
                {
                    dataDir.Add("RS_SHA1", MachineDataDefine.hashKey.RS_SHA1);
                }

                for (int i = 0; i < MachineDataDefine.hashKey.CDSHA1_Path.Length; i++)
                {
                    if (MachineDataDefine.hashKey.CDSHA1_Path[i] != "")
                    {
                        dataDir.Add("CD" + (i == 0 ? "" : (i + 1).ToString()) + "_SHA1", MachineDataDefine.hashKey.CDSHA1[i]);

                    }
                }
                for (int i = 0; i < MachineDataDefine.hashKey.VLSHA1_Path.Length; i++)
                {
                    if (MachineDataDefine.hashKey.VLSHA1_Path[i] != "")
                    {
                        dataDir.Add("VL" + (i == 0 ? "" : (i + 1).ToString()) + "_SHA1", MachineDataDefine.hashKey.VLSHA1[i]);

                    }
                }
                for (int i = 0; i < MachineDataDefine.hashKey.VRSHA1_Path.Length; i++)
                {
                    if (MachineDataDefine.hashKey.VRSHA1_Path[i] != "")
                    {
                        dataDir.Add("VR" + (i == 0 ? "" : (i + 1).ToString()) + "_SHA1", MachineDataDefine.hashKey.VRSHA1[i]);

                    }
                }

            }
            catch (Exception)
            {

            }


        }


        /// <summary>
        /// 替换字符串
        /// </summary>
        /// <param name="hiveLogType"></param>
        /// <param name="datas"></param>
        /// <returns></returns>
        public string formatData(HiveLogType hiveLogType, Dictionary<string, string> datas, bool isRemote)
        {
            if (hiveLogType == HiveLogType.Other)
            {
                return "";
            }
            string data = "";
            //   if (MachineDataDefine.machineState.b_UseRemoteQualification)
            if (isRemote)
            {
                data = MESDataDefine.myHIVEForRemoteQualificationMsg[0][hiveLogType.ToString()];
            }
            else
            {
                data = MESDataDefine.myHIVEMsg[0][hiveLogType.ToString()];
            }
            foreach (var item in datas)
            {
                while (data.Contains(item.Key))
                {
                    data = data.Replace(item.Key, item.Value);
                }
            }
            return data;
        }
    }
}
