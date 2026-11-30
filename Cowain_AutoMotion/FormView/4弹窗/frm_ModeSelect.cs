using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using DevExpress.XtraEditors;
using Cowain_Machine.Flow;
using Cowain_AutoMotion.Flow.Hive;
using Cowain_AutoMotion;
using System.Threading;
using Chart;
using Cowain_Machine;
using Cowain_AutoMotion.Flow;
using Cowain_AutoMotion.Flow._3MESAndPDCA;
using Post;
using static Chart.ChartTime;
using Cowain_AutoDispenser.MESAndHIVE;
using static Cowain_AutoDispenser.MESAndHIVE.MESAndHIVEType;
using Cowain_AutoDispenser.MESAndHIVE.Flow.HIVE;
using Cowain_AutoMotion.Flow.MESAndHIVE.Control;

namespace Cowain_Form.FormView
{
    public partial class frm_ModeSelect : DevExpress.XtraEditors.XtraForm
    {
        public static event Action<bool> hashShowDelegate;
        //初始化HIVE报警信息上传
        private IMESFlow hiveFlow;
        //初始化MES流程
        private IMESFlow mesFlow;
        MESFlowResult result;
        /// <summary>
        /// UC_Dry_Run跑载具模式
        /// </summary>
        public static bool UC_Dry_Run = false;
        public frm_ModeSelect(ref clsMachine pM)
        {
            //实例化hive报警流程
            hiveFlow = new HIVEFlow();
            //实例化MES流程
            mesFlow = new ICTMESFlow();

            InitializeComponent();

            pMachine = pM;
        }

        #region 自定义变量
        public clsMachine pMachine;
        public enum enWorkMode
        {
            Running = 0,
            Idle,
            Engineering,
            Planned_Downtime,
            Manually_Downtime,
            original
        }

        private enWorkMode m_CurMode = enWorkMode.original;
        /// <summary>
        /// 生产模式
        /// </summary>
        public enWorkMode CurMode
        {
            get
            {
                return m_CurMode;
            }

            set
            {
                m_CurMode = value;
            }
        }

        public enum enPlanMode
        {
            日常点检 = 0,
            更换AB胶水,
            更换HM胶水,
            更换针头,
            更换胶阀,
            压力测试,
            镭射标定,
            设备耗材更换,
            MaterialReplacement,
            周点检,
            胶水称重,
            LAD,
            其它,
            original,
            HashKey = 15,
            OnlineProcessing = 16,
            Tuning_Debug_Material_Run = 17
        }

        private enPlanMode m_CurStopMode = enPlanMode.original;
        /// <summary>
        /// 计划停机模式
        /// </summary>
        public enPlanMode CurStopMode
        {
            get
            {
                return m_CurStopMode;
            }

            set
            {
                m_CurStopMode = value;
            }
        }

        private int m_GantryType = -1;
        /// <summary>
        /// 龙门类型0：前  1：后
        /// </summary>
        public int GantryType
        {
            get
            {
                return m_GantryType;
            }

            set
            {
                m_GantryType = value;
            }
        }
        string starttime = "";
        string stoptime = "";

        /// <summary>
        /// 查询等待提示窗
        /// </summary>
        private HandleWait m_HandleWait = new HandleWait();
        #endregion     

        #region 自定义方法
        /// <summary>
        /// 发送HIVE（计划停机）
        /// </summary>
        /// <param name="errorcode">错误编码</param>
        /// <param name="messgae">错误信息</param>
        /// <param name="errtype">错误类型</param>
        public void SendHive(string errorcode, string messgae, string errtype, string badge = "")
        {
            // bool send = frm_Main.formData.ChartTime1.MalPlan();
            HIVEControl.GetInstance().HIVESendMachineState(4, errorcode, messgae, errtype, badge);
            if (MachineDataDefine.machineState.b_UseHive )// && send)
            {
                HIVEControl.GetInstance().HIVESendErrorData(4,errorcode, errtype, messgae, DateTime.Now.AddMilliseconds(-new Random().Next(1000, 3000)), DateTime.Now, false, badge);
            }
            if (MachineDataDefine.machineState.b_UseRemoteQualification)
            {
                HIVEControl.GetInstance().HIVESendErrorData(4,errorcode, errtype, messgae, DateTime.Now.AddMilliseconds(-new Random().Next(1000, 3000)), DateTime.Now, true, badge);
            }
        }
        #endregion

        private void labPlanned_Click(object sender, EventArgs e)
        {

            frm_Maintenance fm = new frm_Maintenance(ref pMachine);
            if (fm.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    m_HandleWait.ShowWait();
                    #region 主要逻辑
                    if (fm.CurMode == frm_Maintenance.enPlanMode.日常点检)
                    {
                        m_CurStopMode = enPlanMode.日常点检;
                        //SendHive("PD-01", "Check", "Daily Maintenance");
                    }
                    else if (fm.CurMode == frm_Maintenance.enPlanMode.更换AB胶水)
                    {
                        m_CurStopMode = enPlanMode.更换AB胶水;
                        //SendHive("PD-02", "AB Glue", "Glue Change");
                    }
                    else if (fm.CurMode == frm_Maintenance.enPlanMode.更换HM胶水)
                    {
                        m_CurStopMode = enPlanMode.更换HM胶水;
                        //SendHive("PD-02", "HM Gule", "Glue Change");
                    }
                    else if (fm.CurMode == frm_Maintenance.enPlanMode.更换针头)
                    {
                        m_CurStopMode = enPlanMode.更换针头;
                        //SendHive("PD-03", "", "Needle Change");
                    }
                    else if (fm.CurMode == frm_Maintenance.enPlanMode.更换胶阀)
                    {
                        m_CurStopMode = enPlanMode.更换胶阀;
                        //SendHive("PD-04", "", "Valve Change");
                    }
                    else if (fm.CurMode == frm_Maintenance.enPlanMode.压力测试)
                    {
                        m_CurStopMode = enPlanMode.压力测试;
                        //SendHive("PD-05", "", "Stress Test");
                    }
                    else if (fm.CurMode == frm_Maintenance.enPlanMode.镭射标定)
                    {
                        m_CurStopMode = enPlanMode.镭射标定;
                        //SendHive("PD-06", "", "Laser Calibration");
                    }
                    else if (fm.CurMode == frm_Maintenance.enPlanMode.设备耗材更换)
                    {
                        m_CurStopMode = enPlanMode.设备耗材更换;
                        //SendHive("PD-07", "", "Consumable Part Replacement");
                    }
                    else if (fm.CurMode == frm_Maintenance.enPlanMode.MaterialReplacement)
                    {
                        m_CurStopMode = enPlanMode.MaterialReplacement;
                        //SendHive("PD-08", "", "Material Replacement");
                    }
                    else if (fm.CurMode == frm_Maintenance.enPlanMode.周点检)
                    {
                        m_CurStopMode = enPlanMode.周点检;
                        //SendHive("PD-09", "", "Weekly Maintenance");
                    }
                    else if (fm.CurMode == frm_Maintenance.enPlanMode.胶水称重)
                    {
                        m_CurStopMode = enPlanMode.胶水称重;
                        //SendHive("PD-09", "", "Weekly Maintenance");
                    }
                    else if (fm.CurMode == frm_Maintenance.enPlanMode.其它)
                    {
                        m_CurStopMode = enPlanMode.其它;
                        //SendHive("PD-101", "", "Others");
                    }
                    else if (fm.CurMode == frm_Maintenance.enPlanMode.LAD)
                    {
                        m_CurStopMode = enPlanMode.LAD;
                        //SendHive("PD-101", "", "Others");
                    }
                    else if (fm.CurMode == frm_Maintenance.enPlanMode.HashKey)
                    {
                        m_CurStopMode = enPlanMode.HashKey;
                        //SendHive("PD-101", "", "Others");
                    }
                    else if (fm.CurMode == frm_Maintenance.enPlanMode.OnlineProcessing)
                    {
                        m_CurStopMode = enPlanMode.OnlineProcessing;
                        //SendHive("PD-101", "", "Others");
                    }
                    else if (fm.CurMode == frm_Maintenance.enPlanMode.Tuning_Debug_Material_Run)
                    {
                        m_CurStopMode = enPlanMode.Tuning_Debug_Material_Run;
                        //SendHive("PD-101", "", "Others");
                    }
                    else
                    {
                        MsgBoxHelper.DxMsgShowErr("请选择计划停机类型！");
                        return;
                    }
                    m_CurMode = enWorkMode.Planned_Downtime;
                    this.DialogResult = DialogResult.OK;

                    MachineDataDefine.hive_mac = Commons.GetMacAdd("HIVE");
                    if (MachineDataDefine.hive_mac == "00:00:00:00:00:00" || string.IsNullOrWhiteSpace(MachineDataDefine.hive_mac))
                    {
                        MachineDataDefine.NGmac = true;
                    }
                    #endregion

                }
                catch (Exception)
                {

                }
                finally
                {
                    m_HandleWait.CloseWait();
                }
            }
        }

        private void labRunning_Click(object sender, EventArgs e)
        {

            #region Cancel
            //if (MsgBoxHelper.DxMsgShowQues("确定要将HIVE切换到Running吗？") == DialogResult.Yes)
            //{
            //    frm_PlanDoubleConfirm doubleConfm = new frm_PlanDoubleConfirm(ref pMachine);
            //    doubleConfm.NeedSN = false;
            //    doubleConfm.PlanType = "";
            //    if (doubleConfm.ShowDialog() == DialogResult.OK)
            //    {
            //        m_CurMode = enWorkMode.Running;
            //        this.DialogResult = DialogResult.OK;
            //        MachineDataDefine.b_UseLAD = false;
            //        MachineDataDefine.machineState.b_UseMes = true;



            //        MachineDataDefine.hive_mac = Commons.GetMacAdd("HIVE");

            //        if (MachineDataDefine.hive_mac == "00:00:00:00:00:00" || string.IsNullOrWhiteSpace(MachineDataDefine.hive_mac))
            //        {
            //            LogAuto.Notify("获取Mac地址:" + "00:00:00:00:00:00" + "-" + "操作卡号:" + MachineDataDefine.m_CardID + "_" + "历史状态:" + frm_Main.formData.ChartTime1.RunStatus + "_" + "当前状态:" + m_CurMode, (int)MachineStation.主监控, LogLevel.Info);
            //            MachineDataDefine.NGmac = true;
            //        }
            //        else
            //        {
            //            LogAuto.Notify("获取Mac地址:" + MachineDataDefine.hive_mac + "-" + "操作卡号:" + MachineDataDefine.m_CardID + "_" + "历史状态:" + frm_Main.formData.ChartTime1.RunStatus + "_" + "当前状态:" + m_CurMode, (int)MachineStation.主监控, LogLevel.Info);
            //        }
            //        if (MachineDataDefine.machineState.b_UseMes)
            //        {
            //            Task.Run(() =>
            //            {
            //                Dictionary<string, string> datas = new Dictionary<string, string>();
            //                MesPostData mesPostData = new MesPostData();
            //                //获取软件哈希值
            //                mesPostData.results = HIVEDataDefine.GetHashKey(ref datas);
            //                if (datas.Count > 0)
            //                {
            //                    string str = "";
            //                    foreach (string item in datas.Keys)
            //                    {
            //                        str = item + ": " + datas[item] + "\r\n";
            //                    }
            //                    pMachine.ErrorToMes("以下文件未找到或文件为空：\r\n" + str);
            //                    return;
            //                }
            //                mesPostData.serial_Number = "SN";

            //                MesResult mesResult = POSTClass.GetMesResult(mesPostData, CMDStep.CheckHashKey);

            //                if (!mesResult.Result)
            //                {
            //                    pMachine.ErrorToMes(mesResult.RetMsg);
            //                    return;
            //                }
            //            });
            //        }
            //    }


            //    hashShowDelegate(false);
            //}

            #endregion
            if (!frm_Main.GetInstance().CheckHashKey()&& MachineDataDefine.machineState.b_UseMes)
            {
                return;
            }
        }

        private void labEngineering_Click(object sender, EventArgs e)
        {
            if (frm_Maintenance.isOnlineProcessing)
            {
                MsgBoxHelper.DxMsgShowErr("当前状态已在Engineering");
                return;
            }
            
            hashShowDelegate(false);
        }

        private void labManually_Click(object sender, EventArgs e)
        {
            hashShowDelegate(false);
        }

        private void frm_ModeSelect_Load(object sender, EventArgs e)
        {

            if (pMachine.m_LoginUser == MotionBase.Sys_Define.enPasswordType.Maker)
            // if (pMachine.m_LoginUser == MotionBase.Sys_Define.enPasswordType.Eng)
            {
                labEngineering.Enabled = true;
                labIdle.Enabled = true;
            }
            else
            {
                labEngineering.Enabled = false;
                labIdle.Enabled = false;
            }
        }

        private void labIdle_Click(object sender, EventArgs e)
        {


            if (frm_Maintenance.isOnlineProcessing &&
                pMachine.m_LoginUser != MotionBase.Sys_Define.enPasswordType.Maker)
            {
                MsgBoxHelper.DxMsgShowErr("无法从Engineering手动切换到IDLE");
                return;
            }
            hashShowDelegate(false);
        }

        private void frm_ModeSelect_FormClosed(object sender, FormClosedEventArgs e)
        {
            //不启用hive也能够改变勾选项
            if (!MachineDataDefine.machineState.b_UseHive)
            {
                frm_Recipe.GetInstance().CheckedChanged();

            }
        }

        private void labelControl1_Click(object sender, EventArgs e)
        {
            
            if (!frm_Main.GetInstance().CheckHashKey() && MachineDataDefine.machineState.b_UseMes)
            {
                return;
            }
        }
    }
}