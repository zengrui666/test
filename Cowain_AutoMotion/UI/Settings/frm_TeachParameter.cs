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
using MotionBase;
using ToolTotal;
using System.IO;

namespace Cowain_AutoMotion.UI
{
    public partial class frm_TeachParameter : Form
    {
        clsMachine pMachine;
        public frm_TeachParameter(ref clsMachine refMachine)
        {
            pMachine = refMachine;
        }

        private void listView_Group_Click(object sender, EventArgs e)
        {

        }

        private void listView_Points_Click(object sender, EventArgs e)
        {

        }
    }
}