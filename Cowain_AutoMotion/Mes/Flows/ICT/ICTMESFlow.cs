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

    /// <summary>
    /// 立讯MES流程
    /// 实现 MES流程接口类
    /// </summary>
    public class ICTMESFlow : IMESFlow
    {
        //MES生产前流程
        public ICTMESFlow_BeforeProduction flowBeforeProduction = null;
        //MES生产后流程
        public ICTMESFlow_AfterProduction flowAfterProduction = null;
        //HIVEState上传MES流程
        public ICTMESFlow_HIVEStateToMes hiveStateToMes = null;
        //MES聚合流程
        public ICTMESFlow_Merge flowMerge = null;
        //MES请求方法
        HTTPRequest httpRequest = null;

        /// <summary>
        /// 构造方法
        /// </summary>
        public ICTMESFlow()
        {
            //初始化ICT请求配置
            httpRequest = new HTTPRequest("ICT");
            //初始化MES聚合流程
            flowMerge = new ICTMESFlow_Merge(this.httpRequest);

            //初始化产品生产前MES流程
            flowBeforeProduction = new ICTMESFlow_BeforeProduction(this.httpRequest);
            //初始化产品生产后MES流程
            flowAfterProduction = new ICTMESFlow_AfterProduction(this.httpRequest);
            //初始化HIVEState上传MES流程
            hiveStateToMes = new ICTMESFlow_HIVEStateToMes(this.httpRequest);
        }

        public void Action(运行阶段 step, Dictionary<string, string> parameters)
        {
            switch (step)
            {
                case 运行阶段.生产前MES流程:
                    flowBeforeProduction.Action(parameters);
                    break;
                case 运行阶段.生产后MES流程:
                    flowAfterProduction.Action(parameters);
                    break;
                case 运行阶段.HIVEState上传MES流程:
                    hiveStateToMes.Action(parameters);
                    break;
                case 运行阶段.Merge_UC获取SN:
                    flowMerge.Action(step, parameters);
                    break;
                case 运行阶段.Merge_串机上传机台状态:
                    flowMerge.Action(step, parameters);
                    break;
                case 运行阶段.Merge_Wip:
                    flowMerge.Action(step, parameters);
                    break;
                case 运行阶段.Merge_获取其他机台状态:
                    flowMerge.Action(step, parameters);
                    break;
                case 运行阶段.Merge_检查产品SN类型:
                    flowMerge.Action(step, parameters);
                    break;
                case 运行阶段.Merge_UOP产品SN:
                    flowMerge.Action(step, parameters);
                    break;
                case 运行阶段.Merge_二次UOP产品SN:
                    flowMerge.Action(step, parameters);
                    break;
                case 运行阶段.Merge_Bobcat检查产品UOP:
                    flowMerge.Action(step, parameters);
                    break;
                case 运行阶段.Merge_上传MES数据:
                    flowMerge.Action(step, parameters);
                    break;
                case 运行阶段.Merge_MES上传图片:
                    flowMerge.Action(step, parameters);
                    break;
                case 运行阶段.Merge_提交过站:
                    flowMerge.Action(step, parameters);
                    break;
                case 运行阶段.Merge_哈希值上传MES:
                    flowMerge.Action(step, parameters);
                    break;
                case 运行阶段.Merge_哈希值MESCheck:
                    flowMerge.Action(step, parameters);
                    break;
                case 运行阶段.Merge_设备点检上传MES:
                    flowMerge.Action(step, parameters);
                    break;
                case 运行阶段.Merge_获取产品定位信息:
                    flowMerge.Action(step, parameters);
                    break;
                case 运行阶段.Merge_上传首次定位成功:
                    flowMerge.Action(step, parameters);
                    break;
                case 运行阶段.Merge_上传首次定位失败:
                    flowMerge.Action(step, parameters);
                    break;
                case 运行阶段.Merge_上传MachineState数据至MES:
                    flowMerge.Action(step, parameters);
                    break;
                case 运行阶段.Merge_登录系统:
                    flowMerge.Action(step, parameters);
                    break;
                case 运行阶段.Merge_获取胶阀SN:
                    flowMerge.Action(step, parameters);
                    break;
                case 运行阶段.Merge_获取喷嘴健康信息:
                    flowMerge.Action(step, parameters);
                    break;
                case 运行阶段.Merge_获取胶阀使用信息:
                    flowMerge.Action(step, parameters);
                    break;
                case 运行阶段.Merge_绑定胶阀与喷嘴:
                    flowMerge.Action(step, parameters);
                    break;
                case 运行阶段.Merge_上传MES网IP:
                    flowMerge.Action(step, parameters);
                    break;
                default:
                    break;
            }
        }

        public bool IsIdle(运行阶段 step)
        {
            switch (step)
            {
                case 运行阶段.生产前MES流程:
                    return flowBeforeProduction.IsIdle();
                case 运行阶段.生产后MES流程:
                    return flowAfterProduction.IsIdle();
                case 运行阶段.HIVEState上传MES流程:
                    return hiveStateToMes.IsIdle();

                case 运行阶段.Merge_UC获取SN:
                    return flowMerge.IsIdle(step);
                case 运行阶段.Merge_串机上传机台状态:
                    return flowMerge.IsIdle(step);
                case 运行阶段.Merge_Wip:
                    return flowMerge.IsIdle(step);
                case 运行阶段.Merge_获取其他机台状态:
                    return flowMerge.IsIdle(step);
                case 运行阶段.Merge_检查产品SN类型:
                    return flowMerge.IsIdle(step);
                case 运行阶段.Merge_UOP产品SN:
                    return flowMerge.IsIdle(step);

                case 运行阶段.Merge_二次UOP产品SN:
                    return flowMerge.IsIdle(step);

                case 运行阶段.Merge_Bobcat检查产品UOP:
                    return flowMerge.IsIdle(step);
                case 运行阶段.Merge_上传MES数据:
                    return flowMerge.IsIdle(step);
                case 运行阶段.Merge_MES上传图片:
                    return flowMerge.IsIdle(step);
                case 运行阶段.Merge_提交过站:
                    return flowMerge.IsIdle(step);
                case 运行阶段.Merge_哈希值上传MES:
                    return flowMerge.IsIdle(step);
                case 运行阶段.Merge_哈希值MESCheck:
                    return flowMerge.IsIdle(step);
                case 运行阶段.Merge_设备点检上传MES:
                    return flowMerge.IsIdle(step);

                case 运行阶段.Merge_获取产品定位信息:
                    return flowMerge.IsIdle(step);
                case 运行阶段.Merge_上传首次定位成功:
                    return flowMerge.IsIdle(step);
                case 运行阶段.Merge_上传首次定位失败:
                    return flowMerge.IsIdle(step);
                case 运行阶段.Merge_上传MachineState数据至MES:
                    return flowMerge.IsIdle(step);
                case 运行阶段.Merge_登录系统:
                    return flowMerge.IsIdle(step);
                case 运行阶段.Merge_获取胶阀SN:
                    return flowMerge.IsIdle(step);
                case 运行阶段.Merge_获取喷嘴健康信息:
                    return flowMerge.IsIdle(step);
                case 运行阶段.Merge_获取胶阀使用信息:
                    return flowMerge.IsIdle(step);
                case 运行阶段.Merge_绑定胶阀与喷嘴:
                    return flowMerge.IsIdle(step);
                case 运行阶段.Merge_上传MES网IP:
                    return flowMerge.IsIdle(step);
                default:
                    break;
            }
            return false;
        }

        public MESFlowResult GetMESFlowResult(运行阶段 step)
        {
            switch (step)
            {
                case 运行阶段.生产前MES流程:
                    return flowBeforeProduction.mesFlowResult;
                case 运行阶段.生产后MES流程:
                    return flowAfterProduction.mesFlowResult;
                case 运行阶段.HIVEState上传MES流程:
                    return hiveStateToMes.mesFlowResult;

                case 运行阶段.Merge_UC获取SN:
                    return flowMerge.GetMESFlowResult(step);
                case 运行阶段.Merge_串机上传机台状态:
                    return flowMerge.GetMESFlowResult(step);
                case 运行阶段.Merge_Wip:
                    return flowMerge.GetMESFlowResult(step);
                case 运行阶段.Merge_获取其他机台状态:
                    return flowMerge.GetMESFlowResult(step);
                case 运行阶段.Merge_检查产品SN类型:
                    return flowMerge.GetMESFlowResult(step);
                case 运行阶段.Merge_UOP产品SN:
                    return flowMerge.GetMESFlowResult(step);

                case 运行阶段.Merge_二次UOP产品SN:
                    return flowMerge.GetMESFlowResult(step);

                case 运行阶段.Merge_Bobcat检查产品UOP:
                    return flowMerge.GetMESFlowResult(step);
                case 运行阶段.Merge_上传MES数据:
                    return flowMerge.GetMESFlowResult(step);
                case 运行阶段.Merge_MES上传图片:
                    return flowMerge.GetMESFlowResult(step);
                case 运行阶段.Merge_提交过站:
                    return flowMerge.GetMESFlowResult(step);
                case 运行阶段.Merge_哈希值上传MES:
                    return flowMerge.GetMESFlowResult(step);
                case 运行阶段.Merge_哈希值MESCheck:
                    return flowMerge.GetMESFlowResult(step);
                case 运行阶段.Merge_设备点检上传MES:
                    return flowMerge.GetMESFlowResult(step);

                case 运行阶段.Merge_获取产品定位信息:
                    return flowMerge.GetMESFlowResult(step);
                case 运行阶段.Merge_上传首次定位成功:
                    return flowMerge.GetMESFlowResult(step);
                case 运行阶段.Merge_上传首次定位失败:
                    return flowMerge.GetMESFlowResult(step);
                case 运行阶段.Merge_上传MachineState数据至MES:
                    return flowMerge.GetMESFlowResult(step);
                case 运行阶段.Merge_登录系统:
                    return flowMerge.GetMESFlowResult(step);
                case 运行阶段.Merge_获取胶阀SN:
                    return flowMerge.GetMESFlowResult(step);
                case 运行阶段.Merge_获取喷嘴健康信息:
                    return flowMerge.GetMESFlowResult(step);
                case 运行阶段.Merge_获取胶阀使用信息:
                    return flowMerge.GetMESFlowResult(step);
                case 运行阶段.Merge_绑定胶阀与喷嘴:
                    return flowMerge.GetMESFlowResult(step);
                case 运行阶段.Merge_上传MES网IP:
                    return flowMerge.GetMESFlowResult(step);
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
                    return new MESFlowResult(step, null,MESFlowResult.FlowRunStatus.error, "获取"+step.ToString()+"步骤结果超时");
                }
                else if (this.GetMESFlowResult(step) != null)
                {
                    //MES流程还在执行中
                    if(GetMESFlowResult(step).flowRunStatus == MESFlowResult.FlowRunStatus.ing)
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
