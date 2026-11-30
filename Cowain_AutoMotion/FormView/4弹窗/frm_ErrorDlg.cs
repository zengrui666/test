using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using Cowain_Machine.Flow;
using System.Threading;
using MotionBase;
using Chart;   //EVT三色灯新增
using System.Threading.Tasks;
using System.Diagnostics;
using Cowain_Machine;
using Cowain_AutoMotion.Flow.Hive;
using Cowain_AutoMotion;
using Cowain_AutoMotion.Flow;
using Cowain_AutoMotion.Flow.MESAndHIVE.Control;
using static Chart.ChartTime;
using Cowain_AutoDispenser.MESAndHIVE;

namespace Cowain_Form.FormView
{
    public partial class frm_ErrorDlg : Form
    {
        public frm_ErrorDlg()
        {
            InitializeComponent();
        }

        public frm_ErrorDlg(ref Error pError, ref clsMachine pM)
        {
            //实例化MES流程
            if (MachineDataDefine.settingData.Site == "GTK")
            {
                mesFlow = new GTKMESFlow();
            }
            else
            {
                mesFlow = new ICTMESFlow();
            }
            m_Error = pError;
            pMachine = pM;
            InitializeComponent();
        }
        clsMachine pMachine;

        ImageList ImgList = new ImageList();
        int m_iSlectet = 0;
        Error m_Error;
        //public frm_Auto pAutoForm=null;
        DateTime starttime;
        DateTime stoptime;
        ChartTime.MachineStatus oldstatus = ChartTime.MachineStatus.idle;

        /// <summary>
        /// 报警计时器
        /// </summary>
        private Stopwatch sw;
        /// <summary>
        /// 报警开始时间
        /// </summary>
        public long Starterror_time = 0;
        /// <summary>
        /// 报警结束时间
        /// </summary>
        public long Stoperror_time = 0;
        /// <summary>
        /// 报警弹窗显示超过一定时间，HIVE自动上传Data
        /// </summary>
        int AlarmShowTime = 0;
        /// <summary>
        /// HIVEErrorData上传完成标识
        /// </summary>
        private bool HIVEErrorDataCompelet = false;
        /// <summary>
        /// 是否有报错弹窗显示(用与mes串机上传状态)
        /// </summary>
        public static bool IsErrorDlgShow = false;
        /// <summary>
        /// 是否点击确认关闭
        /// </summary>
        private bool Isallowclosing = false;
        private void frm_ErrorDlg_Shown(object sender, EventArgs e)
        {
            AlarmShowTime = 0;
            clsMSignalTower.NoUse_m_bBuzzer = false;
            //MachineDataDefine.ChkStatus.UpLoadError++;
            Starterror_time = DateTime.Now.Ticks;
            starttime = DateTime.Now;
            IsErrorDlgShow = true;
            ImgList.Images.Add("SelectRecipe", Cowain_AutoMotion.Properties.Resources.SetOk);
            ImgList.Images.Add("DefaultRecipe", Cowain_AutoMotion.Properties.Resources.SetOk_Disable);

            if (!MachineDataDefine.machineState.b_Usehummer)
            {
                pMachine.m_Buzzer.SetIO(true);
            }

            Fun_DisplayList();
            Task.Run(() =>
            {
                //SaveErrorLog();
            });

            Task.Run(() =>
            {
                //UpLoadHIVEErrorData();
            });
        }

        private void frm_ErrorDlg_Load(object sender, EventArgs e)
        {  //EVT三色灯新增
            labCode.Text = m_Error.m_ErrorCode.ToString("0000");
            labCategory.Text = m_Error.m_ErrorType.ToString();
            toolTip1.SetToolTip(labCode, m_Error.m_strCDescript);
            labDetail.Text = m_Error.m_strCDescript;
            toolTip1.SetToolTip(labDetail, m_Error.m_strCDescript);
            //labUser.Text = MachineDataDefine.m_LoginUserName.Trim();
            //状态开始时间
            // DateTime stime = frm_Main.formData.ChartTime1.StatusTime;
            labSTime.Text = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss");

            //label_station.Text = m_Error.
            int iErrorStationNo = m_Error.GetErrorStation();
            string strStCName = m_Error.GetErrorStationCName();

            label_station.Text = "站号:" + iErrorStationNo.ToString() + " , " + strStCName;
            label_異常說明.Text = m_Error.m_strCDescript;
            Btn_help.Visible = false;
            if (m_Error.m_strCDescript.Contains("胶") || m_Error.m_strCDescript.Contains("喷嘴"))
                Btn_help.Visible = true;
            //pMachine.m_SgTower.SetBuzzerOn();

        }
        public void Fun_DisplayList()
        {
            comboBox_Sloution.Items.Clear();
            listView_Sloution.Items.Clear();
            listView_Sloution.LargeImageList = ImgList;
            listView_Sloution.SmallImageList = ImgList;
            int SloutionCount = m_Error.SloutionList.Count;

            if (SloutionCount != 0)
            {
                for (int i = 0; i < SloutionCount; i++)
                {
                    string strSloution = m_Error.SloutionList[i].Sloution;
                    comboBox_Sloution.Items.Add(strSloution);
                    if (m_iSlectet == i)
                        listView_Sloution.Items.Add(strSloution, "SelectRecipe");
                    else
                        listView_Sloution.Items.Add(strSloution, "DefaultRecipe");
                }

                string strStCName = m_Error.GetErrorStationCName();
                if (strStCName == "调整位膨胀顶升气缸")
                {
                    if (DrvValve.pSelectValve11 != null)
                    {
                        DrvValve.pSelectValve11.Stop();
                        DrvValve.pSelectValve11 = null;
                    }

                    Cowain_AutoMotion.Alignment.膨胀顶升气缸报警 = true;

                    MachineDataDefine.pMachine.workProcess_AlignmentMode.Action2();
                    Isallowclosing = true;
                    this.Close();
                }


                if (m_iSlectet == SloutionCount)
                    listView_Sloution.Items.Add("停机/Stop", "SelectRecipe");
                else
                    listView_Sloution.Items.Add("停机/Stop", "DefaultRecipe");
                //--------------------------------------
                comboBox_Sloution.Items.Add("停机/Stop");
            }
            else
            {
                m_iSlectet = 0;
                comboBox_Sloution.Items.Add("停机/Stop");
                listView_Sloution.Items.Add("停机/Stop", "SelectRecipe");
            }
            comboBox_Sloution.SelectedIndex = m_iSlectet;
        }
        private void comboBox_Sloution_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (m_iSlectet != comboBox_Sloution.SelectedIndex)
            {
                m_iSlectet = comboBox_Sloution.SelectedIndex;
                Fun_DisplayList();
            }
        }
        private void listView_Sloution_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                if (m_iSlectet != listView_Sloution.FocusedItem.Index)
                {
                    m_iSlectet = listView_Sloution.FocusedItem.Index;
                    Fun_DisplayList();
                }
            }
            catch (Exception)
            {
            }
        }
        Dictionary<string, string> mesParam = new Dictionary<string, string>();
        //初始化MES流程
        private IMESFlow mesFlow;
        private void Btn_Ok_Click(object sender, EventArgs e)
        {
            if ((int)pMachine.m_LoginUser <= 1)
            {
                #region
                //

                //dia_Login_New m_LoginDlg = new dia_Login_New(ref pMachine);
                //if (m_LoginDlg.ShowDialog() == DialogResult.OK)
                dia_Login_Remote m_LoginDlg = new dia_Login_Remote(ref pMachine);
                if (m_LoginDlg.ShowDialog() == DialogResult.OK)
                {
                    if (pMachine.m_LoginUser == Sys_Define.enPasswordType.UnLogin || MachineDataDefine.Login_Name.Trim().Equals(""))
                    {
                        MsgBoxHelper.DxMsgShowErr("登录失败！");
                        LogAuto.Notify("登录失败" + ":" + DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss.fff") + $" User:{MachineDataDefine.Login_Name} Function:{MachineDataDefine.Login_Function} UID:{MachineDataDefine.Login_CardID} Authorize:{MachineDataDefine.Authorize_Name} Function:{MachineDataDefine.Authorize_Function} UID:{MachineDataDefine.Authorize_CardID} ", (int)MachineStation.主监控, LogLevel.Info);
                        string ss = $" User:{MachineDataDefine.Login_Name} Function:{MachineDataDefine.Login_Function} UID:{MachineDataDefine.Login_CardID} Authorize:{MachineDataDefine.Authorize_Name} Function:{MachineDataDefine.Authorize_Function} UID:{MachineDataDefine.Authorize_CardID} ";
                        MachineDataDefine.msg = ss;
                        return;
                    }
                    else if ((int)pMachine.m_LoginUser <= 1)
                    {
                        MsgBoxHelper.DxMsgShowErr("权限不够，请登录Level2或Level3用户！");
                        LogAuto.Notify("权限不够，请登录Level2或Level3用户" + ":" + DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss.fff") + $" User:{MachineDataDefine.Login_Name} Function:{MachineDataDefine.Login_Function} UID:{MachineDataDefine.Login_CardID} Authorize:{MachineDataDefine.Authorize_Name} Function:{MachineDataDefine.Authorize_Function} UID:{MachineDataDefine.Authorize_CardID} ", (int)MachineStation.主监控, LogLevel.Info);
                        string ss = $" User:{MachineDataDefine.Login_Name} Function:{MachineDataDefine.Login_Function} UID:{MachineDataDefine.Login_CardID} Authorize:{MachineDataDefine.Authorize_Name} Function:{MachineDataDefine.Authorize_Function} UID:{MachineDataDefine.Authorize_CardID} ";
                        MachineDataDefine.msg = ss;
                        return;
                    }
                    else
                    {
                        //labUser.Text = MachineDataDefine.Login_Name.Trim();
                        pMachine.NeedRef = true;
                        LogAuto.Notify("登录成功" + ":" + DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss.fff") + $" User:{MachineDataDefine.Login_Name} Function:{MachineDataDefine.Login_Function} UID:{MachineDataDefine.Login_CardID} Authorize:{MachineDataDefine.Authorize_Name} Function:{MachineDataDefine.Authorize_Function} UID:{MachineDataDefine.Authorize_CardID} ", (int)MachineStation.主监控, LogLevel.Info);
                        MachineDataDefine.msg = $" User:{MachineDataDefine.Login_Name} Function:{MachineDataDefine.Login_Function} UID:{MachineDataDefine.Login_CardID} Authorize:{MachineDataDefine.Authorize_Name} Function:{MachineDataDefine.Authorize_Function} UID:{MachineDataDefine.Authorize_CardID} ";
                    }
                }
                else
                {
                    return;
                }

                #endregion

                //------------
                //HIVE.HIVEInstance.HiveSendMACHINESTATE(5, frm_Main.formError.ErrorUnit1.ErrorCode, frm_Main.formError.ErrorUnit1.ErrorMessage, frm_Main.formError.ErrorUnit1.ErrorType, false, MachineDataDefine.m_CardID);

            }
            else if ((int)pMachine.m_LoginUser > 1)
            {

                #region
                //
                //if (!MachineDataDefine.machineState.b_UseMesLogin)
                //{
                //    dia_Login_New m_LoginDlg = new dia_Login_New(ref pMachine);
                //    if (m_LoginDlg.ShowDialog() == DialogResult.OK)
                //    {
                //        if (pMachine.m_LoginUser == Sys_Define.enPasswordType.UnLogin || MachineDataDefine.Login_Name.Trim().Equals(""))
                //        {
                //            MsgBoxHelper.DxMsgShowErr("登录失败！");
                //            LogAuto.Notify("登录失败" + ":" + DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss.fff") + $" User:{MachineDataDefine.Login_Name} Function:{MachineDataDefine.Login_Function} UID:{MachineDataDefine.Login_CardID} Authorize:{MachineDataDefine.Authorize_Name} Function:{MachineDataDefine.Authorize_Function} UID:{MachineDataDefine.Authorize_CardID} ", (int)MachineStation.主监控, LogLevel.Info);
                //            return;
                //        }
                //        else if ((int)pMachine.m_LoginUser <= 1)
                //        {
                //            MsgBoxHelper.DxMsgShowErr("权限不够，请登录Level2或Level3用户！");
                //            LogAuto.Notify("权限不够，请登录Level2或Level3用户" + ":" + DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss.fff") + $" User:{MachineDataDefine.Login_Name} Function:{MachineDataDefine.Login_Function} UID:{MachineDataDefine.Login_CardID} Authorize:{MachineDataDefine.Authorize_Name} Function:{MachineDataDefine.Authorize_Function} UID:{MachineDataDefine.Authorize_CardID} ", (int)MachineStation.主监控, LogLevel.Info);
                //            return;
                //        }
                //        else
                //        {
                //            labUser.Text = MachineDataDefine.Login_Name.Trim();
                //            pMachine.NeedRef = true;
                //            MachineDataDefine.msg = $" User:{MachineDataDefine.Login_Name} Function:{MachineDataDefine.Login_Function} UID:{MachineDataDefine.Login_CardID} Authorize:{MachineDataDefine.Authorize_Name} Function:{MachineDataDefine.Authorize_Function} UID:{MachineDataDefine.Authorize_CardID} ";
                //            LogAuto.Notify("登录成功" + ":" + DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss.fff") + $" User:{MachineDataDefine.Login_Name} Function:{MachineDataDefine.Login_Function} UID:{MachineDataDefine.Login_CardID} Authorize:{MachineDataDefine.Authorize_Name} Function:{MachineDataDefine.Authorize_Function} UID:{MachineDataDefine.Authorize_CardID} ", (int)MachineStation.主监控, LogLevel.Info);
                //        }
                //    }
                //    else
                //    {
                //        return;
                //    }
                //}
                #endregion
                #region 
                //else
                //{
                //    dia_Login_Remote m_LoginDlg = new dia_Login_Remote(ref pMachine);
                //    if (m_LoginDlg.ShowDialog() == DialogResult.OK)
                //    {
                //        if (pMachine.m_LoginUser == Sys_Define.enPasswordType.UnLogin || MachineDataDefine.Login_Name.Trim().Equals(""))
                //        {
                //            MsgBoxHelper.DxMsgShowErr("登录失败！");
                //            LogAuto.Notify("登录失败" + ":" + DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss.fff") + $" User:{MachineDataDefine.Login_Name} Function:{MachineDataDefine.Login_Function} UID:{MachineDataDefine.Login_CardID} Authorize:{MachineDataDefine.Authorize_Name} Function:{MachineDataDefine.Authorize_Function} UID:{MachineDataDefine.Authorize_CardID} ", (int)MachineStation.主监控, LogLevel.Info);
                //            return;
                //        }
                //        else if ((int)pMachine.m_LoginUser <= 1)
                //        {
                //            MsgBoxHelper.DxMsgShowErr("权限不够，请登录Level2或Level3用户！");
                //            LogAuto.Notify("权限不够，请登录Level2或Level3用户" + ":" + DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss.fff") + $" User:{MachineDataDefine.Login_Name} Function:{MachineDataDefine.Login_Function} UID:{MachineDataDefine.Login_CardID} Authorize:{MachineDataDefine.Authorize_Name} Function:{MachineDataDefine.Authorize_Function} UID:{MachineDataDefine.Authorize_CardID} ", (int)MachineStation.主监控, LogLevel.Info);
                //            return;
                //        }
                //        else
                //        {
                //            labUser.Text = MachineDataDefine.Login_Name.Trim();
                //            pMachine.NeedRef = true;
                //            MachineDataDefine.msg = $" User:{MachineDataDefine.Login_Name} Function:{MachineDataDefine.Login_Function} UID:{MachineDataDefine.Login_CardID} Authorize:{MachineDataDefine.Authorize_Name} Function:{MachineDataDefine.Authorize_Function} UID:{MachineDataDefine.Authorize_CardID} ";
                //            LogAuto.Notify("登录成功" + ":" + DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss.fff") + $" User:{MachineDataDefine.Login_Name} Function:{MachineDataDefine.Login_Function} UID:{MachineDataDefine.Login_CardID} Authorize:{MachineDataDefine.Authorize_Name} Function:{MachineDataDefine.Authorize_Function} UID:{MachineDataDefine.Authorize_CardID} ", (int)MachineStation.主监控, LogLevel.Info);
                //        }
                //    }
                //    else
                //    {
                //        return;
                //    }
                //}
                #endregion
                //------------
                //HIVE.HIVEInstance.HiveSendMACHINESTATE(5, frm_Main.formError.ErrorUnit1.ErrorCode, frm_Main.formError.ErrorUnit1.ErrorMessage, frm_Main.formError.ErrorUnit1.ErrorType, false, MachineDataDefine.m_CardID);
                //if (HIVEErrorDataCompelet)
                //{
                //    HIVEErrorDataCompelet = false;
                //    HIVEControl.GetInstance().HIVESendMachineState(5, frm_Main.formError.ErrorUnit1.ErrorCode, frm_Main.formError.ErrorUnit1.ErrorMessage, frm_Main.formError.ErrorUnit1.ErrorType, MachineDataDefine.m_CardID);
                //}
            }
            int iNextStep;
            if (m_iSlectet != m_Error.SloutionList.Count)
            {
                pMachine.m_Buzzer.SetIO(false);
                iNextStep = m_Error.SloutionList[m_iSlectet].SloutionStep;
                m_Error.SetNextSetp(iNextStep);
                LogAuto.SaveErrorInfo("常规报警内容是：" + label_異常說明.Text + "-------报警后选项：" + comboBox_Sloution.Text + "-------处理人工号：" + MachineDataDefine.m_CardID);
                pMachine.m_SgTower.Stop();
                if (comboBox_Sloution.Text == "停机/Stop")
                {
                    pMachine.StopAuto();
                    pMachine.m_Buzzer.SetIO(false);
                    pMachine.m_LightTowerG.SetIO(false);
                    pMachine.m_LightTowerR.SetIO(true);
                    pMachine.m_LightTowerY.SetIO(false);
                    pMachine.StopAuto();
                    //frm_Main.formData.ChartTime1.StartWait();
                }
                else if (comboBox_Sloution.Text == "暂停(不需要清料)/Pause")
                {
                    pMachine.m_Buzzer.SetIO(false);
                    pMachine.m_LightTowerG.SetIO(false);
                    pMachine.m_LightTowerR.SetIO(false);
                    pMachine.m_LightTowerY.SetIO(true);

                    MachineDataDefine.pMachine.m_LightStart.SetIO(false);
                    MachineDataDefine.pMachine.m_LightStop.SetIO(true);
                    MachineDataDefine.pMachine.m_LightReset.SetIO(false);

                    IOConvert.getOutputIO(EnumParam_OutputIO.一号机入料流道步进运行).SetIO(false);
                    //IOConvert.getOutputIO(EnumParam_OutputIO.一号机中间流道步进运行).SetIO(false);
                    //IOConvert.getOutputIO(EnumParam_OutputIO.一号机出料流道步进运行).SetIO(false);
                    LogAuto.Notify("设备暂停", (int)MachineStation.主监控, LogLevel.Hint);

                    if (MachineDataDefine.settingData.Site == "ITKS")
                    {
                        MachineDataDefine.pause = false;
                    }
                    pMachine.PauseAuto();
                    if (DrvValve.pSelectValve11 != null)
                    {
                        DrvValve.pSelectValve11.Stop();
                        DrvValve.pSelectValve11 = null;
                    }
                }
                else
                {
                    //pMachine.m_SgTower.TowerLight(clsMSignalTower.enTowerMode.enAutoRuning);
                    //frm_Main.formData.ChartTime1.StartRun();
                }
                IsErrorDlgShow = false;
                pMachine.ReMoveEmgStatus();
                Isallowclosing = true;
                this.Close();
            }
        }
    }
}
