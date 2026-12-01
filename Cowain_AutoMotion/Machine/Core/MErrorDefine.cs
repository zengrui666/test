using Cowain_AutoMotion.UI;
using Cowain_AutoMotion.Machine;
using Cowain_AutoMotion.Mes;
using Cowain_AutoMotion.Infrastructure;
using Cowain_AutoMotion.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Cowain_AutoMotion.Machine
{
    public class MErrorDefine
    {
        // 50000 以後--> 自訂Error
        public enum MErrorCode
        {
            無異常 = 0,
            //---------------------------
            CCD复检异常 = 2001,
            CCD获取数据异常,
            相机连接失败,
            调整位置超出设定范围,
            相机加速器掉线,
            载具获取产品SN失败,
            载具获取产品SN类型失败,
            UOP检查异常,
            MES上传参数信息失败,
            MES上传BOM失败,
            MES检查追溯信息失败,
            压缩图片不存在,
            MES上传图片失败,
            超时数据上传MES,
            MES上传超时时间失败,
            产品未过站,
            提交过站失败,
            PDCA上传失败,
            软件版本与MES要求使用的版本不符合,
            MES工站名与PDCA不匹配,
            MES通讯失败,
            HIVE通讯失败,
            PDCA主机通讯失败,
            外流道PLC连接失败,
            回原警告,
            设备启动失败,
            连续3次NG报警,
            文件加载失败,
            外部流道气缸报警,
            外部流道安全报警,
            外部流道传感器报警,
            外部流道报警信号异常,
            载具放置不到位,
            安全门打开,
            急停,
            手动宕机=90099,
            中间流道异常 = 90100,
        }
    }
}
