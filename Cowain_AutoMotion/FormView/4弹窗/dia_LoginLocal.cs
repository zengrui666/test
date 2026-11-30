using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Cowain_AutoMotion.FormView._4弹窗
{
    public partial class dia_LoginLocal : Form
    {
        private string m_cardID = "null ";
        public dia_LoginLocal()
        {
            InitializeComponent();
        }

        private void txt_Badge_KeyPress(object sender, KeyPressEventArgs e)
        {
            //    if (e.KeyChar == 13)
            //    {

            //        string badge = txt_Badge.Text.Trim();
            //        if (badge == "")
            //        {
            //            return;
            //        }
            //        foreach (char item in badge)
            //        {
            //            if (!Char.IsDigit(item))
            //            {
            //                txt_Badge.Text = "";
            //                return;
            //            }
            //        }
            //        m_cardID = badge;
            //        string sendMsg = string.Empty;
            //        //从MES获取信息
            //        Dictionary<string, string> keyValuePairs = new Dictionary<string, string>();
            //        keyValuePairs.Add("工站", MESDataDefine.MESLXData.terminalName);

            //        if (isAuthorize)
            //        {
            //            keyValuePairs.Add("操作员卡号", badge + "," + "Authorize");
            //        }
            //        else
            //        {
            //            keyValuePairs.Add("操作员卡号", badge + "," + "Main");
            //        }
            //        POSTClass.AddCMD(0, CMDStep.用户登录, keyValuePairs);
            //        Task.Delay(500).Wait();
            //        // string loginResult = post.GetLoginInfo(badge,ref sendMsg);
            //        try
            //        {
            //            MesData mesData = POSTClass.getResult(0, CMDStep.用户登录);
            //            if (mesData.Result != "OK")
            //            {
            //                ShowInfoFales();
            //            }
            //            else
            //            {
            //                MESDataDefine.MESLXData.StrOp = badge;
            //                m_UserName = mesData.dataReturn["Name"];
            //                m_Level = mesData.dataReturn["Access_Level"];
            //                m_Function = mesData.dataReturn["Function"];
            //                ShowLoginInfo(m_UserName, m_Level, m_Function);
            //            }
            //            txt_Badge.SelectAll();
            //            txt_Badge.Focus();
            //        }
            //        catch
            //        { }
            //    }
            //    else
            //    {
            //        //DateTime curtime = DateTime.Now;
            //        //TimeSpan span = curtime - lasttime;
            //        //if (span.TotalMilliseconds > 100 && txt_Badge.Text.Length != 10)
            //        //{
            //        //    txt_Badge.Text = "";
            //        //}

            //        //lasttime = curtime;
            //    }
        }
    }
}
