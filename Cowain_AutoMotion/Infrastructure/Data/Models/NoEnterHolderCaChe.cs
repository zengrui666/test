using Cowain_AutoMotion.UI;
using Cowain_AutoMotion.Machine;
using Cowain_AutoMotion.Mes;
using Cowain_AutoMotion.Infrastructure;
using Cowain_AutoMotion.Shared;
using SqlSugar;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cowain_AutoMotion.Infrastructure
{
    /// <summary>
    /// 未进站
    /// </summary>
    [SugarTable("NoEnterHolderCaChe")]//指定数据库中的表名，要对应数据库的表名，否则会出错
    public class NoEnterHolderCaChe
    {
        [SugarColumn(IsPrimaryKey = true, IsIdentity = false)]//指定主键和自动增长
        public string SN { get; set; }
        public string UCID { get; set; }
        public DateTime GlueTime { get; set; }
        public string SCUD { get; set; }
        public string Conveyor { get; set; }
    }
}
