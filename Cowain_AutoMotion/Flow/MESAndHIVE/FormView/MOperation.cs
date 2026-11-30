using DevExpress.XtraWaitForm;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Cowain_AutoDispenser.MESAndHIVE
{
    /// <summary>
    /// 手动操作界面
    /// </summary>
    public partial class MOperation : Form
    {
        private static MOperation thisForm;

        /// <summary>
        /// 单例模式(同时只允许打开一个窗口)
        /// </summary>
        /// <param name="isActive">是否触发窗体</param>
        public static MOperation GetInstance(bool isActive = true)
        {
            //是否自动创建 不自动创建时
            if (thisForm == null || thisForm.IsDisposed)
            {
                //窗口首次打开 或者 被关闭后再次打开
                thisForm = new MOperation();
            }
            else
            {
                if (isActive)
                {
                    //窗体设置焦点
                    thisForm.Activate();
                    //正常显示窗体
                    thisForm.WindowState = FormWindowState.Normal;
                }
            }
            return thisForm;
        }

        /// <summary>
        /// 窗体初始化
        /// </summary>
        public MOperation()
        {
            InitializeComponent();

            //初始化委托
            delegate_delKeyValue = delegate_DelKeyValue;
            delegate_updataRequestInfo = delegate_UpdataRequestInfo;
        }

        /// <summary>
        /// 窗体初始化
        /// </summary>
        private void MOperation_Load(object sender, EventArgs e)
        {
            try
            {
                //1 初始化TreeView控件内容
                TreeNode rootNode = treeView1.Nodes.Add("RequestConfig");

                String tempPath = System.Environment.CurrentDirectory;
                //string startPath = tempPath.Replace("\\Cowain_AutoMotion\\bin\\x64\\Debug", "\\DataBaseData\\RequestConfig");

                string startPath = tempPath.Replace("\\Cowain_AutoMotion\\bin\\x64\\Debug", "\\RequestConfig");

                LoadFolderToTree(startPath, rootNode);
                treeView1.ExpandAll();
            }
            catch (Exception ex)
            {
                MessageBox.Show("初始化配置异常:" + ex.Message);
            }

            //初始化建立5个键值对控件
            for (int i = 0; i < 5; i++)
            {
                button2_Click(null, null);
            }

        }

        #region 属性

        //控件数量,作为创建的自定义键值对控件ID
        public int controlCount = 0;
        //当前选中的请求
        public RequestInfo selectRequestInfo = null;

        #endregion

        #region 委托

        /// <summary>
        /// 定义委托
        /// 删除控件
        /// </summary>
        /// <param name="id">控件ID</param>
        public delegate void Delegate_DelKeyValue(int id);
        public Delegate_DelKeyValue delegate_delKeyValue;
        public void delegate_DelKeyValue(int id)
        {
            foreach (Control item in flowLayoutPanel1.Controls)
            {
                if (id == ((DicControl)item).id)
                {
                    flowLayoutPanel1.Controls.Remove(item);
                    return;
                }
            }
        }

        /// <summary>
        /// 定义委托
        /// 更新请求信息
        /// </summary>
        public delegate void Delegate_UpdataRequestInfo();
        public Delegate_UpdataRequestInfo delegate_updataRequestInfo;
        public void delegate_UpdataRequestInfo()
        {
            richTextBox3.Text = "";
            richTextBox2.Text = "";

            if (selectRequestInfo.isSuccess())
            {
                richTextBox3.Text = "请求成功!";
                richTextBox2.Text = selectRequestInfo.returnData;
            }
            else
            {
                richTextBox3.Text = selectRequestInfo.errorInfo;
            }

            //禁用请求按钮
            button4.Enabled = true;
        }

        #endregion

        /// <summary>
        /// 初始化TreeView内容
        /// </summary>
        /// <param name="path">文件夹路径</param>
        /// <param name="treeNode">节点</param>
        public void LoadFolderToTree(string path, TreeNode treeNode)
        {
            DirectoryInfo directoryInfo = new DirectoryInfo(path);
            foreach (DirectoryInfo subDir in directoryInfo.GetDirectories())
            {
                TreeNode node = treeNode.Nodes.Add(subDir.Name);
                LoadFolderToTree(subDir.FullName, node);
            }

            foreach (FileInfo file in directoryInfo.GetFiles())
            {
                treeNode.Nodes.Add(file.FullName, file.Name.Split('.')[0].Trim());
            }
        }

        /// <summary>
        /// 加载请求信息
        /// </summary>
        private void button1_Click(object sender, EventArgs e)
        {
            selectRequestInfo = FileTool.LoadARequestConfig(treeView1.SelectedNode.Name);
            if (selectRequestInfo == null)
            {
                MessageBox.Show("文件格式异常!");
                return;
            }
            //更新内容
            label2.Text = "请求名：   " + selectRequestInfo.name;
            textBox1.Text = selectRequestInfo.url;
            richTextBox1.Text = selectRequestInfo.dataStr;

            //可视化优化内容
            richTextBox1.Text = richTextBox1.Text.Replace("{", "\r\n{\r\n");
            richTextBox1.Text = richTextBox1.Text.Replace("}", "\r\n}\r\n");
            richTextBox1.Text = richTextBox1.Text.Replace(",", ",\r\n");
            richTextBox1.Text = richTextBox1.Text.Trim();
        }

        /// <summary>
        /// 增加键值对控件
        /// </summary>
        private void button2_Click(object sender, EventArgs e)
        {
            controlCount++;
            //追加控件
            flowLayoutPanel1.Controls.Add(new DicControl(controlCount));
        }

        /// <summary>
        /// 替换数据
        /// </summary>
        private void button3_Click(object sender, EventArgs e)
        {
            foreach (Control item in flowLayoutPanel1.Controls)
            {
                string key = ((DicControl)item).Key();
                string value = ((DicControl)item).Value();
                if (key != "" && value != "")
                    richTextBox1.Text = richTextBox1.Text.Replace(key, value);
            }

        }

        /// <summary>
        /// 选择文件
        /// </summary>
        private void button5_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();
            openFileDialog.Filter = "所有文件 (*.*)|*.*";
            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                // 处理文件路径，例如显示在文本框中或进行其他操作
                textBox2.Text = openFileDialog.FileName;
            }
        }

        /// <summary>
        /// 选择请求类型
        /// </summary>
        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (((System.Windows.Forms.ComboBox)sender).Text == "FormData 适用HIVEData上传图片")
            {
                button5.Enabled = true;
            }
            else
            {
                button5.Enabled = false;
            }
        }

        /// <summary>
        /// 发送请求
        /// </summary>
        private void button4_Click(object sender, EventArgs e)
        {
            if (selectRequestInfo == null)
                return;

            //禁用请求按钮
            button4.Enabled = false;

            //组合字典替换参数
            Dictionary<string, string> keyValuePairs = new Dictionary<string, string>();

            foreach (Control item in flowLayoutPanel1.Controls)
            {
                string key = ((DicControl)item).Key();
                string value = ((DicControl)item).Value();
                if (key != "" && value != "")
                    keyValuePairs.Add(key, value);
            }
            //传递格式化字典
            selectRequestInfo.parameters = keyValuePairs;

            string selectText = comboBox1.Text;
            string filePath = textBox2.Text;

            Task.Run(() =>
            {
                if (selectText == "application/json 适用ICTMES请求")
                {
                    selectRequestInfo = RequestTool.SendPostRequestByJson(selectRequestInfo, richTextBox1.Text.Trim());
                }
                else if (selectText == "application/json 适用ICTMES上传图片")
                {
                    selectRequestInfo = RequestTool.SendPostRequestByJsonFile(selectRequestInfo, richTextBox1.Text.Trim());
                }
                else if (selectText == "application/x-www-form-urlencoded 适用GTKMES请求")
                {
                    selectRequestInfo = RequestTool.SendPostRequestByURL(selectRequestInfo, richTextBox1.Text.Trim());
                }
                else if (selectText == "FormData 适用HIVEData上传图片")
                {
                    List<string> filePaths = new List<string>();
                    if (filePath != "")
                        filePaths.Add(filePath);
                    selectRequestInfo = RequestTool.SendPostRequestByHiveData(selectRequestInfo, filePaths, richTextBox1.Text.Trim());
                }
                else if (selectText == "multipart/form-data 适用HIVE请求")
                {
                    selectRequestInfo = RequestTool.SendPostRequestByMultipart(selectRequestInfo, richTextBox1.Text.Trim());
                }

                //调用委托反馈请求信息
                this.BeginInvoke(this.delegate_updataRequestInfo);
            });
        }
    }
}
