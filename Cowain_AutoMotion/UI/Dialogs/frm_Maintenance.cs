using Cowain_AutoMotion.UI;
using Cowain_AutoMotion.Machine;
using Cowain_AutoMotion.Mes;
using Cowain_AutoMotion.Infrastructure;
using Cowain_AutoMotion.Shared;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Cowain_AutoMotion.UI
{
    public partial class frm_Maintenance : Form
    {
        public frm_Maintenance(ref clsMachine pM)
        {
            InitializeComponent();
            pMachine = pM;
        }

        #region 自定义变量
        public clsMachine pMachine;
        /// <summary>
        /// 判断是否是OnlineProcessing状态
        /// </summary>
        public static bool isOnlineProcessing = false;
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
            OnlineProcessing,
            Tuning_Debug_Material_Run
        }

        private enPlanMode m_CurMode = enPlanMode.original;
        /// <summary>
        /// 计划停机模式
        /// </summary>
        public enPlanMode CurMode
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
        #endregion
        private void btnOK_Click(object sender, EventArgs e)
        {
            if (xtraTabPageType.Visible)
            {
                if (m_CurMode == enPlanMode.original)
                {
                    MsgBoxHelper.DxMsgShowErr("请选择计划停机类型！");
                    return;
                }
                if (radioButton11.Checked != true)
                {
                    switch (m_CurMode)
                    {
                        case enPlanMode.日常点检:
                        case enPlanMode.更换针头:
                        case enPlanMode.更换胶阀:
                        case enPlanMode.设备耗材更换:
                        case enPlanMode.镭射标定:
                        case enPlanMode.MaterialReplacement:
                        case enPlanMode.压力测试:
                        case enPlanMode.周点检:
                        case enPlanMode.胶水称重:                      
                        case enPlanMode.其它:
                            break;
                        case enPlanMode.更换AB胶水:
                        case enPlanMode.更换HM胶水:
                            break;
                        case enPlanMode.HashKey:
                            break;
                        case enPlanMode.OnlineProcessing:
                            break;
                        case enPlanMode.Tuning_Debug_Material_Run:
                            break;
                            
                    }

                }
                else
                {
                    MachineDataDefine.b_UseLAD = true;
                    this.DialogResult = DialogResult.OK;
                }
            }
            else
            {
                MsgBoxHelper.DxMsgShowInfo("请选择龙门类型！");
            }
        }

        private void radioButton_CheckedChanged(object sender, EventArgs e)
        {
            RadioButton rbtn = (RadioButton)sender;
            if (rbtn.Tag != null)
            {
                switch (rbtn.Tag.ToString())
                {
                    case "001":
                        m_CurMode = enPlanMode.日常点检;
                        break;
                    case "002":
                        m_CurMode = enPlanMode.更换AB胶水;
                        break;
                    case "003":
                        m_CurMode = enPlanMode.更换HM胶水;
                        break;
                    case "004":
                        m_CurMode = enPlanMode.更换针头;
                        break;
                    case "005":
                        m_CurMode = enPlanMode.更换胶阀;
                        break;
                    case "006":
                        m_CurMode = enPlanMode.设备耗材更换;
                        break;
                    case "007":
                        m_CurMode = enPlanMode.其它;
                        break;
                    case "008":
                        m_CurMode = enPlanMode.镭射标定;
                        break;
                    case "009":
                        m_CurMode = enPlanMode.周点检;
                        break;
                    case "010":
                        m_CurMode = enPlanMode.胶水称重;
                        break;
                    case "011":
                        m_CurMode = enPlanMode.LAD;
                        break;
                    case "015":
                        m_CurMode = enPlanMode.HashKey;
                        break;
                    case "100":
                        m_CurMode = enPlanMode.OnlineProcessing;
                        break;
                    case "017":
                        m_CurMode = enPlanMode.Tuning_Debug_Material_Run;
                        break;
                    default:
                        m_CurMode = enPlanMode.original;
                        break;
                }

            }
        }
        private void frm_Maintenance_Load(object sender, EventArgs e)
        {
            if(MachineDataDefine.pMachine.m_LoginUser== MotionBase.Sys_Define.enPasswordType.Maker)
            {
                radioButton15.Visible = true;
            }
        }

        private void radioButton11_Click(object sender, EventArgs e)
        {
            dia_LADForm lad = new Cowain_AutoMotion.UI.dia_LADForm();
            DialogResult dialogResult = lad.ShowDialog();
            if (dialogResult == DialogResult.OK)
            {
                m_CurMode = enPlanMode.LAD;
            }
            else
            {
                radioButton11.Checked = false;
            }
        }
    }
}