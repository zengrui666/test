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

namespace Cowain_AutoMotion.Mes
{
    /// <summary>
    /// ICT 专门用于上传HIVEState状态到MES中的处理类
    /// </summary>
    public class ICTMESFlow_HIVEStateToMes : MESFlowBase
    {

        /// <summary>
        /// 构造方法
        /// 同步执行父类构造
        /// </summary>
        /// <param name="mesRequest">MES请求类</param>
        public ICTMESFlow_HIVEStateToMes(HTTPRequest mesRequest) : base()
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
            运行,
        }

        //MES请求类
        HTTPRequest httpRequest;
        //流程执行结果
        public MESFlowResult mesFlowResult;
        //当前运行步骤
        public MESStep mesStep = MESStep.待命;

        //上一次机台MES MachineState
        public int LastMESMachineState = 0;
        //报警代码/计划停机代码
        public string LastErrorCode = "";
        //报警消息/计划停机消息
        public string LastErrorMessage = "";
        //报警详情/计划停机详情
        public string LastErrorDetail = "";
        //宕机开始时间
        public string LastErrorTime = "";

        #endregion

        /// <summary>
        /// 启动流程
        /// 
        /// 传递参数b
        ///     制程名 MachineDataDefine.MachineCfgS.StrStationName
        ///     HIVE状态
        ///     设备ID
        ///     制程站ID
        ///     机台状态
        ///     状态改变时间
        ///     报警或计划停机代码
        ///     报警或计划停机消息
        ///     报警或计划停机详情
        ///     刷卡卡号
        ///     CM线体编码
        ///     软件版本号
        ///     主软件Hash值
        ///     视觉Hash值
        ///     胶路Hash值
        /// </summary>
        public void Action(Dictionary<string, string> parameters)
        {
            //更新参数
            this.parameters = parameters;
            //初始化流程执行结果
            mesFlowResult = new MESFlowResult(运行阶段.HIVEState上传MES流程, parameters);
            //初始化步骤
            mesStep = MESStep.运行;

        }

        /// <summary>
        /// 循环执行步骤
        /// </summary>
        override public void StepLoop()
        {
            switch (mesStep)
            {
                case MESStep.运行:
                    {                      
                        #region 处理参数

                        //获取用于判定的参数
                        int state = int.Parse(parameters["机台状态"]);

                        //当前状态与上一次状态一样,直接结束
                        if (LastMESMachineState == state)
                        {
                            //设置流程执行成功
                            mesFlowResult.SetSuccess();
                            mesStep = MESStep.待命;
                            break;
                        }

                        string errorCode = parameters["报警或计划停机代码"];
                        string errorMessage = parameters["报警或计划停机消息"];
                        string errorDetail = parameters["报警或计划停机详情"];

                        //设置唯一请求ID
                       // string unique = parameters["制程名"];
                        //生成唯一请求编号:制程_时间戳
                        string uniqueID = MachineDataDefine.settingData.Station + "_" + DateTime.Now.ToString("yyyyMMddHHmmssfff");
                        if (parameters.ContainsKey("唯一请求ID"))
                        {
                            parameters.Remove("唯一请求ID");
                        }
                        parameters.Add("唯一请求ID", uniqueID);

                        //running 或 engineering
                        if (state == 1 || state == 3)
                        {
                            //上一次机台状态为5或4
                            if ((LastMESMachineState == 5 || LastMESMachineState == 4) && LastErrorCode != "")
                            {
                                if (LastMESMachineState == 5)
                                {
                                    parameters.Add("错误级别", "error");
                                }
                                else
                                {
                                    //parameters.Add("错误级别", "Planed");

                                    parameters.Add("错误级别", "error");
                                }
                                parameters.Add("错误类型", LastErrorMessage);
                                parameters.Add("错误代码", LastErrorCode);
                                parameters.Add("错误开始时间", LastErrorTime);
                                parameters.Add("错误结束时间", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
                            }
                            else
                            {
                                //并不上传这些参数,将参数设定为空字符串                             
                                parameters.Add("错误类型", "");
                                parameters.Add("错误代码", "");
                                parameters.Add("错误级别", "");
                                parameters.Add("错误开始时间", parameters["状态改变时间"]);
                                parameters.Add("错误结束时间", "");
                            }
                        }
                        //idle
                        else if (state == 2)
                        {
                            //并不上传这些参数,将参数设定为空字符串
                            parameters.Add("错误开始时间", parameters["状态改变时间"]);
                            parameters.Add("错误类型", "");
                            parameters.Add("错误代码", "");
                            parameters.Add("错误级别", "");                           
                            parameters.Add("错误结束时间", "");
                        }
                        //planned 或 error
                        else if (state == 4 || state == 5)
                        {
                            if (state==4)
                            {
                                parameters.Add("错误级别", "error");
                            }
                            else
                            {
                                parameters.Add("错误级别", "error");
                            }
                            parameters.Add("错误类型", errorMessage);
                            parameters.Add("错误代码", errorCode);
                            parameters.Add("错误开始时间", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
                            parameters.Add("错误结束时间", "");
                        }

                        //running 或 engineering
                        if (state == 1 || state == 3)
                        {
                            if ((LastMESMachineState == 5 || LastMESMachineState == 4) && LastErrorCode != "")
                            {
                                parameters.Add("数据异常代码", LastErrorCode);
                                parameters.Add("数据异常详情", LastErrorDetail);
                            }
                            else
                            {
                                //并不上传这些参数,将参数设定为空字符串
                                parameters.Add("数据异常代码", "");
                                parameters.Add("数据异常详情", "");
                            }
                        }
                        //Idle
                        else if (state == 2)
                        {
                            //并不上传这些参数,将参数设定为空字符串
                            parameters.Add("数据异常代码", "");
                            parameters.Add("数据异常详情", "");
                        }
                        //planned 或 error
                        else if (state == 4 || state == 5)
                        {
                            parameters.Add("数据异常代码", errorCode);
                            parameters.Add("数据异常详情", errorDetail);
                        }

                        //将上一次机台状态设置为当前状态 更新上次异常信息
                        LastMESMachineState = state;
                        if (state == 5 || state == 4)
                        {
                            LastErrorCode = errorCode;
                            LastErrorMessage = errorMessage;
                            LastErrorDetail = errorDetail;
                            LastErrorTime = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
                        }

                        #endregion

                        //请求接口
                        RequestInfo requestInfo = httpRequest.SendRequest(RequestTool.请求类型.JSON请求, "HIVEState上传MES流程", parameters);

                        //parameters["流道编号"] = "1";
                        //parameters["唯一请求ID"]= MachineDataDefine.settingData.Station + "_" + DateTime.Now.AddMilliseconds(1).ToString("yyyyMMddHHmmssfff");
                        //RequestInfo requestInfo1 = httpRequest.SendRequest(RequestTool.请求类型.JSON请求, "HIVEState上传MES流程", parameters);
                        //追加流程结果
                        mesFlowResult.requestMap.Add("HIVEState上传MES流程", requestInfo);
                        if (requestInfo.isSuccess())
                        {
                            //设置流程执行成功
                            mesFlowResult.SetSuccess();
                        }
                        else
                        {
                            //设置流程异常
                            mesFlowResult.SetError("HIVEState上传MES流程步骤请求异常," + requestInfo.errorInfo);
                        }

                        //结束运行
                        mesStep = MESStep.待命;
                    }
                    break;
            }
        }

        /// <summary>
        /// 判断流程是否执行完成
        /// </summary>
        override public bool IsIdle()
        {
            return mesStep == MESStep.待命;
        }
    }
}
