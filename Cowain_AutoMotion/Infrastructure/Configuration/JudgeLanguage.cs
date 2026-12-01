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

namespace Cowain_AutoMotion.Infrastructure
{
    class JudgeLanguage
    {
        public static string JudgeLag(string str)
        {
            #region
            //string s=ConfigHelper.GetAppConfig("Paramter", "Language");
            //if ((ConfigHelper.GetAppConfig("Paramter", "Language")) == "3")
            //{
            //    str = ConfigHelper.GetAppConfig("Language", str, "VN");
            //}
            //else if ((ConfigHelper.GetAppConfig("Paramter", "Language")) == "2")
            //{
            //    str = ConfigHelper.GetAppConfig("Language", str, "UK");
            //}
            //else
            //{
            //    str = ConfigHelper.GetAppConfig("Language", str, "CN");
            //}
            #endregion
            str = GetLanguage.getLanguage(str);
            return str;
        }
    }
}
