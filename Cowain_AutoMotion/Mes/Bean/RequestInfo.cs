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

namespace Cowain_AutoMotion.Mes
{
    /// <summary>
    /// MES与HIVE接口请求信息
    /// </summary>
    public class RequestInfo
    {
        public RequestInfo() { }

        /// <summary>
        /// 构造方法
        /// </summary>
        /// <param name="name">请求名称</param>
        /// <param name="url">请求路径</param>
        /// <param name="dataStr">请求数据</param>
        public RequestInfo(string name,string url,string dataStr)
        {
            this.name = name;
            this.url = url;
            this.dataStr = dataStr;
            this.status = false;
            this.parameters = new Dictionary<string, string>();
        }

        /// <summary>
        /// 请求名称，一般对应请求配置文件名
        /// </summary>
        public string name { get; set; }

        /// <summary>
        /// 请求路径，对应请求配置文件中的第一行
        /// </summary>
        public string url { get; set; }

        /// <summary>
        /// 请求状态
        /// true 请求成功
        /// false 请求失败
        /// </summary>
        public bool status { get; set; }

        /// <summary>
        /// 请求数据，对应请求配置文件中的第一行以外所有数据
        /// </summary>
        public string dataStr { get; set; }

        /// <summary>
        /// 请求需要传递的参数，用Value替换dataStr中存在的Key
        /// </summary>
        public Dictionary<string,string> parameters { get; set; }

        /// <summary>
        /// 经过传递参数格式化后用于请求的数据
        /// </summary>
        public string afterFormattingDataStr { get; set; }

        /// <summary>
        /// status 为 True
        /// 接口返回的全部内容
        /// </summary>
        public string returnData { get; set; }

        /// <summary>
        /// status 为 false
        /// 接口请求失败信息
        /// </summary>
        public string errorInfo { get; set; }

        /// <summary>
        /// 判断请求是否成功
        /// </summary>
        /// <returns>true 成功，false 失败</returns>
        public bool isSuccess() { return status; }

        /// <summary>
        /// 格式化数据
        /// </summary>
        /// <param name="parameters">用于格式化DataStr的参数，不传递则使用实体自身的parameters参数进行格式化</param>
        public void formatDataStr(Dictionary<string, string> parameters = null)
        {
            if (parameters != null)
                this.parameters = parameters;

            //遍历数据,将关键之替换为实际参数
            if (this.parameters != null && this.parameters.Count > 0)
            {
                string tempStr = dataStr;
                foreach (var dataKey in this.parameters.Keys)
                {
                    try
                    {
                        //格式化传递的数据
                        tempStr = tempStr.Replace(dataKey, this.parameters[dataKey]);
                    }
                    catch (Exception ex) { this.afterFormattingDataStr = ""; }
                }

                this.afterFormattingDataStr = tempStr;
            }
            else
            {
                this.afterFormattingDataStr = "";
            }
        }

    }
}
