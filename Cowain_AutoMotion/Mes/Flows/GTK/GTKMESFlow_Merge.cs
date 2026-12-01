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
using System.Text;
using System.Threading.Tasks;
using static Cowain_AutoMotion.Mes.MESAndHIVEType;

namespace Cowain_AutoMotion.Mes
{
    /// <summary>
    /// GTK 独立的MES方法聚合再此MES流程中
    /// </summary>
    public class GTKMESFlow_Merge : MESFlowBase
    {

        /// <summary>
        /// 构造方法
        /// 同步执行父类构造
        /// </summary>
        /// <param name="mesRequest">MES请求类</param>
        /// /// <param name="mesRequest">MES请求类</param>
        public GTKMESFlow_Merge(HTTPRequest mesRequest) : base()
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
        public Dictionary<运行阶段, MESFlowResult> mergeResults = new Dictionary<运行阶段, MESFlowResult>();

        /// <summary>
        /// 启动流程
        /// </summary>
        public void Action(运行阶段 cmd, Dictionary<string, string> parameters)
        {
            lock (locker)
            {
                //初始化流程执行结果
                MESFlowResult mesFlowResult = new MESFlowResult(cmd, parameters);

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
            return new MESFlowResult(cmd, null, MESFlowResult.FlowRunStatus.error, cmd.ToString() + "步骤执行结果不存在");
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
            if (mesFlowResult == null)
            {
                return;
            }
            parameters = mesFlowResult.parameters;

            switch (mesFlowResult.step)
            {
                case 运行阶段.Merge_MES上传图片:
                    {
                        //根据 "MES上传图片" 配置文件是否存在来判断是否启用
                        if (!httpRequest.CheckConfigFileIsExist("MES上传图片"))
                        {
                            //设置流程异常
                            mesFlowResult.SetError("Merge_MES上传图片步骤请求异常,MES上传图片配置文件不存在!");
                            break;
                        }

                        //处理文件数据
                        List<string> filePaths = new List<string>();

                        if (parameters.ContainsKey("MES图片文件夹地址"))
                        {
                            string imgPath = parameters["MES图片文件夹地址"];
                            if (imgPath != null && imgPath != "" && Directory.Exists(imgPath))
                            {
                                filePaths = Directory.GetFiles(imgPath).ToList();
                            }

                            //未检查到文件
                            if (filePaths.Count == 0)
                            {
                                //设置流程异常
                                mesFlowResult.SetError("Merge_MES上传图片步骤未找到文件," + imgPath);
                                break;
                            }
                        }

                        //请求接口
                        RequestInfo requestInfo = httpRequest.SendRequest(RequestTool.请求类型.GTK上传图片请求, "MES上传图片", parameters, filePaths);
                        //追加流程结果
                        mesFlowResult.requestMap.Add(运行阶段.Merge_MES上传图片.ToString(), requestInfo);

                        if (requestInfo.isSuccess())
                        {
                            //if (JudgeResult(ref requestInfo))
                            //{
                            //进入最后的步骤-设置流程执行成功
                            mesFlowResult.SetSuccess();
                            //}
                            //else
                            //{
                            //    //设置流程异常信息
                            //    mesFlowResult.SetError("Merge_MES上传图片步骤获取结果异常," + requestInfo.returnData);
                            //}
                        }
                        else
                        {
                            //设置流程异常信息
                            mesFlowResult.SetError("Merge_MES上传图片步骤请求异常," + requestInfo.errorInfo);
                        }
                    }
                    break;
                case 运行阶段.检查追溯:
                    {
                        //请求接口
                        RequestInfo requestInfo = httpRequest.SendRequest(RequestTool.请求类型.JSON请求, "检查追溯信息", parameters);
                        //追加流程结果
                        mesFlowResult.requestMap.Add(运行阶段.检查追溯.ToString(), requestInfo);
                        if (requestInfo.isSuccess())
                        {
                            if (JudgeResult(运行阶段.检查追溯, ref requestInfo, ref mesFlowResult))
                            {
                                //设置流程执行成功
                                mesFlowResult.SetSuccess();
                            }
                            else
                            {
                                //设置流程异常
                                mesFlowResult.SetError("检查追溯步骤获取结果异常," + requestInfo.returnData);
                            }
                        }
                        else
                        {
                            //设置流程异常
                            mesFlowResult.SetError("检查追溯步骤请求异常," + requestInfo.errorInfo);
                        }
                    }
                    break;
                case 运行阶段.Merge_MES检测前站开始时间:
                    {
                        //请求接口
                        RequestInfo requestInfo = httpRequest.SendRequest(RequestTool.请求类型.JSON请求, "检测前站开始时间", parameters);
                        //追加流程结果
                        mesFlowResult.requestMap.Add(运行阶段.Merge_MES检测前站开始时间.ToString(), requestInfo);
                        if (requestInfo.isSuccess())
                        {
                            if (JudgeResult(运行阶段.Merge_MES检测前站开始时间, ref requestInfo, ref mesFlowResult))
                            {
                                //设置流程执行成功
                                mesFlowResult.SetSuccess();
                            }
                            else
                            {
                                //设置流程异常
                                mesFlowResult.SetError("Merge_MES检测前站开始时间步骤获取结果异常," + requestInfo.returnData);
                            }
                        }
                        else
                        {
                            //设置流程异常
                            mesFlowResult.SetError("Merge_MES检测前站开始时间步骤请求异常," + requestInfo.errorInfo);
                        }
                    }
                    break;
                    
                case 运行阶段.Merge_获取MES令牌:
                    {
                        //请求接口
                        RequestInfo requestInfo = httpRequest.SendRequest(RequestTool.请求类型.JSON请求, "登录MES", parameters);
                        //追加流程结果
                        mesFlowResult.requestMap.Add(运行阶段.Merge_获取MES令牌.ToString(), requestInfo);
                        if (requestInfo.isSuccess())
                        {
                            if (JudgeResult(运行阶段.Merge_获取MES令牌, ref requestInfo, ref mesFlowResult))
                            {
                                //设置流程执行成功
                                mesFlowResult.SetSuccess();
                            }
                            else 
                            {
                                //设置流程异常
                                mesFlowResult.SetError("Merge_MES登录步骤获取结果异常," + requestInfo.returnData);
                            }
                        }
                        else
                        {
                            //设置流程异常
                            mesFlowResult.SetError("Merge_MES登录步骤请求异常," + requestInfo.errorInfo);
                        }
                    }
                    break;
                case 运行阶段.Merge_资质管控:
                    {
                        //请求接口
                        RequestInfo requestInfo = httpRequest.SendRequest(RequestTool.请求类型.JSON请求, "资质管控", parameters);
                        //追加流程结果
                        mesFlowResult.requestMap.Add(运行阶段.Merge_资质管控.ToString(), requestInfo);
                        if (requestInfo.isSuccess())
                        {
                            if (JudgeResult(运行阶段.Merge_资质管控, ref requestInfo, ref mesFlowResult))
                            {
                                //设置流程执行成功
                                mesFlowResult.SetSuccess();
                            }
                            else
                            {
                                //设置流程异常
                                mesFlowResult.SetError("Merge_资质管控步骤获取结果异常," + requestInfo.returnData);
                            }
                        }
                        else
                        {
                            //设置流程异常
                            mesFlowResult.SetError("Merge_资质管控步骤请求异常," + requestInfo.errorInfo);
                        }
                    }
                    break;
                    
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
                        RequestInfo requestInfo = httpRequest.SendRequest(RequestTool.请求类型.JSON请求, "UOP产品", parameters);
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
                        RequestInfo requestInfo = httpRequest.SendRequest(RequestTool.请求类型.JSON请求, "UOP产品", parameters);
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
                        RequestInfo requestInfo = httpRequest.SendRequest(RequestTool.请求类型.JSON请求, "Bobcat检查产品UOP", parameters);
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
                        RequestInfo requestInfo = httpRequest.SendRequest(RequestTool.请求类型.JSON请求, "上传参数信息", parameters);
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
                case 运行阶段.Merge_NG载具上传:
                    {
                        //请求接口
                        RequestInfo requestInfo = httpRequest.SendRequest(RequestTool.请求类型.JSON请求, "NG载具上传", parameters);
                        //追加流程结果
                        mesFlowResult.requestMap.Add(运行阶段.Merge_NG载具上传.ToString(), requestInfo);

                        if (requestInfo.isSuccess())
                        {
                            if (JudgeResult(运行阶段.Merge_NG载具上传, ref requestInfo, ref mesFlowResult))
                            {
                                //设置流程执行成功
                                mesFlowResult.SetSuccess();
                                break;
                            }
                            else
                            {
                                //设置流程异常
                                mesFlowResult.SetError("Merge_NG载具上传信息步骤获取结果异常," + requestInfo.returnData);
                            }
                        }
                        else
                        {
                            //设置流程异常
                            mesFlowResult.SetError("Merge_NG载具上传步骤请求异常," + requestInfo.errorInfo);
                        }
                    }
                    break;
                case 运行阶段.Merge_哈希值上传MES:
                    {
                        //请求接口
                        RequestInfo requestInfo = httpRequest.SendRequest(RequestTool.请求类型.JSON请求, "上传HASH值", parameters);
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
                        RequestInfo requestInfo = httpRequest.SendRequest(RequestTool.请求类型.JSON请求, "检查HASH值", parameters);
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
                case 运行阶段.Merge_获取产品定位信息:
                    {
                        //请求接口
                        RequestInfo requestInfo = httpRequest.SendRequest(RequestTool.请求类型.JSON请求, "获取产品定位信息", parameters);
                        //追加流程结果
                        mesFlowResult.requestMap.Add(运行阶段.Merge_获取产品定位信息.ToString(), requestInfo);

                        if (requestInfo.isSuccess())
                        {
                            if (JudgeResult(运行阶段.Merge_获取产品定位信息, ref requestInfo, ref mesFlowResult))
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
                        RequestInfo requestInfo = httpRequest.SendRequest(RequestTool.请求类型.JSON请求, "登录权限", parameters);
                        //追加流程结果
                        mesFlowResult.requestMap.Add(运行阶段.Merge_登录系统.ToString(), requestInfo);
                        if (requestInfo.isSuccess())
                        {
                            if (JudgeResult(运行阶段.Merge_登录系统, ref requestInfo, ref mesFlowResult))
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
                case 运行阶段.Merge_登录系统2:
                    {
                        //请求接口
                        RequestInfo requestInfo = httpRequest.SendRequest(RequestTool.请求类型.JSON请求, "登录权限2", parameters);
                        //追加流程结果
                        mesFlowResult.requestMap.Add(运行阶段.Merge_登录系统2.ToString(), requestInfo);
                        if (requestInfo.isSuccess())
                        {
                            if (JudgeResult(运行阶段.Merge_登录系统2, ref requestInfo, ref mesFlowResult))
                            {
                                //设置流程执行成功
                                mesFlowResult.SetSuccess();
                            }
                            else
                            {
                                //设置流程异常
                                mesFlowResult.SetError("Merge_登录系统2步骤请求失败," + requestInfo.returnData);
                            }
                        }
                        else
                        {
                            //设置流程异常
                            mesFlowResult.SetError("Merge_登录系统2步骤请求异常," + requestInfo.errorInfo);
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
                            if (JudgeResult(运行阶段.Merge_获取胶阀SN, ref requestInfo, ref mesFlowResult))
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
                            if (JudgeResult(运行阶段.Merge_获取喷嘴健康信息, ref requestInfo, ref mesFlowResult))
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
                            if (JudgeResult(运行阶段.Merge_获取胶阀使用信息, ref requestInfo, ref mesFlowResult))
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
        public bool JudgeResult(运行阶段 step, ref RequestInfo requestInfo, ref MESFlowResult mesFlowResult)
        {
            switch (step)
            {
                case 运行阶段.检查追溯:
                    {
                      
                        //解析方法
                        List<string> dataList = RequestTool.GTKAnanlysisString(requestInfo.returnData);

                        bool resultBool = false;

                        for (int i = 0; i < dataList.Count; i++)
                        {
                            if (dataList[i] == "cmd")
                            {
                                if (dataList[i + 1] != "-1")
                                {
                                    resultBool = true;
                                }
                            }
                        }
                        return resultBool;
                    }
                case 运行阶段.Merge_MES检测前站开始时间:
                    {

                        //解析方法
                        List<string> dataList = RequestTool.GTKAnanlysisString(requestInfo.returnData);

                        bool resultBool = false;

                        for (int i = 0; i < dataList.Count; i++)
                        {
                            if (dataList[i] == "SECTION_TIME")
                            {
                                if (dataList[i + 1] != "NULL")
                                {
                                    mesFlowResult.outParameters.Add("前站过站时间", dataList[i + 1]+":"+ dataList[i + 2]+":"+ dataList[i + 3]);
                                    resultBool = true;
                                }
                                else
                                {
                                    mesFlowResult.outParameters.Add("前站过站时间", "NA");
                                }

                            }
                        }
                        return resultBool;
                    }
                    
                case 运行阶段.Merge_获取MES令牌:
                    {
                        //解析方法
                        List<string> dataList = RequestTool.GTKAnanlysisString(requestInfo.returnData);

                        bool resultBool = false;

                        for (int i = 0; i < dataList.Count; i++)
                        {
                            if (dataList[i] == "cmd")
                            {
                                if (dataList[i + 1] == "4")
                                {
                                    resultBool = true;
                                }
                            }
                            if (dataList[i] == "Hwd")
                            {
                                mesFlowResult.outParameters.Add("令牌", dataList[i + 1]);
                            }
                        }
                        return resultBool;
                    }
                case 运行阶段.Merge_资质管控:
                    {
                        //解析方法
                        List<string> dataList = RequestTool.GTKAnanlysisString(requestInfo.returnData);

                        bool resultBool = false;

                        for (int i = 0; i < dataList.Count; i++)
                        {
                            if (dataList[i] == "Result")
                            {
                                if (dataList[i + 1] == "OK")
                                {
                                    resultBool = true;
                                }
                            }
                        }
                        return resultBool;
                    }
                case 运行阶段.Merge_UC获取SN:
                    { 
                        //解析方法
                        List<string> dataList = RequestTool.GTKAnanlysisString(requestInfo.returnData);

                        bool resultBool = false;
                        for (int i = 0; i < dataList.Count; i++)
                        {
                            if (dataList[i] == "SN")
                            {
                                if (dataList[i + 1] != "")
                                {
                                    mesFlowResult.outParameters.Add("产品码", dataList[i + 1]);
                                    resultBool = true;
                                }
                            }
                        }
                        return resultBool;
                    }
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
                    break;
                case 运行阶段.Merge_UOP产品SN:
                    {
                        //解析方法
                        List<string> dataList = RequestTool.GTKAnanlysisString(requestInfo.returnData);

                        bool resultBool = false;
                        for (int i = 0; i < dataList.Count; i++)
                        {
                            if (dataList[i] == "Result")
                            {
                                if (dataList[i + 1] == "OK")
                                {
                                    resultBool = true;
                                }
                            }
                        }
                        return resultBool;
                    }
                case 运行阶段.Merge_二次UOP产品SN:
                    {
                        //解析方法
                        List<string> dataList = RequestTool.GTKAnanlysisString(requestInfo.returnData);

                        bool resultBool = false;
                        for (int i = 0; i < dataList.Count; i++)
                        {
                            if (dataList[i] == "Result")
                            {
                                if (dataList[i + 1] == "OK")
                                {
                                    resultBool = true;
                                }
                            }
                        }
                        return resultBool;
                    }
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
                        //解析方法
                        List<string> dataList = RequestTool.GTKAnanlysisString(requestInfo.returnData);

                        bool resultBool = false;
                        for (int i = 0; i < dataList.Count; i++)
                        {
                            if (dataList[i] == "Result")
                            {
                                if (dataList[i + 1] == "OK")
                                {
                                    resultBool = true;
                                }
                            }
                        }
                        return resultBool;
                    }
                case 运行阶段.Merge_提交过站:
                    {
                        //解析方法
                        List<string> dataList = RequestTool.GTKAnanlysisString(requestInfo.returnData);

                        bool resultBool = false;

                        for (int i = 0; i < dataList.Count; i++)
                        {
                            if (dataList[i] == "Result")
                            {
                                if (dataList[i + 1] == "OK")
                                {
                                    resultBool = true;
                                }
                            }
                        }
                        return resultBool;
                    }
                case 运行阶段.Merge_NG载具上传:
                    {
                        //解析方法
                        List<string> dataList = RequestTool.GTKAnanlysisString(requestInfo.returnData);

                        bool resultBool = false;

                        for (int i = 0; i < dataList.Count; i++)
                        {
                            if (dataList[i] == "Result")
                            {
                                if (dataList[i + 1] == "OK")
                                {
                                    resultBool = true;
                                }
                            }
                        }
                        return resultBool;
                    }
                case 运行阶段.Merge_哈希值上传MES:
                    {
                        //解析方法
                        List<string> dataList = RequestTool.GTKAnanlysisString(requestInfo.returnData);
                        for (int i = 0; i < dataList.Count; i++)
                        {
                            if (dataList[i] == "Result")
                            {
                                if (dataList[i + 1] == "true")
                                {
                                    return true;
                                }
                            }
                        }
                    }
                    break;
                case 运行阶段.Merge_哈希值MESCheck:
                    {
                        //解析方法
                        List<string> dataList = RequestTool.GTKAnanlysisString(requestInfo.returnData);
                        for (int i = 0; i < dataList.Count; i++)
                        {
                            if (dataList[i] == "Result")
                            {
                                if (dataList[i + 1] == "true")
                                {
                                    return true;
                                }
                            }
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
                case 运行阶段.Merge_登录系统:
                    {
                        //解析方法
                        List<string> dataList = RequestTool.GTKAnanlysisString(requestInfo.returnData);

                        bool resultBool = false;

                        for (int i = 0; i < dataList.Count; i++)
                        {
                            if (dataList[i] == "Result")
                            {
                                if (dataList[i + 1] == "OK")
                                {
                                    if (dataList[i + 4].Contains("Access_Level"))
                                    {
                                        mesFlowResult.outParameters.Add("用户名", dataList[i+3].Split('=')[1]);
                                        mesFlowResult.outParameters.Add("级别", dataList[i+4].Split('=')[1]);
                                        mesFlowResult.outParameters.Add("方法", dataList[i+5].Split('=')[1]);
                                        resultBool = true;
                                    }
                                    
                                }
                            }
                        }
                        return resultBool;
                    }
                case 运行阶段.Merge_登录系统2:
                    {
                        //解析方法
                        List<string> dataList = RequestTool.GTKAnanlysisString(requestInfo.returnData);

                        bool resultBool = false;

                        for (int i = 0; i < dataList.Count; i++)
                        {
                            if (dataList[i] == "Result")
                            {
                                if (dataList[i + 1] == "OK")
                                {
                                    resultBool = true;
                                }
                            }
                        }
                        return resultBool;
                    }
            }
            return false;
        }
        
    }
}
