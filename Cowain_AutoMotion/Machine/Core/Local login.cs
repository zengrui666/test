using Cowain_AutoMotion.UI;
using Cowain_AutoMotion.Machine;
using Cowain_AutoMotion.Mes;
using Cowain_AutoMotion.Infrastructure;
using Cowain_AutoMotion.Shared;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Cowain_AutoMotion.Machine
{

    public class Local_login
    {
        public static CardInfo info = new CardInfo();
        public static CSVReader csvread = new CSVReader();

    }
    public class CardInfo
    {
        /// <summary>
        /// 站点
        /// </summary>
        public string Site { get; set; }
        /// <summary>
        /// 专案名称
        /// </summary>
        public string Project { get; set; }
        /// <summary>
        /// 工作站名称
        /// </summary>
        public string Vendor_Name { get; set; }
        /// <summary>
        /// 用户名
        /// </summary>
        public string Name { get; set; }
        /// <summary>
        /// 访问权限
        /// </summary>
        public string Access_Level { get; set; }
        /// <summary>
        /// 软件类型
        /// </summary>
        public string Station_ID { get; set; }
        /// <summary>
        /// ID卡号
        /// </summary>
        public string Card_UID { get; set; }
        /// <summary>
        /// 功能单位
        /// </summary>
        public string Function { get; set; }
    }
    public class CSVReader
    {
        public CardInfo GetCardInfo(string cardNumber)
        {
            string filename = Application.StartupPath.Replace(@"Cowain_AutoMotion\bin\x64\Debug", @"DataBaseData\UserData.csv");
            List<CardInfo> cardInfos = ParseCsv(filename);
            //return cardInfos.FirstOrDefault(info => info.Card_UID == cardNumber&& info.Station_ID == MachineDataDefine.MachineCfgS.StrStationName);
            return cardInfos.FirstOrDefault(info => info.Card_UID == cardNumber && info.Station_ID == MachineDataDefine.settingData.Station);
        }

        private List<CardInfo> ParseCsv(string filePath)
        {
            List<CardInfo> cardInfos = new List<CardInfo>();
            try
            {

                Encoding encoding = Encoding.Default;

                //string[] lines = File.ReadAllLines(filePath);
                //using (StreamReader reader = new StreamReader(filePath, encoding))
                //{
                //   // reader.ReadLine();
                //    while(!reader.EndOfStream)
                //    {
                //        lines = reader.ReadLine().Split(',');
                //    }
                //}
                string[] lines = File.ReadAllLines(filePath, encoding);
                foreach (var line in lines.Skip(1)) // Skip header row
                {
                    var values = line.Split(',');
                    cardInfos.Add(new CardInfo
                    {

                        Site = values[0],
                        Project = values[1],
                        Vendor_Name = values[2],
                        Name = values[3],
                        Access_Level = values[4],
                        Station_ID = values[7],
                        Card_UID = values[5],
                        Function = values[6]
                    });
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error parsing CSV file: " + ex.Message);
            }
            return cardInfos;
        }
        /// <summary>
        /// 获取文件夹下最新CSV文件
        /// </summary>
        /// <param name="folderPath"></param>
        /// <returns></returns>
        private string LoadLatestCsvFileToDataGridView(string folderPath)
        {
            // 获取所有CSV文件
            var csvFiles = Directory.GetFiles(folderPath, "*.csv");

            // 排序文件，使最新的文件位于最前
            var latestFile = csvFiles.OrderByDescending(f => File.GetLastWriteTime(f)).FirstOrDefault();

            // 检查是否找到文件
            if (latestFile != null)
            {
                // 加载CSV文件到dataGridView1
                // dataGridView1.DataSource = System.Data.SqlClient.SqlFileStream.ConvertToDataTable(latestFile);
                //return latestFile;
            }
            return latestFile;
        }
        // }
    }
}
