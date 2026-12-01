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
using static Cowain_AutoMotion.Mes.MESAndHIVEType;
using static HslCommunication.Profinet.Knx.KnxCode;

namespace Cowain_AutoMotion.Mes
{
    /// <summary>
    /// GTK 产品进入生产流程后的MES流程
    /// </summary>
    public class GTKMESFlow_AfterProduction : MESFlowBase
    {

        /// <summary>
        /// 构造方法
        /// 同步执行父类构造
        /// </summary>
        /// <param name="mesRequest">MES请求类</param>
        public GTKMESFlow_AfterProduction(HTTPRequest mesRequest) : base()
        {
            this.httpRequest = mesRequest;

            //初始化HIVEMES流程
            hiveMesFlow = new HIVEFlow();
        }

        #region 属性

        /// <summary>
        /// MES步骤
        /// </summary>
        public enum MESStep
        {
            待命,

            清除临时表,
            上传前龙门设备BOM,
            上传后龙门设备BOM,

            上传复检结果,
            上传参数信息,
            检查追溯信息,
            上传HIVEData,
            提交过站,
        }

        //MES请求类
        HTTPRequest httpRequest;
        //流程执行结果
        public MESFlowResult mesFlowResult;
        //当前运行步骤
        public MESStep mesStep = MESStep.待命;

        //HIVEMES流程
        public IMESFlow hiveMesFlow;

        //运行次数
        public int runCount = 1;

        #endregion

        /// <summary>
        /// 启动流程
        /// 
        /// </summary>
        public void Action(Dictionary<string, string> parameters)
        {
            //更新参数
            this.parameters = parameters;
            //初始化流程执行结果
            mesFlowResult = new MESFlowResult(运行阶段.生产后MES流程, parameters);
            //初始化步骤
            mesStep = MESStep.上传复检结果;

            //初始化运行次数
            runCount = 1;
        }

        /// <summary>
        /// 判断流程是否执行完成
        /// </summary>
        override public bool IsIdle()
        {
            return mesStep == MESStep.待命;
        }

        /// <summary>
        /// 循环执行步骤
        /// </summary>
        override public void StepLoop()
        {
            //switch (mesStep)
            //{
            //    case MESStep.清除临时表:
            //        {
            //            //请求接口
            //            RequestInfo requestInfo = httpRequest.SendRequest(RequestTool.请求类型.URL请求, "清除临时表", parameters);
            //            //追加流程结果
            //            mesFlowResult.requestMap.Add(MESStep.清除临时表.ToString(), requestInfo);

            //            if (requestInfo.isSuccess())
            //            {
            //                if (JudgeResult(ref requestInfo))
            //                {
            //                    //进入下一步骤
            //                    mesStep = MESStep.上传前龙门设备BOM;
            //                    break;
            //                }
            //                else
            //                {
            //                    //设置流程异常信息
            //                    mesFlowResult.SetError("清除临时表步骤获取结果异常," + requestInfo.returnData);
            //                }
            //            }
            //            else
            //            {
            //                //设置流程异常信息
            //                mesFlowResult.SetError("清除临时表步骤请求异常," + requestInfo.errorInfo);
            //            }
            //            //未获得正确SN回复,结束流程后续步骤
            //            mesStep = MESStep.待命;
            //        }
            //        break;
            //    case MESStep.上传前龙门设备BOM:
            //        {
            //            if (parameters["龙门工作类型"].ToUpper() == "后龙门")
            //            {
            //                //直接进入下一步骤
            //                mesStep = MESStep.上传后龙门设备BOM;
            //                break;
            //            }

            //            if (parameters.ContainsKey("前后龙门MES胶水码"))
            //            {
            //                parameters.Remove("前后龙门MES胶水码");
            //            }
            //            parameters.Add("前后龙门MES胶水码", parameters["前龙门胶水码"]);

            //            //请求接口
            //            RequestInfo requestInfo = httpRequest.SendRequest(RequestTool.请求类型.URL请求, "上传设备BOM", parameters);
            //            //追加流程结果
            //            mesFlowResult.requestMap.Add(MESStep.上传前龙门设备BOM.ToString(), requestInfo);

            //            if (requestInfo.isSuccess())
            //            {
            //                if (JudgeResult(ref requestInfo))
            //                {
            //                    //进入下一步骤
            //                    mesStep = MESStep.上传后龙门设备BOM;
            //                    //初始化执行次数为1
            //                    runCount = 1;
            //                    break;
            //                }
            //                else
            //                {
            //                    //设置流程异常信息
            //                    mesFlowResult.SetError("上传前龙门设备BOM步骤获取结果异常," + requestInfo.returnData);
            //                }
            //            }
            //            else
            //            {
            //                if (requestInfo.errorInfo.Contains("超时") && runCount < 3)
            //                {
            //                    //执行次数+1
            //                    runCount += 1;
            //                    mesStep = MESStep.清除临时表;
            //                    break;
            //                }

            //                //设置流程异常信息
            //                mesFlowResult.SetError("上传前龙门设备BOM步骤请求异常," + requestInfo.errorInfo);
            //            }

            //            //未获得正确SN回复,结束流程后续步骤
            //            mesStep = MESStep.待命;
            //        }
            //        break;
            //    case MESStep.上传后龙门设备BOM:
            //        {
            //            if (parameters["龙门工作类型"].ToUpper() == "前龙门")
            //            {
            //                //直接进入下一步骤
            //                mesStep = MESStep.上传复检结果;
            //                break;
            //            }

            //            if (parameters.ContainsKey("前后龙门MES胶水码"))
            //            {
            //                parameters.Remove("前后龙门MES胶水码");
            //            }
            //            parameters.Add("前后龙门MES胶水码", parameters["后龙门胶水码"]);

            //            //请求接口
            //            RequestInfo requestInfo = httpRequest.SendRequest(RequestTool.请求类型.URL请求, "上传设备BOM", parameters);
            //            //追加流程结果
            //            mesFlowResult.requestMap.Add(MESStep.上传后龙门设备BOM.ToString(), requestInfo);

            //            if (requestInfo.isSuccess())
            //            {
            //                if (JudgeResult(ref requestInfo))
            //                {
                                
            //                    //进入下一步骤
            //                    mesStep = MESStep.上传复检结果;
            //                    //初始化执行次数为1
            //                    runCount = 1;
            //                    break;
            //                }
            //                else
            //                {
            //                    //设置流程异常信息
            //                    mesFlowResult.SetError("上传后龙门设备BOM步骤获取结果异常," + requestInfo.returnData);
            //                }
            //            }
            //            else
            //            {
            //                if (requestInfo.errorInfo.Contains("超时") && runCount < 3)
            //                {
            //                    //执行次数+1
            //                    runCount += 1;
            //                    mesStep = MESStep.清除临时表;
            //                    break;
            //                }
            //                //设置流程异常信息
            //                mesFlowResult.SetError("上传后龙门设备BOM步骤请求异常," + requestInfo.errorInfo);
            //            }

            //            //未获得正确SN回复,结束流程后续步骤
            //            mesStep = MESStep.待命;
            //        }
            //        break;

            //    case MESStep.上传复检结果:
            //        {

            //            //屏蔽发送MES
            //            if (!Commons.SendMes())
            //            {
            //                //直接跳转到上传HIVEData部分
            //                mesStep = MESStep.上传HIVEData;
            //                break;
            //            }

            //            //请求接口
            //            RequestInfo requestInfo = httpRequest.SendRequest(RequestTool.请求类型.URL请求, "上传复检结果", parameters);

            //            //追加流程结果
            //            mesFlowResult.requestMap.Add(MESStep.上传复检结果.ToString(), requestInfo);

            //            if (requestInfo.isSuccess())
            //            {
            //                if(JudgeResult(ref requestInfo))
            //                {
            //                    //进入下一步骤
            //                    mesStep = MESStep.上传参数信息;
            //                    //初始化执行次数为1
            //                    runCount = 1;
            //                    break;
            //                }
            //                else
            //                {
            //                    //设置流程异常
            //                    mesFlowResult.SetError("上传复检结果步骤获取结果异常," + requestInfo.returnData);
            //                }
            //            }
            //            else
            //            {
            //                if (requestInfo.errorInfo.Contains("超时") && runCount < 3)
            //                {
            //                    //执行次数+1
            //                    runCount += 1;
            //                    mesStep = MESStep.清除临时表;
            //                    break;
            //                }
            //                //设置流程异常
            //                mesFlowResult.SetError("上传复检结果步骤请求异常," + requestInfo.errorInfo);
            //            }
            //            //未获得正确SN回复,结束流程后续步骤
            //            mesStep = MESStep.待命;
            //        }
            //        break;
            //    case MESStep.上传参数信息:
            //        {
            //            //请求接口
            //            RequestInfo requestInfo = httpRequest.SendRequest(RequestTool.请求类型.URL请求, "上传参数信息", parameters,false);

            //            //追加流程结果
            //            mesFlowResult.requestMap.Add(MESStep.上传参数信息.ToString(), requestInfo);

            //            if (requestInfo.isSuccess())
            //            {
            //                if (JudgeResult(ref requestInfo))
            //                {
            //                    //进入下一步骤
            //                    mesStep = MESStep.检查追溯信息;
            //                    //初始化执行次数为1
            //                    runCount = 1;
            //                    break;
            //                }
            //                else
            //                {
            //                    //设置流程异常
            //                    mesFlowResult.SetError("上传参数信息步骤获取结果异常," + requestInfo.returnData);
            //                }
            //            }
            //            else
            //            {
            //                if (requestInfo.errorInfo.Contains("超时") && runCount < 3)
            //                {
            //                    //执行次数+1
            //                    runCount += 1;
            //                    mesStep = MESStep.清除临时表;
            //                    break;
            //                }
            //                //设置流程异常
            //                mesFlowResult.SetError("上传参数信息步骤请求异常," + requestInfo.errorInfo);
            //            }
            //            //未获得正确SN回复,结束流程后续步骤
            //            mesStep = MESStep.待命;
            //        }
            //        break;
            //    case MESStep.检查追溯信息:
            //        {
                        
            //            //请求接口
            //            RequestInfo requestInfo = httpRequest.SendRequest(RequestTool.请求类型.URL请求, "检查追溯信息", parameters,false);
            //            //追加流程结果
            //            mesFlowResult.requestMap.Add(MESStep.检查追溯信息.ToString(), requestInfo);

            //            if (requestInfo.isSuccess())
            //            {
            //                if (JudgeResult(ref requestInfo))
            //                {
            //                    //进入下一步骤
            //                    mesStep = MESStep.上传HIVEData;
            //                    //初始化执行次数为1
            //                    runCount = 1;
            //                    break;
            //                }
            //                else
            //                {
            //                    //设置流程异常信息
            //                    mesFlowResult.SetError("检查追溯信息步骤获取结果异常," + requestInfo.returnData);
            //                }
            //            }
            //            else
            //            {
            //                if (requestInfo.errorInfo.Contains("超时") && runCount < 3)
            //                {
            //                    //执行次数+1
            //                    runCount += 1;
            //                    mesStep = MESStep.清除临时表;
            //                    break;
            //                }
            //                //设置流程异常信息
            //                mesFlowResult.SetError("检查追溯信息步骤请求异常," + requestInfo.errorInfo);
            //            }

            //            //未获得正确SN回复,结束流程后续步骤
            //            mesStep = MESStep.待命;
            //        }
            //        break;

            //    case MESStep.上传HIVEData:
            //        {
            //            //启动HIVE流程执行
            //            hiveMesFlow.Action(MESAndHIVEType.HIVE.方法.上传MachineData, parameters);
            //            MESFlowResult hiveResult = hiveMesFlow.GetMESFlowResult(MESAndHIVEType.HIVE.方法.上传MachineData, 5000);
            //            if (hiveResult.flowRunStatus == MESFlowResult.FlowRunStatus.success)
            //            {
            //                //同步写入Sqlite数据库中
            //                Task.Run(() =>
            //                {
            //                    //执行数据库写入
            //                    MachineDataControll.GetInstance().InsertMachineData(parameters);
            //                });

            //                //屏蔽发送MES 直接结束本流程
            //                if (!Commons.SendMes())
            //                {
            //                    //设置流程执行成功
            //                    mesFlowResult.SetSuccess();
            //                    mesStep = MESStep.待命;
            //                    break;
            //                }

            //                mesStep = MESStep.提交过站;
            //                break;
            //            }
            //            else
            //            {
            //                //设置流程异常信息
            //                mesFlowResult.SetError("上传HIVEData步骤请求异常," + hiveResult.errorInfo);
            //            }
            //            mesStep = MESStep.待命;
            //        }
            //        break;
            //    case MESStep.提交过站:
            //        {
                        
            //            //请求接口
            //            RequestInfo requestInfo = httpRequest.SendRequest(RequestTool.请求类型.URL请求, "提交过站", parameters,true);
            //            //追加流程结果
            //            mesFlowResult.requestMap.Add(MESStep.提交过站.ToString(), requestInfo);

            //            if (requestInfo.isSuccess())
            //            {
            //                if (JudgeResult(ref requestInfo))
            //                {

            //                    //进入最后的步骤-设置流程执行成功
            //                    mesFlowResult.SetSuccess();
            //                    //进入下一步骤
            //                    mesStep = MESStep.待命;
            //                    break;
            //                }
            //                else
            //                {
            //                    //设置流程异常信息
            //                    mesFlowResult.SetError("提交过站步骤获取结果异常," + requestInfo.returnData);
            //                }
            //            }
            //            else
            //            {
            //                //设置流程异常信息
            //                mesFlowResult.SetError("提交过站步骤请求异常," + requestInfo.errorInfo);
            //            }

            //            //未获得正确SN回复,结束流程后续步骤
            //            mesStep = MESStep.待命;
            //        }
            //        break;
            //}
        }

        /// <summary>
        /// 对反馈结果进行判定以及处理数据
        /// </summary>
        /// <returns>true 判定结果OK false 判定结果NG</returns>
        public bool JudgeResult(ref RequestInfo requestInfo)
        {
            //switch (mesStep)
            //{
            //    case MESStep.清除临时表:
            //        {
            //            //解析方法
            //            List<string> dataList = RequestTool.GTKAnanlysisString(requestInfo.returnData);
            //            for (int i = 0; i < dataList.Count; i++)
            //            {
            //                if (dataList[i] == "Result")
            //                {
            //                    if (dataList[i + 1] == "OK")
            //                    {
            //                        return true;
            //                    }
            //                }
            //            }
            //        }
            //        break;
            //    case MESStep.上传前龙门设备BOM:
            //        {
            //            //解析方法
            //            List<string> dataList = RequestTool.GTKAnanlysisString(requestInfo.returnData);
            //            for (int i = 0; i < dataList.Count; i++)
            //            { 
            //                if (dataList[i] == "Result")
            //                {
            //                    if (dataList[i + 1] == "OK")
            //                    {
            //                        return true;
            //                    }
            //                }
            //            }
            //        }
            //        break;
            //    case MESStep.上传后龙门设备BOM:
            //        {
            //            //解析方法
            //            List<string> dataList = RequestTool.GTKAnanlysisString(requestInfo.returnData);
            //            for (int i = 0; i < dataList.Count; i++)
            //            {
            //                if (dataList[i] == "Result")
            //                {
            //                    if (dataList[i + 1] == "OK")
            //                    {
            //                        return true;
            //                    }
            //                }
            //            }
            //        }
            //        break;
            //}
            return false;
        }

    }
}
