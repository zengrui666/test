using Cowain_AutoMotion.UI;
using Cowain_AutoMotion.Machine;
using Cowain_AutoMotion.Mes;
using Cowain_AutoMotion.Infrastructure;
using Cowain_AutoMotion.Shared;
using Newtonsoft.Json;
using SqlSugar;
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
    /// GTK 产品进入生产流程前的MES流程
    /// </summary>
    public class GTKMESFlow_BeforeProduction : MESFlowBase
    {

        /// <summary>
        /// 构造方法
        /// 同步执行父类构造
        /// </summary>
        /// <param name="mesRequest">MES请求类</param>
        public GTKMESFlow_BeforeProduction(HTTPRequest mesRequest) : base()
        {
            this.httpRequest = mesRequest;
        }

        #region 属性

        /// <summary>
        /// MES步骤
        /// </summary>
        public enum MESStep
        {
            待命,
            UC获取产品SN,
            UC获取多个产品SN,
            UOP产品,
            清除临时表,
            上传前龙门设备BOM,
            上传后龙门设备BOM,
            检查前龙门胶阀状态,
            检查后龙门胶阀状态,
        }

        //MES请求类
        HTTPRequest httpRequest;
        //流程执行结果
        public MESFlowResult mesFlowResult;
        //当前运行步骤
        public MESStep mesStep = MESStep.待命;

        //当前检查SN,只有一模多穴时，才可能为2， 值 = 1或2
        public int nowCheckSN = 1;
        //是否一模多穴
        public bool isDoubleCave = false;

        //运行次数
        public int runCount = 1;

        #endregion

        /// <summary>
        /// 启动流程
        /// 
        /// 需传递参数
        /// parameters["项目号"] 例如:AUTOH38
        /// parameters["设备ID"] 例如:ITKS_E03-3FT-02B_1_STATION36
        /// parameters["载具码"]
        /// 
        /// 启用检查产品类型时必传
        /// parameters["E"] = OK 或 NG
        /// parameters["M"] = OK 或 NG
        ///     
        /// parameters["龙门工作类型"] = 前龙门 或 后龙门 或 前后龙门
        ///     parameters["前龙门胶水码"] ps:类型为 前龙门 或 前后龙门时必须有值
        ///     parameters["后龙门胶水码"] ps:类型为 后龙门 或 前后龙门时必须有值
        /// 
        /// 输出参数
        /// outParameters["产品码1"]
        /// outParameters["产品码2"] ps:一模多穴=OK时具有返回
        /// 
        /// 
        /// </summary>
        public void Action(Dictionary<string, string> parameters)
        {
            //更新参数
            this.parameters = parameters;
            //初始化流程执行结果
            mesFlowResult = new MESFlowResult(运行阶段.生产前MES流程, parameters);
            //初始化一模多穴状态
            isDoubleCave = false;
            //初始化当前检查第几个SN
            nowCheckSN = 1;
            //初始化步骤
            mesStep = MESStep.UC获取产品SN;
            //初始化执行次数为1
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
            //    case MESStep.UC获取产品SN:
            //        {
            //            //判断是否启用一模多穴
            //            if (MachineDataDefine.ChkStatus.DoubleCave)
            //            {
            //                //初始化一模多穴参数
            //                isDoubleCave = true;
            //                nowCheckSN = 1;
            //                //进入下一步骤
            //                mesStep = MESStep.UC获取多个产品SN;
            //                break;
            //            }

            //            //请求接口
            //            RequestInfo requestInfo = httpRequest.SendRequest(RequestTool.请求类型.URL请求, "UC获取产品SN", parameters,true);

            //            //追加流程结果
            //            mesFlowResult.requestMap.Add(MESStep.UC获取产品SN.ToString(), requestInfo);

            //            if (requestInfo.isSuccess())
            //            {
            //                if(JudgeResult(ref requestInfo))
            //                {
            //                    //进入下一步骤
            //                    mesStep = MESStep.UOP产品;
            //                    break;
            //                }
            //                else
            //                {
            //                    //设置流程异常
            //                    mesFlowResult.SetError("UC获取产品SN步骤获取结果异常," + requestInfo.returnData);
            //                }
            //            }
            //            else
            //            {
            //                //设置流程异常
            //                mesFlowResult.SetError("UC获取产品SN步骤请求异常," + requestInfo.errorInfo);
            //            }
            //            //未获得正确SN回复,结束流程后续步骤
            //            mesStep = MESStep.待命;
            //        }
            //        break;
            //    case MESStep.UC获取多个产品SN:
            //        {
            //            //请求接口
            //            RequestInfo requestInfo = httpRequest.SendRequest(RequestTool.请求类型.URL请求, "UC获取多个产品SN", parameters,true);

            //            //追加流程结果
            //            mesFlowResult.requestMap.Add(MESStep.UC获取多个产品SN.ToString(), requestInfo);

            //            if (requestInfo.isSuccess())
            //            {
            //                if (JudgeResult(ref requestInfo))
            //                {
            //                    //进入下一步骤
            //                    mesStep = MESStep.UOP产品;
            //                    break;
            //                }
            //                else
            //                {
            //                    //设置流程异常
            //                    mesFlowResult.SetError("UC获取多个产品SN步骤获取结果异常," + requestInfo.returnData);
            //                }
            //            }
            //            else
            //            {
            //                //设置流程异常
            //                mesFlowResult.SetError("UC获取多个产品SN步骤请求异常," + requestInfo.errorInfo);
            //            }
            //            //未获得正确SN回复,结束流程后续步骤
            //            mesStep = MESStep.待命;
            //        }
            //        break;
            //    case MESStep.UOP产品:
            //        {
            //            //针对一模多穴，当前穴位可能无产品的情况,直接进入下一个步骤
            //            //启用一模多穴位，没有对应产品条码，产品条码为空
            //            if (isDoubleCave && 
            //                !mesFlowResult.outParameters.ContainsKey("产品码" + nowCheckSN) &&
            //                mesFlowResult.outParameters["产品码" + nowCheckSN] == "")
            //            {
            //                if (nowCheckSN == 4)
            //                {
            //                    //已经是最后一个穴位了，直接进入下一步骤
            //                    mesStep = MESStep.上传前龙门设备BOM;
            //                    //进入下一个步骤，重置检查的SN为第1个产品SN
            //                    nowCheckSN = 1;
            //                    break;
            //                }
            //                //举行执行本步骤，开始检查第下一个产品SN
            //                nowCheckSN++;
            //                mesStep = MESStep.UOP产品;
            //                break;
            //            }

            //            //组合需要用于请求的参数，先移除再增加
            //            if (parameters.ContainsKey("产品条码"))
            //            {
            //                parameters.Remove("产品条码");
            //            }
            //            parameters.Add("产品条码", mesFlowResult.outParameters["产品码" + nowCheckSN]);
                        
            //            //请求接口
            //            RequestInfo requestInfo = httpRequest.SendRequest(RequestTool.请求类型.URL请求, "UOP产品", parameters, true);
            //            //追加流程结果
            //            mesFlowResult.requestMap.Add(MESStep.UOP产品.ToString() + "_" + nowCheckSN, requestInfo);

            //            if (requestInfo.isSuccess())
            //            {
            //                if (JudgeResult(ref requestInfo))
            //                {
            //                    //一模多穴 并且 当前是检查的第1个产品SN 并且 第二个产品码不为空
            //                    if (isDoubleCave && nowCheckSN < 4)
            //                    {
            //                        //举行执行本步骤，开始检查下一个产品SN
            //                        nowCheckSN++;
            //                        mesStep = MESStep.UOP产品;
            //                        break;
            //                    }

            //                    //进入下一步骤
            //                    mesStep = MESStep.清除临时表;
            //                    //进入下一个步骤，重置检查的SN为第1个产品SN
            //                    nowCheckSN = 1;
            //                    break;
            //                }
            //                else
            //                {
            //                    //设置流程异常信息
            //                    mesFlowResult.SetError("UOP产品_" + nowCheckSN + "步骤获取结果异常," + requestInfo.returnData);
            //                }
            //            }
            //            else
            //            {
            //                //设置流程异常信息
            //                mesFlowResult.SetError("UOP产品_" + nowCheckSN + "步骤请求异常," + requestInfo.errorInfo);
            //            }

            //            //未获得正确SN回复,结束流程后续步骤
            //            mesStep = MESStep.待命;
            //        }
            //        break;

            //    case MESStep.清除临时表:
            //        {
            //            //针对一模多穴，当前穴位可能无产品的情况,直接进入下一个步骤
            //            //启用一模多穴位，没有对应产品条码，产品条码为空
            //            if (isDoubleCave &&
            //                !mesFlowResult.outParameters.ContainsKey("产品码" + nowCheckSN) &&
            //                mesFlowResult.outParameters["产品码" + nowCheckSN] == "")
            //            {
            //                if (nowCheckSN == 4)
            //                {
            //                    //已经是最后一个穴位了，直接进入下一步骤
            //                    mesStep = MESStep.上传前龙门设备BOM;
            //                    //进入下一个步骤，重置检查的SN为第1个产品SN
            //                    nowCheckSN = 1;
            //                    break;
            //                }
            //                //举行执行本步骤，开始检查第下一个产品SN
            //                nowCheckSN++;
            //                mesStep = MESStep.UOP产品;
            //                break;
            //            }

            //            //组合需要用于请求的参数，先移除再增加
            //            if (parameters.ContainsKey("产品条码"))
            //            {
            //                parameters.Remove("产品条码");
            //            }
            //            parameters.Add("产品条码", mesFlowResult.outParameters["产品码" + nowCheckSN]);

            //            //请求接口
            //            RequestInfo requestInfo = httpRequest.SendRequest(RequestTool.请求类型.URL请求, "清除临时表", parameters, true);
            //            //追加流程结果
            //            mesFlowResult.requestMap.Add(MESStep.清除临时表.ToString() + "_" + nowCheckSN, requestInfo);


            //            if (requestInfo.isSuccess())
            //            {
            //                if (JudgeResult(ref requestInfo))
            //                {
            //                    //一模多穴 并且 当前是检查的第1个产品SN 并且 第二个产品码不为空
            //                    if (isDoubleCave && nowCheckSN < 4)
            //                    {
            //                        //举行执行本步骤，开始检查下一个产品SN
            //                        nowCheckSN++;
            //                        mesStep = MESStep.清除临时表;
            //                        break;
            //                    }

            //                    //进入下一步骤
            //                    mesStep = MESStep.上传前龙门设备BOM;
            //                    //进入下一个步骤，重置检查的SN为第1个产品SN
            //                    nowCheckSN = 1;
            //                    break;
            //                }
            //                else
            //                {
            //                    //设置流程异常信息
            //                    mesFlowResult.SetError("清除临时表_" + nowCheckSN + "步骤获取结果异常," + requestInfo.returnData);
            //                }
            //            }
            //            else
            //            {
            //                //设置流程异常信息
            //                mesFlowResult.SetError("清除临时表_" + nowCheckSN + "步骤请求异常," + requestInfo.errorInfo);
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

            //            //针对一模多穴，当前穴位可能无产品的情况,直接进入下一个步骤
            //            //启用一模多穴位，没有对应产品条码，产品条码为空
            //            if (isDoubleCave &&
            //                !mesFlowResult.outParameters.ContainsKey("产品码" + nowCheckSN) &&
            //                mesFlowResult.outParameters["产品码" + nowCheckSN] == "")
            //            {
            //                if (nowCheckSN == 4)
            //                {
            //                    //已经是最后一个穴位了，直接进入下一步骤
            //                    mesStep = MESStep.上传后龙门设备BOM;
            //                    //进入下一个步骤，重置检查的SN为第1个产品SN
            //                    nowCheckSN = 1;
            //                    break;
            //                }
            //                //举行执行本步骤，开始检查第下一个产品SN
            //                nowCheckSN++;
            //                mesStep = MESStep.上传前龙门设备BOM;
            //                break;
            //            }

            //            //组合需要用于请求的参数，先移除再增加
            //            if (parameters.ContainsKey("产品条码"))
            //            {
            //                parameters.Remove("产品条码");
            //            }
            //            parameters.Add("产品条码", mesFlowResult.outParameters["产品码" + nowCheckSN]);

            //            if (parameters.ContainsKey("前后龙门MES胶水码"))
            //            {
            //                parameters.Remove("前后龙门MES胶水码");
            //            }
            //            parameters.Add("前后龙门MES胶水码", parameters["前龙门胶水码"]);

            //            //请求接口
            //            RequestInfo requestInfo = httpRequest.SendRequest(RequestTool.请求类型.URL请求, "上传设备BOM", parameters);
            //            //追加流程结果
            //            mesFlowResult.requestMap.Add(MESStep.上传前龙门设备BOM.ToString() + "_" + nowCheckSN, requestInfo);

            //            if (requestInfo.isSuccess())
            //            {
            //                if (JudgeResult(ref requestInfo))
            //                {
            //                    //一模多穴 并且 当前是检查的第1个产品SN 并且 第二个产品码不为空
            //                    if (isDoubleCave && nowCheckSN < 4)
            //                    {
            //                        //举行执行本步骤，开始检查下一个产品SN
            //                        nowCheckSN++;
            //                        mesStep = MESStep.上传前龙门设备BOM;
            //                        //初始化执行次数为1
            //                        runCount = 1;
            //                        break;
            //                    }

            //                    //进入下一步骤
            //                    mesStep = MESStep.上传后龙门设备BOM;
            //                    //进入下一个步骤，重置检查的SN为第1个产品SN
            //                    nowCheckSN = 1;
            //                    //初始化执行次数为1
            //                    runCount = 1;
            //                    break;
            //                }
            //                else
            //                {
            //                    //设置流程异常信息
            //                    mesFlowResult.SetError("上传前龙门设备BOM_" + nowCheckSN + "步骤获取结果异常," + requestInfo.returnData);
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
            //                mesFlowResult.SetError("上传前龙门设备BOM_" + nowCheckSN + "步骤请求异常," + requestInfo.errorInfo);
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
            //                mesStep = MESStep.检查前龙门胶阀状态;
            //                break;
            //            }

            //            //针对一模多穴，当前穴位可能无产品的情况,直接进入下一个步骤
            //            //启用一模多穴位，没有对应产品条码，产品条码为空
            //            if (isDoubleCave &&
            //                !mesFlowResult.outParameters.ContainsKey("产品码" + nowCheckSN) &&
            //                mesFlowResult.outParameters["产品码" + nowCheckSN] == "")
            //            {
            //                if (nowCheckSN == 4)
            //                {
            //                    //已经是最后一个穴位了，直接进入下一步骤
            //                    mesStep = MESStep.检查前龙门胶阀状态;
            //                    //进入下一个步骤，重置检查的SN为第1个产品SN
            //                    nowCheckSN = 1;
            //                    break;
            //                }
            //                //举行执行本步骤，开始检查第下一个产品SN
            //                nowCheckSN++;
            //                mesStep = MESStep.上传后龙门设备BOM;
            //                break;
            //            }

            //            //组合需要用于请求的参数，先移除再增加
            //            if (parameters.ContainsKey("产品条码"))
            //            {
            //                parameters.Remove("产品条码");
            //            }
            //            parameters.Add("产品条码", mesFlowResult.outParameters["产品码" + nowCheckSN]);

            //            if (parameters.ContainsKey("前后龙门MES胶水码"))
            //            {
            //                parameters.Remove("前后龙门MES胶水码");
            //            }
            //            parameters.Add("前后龙门MES胶水码", parameters["后龙门胶水码"]);

            //            //请求接口
            //            RequestInfo requestInfo = httpRequest.SendRequest(RequestTool.请求类型.URL请求, "上传设备BOM", parameters, false);
            //            //追加流程结果
            //            mesFlowResult.requestMap.Add(MESStep.上传后龙门设备BOM.ToString() + "_" + nowCheckSN, requestInfo);

            //            if (requestInfo.isSuccess())
            //            {
            //                if (JudgeResult(ref requestInfo))
            //                {
            //                    //一模多穴 并且 当前是检查的第1个产品SN 并且 第二个产品码不为空
            //                    if (isDoubleCave && nowCheckSN < 4)
            //                    {
            //                        //举行执行本步骤，开始检查下一个产品SN
            //                        nowCheckSN++;
            //                        mesStep = MESStep.上传后龙门设备BOM;
            //                        //初始化执行次数为1
            //                        runCount = 1;
            //                        break;
            //                    }

            //                    //进入下一步骤
            //                    mesStep = MESStep.检查前龙门胶阀状态;
            //                    //进入下一个步骤，重置检查的SN为第1个产品SN
            //                    nowCheckSN = 1;
            //                    //初始化执行次数为1
            //                    runCount = 1;
            //                    break;
            //                }
            //                else
            //                {
            //                    //设置流程异常信息
            //                    mesFlowResult.SetError("上传后龙门设备BOM_" + nowCheckSN + "步骤获取结果异常," + requestInfo.returnData);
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
            //                mesFlowResult.SetError("上传后龙门设备BOM_" + nowCheckSN + "步骤请求异常," + requestInfo.errorInfo);
            //            }

            //            //未获得正确SN回复,结束流程后续步骤
            //            mesStep = MESStep.待命;
            //        }
            //        break;
            //    case MESStep.检查前龙门胶阀状态:
            //        {
            //            if (parameters["龙门工作类型"].ToUpper() == "后龙门")
            //            {
            //                //直接进入下一步骤
            //                mesStep = MESStep.检查后龙门胶阀状态;
            //                break;
            //            }

            //            if (parameters.ContainsKey("前后龙门胶阀SN"))
            //            {
            //                parameters.Remove("前后龙门胶阀SN");
            //            }
            //            parameters.Add("前后龙门胶阀SN", parameters["前龙门胶阀码"]);

            //            //请求接口
            //            RequestInfo requestInfo = httpRequest.SendRequest(RequestTool.请求类型.URL请求, "获取龙门胶阀状态", parameters, false);
            //            //追加流程结果
            //            mesFlowResult.requestMap.Add(MESStep.检查前龙门胶阀状态.ToString() + "_" + nowCheckSN, requestInfo);

            //            if (requestInfo.isSuccess())
            //            {
            //                if (JudgeResult(ref requestInfo))
            //                {
            //                    //进入下一步骤
            //                    mesStep = MESStep.检查后龙门胶阀状态;
            //                    //进入下一个步骤，重置检查的SN为第1个产品SN
            //                    nowCheckSN = 1;
            //                    //初始化执行次数为1
            //                    runCount = 1;
            //                    break;
            //                }
            //                else
            //                {
            //                    //设置流程异常信息
            //                    mesFlowResult.SetError("检查前龙门胶阀状态_" + nowCheckSN + "步骤获取结果异常," + requestInfo.returnData);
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
            //                mesFlowResult.SetError("检查前龙门胶阀状态_" + nowCheckSN + "步骤请求异常," + requestInfo.errorInfo);
            //            }

            //            //未获得正确SN回复,结束流程后续步骤
            //            mesStep = MESStep.待命;
            //        }
            //        break;
            //    case MESStep.检查后龙门胶阀状态:
            //        {
            //            if (parameters["龙门工作类型"].ToUpper() == "前龙门")
            //            {
            //                //进入最后的步骤-设置流程执行成功
            //                mesFlowResult.SetSuccess();
            //                //进入下一步骤
            //                mesStep = MESStep.待命;
            //                //进入下一个步骤，重置检查的SN为第1个产品SN
            //                nowCheckSN = 1;
            //                break;
            //            }

            //            if (parameters.ContainsKey("前后龙门胶阀SN"))
            //            {
            //                parameters.Remove("前后龙门胶阀SN");
            //            }
            //            parameters.Add("前后龙门胶阀SN", parameters["后龙门胶阀码"]);

            //            //请求接口
            //            RequestInfo requestInfo = httpRequest.SendRequest(RequestTool.请求类型.URL请求, "获取龙门胶阀状态", parameters,false);
            //            //追加流程结果
            //            mesFlowResult.requestMap.Add(MESStep.检查后龙门胶阀状态.ToString() + "_" + nowCheckSN, requestInfo);

            //            if (requestInfo.isSuccess())
            //            {
            //                if (JudgeResult(ref requestInfo))
            //                {
            //                    //进入最后的步骤-设置流程执行成功
            //                    mesFlowResult.SetSuccess();
            //                    //进入下一步骤
            //                    mesStep = MESStep.待命;
            //                    //进入下一个步骤，重置检查的SN为第1个产品SN
            //                    nowCheckSN = 1;
            //                    //初始化执行次数为1
            //                    runCount = 1;
            //                    break;
            //                }
            //                else
            //                {
            //                    //设置流程异常信息
            //                    mesFlowResult.SetError("检查后龙门胶阀状态_" + nowCheckSN + "步骤获取结果异常," + requestInfo.returnData);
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
            //                mesFlowResult.SetError("检查后龙门胶阀状态_" + nowCheckSN + "步骤请求异常," + requestInfo.errorInfo);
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
            //    case MESStep.UC获取产品SN:
            //        {
            //            //解析方法
            //            List<string> dataList = RequestTool.GTKAnanlysisString(requestInfo.returnData);

            //            for (int i = 0; i < dataList.Count; i++)
            //            {
            //                if (dataList[i] == "SN")
            //                {
            //                    string sn = dataList[i + 1];//此处要赋值SN，而不是SNDelay
            //                    mesFlowResult.outParameters.Add("产品码1", sn);
            //                    return true;
            //                }
            //            }
            //        }
            //        break;
            //    case MESStep.UC获取多个产品SN:
            //        {
            //            //解析方法
            //            List<string> dataList = RequestTool.GTKAnanlysisString(requestInfo.returnData);

            //            for (int i = 0; i < dataList.Count; i++)
            //            {
            //                //反馈数据例如：   SN1=AAAAAAAA,SN2=BBBBBBBBB,SN3=AAAAAAAA,SN4=BBBBBBBBB

            //                if (dataList[i] == "SN1")
            //                {
            //                    string sn = dataList[i + 1];//此处要赋值SN，而不是SNDelay
            //                    mesFlowResult.outParameters.Add("产品码1", sn);
            //                    return true;
            //                }
            //                else if (dataList[i] == "SN2")
            //                {
            //                    string sn = dataList[i + 1];//此处要赋值SN，而不是SNDelay
            //                    mesFlowResult.outParameters.Add("产品码2", sn);
            //                    return true;
            //                }
            //                else if (dataList[i] == "SN3")
            //                {
            //                    string sn = dataList[i + 1];//此处要赋值SN，而不是SNDelay
            //                    mesFlowResult.outParameters.Add("产品码3", sn);
            //                    return true;
            //                }
            //                else if (dataList[i] == "SN4")
            //                {
            //                    string sn = dataList[i + 1];//此处要赋值SN，而不是SNDelay
            //                    mesFlowResult.outParameters.Add("产品码4", sn);
            //                    return true;
            //                }
            //            }
            //        }
            //        break;

            //    case MESStep.UOP产品:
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
            //    case MESStep.检查前龙门胶阀状态:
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
            //    case MESStep.检查后龙门胶阀状态:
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
