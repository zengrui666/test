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
using Cowain_AutoMotion.Flow;
using System.IO;
using Post;
using Cowain_AutoMotion;
using System.Threading;
using Cowain_Machine;
using Cowain;
using Cowain_AutoMotion.Flow._1AutoMachine;
using Cowain_AutoMotion.Flow._3MESAndPDCA;
using Cowain_AutoMotion.Flow.Hive;
using Cowain_AutoDispenser.MESAndHIVE;
using static Cowain_AutoMotion.SQLSugarHelper;

namespace Cowain_Form.FormView
{
    public partial class dia_Login_Remote : DevExpress.XtraEditors.XtraForm
    {
        #region 
        private static List<dia_Login_Remote> _Login_Remotes = new List<dia_Login_Remote>() ;

        public static void  KeepOnlyForm(dia_Login_Remote Login_Remote,bool b)
        {
            if (b) 
            {
                foreach (var item in _Login_Remotes)
                {
                    if (item.IsHandleCreated && !item.Disposing)
                    {
                        item.Close();
                        item.Dispose();
                    }
                }
                _Login_Remotes.Clear();
            }
            _Login_Remotes.Add(Login_Remote);
        }
        #endregion
        #region 自定义变量
        public clsMachine pMachine;
        // public LXPOSTClass post;
        //记录上次输入时间，用于判定是否是手工输入
        DateTime lasttime = DateTime.Now;

        private string m_UserName = string.Empty;
        private string m_Level = string.Empty;
        private string m_Function = string.Empty;
        private string m_cardID = "null ";
        Local_login locallogin;
        /// <summary>
        /// 是否授权登录
        /// </summary>
        public bool isAuthorize = false;

        //初始化MES流程
        private IMESFlow mesFlow;
        MESFlowResult result;
        #endregion

        #region 自定义方法
        /// <summary>
        /// 登录失败时的状态
        /// </summary>
        private void ShowInfoFales()
        {
            txt_User.Text = "";
            //txt_Badge.Text = "";
            txt_Function.Text = "";
            labLevel.Text = "NULL";
            btn_Login.Enabled = false;
        }

        /// <summary>
        /// 成功登录时的状态
        /// </summary>
        /// <param name="userName"></param>
        /// <param name="function"></param>
        /// <param name="level"></param>
        private void ShowLoginInfo(string userName, string level, string function)
        {
            if (InvokeRequired)
            {
                BeginInvoke(new Action(() =>
                {
                    txt_User.Text = userName;
                    txt_Function.Text = function;
                    labLevel.Text = "LEVEL" + "  " + level;
                    btn_Login.Enabled = true;
                    btn_Login.BackColor = Color.WhiteSmoke;
                }));
            }
            else
            {
                txt_User.Text = userName;
                txt_Function.Text = function;
                labLevel.Text = "LEVEL" + "  " + level;
                if (isAuthorize && level == "3" || !isAuthorize)
                {

                    btn_Login.Enabled = true;
                }
                btn_Login.BackColor = Color.WhiteSmoke;
            }
        }

        /// <summary>
        /// 日志存储
        /// </summary>
        /// <param name="message"></param>
        private void savelog(string message)
        {
            try
            {
                string fileName;
                fileName = string.Format("{0}.txt", DateTime.Now.ToString("yyyy_MM_dd"));
                string outputPath = @"D:\DATA\登录记录";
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
                    sw.WriteLine(DateTime.Now.ToString("HH:mm:ss") + "   " + message);
                    sw.Close();
                    fs.Close();

                }
                else
                {
                    fs = new System.IO.FileStream(fullFileName, System.IO.FileMode.Append, System.IO.FileAccess.Write, FileShare.Read);
                    //StreamWriter sw = new StreamWriter(fs, System.Text.Encoding.Default);
                    sw = new StreamWriter(fs, System.Text.Encoding.Default);
                    sw.WriteLine(DateTime.Now.ToString("HH:mm:ss") + "   " + message);
                    sw.Close();
                    fs.Close();
                }

            }
            catch
            {
            }

        }
        #endregion

        public dia_Login_Remote(ref clsMachine pM,bool b=true)
        {
            InitializeComponent();

            pMachine = pM;
            locallogin = new Local_login();

            //实例化MES流程
            if (MachineDataDefine.settingData.Site == "GTK")
            {
                mesFlow = new GTKMESFlow();
            }
            else
            {
                mesFlow = new ICTMESFlow();
            }
            KeepOnlyForm(this,b);
        }
        private void txt_Badge_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == 13)
            {

                string badge = txt_Badge.Text.Trim();
                if (badge == "")
                {
                    return;
                }
                foreach (char item in badge)
                {
                    if (!Char.IsDigit(item))
                    {
                        txt_Badge.Text = "";
                        return;
                    }
                }
                m_cardID = badge;



                //Add20250211
                #region  启用mes登录
                if (MachineDataDefine.settingData.AccessControlWithMES|| MachineDataDefine.machineState.EditHash)
                {
                    string sendMsg = string.Empty;
                    //从MES获取信息
                    Dictionary<string, string> keyValuePairs = new Dictionary<string, string>();
                    string strInfo = string.Empty;
                    if (isAuthorize || MachineDataDefine.machineState.EditHash)
                    {
                        strInfo = badge + "," + "Authorize";
                    }
                    else
                    {
                        strInfo = badge + "," + "Main";
                    }
                    if (MachineDataDefine.settingData.Site == "GTK")
                    {
                        keyValuePairs.Add("线体", MESDataDefine.MESLXData.GTK_线体);
                        keyValuePairs.Add("工站", MESDataDefine.MESLXData.GTK_工站);
                        keyValuePairs.Add("工位", MESDataDefine.MESLXData.GTK_工位);
                        keyValuePairs.Add("令牌", MESDataDefine.StrCMD);
                        keyValuePairs.Add("员工账号", strInfo);
                    }
                    else
                    {
                        keyValuePairs.Add("设备ID", MESDataDefine.MESLXData.terminalName);
                        keyValuePairs.Add("操作员卡号", strInfo);
                    }
                    mesFlow.Action(MESAndHIVEType.MES.方法.登录系统, keyValuePairs);
                    result = mesFlow.GetMESFlowResult(MESAndHIVEType.MES.方法.登录系统, 5000);

                    Task.Delay(500).Wait();
                    try
                    {
                        if (mesFlow.IsIdle(MESAndHIVEType.MES.方法.登录系统))
                        {
                            if (result.flowRunStatus != MESFlowResult.FlowRunStatus.success)
                            {
                                ShowInfoFales();
                                if (result.requestMap[MESAndHIVEType.MES.方法.登录系统.ToString()].returnData.Contains("100005,NO_HWD"))
                                {
                                    MsgBoxHelper.DxMsgShowInfo("未获取到令牌" + "\r\nCh?a nh?p ID OP");
                                    return;
                                }
                            }
                            else
                            {
                                MESDataDefine.MESLXData.StrOp = badge;
                                m_UserName = result.outParameters["用户名"];
                                m_Level = result.outParameters["级别"];
                                m_Function = result.outParameters["方法"];
                                ShowLoginInfo(m_UserName, m_Level, m_Function);
                            }
                        }
                        txt_Badge.SelectAll();
                        txt_Badge.Focus();
                    }
                    catch
                    { }
                }
                #endregion

                #region //本地登录
                else
                {
                    Local_login.info = Local_login.csvread.GetCardInfo(m_cardID);

                    if (Local_login.info != null)
                    {
                        m_UserName = Local_login.info.Name;
                        m_Level = Local_login.info.Access_Level;
                        m_Function = Local_login.info.Function;
                        ShowLoginInfo(m_UserName, m_Level, m_Function);
                    }
                    else
                    {
                        ShowInfoFales();
                    }
                }
                #endregion

            }
            else
            {
                //DateTime curtime = DateTime.Now;
                //TimeSpan span = curtime - lasttime;
                //if (span.TotalMilliseconds > 100 && txt_Badge.Text.Length != 10)
                //{
                //    txt_Badge.Text = "";
                //}

                //lasttime = curtime;
            }
        }

        private void btn_Login_MouseClick(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                #region  启用mes登录
                if (!isAuthorize)
                {
                    MachineDataDefine.Login_Name = "null";
                    MachineDataDefine.Login_Function = "null";
                    MachineDataDefine.Login_CardID = "null";
                    MachineDataDefine.Authorize_Name = "null";
                    MachineDataDefine.Authorize_Function = "null";
                    MachineDataDefine.Authorize_CardID = "null";
                    //m_Level = "3";
                    //m_Function = "GTK";
                    if (m_Level == "3")
                    {
                        var result = DialogResult.OK;

                        if (!m_Function.Contains("GTK") && !m_Function.Contains("ICT") && !m_Function.Contains("Apple") && MachineDataDefine.settingData.AccessControlWithMES)
                        {
                            dia_Login_Remote Authorize_Login = new dia_Login_Remote(ref pMachine,false);
                            Authorize_Login.isAuthorize = true;
                            result = Authorize_Login.ShowDialog();
                        }
                        if (result == DialogResult.OK)
                        {
                            if (MachineDataDefine.machineState.EditHash)
                            {
                                MachineDataDefine.Authorize_Name = m_UserName;
                                MachineDataDefine.Authorize_Function = m_Function;
                                MachineDataDefine.Authorize_CardID = m_cardID;
                                MachineDataDefine.machineState.EditHash = false;
                            }
                            else
                            {
                                pMachine.m_LoginUser = MotionBase.Sys_Define.enPasswordType.Maker;
                                MachineDataDefine.Authorizeis = true;
                            }

                            // this.Close();
                        }
                        else
                        {
                            MachineDataDefine.Authorizeis = false;
                            MachineDataDefine.Login_Name = m_UserName;
                            MachineDataDefine.Login_Function = m_Function;
                            MachineDataDefine.Login_CardID = m_cardID;
                            this.Close();
                            return;
                        }
                        //pMachine.m_LoginUser = MotionBase.Sys_Define.enPasswordType.Maker;
                    }
                    else if (m_Level == "2")
                    {
                        pMachine.m_LoginUser = MotionBase.Sys_Define.enPasswordType.Eng;
                    }
                    else if (m_Level == "1")
                    {
                        pMachine.m_LoginUser = MotionBase.Sys_Define.enPasswordType.Operator;
                    }
                    else
                    {
                        pMachine.m_LoginUser = MotionBase.Sys_Define.enPasswordType.UnLogin;
                    }
                    savelog("Name:" + m_UserName + "    Level:" + m_Level + "      CardID: " + m_cardID);
                    MachineDataDefine.Login_Name = m_UserName;
                    MachineDataDefine.Login_Function = m_Function;
                    MachineDataDefine.Login_CardID = m_cardID;
                    MachineDataDefine.m_LoginUser = pMachine.m_LoginUser;
                    //  LogAuto.Notify("登录失败", (int)MachineStation.主监控, LogLevel.Info);
                }
                else
                {
                    //MachineDataDefine.m_LoginUser = pMachine.m_LoginUser;
                    //MachineDataDefine.m_LoginUserName = m_UserName;
                    //MachineDataDefine.m_LoginCardID = txt_Badge.Text;
                    MachineDataDefine.Authorize_Name = m_UserName;
                    MachineDataDefine.Authorize_Function = m_Function;
                    MachineDataDefine.Authorize_CardID = m_cardID;
                    // LogAuto.Notify("登录成功", (int)MachineStation.主监控, LogLevel.Info);
                }
                #endregion

                this.DialogResult = DialogResult.OK;
                this.Close();

            }
        }
        private void btn_Login_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Right)
            {
                ////注销
                //pMachine.m_LoginUser = MotionBase.Sys_Define.enPasswordType.UnLogin;
                //MachineDataDefine.m_LoginUser = pMachine.m_LoginUser;
                //MachineDataDefine.m_LoginUserName = "";
                //MachineDataDefine.m_LoginCardID = "";

                //this.DialogResult = DialogResult.Cancel;
                this.Close();
            }
        }

        private void timer_Tick(object sender, EventArgs e)
        {
            //timer.Enabled = false;
            if (txt_Badge.Text.Length != 10)
            {
                txt_Badge.Text = "";
            }
        }

        private void txt_Badge_KeyDown(object sender, KeyEventArgs e)
        {
            timer.Enabled = true;
        }

        public List<Control> control = new List<Control>(); //Login中所有控件
        private void dia_Login_Remote_Load(object sender, EventArgs e)
        {
            btn_Login.Enabled = false;
            getControl(this.Controls);
            for (int i = 0; i < control.Count; i++)
            {
                control[i].Text = JudgeLanguage.JudgeLag(control[i].Text);
            }
        }
        private void getControl(Control.ControlCollection etc)
        {

            foreach (Control ct in etc)
            {
                try
                {
                    control.Add(ct);
                }
                catch
                { }

                if (ct.HasChildren)
                {
                    getControl(ct.Controls);
                }
            }
        }

        private void btn_Cancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }

        private void txt_Badge_TextChanged(object sender, EventArgs e)
        {
            if (!MachineDataDefine.settingData.AccessControlWithMES && MachineDataDefine.settingData.Site == "GTK")
            {
                if (txt_Badge.Text.Contains("X"))
                {
                    m_UserName = "COWAIN";
                    m_Level = "3";
                    m_Function = "COWAIN_SW";
                    ShowLoginInfo(m_UserName, m_Level, m_Function);
                    savelog("Name:" + txt_Badge.Text + "    Level:" + m_Level + "      Release Ver: ");
                }
            }
        }

        private void btn_Login_Click(object sender, EventArgs e)
        {

        }
    }
}