using System;
using System.Windows.Forms;
using Cowain_Machine.Flow;
using MotionBase;
using Cowain_AutoMotion.Flow;
using Cowain;
using System.Threading;
using Cowain_AutoMotion.Flow.Hive;
using Cowain_AutoMotion;
using Cowain_Machine;
using Chart;
using static Chart.ChartTime;
using System.Threading.Tasks;

namespace Cowain_Form.FormView
{
    public partial class frm_Recipe : Form
    {
        private static frm_Recipe Instance;
        private static object frm_RecipeLocker = new object();

        public static frm_Recipe GetInstance()
        {
            lock (frm_RecipeLocker)
            {
                if (Instance == null && MachineDataDefine.pMachine!=null)
                {
                    Instance = new frm_Recipe(ref MachineDataDefine.pMachine);
                }
                return Instance;
            }

        }
        public frm_Recipe(ref clsMachine pM)
        {
            InitializeComponent();
            pMachine = pM;
            pMachine.plcConnection.socketSever.Start(MachineDataDefine.machineState.PLCServerPort.ToString());
        }
        public clsMachine pMachine;

        private void frm_Recipe_Load(object sender, EventArgs e)
        {
            this.propertyGrid1.SelectedObject = MESDataDefine.MESLXData;
            propertyGrid_hash.SelectedObject = HIVEDataDefine.HIVE_sha1_Data;
            propertyGrid_Config.SelectedObject = MachineDataDefine.MachineCfgS;
            propertyGrid_Connection.SelectedObject = Connections.Instance.connectionControlParam;

            //间隙补偿参数加载页面时就要赋值
            textBox1.Text = MachineDataDefine.machineState.Offset_X.ToString();
            textBox2.Text = MachineDataDefine.machineState.Offset_Y.ToString();
            chkOffset.Checked = MachineDataDefine.machineState.b_UseOffsetXY;
            txtUploadXOffset.Text = MachineDataDefine.machineState.UploadOffset_X.ToString();
            txtUploadYOffset.Text = MachineDataDefine.machineState.UploadOffset_Y.ToString();
            cbUpLoadOffset.Checked = MachineDataDefine.machineState.b_UseUploadOffsetXY;
            txtTimeTotal.Text = MachineDataDefine.machineState.timeTotal.ToString();
            txtPerTime.Text = MachineDataDefine.machineState.perTime.ToString();
            cbTakePhoto1.Checked = MachineDataDefine.machineState.b_UseTakePhoto1;
            cbTakePhoto2.Checked = MachineDataDefine.machineState.b_UseTakePhoto2;
        }

        private void frm_Recipe_VisibleChanged(object sender, EventArgs e)
        {
            LoadConfig();
        }
        private void btn_Save_Click(object sender, EventArgs e)
        {
            DialogResult dr = MessageBox.Show(JudgeLanguage.JudgeLag("确认保存吗？"), JudgeLanguage.JudgeLag("警告"), MessageBoxButtons.OKCancel);
            if (dr == DialogResult.OK)
            {
                SaveData();
            }
        }

        private void cBox_ErrorDown_CheckedChanged(object sender, EventArgs e)
        {
            //if (cBox_ErrorDown.Checked)
            //{
            //    if (MachineDataDefine.machineState.b_UseHive!=true)
            //    {
            //        MessageBox.Show("禁用HIVE状态无法进入该界面！！！");
            //        return;
            //    }
            //    if (!pMachine.GetisAutoing())
            //    {
            //        frm_ErrorDown fm_errorDown = new frm_ErrorDown();
            //        fm_errorDown.ShowDialog();
            //        fm_errorDown.Close();
            //    }
            //}
        }
        private void btnSave1_Click(object sender, EventArgs e)
        {
            if (frm_ModeSelect.UC_Dry_Run)
            {
                MessageBox.Show("UC_Dry_Run模式下不能保存mes参数");
                return;
            }
            DialogResult dr = MessageBox.Show(JudgeLanguage.JudgeLag("确认保存吗？"), JudgeLanguage.JudgeLag("警告"), MessageBoxButtons.OKCancel);
            if (dr == DialogResult.OK)
            {
                MESDataDefine.MESLXData.SetSaveFile(Program.StrBaseDic, "MESParamData", MESDataDefine.MESLXData);
                MESDataDefine.MESLXData.WriteParams(MESDataDefine.MESLXData);
            }
        }
        private void button1_Click(object sender, EventArgs e)
        {
            DialogResult dr = MessageBox.Show(JudgeLanguage.JudgeLag("确认保存吗？"), JudgeLanguage.JudgeLag("警告"), MessageBoxButtons.OKCancel);
            if (dr == DialogResult.OK)
            {
                HIVEDataDefine.HIVE_sha1_Data.SetSaveFile(Program.StrBaseDic, "HIVE_SHA1_DataClass", HIVEDataDefine.HIVE_sha1_Data);
                HIVEDataDefine.HIVE_sha1_Data.WriteParams(HIVEDataDefine.HIVE_sha1_Data);
            }
        }
        private void button2_Click(object sender, EventArgs e)
        {
            DialogResult dr = MessageBox.Show(JudgeLanguage.JudgeLag("确认保存吗？"), JudgeLanguage.JudgeLag("警告"), MessageBoxButtons.OKCancel);
            if (dr == DialogResult.OK)
            {
                //if (groupBox1.Visible)
                {
                    Control[] ctr = new Control[] {groupBox1, textBox1 , textBox2 , chkOffset , txtUploadXOffset , txtUploadYOffset , cbUpLoadOffset , txtTimeTotal,
                txtPerTime,cbTakePhoto1,cbTakePhoto2,txtOffset_X,txtOffset_Y,label14,label15,label12,label13};
                    foreach (var item in ctr)
                    {
                        item.Visible = false;
                    }
                    MachineDataDefine.machineState.Offset_X = Convert.ToDouble(textBox1.Text.Trim());
                    MachineDataDefine.machineState.Offset_Y = Convert.ToDouble(textBox2.Text.Trim());
                    MachineDataDefine.machineState.b_UseOffsetXY = chkOffset.Checked;
                    MachineDataDefine.machineState.UploadOffset_X = Convert.ToDouble(txtUploadXOffset.Text.Trim());
                    MachineDataDefine.machineState.UploadOffset_Y = Convert.ToDouble(txtUploadYOffset.Text.Trim());
                    MachineDataDefine.machineState.b_UseUploadOffsetXY = cbUpLoadOffset.Checked;
                    MachineDataDefine.machineState.UploadOffset_X = Convert.ToDouble(txtUploadXOffset.Text.Trim());
                    MachineDataDefine.machineState.UploadOffset_Y = Convert.ToDouble(txtUploadYOffset.Text.Trim());
                    MachineDataDefine.machineState.b_UseUploadOffsetXY = cbUpLoadOffset.Checked;
                    MachineDataDefine.machineState.timeTotal = Convert.ToInt32(txtTimeTotal.Text.Trim());
                    MachineDataDefine.machineState.perTime = Convert.ToInt32(txtPerTime.Text.Trim());
                    MachineDataDefine.machineState.b_UseTakePhoto1 = cbTakePhoto1.Checked;
                    MachineDataDefine.machineState.b_UseTakePhoto2 = cbTakePhoto2.Checked;

                    if (MachineDataDefine.machineState.b_UseTakePhoto1)
                    {
                        MachineDataDefine.machineState.b_UseTakePhoto2 = false;
                        cbTakePhoto2.Checked = false;
                    }
                    if (MachineDataDefine.machineState.b_UseTakePhoto2)
                    {
                        MachineDataDefine.machineState.b_UseTakePhoto1 = false;
                        cbTakePhoto1.Checked = false;
                        MachineDataDefine.machineState.b_UseHive = false;
                    }
                    MachineDataDefine.machineState.WriteParams(MachineDataDefine.machineState);
                }
                MachineDataDefine.MachineCfgS.WriteParams(MachineDataDefine.MachineCfgS);
            }
        }
        private void button3_Click(object sender, EventArgs e)
        {
            DialogResult dr = MessageBox.Show(JudgeLanguage.JudgeLag("确认保存吗？"), JudgeLanguage.JudgeLag("警告"), MessageBoxButtons.OKCancel);
            if (dr == DialogResult.OK)
            {
                Connections.Instance.connectionControlParam.WriteParams(Connections.Instance.connectionControlParam);
            }
        }
        private void cBoxRecheck_CheckedChanged(object sender, EventArgs e)
        {
            if (cBoxRecheck.Checked)
            {
                DialogResult dr = MessageBox.Show(JudgeLanguage.JudgeLag("确认启用复检模式吗？设备将只复检，不调整"), JudgeLanguage.JudgeLag("警告"), MessageBoxButtons.OKCancel);
                if (dr != DialogResult.OK)
                {
                    cBoxRecheck.Checked = false;
                }
            }
        }
        public void CheckedChanged()
        {
            if (frm_Maintenance.isOnlineProcessing)
            {
                cBoxNullRun.Enabled = true;
                if (cBoxNullRun.Checked)
                {
                    checkBox_UseScan.Enabled = true;
                    cBoxUseCCD.Enabled = true;
                    checkBox_UseScan.Checked = false;
                    checkBox_UseMES.Checked = false;
                    //checkBox_CheckDoorSR.Checked = false;
                    //cBox_UsePDCA.Checked = false;
                    cBoxUseCCD.Checked = false;
                    checkBox_UseHive.Checked = false;
                    checkBox_UseHive.Enabled = true;
                    //checkBoxTestMode.Checked = false;
                    //cBoxNolmalWork.Checked = false;;
                    checkBox_UseMES.Enabled = false;
                    //cBox_UsePDCA.Enabled = false;
                    cBox_LoadMesErr.Enabled = true;
                    //checkBox_UseHummer.Checked = false;

                    cBox_Useimage.Checked = false;
                    cBox_Useimage.Enabled = true;
                    SaveData();
                }
                else
                {
                    checkBox_UseScan.Enabled = true;
                    //cBoxUseCCD.Enabled = true;
                    checkBox_UseMES.Enabled = false;
                    cBoxUseCCD.Enabled = true;
                    //cBoxUseCCD.Checked = true;
                    checkBox_UseScan.Checked = true;
                    checkBox_UseMES.Checked = false;
                    //checkBox_CheckDoorSR.Checked = false;
                    //cBox_UsePDCA.Checked = false;
                    checkBox_CheckDoorSR.Enabled = true;

                    checkBox_UseHive.Checked = false;
                    checkBox_UseHive.Enabled = true;
                    //cBoxNolmalWork.Checked = false;
                    cBoxNullRun.Checked = false;
                    checkBox_UseRobot.Checked = true;
                    checkBox_UseHive.Checked = true;
                    //cBox_UsePDCA.Enabled = true;
                    cBox_LoadMesErr.Enabled = true;
                    // checkBox_UseHummer.Checked = false;

                    cBox_Useimage.Checked = false;
                    cBox_Useimage.Enabled = true;
                    SaveData();
                }
            }
            else if (ChartTime.runStatus == MachineStatus.running)
            {
                if (cBoxNullRun.Checked)
                {
                    checkBox_UseScan.Enabled = true;
                    cBoxUseCCD.Checked = false;
                    checkBox_UseScan.Checked = false;
                    checkBox_UseMES.Checked = false;
                    //checkBox_CheckDoorSR.Checked = false;
                    //cBox_UsePDCA.Checked = false;

                    checkBox_UseHive.Checked = false;
                    checkBox_UseHive.Enabled = true;
                    //checkBoxTestMode.Checked = false;
                    //cBoxNolmalWork.Checked = false;
                    //cBoxUseCCD.Enabled = false;
                    checkBox_UseMES.Enabled = false;
                    //cBox_UsePDCA.Enabled = false;
                    cBox_LoadMesErr.Enabled = true;
                    //checkBox_UseHummer.Checked = false;

                    cBox_Useimage.Checked = false;
                    cBox_Useimage.Enabled = true;
                    SaveData();
                }
                else
                {
                    if (frm_ModeSelect.UC_Dry_Run)
                    {
                        cBoxUseCCD.Enabled = false;
                        cBoxUseCCD.Checked = false;
                    }
                    else
                    {
                        cBoxUseCCD.Enabled = false;
                        cBoxUseCCD.Checked = true;
                    }
                    checkBox_UseScan.Enabled = false;
                    checkBox_UseMES.Enabled = false;
                    checkBox_UseMES.Checked = true;

                    checkBox_UseScan.Checked = true;
                    
                    //checkBox_CheckDoorSR.Checked = true;
                    //cBox_UsePDCA.Checked = true;
                    //cBox_UsePDCA.Enabled = false;
                    checkBox_CheckDoorSR.Enabled = true;
                    checkBox_UseHive.Checked = true;
                    checkBox_UseHive.Enabled = false;
                    //checkBoxTestMode.Checked = false;
                    cBoxNullRun.Checked = false;
                    cBoxRecheck.Checked = false;
                    checkBox_UseRobot.Checked = true;
                    cBox_LoadMesErr.Checked = true;
                    cBox_LoadMesErr.Enabled = false;
                    // checkBox_UseHummer.Checked = false;
                    cBox_Useimage.Checked = true;
                    cBox_Useimage.Enabled = false;
                    SaveData();
                }
                
            }

        }
        private void model_CheckedChanged(object sender, EventArgs e)
        {
            if (((CheckBox)sender).Checked != true)
            {
                return;
            }
            string str = "";
            if (((CheckBox)sender).Text == "启用标定模式" && ((CheckBox)sender).Checked)
            {
                str = "确认启用相机标定模式吗？在标定完成后，请及时关闭";
                cBoxRecheck.Checked = false;
                cBoxforwardModel.Checked = false;
            }
            else if (((CheckBox)sender).Text == "启用复检模式" && ((CheckBox)sender).Checked)
            {
                str = "确认启用复检模式吗？设备将只复检，不调整";
                cBoxforwardModel.Checked = false;
            }
            else if (((CheckBox)sender).Text == "启用进给模式" && ((CheckBox)sender).Checked)
            {
                str = "确认启用进给模式吗？设备将进行设定点位运动";
                cBoxRecheck.Checked = false;
            }
            if (str != "")
            {
                DialogResult dr = MessageBox.Show(JudgeLanguage.JudgeLag(str), JudgeLanguage.JudgeLag("警告"), MessageBoxButtons.OKCancel);
                if (dr != DialogResult.OK)
                {
                    ((CheckBox)sender).Checked = false;
                }
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            DialogResult dr = MessageBox.Show(JudgeLanguage.JudgeLag("将进行球标定"), JudgeLanguage.JudgeLag("警告"), MessageBoxButtons.OKCancel);
            if (dr == DialogResult.OK)
            {
                MachineDataDefine.pMachine.workProcess_AlignmentMode.axisCalibration.DoStep(0);
                MachineDataDefine.pMachine.workProcess_AlignmentMode.axisCalibration.qiu = true;
                MachineDataDefine.pMachine.workProcess_AlignmentMode.axisCalibration.zhou = false;
                MachineDataDefine.pMachine.workProcess_AlignmentMode.axisCalibration.Action();
            }
        }

        private void button5_Click(object sender, EventArgs e)
        {
            DialogResult dr = MessageBox.Show(JudgeLanguage.JudgeLag("将进行轴标定"), JudgeLanguage.JudgeLag("警告"), MessageBoxButtons.OKCancel);
            if (dr == DialogResult.OK)
            {
                MachineDataDefine.pMachine.workProcess_AlignmentMode.axisCalibration.DoStep(0);
                MachineDataDefine.pMachine.workProcess_AlignmentMode.axisCalibration.zhou = true;
                MachineDataDefine.pMachine.workProcess_AlignmentMode.axisCalibration.qiu = false;
                MachineDataDefine.pMachine.workProcess_AlignmentMode.axisCalibration.Action();
            }
        }

        private void button6_Click(object sender, EventArgs e)
        {
            DialogResult dr = MessageBox.Show(JudgeLanguage.JudgeLag("将进行插拔测试"), JudgeLanguage.JudgeLag("警告"), MessageBoxButtons.OKCancel);
            if (dr == DialogResult.OK)
            {
                MachineDataDefine.pMachine.workProcess_AlignmentMode.b_InAndOutModel = true;
                MachineDataDefine.pMachine.workProcess_AlignmentMode.Action();

            }
        }

        private void button7_Click(object sender, EventArgs e)
        {
            DialogResult dr = MessageBox.Show(JudgeLanguage.JudgeLag("将进行进给测试"), JudgeLanguage.JudgeLag("警告"), MessageBoxButtons.OKCancel);
            if (dr == DialogResult.OK)
            {
                MachineDataDefine.pMachine.workProcess_AlignmentMode.axisCalibration.b_StepModel = true;
                MachineDataDefine.pMachine.workProcess_AlignmentMode.axisCalibration.DoStep(0);
            }
        }

        private void btnSend_Click(object sender, EventArgs e)
        {
            if (dataGridView_CMD.SelectedRows.Count <= 0)
            {
                return;
            }
            string cmd = dataGridView_CMD.SelectedRows[0].Cells[1].Value.ToString();
            ConnectionControl.getSocketControl(EnumParam_ConnectionName.CCD).SendMsg(cmd);
            LogAuto.Notify("向CCD发送指令:" + cmd, (int)MachineStation.主监控, LogLevel.Info);
        }

        private void button8_Click(object sender, EventArgs e)
        {
            DialogResult dr = MessageBox.Show(JudgeLanguage.JudgeLag("将进行数据测试"), JudgeLanguage.JudgeLag("警告"), MessageBoxButtons.OKCancel);
            if (dr == DialogResult.OK)
            {
                MachineDataDefine.pMachine.workProcess_AlignmentMode.b_DataModel = true;
                MachineDataDefine.pMachine.workProcess_AlignmentMode.Action();
            }
        }

        private void button10_Click(object sender, EventArgs e)
        {
            txtBarcodeSN.Text = "";

            ConnectionControl.getRS232Control(EnumParam_ConnectionName.扫码枪).strRecData = "";
            ConnectionControl.getRS232Control(EnumParam_ConnectionName.扫码枪).SetWriteDataBYTE();
            //ConnectionControl.getRS232Control(EnumParam_ConnectionName.扫码枪).SetWriteData("0A");
            int num = 0;

            while (true)
            {

                num++;
                Thread.Sleep(1500);
                if (ConnectionControl.getRS232Control(EnumParam_ConnectionName.扫码枪).strRecData != "")
                {
                    txtBarcodeSN.Text = ConnectionControl.getRS232Control(EnumParam_ConnectionName.扫码枪).strRecData.Trim();
                    break;
                }
                if (num > 2)
                {
                    txtBarcodeSN.Text = "扫码超时";
                    break;
                }
            }
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            //txtBarcodeSN.Text = ConnectionControl.getRS232Control(EnumParam_ConnectionName.扫码枪).strRecData;

            //if( HardWareControl.getInputIO(EnumParam_InputIO.机械手宕机信号).GetValue())
            // {
            //     LogAuto.Notify("机械手宕机信号！", (int)MachineStation.主监控, LogLevel.Info);
            //     MachineDataDefine.RobotDownError = true;
            // }
            //else 
            // {
            //     MachineDataDefine.RobotDownError = false;
            //     MachineDataDefine.RobotDownForm = true;
            // }
            //if (HardWareControl.getInputIO(EnumParam_InputIO.).GetValue() == true)
            //{
            //    int i = 0;
            //    i++;
            //   if(i>1)
            //   {
            //        LogAuto.Notify("给机械手取料信号次数！"+i, (int)MachineStation.主监控, LogLevel.Info);
            //        i = 0;
            //        label5.BackColor = Color.Red;
            //   }
            //   else
            //    {
            //        label5.BackColor = Color.Green;
            //    }
            //}
            //else
            //{
            //    label5.BackColor = Color.Green;
            //}
            if (ChartTime.runStatus == MachineStatus.error_down)
            {
                ChbIsConnectPLC.Enabled = true;
            }
            else
            {
                ChbIsConnectPLC.Enabled = false;
            }

        }

        private void btnProduct_Click(object sender, EventArgs e)
        {
            DialogResult dr = MessageBox.Show(JudgeLanguage.JudgeLag("将进行进给测试"), JudgeLanguage.JudgeLag("警告"), MessageBoxButtons.OKCancel);
            if (dr == DialogResult.OK)
            {
                MachineDataDefine.pMachine.workProcess_AlignmentMode.axisCalibration.Productb_StepModel = true;
                MachineDataDefine.pMachine.workProcess_AlignmentMode.axisCalibration.DoStep(0);
            }
        }

        private void bnt_Manually_Click(object sender, EventArgs e)
        {
            DialogResult dr = MessageBox.Show(JudgeLanguage.JudgeLag("将进行手动作料过站，确保人员已出机台"), JudgeLanguage.JudgeLag("警告"), MessageBoxButtons.OKCancel);
            if (dr == DialogResult.OK)
            {
                //Add 20240728 张一龙更改
                MachineDataDefine.machineState.textUC = this.textBox_UC.Text;

                MachineDataDefine.pMachine.workProcess_AlignmentMode.b_ManuallyModel = true;
                MachineDataDefine.pMachine.workProcess_AlignmentMode.Action1();
                this.textBox_UC.Text = "";

            }
        }

        private void label1_Click(object sender, EventArgs e)
        {
            if (pMachine.m_LoginUser == MotionBase.Sys_Define.enPasswordType.Maker)
            {
                checkBox_CheckDoorSR.Show();
                Control[] ctr = new Control[] {groupBox1, textBox1 , textBox2 , chkOffset , txtUploadXOffset , txtUploadYOffset , cbUpLoadOffset , txtTimeTotal,
                txtPerTime,cbTakePhoto1,cbTakePhoto2,txtOffset_X,txtOffset_Y,label14,label15,label12,label13};
                foreach (var item in ctr)
                {
                    item.Visible = true;
                }

                textBox1.Text = MachineDataDefine.machineState.Offset_X.ToString();
                textBox2.Text = MachineDataDefine.machineState.Offset_Y.ToString();
                chkOffset.Checked = MachineDataDefine.machineState.b_UseOffsetXY;
                txtUploadXOffset.Text = MachineDataDefine.machineState.UploadOffset_X.ToString();
                txtUploadYOffset.Text = MachineDataDefine.machineState.UploadOffset_Y.ToString();
                cbUpLoadOffset.Checked = MachineDataDefine.machineState.b_UseUploadOffsetXY;
                txtTimeTotal.Text=MachineDataDefine.machineState.timeTotal.ToString();
                txtPerTime.Text=MachineDataDefine.machineState.perTime.ToString();
                cbTakePhoto1.Checked= MachineDataDefine.machineState.b_UseTakePhoto1;
                cbTakePhoto2.Checked=MachineDataDefine.machineState.b_UseTakePhoto2;
            }
        }

        /// <summary>
        /// 点击工站选择，显示手动做料以及更换膨胀环功能
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        bool isVisible = true;
        private void label6_Click(object sender, EventArgs e)
        {
            if (isVisible)
            {
                isVisible = false;
                bnt_Manually.Visible = true;
                label8.Visible = true;
                textBox_UC.Visible = true;
                button12.Visible = true;
                //checkBox_CheckDoorSR.Enabled = true;
            }
            else
            {
                isVisible = true;
                bnt_Manually.Visible = false;
                label8.Visible = false;
                textBox_UC.Visible = false;
                button12.Visible = false;
                //checkBox_CheckDoorSR.Enabled = false;
            }
        }

        private void button12_Click(object sender, EventArgs e)
        {
            MachineDataDefine.pMachine.m_LoginUser = Sys_Define.enPasswordType.UnLogin;
            dia_Login_Remote m_LoginDlg = new dia_Login_Remote(ref MachineDataDefine.pMachine);
            m_LoginDlg.ShowDialog();
            if (MachineDataDefine.pMachine.m_LoginUser != Sys_Define.enPasswordType.UnLogin)
            {
                MessageBox.Show("膨胀环次数将清零，请确认更换了膨胀环");
                int count = MachineDataDefine.MachineCfgS.CurrentCylinderCount;
                string msg = $"User:{MachineDataDefine.Login_Name} Function:{MachineDataDefine.Login_Function} UID:{MachineDataDefine.Login_CardID} 膨胀环使用次数{count}";
                LogAuto.SaveChangePengZhangHuan(msg);
                MachineDataDefine.MachineCfgS.CurrentCylinderCount = 0;
                MachineDataDefine.MachineCfgS.WriteParams(MachineDataDefine.MachineCfgS);
            }
        }
        private void checkBox_UseRobot_CheckedChanged(object sender, EventArgs e)
        {
            if (((CheckBox)sender).Checked == false)
            {
                DialogResult dr = MessageBox.Show(JudgeLanguage.JudgeLag("屏蔽出料流道，请进行手动提料"), JudgeLanguage.JudgeLag("提示"), MessageBoxButtons.OKCancel);
                if (dr == DialogResult.Cancel)
                {
                    ((CheckBox)sender).Checked = true;
                }
            }
        }
        private void checkBox_CheckDoorSR_CheckedChanged(object sender, EventArgs e)
        {
            if (((CheckBox)sender).Checked == true)
            {
                checkBox_CheckDoorSR.Enabled = false;
            }
        }

        bool isVisibleCompensation = true;
        private void label10_Click(object sender, EventArgs e)
        {

            if (isVisibleCompensation)
            {
                isVisibleCompensation = false;
                labelX.Visible = true;
                labelY.Visible = true;
                labelR.Visible = true;
                TBX.Visible = true;
                TBY.Visible = true;
                TBR.Visible = true;
            }
            else
            {
                isVisibleCompensation = true;
                labelX.Visible = false;
                labelY.Visible = false;
                labelR.Visible = false;
                TBX.Visible = false;
                TBY.Visible = false;
                TBR.Visible = false;
            }
        }

        private void cBoxNullRun_CheckedChanged(object sender, EventArgs e)
        {
            CheckedChanged();
        }
        /// <summary>
        /// 保存数据
        /// </summary>
        private void SaveData()
        {
            MachineDataDefine.machineState.Wip816_1 = ConvertHelper.GetDef_Double(tbWip1.Text);
            MachineDataDefine.machineState.Wip816_2 = ConvertHelper.GetDef_Double(tbWip2.Text);
            MachineDataDefine.machineState.Compensation_X = ConvertHelper.GetDef_Double(TBX.Text);
            MachineDataDefine.machineState.Compensation_Y = ConvertHelper.GetDef_Double(TBY.Text);
            MachineDataDefine.machineState.Compensation_R = ConvertHelper.GetDef_Double(TBR.Text);

            MachineDataDefine.machineState.machineSpeed = (int)numericUpDown_AutoSpeed.Value;
            MachineDataDefine.axisParam.machineSpeed = (int)numericUpDown_AutoSpeed.Value;
            MachineDataDefine.machineState.b_UseNullRun = cBoxNullRun.Checked;
            //frm_Maintenance.isOnlineProcessing = checkBoxTestMode.Checked;
            MachineDataDefine.machineState.b_UseCCD = cBoxUseCCD.Checked;
            MachineDataDefine.machineState.b_UseScaner = checkBox_UseScan.Checked;
            MachineDataDefine.machineState.b_UseMes = checkBox_UseMES.Checked;
            MachineDataDefine.machineState.PLCServerPort = (int)txtPLCPort.Value;
            //MachineDataDefine.machineState.isConnectPLC = ChbIsConnectPLC.Checked;
            MachineDataDefine.machineState.b_UseStation1 = radiobtn1.Checked;
            MachineDataDefine.machineState.b_UseStation2 = radiobtn2.Checked;
            ChartTime.myIniFile.IniWriteValue("necessary", "sequence1", (MachineDataDefine.machineState.isConnectPLC).ToString());
            pMachine.plcConnection.socketSever.Close();
            pMachine.plcConnection.socketSever.Start(MachineDataDefine.machineState.PLCServerPort.ToString());

            if (MachineDataDefine.machineState.b_UseMes)
            {
                LogAuto.Notify("启用MES", (int)MachineStation.主监控, LogLevel.Info);
            }
            else
            {
                LogAuto.Notify("[Error/Alert],关闭MES", (int)MachineStation.主监控, LogLevel.Info);
            }
            MachineDataDefine.machineState.b_UseDoorCheck = checkBox_CheckDoorSR.Checked;
            if (MachineDataDefine.machineState.b_UseDoorCheck)
            {
                MachineDataDefine.IsFormOpen = false;
            }
            MachineDataDefine.machineState.b_UsePDCA = false;
            if (MachineDataDefine.machineState.b_UsePDCA)
            {
                LogAuto.Notify("启用PDCA", (int)MachineStation.主监控, LogLevel.Info);
            }
            else
            {
                LogAuto.Notify("[Error/Alert],关闭PDCA", (int)MachineStation.主监控, LogLevel.Info);
            }
            MachineDataDefine.machineState.b_UseIO = checkBox_UseIO.Checked;
            MachineDataDefine.machineState.b_UseHive = checkBox_UseHive.Checked;
            if (MachineDataDefine.machineState.b_UseHive)
            {
                LogAuto.Notify("启用HIVE", (int)MachineStation.主监控, LogLevel.Info);
            }
            else
            {
                LogAuto.Notify("[Error/Alert],关闭HIVE", (int)MachineStation.主监控, LogLevel.Info);
            }
            // MachineDataDefine.machineState.b_UseRemoteQualification = cBoxRemote.Checked;
            MachineDataDefine.machineState.isConnectPLC = checkBox_UseRobot.Checked;
            MachineDataDefine.machineState.b_Usehummer = checkBox1_hummer.Checked;
            MachineDataDefine.MachineCfgS.RelMovePoints.Clear();
            MachineDataDefine.MachineCfgS.QiuMovePoints.Clear();
            for (int i = 0; i < dataGridView_Step.Rows.Count; i++)
            {
                double x = Convert.ToDouble(dataGridView_Step.Rows[i].Cells[1].Value);
                double y = Convert.ToDouble(dataGridView_Step.Rows[i].Cells[2].Value);
                double r = Convert.ToDouble(dataGridView_Step.Rows[i].Cells[3].Value);
                MachineDataDefine.MachineCfgS.RelMovePoints.Add(new RelMovePoint(x, y, r));
            }
            for (int i = 0; i < dataGridView_Qiu.Rows.Count; i++)
            {
                double x = Convert.ToDouble(dataGridView_Qiu.Rows[i].Cells[1].Value);
                double y = Convert.ToDouble(dataGridView_Qiu.Rows[i].Cells[2].Value);
                double r = Convert.ToDouble(dataGridView_Qiu.Rows[i].Cells[3].Value);
                MachineDataDefine.MachineCfgS.QiuMovePoints.Add(new RelMovePoint(x, y, r));
            }

            MachineDataDefine.machineState.b_RecheckModel = cBoxRecheck.Checked;
            MachineDataDefine.machineState.b_ForwardModel = cBoxforwardModel.Checked;
            MachineDataDefine.machineState.b_UseLMI = radioButton1.Checked;
            MachineDataDefine.machineState.b_UseLYG = radioButton2.Checked;
            MachineDataDefine.machineState.b_UseStation2 = radiobtn2.Checked;
            MachineDataDefine.machineState.b_SignalMode = rbSignalMode.Checked;

            if (MachineDataDefine.machineState.b_SignalMode)
            {
                radiobtn1.Checked = MachineDataDefine.machineState.b_UseStation1 = true;
            }

            MachineDataDefine.machineState.b_UseSendPic = cBox_Useimage.Checked;

            //启用CCDio监控
            MachineDataDefine.machineState.b_UseRecordCCDio = checkBox3.Checked;

            //连三不连五
            MachineDataDefine.machineState.UseUpLoadMesErr = cBox_LoadMesErr.Checked;
            MachineDataDefine.machineState.ContinuousNum = ConvertHelper.GetDef_Int(txt_Continuousnum.Text);
            MachineDataDefine.machineState.NGNumInTime = ConvertHelper.GetDef_Int(txt_NGnumintime.Text);
            MachineDataDefine.machineState.NGNumTime = ConvertHelper.GetDef_Int(txt_NGintime.Text);

            #region 自动备份 2022.02.21新增
            try
            {
                MachineDataDefine.AutoBackup.IsBackup = checkBox_AutoBackup.Checked;
                MachineDataDefine.AutoBackup.BackupPath = textBox_BackupPath.Text;
                if (!int.TryParse(textBox_BackupTime.Text, out MachineDataDefine.AutoBackup.BackupTime))
                {
                    textBox_BackupTime.Text = "24";
                    MachineDataDefine.AutoBackup.BackupTime = 24;
                }
                if (!int.TryParse(textBox_RemoveTime.Text, out MachineDataDefine.AutoBackup.RemoveTime))
                {
                    textBox_RemoveTime.Text = "168";
                    MachineDataDefine.AutoBackup.RemoveTime = 168;
                }
                if (MachineDataDefine.backup != null)
                {
                    MachineDataDefine.backup.Stop();        // 停止当前的自动备份线程
                }
                if (MachineDataDefine.AutoBackup.IsBackup)
                {
                    MachineDataDefine.backup = new AutoBackup.BackupHelper(MachineDataDefine.AutoBackup.RootPath, MachineDataDefine.AutoBackup.BackupPath,
                        MachineDataDefine.AutoBackup.DirName, MachineDataDefine.AutoBackup.BackupTime, MachineDataDefine.AutoBackup.RemoveTime);
                    MachineDataDefine.backup.Run();         // 运行自动备份线程
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("----原因：" + ex.Message.ToString() + "----行数:" + ex.StackTrace);
            }
            #endregion

            MachineDataDefine.machineState.WriteParams(MachineDataDefine.machineState);
            MachineDataDefine.MachineCfgS.WriteParams(MachineDataDefine.MachineCfgS);
            MachineDataDefine.settingData.WriteParams(MachineDataDefine.settingData);
            MachineDataDefine.axisParam.WriteParams(MachineDataDefine.axisParam); 
            MachineDataDefine.AutoBackup.WriteParams(MachineDataDefine.AutoBackup);
        }
        /// <summary>
        /// 加载所有参数显示
        /// </summary>
        public void LoadConfig()
        {
            //if (this.Visible != true)
            //{
            //    return;
            //}
            dataGridView_Step.Rows.Clear();
            dataGridView_Qiu.Rows.Clear();
            for (int i = 0; i < MachineDataDefine.MachineCfgS.RelMovePoints.Count; i++)
            {
                dataGridView_Step.Rows.Add(i, MachineDataDefine.MachineCfgS.RelMovePoints[i].X, MachineDataDefine.MachineCfgS.RelMovePoints[i].Y, MachineDataDefine.MachineCfgS.RelMovePoints[i].R);
            }
            for (int i = 0; i < MachineDataDefine.MachineCfgS.QiuMovePoints.Count; i++)
            {
                dataGridView_Qiu.Rows.Add(i, MachineDataDefine.MachineCfgS.QiuMovePoints[i].X, MachineDataDefine.MachineCfgS.QiuMovePoints[i].Y, MachineDataDefine.MachineCfgS.QiuMovePoints[i].R);
            }
            tbWip1.Text = MachineDataDefine.machineState.Wip816_1.ToString();
            tbWip2.Text = MachineDataDefine.machineState.Wip816_2.ToString();
            TBX.Text = MachineDataDefine.machineState.Compensation_X.ToString();
            TBY.Text = MachineDataDefine.machineState.Compensation_Y.ToString();
            TBR.Text = MachineDataDefine.machineState.Compensation_R.ToString();

            numericUpDown_AutoSpeed.Value = MachineDataDefine.machineState.machineSpeed;
            
            //checkBoxTestMode.Checked =frm_Maintenance.isOnlineProcessing;
            //cBoxNolmalWork.Checked = MachineDataDefine.machineState.b_UseNullRun != true &&frm_Maintenance.isOnlineProcessing != true;
            cBoxUseCCD.Checked = MachineDataDefine.machineState.b_UseCCD;
            checkBox_UseScan.Checked = MachineDataDefine.machineState.b_UseScaner;
            checkBox_UseMES.Checked = MachineDataDefine.machineState.b_UseMes;
            checkBox_CheckDoorSR.Checked = MachineDataDefine.machineState.b_UseDoorCheck;
            cBox_UsePDCA.Checked = MachineDataDefine.machineState.b_UsePDCA;
            checkBox_UseIO.Checked = MachineDataDefine.machineState.b_UseIO;
            checkBox_UseHive.Checked = MachineDataDefine.machineState.b_UseHive;
            //  cBoxRemote.Checked = MachineDataDefine.machineState.b_UseRemoteQualification;
            cBoxRecheck.Checked = MachineDataDefine.machineState.b_RecheckModel;
            cBoxforwardModel.Checked = MachineDataDefine.machineState.b_ForwardModel;

            checkBox_UseRobot.Checked = MachineDataDefine.machineState.isConnectPLC = true;
            //checkBox_UseHummer.Checked = MachineDataDefine.machineState.b_Usehummer;
            checkBox1_hummer.Checked = MachineDataDefine.machineState.b_Usehummer;
            //checkBox_UseHummer.Checked = MachineDataDefine.machineState.b_UseOtherMachie;
            radioButton1.Checked = MachineDataDefine.machineState.b_UseLMI;
            radioButton2.Checked = MachineDataDefine.machineState.b_UseLYG;
            radiobtn1.Checked = MachineDataDefine.machineState.b_UseStation1;
            radiobtn2.Checked = MachineDataDefine.machineState.b_UseStation2;
            rbSignalMode.Checked = MachineDataDefine.machineState.b_SignalMode;
            cBox_Useimage.Checked = MachineDataDefine.machineState.b_UseSendPic;
            //启用CCDio监控
            checkBox3.Checked = MachineDataDefine.machineState.b_UseRecordCCDio;

            #region 自动备份参数显示 2022.02.21新增
            checkBox_AutoBackup.Checked = MachineDataDefine.AutoBackup.IsBackup;
            textBox_BackupPath.Text = MachineDataDefine.AutoBackup.BackupPath;
            textBox_BackupTime.Text = MachineDataDefine.AutoBackup.BackupTime.ToString();
            textBox_RemoveTime.Text = MachineDataDefine.AutoBackup.RemoveTime.ToString();
            #endregion

            //上传MES失败
            cBox_LoadMesErr.Checked = MachineDataDefine.machineState.UseUpLoadMesErr;
            txt_Continuousnum.Text = MachineDataDefine.machineState.ContinuousNum.ToString();
            txt_NGnumintime.Text = MachineDataDefine.machineState.NGNumInTime.ToString();
            txt_NGintime.Text = MachineDataDefine.machineState.NGNumTime.ToString();
            txtPLCPort.Value = MachineDataDefine.machineState.PLCServerPort;
            ChbIsConnectPLC.Checked = MachineDataDefine.machineState.isConnectPLC = true;
            dataGridView_CMD.Rows.Clear();
            cBoxNullRun.Checked = MachineDataDefine.machineState.b_UseNullRun;
            foreach (var item in MachineDataDefine.MachineCfgS.CMDLists)
            {
                dataGridView_CMD.Rows.Add(item.name, item.CMD);
            }
        }

        private void button11_Click(object sender, EventArgs e)
        {
            this.BeginInvoke(new Action(() =>
            {
                ConnectionControl.getSocketControl(EnumParam_ConnectionName.CCD).SendMsg("@,start," + "Check" + ",TEST" + DateTime.Now.ToString("HHmmss") + "," + "123" + ",#");
                Thread.Sleep(50);
                HardWareControl.getOutputIO(EnumParam_OutputIO.CCD相机触发拍照).SetIO(true);
                Thread.Sleep(50);
                HardWareControl.getOutputIO(EnumParam_OutputIO.CCD相机触发拍照).SetIO(false);
            }));
        }
    }
}