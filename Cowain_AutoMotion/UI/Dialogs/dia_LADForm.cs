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
using static Cowain_AutoMotion.UI.frm_ModeSelect;

namespace Cowain_AutoMotion.UI
{
    public partial class dia_LADForm : Form
    {
        public enWorkMode m_CurMode = enWorkMode.Idle;
        public dia_LADForm()
        {
            InitializeComponent();
        }

        private void simpleButton2_Click(object sender, EventArgs e)
        {
            int selectedIndex = GetSelectedIndex();
            if (selectedIndex == -1)
            {
                return;
            }

            m_CurMode = enWorkMode.Planned_Downtime;
            this.DialogResult = DialogResult.OK;
            MachineDataDefine.LADModel = selectedIndex + 1;
        }

        private void simpleButton1_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private int GetSelectedIndex()
        {
            if (radioButton1.Checked)
            {
                return 0;
            }
            if (radioButton2.Checked)
            {
                return 1;
            }
            if (radioButton3.Checked)
            {
                return 2;
            }
            return -1;
        }
    }
}
