using Cowain_AutoDispenser.MESAndHIVE.Flow.HIVE;
using Cowain_AutoDispenser.MESAndHIVE;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Cowain_Machine;
using Cowain_AutoMotion.Flow.Hive;
using Get_SHA1_Help;
using System.Threading;
using System.IO;
using Chart;
using static Chart.ChartTime;
using ToolTotal;
using Cowain_Form.FormView;

namespace Cowain_AutoMotion.Flow.MESAndHIVE.Control
{
    /// <summary>
    /// HIVE相关控制层代码
    /// </summary>
    public class HIVEControl
    {
        private static HIVEControl thisHIVEControll;

        private static object obj = new object();
        private static object obj1 = new object();
        static IniFile myIniFile = new IniFile(@"C:\Hive\LatestHiveState.ini");
        /// <summary>
        /// 上一次HIVE发送状态
        /// </summary>
        //public static int PreviousState
        //{
        //    set
        //    {
        //        myIniFile.IniWriteValue("machine_state", "sequence_0", value.ToString());
        //        myIniFile.IniWriteValue("machine_state", "sequence_1", value.ToString());
        //    }
        //    get
        //    {
        //        return int.Parse(myIniFile.IniReadValue("machine_state", "sequence_0"));
        //    }
        //}
        /// <summary>
        /// 单例模式
        /// </summary>
        /// <returns></returns>
        public static HIVEControl GetInstance()
        {
            lock (obj)
            {
                if (thisHIVEControll == null)
                {
                    thisHIVEControll = new HIVEControl();
                }
            }
            return thisHIVEControll;
        }

        /// <summary>
        /// 构造方法
        /// </summary>
        public HIVEControl()
        {
            //初始化HIVE接口流程
            hiveFlow = new HIVEFlow();
            if (MachineDataDefine.settingData.Site == "GTK")
            {
                //初始化MES接口流程
                mesFlow = new GTKMESFlow();
            }
            else
            {
                //初始化MES接口流程
                mesFlow = new ICTMESFlow();
            }
        }

        #region 属性

        /// <summary>
        /// HIVE流程
        /// </summary>
        IMESFlow hiveFlow;
        /// <summary>
        /// MES流程
        /// </summary>
        IMESFlow mesFlow;

        #endregion

        #region 方法
        /// <summary>
        /// 发送HIVE-机台异常
        /// </summary>
        /// <param name="errorcode">异常代码</param>
        /// <param name="errtype">异常类型</param>
        /// <param name="messgae">异常消息</param>
        /// <param name="occurrence_time">开始时间</param>
        /// <param name="resolved_time">结束时间</param>
        /// <param name="isauto">true 非手动出现的异常，false 手动出现的异常</param>
        /// <returns>上传成功与否</returns>
        public bool HIVESendErrorData(int status, string errorcode, string errtype, string messgae, DateTime occurrence_time, DateTime resolved_time, bool isremote, string type = "error")
        {
            try
            {
                //组合流程所需参数
                Dictionary<string, string> param = new Dictionary<string, string>();

                //if (errtype.Contains("錯誤"))
                //{
                //    errtype = "Others";
                //    errorcode = "O-O1-99";
                //}
                if (Noupdata(messgae))
                {
                    return true;
                }

                //messgae = GetEnglish(messgae);//上传的中文替换成英文
                //errtype = GetErroeType(messgae, errtype);//上传的英文替换成报错类型
                //errorcode = GetErroeCode(messgae, errorcode);//上传的英文替换成报错code
                param.Add("当前状态", "5");
                param.Add("错误类型", errtype);
                param.Add("错误代码", errorcode);
                param.Add("类型", type);
                param.Add("错误开始时间", occurrence_time.ToString(TimeTool.GetHIVETimeFormat()));
                param.Add("解决时间", resolved_time.ToString(TimeTool.GetHIVETimeFormat()));
                param.Add("错误内容", messgae);

                //判断是否启用远程模式
                if (isremote)
                {
                    param.Add("远程模式", "true");
                }
                else
                {
                    param.Add("远程模式", "false");
                }

                //请求流程
                hiveFlow.Action(MESAndHIVEType.HIVE.方法.上传ErrorData, param);
                //获取结果
                MESFlowResult result = hiveFlow.GetMESFlowResult(MESAndHIVEType.HIVE.方法.上传ErrorData, 3000);

                if (result.flowRunStatus == MESFlowResult.FlowRunStatus.success)
                {
                    return true;
                }
                return false;
            }
            catch (Exception)
            {
                return false;
            }
        }

        /// <summary>
        /// 发送HIVE-机台状态
        /// 并且继续上传Mes MachineState
        /// </summary>
        /// <param name="machineState">机台状态</param>
        /// <param name="errorcode">机台状态4-5不能为空</param>
        /// <param name="messgae">错误详情</param>
        /// <param name="errtype">错误类型</param>
        /// <param name="badge">操作卡号</param>
        /// <returns>上传成功与否</returns>
        public bool HIVESendMachineState(int machineState, string errorcode, string messgae, string errtype, string badge = "")
        {
            //Task.Run(() =>
            //{
            //    MESSendMACHINESTATE(machineState, errorcode, messgae, errtype,DateTime.Now, isRemote, badge);
            //});
            if (MESDataDefine.StrCMD == ""&& MachineDataDefine.settingData.Site == "GTK"&& machineState == 1)
            {
                MsgBoxHelper.DxMsgShowInfo("未获取到令牌" + "\r\nCh?a nh?p ID OP");
                return false;
            }
            DateTime dateTime = DateTime.Now;
            LogAuto.SaveHiveMachineLog("开始计时");
            if (MachineDataDefine.machineState.b_UseHive)
            {
                //改变状态，不传
                if (machineState == 5 && Noupdata(messgae))
                {
                    //ChartTime.runStatus = (MachineStatus)machineState;
                    return true;
                }
                if (HIVESendMachinestate(machineState, errorcode, messgae, errtype, dateTime, false, badge))
                {
                    ChartTime.runStatus = (MachineStatus)machineState;
                    frm_Recipe.GetInstance().CheckedChanged();
                }
                if (MachineDataDefine.machineState.isConnectPLC)
                {
                    if (HIVESendPLCMachinestate(machineState, errorcode, messgae, errtype, dateTime.AddMilliseconds(100), false, badge))
                    {
                        ChartTime.PLCrunStatus = (MachineStatus)machineState;
                    }
                    
                }
            }
            else
            {
                ChartTime.runStatus = (MachineStatus)machineState;
            }
            
            if (MachineDataDefine.machineState.b_UseRemoteQualification){
                HIVESendMachinestate(machineState, errorcode, messgae, errtype, dateTime, true, badge);
                if (!MachineDataDefine.machineState.b_UseHive)
                {
                    ChartTime.runStatus = (MachineStatus)machineState;
                }
            }
            return true;

        }
        /// <summary>
        /// 发送HIVE-机台状态
        /// 并且继续上传Mes MachineState
        /// </summary>
        /// <param name="machineState">机台状态</param>
        /// <param name="errorcode">机台状态4-5不能为空</param>
        /// <param name="errorcode">机台状态4-5不能为空</param>
        /// <param name="messgae">错误详情</param>
        /// <param name="errtype">错误类型</param>
        /// <param name="sequence">流道ID 默认为0</param>
        /// <param name="badge">操作卡号</param>
        /// <returns>上传成功与否</returns>
        public bool HIVESendMachinestate(int machineState, string errorcode, string messgae, string errtype,DateTime dateTime, bool isRemote, string badge = "")
        {
            try
            {
                lock (obj1)
                {
                    //当前状态与上一次状态一致，直接跳出
                    LogAuto.SaveHiveMachineLog("开始刷新hashKey值");
                    RefreshhashKey();//再次刷新hashKey值

                    LogAuto.SaveHiveMachineLog("完成刷新hashKey值");
                    //处理参数
                    Dictionary<string, string> mesParam = new Dictionary<string, string>();
                    Dictionary<string, string> param = new Dictionary<string, string>();
                    if (machineState == 4)
                    {
                        machineState = 5;
                    }
                    param.Add("当前状态", machineState.ToString());
                    param.Add("状态改变时间", dateTime.ToString(TimeTool.GetHIVETimeFormat()));
                    //param.Add("变更前状态", sequence.ToString());
                    if ((int)ChartTime.runStatus == 4)
                    {
                        param.Add("以前状态", "5");
                    }
                    else
                    {
                        param.Add("以前状态", ((int)ChartTime.runStatus).ToString());

                    }
                    if (isRemote)
                    {
                        param.Add("远程模式", "true");
                    }
                    else
                    {
                        param.Add("远程模式", "false");
                    }

                    param.Add("软件版本", MESDataDefine.MESLXData.SW_Version);
                    string hash = Get_SHA1();
                    param.Add("哈希值内容", hash);
                    param.Add("卡号", badge);
                    param.Add("流道编号", "0");
                    string aaa = "";
                    if (MachineDataDefine.machineState.isConnectPLC)
                    {
                        aaa = "\r\n" + "\"status\":\"\"," + "\r\n" + "\"degraded_sequence\":\"\",";
                    }
                    else
                    {
                        aaa = "\r\n" + "\"status\":\"degraded\"," + "\r\n" + "\"degraded_sequence\":\"['1']\",";
                    }
                    param.Add("流道信息", aaa);
                    MESAndHIVEType.运行阶段 hiveType = MESAndHIVEType.HIVE.方法.上传MachineState1_3;
                    //流程结果
                    MESFlowResult result = null;

                    //1-3进入此处处理
                    if (machineState <= 3)
                    {
                        mesParam.Add("报警或计划停机代码", "");
                        mesParam.Add("报警或计划停机消息", "");
                        mesParam.Add("报警或计划停机详情", "");
                    }
                    //4-5进入此处处理
                    else
                    {
                        //组合4，5状态相关参数
                        param.Add("错误代码", errorcode);
                        param.Add("错误类型", errtype);
                        param.Add("错误详情", messgae);
                        string hive_Old_New_sn = "";
                        hive_Old_New_sn += "\"old_sn\":" + "\"" + "" + "\"," + "\r\n" +
                            "\"new_sn\":" + "\"" + "\"";
                        param.Add("更换SN信息", hive_Old_New_sn);
                        //组合MES上传MachineState相关参数
                        mesParam.Add("报警或计划停机代码", errorcode);
                        mesParam.Add("报警或计划停机消息", messgae);
                        mesParam.Add("报警或计划停机详情", errtype);
                        hiveType = MESAndHIVEType.HIVE.方法.上传MachineState4_5;
                    }
                    hiveFlow.Action(hiveType, param);
                    result = hiveFlow.GetMESFlowResult(hiveType, 3000);
                    //if (MachineDataDefine.machineState.isConnectPLC)
                    //{
                    //    param["以前状态"] = ((int)ChartTime.PLCrunStatus).ToString();
                    //    param["流道编号"] = "1";
                    //    param["流道信息"] = "";
                    //    hiveFlow1.Action(hiveType, param);
                    //    hiveFlow1.GetMESFlowResult(hiveType, 3000);
                    //}
                    if (result.flowRunStatus != MESFlowResult.FlowRunStatus.success)
                    {
                        return false;
                    }
                    else
                    {
                        if (!result.requestMap[((MESAndHIVEType.运行阶段)hiveType).ToString()].returnData.Contains("Success machinestate logged"))
                        {
                            return false;
                        }
                    }
                    #region MES上传HIVE状态
                    if (result.flowRunStatus == MESFlowResult.FlowRunStatus.success&& !isRemote)
                    {
                        mesParam.Add("设备ID", MESDataDefine.MESLXData.terminalName);
                        mesParam.Add("制程站ID", MachineDataDefine.settingData.Station);
                        mesParam.Add("机台状态", machineState.ToString());
                        mesParam.Add("状态改变时间", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
                        mesParam.Add("张三", MachineDataDefine.Login_CardID);
                        mesParam.Add("CM线体编码", MachineDataDefine.settingData.Line);
                        mesParam.Add("哈希值内容", Get_SHA1("mes_MachineState"));
                        mesParam.Add("软件版本号", MESDataDefine.MESLXData.SW_Version);
                        mesParam.Add("流道编号", "0");
                        mesFlow.Action(MESAndHIVEType.MES.流程.HIVEState上传MES流程, mesParam);
                    }
                    #endregion
                    return true;
                }
            }
            catch (Exception)
            {
                return false;
            }
        }
        /// <summary>
        /// 发送HIVE-PLC状态
        /// </summary>
        /// <param name="machineState">机台状态</param>
        /// <param name="errorcode">机台状态4-5不能为空</param>
        /// <param name="errorcode">机台状态4-5不能为空</param>
        /// <param name="messgae">错误详情</param>
        /// <param name="errtype">错误类型</param>
        /// <param name="sequence">流道ID 默认为0</param>
        /// <param name="badge">操作卡号</param>
        /// <returns>上传成功与否</returns>
        public bool HIVESendPLCMachinestate(int machineState, string errorcode, string messgae, string errtype,DateTime dateTime, bool isRemote, string badge = "")
        {
            try
            {
                lock (obj1)
                {

                    //当前状态与上一次状态一致，直接跳出
                    RefreshhashKey();//再次刷新hashKey值

                    //处理参数
                    Dictionary<string, string> mesParam = new Dictionary<string, string>();
                    Dictionary<string, string> param = new Dictionary<string, string>();
                    if (machineState == 4)
                    {
                        machineState = 5;
                    }
                    param.Add("当前状态", machineState.ToString());
                    param.Add("状态改变时间", dateTime.ToString(TimeTool.GetHIVETimeFormat()));
                    //param.Add("变更前状态", sequence.ToString());
                    if (((int)ChartTime.PLCrunStatus) == 4)
                    {
                        param.Add("以前状态", "5");
                    }
                    else
                    {
                        param.Add("以前状态", ((int)ChartTime.PLCrunStatus).ToString());
                    }
                    if (isRemote)
                    {
                        param.Add("远程模式", "true");
                    }
                    else
                    {
                        param.Add("远程模式", "false");
                    }

                    param.Add("软件版本", MESDataDefine.MESLXData.SW_Version);
                    string hash = Get_SHA1();
                    param.Add("哈希值内容", hash);
                    param.Add("卡号", badge);
                    param.Add("流道编号", "1");
                    param.Add("流道信息", "");
                    MESAndHIVEType.运行阶段 hiveType = MESAndHIVEType.HIVE.方法.上传MachineState1_3;
                    //流程结果
                    MESFlowResult result = null;

                    //1-3进入此处处理
                    if (machineState <= 3)
                    {
                        mesParam.Add("报警或计划停机代码", "");
                        mesParam.Add("报警或计划停机消息", "");
                        mesParam.Add("报警或计划停机详情", "");
                    }
                    //4-5进入此处处理
                    else
                    {
                        //组合4，5状态相关参数
                        param.Add("错误代码", errorcode);
                        param.Add("错误类型", errtype);
                        param.Add("错误详情", messgae);
                        string hive_Old_New_sn = "";
                        hive_Old_New_sn += "\"old_sn\":" + "\"" + "" + "\"," + "\r\n" +
                            "\"new_sn\":" + "\"" + "\"";
                        param.Add("更换SN信息", hive_Old_New_sn);
                        //组合MES上传MachineState相关参数
                        mesParam.Add("报警或计划停机代码", errorcode);
                        mesParam.Add("报警或计划停机消息", errtype);
                        mesParam.Add("报警或计划停机详情", messgae);
                        hiveType = MESAndHIVEType.HIVE.方法.上传MachineState4_5;
                        if (errtype.Contains("Manually Downtime"))
                        {
                            return true;
                        }
                    }
                    hiveFlow.Action(hiveType, param);
                    result = hiveFlow.GetMESFlowResult(hiveType, 3000);
                    if (result.flowRunStatus != MESFlowResult.FlowRunStatus.success)
                    {
                        return false;
                    }
                    else
                    {
                        if (!result.requestMap[((MESAndHIVEType.运行阶段)hiveType).ToString()].returnData.Contains("Success machinestate logged"))
                        {
                            return false;
                        }
                    }
                    return true;
                }
            }
            catch (Exception)
            {
                return false;
            }
        }

        public bool MESSendMACHINESTATE(int machineState, string errorcode, string messgae, string errtype,DateTime changeTime, bool isRemote, string badge = "")
        {
            try
            {
                //处理参数
                Dictionary<string, string> mesParam = new Dictionary<string, string>();
                //mesParam.Add("制程名", MachineDataDefine.settingData.Station);
                mesParam.Add("唯一请求ID", MachineDataDefine.settingData.Station + "_" + DateTime.Now.ToString("yyyyMMddHHmmssfff"));
                mesParam.Add("设备ID", MESDataDefine.MESLXData.terminalName);
                mesParam.Add("制程站ID", MachineDataDefine.settingData.Station);
                mesParam.Add("机台状态", machineState.ToString());
                mesParam.Add("状态改变时间", changeTime.ToString("yyyy-MM-dd HH:mm:ss"));
                mesParam.Add("卡号", badge);
                mesParam.Add("CM线体编码", MachineDataDefine.settingData.Line);
                mesParam.Add("哈希值内容", Get_SHA1("mes_MachineState"));
                mesParam.Add("软件版本号", MESDataDefine.MESLXData.SW_Version);

                
                mesFlow.Action(MESAndHIVEType.MES.流程.HIVEState上传MES流程, mesParam);

            }
            catch (Exception ex)
            {
                //SaveDateHIVE(ex.Message, HiveLogType.Other);
                //HIVE_Reveice_Status = false;
               
            }


            return true;
        }
        #endregion

        #region 工具方法

        /// <summary>
        /// 修复中文乱码
        /// </summary>
        /// <param name="str">被修改中文</param>
        /// <returns>替换后英文</returns>
        public string GetEnglish(string str)
        {
            string[] strChinese = new string[] {
                "电磁阀Close逾时",
                "电机Abs位置移动逾时",
                "电机未Servo_On",
                "胶水已过开封有效期，请更换胶水！",
                "电机正极限",
                "电磁阀Open逾时"
                 };
            string[] strEnglish = new string[] {
                "The electromagnetic valve is close to the time",
                "The motor abs position moves over time",
                "The motor is not servo_on",
                "The glue has been open and open, please replace the glue!",
                "The motor is limit",
                "The electromagnetic valve is open to the time"
                 };
            for (int i = 0; i < strChinese.Length; i++)
            {
                if (str.Contains(strChinese[i]))
                {
                    str = str.Replace(strChinese[i], strEnglish[i]);
                }
            }
            return str;
        }

        /// <summary>
        /// 替换ErrorType
        /// </summary>
        /// <param name="str"></param>
        /// <returns></returns>
        public string GetErroeType(string str, string str_Type)
        {
            string[] strType = new string[] {
                "Cylinder Error",
                "Motion Error",
                "Motion Error",
                "Glue Error",
                "Motion Error",
                "Cylinder Error"
                 };
            string[] strEnglish = new string[] {
                "The electromagnetic valve is close to the time",
                "The motor abs position moves over time",
                "The motor is not servo_on",
                "The glue has been open and open, please replace the glue!",
                "The motor is limit",
                "The electromagnetic valve is open to the time"
                 };
            for (int i = 0; i < strEnglish.Length; i++)
            {
                if (str.Contains(strEnglish[i]))
                {
                    //str_Type = str.Replace(strEnglish[i], strType[i]);
                    str_Type = strType[i];
                }
            }
            return str_Type;
        }

        /// <summary>
        /// 替换ErrorCode
        /// </summary>
        /// <param name="str"></param>
        /// <returns></returns>
        public string GetErroeCode(string str, string str_code)
        {
            string[] strCode = new string[] {
                "C-I0-69",
                "M-X1-69",
                "M-X1-70",
                "G-G1-69",
                "M-X1-71",
                "C-I0-70"
                 };
            string[] strEnglish = new string[] {
                "The electromagnetic valve is close to the time",
                "The motor abs position moves over time",
                "The motor is not servo_on",
                "The glue has been open and open, please replace the glue!",
                "The motor is limit",
                "The electromagnetic valve is open to the time"
                 };
            for (int i = 0; i < strEnglish.Length; i++)
            {
                if (str.Contains(strEnglish[i]))
                {
                    //str_code = str.Replace(strEnglish[i], strCode[i]);
                    str_code = strCode[i];
                }
            }
            return str_code;
        }

        /// <summary>
        /// 获取上传Hash Key
        /// </summary>
        /// <param name="type">传递 mes_MachineState 代表只返回用于上传MES使用的哈希值</param>
        /// <returns></returns>
        public string Get_SHA1(string type = "")
        {
            string resultdata = "";

            //用于MES 上传 MachineState 使用的哈希值
            if (type == "mes_MachineState")
            {
                resultdata += "\"mS_SHA1\":\"" + MachineDataDefine.hashKey.MS_SHA1 + "\"," +
                    "\"vS_SHA1\":\"" + MachineDataDefine.hashKey.VS_SHA1 + "\"," +
                    "\"cD_SHA1\":\"" + MachineDataDefine.hashKey.CDSHA1[0] + "\",";
                return resultdata;
            }

            if (MachineDataDefine.hashKey.MS_SHA1 != "" && MachineDataDefine.hashKey.MS_SHA1.Length > 10)
            {
                resultdata += "\"MS_SHA1\":\"" + MachineDataDefine.hashKey.MS_SHA1 + "\",";
            }
            if (MachineDataDefine.hashKey.VS_SHA1 != "" && MachineDataDefine.hashKey.VS_SHA1.Length > 10)
            {
                resultdata += "\"VS_SHA1\":\"" + MachineDataDefine.hashKey.VS_SHA1 + "\",";
            }
            if (MachineDataDefine.hashKey.RS_SHA1 != "" && MachineDataDefine.hashKey.RS_SHA1.Length > 10)
            {
                resultdata += "\"RS_SHA1\":\"" + MachineDataDefine.hashKey.RS_SHA1 + "\",";
            }
            if (MachineDataDefine.hashKey.IS_SHA1 != "" && MachineDataDefine.hashKey.IS_SHA1.Length > 10)
            {
                resultdata += "\"IS_SHA1\":\"" + MachineDataDefine.hashKey.IS_SHA1 + "\",";
            }
            if (MachineDataDefine.hashKey.PLC_SHA1 != "" && MachineDataDefine.hashKey.PLC_SHA1.Length > 10)
            {
                resultdata += "\"PLC_SHA1\":\"" + MachineDataDefine.hashKey.PLC_SHA1 + "\",";
            }

            for (int i = 0; i < MachineDataDefine.hashKey.CDSHA1.Length; i++)
            {
                if (i == 0 && MachineDataDefine.hashKey.CDSHA1[i] != "" && MachineDataDefine.hashKey.CDSHA1.Length > 10)
                {
                    resultdata += "\"CD_SHA1\":\"" + MachineDataDefine.hashKey.CDSHA1[i] + "\",";
                }
                else if (MachineDataDefine.hashKey.CDSHA1[i] != "" && MachineDataDefine.hashKey.CDSHA1.Length > 10)
                {
                    resultdata += "\"CD" + (i + 1) + "_SHA1\":\"" + MachineDataDefine.hashKey.CDSHA1[i] + "\",";
                }
            }
            for (int i = 0; i < MachineDataDefine.hashKey.VLSHA1.Length; i++)
            {
                if (MachineDataDefine.hashKey.VLSHA1[i] != "" && MachineDataDefine.hashKey.VLSHA1.Length > 10)
                {
                    resultdata += "\"VL" + (i + 1) + "_SHA1\":\"" + MachineDataDefine.hashKey.VLSHA1[i] + "\",";
                }
            }

            for (int i = 0; i < MachineDataDefine.hashKey.VRSHA1.Length; i++)
            {
                if (MachineDataDefine.hashKey.VRSHA1[i] != "" && MachineDataDefine.hashKey.VRSHA1.Length > 10)
                {
                    resultdata += "\"VR" + (i + 1) + "_SHA1\":\"" + MachineDataDefine.hashKey.VRSHA1[i] + "\",";
                }
            }
            return resultdata;
        }

        private bool RefreshhashKey()
        {
            List<Task> tasks = new List<Task>();
            bool flag = true;

            if (!String.IsNullOrEmpty(MachineDataDefine.hashKey.MS_SHA1_Path))
            {
                MachineDataDefine.hashKey.MS_SHA1 = "";
                MachineDataDefine.hashKey.MS_SHA1 = Get_SHA1ByPath(MachineDataDefine.hashKey.MS_SHA1_Path);
                if (MachineDataDefine.hashKey.MS_SHA1 == "")
                {
                    LogAuto.SaveHashKeyERROR("MS_SHA1未读到hashKey,路径:" + MachineDataDefine.hashKey.MS_SHA1_Path);
                    flag = false;
                }
            }
            if (!String.IsNullOrEmpty(MachineDataDefine.hashKey.VS_SHA1_Path))
            {
                MachineDataDefine.hashKey.VS_SHA1 = "";
                MachineDataDefine.hashKey.VS_SHA1 = Get_SHA1ByPath(MachineDataDefine.hashKey.VS_SHA1_Path);
                if (MachineDataDefine.hashKey.VS_SHA1 == "")
                {
                    LogAuto.SaveHashKeyERROR("VS_SHA1未读到hashKey,路径:" + MachineDataDefine.hashKey.VS_SHA1_Path);
                    flag = false;
                }
            }
            if (!String.IsNullOrEmpty(MachineDataDefine.hashKey.RS_SHA1_Path))
            {
                MachineDataDefine.hashKey.RS_SHA1 = "";
                MachineDataDefine.hashKey.RS_SHA1 = Get_SHA1ByPath(MachineDataDefine.hashKey.RS_SHA1_Path);
                if (MachineDataDefine.hashKey.RS_SHA1 == "")
                {
                    LogAuto.SaveHashKeyERROR("RS_SHA1未读到hashKey,路径:" + MachineDataDefine.hashKey.RS_SHA1_Path);
                    flag = false;
                }
            }
            if (!String.IsNullOrEmpty(MachineDataDefine.hashKey.LS_SHA1_Path))
            {
                MachineDataDefine.hashKey.LS_SHA1 = "";
                MachineDataDefine.hashKey.LS_SHA1 = Get_SHA1ByPath(MachineDataDefine.hashKey.LS_SHA1_Path);
                if (MachineDataDefine.hashKey.LS_SHA1 == "")
                {
                    LogAuto.SaveHashKeyERROR("LS_SHA1未读到hashKey,路径:" + MachineDataDefine.hashKey.LS_SHA1_Path);
                    flag = false;
                }
            }
            if (!String.IsNullOrEmpty(MachineDataDefine.hashKey.PLC_SHA1_Path))
            {
                MachineDataDefine.hashKey.PLC_SHA1 = "";
                MachineDataDefine.hashKey.PLC_SHA1 = Get_SHA1ByPath(MachineDataDefine.hashKey.PLC_SHA1_Path);
                if (MachineDataDefine.hashKey.PLC_SHA1 == "")
                {
                    LogAuto.SaveHashKeyERROR("PLC_SHA1未读到hashKey,路径:" + MachineDataDefine.hashKey.PLC_SHA1_Path);
                    flag = false;
                }
            }
            if (!String.IsNullOrEmpty(MachineDataDefine.hashKey.IS_SHA1_Path))
            {
                MachineDataDefine.hashKey.IS_SHA1 = "";
                MachineDataDefine.hashKey.IS_SHA1 = Get_SHA1ByPath(MachineDataDefine.hashKey.IS_SHA1_Path);
                if (MachineDataDefine.hashKey.IS_SHA1 == "")
                {
                    LogAuto.SaveHashKeyERROR("IS_SHA1未读到hashKey,路径:" + MachineDataDefine.hashKey.IS_SHA1_Path);
                    flag = false;
                }
            }

            //tasks.Add(Task.Run(() =>
            //{

                for (int i = 0; i < MachineDataDefine.hashKey.CDSHA1_Path.Length; i++)
                {
                    MachineDataDefine.hashKey.CDSHA1[i] = "";
                    if (!String.IsNullOrEmpty(MachineDataDefine.hashKey.CDSHA1_Path[i]))
                    {
                        MachineDataDefine.hashKey.CDSHA1[i] = Get_SHA1ByPath(MachineDataDefine.hashKey.CDSHA1_Path[i]);
                        if (MachineDataDefine.hashKey.CDSHA1[i] == "")
                        {
                            int a = i + 1;
                            LogAuto.SaveHashKeyERROR("CD" + Convert.ToString(a) + "_SHA1未读到hashKey,路径:" + MachineDataDefine.hashKey.CDSHA1_Path[i]);
                            flag = false;
                        }
                    }
                }
            //}));

            //tasks.Add(Task.Run(() =>
            //{
                for (int i = 0; i < MachineDataDefine.hashKey.VLSHA1_Path.Length; i++)
                {
                    MachineDataDefine.hashKey.VLSHA1[i] = "";
                    if (!String.IsNullOrEmpty(MachineDataDefine.hashKey.VLSHA1_Path[i]))
                    {
                        MachineDataDefine.hashKey.VLSHA1[i] = Get_SHA1ByPath(MachineDataDefine.hashKey.VLSHA1_Path[i]);
                        if (MachineDataDefine.hashKey.VLSHA1[i] == "")
                        {
                            int a = i + 1;
                            LogAuto.SaveHashKeyERROR("VL" + Convert.ToString(a) + "_SHA1未读到hashKey,路径:" + MachineDataDefine.hashKey.VLSHA1_Path[i]);
                            flag = false;
                        }
                    }
                }
            //}));

            //tasks.Add(Task.Run(() =>
            //{
                for (int i = 0; i < MachineDataDefine.hashKey.VRSHA1_Path.Length; i++)
                {
                    MachineDataDefine.hashKey.VRSHA1[i] = "";
                    if (!String.IsNullOrEmpty(MachineDataDefine.hashKey.VRSHA1_Path[i]))
                    {
                        MachineDataDefine.hashKey.VRSHA1[i] = Get_SHA1ByPath(MachineDataDefine.hashKey.VRSHA1_Path[i]);

                        if (MachineDataDefine.hashKey.VRSHA1[i] == "")
                        {
                            int a = i + 1;
                            LogAuto.SaveHashKeyERROR("VR" + Convert.ToString(a) + "_SHA1未读到hashKey,路径:" + MachineDataDefine.hashKey.VRSHA1_Path[i]);
                            flag = false;
                        }
                    }
                }
            ////}));

            //Task.WaitAll(tasks.ToArray());

            MachineDataDefine.hashKey.hashKeyAlarm = flag;

            MachineDataDefine.hashKey.WriteParams(MachineDataDefine.hashKey);
            Thread.Sleep(5);

            return flag;
        }

        private string Get_SHA1ByPath(string filepath)
        {
            //string StrSHA1_NAME = "";

            //if (File.Exists(filepath))
            //{
            //    try
            //    {
            //        filepath = "\"" + filepath + "\"";
            //        string SHA1NAME = Get_SHA1_Help_Class.GetFileSHA1Name(filepath);
            //        string[] tempsha1name = SHA1NAME.Replace("哈希:", "$").Split('$');
            //        string[] tempsha1name002 = tempsha1name[1].Replace("\r\n", "$").Split('$');
            //        StrSHA1_NAME = tempsha1name002[1];
            //    }
            //    catch
            //    {
            //        StrSHA1_NAME = "";
            //    }
            //}

            //return StrSHA1_NAME;

            return Hashkey_Get_SHA1.HashKeyQuickAccess.HashKeyInstance.Get_SHA1(filepath);

        }

        #endregion

        #region 报错不传
        private bool Noupdata(string messgae)
        {
            string[] errmeessage = new string[]
            {
                "OutRunner Error"
            };
            for (int i = 0; i < errmeessage.Length; i++)
            {
                if (messgae == errmeessage[i])
                {
                    return true;
                }
            }
            return false;
        }

        #endregion
    }
}
