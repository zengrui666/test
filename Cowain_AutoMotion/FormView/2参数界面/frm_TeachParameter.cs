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
using Cowain_Machine.Flow;
using ToolTotal;
using Cowain_AutoMotion.Flow;
using System.IO;
using Cowain;
using Cowain_AutoMotion;

namespace Cowain_Form.FormView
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