using Cowain_AutoMotion.Flow.Common;
using Cowain_AutoMotion.Flow.MySqlData;
using Cowain_Machine;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static Cowain_AutoMotion.SQLSugarHelper;

namespace Cowain_AutoMotion.FormView._4弹窗
{
    public partial class HoldCaCheWarm : Form
    {
        public HoldCaCheWarm()
        {
            InitializeComponent();
        }
        public HoldCaCheWarm(List<string> listSN)
        {
            InitializeComponent();
            for (int i = 0; i < listSN.Count; i++)
            {
                CheckBox checkbox = new CheckBox();
                Point point = new Point(5,i*30);
                checkbox.Location = point;
                checkbox.Text = listSN[i];
                panel1.Controls.Add(checkbox);
            }
        }

        private void btn_OK_Click(object sender, EventArgs e)
        {
            List<string> li = new List<string>();
            foreach (var item in panel1.Controls)
            {
                CheckBox checkbox = (CheckBox)item;
                if (checkbox.Checked)
                {
                    li.Add(checkbox.Text);
                }
            }
            foreach (string item in li)
            {
                MySqlSQLSugar.mDb.Deleteable<HolderCaChe>(new HolderCaChe() { SN = item }).ExecuteCommandHasChange();
            }
            this.Close();
        }

        private void HoldCaCheWarm_FormClosing(object sender, FormClosingEventArgs e)
        {
            MachineDataDefine.machineState.isRush = true;
        }
    }
}
