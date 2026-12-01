using Cowain_AutoMotion.UI;
using Cowain_AutoMotion.Machine;
using Cowain_AutoMotion.Mes;
using Cowain_AutoMotion.Infrastructure;
using Cowain_AutoMotion.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cowain_AutoMotion.Machine
{
  public  class ProductPoint
    {
        public string SN = "";
        public string UC = "";
        /// <summary>
        /// 开始时间
        /// </summary>
        public DateTime startTime = DateTime.Now;
        /// <summary>
        /// 扫码时间
        /// </summary>
        public DateTime scannerTime = DateTime.Now;
        /// <summary>
        /// 结束时间
        /// </summary>
        public DateTime endTime = new DateTime();
        /// <summary>
        /// 调整开始时间
        /// </summary>
        public DateTime alignmentStartTime = new DateTime();
        /// <summary>
        /// 调整结束时间
        /// </summary>
        public DateTime alignmentEndTime = new DateTime();
        /// <summary>
        /// CCD数据保存
        /// </summary>
        public string CCDInfo = "";
        /// <summary>
        /// 调整次数
        /// </summary>
        public string AlignmentTimes = "";
        /// <summary>
        /// 调整时间
        /// </summary>
        public string alignTimeOK = "";
        /// <summary>
        /// 第一次重调开始时间
        /// </summary>
        public DateTime firstStartTime = new DateTime();
        /// <summary>
        /// 第二次重调开始时间
        /// </summary>
        public DateTime secondStartTime = new DateTime();
        /// <summary>
        /// 第三次重调开始时间
        /// </summary>
        public DateTime thirdStartTime = new DateTime();
        /// <summary>
        /// 第一次重调结束时间
        /// </summary>
        public DateTime firstEndTime = new DateTime();
        /// <summary>
        /// 第二次重调结束时间
        /// </summary>
        public DateTime secondEndTime = new DateTime();
        /// <summary>
        /// 第三次重调结束时间
        /// </summary>
        public DateTime thirdEndTime = new DateTime();
        public double ct = 0;
        public string BIN = "N/A";
        public double output_ct = 0;
        public bool pass = true;
        public List<data> datas = new List<data>();
        /// <summary>
        /// 压缩包名称
        /// </summary>
        public string ZIPName = "";
        /// <summary>
        /// 压缩包全路径
        /// </summary>
        public string fullFileName = "";
    }
    public class data
    {
        public string test;
        public double value;
        public double lower_limit;
        public double upper_limit;
    }
}
