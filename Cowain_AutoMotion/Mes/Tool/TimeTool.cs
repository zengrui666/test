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

namespace Cowain_AutoMotion.Mes
{
    /// <summary>
    /// 时间工具类
    /// </summary>
    public class TimeTool
    {

        /// <summary>
        /// 获取用HIVE的时间格式
        /// </summary>
        /// <returns></returns>
        public static string GetHIVETimeFormat()
        {
            //("+" + TimeZoneInfo.Local.BaseUtcOffset.ToString().Substring(0, 5).Replace(":", ""))  获取本机时区 +0800  或者 +0700
            return "yyyy-MM-ddTHH:mm:ss.fff" + ("+" + TimeZoneInfo.Local.BaseUtcOffset.ToString().Substring(0, 5).Replace(":", ""));
        }

    }
}
