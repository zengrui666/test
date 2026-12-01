using Cowain_AutoMotion.UI;
using Cowain_AutoMotion.Machine;
using Cowain_AutoMotion.Mes;
using Cowain_AutoMotion.Infrastructure;
using Cowain_AutoMotion.Shared;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;
using static Cowain_AutoMotion.Mes.RequestTool;

namespace Cowain_AutoMotion.Mes
{
    /// <summary>
    /// 请求类
    /// </summary>
    public class HTTPRequest
    {
        /// <summary>
        /// 请求信息字典
        /// </summary>
        public Dictionary<string, RequestInfo> RequestDataMap = new Dictionary<string, RequestInfo>();

        /// <summary>
        /// 构造方法
        /// </summary>
        /// <param name="LoadMESType">ICT 初始化ICTMES请求,GTK 初始化GTKMES请求,HIVE 初始化HIVE请求</param>
        public HTTPRequest(String LoadMESType)
        {
            List<RequestInfo> tempList = new List<RequestInfo>();
            if (LoadMESType == "ICT")
            {
                //加载文件夹内的所有接口
                //tempList = FileTool.LoadRequestConfig("\\DataBaseData\\RequestConfig\\ICT");

                tempList = FileTool.LoadRequestConfig("\\RequestConfig\\ICT");
            }
            else if (LoadMESType == "GTK")
            {
                //加载文件夹内的所有接口
                //tempList = FileTool.LoadRequestConfig("\\DataBaseData\\RequestConfig\\GTK");

                tempList = FileTool.LoadRequestConfig("\\RequestConfig\\GTK");
            }
            else if (LoadMESType == "HIVE")
            {
                //加载文件夹内的所有接口
                //tempList = FileTool.LoadRequestConfig("\\DataBaseData\\RequestConfig\\HIVE");

                tempList = FileTool.LoadRequestConfig("\\RequestConfig\\HIVE");
            }
            else if (LoadMESType == "PDCA")
            {
                //加载文件夹内的所有接口
                //tempList = FileTool.LoadRequestConfig("\\DataBaseData\\RequestConfig\\PDCA");

                tempList = FileTool.LoadRequestConfig("\\RequestConfig\\PDCA");
            }

            //将接口转换到请求信息字典中
            foreach (RequestInfo info in tempList)
            {
                if (!RequestDataMap.ContainsKey(info.name))
                {
                    //将接口配置初始化创建
                    RequestDataMap.Add(info.name, info);
                }
            }
        }


        /// <summary>
        /// 发送请求
        /// </summary>
        /// <param name="requestType">请求类型</param>
        /// <param name="MESConfigFileName">调用MES配置文件名称</param>
        /// <param name="data">请求参数字典</param>
        /// <param name="filePaths">只适用与HIVEDATA请求时用于上传文件</param>
        /// <returns>请求信息</returns>
        public RequestInfo SendRequest(请求类型 requestType,string MESConfigFileName,Dictionary<string,string> data,List<string> filePaths = null)
        {
            //1深拷贝将字典表的请求信息复制一份
            RequestInfo requestInfo = RequestDataMap[MESConfigFileName];
            //2设置请求数据
            requestInfo.parameters = data;
            //3发送请求
            if (requestType == 请求类型.JSON请求)
            { 
                requestInfo = RequestTool.SendPostRequestByJson(requestInfo);
            }
            else if (requestType == 请求类型.JSONFile请求)
            {
                requestInfo = RequestTool.SendPostRequestByJsonFile(requestInfo);
            }
            else if (requestType == 请求类型.URL请求)
            {
                requestInfo = RequestTool.SendPostRequestByURL(requestInfo);
            }
            else if (requestType == 请求类型.HIVEDATA请求)
            {
                requestInfo = RequestTool.SendPostRequestByHiveData(requestInfo, filePaths);
            }
            else if (requestType == 请求类型.Multipart请求)
            {
                requestInfo = RequestTool.SendPostRequestByMultipart(requestInfo);
            }
            else if (requestType == 请求类型.GTK上传图片请求)
            {
                requestInfo = RequestTool.SendPostRequestByGTKUploadImg(requestInfo, filePaths, 1);
            }
            return requestInfo;
        }

        /// <summary>
        /// 检查配置文件是否存在
        /// </summary>
        /// <param name="MESConfigFileName">配置文件名</param>
        /// <returns>true 存在 false 不存在</returns>
        public bool CheckConfigFileIsExist(string MESConfigFileName)
        {
            return RequestDataMap.ContainsKey(MESConfigFileName);
        }

        /// <summary>
        /// 立讯接口 result 信息(结果项)
        /// 用于组合拼接Result信息
        /// </summary>
        public class ICTAPIResultInfo
        {
            /// <summary>
            /// 构造方法
            /// </summary>
            /// <param name="testName">上传结果的项目名</param>
            /// <param name="value">项目值</param>
            /// <param name="lower_limit">下限</param>
            /// <param name="upper_limit">上限</param>
            /// <param name="result">结果 PASS/FAIL</param>
            public ICTAPIResultInfo(string testName,string value,string lower_limit,string upper_limit,string result)
            {
                this.testName = testName;
                this.value = value;
                this.lower_limit = lower_limit;
                this.upper_limit = upper_limit;
                this.result = result;
            }

           /// <summary>
           /// 获取结果项用于上传使用的字符串数据
           /// </summary>
            public string getResultStr()
            {
                return "lower_limit="+ lower_limit.Trim() + "$parametric_key=$priority=$result=" + result.Trim() + "$sub_sub_test=$test=" + testName + 
                    "$units =$upper_limit=" + upper_limit.Trim() + "$value="+value.Trim()+"$Message=";
            }

            /// <summary>
            /// 下限
            /// </summary>
            public string lower_limit { get; set; }
            /// <summary>
            /// 值
            /// </summary>
            public string value { get; set; }
            /// <summary>
            /// 上限
            /// </summary>
            public string upper_limit { get; set;}
            /// <summary>
            /// 结果
            /// PASS/FAIL
            /// </summary>
            public string result { get; set; }
            /// <summary>
            /// 项目名
            /// </summary>
            public string testName { get; set; }

        }

    }
}
