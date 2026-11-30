using Cowain;
using Cowain_AutoDispenser;
using Cowain_AutoMotion;
using Cowain_AutoMotion.Flow;
using Cowain_Machine;
using Cowain_Machine.Flow;
using DevExpress.Utils.About;
using DevExpress.XtraEditors;
using MotionBase;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace Cowain_Form.FormView
{
    public partial class frm_HealthWarm : DevExpress.XtraEditors.XtraForm
    {
        public frm_HealthWarm()
        {
            InitializeComponent();
        }

        public frm_HealthWarm(ref clsMachine pm, string ngmsg)
        {
            InitializeComponent();
            pMachine = pm;
            ng_msg = ngmsg;
        }

        #region 自定义变量
        clsMachine pMachine;
        /// <summary>
        /// 龙门类型
        /// </summary>
        private int m_Gantry = -1;
        /// <summary>
        /// 健康度剩余时间
        /// </summary>
        private decimal m_Hour = -1;
        /// <summary>
        /// ng下料信息
        /// </summary>
        private string ng_msg = "";
        #endregion
        /// <summary>
        /// 显示信息队列
        /// </summary>
        private ConcurrentQueue<string> queueMessages = new ConcurrentQueue<string>();

        public List<Control> control = new List<Control>(); //Login中所有控件

        private void frm_HealthWarm_Load(object sender, EventArgs e)
        {
            labSTime.Text = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss");
            labDetail.Text = string.Format(DateTime.Now.ToString("HH:mm:ss" + ":") + "{0}\r\n", ng_msg);
            getControl(this.Controls);
            for (int i = 0; i < control.Count; i++)
            {
                control[i].Text = JudgeLanguage.JudgeLag(control[i].Text);
            }
            timer1.Enabled=true;
            Reflesh_Message.Interval = 5;
            Reflesh_Message.Start();
        }
        /// <summary>
        /// 添加新的显示信息
        /// </summary>
        /// <param name="ng_Info"></param>
        public void AddNewMessage(string ng_Info)
        {
            if (queueMessages.Count > 20)
            {
                queueMessages = new ConcurrentQueue<string>();
            }
            queueMessages.Enqueue(ng_Info);
        }
        private void Reflesh_Message_Tick(object sender, EventArgs e)
        {
            string Info = string.Empty;
            if (queueMessages.Count > 0 && queueMessages.TryDequeue(out Info))
            {
                labDetail.Text = string.Format(DateTime.Now.ToString("HH:mm:ss" + ":") + "{0}\r\n", Info) + labDetail.Text;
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
                catch{ }
                if (ct.HasChildren)
                {
                    getControl(ct.Controls);
                }
            }
        }
        private void btn_静音_Click(object sender, EventArgs e)
        {
            if (!MachineDataDefine.machineState.b_Usehummer)
            {
                clsMSignalTower.NoUse_m_bBuzzer = true;
                pMachine.m_SgTower.SetBuzzerOff();
            }
            timer1.Interval = 3000;
        }
        private void btn_OK_Click(object sender, EventArgs e)
        {
            #region 权限检查
            if ((int)pMachine.m_LoginUser <= 1)
            {

                dia_Login_Remote m_LoginDlg = new dia_Login_Remote(ref pMachine);
                if (m_LoginDlg.ShowDialog() != DialogResult.OK)
                {
                    return;
                }
                //if (pMachine.m_LoginUser == Sys_Define.enPasswordType.UnLogin || MachineDataDefine.m_LoginUserName.Trim().Equals(""))
                //{
                //    MsgBoxHelper.DxMsgShowErr("登录失败！");
                //    return;
                //}
                if ((int)pMachine.m_LoginUser <= 1)
                {
                    MsgBoxHelper.DxMsgShowErr("权限不够，请登录Level2或Level3用户！");
                    return;
                }
                pMachine.NeedRef = true;
            }
            #endregion

            if (!MachineDataDefine.machineState.b_Usehummer)
            {
                clsMSignalTower.NoUse_m_bBuzzer = true;
                pMachine.m_SgTower.SetBuzzerOff();
            }
            if (MachineDataDefine.RobotDownError == true)
            {
                MachineDataDefine.RobotDownForm = false;
            }
            this.Close();
        }

        private void frm_HealthWarm_FormClosed(object sender, FormClosedEventArgs e)
        {
            pMachine.m_SgTower.SetBuzzerOff();
            //LogAuto.SaveHealthWarm("结束——>" + ng_msg);
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            this.TopMost = true;
            this.Activate();
            this.TopMost = false;
        }
    }
}