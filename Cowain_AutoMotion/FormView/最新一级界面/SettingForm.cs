using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Text;
using System.Linq;
using System.Windows.Forms;
using Cowain_Machine.Flow;
using Cowain_AutoMotion;
using Cowain;
using ReadAndWriteConfig;
using Cowain_AutoMotion.Flow;
using Cowain_AutoMotion.FormView._4弹窗;
using static Cowain_AutoMotion.SQLSugarHelper;
using System.Reflection;
using MotionBase;
using Chart;
using System.Linq.Expressions;
using Cowain_Machine;
using Cowain_AutoDispenser.FormView._4弹窗;
using System.IO;
using static Cowain_AutoMotion.Flow.Common.MySqlSQLSugar;
using Cowain_AutoMotion.Flow.Common;
using Cowain_AutoMotion.Flow.MySqlData;
using Cowain_AutoMotion.Flow._2Work;

namespace Cowain_Form.FormView
{


    public partial class SettingForm : Form
    {
        public SettingForm(clsMachine pM)
        {
            InitializeComponent();
            pMachine = pM;
            LoadForm();
        }

        #region 自定义变量

        public clsMachine pMachine;


        DataTable m_ParamTable = new DataTable();
        public enum enformList
        {
            None = 0,
            enRecipeForm,
            enTeachForm,
            enManulForm,
            enMax,
        };

        private Form[] pFormView = new Form[(int)(enformList.enMax)];

        #endregion

        #region 自定义方法
        /// <summary>
        /// 读取相关参数
        /// </summary>
        private void ReadParam()
        {
            if (MachineDataDefine.MachineCfgS == null)
            {
                MsgBoxHelper.DxMsgShowErr("读取配置信息失败！");
                return;
            }
            check_NoUseMesLogin.Checked = !MachineDataDefine.settingData.AccessControlWithMES;
            cmb_station.Items.Clear();
            foreach (var item in MachineDataDefine.settingData.GeneralConfig.ProdType)
            {
                cmb_Style.Items.Add(item);
            }
            cmb_Style.Text = MachineDataDefine.settingData.ProdType;
            //foreach (var item in MachineDataDefine.settingData.GeneralConfig.Line)
            //{
            //    cmb_line.Items.Add(item);
            //}
            cmb_line.Text = MachineDataDefine.settingData.Line;
            foreach (var item in MachineDataDefine.settingData.GeneralConfig.Station)
            {
                cmb_station.Items.Add(item);
            }
            cmb_station.Text = MachineDataDefine.settingData.Station;
            foreach (var item in MachineDataDefine.settingData.GeneralConfig.Site)
            {
                cmb_site.Items.Add(item);
            }
            cmb_site.Text= MachineDataDefine.settingData.Site;
            foreach (var item in MachineDataDefine.settingData.GeneralConfig.Machine)
            {
                spinEdit_qpl.Items.Add(item);
            }
            spinEdit_qpl.Text = MachineDataDefine.settingData.Machine;
            ////读取语言
            string lan = ConfigHelper.GetAppConfig("Paramter", "Language");
            foreach (var item in MachineDataDefine.settingData.GeneralConfig.Language)
            {
                cmb_language.Items.Add(item);
            }
            
            cmb_language.SelectedIndex = ConvertHelper.GetDef_Int(lan, 1) - 1;
            //#region Information


        }

        private void LoadForm()
        {
            //参数
            frm_Recipe fmRecipe =  frm_Recipe.GetInstance();
            fmRecipe.TopLevel = false;
            fmRecipe.Dock = DockStyle.Fill;
            fmRecipe.FormBorderStyle = FormBorderStyle.None;
            TabPage胶路参数.Controls.Add(fmRecipe);
            pFormView[(int)enformList.enRecipeForm] = fmRecipe;

            //设备参数
            frm_Teach fmTeach = new frm_Teach(ref pMachine);
            fmTeach.TopLevel = false;
            fmTeach.Dock = DockStyle.Fill;
            fmTeach.FormBorderStyle = FormBorderStyle.None;
            TabPage设备参数.Controls.Add(fmTeach);
            pFormView[(int)enformList.enTeachForm] = fmTeach;

            //手动
            frm_Manul fmManul = new frm_Manul(ref pMachine);
            fmManul.TopLevel = false;
            fmManul.Dock = DockStyle.Fill;
            fmManul.FormBorderStyle = FormBorderStyle.None;
            TabPage手动.Controls.Add(fmManul);
            pFormView[(int)enformList.enManulForm] = fmManul;
        }

        private void ShowUserButton(Sys_Define.enPasswordType enLoginType)
        {
            if (enLoginType == Sys_Define.enPasswordType.Operator ||
                enLoginType == Sys_Define.enPasswordType.UnLogin)
            {
                SetTabPageVisible(this.TabPage胶路参数, false);
                SetTabPageVisible(this.TabPage设备参数, false);
                SetTabPageVisible(this.TabPage手动, false);
                this.check_NoUseMesLogin.Visible = false;
            }
            else if (enLoginType == Sys_Define.enPasswordType.Eng)
            {
                SetTabPageVisible(this.TabPage胶路参数, true);
                SetTabPageVisible(this.TabPage设备参数, true);
                SetTabPageVisible(this.TabPage手动, true);
                this.check_NoUseMesLogin.Visible = false;
            }
            else if (enLoginType == Sys_Define.enPasswordType.MacEng) 
            {
                SetTabPageVisible(this.TabPage胶路参数, true);
                SetTabPageVisible(this.TabPage设备参数, true);
                SetTabPageVisible(this.TabPage手动, false);
                this.check_NoUseMesLogin.Visible = false;
            }
            else if (enLoginType == Sys_Define.enPasswordType.Maker)
            {
                SetTabPageVisible(this.TabPage胶路参数, true);
                SetTabPageVisible(this.TabPage设备参数, true);
                SetTabPageVisible(this.TabPage手动, true);
                this.check_NoUseMesLogin.Visible = true;
                this.check_NoUseMesLogin.Enabled = true;
            }
        }

        public void SetUserButton(Sys_Define.enPasswordType enLoginType)
        {
            ShowUserButton(enLoginType);
        }
        #endregion
        public static List<Control> control = new List<Control>(); //Login中所有控件
        private HashSet<string> addedItems = new HashSet<string>();
        private void SettingForm_Load(object sender, EventArgs e)
        {
            ReadParam();
            var listMotors = DBContext<PWD>.GetInstance().GetList(); //获取当前的数据表
            //  getControl(this.Controls);
            int Widths = 0, Heights = 0, Widths2 = 0, Heights2 = 0;
            control.Clear();
            getControl(this.Controls);
            for (int i = 0; i < control.Count; i++)
            {
                if (control[i] is Label)
                {
                    Widths = control[i].Width;
                    Heights = control[i].Height;
                    ((Label)control[i]).AutoEllipsis = true;
                }
                if (control[i] is CheckBox)
                {
                    Widths2 = control[i].Width;
                    Heights2 = control[i].Height;
                    ((CheckBox)control[i]).AutoEllipsis = true;
                }
                // }
                //将所有控件txt变成可转语言
                control[i].Text = JudgeLanguage.JudgeLag(control[i].Text);
                if (control[i] is Label)
                {
                    control[i].Width = Widths;
                    control[i].Height = Heights;
                    ((Label)control[i]).AutoSize = false;
                    ((Label)control[i]).AutoEllipsis = true;
                }
                if (control[i] is CheckBox)
                {
                    control[i].Width = Widths2;
                    control[i].Height = Heights2;
                    ((CheckBox)control[i]).AutoSize = false;
                    ((CheckBox)control[i]).AutoEllipsis = true;
                }
                else if (control[i] is Button)
                {
                    ((Button)control[i]).AutoEllipsis = true;
                }

            }
            for (int i = 0; i < MachineDataDefine.controlSettingForm.Count; i++)
            {
                MachineDataDefine.controlSettingForm[i].Text = JudgeLanguage.JudgeLag(MachineDataDefine.controlSettingForm[i].Text);
            }
        }

        private void xtraTabControlMain_SelectedPageChanged(object sender, EventArgs e)
        {
            int selectIndex = GetSelectedPageIndex();
            if (selectIndex == 0)
            {
                return;
            }
            for (int i = 0; i < (int)enformList.enMax; i++)
            {
                if (pFormView[i] != null)
                {
                    pFormView[i].Hide();
                }
            }
            if (selectIndex >= 0 && selectIndex < pFormView.Length && pFormView[selectIndex] != null)
            {
                pFormView[selectIndex].Show();
            }
        }

        /// <summary>
        /// 标准 TabControl 不支持 PageVisible，隐藏页时从集合移除，显示时按原索引插回。
        /// </summary>
        private void SetTabPageVisible(TabPage page, bool visible)
        {
            if (visible)
            {
                if (!xtraTabControlMain.TabPages.Contains(page))
                {
                    int index = GetTabPageIndex(page);
                    if (index >= xtraTabControlMain.TabPages.Count)
                    {
                        xtraTabControlMain.TabPages.Add(page);
                    }
                    else
                    {
                        xtraTabControlMain.TabPages.Insert(index, page);
                    }
                }
            }
            else
            {
                xtraTabControlMain.TabPages.Remove(page);
            }
        }

        private int GetTabPageIndex(TabPage page)
        {
            if (page == TabPage胶路参数)
            {
                return 1;
            }
            if (page == TabPage设备参数)
            {
                return 2;
            }
            if (page == TabPage手动)
            {
                return 3;
            }
            return xtraTabControlMain.TabPages.Count;
        }

        private int GetSelectedPageIndex()
        {
            TabPage page = xtraTabControlMain.SelectedTab;
            if (page == xtraTabPage信息配置)
            {
                return 0;
            }
            if (page == TabPage胶路参数)
            {
                return 1;
            }
            if (page == TabPage设备参数)
            {
                return 2;
            }
            if (page == TabPage手动)
            {
                return 3;
            }
            return 0;
        }

        #region 用户管理




        /// <summary>
        /// list泛型转dataTable
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="list"></param>
        /// <returns></returns>
        public DataTable ListToTable<T>(IList<T> list) where T : class, new()
        {
            if (list == null) return null;
            Type type = typeof(T);
            DataTable dt = new DataTable();

            PropertyInfo[] properties = Array.FindAll(type.GetProperties(), p => p.CanRead);//判断此属性是否有Getter
            Array.ForEach(properties, prop => { dt.Columns.Add(prop.Name, prop.PropertyType); });//添加到列
            foreach (T t in list)
            {
                DataRow row = dt.NewRow();
                Array.ForEach(properties, prop =>
                {
                    if (prop.PropertyType.FullName == "System.String")
                    {
                        row[prop.Name] = ConvertHelper.GetDef_Str(prop.GetValue(t, null)).Trim();

                    }
                    else
                    {
                        row[prop.Name] = prop.GetValue(t, null);
                    }

                });//添加到行
                dt.Rows.Add(row);
            }
            return dt;
        }

        /// <summary>
        /// dataTable转lsit泛型
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="dt"></param>
        /// <returns></returns>
        public IList<T> TableToList<T>(DataTable dt) where T : class, new()
        {

            IList<T> ts = new List<T>();// 定义集合
            Type type = typeof(T);// 获得此模型的类型
            string tempName = "";
            foreach (DataRow dr in dt.Rows)
            {
                T t = new T();
                // 获得此模型的公共属性
                PropertyInfo[] propertys = t.GetType().GetProperties();
                foreach (PropertyInfo pi in propertys)
                {
                    tempName = pi.Name;
                    if (dt.Columns.Contains(tempName))// 检查DataTable是否包含此列
                    {
                        if (!pi.CanWrite) continue;// 判断此属性是否有Setter

                        object value = dr[tempName];
                        if (value != DBNull.Value)
                            pi.SetValue(t, value, null);
                    }
                }
                ts.Add(t);
            }

            return ts;

        }


        /// <summary>
        /// 增加按钮click事件
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>






        #endregion

        #region 信息配置
        /// <summary>
        /// 保存general信息按钮click事件
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void btn_saveGeneral_Click(object sender, EventArgs e)
        {
            //if (MsgBoxHelper.DxMsgShowQues("确定要保存数据？") == DialogResult.Yes)
            //{
            #region 三国语言
            if (cmb_language.Text == "简体中文")
            {
                if (MachineDataDefine.LanguageStyle != 1)
                {
                    for (int i = 0; i < MachineDataDefine.FormVisibled.Length; i++)
                        MachineDataDefine.FormVisibled[i] = false;
                    MachineDataDefine.LanguageStyle = 1;
                    GetLanguage.LanguageNumber = "1";


                }
                ConfigHelper.UpdateAppConfig("Paramter", "Language", "1");
            }
            else if (cmb_language.Text == "English")
            {
                if (MachineDataDefine.LanguageStyle != 2)
                {
                    for (int i = 0; i < MachineDataDefine.FormVisibled.Length; i++)
                        MachineDataDefine.FormVisibled[i] = false;
                    MachineDataDefine.LanguageStyle = 2;
                    GetLanguage.LanguageNumber = "2";
                }
                ConfigHelper.UpdateAppConfig("Paramter", "Language", "2");
            }
            else
            {
                if (MachineDataDefine.LanguageStyle != 3)
                {
                    for (int i = 0; i < MachineDataDefine.FormVisibled.Length; i++)
                        MachineDataDefine.FormVisibled[i] = false;
                    MachineDataDefine.LanguageStyle = 3;
                    GetLanguage.LanguageNumber = "3";
                }
                ConfigHelper.UpdateAppConfig("Paramter", "Language", "3");
            }
            getControl(this.Controls);
            for (int i = 0; i < MachineDataDefine.controlSettingForm.Count; i++)
            {
                MachineDataDefine.controlSettingForm[i].Text = JudgeLanguage.JudgeLag(MachineDataDefine.controlSettingForm[i].Text);
            }
            MessageBox.Show(JudgeLanguage.JudgeLag("切换语言成功"));
            #endregion
            MachineDataDefine.settingData.AccessControlWithMES = !check_NoUseMesLogin.Checked;
            //MachineDataDefine.MachineCfgS.MachineFactoryEumn = (MachineFactory)cmb_site.SelectedIndex;
            MachineDataDefine.settingData.Site = cmb_site.SelectedItem.ToString();
            //MachineDataDefine.MachineCfgS.Line = cmb_line.SelectedItem.ToString();
            MachineDataDefine.settingData.Line = cmb_line.Text.ToString();
            MachineDataDefine.settingData.ProdType = cmb_Style.SelectedItem.ToString();
            //MachineDataDefine.MachineCfgS.StrStationName = cmb_station.SelectedItem.ToString();
            MachineDataDefine.settingData.Station = cmb_station.SelectedItem.ToString();
            //MachineDataDefine.MachineCfgS.QPL = ConvertHelper.GetDef_Int(spinEdit_qpl.EditValue);
            MachineDataDefine.settingData.Machine = spinEdit_qpl.SelectedItem.ToString();
            MachineDataDefine.settingData.Language = cmb_language.SelectedItem.ToString();

            MachineDataDefine.MachineCfgS.WriteParams(MachineDataDefine.MachineCfgS);   //保存到这个位置
            if (MachineDataDefine.settingData.ProdType == "E-SKU")
            {
                MachineDataDefine.HardwareCfg.MaterialTypeEnum = MaterialType.E_SKU;
            }
            else if (MachineDataDefine.settingData.ProdType == "M-SKU")
            {
                MachineDataDefine.HardwareCfg.MaterialTypeEnum = MaterialType.M_SKU;
            }
            else if (MachineDataDefine.settingData.ProdType == "Normal(E/M)")
            {
                MachineDataDefine.HardwareCfg.MaterialTypeEnum = MaterialType.Normal;
            }
            else
            {
                MachineDataDefine.HardwareCfg.MaterialTypeEnum = MaterialType.Common;
            }
            int index = cmb_language.SelectedIndex;
            ConfigHelper.UpdateAppConfig("Paramter", "Language", (index + 1).ToString());
            MachineDataDefine.settingData.WriteParams(MachineDataDefine.settingData);
            //MsgBoxHelper.DxMsgShowInfo("数据保存成功！");
            //}
        }
        #endregion


        public string GetLevel(string str)
        {
            string re;
            if (str.Contains("Maker"))
            {
                re = "Level3";
            }
            else if (str.Contains("Eng"))
            {
                re = "Level2";
            }
            else
            {
                re = "Level1";
            }
            return re;
        }

        private void btnAsync_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFile = new OpenFileDialog();
            //SaveFileDialog saveFile = new SaveFileDialog();
            openFile.InitialDirectory = @"D:\";//打开初始目录
            openFile.Title = "选择保存文件";
            openFile.Filter = "mdb files (*.mdb)|*.mdb|All files (*.*)|";//过滤条件
            openFile.FilterIndex = 1;//获取第二个过滤条件开始的文件拓展名
            openFile.FileName = "";//默认保存名称
            if (openFile.ShowDialog() == DialogResult.OK)
            {
                //读取目标文件用户信息
                var listMotors = DBContext<PWD>.GetInstance(openFile.FileName).GetList();

                if (listMotors.Count > 0)
                {
                    Expression<Func<PWD, bool>> cd = null;
                    bool result = DBContext<PWD>.GetInstance().Delete(cd = f => f.ID > 0);

                    //开始插入数据
                    foreach (PWD item in listMotors)
                    {
                        //if (item.CName.Trim() == selectedConditionStr)
                        //{
                        //    oneRowInfor.Add(item);
                        //}
                        if (item.CardID == null)
                        {
                            item.CardID = "";
                        }
                        if (item.UserID == null)
                        {
                            item.UserID = "";
                        }
                        DBContext<PWD>.GetInstance().Insert(item);
                    }
                }
            }
        }

        private void btn_Config_Click(object sender, EventArgs e)
        {

            frm_HardWare frm_HardWare = new frm_HardWare();
            if (frm_HardWare.ShowDialog() == DialogResult.OK)
            {

            }
        }

        private void cmb_language_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmb_language.SelectedIndex == 0)
            {
                lab语言.Text = "语言:";
                labSite.Text = "地点:";
                labLine.Text = "线号:";
                labStation.Text = "站别:";
                labMachine.Text = "设备号#:";
            }
            else if (cmb_language.SelectedIndex == 1)
            {
                lab语言.Text = "Language:";
                labSite.Text = "Site:";
                labLine.Text = "Line:";
                labStation.Text = "Station:";
                labMachine.Text = "Machine#:";
            }
            else
            {
                lab语言.Text = "Ngôn ngữ:";
                labSite.Text = "Địa điểm:";
                labLine.Text = "Đường dây số:";
                labStation.Text = "Đứng yên:";
                labMachine.Text = "Thiết bị #:";
            }
        }

        private void cmb_site_SelectedIndexChanged(object sender, EventArgs e)
        {
            //MsgBoxHelper.DxMsgShowInfo("切换地点到" + cmb_site.Text + "！");
        }

        private void btn_Config_MouseDown(object sender, MouseEventArgs e)
        {
            // MachineDataDefine.machineState.b_UseRemoteQualification = true;
        }

        private void btn_Config_MouseUp(object sender, MouseEventArgs e)
        {
            //MachineDataDefine.machineState.b_UseRemoteQualification = false;
        }
        private void getControl(Control.ControlCollection etc)
        {
            foreach (Control ct in etc)
            {
                try
                {
                    MachineDataDefine.controlSettingForm.Add(ct);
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