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
using System.Threading;
using System.Threading.Tasks;
using static Cowain_AutoMotion.Mes.MESAndHIVEType;

namespace Cowain_AutoMotion.Mes
{
    public class HIVEFlow_Merge : MESFlowBase
    {
        /// <summary>
        /// 记录HIVE反馈状态
        /// </summary>
        private bool hive_reveice_status = true;
        public bool HIVE_Reveice_Status
        {
            get { return hive_reveice_status; }
            set
            {
                hive_reveice_status = value;
                if (!hive_reveice_status)
                {
                    SaveErrorHIVE("HIVE Receive Data Fail!");
                }
            }
        }

        /// <summary>
        /// 构造方法
        /// 同步执行父类构造
        /// </summary>
        /// <param name="mesRequest">MES请求类</param>
        /// /// <param name="mesRequest">MES请求类</param>
        public HIVEFlow_Merge(HTTPRequest mesRequest) : base()
        {
            this.httpRequest = mesRequest;
        }

        //MES请求类
        HTTPRequest httpRequest;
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
                case 运行阶段.HIVE_上传MachineData:
                    {
                        //处理文件数据
                        List<string> filePaths = new List<string>();
                        if (parameters.ContainsKey("压缩包路径"))
                        {
                            string imgPath = parameters["压缩包路径"];
                            filePaths.Add(imgPath);

                            //持续2S未检查到文件存在
                            if (!FileTool.Exists(imgPath, 2000))
                            {
                                //设置流程异常
                                mesFlowResult.SetError("HIVE_上传MachineData步骤查找文件超时," + imgPath);
                                SaveErrorHIVE("HIVE_上传MachineData步骤查找文件超时," + imgPath);
                                break;
                            }
                        }

                        //请求接口
                        RequestInfo requestInfo = httpRequest.SendRequest(RequestTool.请求类型.HIVEDATA请求, "MachineData", parameters, filePaths);

                        //追加流程结果
                        mesFlowResult.requestMap.Add(运行阶段.HIVE_上传MachineData.ToString(), requestInfo);

                        if (requestInfo.isSuccess())
                        {
                            //设置流程执行成功
                            mesFlowResult.SetSuccess();
                            HIVE_Reveice_Status = true;
                        }
                        else
                        {
                            //设置流程异常
                            mesFlowResult.SetError("HIVE_上传MachineData步骤请求异常," + requestInfo.errorInfo);
                            HIVE_Reveice_Status = false;
                        }
                    }
                    break;
                case 运行阶段.HIVE_上传MachineData_LAD:
                    {
                        //处理文件数据
                        List<string> filePaths = new List<string>();
                        if (parameters.ContainsKey("压缩包路径"))
                        {
                            string imgPath = parameters["压缩包路径"];
                            filePaths.Add(imgPath);

                            //持续2S未检查到文件存在
                            if (!FileTool.Exists(imgPath, 2000))
                            {
                                //设置流程异常
                                mesFlowResult.SetError("HIVE_上传MachineData_LAD步骤查找文件超时," + imgPath);
                                SaveErrorHIVE("HIVE_上传MachineData_LAD步骤查找文件超时," + imgPath);
                                break;
                            }
                        }

                        //请求接口
                        RequestInfo requestInfo = httpRequest.SendRequest(RequestTool.请求类型.HIVEDATA请求, "MachineData_LAD", parameters, filePaths);

                        //追加流程结果
                        mesFlowResult.requestMap.Add(运行阶段.HIVE_上传MachineData_LAD.ToString(), requestInfo);

                        if (requestInfo.isSuccess())
                        {
                            //设置流程执行成功
                            mesFlowResult.SetSuccess();
                            HIVE_Reveice_Status = true;
                        }
                        else
                        {
                            //设置流程异常
                            mesFlowResult.SetError("HIVE_上传MachineData_LAD步骤请求异常," + requestInfo.errorInfo);
                            HIVE_Reveice_Status = false;
                        }
                    }
                    break;
                case 运行阶段.HIVE_上传MachineState1_3:
                    {
                        //请求接口
                        LogAuto.SaveHiveMachineLog("开始请求接口");
                        RequestInfo requestInfo = httpRequest.SendRequest(RequestTool.请求类型.Multipart请求, "MachineState1-3", parameters);
                        //追加流程结果
                        mesFlowResult.requestMap.Add(运行阶段.HIVE_上传MachineState1_3.ToString(), requestInfo);

                        LogAuto.SaveHiveMachineLog("完成请求接口");
                        if (requestInfo.isSuccess())
                        {
                            //设置流程执行成功
                            mesFlowResult.SetSuccess();
                            HIVE_Reveice_Status = true;
                            //接收日志记录
                            //RequestTool.SaveDateHIVE("接收MachineState信息:" + requestInfo.returnData, HiveLogType.MachineState1);
                        }
                        else
                        {
                            //设置流程异常
                            mesFlowResult.SetError("HIVE_上传MachineState1步骤请求异常," + requestInfo.errorInfo);
                            HIVE_Reveice_Status = false;
                        }
                    }
                    break;
                case 运行阶段.HIVE_上传MachineState4_5:
                    {
                        //请求接口
                        RequestInfo requestInfo = httpRequest.SendRequest(RequestTool.请求类型.Multipart请求, "MachineState4-5", parameters);
                        //追加流程结果
                        mesFlowResult.requestMap.Add(运行阶段.HIVE_上传MachineState4_5.ToString(), requestInfo);

                        if (requestInfo.isSuccess())
                        {
                            //设置流程执行成功
                            mesFlowResult.SetSuccess();
                            HIVE_Reveice_Status = true;
                        }
                        else
                        {
                            //设置流程异常
                            mesFlowResult.SetError("HIVE_上传MachineState4步骤请求异常," + requestInfo.errorInfo);
                            HIVE_Reveice_Status = false;
                        }
                    }
                    break;
                case 运行阶段.HIVE_上传ErrorData:
                    {
                        //请求接口
                        RequestInfo requestInfo = httpRequest.SendRequest(RequestTool.请求类型.Multipart请求, "MachineError", parameters);
                        //追加流程结果
                        mesFlowResult.requestMap.Add(运行阶段.HIVE_上传ErrorData.ToString(), requestInfo);

                        if (requestInfo.isSuccess())
                        {
                            //设置流程执行成功
                            mesFlowResult.SetSuccess();
                            HIVE_Reveice_Status = true;
                        }
                        else
                        {
                            //设置流程异常
                            mesFlowResult.SetError("HIVE_上传ErrorData步骤请求异常," + requestInfo.errorInfo);
                            HIVE_Reveice_Status = false;
                        }
                    }
                    break;
                case 运行阶段.HIVE_上传首次定位成功:
                    {
                        //请求接口
                        RequestInfo requestInfo = httpRequest.SendRequest(RequestTool.请求类型.HIVEDATA请求, "MachineData1ST", parameters);
                        //追加流程结果
                        mesFlowResult.requestMap.Add(运行阶段.HIVE_上传首次定位成功.ToString(), requestInfo);

                        if (requestInfo.isSuccess())
                        {
                            //设置流程执行成功
                            mesFlowResult.SetSuccess();
                        }
                        else
                        {
                            //设置流程异常
                            mesFlowResult.SetError("HIVE_上传首次定位成功步骤请求异常," + requestInfo.errorInfo);
                        }
                    }
                    break;
                case 运行阶段.HIVE_上传CCD静态数据:
                    {
                        //请求接口
                        RequestInfo requestInfo = httpRequest.SendRequest(RequestTool.请求类型.HIVEDATA请求, "MachineDataCCDStatic", parameters);
                        //追加流程结果
                        mesFlowResult.requestMap.Add(运行阶段.HIVE_上传CCD静态数据.ToString(), requestInfo);

                        if (requestInfo.isSuccess())
                        {
                            //设置流程执行成功
                            mesFlowResult.SetSuccess();
                        }
                        else
                        {
                            //设置流程异常
                            mesFlowResult.SetError("HIVE_上传CCD静态数据步骤请求异常," + requestInfo.errorInfo);
                        }
                    }
                    break;
                case 运行阶段.HIVE_上传CCD动态数据:
                    {
                        //请求接口
                        RequestInfo requestInfo = httpRequest.SendRequest(RequestTool.请求类型.HIVEDATA请求, "MachineDataCCDDynamic", parameters);
                        //追加流程结果
                        mesFlowResult.requestMap.Add(运行阶段.HIVE_上传CCD动态数据.ToString(), requestInfo);

                        if (requestInfo.isSuccess())
                        {
                            //设置流程执行成功
                            mesFlowResult.SetSuccess();
                        }
                        else
                        {
                            //设置流程异常
                            mesFlowResult.SetError("HIVE_上传CCD动态数据步骤请求异常," + requestInfo.errorInfo);
                        }
                    }
                    break;
                case 运行阶段.HIVE_上传镭射数据:
                    {
                        //请求接口
                        RequestInfo requestInfo = httpRequest.SendRequest(RequestTool.请求类型.HIVEDATA请求, "MachineDataBaseLaser", parameters);
                        //追加流程结果
                        mesFlowResult.requestMap.Add(运行阶段.HIVE_上传镭射数据.ToString(), requestInfo);

                        if (requestInfo.isSuccess())
                        {
                            //设置流程执行成功
                            mesFlowResult.SetSuccess();
                        }
                        else
                        {
                            //设置流程异常
                            mesFlowResult.SetError("HIVE_上传镭射数据步骤请求异常," + requestInfo.errorInfo);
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
                
            }
            return false;
        }

        public enum HiveLogType
        {
            MachineState,
            MachineError,
            MachineData,
            MachineData_LAD,
            MachineState1,
            MachineState2,
            MachineState3,
            MachineState4,
            MachineState5,
            Other
        }

        private object locker = new object();
        public void SaveErrorHIVE(string result)
        {
            try
            {
                lock (locker)
                {
                    string fileName;
                    fileName = string.Format("{0}.txt", DateTime.Now.ToString("yyyy_MM_dd"));
                    string outputPath = @"D:\DATA\HIVE记录\HIVE异常记录";
                    if (!Directory.Exists(outputPath))
                    {
                        Directory.CreateDirectory(outputPath);
                    }
                    string fullFileName = Path.Combine(outputPath, fileName);
                    System.IO.FileStream fs;
                    //StreamWriter sw = new StreamWriter(fs, System.Text.Encoding.Default);
                    StreamWriter sw;
                    if (!File.Exists(fullFileName))
                    {
                        fs = new System.IO.FileStream(fullFileName, System.IO.FileMode.Append, System.IO.FileAccess.Write, FileShare.Read);
                        //StreamWriter sw = new StreamWriter(fs, System.Text.Encoding.Default);
                        sw = new StreamWriter(fs, System.Text.Encoding.Default);
                        sw.WriteLine(DateTime.Now.ToString("HH:mm:ss") + result + "");
                        sw.Close();
                        fs.Close();
                    }
                    else
                    {
                        fs = new System.IO.FileStream(fullFileName, System.IO.FileMode.Append, System.IO.FileAccess.Write, FileShare.Read);
                        //StreamWriter sw = new StreamWriter(fs, System.Text.Encoding.Default);
                        sw = new StreamWriter(fs, System.Text.Encoding.Default);
                        sw.WriteLine(DateTime.Now.ToString("HH:mm:ss") + result + "");
                        sw.Close();
                        fs.Close();
                    }
                }
            }
            catch
            {
            }
        }

        /// <summary>
        /// 格式化数据
        /// </summary>
        /// <param name="parameters">用于格式化DataStr的参数，不传递则使用实体自身的parameters参数进行格式化</param>
        public string formatDataStr(Dictionary<string, string> parameters = null)
        {
            string dataStr = string.Empty;
            //遍历数据,将关键之替换为实际参数
            if (parameters != null && parameters.Count > 0)
            {
                foreach (var dataKey in parameters.Keys)
                {
                    try
                    {
                        //格式化传递的数据
                        dataStr.Replace(dataKey, parameters[dataKey]);
                    }
                    catch (Exception ex) { }
                }
                return dataStr;
            }
            else
            {
                return "";
            }
        }
    }
}
