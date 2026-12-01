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
using static Cowain_AutoMotion.Mes.ICTMESFlow;
using static Cowain_AutoMotion.Mes.MESAndHIVEType;

namespace Cowain_AutoMotion.Mes
{
    /// <summary>
    /// MES流程接口类
    /// </summary>
    public interface IMESFlow
    {
        /// <summary>
        /// 启动生产前MES步骤
        /// 扫码后开始执行本步骤
        /// </summary>
        /// <param name="step">运行阶段</param>
        /// <param name="parameters">参数集合</param>
        void Action(运行阶段 step,Dictionary<string, string> parameters);

        /// <summary>
        /// 检查生产前MES步骤是否运行完成
        /// 扫码后开始执行本步骤
        /// </summary>
        /// <param name="step">运行阶段</param>
        /// <returns>false 运行中 true 空闲</returns>
        bool IsIdle(运行阶段 step);

        /// <summary>
        /// 获取MES流程返回结果
        /// 需要结合IsIdle方法使用
        /// 只拿一次,没有拿到就返回null
        /// </summary>
        /// <param name="step">运行阶段</param>
        /// <returns>MES流程结果类 null代表无结果</returns>
        MESFlowResult GetMESFlowResult(运行阶段 step);

        /// <summary>
        /// 阻塞方式,持续等待获取运行阶段结果,直至超时
        /// 获取MES流程返回结果
        /// </summary>
        /// <param name="step">运行阶段</param>
        /// <param name="outTime">超时时间,单位毫秒</param>
        /// <returns>MES流程结果类 null代表无结果</returns>
        MESFlowResult GetMESFlowResult(运行阶段 step,int outTime);
    }

    /// <summary>
    /// 类型
    /// </summary>
    public struct MESAndHIVEType
    {
        //所有单独API请求 及 API流程都补充在此枚举中
        public enum 运行阶段
        {
            生产前MES流程,
            生产后MES流程,
            HIVEState上传MES流程,

            PDCA_上传图片流程,
            PDCA_读内码流程,

            HIVE_上传MachineData,
            HIVE_上传MachineData_LAD,
            HIVE_上传MachineState1_3,
            HIVE_上传MachineState4_5,
            HIVE_上传ErrorData,
            HIVE_上传首次定位成功,
            HIVE_上传CCD静态数据,
            HIVE_上传CCD动态数据,
            HIVE_上传镭射数据,

            Merge_UC获取SN,
            Merge_串机上传机台状态,
            Merge_Wip,
            Merge_获取其他机台状态,
            Merge_检查产品SN类型,
            Merge_UOP产品SN,
            Merge_二次UOP产品SN,
            Merge_Bobcat检查产品UOP,
            Merge_上传MES数据,
            Merge_提交过站,
            Merge_哈希值上传MES,
            Merge_哈希值MESCheck,
            Merge_设备点检上传MES,
            Merge_MES上传图片,

            Merge_获取MES令牌,
            Merge_获取产品定位信息,
            Merge_上传首次定位成功,
            Merge_上传首次定位失败,
            Merge_上传MachineState数据至MES,
            Merge_登录系统,
            Merge_登录系统2,
            Merge_获取胶阀SN,
            Merge_获取喷嘴健康信息,
            Merge_获取胶阀使用信息,
            Merge_绑定胶阀与喷嘴,
            Merge_上传MES网IP,
            //GTK MES
            Merge_MES登录,
            检查追溯,
            Merge_资质管控,
            Merge_NG载具上传,
            Merge_MES检测前站开始时间
        }

        //定义结构体,方便调用时获取对应枚举
        public struct MES
        {
            public struct 流程
            {
                public const 运行阶段 生产前 = 运行阶段.生产前MES流程;
                public const 运行阶段 生产后 = 运行阶段.生产后MES流程;
                public const 运行阶段 HIVEState上传MES流程 = 运行阶段.HIVEState上传MES流程;
            }

            public struct 方法
            {
                public const 运行阶段 UC获取SN = 运行阶段.Merge_UC获取SN;
                public const 运行阶段 串机上传机台状态 = 运行阶段.Merge_串机上传机台状态;
                public const 运行阶段 获取Wip数量 = 运行阶段.Merge_Wip;
                public const 运行阶段 获取其他机台状态 = 运行阶段.Merge_获取其他机台状态;
                public const 运行阶段 检查产品类型 = 运行阶段.Merge_检查产品SN类型;
                public const 运行阶段 UOP产品SN = 运行阶段.Merge_UOP产品SN;
                public const 运行阶段 二次UOP产品SN = 运行阶段.Merge_二次UOP产品SN;
                public const 运行阶段 Bobcat检查产品UOP = 运行阶段.Merge_Bobcat检查产品UOP;
                public const 运行阶段 上传MES数据 = 运行阶段.Merge_上传MES数据;
                public const 运行阶段 提交过站 = 运行阶段.Merge_提交过站;
                public const 运行阶段 NG载具上传 = 运行阶段.Merge_NG载具上传;
                public const 运行阶段 哈希值上传MES = 运行阶段.Merge_哈希值上传MES;
                public const 运行阶段 哈希值MESCheck = 运行阶段.Merge_哈希值MESCheck;
                public const 运行阶段 设备点检上传MES = 运行阶段.Merge_设备点检上传MES;
                public const 运行阶段 MES上传图片 = 运行阶段.Merge_MES上传图片;
                public const 运行阶段 检测前站开始时间 = 运行阶段.Merge_MES检测前站开始时间;

                public const 运行阶段 获取MES令牌 = 运行阶段.Merge_获取MES令牌;
                public const 运行阶段 获取产品定位信息 = 运行阶段.Merge_获取产品定位信息;
                public const 运行阶段 上传首次定位成功 = 运行阶段.Merge_上传首次定位成功;
                public const 运行阶段 上传首次定位失败 = 运行阶段.Merge_上传首次定位失败;
                public const 运行阶段 上传MachineState数据至MES = 运行阶段.Merge_上传MachineState数据至MES;
                public const 运行阶段 登录系统 = 运行阶段.Merge_登录系统;
                public const 运行阶段 Merge_登录系统2 = 运行阶段.Merge_登录系统2;
                public const 运行阶段 获取胶阀SN = 运行阶段.Merge_获取胶阀SN;
                public const 运行阶段 获取喷嘴健康信息 = 运行阶段.Merge_获取喷嘴健康信息;
                public const 运行阶段 获取胶阀使用信息 = 运行阶段.Merge_获取胶阀使用信息;
                public const 运行阶段 绑定胶阀与喷嘴 = 运行阶段.Merge_绑定胶阀与喷嘴;
                public const 运行阶段 上传MES网IP = 运行阶段.Merge_上传MES网IP;
                //GTK MES
                public const 运行阶段 检查追溯 = 运行阶段.检查追溯;
                public const 运行阶段 资质管控 = 运行阶段.Merge_资质管控;
            }
        }

        public struct PDCA
        {
            public struct 流程
            {
                public const 运行阶段 上传图片 = 运行阶段.PDCA_上传图片流程;
                public const 运行阶段 读内码流程 = 运行阶段.PDCA_读内码流程;
            }
        }

        public struct HIVE
        {
            public struct 方法
            {
                public const 运行阶段 上传MachineData = 运行阶段.HIVE_上传MachineData;
                public const 运行阶段 上传MachineState1_3 = 运行阶段.HIVE_上传MachineState1_3;
                public const 运行阶段 上传MachineState4_5 = 运行阶段.HIVE_上传MachineState4_5;
                public const 运行阶段 上传ErrorData = 运行阶段.HIVE_上传ErrorData;
                public const 运行阶段 上传首次定位成功 = 运行阶段.HIVE_上传首次定位成功;
                public const 运行阶段 上传CCD静态数据 = 运行阶段.HIVE_上传CCD静态数据;
                public const 运行阶段 上传CCD动态数据 = 运行阶段.HIVE_上传CCD动态数据;
                public const 运行阶段 上传镭射数据 = 运行阶段.HIVE_上传镭射数据;
            }
        }
    }
}
