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
using System.Timers;
using static Cowain_AutoMotion.Mes.MESAndHIVEType;

namespace Cowain_AutoMotion.Mes
{
    /// <summary>
    /// ICT 产品完成生产流程后的MES流程
    /// </summary>
    public class ICTMESFlow_AfterProduction : MESFlowBase
    {

        /// <summary>
        /// 构造方法
        /// 同步执行父类构造
        /// </summary>
        /// <param name="mesRequest">MES请求类</param>
        public ICTMESFlow_AfterProduction(HTTPRequest mesRequest) : base()
        {
            this.httpRequest = mesRequest;

            //初始化定时器
            tmDelay = new Timer();
            tmDelay.Elapsed += new System.Timers.ElapsedEventHandler(OnTimedEvent_DelayTimeOut);
        }

        /// <summary>
        /// MES步骤
        /// </summary>
        public enum MESStep
        {
            更新胶阀使用信息,
            上传产品生产数据,
            检查图片压缩包,
            上传产品生产图片,
            产品过站,
            Bobcat产品过站,
            待命,
        }

        //MES请求方法
        HTTPRequest httpRequest;
        //流程执行结果
        public MESFlowResult mesFlowResult;
        //当前运行步骤
        public MESStep mesStep = MESStep.待命;
        //用于步骤中的定时器
        System.Timers.Timer tmDelay;
        private void OnTimedEvent_DelayTimeOut(object source, System.Timers.ElapsedEventArgs e) { tmDelay.Enabled = false; }

        /// <summary>
        /// 启动流程
        /// </summary>
        public void Action(Dictionary<string, string> parameters)
        {
            //更新参数
            this.parameters = parameters;
            //初始化流程执行结果
            mesFlowResult = new MESFlowResult(运行阶段.生产后MES流程, parameters);
            //初始化步骤
            mesStep = MESStep.更新胶阀使用信息;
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
                case MESStep.更新胶阀使用信息:
                    {
                        //请求接口
                        RequestInfo requestInfo = httpRequest.SendRequest(RequestTool.请求类型.JSON请求, "更新胶阀使用信息", parameters);
                        //追加流程结果
                        mesFlowResult.requestMap.Add(MESStep.更新胶阀使用信息.ToString(), requestInfo);

                        if (requestInfo.isSuccess())
                        {
                            //检查反馈结果
                            if (JudgeResult(ref requestInfo))
                            {
                                mesStep = MESStep.上传产品生产数据;
                                break;
                            }
                            else
                            {
                                //设置流程异常信息
                                mesFlowResult.SetError("更新胶阀使用信息步骤获取结果异常," + requestInfo.returnData);
                            }
                        }
                        else
                        {
                            //设置流程异常信息
                            mesFlowResult.SetError("更新胶阀使用信息步骤请求异常," + requestInfo.errorInfo);
                        }
                        mesStep = MESStep.待命;
                    }
                    break;
                case MESStep.上传产品生产数据:
                    {
                        //请求接口
                        RequestInfo requestInfo = httpRequest.SendRequest(RequestTool.请求类型.JSON请求, "上传产品生产数据", parameters);
                        //追加流程结果
                        mesFlowResult.requestMap.Add(MESStep.更新胶阀使用信息.ToString(), requestInfo);
                        if (requestInfo.isSuccess())
                        {
                            tmDelay.Stop();
                            tmDelay.Interval = 2000;
                            tmDelay.Start();
                            //启动计时器,跳转下一个步骤
                            mesStep = MESStep.检查图片压缩包;
                            break;
                        }
                        else
                        {
                            //设置流程异常
                            mesFlowResult.SetError("上传产品生产数据步骤请求异常," + requestInfo.errorInfo);
                        }
                        //未获得正确SN回复,结束流程后续步骤
                        mesStep = MESStep.待命;
                    }
                    break;
                case MESStep.检查图片压缩包:
                    {
                        string imgPath = parameters["图片地址"];
                        if (File.Exists(imgPath))
                        {
                            mesStep = MESStep.上传产品生产图片;
                        }
                        else if (!tmDelay.Enabled)
                        {
                            //设置流程异常
                            mesFlowResult.SetError("检查图片压缩包步骤超时," + imgPath);
                            mesStep = MESStep.待命;
                        }
                    }
                    break;
                case MESStep.上传产品生产图片:
                    {
                        //处理文件数据
                        byte[] datas = File.ReadAllBytes(parameters["图片地址"]);
                        //通过转换Base64数据后,已经再数据开始与结尾增加了"符号，故而文件中 上传产品图片 文件中不要再带"符号包含被替换key
                        string datasStr = JsonConvert.SerializeObject(datas, Newtonsoft.Json.Formatting.None);
                        parameters.Add("文件数据", datasStr);

                        //请求接口
                        RequestInfo requestInfo = httpRequest.SendRequest(RequestTool.请求类型.JSONFile请求, "上传产品图片", parameters);
                        //追加流程结果
                        mesFlowResult.requestMap.Add(MESStep.上传产品生产图片.ToString(), requestInfo);
                        if (requestInfo.isSuccess())
                        {
                            if (parameters["是否启用Bobcat"].ToUpper() == "FALSE")
                            {
                                mesStep = MESStep.产品过站;
                            }
                            else
                            {
                                mesStep = MESStep.Bobcat产品过站;
                            }
                        }
                        else
                        {
                            //设置流程异常信息
                            mesFlowResult.SetError("上传产品生产图片步骤请求异常," + requestInfo.errorInfo);
                        }
                        //未获得正确SN回复,结束流程后续步骤
                        mesStep = MESStep.待命;
                    }
                    break;
                case MESStep.产品过站:
                    {
                        //请求接口
                        RequestInfo requestInfo = httpRequest.SendRequest(RequestTool.请求类型.JSON请求, "产品过站", parameters);
                        //追加流程结果
                        mesFlowResult.requestMap.Add(MESStep.产品过站.ToString(), requestInfo);

                        if (requestInfo.isSuccess())
                        {
                            //设置流程执行成功
                            mesFlowResult.SetSuccess();
                            mesStep = MESStep.待命;
                            break;
                        }
                        else
                        {
                            //设置流程异常信息
                            mesFlowResult.SetError("产品过站步骤请求异常," + requestInfo.errorInfo);
                        }
                        mesStep = MESStep.待命;
                    }
                    break;
                case MESStep.Bobcat产品过站:
                    {
                        //请求接口
                        RequestInfo requestInfo = httpRequest.SendRequest(RequestTool.请求类型.URL请求, "Bobcat产品过站", parameters);
                        //追加流程结果
                        mesFlowResult.requestMap.Add(MESStep.Bobcat产品过站.ToString(), requestInfo);

                        if (requestInfo.isSuccess())
                        {
                            //设置流程执行成功
                            mesFlowResult.SetSuccess();
                            mesStep = MESStep.待命;
                            break;
                        }
                        else
                        {
                            //设置流程异常信息
                            mesFlowResult.SetError("Bobcat产品过站步骤请求异常," + requestInfo.errorInfo);
                        }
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
                case MESStep.更新胶阀使用信息:
                    {
                        //将MES反馈数据转换为对象
                        MESResultBean resultBean = new MESResultBean();
                        resultBean = (MESResultBean)JsonConvert.DeserializeObject(requestInfo.returnData, resultBean.GetType());
                        //接口返回true 并且 消息里面有数据
                        if (resultBean.Result)
                        {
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
