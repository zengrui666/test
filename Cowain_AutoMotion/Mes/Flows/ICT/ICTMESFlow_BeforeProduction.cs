using Cowain_AutoMotion.UI;
using Cowain_AutoMotion.Machine;
using Cowain_AutoMotion.Mes;
using Cowain_AutoMotion.Infrastructure;
using Cowain_AutoMotion.Shared;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static Cowain_AutoMotion.Mes.MESAndHIVEType;

namespace Cowain_AutoMotion.Mes
{
    /// <summary>
    /// ICT 产品进入生产流程前的MES流程
    /// </summary>
    public class ICTMESFlow_BeforeProduction : MESFlowBase
    {

        /// <summary>
        /// 构造方法
        /// 同步执行父类构造
        /// </summary>
        /// <param name="mesRequest">MES请求类</param>
        public ICTMESFlow_BeforeProduction(HTTPRequest mesRequest) : base()
        {
            this.httpRequest = mesRequest;
        }

        #region 属性

        /// <summary>
        /// MES步骤
        /// </summary>
        public enum MESStep
        {
            UC获取产品SN,
            检查产品SN类型,
            检查前龙门胶水码,
            检查后龙门胶水码,
            UOP产品,
            BobcatUOP产品,
            获取产品状态,
            Bobcat胶水SN绑定产品SN,
            待命,
        }

        //MES请求类
        HTTPRequest httpRequest;
        //流程执行结果
        public MESFlowResult mesFlowResult;
        //当前运行步骤
        public MESStep mesStep = MESStep.待命;

        #endregion

        /// <summary>
        /// 启动流程
        /// </summary>
        public void Action(Dictionary<string, string> parameters)
        {
            //更新参数
            this.parameters = parameters;
            //初始化流程执行结果
            mesFlowResult = new MESFlowResult(运行阶段.生产前MES流程, parameters);
            //初始化步骤
            mesStep = MESStep.UC获取产品SN;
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
            switch (mesStep)
            {
                case MESStep.UC获取产品SN:
                    {
                        //请求接口
                        RequestInfo requestInfo = httpRequest.SendRequest(RequestTool.请求类型.JSON请求, "UC获取SN", parameters);

                        //追加流程结果
                        mesFlowResult.requestMap.Add(MESStep.UC获取产品SN.ToString(), requestInfo);

                        if (requestInfo.isSuccess())
                        {
                            if(JudgeResult(ref requestInfo))
                            {
                                //进入下一步骤
                                mesStep = MESStep.检查产品SN类型;
                                break;
                            }
                            else
                            {
                                //设置流程异常
                                mesFlowResult.SetError("UC获取产品SN步骤获取结果异常," + requestInfo.returnData);
                            }
                        }
                        else
                        {
                            //设置流程异常
                            mesFlowResult.SetError("UC获取产品SN步骤请求异常," + requestInfo.errorInfo);
                        }
                        //未获得正确SN回复,结束流程后续步骤
                        mesStep = MESStep.待命;
                    }
                    break;
                case MESStep.检查产品SN类型:
                    {
                        //组合需要用于请求的参数
                        parameters.Add("产品码", mesFlowResult.outParameters["产品码"]);
                        //请求接口
                        RequestInfo requestInfo = httpRequest.SendRequest(RequestTool.请求类型.JSON请求, "检查SN类型", parameters);

                        //追加流程结果
                        mesFlowResult.requestMap.Add(MESStep.检查产品SN类型.ToString(), requestInfo);

                        if (requestInfo.isSuccess())
                        {
                            if (JudgeResult(ref requestInfo))
                            {
                                //进入下一步骤
                                mesStep = MESStep.检查前龙门胶水码;
                                break;
                            }
                            else
                            {
                                //设置流程异常信息
                                mesFlowResult.SetError("检查产品SN类型步骤获取结果异常," + requestInfo.returnData);
                            }
                        }
                        else
                        {
                            //设置流程异常信息
                            mesFlowResult.SetError("检查产品SN类型步骤请求异常," + requestInfo.errorInfo);
                        }
                        //未获得正确SN回复,结束流程后续步骤
                        mesStep = MESStep.待命;
                    }
                    break;
                case MESStep.检查前龙门胶水码:
                    {
                        if (parameters["龙门工作类型"] == "Back")
                        {
                            //直接进入下一步骤
                            mesStep = MESStep.检查后龙门胶水码;
                            break;
                        }
                        //组合需要用于请求的参数
                        if (parameters.ContainsKey("胶水码"))
                        {
                            parameters.Remove("胶水码");
                        }
                        parameters.Add("胶水码", parameters["前龙门胶水码"]);
                        //请求接口
                        RequestInfo requestInfo = httpRequest.SendRequest(RequestTool.请求类型.JSON请求, "检查胶水码", parameters);
                        //追加流程结果
                        mesFlowResult.requestMap.Add(MESStep.检查前龙门胶水码.ToString(), requestInfo);
                        
                        if (requestInfo.isSuccess())
                        {
                            if (JudgeResult(ref requestInfo))
                            {
                                //进入下一步骤
                                mesStep = MESStep.检查后龙门胶水码;
                                break;
                            }
                            else
                            {
                                //设置流程异常信息
                                mesFlowResult.SetError("检查胶水码步骤获取结果异常," + requestInfo.returnData);
                            }
                        }
                        else
                        {
                            //设置流程异常信息
                            mesFlowResult.SetError("检查胶水码步骤请求异常," + requestInfo.errorInfo);
                        }
                        //未获得正确SN回复,结束流程后续步骤
                        mesStep = MESStep.待命;
                    }
                    break;
                case MESStep.检查后龙门胶水码:
                    {
                        if (parameters["龙门工作类型"] == "Front")
                        {
                            //直接进入下一步骤
                            mesStep = MESStep.UOP产品;
                            break;
                        }
                        //组合需要用于请求的参数
                        if (parameters.ContainsKey("胶水码"))
                        {
                            parameters.Remove("胶水码");
                        }
                        parameters.Add("胶水码", parameters["后龙门胶水码"]);
                        //请求接口
                        RequestInfo requestInfo = httpRequest.SendRequest(RequestTool.请求类型.JSON请求, "检查胶水码", parameters);
                        //追加流程结果
                        mesFlowResult.requestMap.Add(MESStep.检查后龙门胶水码.ToString(), requestInfo);

                        if (requestInfo.isSuccess())
                        {
                            if (JudgeResult(ref requestInfo))
                            {
                                //进入下一步骤
                                mesStep = MESStep.UOP产品;
                                break;
                            }
                            else
                            {
                                //设置流程异常信息
                                mesFlowResult.SetError("检查胶水码步骤获取结果异常," + requestInfo.returnData);
                            }
                        }
                        else
                        {
                            //设置流程异常信息
                            mesFlowResult.SetError("检查胶水码步骤请求异常," + requestInfo.errorInfo);
                        }
                        //未获得正确SN回复,结束流程后续步骤
                        mesStep = MESStep.待命;
                    }
                    break;
                case MESStep.UOP产品:
                    {
                        //请求接口
                        RequestInfo requestInfo = httpRequest.SendRequest(RequestTool.请求类型.JSON请求, "检查产品UOP", parameters);
                        //追加流程结果
                        mesFlowResult.requestMap.Add(MESStep.UOP产品.ToString(), requestInfo);

                        if (requestInfo.isSuccess())
                        {
                            if (JudgeResult(ref requestInfo))
                            {
                                //进入下一步骤
                                mesStep = MESStep.BobcatUOP产品;
                                break;
                            }
                            else
                            {
                                //设置流程异常信息
                                mesFlowResult.SetError("UOP产品步骤获取结果异常," + requestInfo.returnData);
                            }
                        }
                        else
                        {
                            //设置流程异常信息
                            mesFlowResult.SetError("UOP产品步骤请求异常," + requestInfo.errorInfo);
                        }

                        //未获得正确SN回复,结束流程后续步骤
                        mesStep = MESStep.待命;
                    }
                    break;
                case MESStep.BobcatUOP产品:
                    {
                        //未启用,直接进入下一步骤
                        if (parameters["是否启用Bobcat"].ToUpper() == "FALSE")
                        { 
                            mesStep = MESStep.获取产品状态;
                            break;
                        }
                        //请求接口
                        RequestInfo requestInfo = httpRequest.SendRequest(RequestTool.请求类型.URL请求, "Bobcat检查产品UOP", parameters);
                        //追加流程结果
                        mesFlowResult.requestMap.Add(MESStep.BobcatUOP产品.ToString(), requestInfo);

                        if (requestInfo.isSuccess())
                        {
                            if (JudgeResult(ref requestInfo))
                            {
                                //进入下一步骤
                                mesStep = MESStep.获取产品状态;
                                break;
                            }
                            else
                            {
                                //设置流程异常信息
                                mesFlowResult.SetError("BobcatUOP产品步骤获取结果异常," + requestInfo.returnData);
                            }
                        }
                        else
                        {
                            //设置流程异常信息
                            mesFlowResult.SetError("BobcatUOP产品步骤请求异常," + requestInfo.errorInfo);
                        }

                        //未获得正确SN回复,结束流程后续步骤
                        mesStep = MESStep.待命;
                    }
                    break;
                case MESStep.获取产品状态:
                    {
                        //请求接口
                        RequestInfo requestInfo = httpRequest.SendRequest(RequestTool.请求类型.JSON请求, "获取产品状态", parameters);
                        //追加流程结果
                        mesFlowResult.requestMap.Add(MESStep.获取产品状态.ToString(), requestInfo);


                        if (requestInfo.isSuccess())
                        {
                            //进入下一步骤
                            mesStep = MESStep.Bobcat胶水SN绑定产品SN;
                            break;
                        }
                        else
                        {
                            //设置流程异常信息
                            mesFlowResult.SetError("获取产品状态步骤请求异常," + requestInfo.errorInfo);
                        }

                        //未获得正确SN回复,结束流程后续步骤
                        mesStep = MESStep.待命;
                    }
                    break;
                case MESStep.Bobcat胶水SN绑定产品SN:
                    {
                        //未启用,直接进入下一步骤
                        if (parameters["是否启用Bobcat"].ToUpper() == "FALSE")
                        {
                            //进入最后的步骤-设置流程执行成功
                            mesFlowResult.SetSuccess();
                            mesStep = MESStep.待命;
                            break;
                        }
                        //请求接口
                        RequestInfo requestInfo = httpRequest.SendRequest(RequestTool.请求类型.URL请求, "Bobcat产品绑定胶水", parameters);
                        //追加流程结果
                        mesFlowResult.requestMap.Add(MESStep.Bobcat胶水SN绑定产品SN.ToString(), requestInfo);

                        if (requestInfo.isSuccess())
                        {
                            //进入最后的步骤-设置流程执行成功
                            mesFlowResult.SetSuccess();
                            //进入下一步骤
                            mesStep = MESStep.待命;
                            break;
                        }
                        else
                        {
                            //设置流程异常信息
                            mesFlowResult.SetError("Bobcat胶水SN绑定产品SN步骤请求异常," + requestInfo.errorInfo);
                        }
                        //未获得正确SN回复,结束流程后续步骤
                        mesStep = MESStep.待命;
                    }
                    break;
            }
        }

        /// <summary>
        /// 对反馈结果进行判定以及处理数据
        /// </summary>
        /// <returns>true 判定结果OK false 判定结果NG</returns>
        public bool JudgeResult(ref RequestInfo requestInfo)
        {
            switch (mesStep)
            {
                case MESStep.UC获取产品SN:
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
                case MESStep.检查产品SN类型:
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
                case MESStep.检查前龙门胶水码: 
                    {
                        if (requestInfo.returnData != "" && !requestInfo.returnData.ToUpper().Contains("NG"))
                        {
                            return true;
                        }
                    }
                    break;
                case MESStep.检查后龙门胶水码:
                    {
                        if (requestInfo.returnData != "" && !requestInfo.returnData.ToUpper().Contains("NG"))
                        {
                            return true;
                        }
                    }
                    break;
                case MESStep.UOP产品:
                    {
                        if (requestInfo.returnData.ToUpper().Contains("\"RESULT\":TRUE"))
                        {
                            return true;
                        }
                    }
                    break;
                case MESStep.BobcatUOP产品:
                    {
                        if (requestInfo.returnData.ToUpper().Contains("UNIT_PROCESS_CHECK=OK"))
                        {
                            return true;
                        }
                    }
                    break;
            }
            return false;
        }

    }
}
