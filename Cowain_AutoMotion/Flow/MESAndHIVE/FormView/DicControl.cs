using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Cowain_AutoDispenser.MESAndHIVE
{
    public partial class DicControl : UserControl
    {
        public DicControl(int id)
        {
            InitializeComponent();
            this.id = id;
        }

        public int id;

        public string Key()
        {
            return textBox2.Text.Trim();
        }

        public string Value()
        {
            return textBox1.Text.Trim();
        }

        /// <summary>
        /// 删除按钮
        /// </summary>
        private void button1_Click(object sender, EventArgs e)
        {
            //调用主控件委托,执行删除
            MOperation.GetInstance(false).BeginInvoke(MOperation.GetInstance(false).delegate_delKeyValue,id);
        }
    }
}
