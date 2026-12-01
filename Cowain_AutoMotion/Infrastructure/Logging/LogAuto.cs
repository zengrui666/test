using Cowain_AutoMotion.UI;
using Cowain_AutoMotion.Machine;
using Cowain_AutoMotion.Mes;
using Cowain_AutoMotion.Infrastructure;
using Cowain_AutoMotion.Shared;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Cowain_AutoMotion.Infrastructure
{
    /// <summary>
    /// 数据变更的记录的种类
    /// </summary>
    public enum ChangeParameterLogSpecies
    {
        移动更改点位记录,    //Log已加
        镭射基准值更改记录,   //Log已加

        Recipe界面参数选择记录,  //Log已加
        Recipe胶路起始点记录,  //Log已加
        Recipe胶路轨迹记录,   //Log已加
        Recipe胶路补偿记录,   //Log已加
        Recipe标定XYZ记录,   //Log已加
        Recipe校针Z记录,    //Log已加
        Recipe动静态记录,   //Log已加

        称胶记录,      //Log已加
        胶水洗阀记录,    //Log已加
        胶水更换记录,    //Log已加
        胶水使用量管控记录,   //Log已加

        设备参数_GantryParm,   //龙门参数    //Log已加
        设备参数_RunnerParm,   //流道参数    Log已加
        设备参数_MiniMESPic,   //mes/pdca信息  Log已加
        设备参数_DispenserType,   //胶阀类型   //Log已加
        设备参数_TurnPart,    //轴部分  //Log已加

        外流道报警记录,     //已加
        TCP通信,
        硬件切换,
    }
    /// <summary>
    /// 正常做料记录
    /// </summary>
    public enum AutoingLogSpecies
    {

    }



    public enum Level
    {
        INFO,
        WARN,
        FATAL
    }
    public enum CCDDataType
    {
        标定数据,
        复检数据,
        Alignment数据,
        插拔数据,
        进给数据,
        Plugout数据
    }

    /// <summary>
    /// 记录文本和窗体Log显示的等级
    /// </summary>
    public enum LogLevel
    {
        /// <summary>
        /// 提示：黑色
        /// </summary>
        Info,
        /// <summary>
        /// 提醒：橘色
        /// </summary>
        Hint,
        /// <summary>
        /// 报警报错：红色
        /// </summary>
        Alarm,
        /// <summary>
        /// 报错(记录闪退文本专用)
        /// </summary>
        Fatal
    }
    public class LogAuto
    {
        public static object lock_SavePicInfo = new object();
        public static object lock_SaveOkPicInfo = new object();
        public static object lock_SaveNgPicInfo = new object();
        
        public static object lock_AutoingInfo = new object();
        /// <summary>
        /// 分段CT，统计当前小段的时间
        /// </summary>
        public static long[] CTTimes = new long[2] { DateTime.Now.Ticks, DateTime.Now.Ticks };


        /// <summary>
        /// CT统计
        /// </summary>
        /// <param name="message"></param>
        public static void SaveCTAuto(string message)
        {
            try
            {
                long nowTime = DateTime.Now.Ticks;
                string strTime = "";
                if (message.Contains("流道0"))
                {
                    strTime = ((nowTime - CTTimes[0]) / 10000.0).ToString();
                    CTTimes[0] = DateTime.Now.Ticks;
                }
                else
                {
                    strTime = ((nowTime - CTTimes[1]) / 10000.0).ToString();
                    CTTimes[1] = DateTime.Now.Ticks;
                }
                string fileName;
                fileName = string.Format("{0}.csv", DateTime.Now.ToString("yyyy_MM_dd"));
                string outputPath = @"D:\DATA\设备分段CT";
                if (!Directory.Exists(outputPath))
                {
                    Directory.CreateDirectory(outputPath);
                }
                string fullFileName = Path.Combine(outputPath, fileName);
                System.IO.FileStream fs;
                //StreamWriter sw = new StreamWriter(fs, System.Text.Encoding.Default);
                StreamWriter sw;
                fs = new System.IO.FileStream(fullFileName, System.IO.FileMode.Append, System.IO.FileAccess.Write, FileShare.Read);
                //StreamWriter sw = new StreamWriter(fs, System.Text.Encoding.Default);
                sw = new StreamWriter(fs, System.Text.Encoding.Default);
                sw.WriteLine(DateTime.Now.ToString("HH:mm:ss:fff") + "," + message + "," + strTime);
                sw.Close();
                fs.Close();
            }
            catch
            {
            }
        }
        public static void SaveNewGluePath(string message)
        {
            try
            {
                string fileName;
                fileName = string.Format("{0}.txt", DateTime.Now.ToString("yyyy_MM_dd"));
                string outputPath = @"D:\DATA\NewGluePath";
                if (!Directory.Exists(outputPath))
                {
                    Directory.CreateDirectory(outputPath);
                }
                string fullFileName = Path.Combine(outputPath, fileName);
                System.IO.FileStream fs;
                //StreamWriter sw = new StreamWriter(fs, System.Text.Encoding.Default);
                StreamWriter sw;
                fs = new System.IO.FileStream(fullFileName, System.IO.FileMode.Append, System.IO.FileAccess.Write, FileShare.Read);
                //StreamWriter sw = new StreamWriter(fs, System.Text.Encoding.Default);
                sw = new StreamWriter(fs, System.Text.Encoding.Default);
                sw.WriteLine(DateTime.Now.ToString("HH:mm:ss:fff") + "    " + message);
                sw.Close();
                fs.Close();
            }
            catch
            {


            }
        }

        /// <summary>
        /// 记录CCD的IO触发信号
        /// </summary>
        /// <param name="message"></param>
        public static void SaveCCD_IOLog(string message)
        {
            try
            {
                lock (locker)
                {
                    string fileName;
                    fileName = string.Format("hour_{0}.txt", DateTime.Now.ToString("HH"));

                    string outputPath = @"D:\DATA\CCD_IOLog\";

                    outputPath += @"\" + DateTime.Now.ToString("yyyyMMdd");

                    if (!Directory.Exists(outputPath))
                    {
                        Directory.CreateDirectory(outputPath);
                    }
                    string fullFileName = Path.Combine(outputPath, fileName);
                    System.IO.FileStream fs;
                    StreamWriter sw;
                    //if (!File.Exists(fullFileName))
                    //{
                    fs = new System.IO.FileStream(fullFileName, System.IO.FileMode.Append, System.IO.FileAccess.Write, FileShare.Read);
                    sw = new StreamWriter(fs, System.Text.Encoding.Default);
                    sw.WriteLine(DateTime.Now.ToString("HH:mm:ss") + "   " + message);
                    sw.Close();
                    fs.Close();
                }
            }
            catch { }
        }

        public static void SaveProductCTAuto(string message)
        {
            try
            {
                string fileName;
                fileName = string.Format("{0}.csv", DateTime.Now.ToString("yyyy_MM_dd"));
                string outputPath = @"D:\DATA\单产品CT统计";
                if (!Directory.Exists(outputPath))
                {
                    Directory.CreateDirectory(outputPath);
                    SaveProductCTAuto("Time，SN,CT，StartTime，EndTime,Station");
                }
                string fullFileName = Path.Combine(outputPath, fileName);
                System.IO.FileStream fs;
                //StreamWriter sw = new StreamWriter(fs, System.Text.Encoding.Default);
                StreamWriter sw;
                fs = new System.IO.FileStream(fullFileName, System.IO.FileMode.Append, System.IO.FileAccess.Write, FileShare.Read);
                //StreamWriter sw = new StreamWriter(fs, System.Text.Encoding.Default);
                sw = new StreamWriter(fs, System.Text.Encoding.Default);
                sw.WriteLine(message);
                sw.Close();
                fs.Close();
            }
            catch
            {


            }
        }

        public static void SaveCTlogCSV(string message)
        {
            try
            {
                string fileName;
                fileName = string.Format("{0}.csv", DateTime.Now.ToString("yyyy_MM_dd"));
                string outputPath = @"D:\DATA\胶阀IO打开关闭时间统计";
                if (!Directory.Exists(outputPath))
                {
                    Directory.CreateDirectory(outputPath);

                }

                string fullFileName = Path.Combine(outputPath, fileName);
                System.IO.FileStream fs;
                //StreamWriter sw = new StreamWriter(fs, System.Text.Encoding.Default);
                StreamWriter sw;
                string str = message + "," + DateTime.Now.ToString("HH:mm:ss");
                if (!File.Exists(fullFileName))
                {
                    fs = new System.IO.FileStream(fullFileName, System.IO.FileMode.Append, System.IO.FileAccess.Write, FileShare.Read);
                    //StreamWriter sw = new StreamWriter(fs, System.Text.Encoding.Default);
                    sw = new StreamWriter(fs, System.Text.Encoding.Default);
                    sw.WriteLine("出胶时间,系统时间");
                    sw.WriteLine(str);
                    sw.Close();
                    fs.Close();

                }
                else
                {
                    fs = new System.IO.FileStream(fullFileName, System.IO.FileMode.Append, System.IO.FileAccess.Write, FileShare.Read);
                    //StreamWriter sw = new StreamWriter(fs, System.Text.Encoding.Default);
                    sw = new StreamWriter(fs, System.Text.Encoding.Default);
                    sw.WriteLine(str);
                    sw.Close();
                    fs.Close();
                }
            }
            catch
            {
            }
        }


        #region  上传图片的Log
        /// <summary>
        /// 保存上传图片失败的产品SN
        /// </summary>
        /// <param name="time">图片时间</param>
        /// <param name="SN">产品SN</param>
        /// <param name="Fail">失败反馈</param>
        /// <param name="side">前后龙门</param>
        public static void SaveSendPicInfo(string time, string SN, string Result, string FailResult, int side)
        {
            lock (lock_SavePicInfo)
            {
                try
                {
                    FailResult = FailResult.Replace(',', '^');
                    FileStream fs;
                    StreamWriter sw;
                    string FileName = string.Format("{0}.csv", DateTime.Now.ToString("yyyy_MM_dd"));
                    string outputPath = @"D:\DATA\MES与上传图片记录\需上传图信息";
                    string FullFileName = Path.Combine(outputPath, FileName);

                    if (!Directory.Exists(outputPath))
                        Directory.CreateDirectory(outputPath);
                    if (!File.Exists(FullFileName))
                    {
                        fs = new System.IO.FileStream(FullFileName, FileMode.Append, FileAccess.Write, FileShare.Read);
                        sw = new StreamWriter(fs, Encoding.Default);
                        string str = "当下时间,图片时间,产品SN,结果,失败反馈,龙门";
                        sw.WriteLine(str);
                    }
                    else
                    {
                        fs = new System.IO.FileStream(FullFileName, FileMode.Append, FileAccess.Write, FileShare.Read);
                        sw = new StreamWriter(fs, Encoding.Default);
                    }
                    sw.WriteLine(DateTime.Now.ToString("HH:mm:ss：fff") + "," + time + "," + SN + "," + Result + "," + FailResult + "," + (side == 0 ? "前龙门" : "后龙门"));
                    sw.Dispose();
                    fs.Dispose();
                    sw.Close();
                    fs.Close();
                }
                catch (Exception ex)
                {
                    SaveSendFailPic_sixth("写照片信息的流被进程访问CCCCCCCCC");
                }
            }
        }
        /// <summary>
        /// 保存每60S上传图片的记录
        /// </summary>
        /// <param name="message"></param>
        public static void SaveSendFailPic_sixth(String message)
        {
            try
            {
                string fileName;
                fileName = string.Format("{0}.txt", DateTime.Now.ToString("yyyy_MM_dd"));
                string outputPath = @"D:\DATA\MES与上传图片记录\每60s传图过程记录";

                if (!Directory.Exists(outputPath))
                    Directory.CreateDirectory(outputPath);

                string fullFileName = Path.Combine(outputPath, fileName);
                FileStream fs;
                StreamWriter sw;
                fs = new FileStream(fullFileName, FileMode.Append, FileAccess.Write, FileShare.Read);

                sw = new StreamWriter(fs, Encoding.Default);
                sw.WriteLine(DateTime.Now.ToString("HH:mm:ss：fff") + "    " + message);
                sw.Close();
                fs.Close();
            }
            catch
            {
            }
        }
        /// <summary>
        /// 保存上传成功成功信息
        /// </summary>
        /// <param name="NowTime"></param>
        /// <param name="SN"></param>
        /// <param name="PicTime"></param>
        /// <param name="Result"></param>
        /// <param name="side"></param>
        /// <param name="FileDate"></param>
        public static void SaveSendPic_Ok(string NowTime, string SN, string PicTime, string Result, int side, string FileDate)
        {
            lock (lock_SaveOkPicInfo)
            {
                try
                {
                    FileStream fs;
                    StreamWriter sw;
                    string FileName = string.Format("{0}.csv", FileDate);
                    string outputPath = @"D:\DATA\MES与上传图片记录\每60s传图成功料物记录";
                    string FullFileName = Path.Combine(outputPath, FileName);

                    if (!Directory.Exists(outputPath))
                        Directory.CreateDirectory(outputPath);
                    if (!File.Exists(FullFileName))
                    {
                        fs = new FileStream(FullFileName, FileMode.Append, FileAccess.Write, FileShare.Read);
                        sw = new StreamWriter(fs, Encoding.Default);
                        string str = "当下时间,产品SN,图片时间,结果,龙门";
                        sw.WriteLine(str);
                    }
                    else
                    {
                        fs = new FileStream(FullFileName, FileMode.Append, FileAccess.Write, FileShare.Read);
                        sw = new StreamWriter(fs, Encoding.Default);
                    }
                    sw.WriteLine(NowTime + "," + SN + "," + PicTime + "," + Result + "," + (side == 0 ? "前龙门" : "后龙门"));
                    sw.Dispose();
                    fs.Dispose();
                    sw.Close();
                    fs.Close();
                }
                catch (Exception ex)
                {
                    SaveSendFailPic_sixth("写成功的流被进程访问AAAAAAAAAA");
                }
            }
        }
        /// <summary>
        /// 保存上传失败图片信息
        /// </summary>
        /// <param name="message"></param>
        /// <param name="FileDate"></param>
        public static void SaveSendPic_Fail(string message, string FileDate)
        {
            lock (lock_SaveNgPicInfo)
            {
                try
                {
                    FileStream fs;
                    StreamWriter sw;
                    string FileName = string.Format("{0}.csv", FileDate);
                    string outputPath = @"D:\DATA\MES与上传图片记录\每60s传图失败料物记录";
                    string FullFileName = Path.Combine(outputPath, FileName);

                    if (!Directory.Exists(outputPath))
                        Directory.CreateDirectory(outputPath);
                    if (!File.Exists(FullFileName))
                    {
                        fs = new FileStream(FullFileName, FileMode.Append, FileAccess.Write, FileShare.Read);
                        sw = new StreamWriter(fs, Encoding.Default);
                        string str = "当下时间,产品SN,图片时间,结果,龙门";
                        sw.WriteLine(str);
                    }
                    else
                    {
                        fs = new FileStream(FullFileName, FileMode.Create, FileAccess.Write, FileShare.Read);
                        sw = new StreamWriter(fs, Encoding.Default);
                    }
                    sw.WriteLine(message);
                    sw.Dispose();
                    fs.Dispose();
                    sw.Close();
                    fs.Close();
                }
                catch (Exception)
                {
                    SaveSendFailPic_sixth("写失败的流被进程访问BBBBBBBBBB");
                }
            }
        }
        #endregion
        /// <summary>
        /// 保存走胶路这一部分
        /// </summary>
        /// <param name="message"></param>
        /// <param name="id">工位：1，2，3，4</param>
        public static void SaveDispenser(string message, int id)
        {
            try
            {
                string fileName;
                fileName = string.Format("{0}.txt", DateTime.Now.ToString("yyyy_MM_dd"));
                string outputPath = @"D:\DATA\正常运行Log\龙门走胶路的记录\工位" + id;
                if (id == 0)
                    outputPath = @"D:\DATA\正常运行Log\龙门走胶路的记录\称胶记录"; 

                if (!Directory.Exists(outputPath))
                    Directory.CreateDirectory(outputPath);

                string fullFileName = Path.Combine(outputPath, fileName);
                System.IO.FileStream fs;
                StreamWriter sw;
                fs = new System.IO.FileStream(fullFileName, System.IO.FileMode.Append, System.IO.FileAccess.Write, FileShare.Read);
                sw = new StreamWriter(fs, System.Text.Encoding.Default);
                sw.WriteLine(DateTime.Now.ToString("HH:mm:ss:fff") + "," + message);
                sw.Close();
                fs.Close();
            }
            catch
            {
            }
        }
        /// <summary>
        /// 保存镭射运行的实时数据
        /// </summary>
        /// <param name="message"></param>
        public static void SaveAutoingLeaserValueLog(string message,int index)
        {
            try
            {
                FileStream fs;
                StreamWriter sw;
                string fileName;

                fileName = string.Format("{0}.txt", DateTime.Now.ToString("yyyy_MM_dd"));
                string outputPath = @"D:\DATA\正常运行Log\镭射运行数据\"+ index.ToString();

                if (!Directory.Exists(outputPath))
                    Directory.CreateDirectory(outputPath);

                string fullFileName = Path.Combine(outputPath, fileName);
                fs = new FileStream(fullFileName, System.IO.FileMode.Append, System.IO.FileAccess.Write, FileShare.Read);
                sw = new StreamWriter(fs, System.Text.Encoding.Default);
                sw.WriteLine(DateTime.Now.ToString("HH:mm:ss:fff") + "    " + message);
                sw.Close();
                fs.Close();
            }
            catch
            {
            }
        }
      



        /// <summary>
        /// 保存数据参数变更记录
        /// </summary>
        /// <param name="Log">log</param>
        /// <param name="changeParameterLogSpecies">对应参数文件</param>
        public static void SaveChangeParameterLog(string Log, ChangeParameterLogSpecies changeParameterLogSpecies)
        {
            try
            {
                string name = "AAA";

                string fileName;
                fileName = string.Format("{0}.txt", DateTime.Now.ToString("yyyy_MM_dd"));
                string outputPath = @"D:\DATA\数据设置更改记录\";

                switch (changeParameterLogSpecies)
                {
                    #region
                    case ChangeParameterLogSpecies.移动更改点位记录:
                    case ChangeParameterLogSpecies.镭射基准值更改记录:
                        name = changeParameterLogSpecies.ToString();
                        break;


                    case ChangeParameterLogSpecies.Recipe界面参数选择记录:
                        name = "Recipe界面参数\\" + changeParameterLogSpecies.ToString();
                        break;
                    case ChangeParameterLogSpecies.Recipe标定XYZ记录:
                    case ChangeParameterLogSpecies.Recipe校针Z记录:
                    case ChangeParameterLogSpecies.Recipe动静态记录:
                        name = "标定校针动静态记录\\" + changeParameterLogSpecies.ToString();
                        break;


                    case ChangeParameterLogSpecies.Recipe胶路起始点记录:
                    case ChangeParameterLogSpecies.Recipe胶路补偿记录:
                    case ChangeParameterLogSpecies.Recipe胶路轨迹记录:
                        name = "胶路数据记录\\" + changeParameterLogSpecies.ToString();
                        break;


                    case ChangeParameterLogSpecies.称胶记录:
                    case ChangeParameterLogSpecies.胶水洗阀记录:
                    case ChangeParameterLogSpecies.胶水更换记录:
                    case ChangeParameterLogSpecies.胶水使用量管控记录:
                        name = "胶水胶阀记录\\" + changeParameterLogSpecies.ToString();
                        break;


                    case ChangeParameterLogSpecies.设备参数_GantryParm:
                    case ChangeParameterLogSpecies.设备参数_RunnerParm:
                    case ChangeParameterLogSpecies.设备参数_MiniMESPic:
                    case ChangeParameterLogSpecies.设备参数_DispenserType:
                    case ChangeParameterLogSpecies.设备参数_TurnPart:
                        name = "设备参数Teach界面\\" + changeParameterLogSpecies.ToString();
                        break;


                    case ChangeParameterLogSpecies.外流道报警记录:
                        name = "外流道记录\\" + changeParameterLogSpecies.ToString();
                        break;

                    case ChangeParameterLogSpecies.TCP通信:
                        name = changeParameterLogSpecies.ToString();
                        break;
                    default:
                        break;
                        #endregion
                }
                outputPath = outputPath + name;
                if (outputPath.Contains("胶路轨迹"))
                {
                    SaveDispenserTrackData(Log, outputPath);  //胶路轨迹是CSV格式
                }
                else  //都是txt格式
                {
                    FileStream fs;
                    StreamWriter sw;

                    if (!Directory.Exists(outputPath))
                        Directory.CreateDirectory(outputPath);

                    string fullFileName = Path.Combine(outputPath, fileName);
                    fs = new FileStream(fullFileName, FileMode.Append, FileAccess.Write, FileShare.Read);
                    sw = new StreamWriter(fs, Encoding.Default);
                    sw.WriteLine(DateTime.Now.ToString("HH:mm:ss:fff") + "    " + Log);
                    sw.Close();
                    fs.Close();
                }
            }
            catch
            {
            }
        }

        /// <summary>
        /// 保存胶路轨迹变更记录
        /// </summary>
        /// <param name="message"></param>
        /// <param name="fileNmae">文件路径</param>
        public static void SaveDispenserTrackData(string message, string fileNmae)
        {
            try
            {
                string fileName;
                FileStream fs;
                StreamWriter sw;

                fileName = string.Format("{0}.csv", DateTime.Now.ToString("yyyy_MM_dd"));
                string outputPath = fileNmae;

                if (!Directory.Exists(outputPath))
                    Directory.CreateDirectory(outputPath);

                string fullFileName = Path.Combine(outputPath, fileName);
                if (!File.Exists(fullFileName))
                {
                    fs = new System.IO.FileStream(fullFileName, FileMode.Append, FileAccess.Write, FileShare.Read);
                    sw = new StreamWriter(fs, Encoding.Default);
                    string str = "Data,ID,Type,CircleMode,MX,MY,MZ,TX,TY,TZ,TR,TA,Speed,AccSpeed,IOStatus,StartDelay,EndDelay,StartDelayIOStatus,EndDelayIOStatus";
                    sw.WriteLine(str);
                }
                else
                {
                    fs = new System.IO.FileStream(fullFileName, FileMode.Append, FileAccess.Write, FileShare.Read);
                    sw = new StreamWriter(fs, Encoding.Default);
                }
                sw.WriteLine(DateTime.Now.ToString("HH:mm:ss:fff") + "," + message);
                sw.Close();
                fs.Close();
            }
            catch
            {
            }
        }




        /// <summary>
        /// 保存胶路参数管控密码
        /// </summary>
        /// <param name="errorInfo">密码</param>
        public static void SavePassword(string errorInfo)
        {
            try
            {
                FileStream fs;
                StreamWriter sw;
                string fileName;

                fileName = string.Format("{0}.txt","密码");
                string outputPath = @"D:\DATA\胶路参数管控密码";
                if (!Directory.Exists(outputPath))
                    Directory.CreateDirectory(outputPath);

                string fullFileName = Path.Combine(outputPath, fileName);
                fs = new FileStream(fullFileName, FileMode.Create, FileAccess.Write, FileShare.Read);
                sw = new StreamWriter(fs, Encoding.Default);
                sw.WriteLine(errorInfo);
                sw.Close();
                fs.Close();
            }
            catch
            {
            }
        }
        /// <summary>
        /// 保存CCD返回的数据
        /// </summary>
        /// <param name="data"></param>
        public static void SaveCCDData(string data, CCDDataType cCDDataType)
        {
            try
            {
                FileStream fs;
                StreamWriter sw;
                string fileName;
                fileName = string.Format("{0}.csv", DateTime.Now.ToString("yyyy_MM_dd"));
                string outputPath = @"D:\DATA\CCD数据\\"+ cCDDataType.ToString();
                if (!Directory.Exists(outputPath))
                {
                    Directory.CreateDirectory(outputPath);
                }
                string fullFileName = Path.Combine(outputPath, fileName);
                if (File.Exists(fullFileName) != true)
                {
                    if (cCDDataType == CCDDataType.Alignment数据|| cCDDataType == CCDDataType.插拔数据|| cCDDataType == CCDDataType.Plugout数据)
                    {
                        string str = "记录时间,SN,载具SN,开始时间,结束时间,调整次数,调整时间,设备CT,第一次调整次数,第一次调整时间,第一次ReAdjust调整次数,第一次ReAdjust调整时间,第二次ReAdjust调整次数,第二次ReAdjust调整时间,第三次ReAdjust调整次数,第三次ReAdjust调整时间,,,下料状态,产品状态,OutX,OutY,OutR,OffsetX,OffsetY,OffsetR,P1,P2,P3,P4,P5,P6,P7,P8,ShiftP1P5,ShiftP2P6,ShiftP3P7,ShiftP4P8,最优解,GAP15,CAP26,CAP37,CAP48,HSG15,HSG26,HSG37,HSG48,异常结果,模拟值1,模拟值2,模拟值3,模拟值4,模拟值5,模拟值6,模拟值7,模拟值8,点位";
                        string str1 = ",,,下料状态_1,产品状态,OutX_1,OutY_1,OutR_1,OffsetX_1,OffsetY_1,OffsetR_1,P1_1,P2_1,P3_1,P4_1,P5_1,P6_1,P7_1,P8_1,ShiftP1P5_1,ShiftP2P6_1,ShiftP3P7_1,ShiftP4P8_1,最优解,GAP15,CAP26,CAP37,CAP48,HSG15,HSG26,HSG37,HSG48,异常结果,GAP15,CAP26,CAP37,CAP48,HSG15,HSG26,HSG37,HSG48,31位";
                        fs = new FileStream(fullFileName, FileMode.Append, FileAccess.Write, FileShare.Read);
                        sw = new StreamWriter(fs, Encoding.Default);
                        sw.WriteLine(str+","+str1);
                        sw.Close();
                        fs.Close();
                    }
                    else if (cCDDataType == CCDDataType.复检数据)
                    {
                        string str = "记录时间,SN,载具SN,开始时间,结束时间,调整次数,,,下料状态,产品状态,OutX,OutY,OutR,OffsetX,OffsetY,OffsetR,P1,P2,P3,P4,P5,P6,P7,P8,ShiftP1P5,ShiftP2P6,ShiftP3P7,ShiftP4P8,,GAP15,CAP26,CAP37,CAP48,HSG15,HSG26,HSG37,HSG48,异常结果";
                        //string str1 = ",,,下料状态_1,产品状态,OutX_1,OutY_1,OutR_1,OffsetX_1,OffsetY_1,OffsetR_1,P1_1,P2_1,P3_1,P4_1,P5_1,P6_1,P7_1,P8_1,Shift15_1,Shift26_1,Shift37_1,Shift48_1";
                        fs = new FileStream(fullFileName, FileMode.Append, FileAccess.Write, FileShare.Read);
                        sw = new StreamWriter(fs, Encoding.Default);
                        sw.WriteLine(str);
                        sw.Close();
                        fs.Close();
                    }
                }
                fs = new FileStream(fullFileName, FileMode.Append, FileAccess.Write, FileShare.Read);
                sw = new StreamWriter(fs, Encoding.Default);
                sw.WriteLine(DateTime.Now.ToString("HH:mm:ss:fff") + "," + data);
                sw.Close();
                fs.Close();
            }
            catch
            {
            }
        }
        public static void SaveFATData(string data)
        {
            try
            {
                FileStream fs;
                StreamWriter sw;
                string fileName;
                fileName = string.Format("{0}.csv", DateTime.Now.ToString("yyyy_MM_dd"));
                string outputPath = @"D:\DATA\FAT数据\\";
                if (!Directory.Exists(outputPath))
                {
                    Directory.CreateDirectory(outputPath);
                }
                string fullFileName = Path.Combine(outputPath, fileName);
                if (File.Exists(fullFileName) != true)
                {

                    string str = "Time,StationID,UCSN,Gantry,CT,OtherText";
                    fs = new FileStream(fullFileName, FileMode.Append, FileAccess.Write, FileShare.Read);
                    sw = new StreamWriter(fs, Encoding.Default);
                    sw.WriteLine(str);
                    sw.Close();
                    fs.Close();
                }
                fs = new FileStream(fullFileName, FileMode.Append, FileAccess.Write, FileShare.Read);
                sw = new StreamWriter(fs, Encoding.Default);
                sw.WriteLine(DateTime.Now.ToString("HH:mm:ss:fff") + "," + data);
                sw.Close();
                fs.Close();
            }
            catch
            {
            }
        }
        public static void SaveNGData(string data)
        {
            try
            {
                FileStream fs;
                StreamWriter sw;
                string fileName;
                fileName = string.Format("{0}.csv", DateTime.Now.ToString("yyyy_MM_dd"));
                string outputPath = @"D:\DATA\NG抛料数据\\";
                if (!Directory.Exists(outputPath))
                {
                    Directory.CreateDirectory(outputPath);
                }
                string fullFileName = Path.Combine(outputPath, fileName);
                if (File.Exists(fullFileName) != true)
                {
                
                        string str = "记录时间,SN,载具SN,错误信息";
                        fs = new FileStream(fullFileName, FileMode.Append, FileAccess.Write, FileShare.Read);
                        sw = new StreamWriter(fs, Encoding.Default);
                        sw.WriteLine(str);
                        sw.Close();
                        fs.Close();
                }
                fs = new FileStream(fullFileName, FileMode.Append, FileAccess.Write, FileShare.Read);
                sw = new StreamWriter(fs, Encoding.Default);
                sw.WriteLine(DateTime.Now.ToString("HH:mm:ss:fff") + "," + data);
                sw.Close();
                fs.Close();
            }
            catch
            {
            }
        }
        public static void SaveCCDReWorkData(string data)
        {
            try
            {
                FileStream fs;
                StreamWriter sw;
                string fileName;
                fileName = string.Format("{0}.csv", DateTime.Now.ToString("yyyy_MM_dd"));
                string outputPath = @"D:\DATA\CCDReWork数据\\";
                if (!Directory.Exists(outputPath))
                {
                    Directory.CreateDirectory(outputPath);
                }
                string fullFileName = Path.Combine(outputPath, fileName);
                if (File.Exists(fullFileName) != true)
                {

                    string str = "记录时间,SN,载具SN,ReWorkCount,ReWorkTime";
                    fs = new FileStream(fullFileName, FileMode.Append, FileAccess.Write, FileShare.Read);
                    sw = new StreamWriter(fs, Encoding.Default);
                    sw.WriteLine(str);
                    sw.Close();
                    fs.Close();
                }
                fs = new FileStream(fullFileName, FileMode.Append, FileAccess.Write, FileShare.Read);
                sw = new StreamWriter(fs, Encoding.Default);
                sw.WriteLine(DateTime.Now.ToString("HH:mm:ss:fff") + "," + data);
                sw.Close();
                fs.Close();
            }
            catch
            {
            }
        }
        public static void SaveGapHsgData(string data)
        {
            try
            {
                FileStream fs;
                StreamWriter sw;
                string fileName;
                fileName = string.Format("{0}.csv", DateTime.Now.ToString("yyyy_MM_dd"));
                string outputPath = @"D:\DATA\GapHsg数据\\";
                if (!Directory.Exists(outputPath))
                {
                    Directory.CreateDirectory(outputPath);
                }
                string fullFileName = Path.Combine(outputPath, fileName);
                if (File.Exists(fullFileName) != true)
                {

                    string str = "记录时间,SN,载具SN,GAP15,CAP26,CAP37,CAP48,HSG15,HSG26,HSG37,HSG48";
                    fs = new FileStream(fullFileName, FileMode.Append, FileAccess.Write, FileShare.Read);
                    sw = new StreamWriter(fs, Encoding.Default);
                    sw.WriteLine(str);
                    sw.Close();
                    fs.Close();
                }
                fs = new FileStream(fullFileName, FileMode.Append, FileAccess.Write, FileShare.Read);
                sw = new StreamWriter(fs, Encoding.Default);
                sw.WriteLine(DateTime.Now.ToString("HH:mm:ss:fff") + "," + data);
                sw.Close();
                fs.Close();
            }
            catch
            {
            }
        }

        public static void SaveErrorData(string data)
        {
            try
            {
                FileStream fs;
                StreamWriter sw;
                string fileName;
                fileName = string.Format("{0}.csv", DateTime.Now.ToString("yyyy_MM_dd"));
                string outputPath = @"D:\DATA\进给异常数据\\";
                if (!Directory.Exists(outputPath))
                {
                    Directory.CreateDirectory(outputPath);
                }
                string fullFileName = Path.Combine(outputPath, fileName);
                if (File.Exists(fullFileName) != true)
                {
                    string str = "记录时间,SN,载具SN";
                    fs = new FileStream(fullFileName, FileMode.Append, FileAccess.Write, FileShare.Read);
                    sw = new StreamWriter(fs, Encoding.Default);
                    sw.WriteLine(str);
                    sw.Close();
                    fs.Close();
                }
                fs = new FileStream(fullFileName, FileMode.Append, FileAccess.Write, FileShare.Read);
                sw = new StreamWriter(fs, Encoding.Default);
                sw.WriteLine(DateTime.Now.ToString("HH:mm:ss:fff") + "," + data);
                sw.Close();
                fs.Close();
            }
            catch
            {
            }
        }
        public static void Save3DNGData(string data)
        {
            try
            {
                FileStream fs;
                StreamWriter sw;
                string fileName;
                fileName = string.Format("{0}.csv", DateTime.Now.ToString("yyyy_MM_dd"));
                string outputPath = @"D:\DATA\拍照NG抛料数据\\";
                if (!Directory.Exists(outputPath))
                {
                    Directory.CreateDirectory(outputPath);
                }
                string fullFileName = Path.Combine(outputPath, fileName);
                if (File.Exists(fullFileName) != true)
                {

                    string str = "记录时间,SN,载具SN,错误信息";
                    fs = new FileStream(fullFileName, FileMode.Append, FileAccess.Write, FileShare.Read);
                    sw = new StreamWriter(fs, Encoding.Default);
                    sw.WriteLine(str);
                    sw.Close();
                    fs.Close();
                }
                fs = new FileStream(fullFileName, FileMode.Append, FileAccess.Write, FileShare.Read);
                sw = new StreamWriter(fs, Encoding.Default);
                sw.WriteLine(DateTime.Now.ToString("HH:mm:ss:fff") + "," + data);
                sw.Close();
                fs.Close();
            }
            catch
            {
            }
        }
        public static void photoCountData(DateTime dateTime,string SN,int photoCount, SpecClass spec)
        {
            try
            {
                FileStream fs;
                StreamWriter sw;
                string fileName;
                fileName = string.Format("{0}.csv", "Pic_Upload_Record");
                string outputPath = @"D:\Pic_Upload_Record\"+ dateTime.ToString("yyyy_MM_dd") + "\\";
                if (!Directory.Exists(outputPath))
                {
                    Directory.CreateDirectory(outputPath);
                }
                string fullFileName = Path.Combine(outputPath, fileName);
                if (File.Exists(fullFileName) != true)
                {

                    string str = "Time,unit_sn,pic_quantity,LSL,USL,Match_Result";
                    fs = new FileStream(fullFileName, FileMode.Append, FileAccess.Write, FileShare.Read);
                    sw = new StreamWriter(fs, Encoding.Default);
                    sw.WriteLine(str);
                    sw.Close();
                    fs.Close();
                }
                fs = new FileStream(fullFileName, FileMode.Append, FileAccess.Write, FileShare.Read);
                sw = new StreamWriter(fs, Encoding.Default);
                bool b=false;
                if (photoCount >= spec.LSpec && (photoCount <= spec.LSpec|| spec.LSpec==999))
                {
                    b=true;
                }
                sw.WriteLine(dateTime.ToString() + "," + SN + "," + photoCount + "," + spec.LSpec + "," + spec.SValue + "," + (b?"Y":"N")) ;
                sw.Close();
                fs.Close();
            }
            catch
            {
            }
        }

        /// <summary>
        /// 保存报警相关的内容（报警信息和报警选项）
        /// </summary>
        /// <param name="errorInfo">报警信息</param>
        public static void SaveErrorInfo(string errorInfo)
        {
            try
            {
                FileStream fs;
                StreamWriter sw;
                string fileName;

                fileName = string.Format("{0}.txt", DateTime.Now.ToString("yyyy_MM_dd"));
                string outputPath = @"D:\DATA\异常记录\生产报警记录";
                if (!Directory.Exists(outputPath))
                    Directory.CreateDirectory(outputPath);
                string fullFileName = Path.Combine(outputPath, fileName);
                fs = new FileStream(fullFileName, FileMode.Append, FileAccess.Write, FileShare.Read);
                sw = new StreamWriter(fs, Encoding.Default);
                sw.WriteLine(DateTime.Now.ToString("HH:mm:ss:fff") + "," + errorInfo);
                sw.Close();
                fs.Close();
            }
            catch
            {

            }
        }
        //static string lasterrorInfo ="";
        /// <summary>
        /// 保存报警不停机记录
        /// </summary>
        /// <param name="errorInfo">报警信息</param>
        private static object lockerHealthWarm = new object();
        public static void SaveHealthWarm(string errorInfo)
        {
            try
            {
                lock(lockerHealthWarm)
                {
                    FileStream fs;
                    StreamWriter sw;
                    string fileName;
                    fileName = string.Format("{0}.txt", DateTime.Now.ToString("yyyy_MM_dd"));
                    string outputPath = @"D:\DATA\异常记录\报警不停机记录";
                    if (!Directory.Exists(outputPath))
                        Directory.CreateDirectory(outputPath);
                    string fullFileName = Path.Combine(outputPath, fileName);
                    fs = new FileStream(fullFileName, FileMode.Append, FileAccess.Write, FileShare.Read);
                    sw = new StreamWriter(fs, Encoding.Default);
                    sw.WriteLine(DateTime.Now.ToString("HH:mm:ss:fff") + "," + errorInfo);
                    sw.Close();
                    fs.Close();
                }
                
            }
            catch { }
            
            
        }
        //static string lasterrorInfo ="";
        /// <summary>
        /// 保存更换膨胀环记录
        /// </summary>
        /// <param name="errorInfo">报警信息</param>
        public static void SaveChangePengZhangHuan(string errorInfo)
        {
            try
            {
                FileStream fs;
                StreamWriter sw;
                string fileName;
                fileName = string.Format("{0}.txt", DateTime.Now.ToString("yyyy_MM_dd"));
                string outputPath = @"D:\DATA\更换膨胀环记录";
                if (!Directory.Exists(outputPath))
                    Directory.CreateDirectory(outputPath);
                string fullFileName = Path.Combine(outputPath, fileName);
                fs = new FileStream(fullFileName, FileMode.Append, FileAccess.Write, FileShare.Read);
                sw = new StreamWriter(fs, Encoding.Default);
                sw.WriteLine(DateTime.Now.ToString("HH:mm:ss:fff") + "," + errorInfo);
                sw.Close();
                fs.Close();
            }
            catch
            { }
        }
        /// <summary>
        /// HashKey读取错误
        /// </summary>
        /// <param name="message"></param>
        public static void SaveHashKeyERROR(string message)
        {
            try
            {
                string fileName;
                fileName = string.Format("hour_{0}.txt", DateTime.Now.ToString("HH"));
                string outputPath = @"D:\DATA\Machine Log\";
                outputPath += @"\" + DateTime.Now.ToString("yyyyMMdd");

                if (!Directory.Exists(outputPath))
                {
                    Directory.CreateDirectory(outputPath);
                }
                string fullFileName = Path.Combine(outputPath, fileName);
                System.IO.FileStream fs;
                StreamWriter sw;
                fs = new System.IO.FileStream(fullFileName, System.IO.FileMode.Append, System.IO.FileAccess.Write, FileShare.Read);
                sw = new StreamWriter(fs, System.Text.Encoding.Default);
                sw.WriteLine(DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss:fff ") + "主监控" + " - " + message + "");
                sw.Close();
                fs.Close();
            }
            catch
            {
            }
        }

        public static void SaveclsDispenserAutoTryCatch(string errorInfo)
        {
            try
            {
                FileStream fs;
                StreamWriter sw;
                string fileName;

                fileName = string.Format("{0}.txt", DateTime.Now.ToString("yyyy_MM_dd"));
                string outputPath = @"D:\DATA\异常记录\clsDispenserAuto类TryCatch";
                if (!Directory.Exists(outputPath))
                    Directory.CreateDirectory(outputPath);

                string fullFileName = Path.Combine(outputPath, fileName);
                fs = new FileStream(fullFileName, FileMode.Append, FileAccess.Write, FileShare.Read);
                sw = new StreamWriter(fs, Encoding.Default);
                sw.WriteLine(DateTime.Now.ToString("HH:mm:ss:fff") + "," + errorInfo);
                sw.Close();
                fs.Close();
            }
            catch
            {
            }
        }
        /// <summary>
        /// 报错闪退的记录(分为已保护和未保护)
        /// </summary>
        /// <param name="message"></param>
        /// <param name="level"></param>
        public static void SaveSoftWareFlashLog(string message, LogLevel level)
        {
            try
            {
                FileStream fs;
                StreamWriter sw;
                string fileName;
                string outputPath = "";

                fileName = string.Format("{0}.txt", DateTime.Now.ToString("yyyy_MM_dd"));

                if (level == LogLevel.Alarm)
                    outputPath = @"D:\DATA\异常记录\已保护的闪退";
                else if (level == LogLevel.Fatal)
                    outputPath = @"D:\DATA\异常记录\未保护的闪退";

                if (!Directory.Exists(outputPath))
                    Directory.CreateDirectory(outputPath);

                string fullFileName = Path.Combine(outputPath, fileName);

                fs = new FileStream(fullFileName, FileMode.Append, FileAccess.Write, FileShare.Read);
                sw = new StreamWriter(fs, Encoding.Default);

                sw.WriteLine(DateTime.Now.ToString("HH:mm:ss") + "    " + message);
                sw.Close();
                fs.Close();
            }
            catch
            {
            }
        }



        /// <summary>
        /// MessageEventArgs对象(message,index,level)入队事件
        /// </summary>
        public static event EventHandler<MessageEventArgs> MessageEvent;
        /// <summary>
        /// 流程中调用 LOG和日记显示（默认是info等级）
        /// </summary>
        /// <param name="message">提示的信息</param>
        /// <param name="index">显示的richTextBox控件索引</param>
        /// <param name="logLevel">等级（Info：黑 Warn：黄 Alarm：红）默认为常规信息</param>
        public static void Notify( string message, int index, LogLevel logLevel = LogLevel.Info)
        {
            message = ($"{DateTime.Now.ToString("HH:mm:ss:fff")} {message}");
            SaveMachineLog(message, index);
            message = ($"{message}{"\r\n"}");
            if (MessageEvent != null)
            {
                MessageEvent(null, new MessageEventArgs(message, index, logLevel));
            }

        }
        /// <summary>
        /// 保存LOG
        /// </summary>
        /// <param name="log"></param>
        private static void SaveMachineLogNew(string log)
        {
            lock (locker1)
            {
                string directoryPath = @"D:\DATA\Machine Log" + "\\" + DateTime.Now.ToString("yyyyMMdd");
                if (!Directory.Exists(directoryPath))
                {
                    Directory.CreateDirectory(directoryPath);
                }
                string filePath = directoryPath + "\\" + DateTime.Now.ToString("_HH") + ".txt";
                using (FileStream fs = new FileStream(filePath, FileMode.Append, FileAccess.Write))
                {
                    using (StreamWriter sw = new StreamWriter(fs))
                    {
                        log = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss.fff") + $" User:{MachineDataDefine.Login_Name} Function:{MachineDataDefine.Login_Function} UID:{MachineDataDefine.Login_CardID} Authorize:{MachineDataDefine.Authorize_Name} Function:{MachineDataDefine.Authorize_Function} UID:{MachineDataDefine.Authorize_CardID} " + log;
                        sw.Flush();
                        sw.WriteLine(log);
                    }
                }
            }
        }
        static object locker = new object();
        private static object locker1 = new object();
      
        /// <summary>
        /// 2023.03.11新增 记录MachineLog
        /// </summary>
        /// <param name="message"></param>
        /// <param name="index"></param>
        public static void SaveMachineLog(string message,int index)
        {
            try
            {
                lock (locker)
                {
                    string fileName;
                    fileName = string.Format("hour_{0}.txt", DateTime.Now.ToString("HH"));

                    string outputPath = @"D:\DATA\Machine Log\";
                    
                    outputPath += @"\" + DateTime.Now.ToString("yyyyMMdd");

                    if (!Directory.Exists(outputPath))
                    {
                        Directory.CreateDirectory(outputPath);
                    }
                    string fullFileName = Path.Combine(outputPath, fileName);
                    System.IO.FileStream fs;
                    StreamWriter sw;
                    fs = new System.IO.FileStream(fullFileName, System.IO.FileMode.Append, System.IO.FileAccess.Write, FileShare.Read);
                    sw = new StreamWriter(fs, System.Text.Encoding.Default);
                    sw.WriteLine(DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss:fff") + MachineDataDefine.msg+ ":" + ((MachineStation)index).ToString() + " - " + message + "");
                    sw.Close();
                    fs.Close();
                }
            }
            catch { }
        }
        public static void SaveHiveMachineLog(string message)
        {
            try
            {
                lock (locker)
                {
                    string fileName;
                    fileName = string.Format("hour_{0}.txt", DateTime.Now.ToString("HH"));

                    string outputPath = @"D:\SaveHiveMachineLog\";

                    outputPath += @"\" + DateTime.Now.ToString("yyyyMMdd");

                    if (!Directory.Exists(outputPath))
                    {
                        Directory.CreateDirectory(outputPath);
                    }
                    string fullFileName = Path.Combine(outputPath, fileName);
                    System.IO.FileStream fs;
                    StreamWriter sw;
                    fs = new System.IO.FileStream(fullFileName, System.IO.FileMode.Append, System.IO.FileAccess.Write, FileShare.Read);
                    sw = new StreamWriter(fs, System.Text.Encoding.Default);
                    sw.WriteLine(DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss:fff") + MachineDataDefine.msg + ":" + " - " + message + "");
                    sw.Close();
                    fs.Close();
                }
            }
            catch { }
        }

        /// <summary>
        /// 记录跨线程访问控件日志
        /// </summary>
        /// <param name="message"></param>
        /// <param name="index"></param>
        public static void SaveButonLog(string message)
        {
            try
            {
                lock (locker)
                {
                    string fileName;
                    fileName = string.Format("hour_{0}.txt", DateTime.Now.ToString("HH"));

                    string outputPath = @"D:\DATA\跨线程访问控件\";

                    outputPath += @"\" + DateTime.Now.ToString("yyyyMMdd");

                    if (!Directory.Exists(outputPath))
                    {
                        Directory.CreateDirectory(outputPath);
                    }
                    string fullFileName = Path.Combine(outputPath, fileName);
                    System.IO.FileStream fs;
                    StreamWriter sw;
                    fs = new System.IO.FileStream(fullFileName, System.IO.FileMode.Append, System.IO.FileAccess.Write, FileShare.Read);
                    sw = new StreamWriter(fs, System.Text.Encoding.Default);
                    sw.WriteLine(DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss:fff")  + ":" + message + "");
                    sw.Close();
                    fs.Close();
                }
            }
            catch { }
        }
        /// <summary>
        /// 记录创建百分比速率表参数
        /// </summary>
        /// <param name="message"></param>
        public static void LogPercentageDatabase(string FileName, string message)
        {
            try
            {
                string fileName, outputPath;
                fileName = string.Format("{0}.csv", DateTime.Now.ToString("yyyy_MM_dd") + "_" + DateTime.Now.ToString("HH") + "_" + FileName); // 2022_11_22_1_1
                outputPath = @"D:\DATA\百分比速率表";
                if (!Directory.Exists(outputPath))
                {
                    Directory.CreateDirectory(outputPath);
                }

                string fullFileName = Path.Combine(outputPath, fileName);
                System.IO.FileStream fs;

                StreamWriter sw;
                string str = message;
                if (!File.Exists(fullFileName))
                {
                    fs = new System.IO.FileStream(fullFileName, System.IO.FileMode.Append, System.IO.FileAccess.Write, FileShare.Read);
                    sw = new StreamWriter(fs, System.Text.Encoding.Default);
                    sw.WriteLine("出胶时间s,比例,速度");
                    sw.WriteLine(str);
                    sw.Close();
                    fs.Close();
                }
                else
                {
                    fs = new System.IO.FileStream(fullFileName, System.IO.FileMode.Append, System.IO.FileAccess.Write, FileShare.Read);
                    sw = new StreamWriter(fs, System.Text.Encoding.Default);
                    sw.WriteLine(str);
                    sw.Close();
                    fs.Close();
                }
            }
            catch
            {
            }
        }

        /// <summary>
        /// 记录偏移值以及相应补偿值LOG
        /// </summary>
        /// <param name="message"></param>
        /// <param name="index"></param>
        public static void SaveCDDOffsetLog(string message)
        {
            try
            {
                lock (locker)
                {
                    string fileName;
                    fileName = string.Format("hour_{0}.txt", DateTime.Now.ToString("HH"));

                    string outputPath = @"D:\DATA\CCD_Offset Log\";

                    outputPath += @"\" + DateTime.Now.ToString("yyyyMMdd");

                    if (!Directory.Exists(outputPath))
                    {
                        Directory.CreateDirectory(outputPath);
                    }
                    string fullFileName = Path.Combine(outputPath, fileName);
                    System.IO.FileStream fs;
                    StreamWriter sw;
                    //if (!File.Exists(fullFileName))
                    //{
                    fs = new System.IO.FileStream(fullFileName, System.IO.FileMode.Append, System.IO.FileAccess.Write, FileShare.Read);
                    sw = new StreamWriter(fs, System.Text.Encoding.Default);
                    sw.WriteLine(DateTime.Now.ToString("HH:mm:ss") + "   " + message);
                    sw.Close();
                    fs.Close();
                }
            }
            catch { }
        }

        /// <summary>
        /// 创建百分比速率
        /// </summary>
        /// <param name="FileName"></param>
        /// <param name="message"></param>
        public static void PercentageDatabase(string FileName, string Header, string message)
        {
            try
            {

                string fileName = string.Format("{0}.csv", FileName); // 1_1
                String strPath = Directory.GetCurrentDirectory();
                String strNowPath = strPath.Replace("\\Cowain_AutoMotion\\bin\\x64\\Debug", "");
                String outputPath = strNowPath + "\\DataBaseData";

                if (!Directory.Exists(outputPath))
                {
                    Directory.CreateDirectory(outputPath);
                }

                string fullFileName = Path.Combine(outputPath, fileName);
                FileStream fs;
                StreamWriter sw;
                string str = message;
                if (!File.Exists(fullFileName))
                {
                    fs = new System.IO.FileStream(fullFileName, System.IO.FileMode.Append, System.IO.FileAccess.Write, FileShare.Read);
                    sw = new StreamWriter(fs, System.Text.Encoding.Default);
                    sw.WriteLine(Header);
                    sw.WriteLine(str);
                    sw.Close();
                    fs.Close();
                }
                else
                {
                    fs = new System.IO.FileStream(fullFileName, System.IO.FileMode.Append, System.IO.FileAccess.Write, FileShare.Read);
                    sw = new StreamWriter(fs, System.Text.Encoding.Default);
                    sw.WriteLine(str);
                    sw.Close();
                    fs.Close();
                }
            }
            catch (Exception ex)
            {


            }
        }

        public static void SaveLinkMachineLog(string message)
        {
            try
            {
                lock (locke)
                {
                    string fileName;
                    fileName = string.Format("hour_{0}.txt", DateTime.Now.ToString("HH"));

                    string outputPath = @"D:\DATA\串机 Log\";

                    outputPath += @"\" + DateTime.Now.ToString("yyyyMMdd");

                    if (!Directory.Exists(outputPath))
                    {
                        Directory.CreateDirectory(outputPath);
                    }
                    string fullFileName = Path.Combine(outputPath, fileName);
                    System.IO.FileStream fs;
                    StreamWriter sw;
                    //if (!File.Exists(fullFileName))
                    //{
                    fs = new System.IO.FileStream(fullFileName, System.IO.FileMode.Append, System.IO.FileAccess.Write, FileShare.Read);
                    sw = new StreamWriter(fs, System.Text.Encoding.Default);
                    sw.WriteLine(DateTime.Now.ToString() + ":" + message + "");
                    sw.Close();
                    fs.Close();
                }
            }
            catch { }
        }

        /// <summary>
        /// 串机信息记录
        /// </summary>
        /// <param name="message"></param>
        /// <param name="index"></param>
        public static void SaveConnetLog(string message)
        {
            try
            {
                string fileName;
                fileName = string.Format("{0}.txt", DateTime.Now.ToString("yyyy_MM_dd"));
                string outputPath = @"D:\DATA\串机记录\";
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
                    sw.WriteLine(DateTime.Now.ToString("HH:mm:ss") + "   " + message);
                    sw.Close();
                    fs.Close();

                }
                else
                {
                    fs = new System.IO.FileStream(fullFileName, System.IO.FileMode.Append, System.IO.FileAccess.Write, FileShare.Read);
                    //StreamWriter sw = new StreamWriter(fs, System.Text.Encoding.Default);
                    sw = new StreamWriter(fs, System.Text.Encoding.Default);
                    sw.WriteLine(DateTime.Now.ToString("HH:mm:ss") + "   " + message);
                    sw.Close();
                    fs.Close();
                }

            }
            catch
            {


            }
        }
        /// <summary>
        /// 串机上传信息
        /// </summary>
        /// <param name="message"></param>
        public static void SaveUpMahineStateToMes(string message)
        {
            try
            {
                string fileName;
                fileName = string.Format("hour_{0}.txt", DateTime.Now.ToString("HH"));
                string outputPath = @"D:\MES State Log\上传流程Log";
                outputPath += @"\" + DateTime.Now.ToString("yyyyMMdd");
                if (!Directory.Exists(outputPath))
                {
                    Directory.CreateDirectory(outputPath);
                }
                string fullFileName = Path.Combine(outputPath, fileName);
                System.IO.FileStream fs;
                StreamWriter sw;
                if (!File.Exists(fullFileName))
                {
                    fs = new System.IO.FileStream(fullFileName, System.IO.FileMode.Append, System.IO.FileAccess.Write, FileShare.Read);
                    sw = new StreamWriter(fs, System.Text.Encoding.Default);
                    sw.WriteLine(DateTime.Now.ToString("HH:mm:ss") + "   " + message);
                    sw.Close();
                    fs.Close();

                }
                else
                {
                    fs = new System.IO.FileStream(fullFileName, System.IO.FileMode.Append, System.IO.FileAccess.Write, FileShare.Read);
                    sw = new StreamWriter(fs, System.Text.Encoding.Default);
                    sw.WriteLine(DateTime.Now.ToString("HH:mm:ss") + "   " + message);
                    sw.Close();
                    fs.Close();
                }

            }
            catch{}
        }
        public static void SaveMySqlErrLog(string message)
        {
            try
            {
                string fileName;
                fileName = string.Format("{0}.txt", DateTime.Now.ToString("yyyy_MM_dd"));
                string outputPath = @"D:\DATA\串机记录\MySqlErr\";
                if (!Directory.Exists(outputPath))
                {
                    Directory.CreateDirectory(outputPath);
                }
                string fullFileName = Path.Combine(outputPath, fileName);
                System.IO.FileStream fs;
                StreamWriter sw;
                if (!File.Exists(fullFileName))
                {
                    fs = new System.IO.FileStream(fullFileName, System.IO.FileMode.Append, System.IO.FileAccess.Write, FileShare.Read);
                    sw = new StreamWriter(fs, System.Text.Encoding.Default);
                    sw.WriteLine(DateTime.Now.ToString("HH:mm:ss") + "   " + message);
                    sw.Close();
                    fs.Close();

                }
                else
                {
                    fs = new System.IO.FileStream(fullFileName, System.IO.FileMode.Append, System.IO.FileAccess.Write, FileShare.Read);
                    sw = new StreamWriter(fs, System.Text.Encoding.Default);
                    sw.WriteLine(DateTime.Now.ToString("HH:mm:ss") + "   " + message);
                    sw.Close();
                    fs.Close();
                }

            }
            catch
            {


            }
        }
        static object locke = new object();
        // 假设这是你记录日志的方法
        public static void SaveHoldCacheLog(string message)
        {
            try
            {
                lock (locke)
                {
                    string fileName;
                    fileName = string.Format("hour_{0}.txt", DateTime.Now.ToString("HH"));

                    string outputPath = @"D:\DATA\HoldCache Log\";

                    outputPath += @"\" + DateTime.Now.ToString("yyyyMMdd");

                    if (!Directory.Exists(outputPath))
                    {
                        Directory.CreateDirectory(outputPath);
                    }
                    string fullFileName = Path.Combine(outputPath, fileName);
                    System.IO.FileStream fs;
                    StreamWriter sw;
                    fs = new System.IO.FileStream(fullFileName, System.IO.FileMode.Append, System.IO.FileAccess.Write, FileShare.Read);
                    sw = new StreamWriter(fs, System.Text.Encoding.Default);
                    sw.WriteLine( message + "");
                    sw.Close();
                    fs.Close();
                }
            }
            catch { }
        }
    }

    public class MessageQueue
    {
        /// <summary>
        /// log信息入队(包含了内容，索引，等级)
        /// </summary>
        private ConcurrentQueue<MessageEventArgs> ListQueue = new ConcurrentQueue<MessageEventArgs>();

        /// <summary>
        /// frm_Auto中显示log的RichTextBox控件集合
        /// </summary>
        List<RichTextBox> txtShow = new List<RichTextBox>();

        /// <summary>
        /// 记录某窗体LOG行数
        /// </summary>
        int messageCount = 0;

        /// <summary>
        /// 集合中LOG对象出队
        /// </summary>
        MessageEventArgs messageEventArgs = null;
        /// <summary>
        /// 信息出队是否成功
        /// </summary>
        bool isResult = false;

        /// <summary>
        /// 为了log的入队和出队顺序不冲突
        /// </summary>
        object locker = new object();
        /// <summary>
        /// 为了log的入队和出队顺序不冲突
        /// </summary>
        object locker1 = new object();
        Thread th;
        Func<RichTextBox, MessageEventArgs, bool> showMessage;

        /// <summary>
        /// 构造函数(刷新log窗体赋值,func委托方法赋值，开启刷LOG线程)
        /// </summary>
        /// <param name="txtShow"> frm_Auto窗体中的RichTexBox控件</param>
        public MessageQueue(List<RichTextBox> txtShow)
        {
            showMessage = ShowMessage;
            this.txtShow = txtShow;
            th = new Thread(UIDoWork);
            th.Priority = ThreadPriority.Lowest;
            th.IsBackground = true;
            th.Start();
        }

        /// <summary>
        /// 线程(log信息出队，窗体显示和记录text文本)
        /// </summary>
        void UIDoWork()
        {
            while (true)
            {
                try
                {
                    if (MachineDataDefine.IsFormChanging == false)
                    {
                        isResult = false;
                        lock (locker)
                        {
                            isResult = ListQueue.TryDequeue(out messageEventArgs); //内容出队
                        }
                        if (isResult)
                        {
                            MessageEventArgs messageTemp = messageEventArgs;
                            SaveRunnerLog(messageTemp.Message, messageTemp.Settingindex); //存储log文本

                            //if (txtShow[messageTemp.Settingindex].InvokeRequired)  //窗体控件显示log
                            //{
                            //    txtShow[messageTemp.Settingindex].BeginInvoke(showMessage, txtShow[messageTemp.Settingindex], messageTemp);
                            //}
                            //else
                            //{
                            //    ShowMessage(txtShow[messageTemp.Settingindex], messageTemp);
                            //}
                        }
                    }
                }
                catch {}
                Thread.Sleep(100);
            }
        }

        /// <summary>
        /// 进行等级颜色划分，并显示LOG
        /// </summary>
        /// <param name="txtShow">RichTextBox对象</param>
        /// <param name="messageEventArgs">log的信息，等级</param>
        /// <returns></returns>
        private bool ShowMessage(RichTextBox txtShow, MessageEventArgs messageEventArgs)
        {
            try
            {
                if (messageEventArgs.Message != string.Empty)
                {
                    #region 等级划分，显示log
                    if (messageEventArgs.showLogLevel == LogLevel.Alarm) //报警：红色
                    {
                        txtShow.SelectionStart = txtShow.Text.Length;//设置插入符位置为文本框末
                        txtShow.SelectionColor = Color.Red;
                        txtShow.AppendText(messageEventArgs.Message);
                        txtShow.SelectionColor = Color.Black;
                    }
                    else if (messageEventArgs.showLogLevel == LogLevel.Hint) //警告或提醒：橘色
                    {
                        txtShow.SelectionStart = txtShow.Text.Length;//设置插入符位置为文本框末
                        txtShow.SelectionColor = Color.Orange;
                        txtShow.AppendText(messageEventArgs.Message);
                        txtShow.SelectionColor = Color.Black;
                    }
                    else //常规信息 ：黑色
                    {
                        txtShow.AppendText(messageEventArgs.Message);
                    }
                    #endregion

                    #region 超过1000行，就移除前500行
                    messageCount++;

                    if (messageCount > 1000)
                    {
                        string[] lines = txtShow.Lines;
                        List<string> a = lines.ToList();
                        a.RemoveRange(0, 500);
                        txtShow.Lines = a.ToArray();
                        messageCount = 500;
                    }
                    #endregion

                    txtShow.ScrollToCaret();
                }

                messageEventArgs = null;
                return true;
            }
            catch (Exception /*ex*/)
            {
                return true;
            }
        }

        /// <summary>
        /// 将log信息入队
        /// </summary>
        /// <param name="e"></param>
        public void ShowMessage(MessageEventArgs e)
        {
            lock (locker)
            {
                ListQueue.Enqueue(e);
            }
        }

        /// <summary>
        /// 记录运行log(左右流道，左右点胶，前后排胶，归零，主要信息)
        /// </summary>
        /// <param name="message"></param>
        /// <param name="index"></param>
        public void SaveRunnerLog(string message, int index)
        {
            try
            {
                string fileName;
                FileStream fs;
                StreamWriter sw;
                fileName = string.Format("{0}.txt", DateTime.Now.ToString("yyyy_MM_dd"));
                string outputPath = @"D:\DATA\正常运行Log\" + ((MachineStation)index).ToString();
                if (!Directory.Exists(outputPath))
                    Directory.CreateDirectory(outputPath);

                string fullFileName = Path.Combine(outputPath, fileName);

                fs = new FileStream(fullFileName, FileMode.Append, FileAccess.Write, FileShare.Read);
                sw = new StreamWriter(fs, Encoding.Default);
                sw.WriteLine(message);
                sw.Close();
                fs.Close();
            }
            catch{}
        }


       
    }
    public class MessageEventArgs : EventArgs
    {
        /// <summary>
        /// 信息
        /// </summary>
        public readonly string Message;
        /// <summary>
        /// 存储等级
        /// </summary>
        public readonly Level level;
        /// <summary>
        /// 显示控件的索引
        /// </summary>
        public int Settingindex;
        /// <summary>
        /// 显示等级
        /// </summary>
        public LogLevel showLogLevel;
        public MessageEventArgs(Level level, string message)
        {
            this.Message = message;
            this.level = level;
            Settingindex = 0;
        }
        public MessageEventArgs(Level level, string message, int settingindex)
        {
            this.Message = message;
            this.level = level;
            Settingindex = settingindex;
        }
        /// <summary>
        /// 构造函数(对信息，索引，级别进行赋值)
        /// </summary>
        /// <param name="message">信息</param>
        /// <param name="settingindex">控件在数组中的索引</param>
        /// <param name="logLevel">显示等级</param>
        public MessageEventArgs(string message, int settingindex, LogLevel logLevel)
        {
            this.Message = message;
            showLogLevel = logLevel;
            Settingindex = settingindex;
        }
        public MessageEventArgs(string message)
        {
            this.Message = message;

            Settingindex = 0;
        }
    }

}
