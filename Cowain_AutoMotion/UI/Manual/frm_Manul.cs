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
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Cowain_AutoMotion.UI
{
    public partial class frm_Manul : Form
    {
        public frm_Manul(ref clsMachine pM)
        {
            InitializeComponent();
            pMachine = pM;
        }

        public clsMachine pMachine;
        enum enFormView
        {
            enDispenserView = 0,
            enMax,
        };
        private Form[] pFormView = new Form[(int)(enFormView.enMax)];
        int iSelectPage = 0;

        private void frm_Manul_Shown(object sender, EventArgs e)
        {
            tabControl1.SelectedIndex = 0;
            pFormView[(int)enFormView.enDispenserView].Show();
        }

        private void frm_Manul_VisibleChanged(object sender, EventArgs e)
        {
            if (this.Visible == false)
            {
                for (int i = 0; i < pFormView.Length; i++)
                {
                    if (pFormView[i] != null)
                    {
                        pFormView[i].Visible = false;
                        pFormView[i].Enabled = false;
                        //-------------------------------------------
                        MachineDataDefine.m_bUiTimerEnable = false;
                        //-------------------------------------------
                    }
                }
            }
            else
            {

                if (pFormView[(int)enFormView.enDispenserView] == null)
                    pFormView[(int)enFormView.enDispenserView] = new frm_ManulPoint(ref pMachine);
                for (int i = 0; i < pFormView.Length; i++)
                {

                    pFormView[i].TopLevel = false;
                    pFormView[i].Parent = tabControl1.TabPages[i];
                    tabControl1.TabPages[i].Show();
                    //---------------------
                    pFormView[i].ControlBox = false;
                    pFormView[i].Dock = System.Windows.Forms.DockStyle.Fill;
                    pFormView[i].Hide();
                    pFormView[i].Enabled = true;
                }
                //---------------------------
                tabControl1.SelectedIndex = 0;
                pFormView[(int)enFormView.enDispenserView].Show();
                MachineDataDefine.m_bUiTimerEnable = true;
            }
        }

        private void tabControl1_SelectedIndexChanged(object sender, EventArgs e)
        {
            int SelectTab = tabControl1.SelectedIndex;
            for (int i = 0; i < pFormView.Length-1; i++)
                pFormView[i].Hide();
            iSelectPage = SelectTab;
            pFormView[iSelectPage].Show();
        }
    }
}
