using lixun_upload_HIVE.Models;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http.Headers;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using DevExpress.XtraPrinting;
using System.Diagnostics;
using System.Net.Cache;
using Cowain_AutoMotion.Flow;
using Cowain_Machine;
using static Cowain_AutoDispenser.MESAndHIVE.Flow.HIVE.HIVEFlow_Merge;
using DevExpress.Charts.Native;
//using DevExpress.Utils.OAuth;
using Cowain_AutoMotion.Flow.Hive;
using Cowain_AutoMotion;
using DevExpress.Utils.VisualEffects;

namespace Cowain_AutoDispenser.MESAndHIVE
{
    /// <summary>
    /// 请求工具类
    /// </summary>
    public class RequestTool
    {
        //上一次HIVE发送状态
        public static string PreviousState = "1";

        /// <summary>
        /// 每新增一种请求方法,需要新增对应的请求类型
        /// </summary>
        public enum 请求类型
        {
            JSONFile请求,
            JSON请求,
            URL请求,
            HIVEDATA请求,
            Multipart请求,
            GTK上传图片请求
        }

        /// <summary>
        /// 发送请求(上传图片)
        /// Post请求 上下文类型:application/json 请求头类型:text/html, application/xhtml+xml, */*
        /// </summary>
        /// <param name="requestInfo">请求信息</param>
        /// <returns>重新返回结果信息,通过结果信息获取是否请求成功</returns>
        public static RequestInfo SendPostRequestByJsonFile(RequestInfo requestInfo, string dataStr = null)
        {
            try
            {
                if (dataStr == null)
                {
                    //1 格式化上传数据
                    requestInfo.formatDataStr();
                }
                else
                {
                    requestInfo.afterFormattingDataStr = dataStr;
                }
                //输出日志
                if (requestInfo.name == "上传产品图片")
                {
                    string imgpath = "";
                    requestInfo.parameters.TryGetValue("文件名", out imgpath);
                    SaveDateMes(DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss:fff") + " " + requestInfo.name + " 请求地址:" + requestInfo.url + "\t开始MES上传图片" + imgpath);
                }
                else
                {
                    SaveDateMes(DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss:fff") + " " + requestInfo.name + " 请求地址:" + requestInfo.url + "\n请求数据:\n" + requestInfo.afterFormattingDataStr);
                }

                //2 执行上传请求
                var Web = (HttpWebRequest)WebRequest.Create(requestInfo.url);
                //超时时间设置为10秒
                Web.Timeout = 10000;
                //使用实际参数替换后的格式化数据作为上传数据
                byte[] data = Encoding.UTF8.GetBytes(requestInfo.afterFormattingDataStr);
                Web.ContentLength = data.Length;
                Web.Method = "POST";
                Web.Accept = "text/html, application/xhtml+xml, */*";
                Web.ContentType = "application/json";
                using (var stream = Web.GetRequestStream())
                {
                    stream.Write(data, 0, data.Length);
                }

                //3 获取接口响应
                var Res = (HttpWebResponse)Web.GetResponse();
                using (StreamReader sr = new StreamReader(Res.GetResponseStream(), Encoding.UTF8))
                {
                    //更新结果
                    requestInfo.returnData = sr.ReadToEnd();
                    //设置请求结果为 请求成功
                    requestInfo.status = true;

                    //输出日志
                    //Console.WriteLine(DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss:fff") + " " + requestInfo.name + " 接受数据:" + requestInfo.returnData);
                    SaveDateMes(DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss:fff") + " " + requestInfo.name + " 接受数据:" + requestInfo.returnData);
                }
            }
            catch (Exception ex)
            {
                requestInfo.errorInfo = "信息:" + ex.Message;
                //设置请求结果为 请求失败
                requestInfo.status = false;

                //输出日志
                //Console.WriteLine(DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss:fff") + " " + requestInfo.name + " 请求异常,信息:" + ex.Message);
                SaveDateMes(DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss:fff") + " " + requestInfo.name + " 接受数据:" + requestInfo.returnData);
            }
            //最后重新返回请求信息
            return requestInfo;
        }

        /// <summary>
        /// 发送请求
        /// Post请求 上下文类型:application/json
        /// </summary>
        /// <param name="requestInfo">请求信息</param>
        /// <returns>重新返回结果信息,通过结果信息获取是否请求成功</returns>
        public static RequestInfo SendPostRequestByJson(RequestInfo requestInfo,string dataStr = null)
        {
            try
            {
                if (dataStr == null)
                {
                    //1 格式化上传数据
                    requestInfo.formatDataStr();
                }
                else
                {
                    requestInfo.afterFormattingDataStr = dataStr;
                }

                if (requestInfo.name == "串机上传机台状态"|| requestInfo.name == "获取WIP数量"|| requestInfo.name== "串机获取机台状态")
                {
                    SaveDateMesState(DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss:fff") + " " + requestInfo.name + " 请求地址:" + requestInfo.url + "\n请求数据:\n" + requestInfo.afterFormattingDataStr);
                }
                else
                    SaveDateMes(DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss:fff") + " " + requestInfo.name + " 请求地址:" + requestInfo.url + "\n请求数据:\n" + requestInfo.afterFormattingDataStr);

                //2 执行上传请求
                var Web = (HttpWebRequest)WebRequest.Create(requestInfo.url);
                //超时时间设置为3秒
                Web.Timeout = 3000;
                //使用实际参数替换后的格式化数据作为上传数据
                byte[] data = Encoding.UTF8.GetBytes(requestInfo.afterFormattingDataStr);
                Web.Method = "POST";
                Web.ContentType = "application/json";
                Web.ContentLength = data.Length;
                using (var stream = Web.GetRequestStream())
                {
                    stream.Write(data, 0, data.Length);
                }

                //3 获取接口响应
                var Res = (HttpWebResponse)Web.GetResponse();
                using (StreamReader sr = new StreamReader(Res.GetResponseStream(), Encoding.UTF8))
                {
                    //更新结果
                    requestInfo.returnData = sr.ReadToEnd();
                    //设置请求结果为 请求成功
                    requestInfo.status = true;

                    //输出日志
                    //Console.WriteLine(DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss:fff") + " " + requestInfo.name + " 接受数据:" + requestInfo.returnData);
                    if (requestInfo.name == "串机上传机台状态" || requestInfo.name == "获取WIP数量" || requestInfo.name == "串机获取机台状态")
                    {
                        SaveDateMesState(DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss:fff") + " " + requestInfo.name + " 接受数据:" + requestInfo.returnData);
                    }
                    else
                        SaveDateMes(DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss:fff") + " " + requestInfo.name + " 接受数据:" + requestInfo.returnData);
                }
            }
            catch (Exception ex)
            {
                requestInfo.errorInfo =  "信息:"+ex.Message;
                //设置请求结果为 请求失败
                requestInfo.status = false;

                //输出日志
                //Console.WriteLine(DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss:fff") + " " + requestInfo.name + " 请求异常,信息:" + ex.Message);
                SaveDateMes(DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss:fff") + " " + requestInfo.name + " 接受数据:" + requestInfo.returnData);
            }
            //最后重新返回请求信息
            return requestInfo;
        }

        /// <summary>
        /// 发送请求
        /// Post请求 请求头类型:application/x-www-form-urlencoded
        /// </summary>
        /// <param name="requestInfo">请求信息</param>
        /// <returns>重新返回结果信息,通过结果信息获取是否请求成功</returns>
        public static RequestInfo SendPostRequestByURL(RequestInfo requestInfo, string dataStr = null)
        {
            try
            {
                if (dataStr == null)
                {
                    //1 格式化上传数据
                    requestInfo.formatDataStr();
                }
                else
                {
                    requestInfo.afterFormattingDataStr = dataStr;
                }

                //输出日志
                SaveDateMes(DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss:fff") + " " + requestInfo.name + " 请求地址:" + requestInfo.url + "\n请求数据:\n" + requestInfo.afterFormattingDataStr);

                //2 执行上传请求
                var Web = (HttpWebRequest)WebRequest.Create(requestInfo.url);
                //超时时间设置为3秒
                Web.Timeout = 3000;
                //使用实际参数替换后的格式化数据作为上传数据
                byte[] data = Encoding.UTF8.GetBytes(requestInfo.afterFormattingDataStr);
                Web.Method = "POST";
                Web.ContentType = "application/x-www-form-urlencoded";
                Web.ContentLength = data.Length;
                using (var stream = Web.GetRequestStream())
                {
                    stream.Write(data, 0, data.Length);
                }

                //3 获取接口响应
                var Res = (HttpWebResponse)Web.GetResponse();
                using (StreamReader sr = new StreamReader(Res.GetResponseStream(), Encoding.UTF8))
                {
                    //更新结果
                    requestInfo.returnData = sr.ReadToEnd();
                    //设置请求结果为 请求成功
                    requestInfo.status = true;

                    //输出日志
                    SaveDateMes(DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss:fff") + " " + requestInfo.name + " 接受数据:" + requestInfo.returnData);
                }
            }
            catch (Exception ex)
            {
                requestInfo.errorInfo = "信息:" + ex.Message;
                //设置请求结果为 请求失败
                requestInfo.status = false;

                //输出日志
                SaveDateMes(DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss:fff") + " " + requestInfo.name + " 接受数据:" + requestInfo.returnData);
            }
            //最后重新返回请求信息
            return requestInfo;
        }

        /// <summary>
        /// 发送HIVE数据请求,适用于HIVEData
        /// Post请求
        /// </summary>
        /// <param name="requestInfo">请求信息</param>
        /// <param name="filePaths">用于上传的文件路径</param>
        /// <returns>重新返回结果信息,通过结果信息获取是否请求成功</returns>
        public static RequestInfo SendPostRequestByHiveData(RequestInfo requestInfo, List<string> filePaths, string dataStr = null)
        {
            try
            {
                if (dataStr == null)
                {
                    //1 格式化上传数据
                    requestInfo.formatDataStr();
                }
                else
                {
                    requestInfo.afterFormattingDataStr = dataStr;
                }

                ////如果开启远程模式，继续写出远程模式日志
                if (requestInfo.parameters["远程模式"] == "true")
                {
                    requestInfo.afterFormattingDataStr = requestInfo.afterFormattingDataStr.Replace("\r\n", "");
                    Remote.RemoteInstance.SaveDateRemote( requestInfo.afterFormattingDataStr, Remote.RemoteLogType.MachineData);
                    requestInfo.status = true;
                    return requestInfo;
                }

                //输出日志
                SaveDateHIVE(DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss:fff") + " " + requestInfo.name + " 请求地址:" + requestInfo.url + "\n请求数据:\n" + requestInfo.afterFormattingDataStr, HiveLogType.MachineData);

                //创建用于上传的表单数据
                var requestContent = new MultipartFormDataContent(DateTime.Now.Ticks.ToString("X"));

                //组合上传文件
                if(filePaths != null)
                { 
                    for (var index = 0; index < filePaths.Count; index++)
                    {
                        var filePath = filePaths[index];

                        var fileName = Path.GetFileName(filePath);

                        var fileContent = new ByteArrayContent(File.ReadAllBytes(filePath));

                        fileContent.Headers.ContentDisposition = new ContentDispositionHeaderValue("form-data")
                        {
                            FileName = fileName,
                            Name = "file" + (index + 1)
                        };
                        //追加上传文件
                        requestContent.Add(fileContent);
                    }
                }

                var stringContent = new StringContent(requestInfo.afterFormattingDataStr, Encoding.UTF8, "application/json");

                stringContent.Headers.ContentDisposition =
                    new ContentDispositionHeaderValue("form-data")
                    {
                        Name = "jsondata"
                    };

                requestContent.Add(stringContent);

                HttpRequestMessage _request = new HttpRequestMessage(HttpMethod.Post, requestInfo.url);
                _request.Content = requestContent;

                HttpClient _client = new HttpClient();
                var response = _client.SendAsync(_request).Result;
                var resStr = response.Content.ReadAsStringAsync().Result;
                // 更新结果
                requestInfo.returnData = resStr;
                //设置请求结果为 请求成功
                requestInfo.status = true;

                //输出日志
                SaveDateHIVE(DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss:fff") + " " + requestInfo.name + " 接受数据:" + requestInfo.returnData, HiveLogType.MachineData);

            }
            catch (Exception ex)
            {
                requestInfo.errorInfo = "信息:" + ex.Message;
                //设置请求结果为 请求失败
                requestInfo.status = false;

                //输出日志
                SaveDateHIVE(DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss:fff") + " " + requestInfo.name + " 请求异常,信息:" + ex.Message, HiveLogType.MachineData);
            }
            return requestInfo;
        }

        /// <summary>
        /// 发送请求,适用于HIVE相关请求
        /// Post请求 请求头类型:multipart/form-data
        /// </summary>
        /// <param name="requestInfo">请求信息</param>
        /// <returns>重新返回结果信息,通过结果信息获取是否请求成功</returns>
        public static RequestInfo SendPostRequestByMultipart(RequestInfo requestInfo, string dataStr = null)
        {
            try
            {
                if (dataStr == null)
                {
                    //1 格式化上传数据
                    LogAuto.SaveHiveMachineLog("开始格式化上传数据");
                    requestInfo.formatDataStr();
                    LogAuto.SaveHiveMachineLog("完成格式化上传数据");
                }
                else
                {
                    requestInfo.afterFormattingDataStr = dataStr;
                }

                //如果开启远程模式，继续写出远程模式日志
                if (requestInfo.parameters["远程模式"] == "true")
                {
                    requestInfo.afterFormattingDataStr = requestInfo.afterFormattingDataStr.Replace("\r\n", "");
                    Remote.RemoteInstance.SaveDateRemote(requestInfo.afterFormattingDataStr, JudgeRemoteHiveLogType(requestInfo));
                    requestInfo.status = true;
                    return requestInfo;
                }
                else
                {
                    LogAuto.SaveHiveMachineLog("开始保存上传数据");
                    SaveDateHIVE(DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss:fff") + " " + requestInfo.name + " 请求地址:" + requestInfo.url + "\n请求数据:\n" + requestInfo.afterFormattingDataStr, JudegeHiveLogType(requestInfo));
                }

                //2 执行上传请求
                var Web = (HttpWebRequest)WebRequest.Create(requestInfo.url);
                //超时时间设置为3秒
                Web.Timeout = 3000;
                //使用实际参数替换后的格式化数据作为上传数据
                byte[] data = Encoding.UTF8.GetBytes(requestInfo.afterFormattingDataStr);
                Web.Method = "POST";
                Web.ContentType = "multipart/form-data";
                Web.ContentLength = data.Length;
                using (var stream = Web.GetRequestStream())
                {
                    stream.Write(data, 0, data.Length);
                }

                //3 获取接口响应
                var Res = (HttpWebResponse)Web.GetResponse();
                using (StreamReader sr = new StreamReader(Res.GetResponseStream(), Encoding.UTF8))
                {
                    //更新结果
                    requestInfo.returnData = sr.ReadToEnd();
                    //设置请求结果为 请求成功
                    requestInfo.status = true;
                    //输出日志
                    LogAuto.SaveHiveMachineLog("完成保存上传数据");
                    SaveDateHIVE(DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss:fff") + " " + requestInfo.name + " 接受数据:" + requestInfo.returnData, JudegeHiveLogType(requestInfo));
                }
            }
            catch (Exception ex)
            {
                requestInfo.errorInfo = "信息:" + ex.Message;
                //设置请求结果为 请求失败
                requestInfo.status = false;
                //输出日志
                SaveDateHIVE(DateTime.Now.ToString("yyyy-Mm-dd hh:mm:ss:fff") + " " + requestInfo.name + " 请求异常,信息:" + ex.Message, JudegeHiveLogType(requestInfo));
            }
            //最后重新返回请求信息
            return requestInfo;
        }

        /// <summary>
        /// 发送请求,适用于GTK上传图片相关请求
        /// Post请求 请求头类型:multipart/form-data
        /// </summary>
        /// <param name="requestInfo">请求信息</param>
        /// <returns>重新返回结果信息,通过结果信息获取是否请求成功</returns>
        public static RequestInfo SendPostRequestByGTKUploadImg(RequestInfo requestInfo, List<string> filePaths, int sendCount)
        {
            try
            {
                //1 格式化上传数据
                string url = requestInfo.url;

                foreach (var key in requestInfo.parameters.Keys)
                {
                    //替换URL内的参数
                    url = url.Replace(key, requestInfo.parameters[key]);
                }

                //输出日志
                SaveDateMes(DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss:fff") + " " + requestInfo.name +
                    " 请求地址:" + requestInfo.url + "\n第" + sendCount + "次请求参数:" + filePaths.Count + "个文件" + $"\r\n{url}");

                //创建用于上传的表单数据
                var requestContent = new MultipartFormDataContent();

                //组合上传文件
                if (filePaths != null)
                {
                    for (var index = 0; index < filePaths.Count; index++)
                    {
                        var filePath = filePaths[index];

                        var fileName = Path.GetFileName(filePath);

                        var fileContent = new ByteArrayContent(File.ReadAllBytes(filePath));

                        fileContent.Headers.ContentDisposition = new ContentDispositionHeaderValue("form-data")
                        {
                            Name = "imgList",
                            FileName = fileName

                        };

                        fileContent.Headers.ContentType = new System.Net.Http.Headers.MediaTypeHeaderValue("application/octet-stream");

                        //追加上传文件
                        requestContent.Add(fileContent);
                    }
                }

                HttpRequestMessage _request = new HttpRequestMessage(HttpMethod.Post, url);
                _request.Content = requestContent;

                HttpClient _client = new HttpClient();
                _client.Timeout = new TimeSpan(0, 0, 4);
                var response = _client.SendAsync(_request).Result;
                var resStr = response.Content.ReadAsStringAsync().Result;
                // 更新结果
                requestInfo.returnData = resStr;
                //设置请求结果为 请求成功
                requestInfo.status = true;
                //输出日志
                SaveDateMes(DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss:fff") + " " + requestInfo.name + " 接受数据:" + requestInfo.returnData);

            }
            catch (Exception ex)
            {
                requestInfo.errorInfo = "信息:" + ex.Message;
                //设置请求结果为 请求失败
                requestInfo.status = false;
                //输出日志
                SaveDateMes(DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss:fff") + " " + requestInfo.name + " 请求异常,信息:" + ex.ToString());
            }

            return requestInfo;
        }

        private static object Meslocker = new object();
        //写MES日志
        public static void SaveDateMes(string result)
        {
            lock(Meslocker)
            {
                try
                {
                    string fileName;
                    fileName = string.Format("{0}.txt", DateTime.Now.ToString("yyyy_MM_dd"));
                    string outputPath = @"D:\MES Log";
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
                        sw.WriteLine(DateTime.Now.ToString("HH:mm:ss:fff") + "__" + result);
                        sw.Close();
                        fs.Close();

                    }
                    else
                    {
                        fs = new System.IO.FileStream(fullFileName, System.IO.FileMode.Append, System.IO.FileAccess.Write, FileShare.Read);
                        sw = new StreamWriter(fs, System.Text.Encoding.Default);
                        sw.WriteLine(DateTime.Now.ToString("HH:mm:ss:fff") + "__" + result);
                        sw.Close();
                        fs.Close();
                    }
                }
                catch
                {
                }
            }
        }
        public static void SaveDateMesState(string result)
        {
            try
            {
                string fileName;
                fileName = string.Format("hour_{0}.txt", DateTime.Now.ToString("HH"));
                string outputPath = @"D:\MES State Log\";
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
                    sw.WriteLine(DateTime.Now.ToString("HH:mm:ss:fff") + "__" + result);
                    sw.Close();
                    fs.Close();

                }
                else
                {
                    fs = new System.IO.FileStream(fullFileName, System.IO.FileMode.Append, System.IO.FileAccess.Write, FileShare.Read);
                    sw = new StreamWriter(fs, System.Text.Encoding.Default);
                    sw.WriteLine(DateTime.Now.ToString("HH:mm:ss:fff") + "__" + result);
                    sw.Close();
                    fs.Close();
                }
            }
            catch
            {


            }
        }

        private static object locker = new object();
        /// <summary>
        /// 写HIVE日志
        /// </summary>
        /// <param name="result"></param>
        /// <param name="type"></param>
        public static void SaveDateHIVE(string result, HiveLogType type)
        {
            try
            {
                lock (locker)
                {
                    string fileName = "";
                    //if (type == HiveLogType.MachineState)
                    //{
                    //    fileName = string.Format("{0}.txt", DateTime.Now.ToString("yyyyMMdd"));
                    //}
                    //else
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
                    //if (type == HiveLogType.MachineState)
                    //{
                    //}
                    //else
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
                        sw.WriteLine(result + "");
                        sw.Close();
                        fs.Close();
                    }
                    else
                    {
                        fs = new System.IO.FileStream(fullFileName, System.IO.FileMode.Append, System.IO.FileAccess.Write, FileShare.Read);
                        //StreamWriter sw = new StreamWriter(fs, System.Text.Encoding.Default);
                        sw = new StreamWriter(fs, System.Text.Encoding.Default);
                        sw.WriteLine(result + "");
                        sw.Close();
                        fs.Close();
                    }
                }
            }
            catch { }
        }

        /// <summary>
        /// 判断hiveLogType
        /// </summary>
        /// <returns></returns>
        public static Remote.RemoteLogType JudgeRemoteHiveLogType(RequestInfo requestInfo)
        {
            if(requestInfo.name.Contains("MachineState"))
            {
                return Remote.RemoteLogType.MachineState;
            }
            else if(requestInfo.name == "MachineError")
            {
                return Remote.RemoteLogType.MachineError;
            }
            else
            {
                return Remote.RemoteLogType.MachineData;
            }
        }
        public static HiveLogType JudegeHiveLogType(RequestInfo requestInfo)
        {
            if (requestInfo.name.Contains("MachineState"))
            {
                return HiveLogType.MachineState;
            }
            else if (requestInfo.name == "MachineError")
            {
                return HiveLogType.MachineError;
            } 
            else
            {
                return HiveLogType.MachineData;
            }
        }

        /// <summary>
        /// 写PDCA日志
        /// </summary>
        /// <param name="mes"></param>
        public static void SaveDatePDCA(string result)
        {
            try
            {
                string fileName;
                fileName = string.Format("{0}.txt", DateTime.Now.ToString("yyyy_MM_dd"));
                string outputPath = @"D:\DATA\PDCA Log";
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
                    sw.WriteLine(DateTime.Now.ToString("HH:mm:ss:fff") + "__" + result);
                    sw.Close();
                    fs.Close();
                }
                else
                {
                    fs = new System.IO.FileStream(fullFileName, System.IO.FileMode.Append, System.IO.FileAccess.Write, FileShare.Read);
                    sw = new StreamWriter(fs, System.Text.Encoding.Default);
                    sw.WriteLine(DateTime.Now.ToString("HH:mm:ss:fff") + "__" + result);
                    sw.Close();
                    fs.Close();
                }
            }
            catch
            {
            }
        }

        /// <summary>
        /// GTK解析数据
        /// </summary>
        /// <param name="data">MES返回的数据</param>
        /// <returns></returns>
        public static List<string> GTKAnanlysisString(string data)
        {
            List<string> myList = new List<string>();
            try
            {
                string currentStr = data;
                currentStr = currentStr.Replace('{', '^');
                currentStr = currentStr.Replace('}', '^');
                currentStr = currentStr.Replace('\\', '^');
                currentStr = currentStr.Replace('"', '^');
                currentStr = currentStr.Replace(',', '^');
                currentStr = currentStr.Replace(':', '^');
                currentStr = currentStr.Replace('\r', '^');
                currentStr = currentStr.Replace('@', '^');
                currentStr = currentStr.Replace('\n', '^');
                currentStr = currentStr.Replace(';', '^');
                string[] currentStrs = currentStr.Split('^');
                for (int i = 0; i < currentStrs.Length; i++)
                {
                    if (currentStrs[i].Trim() != "")
                    {
                        myList.Add(currentStrs[i]);
                    }
                }
                return myList;
            }
            catch (Exception)
            {
                return myList;
            }
        }

        /// <summary>
        /// 转换用于GTKHash的结果集
        /// </summary>
        /// <param name="result">转换前</param>
        public static string ChangeHashResultByGTK(string temp)
        {
            try
            {
                string[] temps = temp.Trim().Split(',');

                string result = "";

                for (int i = 0; i < temps.Length; i++)
                {
                    string[] temp1s = temps[i].Split('=');
                    if (temp1s[0].Trim() == "key")
                    {
                        result += ("\\\"" + temp1s[1].Replace("$value", "").Trim() + "\\\":\\\"");
                        result += (temp1s[2] + "\\\",");
                    }
                }
                return result;
            }
            catch (Exception)
            {
                return "";
            }
        }
    }
}
