using Cowain_AutoMotion.UI;
using Cowain_AutoMotion.Machine;
using Cowain_AutoMotion.Mes;
using Cowain_AutoMotion.Infrastructure;
using Cowain_AutoMotion.Shared;
using HslCommunication.Core.Net;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static Cowain_AutoMotion.Mes.MESAndHIVEType;

namespace Cowain_AutoMotion.Mes
{
    /// <summary>
    /// MES流程结果类
    /// </summary>
    public class MESFlowResult
    {
        public MESFlowResult() { }
        public MESFlowResult(运行阶段 step,Dictionary<string, string> parameters,FlowRunStatus flowRunStatus = FlowRunStatus.ing, string errorInfo = "")
        {
            this.flowRunStatus = flowRunStatus;
            this.errorInfo = errorInfo;
            this.parameters = parameters;
            this.step = step;
            //初始化请求集合
            this.requestMap = new Dictionary<string, RequestInfo>();
            this.outParameters = new Dictionary<string, string>();
        }

        /// <summary>
        /// 流程运行状态枚举
        /// </summary>
        public enum FlowRunStatus
        {
            ing,//运行中
            success,//流程执行成功
            error,//流程执行失败
        }

        /// <summary>
        /// 流程指令
        /// </summary>
        public 运行阶段 step{ get; set; }

        /// <summary>
        /// 流程参数
        /// </summary>
        public Dictionary<string, string> parameters { get; set; }

        /// <summary>
        /// 流程运行状态
        /// </summary>
        public FlowRunStatus flowRunStatus { get; set; }

        /// <summary>
        /// 流程执行失败说明
        /// </summary>
        public string errorInfo { get; set; }

        /// <summary>
        /// 流程执行的所有请求集合
        /// </summary>
        public Dictionary<string, RequestInfo> requestMap { get; set; }

        /// <summary>
        /// 流程执行成功后输出的参数
        /// </summary>
        public Dictionary<string, string> outParameters { get; set; }

        /// <summary>
        /// 设置流程运行成功
        /// </summary>
        public void SetSuccess()
        {
            flowRunStatus = MESFlowResult.FlowRunStatus.success;
        }

        /// <summary>
        /// 设置流程运行失败
        /// </summary>
        /// <param name="errorInfo">错误信息</param>
        public void SetError(string errorInfo)
        {
            this.errorInfo = errorInfo;
            flowRunStatus = MESFlowResult.FlowRunStatus.error;
        }
    }
}
