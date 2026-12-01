using Cowain_AutoMotion.UI;
using Cowain_AutoMotion.Machine;
using Cowain_AutoMotion.Mes;
using Cowain_AutoMotion.Infrastructure;
using Cowain_AutoMotion.Shared;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static Cowain_AutoMotion.Mes.MESAndHIVEType;

namespace Cowain_AutoMotion.Mes
{
    /// <summary>
    /// ICT 独立的MES方法聚合再此MES流程中
    /// </summary>
    public class ICTMESFlow_Merge : MESFlowBase
    {
        /// <summary>
        /// 构造方法
        /// 同步执行父类构造
        /// </summary>
        /// <param name="mesRequest">MES请求类</param>
        /// /// <param name="mesRequest">MES请求类</param>
        public ICTMESFlow_Merge(HTTPRequest mesRequest) : base()
        {
            this.httpRequest = mesRequest;
        }

        //MES请求类
        HTTPRequest httpRequest;

        private object locker = new object();

        /// <summary>
        /// 队列存储MES指令,用于循环执行指令所使用
        /// </summary>
        public Queue<MESFlowResult> queueMergeData = new Queue<MESFlowResult>();

        /// <summary>
        /// 每个MES指令对应的最后一组结果
        /// </summary>
        public Dictionary<运行阶段, MESFlowResult> mergeResults = new Dictionary<运行阶段, MESFlowResult> ();

        /// <summary>
        /// 启动流程
        /// </summary>
        public void Action(运行阶段 cmd,Dictionary<string, string> parameters)
        {
            //初始化流程执行结果
            MESFlowResult mesFlowResult = new MESFlowResult(cmd, parameters);
            lock (locker)
            {
                //如果字典里还有以前的指令结果,则移除掉
                if (mergeResults.ContainsKey(cmd))
                {
                    mergeResults.Remove(cmd);
                }

                //将初始化后的流程执行结果加入结果集中,等待队列执行完成后更新该结果 深拷贝一份结果
                mergeResults.Add(cmd, mesFlowResult);
                //将流程执行请求加入队列 深拷贝一份结果
                queueMergeData.Enqueue(mesFlowResult);
            }
        }

        /// <summary>
        /// 判断流程是否执行完成
        /// </summary>
        public bool IsIdle(运行阶段 cmd)
        {
            if (mergeResults.ContainsKey(cmd))
            {
                if (mergeResults[cmd].flowRunStatus == MESFlowResult.FlowRunStatus.ing)
                {
                    //流程还在执行中返回false
                    return false;
                }
                //流程已有结果,表明已经Idle
                return true;
            }
            //没有相关指令再运行时,默认是Idle的
            return true;
        }

        /// <summary>
        /// 获取聚合流程的执行结果
        /// </summary>
        /// <param name="cmd">指令</param>
        /// <returns>流程结果</returns>
        public MESFlowResult GetMESFlowResult(运行阶段 cmd)
        {
            if (mergeResults.ContainsKey(cmd))
            {
                return mergeResults[cmd];
            }
            return null;
        }

        /// <summary>
        /// 更新MES流程结果
        /// </summary>
        /// <param name="mesFlowData">MES流程数据</param>
        public void UpdataMESFlowResult(MESFlowResult mesFlowData)
        {
            lock (locker)
            {
                if (mergeResults.ContainsKey(mesFlowData.step))
                {
                    //深拷贝 更新结果
                    mergeResults[mesFlowData.step] = mesFlowData;
                }
                else
                {
                    //增加结果
                    mergeResults.Add(mesFlowData.step, mesFlowData);
                }
            }
        }

        /// <summary>
        /// 执行步骤
        /// </summary>
        override public void StepLoop()
        {
            if (queueMergeData.Count == 0)
            {
                //队列中没有请求,直接结束本轮循环
                return;
            }
            //从队列中拿出待执行mes流程
            MESFlowResult mesFlowResult = queueMergeData.Dequeue();

            parameters = mesFlowResult.parameters;

            switch (mesFlowResult.step)
            {
                //Add20250211
                case 运行阶段.Merge_UC获取SN:
                    {
                        //请求接口
                        RequestInfo requestInfo = httpRequest.SendRequest(RequestTool.请求类型.JSON请求, "UC获取SN", parameters);
                        //追加流程结果
                        mesFlowResult.requestMap.Add(运行阶段.Merge_UC获取SN.ToString(), requestInfo);

                        if (requestInfo.isSuccess())
                        {
                            if (JudgeResult(运行阶段.Merge_UC获取SN, ref requestInfo, ref mesFlowResult))
                            {
                                //设置流程执行成功
                                mesFlowResult.SetSuccess();
                                break;
                            }
                            else
                            {
                                //设置流程异常
                                mesFlowResult.SetError("Merge_UC获取SN码信息步骤获取结果异常," + requestInfo.returnData);
                            }
                        }
                        else
                        {
                            //设置流程异常
                            mesFlowResult.SetError("Merge_UC获取SN码步骤请求异常," + requestInfo.errorInfo);
                        }
                    }
                    break;
                //Add20250704
                case 运行阶段.Merge_串机上传机台状态:
                    {
                        //请求接口
                        RequestInfo requestInfo = httpRequest.SendRequest(RequestTool.请求类型.JSON请求, "串机上传机台状态", parameters);
                        //追加流程结果
                        mesFlowResult.requestMap.Add(运行阶段.Merge_串机上传机台状态.ToString(), requestInfo);

                        if (requestInfo.isSuccess())
                        {
                            if (JudgeResult(运行阶段.Merge_串机上传机台状态, ref requestInfo, ref mesFlowResult))
                            {
                                //设置流程执行成功
                                mesFlowResult.SetSuccess();
                                break;
                            }
                            else
                            {
                                //设置流程异常
                                mesFlowResult.SetError("Merge_串机上传机台状态信息步骤获取结果异常," + requestInfo.returnData);
                            }
                        }
                        else
                        {
                            //设置流程异常
                            mesFlowResult.SetError("Merge_串机上传机台状态步骤请求异常," + requestInfo.errorInfo);
                        }
                    }
                    break;
                case 运行阶段.Merge_获取其他机台状态:
                    {
                        //配置文件是否存在来判断是否启用
                        if (!httpRequest.CheckConfigFileIsExist("串机获取机台状态"))
                        {
                            break;
                        }
                        //请求接口
                        RequestInfo requestInfo = httpRequest.SendRequest(RequestTool.请求类型.JSON请求, "串机获取机台状态", parameters);
                        //追加流程结果
                        mesFlowResult.requestMap.Add(运行阶段.Merge_获取其他机台状态.ToString(), requestInfo);

                        if (requestInfo.isSuccess())
                        {
                            if (JudgeResult(运行阶段.Merge_获取其他机台状态, ref requestInfo, ref mesFlowResult))
                            {
                                //设置流程执行成功
                                mesFlowResult.SetSuccess();
                                break;
                            }
                            else
                            {
                                //设置流程异常
                                mesFlowResult.SetError("Merge_串机获取其他机台状态信息步骤获取结果异常," + requestInfo.returnData);
                            }
                        }
                        else
                        {
                            //设置流程异常
                            mesFlowResult.SetError("Merge_串机获取其他机台状态步骤请求异常," + requestInfo.errorInfo);
                        }
                    }
                    break;
                case 运行阶段.Merge_Wip:
                    {
                        //配置文件是否存在来判断是否启用
                        if (!httpRequest.CheckConfigFileIsExist("获取WIP数量"))
                        {
                            break;
                        }
                        //请求接口
                        RequestInfo requestInfo = httpRequest.SendRequest(RequestTool.请求类型.JSON请求, "获取WIP数量", parameters);
                        //追加流程结果
                        mesFlowResult.requestMap.Add(运行阶段.Merge_Wip.ToString(), requestInfo);

                        if (requestInfo.isSuccess())
                        {
                            //检查反馈结果
                            if (JudgeResult(运行阶段.Merge_Wip, ref requestInfo, ref mesFlowResult))
                            {
                                //设置流程执行成功
                                mesFlowResult.SetSuccess();
                                break;
                            }
                            else
                            {
                                //设置流程异常
                                mesFlowResult.SetError("Merge_Wip获取结果异常," + requestInfo.returnData);
                            }
                        }
                        else
                        {
                            //设置流程异常
                            mesFlowResult.SetError("Merge_Wip步骤请求异常," + requestInfo.errorInfo);
                        }
                    }
                    break;
                case 运行阶段.Merge_检查产品SN类型:
                    {
                        //请求接口
                        RequestInfo requestInfo = httpRequest.SendRequest(RequestTool.请求类型.JSON请求, "检查SN类型", parameters);
                        //追加流程结果
                        mesFlowResult.requestMap.Add(运行阶段.Merge_检查产品SN类型.ToString(), requestInfo);

                        if (requestInfo.isSuccess())
                        {
                            if (JudgeResult(运行阶段.Merge_检查产品SN类型, ref requestInfo, ref mesFlowResult))
                            {
                                //设置流程执行成功
                                mesFlowResult.SetSuccess();
                                break;
                            }
                            else
                            {
                                //设置流程异常
                                mesFlowResult.SetError("Merge_检查产品SN类型信息步骤获取结果异常," + requestInfo.returnData);
                            }
                        }
                        else
                        {
                            //设置流程异常
                            mesFlowResult.SetError("Merge_检查产品SN类型步骤请求异常," + requestInfo.errorInfo);
                        }
                    }
                    break;
                case 运行阶段.Merge_UOP产品SN:
                    {
                        //请求接口
                        RequestInfo requestInfo = httpRequest.SendRequest(RequestTool.请求类型.JSON请求, "检查产品UOP", parameters);
                        //追加流程结果
                        mesFlowResult.requestMap.Add(运行阶段.Merge_UOP产品SN.ToString(), requestInfo);

                        if (requestInfo.isSuccess())
                        {
                            if (JudgeResult(运行阶段.Merge_UOP产品SN, ref requestInfo, ref mesFlowResult))
                            {
                                //设置流程执行成功
                                mesFlowResult.SetSuccess();
                                break;
                            }
                            else
                            {
                                //设置流程异常
                                mesFlowResult.SetError("Merge_UOP产品SN定位信息步骤获取结果异常," + requestInfo.returnData);
                            }
                        }
                        else
                        {
                            //设置流程异常
                            mesFlowResult.SetError("Merge_UOP产品SN步骤请求异常," + requestInfo.errorInfo);
                        }
                    }
                    break;
                case 运行阶段.Merge_二次UOP产品SN:
                    {
                        //请求接口
                        RequestInfo requestInfo = httpRequest.SendRequest(RequestTool.请求类型.JSON请求, "二次检查产品UOP", parameters);
                        //追加流程结果
                        mesFlowResult.requestMap.Add(运行阶段.Merge_二次UOP产品SN.ToString(), requestInfo);

                        if (requestInfo.isSuccess())
                        {
                            if (JudgeResult(运行阶段.Merge_二次UOP产品SN, ref requestInfo, ref mesFlowResult))
                            {
                                //设置流程执行成功
                                mesFlowResult.SetSuccess();
                                break;
                            }
                            else
                            {
                                //设置流程异常
                                mesFlowResult.SetError("Merge_UOP产品SN定位信息步骤获取结果异常," + requestInfo.returnData);
                            }
                        }
                        else
                        {
                            //设置流程异常
                            mesFlowResult.SetError("Merge_UOP产品SN步骤请求异常," + requestInfo.errorInfo);
                        }
                    }
                    break;
                case 运行阶段.Merge_Bobcat检查产品UOP:
                    {
                        //请求接口
                        RequestInfo requestInfo = httpRequest.SendRequest(RequestTool.请求类型.URL请求, "Bobcat检查产品UOP", parameters);
                        //追加流程结果
                        mesFlowResult.requestMap.Add(运行阶段.Merge_Bobcat检查产品UOP.ToString(), requestInfo);

                        if (requestInfo.isSuccess())
                        {
                            if (JudgeResult(运行阶段.Merge_Bobcat检查产品UOP, ref requestInfo, ref mesFlowResult))
                            {
                                //设置流程执行成功
                                mesFlowResult.SetSuccess();
                                break;
                            }
                            else
                            {
                                //设置流程异常
                                mesFlowResult.SetError("Merge_Bobcat检查产品UOP步骤获取结果异常," + requestInfo.returnData);
                            }
                        }
                        else
                        {
                            //设置流程异常
                            mesFlowResult.SetError("Merge_Bobcat检查产品UOP步骤请求异常," + requestInfo.errorInfo);
                        }
                    }
                    break;
                case 运行阶段.Merge_上传MES数据:
                    {
                        //请求接口
                        RequestInfo requestInfo = httpRequest.SendRequest(RequestTool.请求类型.JSON请求, "上传产品生产数据", parameters);
                        //追加流程结果
                        mesFlowResult.requestMap.Add(运行阶段.Merge_上传MES数据.ToString(), requestInfo);

                        if (requestInfo.isSuccess())
                        {
                            if (JudgeResult(运行阶段.Merge_上传MES数据, ref requestInfo, ref mesFlowResult))
                            {
                                //设置流程执行成功
                                mesFlowResult.SetSuccess();
                                break;
                            }
                            else
                            {
                                //设置流程异常
                                mesFlowResult.SetError("Merge_上传MES数据信息步骤获取结果异常," + requestInfo.returnData);
                            }
                        }
                        else
                        {
                            //设置流程异常
                            mesFlowResult.SetError("Merge_上传MES数据步骤请求异常," + requestInfo.errorInfo);
                        }
                    }
                    break;
                case 运行阶段.Merge_提交过站:
                    {
                        //请求接口
                        RequestInfo requestInfo = httpRequest.SendRequest(RequestTool.请求类型.JSON请求, "提交过站", parameters);
                        //追加流程结果
                        mesFlowResult.requestMap.Add(运行阶段.Merge_提交过站.ToString(), requestInfo);

                        if (requestInfo.isSuccess())
                        {
                            if (JudgeResult(运行阶段.Merge_提交过站, ref requestInfo, ref mesFlowResult))
                            {
                                //设置流程执行成功
                                mesFlowResult.SetSuccess();
                                break;
                            }
                            else
                            {
                                //设置流程异常
                                mesFlowResult.SetError("Merge_提交过站信息步骤获取结果异常," + requestInfo.returnData);
                            }
                        }
                        else
                        {
                            //设置流程异常
                            mesFlowResult.SetError("Merge_提交过站步骤请求异常," + requestInfo.errorInfo);
                        }
                    }
                    break;
                case 运行阶段.Merge_哈希值上传MES:
                    {
                        //请求接口
                        RequestInfo requestInfo = httpRequest.SendRequest(RequestTool.请求类型.JSON请求, "哈希值上传MES", parameters);
                        //追加流程结果
                        mesFlowResult.requestMap.Add(运行阶段.Merge_哈希值上传MES.ToString(), requestInfo);

                        if (requestInfo.isSuccess())
                        {
                            if (JudgeResult(运行阶段.Merge_哈希值上传MES, ref requestInfo, ref mesFlowResult))
                            {
                                //设置流程执行成功
                                mesFlowResult.SetSuccess();
                                break;
                            }
                            else
                            {
                                //设置流程异常
                                mesFlowResult.SetError("Merge_哈希值上传MES信息步骤获取结果异常," + requestInfo.returnData);
                            }
                        }
                        else
                        {
                            //设置流程异常
                            mesFlowResult.SetError("Merge_哈希值上传MES步骤请求异常," + requestInfo.errorInfo);
                        }
                    }
                    break;
                case 运行阶段.Merge_哈希值MESCheck:
                    {
                        //请求接口
                        RequestInfo requestInfo = httpRequest.SendRequest(RequestTool.请求类型.JSON请求, "哈希值MESCheck", parameters);
                        //追加流程结果
                        mesFlowResult.requestMap.Add(运行阶段.Merge_哈希值MESCheck.ToString(), requestInfo);

                        if (requestInfo.isSuccess())
                        {
                            if (JudgeResult(运行阶段.Merge_哈希值MESCheck, ref requestInfo, ref mesFlowResult))
                            {
                                //设置流程执行成功
                                mesFlowResult.SetSuccess();
                                break;
                            }
                            else
                            {
                                //设置流程异常
                                mesFlowResult.SetError("Merge_哈希值MESCheck信息步骤获取结果异常," + requestInfo.returnData);
                            }
                        }
                        else
                        {
                            //设置流程异常
                            mesFlowResult.SetError("Merge_哈希值MESCheck步骤请求异常," + requestInfo.errorInfo);
                        }
                    }
                    break;
                case 运行阶段.Merge_设备点检上传MES:
                    {
                        //请求接口
                        RequestInfo requestInfo = httpRequest.SendRequest(RequestTool.请求类型.JSON请求, "设备点检上传MES", parameters);
                        //追加流程结果
                        mesFlowResult.requestMap.Add(运行阶段.Merge_设备点检上传MES.ToString(), requestInfo);

                        if (requestInfo.isSuccess())
                        {
                            if (JudgeResult(运行阶段.Merge_设备点检上传MES, ref requestInfo, ref mesFlowResult))
                            {
                                //设置流程执行成功
                                mesFlowResult.SetSuccess();
                                break;
                            }
                            else
                            {
                                //设置流程异常
                                mesFlowResult.SetError("Merge_设备点检上传MES信息步骤获取结果异常," + requestInfo.returnData);
                            }
                        }
                        else
                        {
                            //设置流程异常
                            mesFlowResult.SetError("Merge_设备点检上传MES步骤请求异常," + requestInfo.errorInfo);
                        }
                    }
                    break;
                case 运行阶段.Merge_MES上传图片:
                    {
                        //请求接口
                        RequestInfo requestInfo = httpRequest.SendRequest(RequestTool.请求类型.JSONFile请求, "上传产品图片", parameters);
                        //追加流程结果
                        mesFlowResult.requestMap.Add(运行阶段.Merge_MES上传图片.ToString(), requestInfo);

                        if (requestInfo.isSuccess())
                        {
                            if (JudgeResult(运行阶段.Merge_MES上传图片, ref requestInfo, ref mesFlowResult))
                            {
                                //设置流程执行成功
                                mesFlowResult.SetSuccess();
                                break;
                            }
                            else
                            {
                                //设置流程异常
                                mesFlowResult.SetError("Merge_MES上传图片信息步骤获取结果异常," + requestInfo.returnData);
                            }
                        }
                        else
                        {
                            //设置流程异常
                            mesFlowResult.SetError("Merge_MES上传图片步骤请求异常," + requestInfo.errorInfo);
                        }
                    }
                    break;
                case 运行阶段.Merge_获取产品定位信息:
                    {
                        //请求接口
                        RequestInfo requestInfo = httpRequest.SendRequest(RequestTool.请求类型.JSON请求, "获取产品定位信息", parameters);
                        //追加流程结果
                        mesFlowResult.requestMap.Add(运行阶段.Merge_获取产品定位信息.ToString(), requestInfo);

                        if (requestInfo.isSuccess())
                        {
                            if (JudgeResult(运行阶段.Merge_获取产品定位信息,ref requestInfo, ref mesFlowResult))
                            {
                                //设置流程执行成功
                                mesFlowResult.SetSuccess();
                                break;
                            }
                            else
                            {
                                //设置流程异常
                                mesFlowResult.SetError("Merge_获取产品定位信息步骤获取结果异常," + requestInfo.returnData);
                            }
                        }
                        else
                        {
                            //设置流程异常
                            mesFlowResult.SetError("Merge_获取产品定位信息步骤请求异常," + requestInfo.errorInfo);
                        }
                    }
                    break;
                case 运行阶段.Merge_上传首次定位成功:
                    {
                        //请求接口
                        RequestInfo requestInfo = httpRequest.SendRequest(RequestTool.请求类型.JSON请求, "上传首次定位成功", parameters);
                        //追加流程结果
                        mesFlowResult.requestMap.Add(运行阶段.Merge_上传首次定位成功.ToString(), requestInfo);

                        if (requestInfo.isSuccess())
                        {
                            //设置流程执行成功
                            mesFlowResult.SetSuccess();
                        }
                        else
                        {
                            //设置流程异常
                            mesFlowResult.SetError("Merge_上传首次定位成功步骤请求异常," + requestInfo.errorInfo);
                        }
                    }
                    break;
                case 运行阶段.Merge_上传首次定位失败:
                    {
                        //请求接口
                        RequestInfo requestInfo = httpRequest.SendRequest(RequestTool.请求类型.JSON请求, "上传定位失败", parameters);
                        //追加流程结果
                        mesFlowResult.requestMap.Add(运行阶段.Merge_上传首次定位失败.ToString(), requestInfo);

                        if (requestInfo.isSuccess())
                        {
                            //设置流程执行成功
                            mesFlowResult.SetSuccess();
                        }
                        else
                        {
                            //设置流程异常
                            mesFlowResult.SetError("Merge_上传首次定位失败步骤请求异常," + requestInfo.errorInfo);
                        }
                    }
                    break;
                case 运行阶段.Merge_上传MachineState数据至MES:
                    {
                        //请求接口
                        RequestInfo requestInfo = httpRequest.SendRequest(RequestTool.请求类型.JSON请求, "上传MachineState数据", parameters);
                        //追加流程结果
                        mesFlowResult.requestMap.Add(运行阶段.Merge_上传MachineState数据至MES.ToString(), requestInfo);
                        if (requestInfo.isSuccess())
                        {
                            //设置流程执行成功
                            mesFlowResult.SetSuccess();
                        }
                        else
                        {
                            //设置流程异常
                            mesFlowResult.SetError("Merge_上传MachineState数据至MES步骤请求异常," + requestInfo.errorInfo);
                        }
                    }
                    break;
                case 运行阶段.Merge_登录系统:
                    {
                        //请求接口
                        RequestInfo requestInfo = httpRequest.SendRequest(RequestTool.请求类型.JSON请求, "登录系统", parameters);
                        //追加流程结果
                        mesFlowResult.requestMap.Add(运行阶段.Merge_上传MachineState数据至MES.ToString(), requestInfo);
                        if (requestInfo.isSuccess())
                        {
                            if (JudgeResult(运行阶段.Merge_登录系统,ref requestInfo,ref mesFlowResult))
                            {
                                //设置流程执行成功
                                mesFlowResult.SetSuccess();
                            }
                            else
                            {
                                //设置流程异常
                                mesFlowResult.SetError("Merge_登录系统步骤请求失败," + requestInfo.returnData);
                            }
                        }
                        else
                        {
                            //设置流程异常
                            mesFlowResult.SetError("Merge_登录系统步骤请求异常," + requestInfo.errorInfo);
                        }
                    }
                    break;
                case 运行阶段.Merge_获取胶阀SN:
                    {
                        //请求接口
                        RequestInfo requestInfo = httpRequest.SendRequest(RequestTool.请求类型.JSON请求, "获取胶阀SN", parameters);
                        //追加流程结果
                        mesFlowResult.requestMap.Add(运行阶段.Merge_获取胶阀SN.ToString(), requestInfo);
                        if (requestInfo.isSuccess())
                        {
                            //接口返回true 并且 消息里面有数据
                            if (JudgeResult(运行阶段.Merge_获取胶阀SN,ref requestInfo,ref mesFlowResult))
                            {
                                //设置流程执行成功
                                mesFlowResult.SetSuccess();
                                break;
                            }
                            else
                            {
                                //设置流程异常
                                mesFlowResult.SetError("Merge_获取胶阀SN步骤获取结果异常," + requestInfo.returnData);
                            }
                        }
                        else
                        {
                            //设置流程异常
                            mesFlowResult.SetError("Merge_获取胶阀SN步骤请求异常," + requestInfo.errorInfo);
                        }
                    }
                    break;
                case 运行阶段.Merge_获取喷嘴健康信息:
                    {
                        //请求接口
                        RequestInfo requestInfo = httpRequest.SendRequest(RequestTool.请求类型.JSON请求, "获取喷嘴健康信息", parameters);
                        //追加流程结果
                        mesFlowResult.requestMap.Add(运行阶段.Merge_获取喷嘴健康信息.ToString(), requestInfo);
                        if (requestInfo.isSuccess())
                        {
                            if (JudgeResult(运行阶段.Merge_获取喷嘴健康信息,ref requestInfo,ref mesFlowResult))
                            {
                                //设置流程执行成功
                                mesFlowResult.SetSuccess();
                                break;
                            }
                            else
                            {
                                //设置流程异常信息
                                mesFlowResult.SetError("Merge_获取喷嘴健康信息步骤获取结果异常," + requestInfo.returnData);
                            }
                        }
                        else
                        {
                            //设置流程异常信息
                            mesFlowResult.SetError("Merge_获取喷嘴健康信息步骤请求异常," + requestInfo.errorInfo);
                        }
                    }
                    break;
                case 运行阶段.Merge_获取胶阀使用信息:
                    {
                        //请求接口
                        RequestInfo requestInfo = httpRequest.SendRequest(RequestTool.请求类型.JSON请求, "获取胶阀使用信息", parameters);
                        //追加流程结果
                        mesFlowResult.requestMap.Add(运行阶段.Merge_获取胶阀使用信息.ToString(), requestInfo);
                        if (requestInfo.isSuccess())
                        {
                            if (JudgeResult(运行阶段.Merge_获取胶阀使用信息,ref requestInfo,ref mesFlowResult))
                            {
                                //设置流程执行成功
                                mesFlowResult.SetSuccess();
                                break;
                            }
                            else
                            {
                                //设置流程异常
                                mesFlowResult.SetError("Merge_获取胶阀使用信息步骤获取结果异常," + requestInfo.returnData);
                            }
                        }
                        else
                        {
                            //设置流程异常
                            mesFlowResult.SetError("Merge_获取胶阀使用信息步骤请求异常," + requestInfo.errorInfo);
                        }
                    }
                    break;
                case 运行阶段.Merge_绑定胶阀与喷嘴:
                    {
                        //请求接口
                        RequestInfo requestInfo = httpRequest.SendRequest(RequestTool.请求类型.JSON请求, "绑定胶阀与喷嘴", parameters);
                        //追加流程结果
                        mesFlowResult.requestMap.Add(运行阶段.Merge_绑定胶阀与喷嘴.ToString(), requestInfo);
                        if (requestInfo.isSuccess())
                        {
                            if (requestInfo.returnData == "" || requestInfo.returnData.ToUpper().Contains("NG"))
                            {
                                //设置流程异常
                                mesFlowResult.SetError("Merge_绑定胶阀与喷嘴步骤获取结果异常," + requestInfo.returnData);
                            }
                            else
                            {
                                //设置流程执行成功
                                mesFlowResult.SetSuccess();
                                break;
                            }
                        }
                        else
                        {
                            //设置流程异常
                            mesFlowResult.SetError("Merge_绑定胶阀与喷嘴步骤请求异常," + requestInfo.errorInfo);
                        }
                    }
                    break;
                case 运行阶段.Merge_上传MES网IP:
                    {
                        //请求接口
                        RequestInfo requestInfo = httpRequest.SendRequest(RequestTool.请求类型.JSON请求, "上传MES网IP", parameters);
                        //追加流程结果
                        mesFlowResult.requestMap.Add(运行阶段.Merge_上传MES网IP.ToString(), requestInfo);
                        if (requestInfo.isSuccess())
                        {
                            //设置流程执行成功
                            mesFlowResult.SetSuccess();
                        }
                        else
                        {
                            //设置流程异常
                            mesFlowResult.SetError("Merge_上传MES网IP步骤请求异常," + requestInfo.errorInfo);
                        }
                    }
                    break;
            }

            //执行完成后,将数据更新到mergeResults结果集中
            UpdataMESFlowResult(mesFlowResult);
        }

        /// <summary>
        /// 对反馈结果进行判定以及处理数据
        /// </summary>
        /// <returns>true 判定结果OK false 判定结果NG</returns>
        public bool JudgeResult(运行阶段 step,ref RequestInfo requestInfo,ref MESFlowResult mesFlowResult)
        {
            switch (step)
            {
                //Add20250211
                case 运行阶段.Merge_UC获取SN:
                    {
                        ///MES反馈结果 {"Result":true,"Retmsg":"SN=****************"}
                        if (requestInfo.returnData.Contains("true") && requestInfo.returnData.Contains("SN="))
                        {
                            //截取SN
                            int SNStart = requestInfo.returnData.IndexOf("SN=");
                            string sn = requestInfo.returnData.Substring(SNStart + 3, requestInfo.returnData.Length - SNStart - 3 - 2);
                            //将SN存储进入流程结果输出参数中
                            mesFlowResult.outParameters.Add("产品码", sn);

                            return true;
                        }
                    }
                    break;
                //Add20250704
                case 运行阶段.Merge_串机上传机台状态:
                    {
                        if (requestInfo.returnData.ToUpper().Contains("\"RESULT\":TRUE"))
                        {
                            return true;
                        }
                    }
                    break;
                case 运行阶段.Merge_获取其他机台状态:
                    {
                        MESResultBean resultBean = new MESResultBean();
                        resultBean = (MESResultBean)JsonConvert.DeserializeObject(requestInfo.returnData, resultBean.GetType());
                        if (resultBean.Result && resultBean.RetMsg != "")
                        {
                            string[] results =  resultBean.RetMsg.Split(',');
                            string Selfstation = mesFlowResult.parameters["机台号"].Split('_')[3];
                            foreach (string s in results) 
                            {
                                if (s.Contains(Selfstation) && !mesFlowResult.outParameters.ContainsKey("850#"+ s.Split('_')[2]))
                                {
                                    string MachineState =s.Substring(s.IndexOf("=") + 1);
                                    mesFlowResult.outParameters.Add("850#" + s.Split('_')[2], MachineState);
                                }
                            }
                            if (!mesFlowResult.outParameters.ContainsKey("850#1"))
                                mesFlowResult.outParameters.Add("850#1", "0");
                            if (!mesFlowResult.outParameters.ContainsKey("850#2"))
                                mesFlowResult.outParameters.Add("850#2", "0");
                            if (!mesFlowResult.outParameters.ContainsKey("850#3"))
                                mesFlowResult.outParameters.Add("850#3", "0");
                            if (!mesFlowResult.outParameters.ContainsKey("850#4"))
                                mesFlowResult.outParameters.Add("850#4", "0");
                            return true;
                        }
                    }
                    break;
                case 运行阶段.Merge_Wip:
                    {
                        if (requestInfo.returnData.ToUpper().Contains("TRUE"))
                        {
                            int start = requestInfo.returnData.IndexOf("=");
                            int end = requestInfo.returnData.LastIndexOf("\"");
                            string result = requestInfo.returnData.Substring(start + 1, end - start - 1);
                            mesFlowResult.outParameters.Add("WIP数量", result);
                            return true;
                        }
                    }
                    break;

                case 运行阶段.Merge_检查产品SN类型:
                    {
                        if ((parameters["E"].ToUpper() == "TRUE" && requestInfo.returnData.ToUpper().Contains("PART_TYPE=E")) ||
                                (parameters["M"].ToUpper() == "TRUE" && requestInfo.returnData.ToUpper().Contains("PART_TYPE=M")))
                        {
                            //将产品类型存储进入流程结果输出参数中
                            mesFlowResult.outParameters.Add("产品类型", requestInfo.returnData.ToUpper().Contains("PART_TYPE=E") ? "E" : "M");
                            return true;
                        }
                    }
                    break ;
                case 运行阶段.Merge_UOP产品SN:
                    {
                        if (requestInfo.returnData.ToUpper().Contains("\"RESULT\":TRUE"))
                        {
                            return true;
                        }
                    }
                    break;
                case 运行阶段.Merge_二次UOP产品SN:
                    {
                        if (requestInfo.returnData.ToUpper().Contains("\"RESULT\":TRUE"))
                        {
                            return true;
                        }
                    }
                    break;

                case 运行阶段.Merge_Bobcat检查产品UOP:
                    {
                        if (requestInfo.returnData.ToUpper().Contains("UNIT_PROCESS_CHECK=OK"))
                        {
                            return true;  //unit_process_check=OK
                        }
                    }
                    break;
                case 运行阶段.Merge_上传MES数据:
                    {
                        if (requestInfo.returnData.ToUpper().Contains("\"RESULT\":TRUE"))
                        {
                            return true;
                        }
                    }
                    break;
                case 运行阶段.Merge_MES上传图片:
                    {
                        if (requestInfo.returnData.ToUpper().Contains("\"RESULT\":TRUE"))
                        {
                            return true;
                        }
                    }
                    break;
                case 运行阶段.Merge_提交过站:
                    {
                        if (requestInfo.returnData.ToUpper().Contains("\"RESULT\":TRUE"))
                        {
                            return true;
                        }
                    }
                    break;
                case 运行阶段.Merge_哈希值上传MES:
                    {
                        if (requestInfo.returnData.ToUpper().Contains("\"RESULT\":TRUE"))
                        {
                            return true;
                        }
                    }
                    break;
                case 运行阶段.Merge_哈希值MESCheck:
                    {
                        if (requestInfo.returnData.ToUpper().Contains("\"RESULT\":TRUE"))
                        {
                            return true;
                        }
                    }
                    break;
                case 运行阶段.Merge_设备点检上传MES:
                    {
                        if (requestInfo.returnData.ToUpper().Contains("\"RESULT\":TRUE"))
                        {
                            return true;
                        }
                    }
                    break;

                case 运行阶段.Merge_获取产品定位信息:
                    {
                        //将MES反馈数据转换为对象
                        MESResultBean resultBean = new MESResultBean();
                        resultBean = (MESResultBean)JsonConvert.DeserializeObject(requestInfo.returnData, resultBean.GetType());
                        //接口返回true 并且 消息里面有数据
                        if (resultBean.Result && resultBean.RetMsg.Contains("="))
                        {
                            string[] msgs = resultBean.RetMsg.Split('=');
                            int reurnLocateNumber = 1;
                            try
                            {
                                reurnLocateNumber = int.Parse(msgs[1].Trim());
                                reurnLocateNumber = reurnLocateNumber < 1 ? 1 : reurnLocateNumber;
                            }
                            catch (Exception) { }

                            //将接口返回结果加入反馈字典中
                            mesFlowResult.outParameters.Add("当前定位次数", reurnLocateNumber.ToString());
                            return true;
                        }
                    }
                    break;
                case 运行阶段.Merge_登录系统:
                    {
                        if (requestInfo.returnData.Contains("Name") && requestInfo.returnData.Contains("true"))
                        {
                            //组合参数
                            string[] resultArray = requestInfo.returnData.Split('=', ',', '\"');
                            mesFlowResult.outParameters.Add("用户名", resultArray[7]);
                            mesFlowResult.outParameters.Add("级别", resultArray[9]);
                            mesFlowResult.outParameters.Add("方法", resultArray[11]);
                            return true;
                        }
                    }
                    break;
                case 运行阶段.Merge_获取胶阀SN:
                    {
                        //将MES反馈数据转换为对象
                        MESResultBean resultBean = new MESResultBean();
                        resultBean = (MESResultBean)JsonConvert.DeserializeObject(requestInfo.returnData, resultBean.GetType());

                        //接口返回true 并且 消息里面有数据
                        if (resultBean.Result && resultBean.RetMsg.Contains("="))
                        {
                            string[] msgs = resultBean.RetMsg.Split('=');
                            string glueSN = msgs[1].Trim();
                            //将接口返回结果加入反馈字典中
                            mesFlowResult.outParameters.Add("胶阀SN", glueSN);
                            return true;
                        }
                    }
                    break;
                case 运行阶段.Merge_获取喷嘴健康信息:
                    {
                        //将MES反馈数据转换为对象
                        MESResultBean resultBean = new MESResultBean();
                        resultBean = (MESResultBean)JsonConvert.DeserializeObject(requestInfo.returnData, resultBean.GetType());
                        string[] msg = resultBean.RetMsg.Split(':');
                        string[] details = msg[1].Split(',');
                        if (resultBean.Result && msg[0].ToUpper() == "OK" && msg.Length >= 2)
                        {
                            //喷嘴的维护时间,喷嘴的剩余时间
                            decimal maintain = 0, remaining = 0;
                            for (int i = 0; i < details.Length; i++)
                            {
                                string[] nums = details[i].Split('=');
                                if (nums.Length >= 2)
                                {
                                    switch (nums[0].ToUpper().Trim())
                                    {
                                        case "MAINTAIN_TIME":
                                            //maintain = ConvertHelper.GetDef_Dec(nums[1].Trim());
                                            break;
                                        case "REMAINING_TIME":
                                            //remaining = ConvertHelper.GetDef_Dec(nums[1].Trim());
                                            break;
                                    }
                                }
                            }

                            //将接口返回结果加入反馈字典中
                            mesFlowResult.outParameters.Add("维护时间", maintain.ToString("0.000"));
                            mesFlowResult.outParameters.Add("剩余时间", remaining.ToString("0.000"));
                            return true;
                        }
                    }
                    break;
            }
            return false;
        }

        #region MES接口返回数据转换类

        /// <summary>
        /// 常规实体
        /// </summary>
        public class MESResultBean
        {
            public bool Result { get; set; }
            public string RetMsg { get; set; }
        }

        #endregion

    }
}
