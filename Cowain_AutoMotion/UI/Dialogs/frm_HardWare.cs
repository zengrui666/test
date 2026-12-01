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
    public partial class frm_HardWare : Form
    {
        public frm_HardWare()
        {
            InitializeComponent();
        }

        private void frm_HardWare_Load(object sender, EventArgs e)
        {
            int remote = ConvertHelper.GetDef_Int(MachineDataDefine.HardwareCfg.Remote);
            radioRemoteOn.Checked = remote == 1;
            radioRemoteOff.Checked = remote != 1;
            radioAxisInovance.Checked = true;
        }

        private void BtnOK_Click(object sender, EventArgs e)
        {
            MachineDataDefine.HardwareCfg.Remote = radioRemoteOn.Checked ? 1 : 0;
            if (MachineDataDefine.HardwareCfg.Remote == 1)
            {
                MachineDataDefine.machineState.b_UseRemoteQualification = true;
            }
            else
            {
                MachineDataDefine.machineState.b_UseRemoteQualification = false;
            }
            MachineDataDefine.HardwareCfg.AxisTypeEnum = AxisType.汇川;
            MachineDataDefine.HardwareCfg.WriteParams(MachineDataDefine.HardwareCfg);
            this.DialogResult = DialogResult.OK;
        }

        private void BtnCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
        }
    }
}
