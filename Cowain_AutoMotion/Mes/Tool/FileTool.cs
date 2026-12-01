using Cowain_AutoMotion.UI;
using Cowain_AutoMotion.Machine;
using Cowain_AutoMotion.Mes;
using Cowain_AutoMotion.Infrastructure;
using Cowain_AutoMotion.Shared;
using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Cowain_AutoMotion.Mes
{
    public class FileTool
    {

        /// <summary>
        /// 获取文件的ContentType
        /// 用于上传文件使用
        /// </summary>
        /// <param name="fileName">文件路径</param>
        /// <returns>ContentType</returns>
        public static string GetFileContentType(string filePath)
        {
            string mimeType = "application/octet-stream";
            //string ext = Path.GetExtension(@"E:\IMG\20230402\2303202320.zip").ToLower();
            string ext = Path.GetExtension(filePath).ToLower();
            RegistryKey regKey = Registry.ClassesRoot.OpenSubKey(ext);
            if (regKey != null && regKey.GetValue("Content Type") != null)
                mimeType = regKey.GetValue("Content Type").ToString();
            return mimeType;
        }

        /// <summary>
        /// 获取路径中最后一个文件(带后缀)/文件夹的名字
        /// </summary>
        /// <returns>文件(带后缀)/文件夹的名字</returns>
        public static string GetFileOrDirectoryName(string path)
        {
            //转换斜杠
            string fileName = path.Replace("\\", @"\");
            fileName = fileName.Replace("/", @"\");
            fileName = fileName.Replace("//", @"\");
            //截取文件名带后缀
            fileName = fileName.Substring(fileName.LastIndexOf(@"\") + 1);
            return fileName.Trim();
        }

        /// <summary>
        /// 初始化接口配置文件
        /// </summary>
        /// <param name="path"></param>
        /// <returns></returns>
        public static RequestInfo LoadARequestConfig(string path)
        {
            try
            {
                //文件名称作为接口名称
                string requestName = FileTool.GetFileOrDirectoryName(path);
                //文件内的第一行为请求的接口地址
                string urlStr = "";
                //文件剩余内容为数据格式
                string dataStr = "";
                // 读取第一行
                urlStr = File.ReadLines(path).First().Trim();
                // 读取剩下的数据
                foreach (string line in File.ReadLines(path).Skip(1))
                    dataStr += line.Trim();

                return new RequestInfo(requestName, urlStr, dataStr);
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        /// <summary>
        /// 初始化接口配置文件
        /// </summary>
        public static List<RequestInfo> LoadRequestConfig(string path)
        {
            List<RequestInfo> requestInfos = new List<RequestInfo>();

            //获取配置文件存储文件夹
            String tempPath = System.Environment.CurrentDirectory;
            String configPath = tempPath.Replace("\\Cowain_AutoMotion\\bin\\x64\\Debug", path);
            if (!Directory.Exists(configPath))
            {
                //ICT接口配置文件夹不存在,提前结束
                return requestInfos;
            }

            //获取所有配置文件全路径
            List<string> fileNameList = Directory.GetFiles(configPath).ToList();

            foreach (var item in fileNameList)
            {
                try
                {
                    //文件名称作为接口名称
                    string requestName = FileTool.GetFileOrDirectoryName(item).Replace(".txt","").Replace(".TXT","");
                    //文件内的第一行为请求的接口地址
                    string urlStr = "";
                    //文件剩余内容为数据格式
                    string dataStr = "";
                    // 读取第一行
                    urlStr = File.ReadLines(item).First().Trim();
                    // 读取剩下的数据

                    dataStr = File.ReadAllText(item, Encoding.UTF8).Replace(urlStr,"").Trim();

                    //foreach (string line in File.ReadLines(item).Skip(1))
                    //        dataStr += line;

                    requestInfos.Add(new RequestInfo(requestName, urlStr, dataStr));
                }
                catch (Exception ex)
                {
                }
            }
            return requestInfos;
        }

        /// <summary>
        /// 在一段时间内检查文件是否存在
        /// </summary>
        /// <param name="path">文件路径</param>
        /// <param name="outTime">超时时间,单位ms</param>
        /// <returns>是否存在图片</returns>
        public static bool Exists(string path, int outTime)
        {
            bool exists = true;
            int i = 0;
            while (!File.Exists(path))
            {
                i++;
                if (i > (outTime/10))
                {
                    exists = false;
                    break;
                }
                else
                    Thread.Sleep(10);
            }
            return exists;
        }
    }
}
