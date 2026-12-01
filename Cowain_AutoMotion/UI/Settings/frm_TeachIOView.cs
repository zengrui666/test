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
    public partial class frm_TeachIOView : Form
    {
         public frm_TeachIOView(ref clsMachine refMachine)
        {
            SelectTab = 0;
            pMachine = refMachine;
            InitializeComponent();
        }

        #region 參數&變數
        int SelectTab;
        clsMachine pMachine=null;
        Base pSelectBase=null;
        DrvIO pSelectIO;
        DrvIO.tyIO_Parameter IOParameter = new DrvIO.tyIO_Parameter();

        ImageList InImgList = new ImageList();
        ImageList OutImgList = new ImageList();
        Dictionary<string, DrvIO> showInputsIOList;
        Dictionary<string, DrvIO> showOutputsIOList;

        int icount = 0;
        #endregion

        private void frm_IOView_Shown(object sender, EventArgs e)
        {

            InImgList.Images.Add("On", Cowain_AutoMotion.Properties.Resources.Input_On);
            InImgList.Images.Add("Off", Cowain_AutoMotion.Properties.Resources.Input_Off);
            OutImgList.Images.Add("On", Cowain_AutoMotion.Properties.Resources.Output_On);
            OutImgList.Images.Add("Off", Cowain_AutoMotion.Properties.Resources.Output_Off);
            //------------------------------------------
            listView_Input.Items.Clear();
            listView_Input.LargeImageList = InImgList;
            listView_Input.SmallImageList = InImgList;
            //----------------
            listView_Output.Items.Clear();
            listView_Output.LargeImageList = OutImgList;
            listView_Output.SmallImageList = OutImgList;

            //------------------------------------------
            if (pMachine != null)
            {
                showInputsIOList = Base.GetInputsIOList();
                showOutputsIOList = Base.GetOutputsIOList();
                if (showInputsIOList.Count > 0)
                {
                    foreach (var item in showInputsIOList)
                    {
                        pSelectBase = item.Value.m_NowAddress;
                        break;
                    }
                }
                Fun_DisplayInputList();
                Fun_DisplayOutputList();
                timer1.Enabled = true;
            }
        }
        private void frm_IOView_VisibleChanged(object sender, EventArgs e)
        {
            timer1.Enabled = this.Visible;
        }
        public void Fun_DisplayInputList()
        {
            foreach (var item in showInputsIOList)
            {
                pSelectIO = (DrvIO)(item.Value).m_NowAddress;
                pSelectIO.GetParameter(ref IOParameter);
                //--------------------------
                string StrText = IOParameter.strID + " " + IOParameter.strCName.Trim();

                StrText = JudgeLanguage.JudgeLag(StrText);
                if (MachineDataDefine.machineState.b_UseStation1)
                {
                    tabPage1.Text = "一号机";
                    if (!IOParameter.bisOut && (!IOParameter.strCName.Contains("备用") && !IOParameter.strCName.Contains("二号机")
                        && !IOParameter.strCName.Contains("一号机出料阻挡气缸") && !IOParameter.strCName.Contains("一号机中间流道阻挡气缸") && !IOParameter.strCName.Contains("一号机中间流道载具到位信号")
                        && IOParameter.i_Station == SelectTab))   //非輸出接腳
                        listView_Input.Items.Add(JudgeLanguage.JudgeLag(StrText), "Off");
                }
                else
                {
                    tabPage1.Text = "二号机";
                    if (!IOParameter.bisOut && (!IOParameter.strCName.Contains("备用") && !IOParameter.strCName.Contains("一号机")
                        && !IOParameter.strCName.Contains("二号机出料阻挡气缸") && !IOParameter.strCName.Contains("二号机中间流道阻挡气缸") && !IOParameter.strCName.Contains("二号机中间流道载具到位信号") && !IOParameter.strCName.Contains("二号机外部流道放料完成")
                        && IOParameter.i_Station == SelectTab))   //非輸出接腳
                        listView_Input.Items.Add(JudgeLanguage.JudgeLag(StrText), "Off");
                }
            }
        }

        public void Fun_DisplayOutputList()
        {
            foreach (var item in showOutputsIOList)
            {
                pSelectIO = (DrvIO)(item.Value).m_NowAddress;
                pSelectIO.GetParameter(ref IOParameter);
                //--------------------------
                string StrText = IOParameter.strID + " " + IOParameter.strCName.Trim();

                StrText = JudgeLanguage.JudgeLag(StrText);
                if (MachineDataDefine.machineState.b_UseStation1)
                {
                    tabPage1.Text = "一号机";
                    if (IOParameter.bisOut && (!IOParameter.strCName.Contains("备用") && !IOParameter.strCName.Contains("二号机")
                         && !IOParameter.strCName.Contains("一号机出料阻挡气缸") && !IOParameter.strCName.Contains("一号机中间流道阻挡气缸")
                        && IOParameter.i_Station == SelectTab))  //輸出接腳
                    {
                        listView_Output.Items.Add(StrText, "Off");
                    }
                }
                else
                {
                    tabPage1.Text = "二号机";
                    if (IOParameter.bisOut && (!IOParameter.strCName.Contains("备用") && !IOParameter.strCName.Contains("一号机")
                         && !IOParameter.strCName.Contains("二号机出料阻挡气缸") && !IOParameter.strCName.Contains("二号机中间流道阻挡气缸")
                        && IOParameter.i_Station == SelectTab))  //輸出接腳
                    {
                        listView_Output.Items.Add(StrText, "Off");
                    }
                }
            }
        }

        private void tabControl1_SelectedIndexChanged(object sender, EventArgs e)
        {
            listView_Input.Items.Clear();
            listView_Output.Items.Clear();
            SelectTab = tabControl1.SelectedIndex;
            Fun_DisplayInputList();
            Fun_DisplayOutputList();
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            int i = 0,j=0,nRetCode=0;
            //-----------------------------------
            if (!pMachine.GetInitialStatus(ref nRetCode) )
                return;
            //-----------------------------------
            DrvIO pRefshIO;

            #region Input Resfsh
            for (i = 0; i < listView_Input.Items.Count; i++)
            {
                foreach (var item in showInputsIOList)
                {
                    pRefshIO = (DrvIO)(item.Value).m_NowAddress;
                    pRefshIO.GetParameter(ref IOParameter);
                    //--------------------------
                    string StrText = IOParameter.strID + " " + IOParameter.strCName.Trim();
                    StrText = JudgeLanguage.JudgeLag(StrText);
                    if (listView_Input.Items[i].Text == StrText)
                    {
                        pRefshIO = (DrvIO)(item.Value).m_NowAddress;
                        if (pRefshIO.GetValue())
                            listView_Input.Items[i].ImageKey = "On";
                        else
                            listView_Input.Items[i].ImageKey = "Off";
                    }
                }
            }
            #endregion

            #region Output Resfsh
            for (i = 0; i < listView_Output.Items.Count; i++)
            {
                foreach (var item in showOutputsIOList)
                {
                    pRefshIO = (DrvIO)(item.Value).m_NowAddress;
                    pRefshIO.GetParameter(ref IOParameter);
                    //--------------------------
                    string StrText = IOParameter.strID + " " + IOParameter.strCName.Trim();
                    StrText = JudgeLanguage.JudgeLag(StrText);
                    if (listView_Output.Items[i].Text == StrText)
                    {
                        pRefshIO = (DrvIO)(item.Value).m_NowAddress;
                        if (pRefshIO.GetValue())
                            listView_Output.Items[i].ImageKey = "On";
                        else
                            listView_Output.Items[i].ImageKey = "Off";
                    }
                }
            }
            #endregion

        }

        private void listView_Output_MouseDoubleClick(object sender, EventArgs e)
        {
            int i, j, nRetCode = 0;
            //-----------------------------------
            if (!pMachine.GetInitialStatus(ref nRetCode))
                return;
            if (listView_Output.SelectedItems.Count <= 0)
                return;
            //-----------------------------------
            string SelectText = listView_Output.SelectedItems[0].Text;

            for (i = 0; i < listView_Output.Items.Count; i++)
            {
                foreach (var item in showOutputsIOList)
                {
                    pSelectIO = (DrvIO)(item.Value).m_NowAddress;
                    pSelectIO.GetParameter(ref IOParameter);
                    //--------------------------
                    string StrText = IOParameter.strID + " " + IOParameter.strCName.Trim();
                    StrText = JudgeLanguage.JudgeLag(StrText);
                    if (listView_Output.Items[i].Text == StrText && SelectText == StrText)
                    {
                        pSelectIO = (DrvIO)(item.Value).m_NowAddress;
                        bool bValue = pSelectIO.GetValue();
                        pSelectIO.SetIO(!bValue);
                    }
                }
            }
        }

        private void tabControl1_MouseClick(object sender, MouseEventArgs e)
        {
            listView_Input.Items.Clear();
            listView_Output.Items.Clear();
            SelectTab = tabControl1.SelectedIndex;
            Fun_DisplayInputList();
            Fun_DisplayOutputList();
        }
    }
}
