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
    public class PDCAFlow : IMESFlow
    {
        //PDCA上传图片流程
        public PDCAFlow_PDCAUploadImg flowPDCAUloadImg = null;
        //PDCA读内码1流程
        public PDCAFlow_PDCAReadCode flowPDCAreadCode = null;

        //MES请求方法
        HTTPRequest httpRequest = null;

        /// <summary>
        /// 构造方法
        /// </summary>
        /// <param name="runnerID">左右流道 0左流道 1右流道</param>
        public PDCAFlow()
        {
            //初始化ICT请求配置
            httpRequest = new HTTPRequest("PDCA");
            //初始化PDCA上传图片流程
            flowPDCAUloadImg = new PDCAFlow_PDCAUploadImg(this.httpRequest);
            //初始化PDCA读内码流程
            flowPDCAreadCode = new PDCAFlow_PDCAReadCode(this.httpRequest);
        }

        public void Action(运行阶段 step, Dictionary<string, string> parameters)
        {
            switch (step)
            {
                case 运行阶段.PDCA_上传图片流程:
                    flowPDCAUloadImg.Action(parameters);
                    break;
                case 运行阶段.PDCA_读内码流程:
                    flowPDCAreadCode.Action(parameters);
                    break;
                default:
                    break;
            }
        }

        public bool IsIdle(运行阶段 step)
        {
            switch (step)
            {
                case 运行阶段.PDCA_上传图片流程:
                    return flowPDCAUloadImg.IsIdle();
                case 运行阶段.PDCA_读内码流程:
                    return flowPDCAreadCode.IsIdle();
                default:
                    break;
            }

            return false;
        }

        public MESFlowResult GetMESFlowResult(运行阶段 step)
        {
            switch (step)
            {
                case 运行阶段.PDCA_上传图片流程:
                    return flowPDCAUloadImg.mesFlowResult;
                case 运行阶段.PDCA_读内码流程:
                    return flowPDCAreadCode.mesFlowResult;
                default:
                    break;
            }
            return null;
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
                else
                {
                    //继续下一轮循环
                    continue;
                }
                Thread.Sleep(10);
            }
            return null;
        }
    }
}
