using Cowain_AutoMotion.UI;
using Cowain_AutoMotion.Machine;
using Cowain_AutoMotion.Mes;
using Cowain_AutoMotion.Infrastructure;
using Cowain_AutoMotion.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using static Cowain_AutoMotion.Mes.MESAndHIVEType;

namespace Cowain_AutoMotion.Mes
{
    public class HIVEFlow : IMESFlow
    {
        //MES请求方法
        HTTPRequest httpRequest = null;
        //MES聚合流程
        public HIVEFlow_Merge flowMerge = null;

        /// <summary>
        /// 构造方法
        /// </summary>
        public HIVEFlow()
        {
            //初始化ICT请求配置
            httpRequest = new HTTPRequest("HIVE");
            //初始化HIVE聚合流程
            flowMerge = new HIVEFlow_Merge(httpRequest);
        }

        public void Action(运行阶段 step, Dictionary<string, string> parameters)
        {
            flowMerge.Action(step, parameters);
        }

        public MESFlowResult GetMESFlowResult(运行阶段 step)
        {
            return flowMerge.GetMESFlowResult(step);
        }

        public bool IsIdle(运行阶段 step)
        {
            return flowMerge.IsIdle(step);
        }

        public MESFlowResult GetMESFlowResult(运行阶段 step, int outTime)
        {
            //结束循环毫秒时间戳
            long endTimeStamp = (DateTime.Now.Ticks / 10000) + outTime;
            while (true)
            {
                //获取到流程结果 或者 已经超时 进入if内获取结果结束循环
                long nowTimeStamp = DateTime.Now.Ticks / 10000;
                if (nowTimeStamp > endTimeStamp)
                {
                    //超时
                    return new MESFlowResult(step, null, MESFlowResult.FlowRunStatus.error, "获取" + step.ToString() + "步骤结果超时");
                }
                else if (this.GetMESFlowResult(step) != null)
                {
                    //MES流程还在执行中
                    if (GetMESFlowResult(step).flowRunStatus == MESFlowResult.FlowRunStatus.ing)
                    {
                        //继续下一轮循环
                        continue;
                    }
                    //返回结果
                    return GetMESFlowResult(step);
                }
                Thread.Sleep(10);
            }
        }
    }
}
