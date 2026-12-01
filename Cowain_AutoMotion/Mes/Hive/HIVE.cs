using Cowain_AutoMotion.UI;
using Cowain_AutoMotion.Machine;
using Cowain_AutoMotion.Mes;
using Cowain_AutoMotion.Infrastructure;
using Cowain_AutoMotion.Shared;
using Chart;
using lixun_upload_HIVE;
using Newtonsoft.Json;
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

namespace Cowain_AutoMotion.Mes
{
    public class HIVE
    {
        private static object obj = new object();
        public HIVE()
        {

        }
        private static HIVE instance = null;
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
        //string path;
        private object locker = new object();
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
