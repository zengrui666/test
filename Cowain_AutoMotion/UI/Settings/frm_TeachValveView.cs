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
using System.Windows.Forms;
using MotionBase;
using System.IO;

namespace Cowain_AutoMotion.UI
{
    public partial class frm_TeachValveView : Form
    {
        public frm_TeachValveView(ref clsMachine refMachine)
        {
            pMachine = refMachine;
            InitializeComponent();
        }

        clsMachine pMachine=null;
        Base pSelectBase;
        DrvValve pSelectValve;
        DrvValve.tyValve_Parameter ValveParameter = new DrvValve.tyValve_Parameter();
        ImageList ImgList = new ImageList();
        Dictionary<string, DrvValve> showValveList;
        int iSelectCount = 0;

        private void frm_ValveView_Shown(object sender, EventArgs e)
        {
            ImgList.Images.Add("Valve", Cowain_AutoMotion.Properties.Resources.valve);
            ImgList.Images.Add("UseValve", Cowain_AutoMotion.Properties.Resources.UseValve);
            listView_Valve.Items.Clear();
            listView_Valve.LargeImageList = ImgList;
            listView_Valve.SmallImageList = ImgList;
            if (pMachine != null)
            {
                //comboBox_Pitch.SelectedIndex = 0;
                showValveList = Base.GetValveList();
                if (showValveList.Count > 0)
                {
                    pSelectBase = showValveList[showValveList.Keys.ToList()[0]].m_NowAddress;
                    Fun_DisplayValveList();
                    timer1.Enabled = true;
                }
            }

        }
        private void frm_ValveView_VisibleChanged(object sender, EventArgs e)
        {
            timer1.Enabled = this.Visible;
            //pMachine.m_IoVacPumpOn.SetIO(this.Visible);
        }
        public void Fun_DisplayValveList()
        {
            listView_Valve.Clear();
            int SelectTab = tabControl1.SelectedIndex;
            //**********顯示馬達List***************
            #region 顯示ValveList

            for (int i = 0; i < showValveList.Count; i++)
            {
                pSelectValve = (DrvValve)showValveList[showValveList.Keys.ToList()[i]].m_NowAddress;
                pSelectValve.GetParameter(ref ValveParameter);

                //--------------------------
                string StrText = ValveParameter.strID + "  " + ValveParameter.strCName;
                string s = StrText.ToString();
                StrText = JudgeLanguage.JudgeLag(ValveParameter.strID + "  " + ValveParameter.strCName);

                if (tabControl1.SelectedIndex == 0) //Index==0 , 代表All
                {
                    if (pSelectBase == null)
                        pSelectBase = showValveList[showValveList.Keys.ToList()[i]].m_NowAddress;
                    if (MachineDataDefine.machineState.b_UseStation1)
                    {
                        tabPage1.Text = "一号机";
                        if (!showValveList.Keys.ToList()[i].Contains("备用") && !showValveList.Keys.ToList()[i].Contains("二号机")
                           && !showValveList.Keys.ToList()[i].Contains("一号机出料阻挡气缸") && !showValveList.Keys.ToList()[i].Contains("一号机小流道阻挡气缸")
                           && !showValveList.Keys.ToList()[i].Contains("一号机出料顶升气缸"))
                        {
                            if (pSelectBase == showValveList[showValveList.Keys.ToList()[i]].m_NowAddress)
                            {
                                listView_Valve.Items.Add(StrText, "UseValve");
                            }
                            else
                            {
                                listView_Valve.Items.Add(StrText, "Valve");
                            }
                        }

                    }
                    else
                    {
                        tabPage1.Text = "二号机";
                        if (!showValveList.Keys.ToList()[i].Contains("备用") && !showValveList.Keys.ToList()[i].Contains("一号机")
                            && !showValveList.Keys.ToList()[i].Contains("二号机出料阻挡气缸") && !showValveList.Keys.ToList()[i].Contains("二号机小流道阻挡气缸"))
                        {
                            if (pSelectBase == showValveList[showValveList.Keys.ToList()[i]].m_NowAddress)
                            {
                                listView_Valve.Items.Add(StrText, "UseValve");

                            }
                            else
                            {
                                listView_Valve.Items.Add(StrText, "Valve");
                            }
                        }
                    }
                }
            }

            #endregion
            //*************************************     
            if (pSelectBase == null) return;
            pSelectValve = (DrvValve)pSelectBase;
            pSelectValve.GetParameter(ref ValveParameter);
            //----------------
            comboBox_Mode.SelectedIndex = 0;
            label_ValveID.Text = JudgeLanguage.JudgeLag(ValveParameter.strID + "  " + ValveParameter.strCName.Trim());
            //listView_Valve.SelectedItems[0].BackColor = Color.LightBlue;
            //---------------

        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            int nRetCode = 0;
            if (pSelectValve==null) return;
            if (!pMachine.GetInitialStatus(ref nRetCode))
                return;

            bool bisOpen= pSelectValve.GetisOpen();
            bool bisClose = pSelectValve.GetisClose();
            bool bisIdle = pSelectValve.isIDLE();
            label_Open.BackColor = (bisOpen) ? Color.LightGreen :Color.White;
            label_Close.BackColor = (bisClose) ? Color.LightGreen : Color.White;
            label_Action.BackColor = (!bisIdle) ? Color.LightGreen : Color.White;
            //-------------
            btn_Open.Enabled = bisIdle;
            btn_Repeat.Enabled = bisIdle;
            btn_Close.Enabled = bisIdle;
            btn_Off.Enabled = bisIdle;
             //--------------------------------
            DrvIO[] pIO ={pSelectValve.m_OpenIO , pSelectValve.m_CloseIO , pSelectValve.m_OpenSR , pSelectValve.m_CloseSR };
            Label[] pLabel = { label_OpenIO, label_CloseIO, label_OpenSR, label_CloseSR };
            Label[] ptxLabel = { label_txOpen, label_txClose, label_txOpenSR, label_txCloseSR };
            for (int i = 0; i < pIO.Length; i++)
            {
                if (pIO[i] == null)
                {
                    pLabel[i].Visible = ptxLabel[i].Visible = false;
                }else {
                    pLabel[i].Visible = ptxLabel[i].Visible = true;
                    bool bValue= pIO[i].GetValue();
                    pLabel[i].BackColor = (bValue) ? Color.LightGreen : Color.White;               
                }
            }
            //----------------------------------

        }

        private void listView_Valve_MouseDoubleClick(object sender, MouseEventArgs e)
        {
            int i, j;
            if (listView_Valve.SelectedItems.Count <= 0)
                return;
            //-----------------------------------------
            string SelectText = listView_Valve.SelectedItems[0].Text;
            for (i = 0; i < listView_Valve.Items.Count; i++)
            {
                for (j = 0; j < showValveList.Count; j++)
                {
                    pSelectValve = (DrvValve)showValveList[showValveList.Keys.ToList()[j]].m_NowAddress;
                    pSelectValve.GetParameter(ref ValveParameter);
                    //--------------------------
                    string StrText = ValveParameter.strID + "  " + ValveParameter.strCName.Trim();
                    StrText = JudgeLanguage.JudgeLag(StrText);
                    if (listView_Valve.Items[i].Text == StrText && SelectText == StrText)
                        pSelectBase = (DrvValve)showValveList[showValveList.Keys.ToList()[j]].m_NowAddress;
                }
            }
            Fun_DisplayValveList();
        }

        private void btn_Open_Click(object sender, EventArgs e)
        {
            MachineDataDefine.IsReset = false;
            int iSelect= comboBox_Mode.SelectedIndex;
            DrvValve.enActionMode enSelectMode=(DrvValve.enActionMode)(iSelect);
            pSelectValve.Open(enSelectMode);
        }

        private void btn_Repeat_Click(object sender, EventArgs e)
        {
            int iSelect = comboBox_Mode.SelectedIndex;
            DrvValve.enActionMode enSelectMode = (DrvValve.enActionMode)(iSelect);
            pSelectValve.Repeat(enSelectMode);
        }

        private void btn_Close_Click(object sender, EventArgs e)
        {
            int iSelect = comboBox_Mode.SelectedIndex;
            DrvValve.enActionMode enSelectMode = (DrvValve.enActionMode)(iSelect);
            pSelectValve.Close(enSelectMode);
        }

        private void btn_Stop_Click(object sender, EventArgs e)
        {
            pSelectValve.Stop();
        }

        private void btn_Off_Click(object sender, EventArgs e)
        {
            pSelectValve.OffAction();
        }

        private void tabControl1_SelectedIndexChanged(object sender, EventArgs e)
        {
            pSelectBase = null;
            listView_Valve.Items.Clear();
            //------------------------------
            iSelectCount = 0;
            Fun_DisplayValveList();

        }

        private void button1_Click(object sender, EventArgs e)
        {
            //pMachine.m_IoVacPumpOn.SetIO(true);
        }

        private void button2_Click(object sender, EventArgs e)
        {
            //pMachine.m_IoVacPumpOn.SetIO(false);
        }
        public static List<Control> control = new List<Control>(); //Login中所有控件
        private void frm_TeachValveView_Load(object sender, EventArgs e)
        {
            //    foreach (Control item in Controls)
            //    {
            //        string s = item.Text.ToString();
            //        string[] s1 = { s, "" };
            //        File.AppendAllLines(@"C:\Users\cowain\Desktop\1.txt", s1);
            //        item.Text = JudgeLanguage.JudgeLag(item.Text);
            //    }
            //}
            getControl(this.Controls);
            for (int i = 0; i < control.Count; i++)
            {
                control[i].Text = JudgeLanguage.JudgeLag(control[i].Text);
            }
        }
        private void getControl(Control.ControlCollection etc)
        {

            foreach (Control ct in etc)
            {
                try
                {
                    control.Add(ct);
                }
                catch
                { }

                if (ct.HasChildren)
                {
                    getControl(ct.Controls);
                }
            }
        }
    }
}
