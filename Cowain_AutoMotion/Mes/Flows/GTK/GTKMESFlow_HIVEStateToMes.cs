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
    public class GTKMESFlow_HIVEStateToMes : MESFlowBase
    {
        /// <summary>
        /// 构造方法
        /// 同步执行父类构造
        /// </summary>
        /// <param name="mesRequest">MES请求类</param>
        public GTKMESFlow_HIVEStateToMes(HTTPRequest mesRequest) : base()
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

        #endregion

        /// <summary>
        /// 启动流程
        /// 
        /// 传递参数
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
                        //根据 "HIVEState上传MES流程" 配置文件是否存在来判断是否启用
                        if (!httpRequest.CheckConfigFileIsExist("上传HIVE状态"))
                        {
                            //设置流程执行成功
                            mesFlowResult.SetSuccess();
                            mesStep = MESStep.待命;
                            break;
                        }
                        
                        string errorCode = parameters["报警或计划停机代码"];
                        string errorMessage = parameters["报警或计划停机消息"];
                        string errorDetail = parameters["报警或计划停机详情"];
                        int state = int.Parse(parameters["机台状态"]);

                        parameters.Add("令牌", MESDataDefine.StrCMD);
                        parameters.Add("线体", MESDataDefine.MESLXData.GTK_线体);
                        parameters.Add("工站", MESDataDefine.MESLXData.GTK_工站);
                        parameters.Add("工位", MESDataDefine.MESLXData.GTK_工位);
                        parameters.Add("停机时间", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
                        parameters.Add("机台在Line中的编号", MachineDataDefine.settingData.Station+ "-"+MachineDataDefine.settingData.Machine);
                        //hive状态
                        if (state == 4)
                        {
                            parameters.Add("报警类别", "5");

                        }
                        else
                        {
                            parameters.Add("报警类别", state.ToString());

                        }
                        if (MachineDataDefine.Login_CardID == null)
                        {
                            MachineDataDefine.Login_CardID = "";
                        }

                        //获取用于判定的参数
                        if (state == 5 || state == 4|| state == 6)
                        {
                            parameters.Add("报警信息", errorMessage);
                            parameters.Add("报警代码", errorCode);
                            parameters.Add("根本原因", errorDetail);
                            parameters.Add("解决措施", "NA");
                        }
                        else
                        {
                            parameters.Add("报警信息", "NA");
                            parameters.Add("报警代码", "NA");
                            parameters.Add("根本原因", "NA");
                            parameters.Add("解决措施", "NA");
                        }

                        //请求接口
                        RequestInfo requestInfo = httpRequest.SendRequest(RequestTool.请求类型.JSON请求, "上传HIVE状态", parameters);
                        //追加流程结果
                        mesFlowResult.requestMap.Add("上传HIVE状态", requestInfo);
                        if (requestInfo.isSuccess())
                        {
                            //设置流程执行成功
                            mesFlowResult.SetSuccess();
                        }
                        else
                        {
                            //设置流程异常
                            mesFlowResult.SetError("上传HIVE状态流程步骤请求异常," + requestInfo.errorInfo);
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
