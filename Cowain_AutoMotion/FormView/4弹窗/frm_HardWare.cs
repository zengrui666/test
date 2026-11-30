using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using Cowain_Machine.Flow;
using Cowain_AutoMotion;
using Cowain_Machine;

namespace Cowain_AutoDispenser.FormView._4弹窗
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
