using System;
using System.Diagnostics;
using System.Threading;
using Inovance.InoMotionCotrollerShop.InoServiceContract.EtherCATConfigApi;

namespace MotionBase
{
    /// <summary>
    /// 汇川（Inovance）EtherCAT 轴卡驱动。
    ///
    /// 职责：
    /// - 打开/关闭控制卡句柄；
    /// - 下载 deviceconfig.xml / systemconfig.xml；
    /// - 扫描 EtherCAT 总线，等待主站进入 OP；
    /// - 记录最后一次初始化失败阶段和返回码，供上层显示。
    ///
    /// 注意：
    /// - 卡句柄保存在静态 Sys_Define.m_cardHandle；
    /// - m_bisOpenCard 是静态状态，一个进程内通常只由第一个实例真正开卡；
    /// - 开卡/关卡使用 OpenLock 串行化，避免多实例并发操作句柄。
    /// </summary>
    public class DrvECatCard : DrvCard
    {
        /// <summary>
        /// 创建轴卡对象，但不自动开卡。
        /// </summary>
        public DrvECatCard(Base parent, String strEName, String strCName, ushort CardNumberID, int ErrCodeBase)
            : base(parent, strEName, strCName, ErrCodeBase)
        {
            nCardNumberID = CardNumberID;
            m_strEName = strEName;
            m_strCName = strCName;

            for (int i = 0; i < 16; i++)
            {
                gCardNoList[i] = 99;
            }

            m_bisOpen = false;
        }

        /// <summary>
        /// 创建轴卡对象；bOpenCard=true 时构造后立即 OpenCard()。
        /// </summary>
        public DrvECatCard(Base parent, String strEName, String strCName, ushort CardNumberID, bool bOpenCard, int ErrCodeBase)
            : base(parent, strEName, strCName, ErrCodeBase)
        {
            nCardNumberID = CardNumberID;
            m_strEName = strEName;
            m_strCName = strCName;

            for (int i = 0; i < 16; i++)
            {
                gCardNoList[i] = 99;
            }

            m_bisOpen = false;
            if (bOpenCard)
            {
                OpenCard();
            }
        }

        /// <summary>析构时尝试关闭卡，避免句柄泄漏。</summary>
        ~DrvECatCard()
        {
            CloseCard();
        }

        /// <summary>全局卡状态：true 表示卡已打开并初始化成功。</summary>
        static bool m_bisOpenCard = false;

        /// <summary>历史字段：检测到的卡数量，当前未使用。</summary>
        static ushort m_existcard = 0;

        /// <summary>卡序号，第一张卡为 0。</summary>
        ushort nCardNumberID;

        /// <summary>历史/预留字段，当前未使用。</summary>
        ushort rc;

        /// <summary>卡号，供 GetCardNo() 返回。</summary>
        ushort gCardNo = 0;

        /// <summary>卡号列表，默认 99 表示未开卡，预留给多卡场景。</summary>
        ushort[] gCardNoList = new ushort[16];

        /// <summary>实例级开卡标记；实际状态以静态 m_bisOpenCard 为准。</summary>
        protected bool m_bisOpen;

        /// <summary>开卡/关卡串行锁。</summary>
        private static readonly object OpenLock = new object();

        /// <summary>最后一次初始化失败的阶段名称。</summary>
        public static string LastErrorStage { get; private set; } = "";

        /// <summary>最后一次初始化失败的 ImcApi 返回码。</summary>
        public static uint LastErrorCode { get; private set; }

        /// <summary>最后一次初始化失败的完整说明。</summary>
        public static string LastErrorMessage { get; private set; } = "";

        /// <summary>控制卡是否处于打开/初始化成功状态。</summary>
        public bool CardisOpen()
        {
            return m_bisOpenCard;
        }

        /// <summary>
        /// 打开控制卡并完成初始化。
        ///
        /// 流程：
        /// 1. IMC_OpenCardHandle 取得句柄；
        /// 2. IMC_CloseCard 关闭一次，再重新打开（复位句柄）；
        /// 3. IMC_GetECATMasterSts 检查主站是否 OP；
        /// 4. 如果非 OP，调用 CardInit() 下载配置、扫描总线并等待 OP。
        ///
        /// 失败时会记录 LastErrorStage / LastErrorCode / LastErrorMessage。
        /// </summary>
        virtual public bool OpenCard()
        {
            lock (OpenLock)
            {
                if (m_bisOpenCard)
                {
                    return true;
                }

                ClearLastError();

                try
                {
                    // 1) 第一次打开：失败只记录，后面还会重新打开。
                    UInt32 ret = ImcApi.IMC_OpenCardHandle(nCardNumberID, ref Sys_Define.m_cardHandle);
                    if (ret != ImcApi.EXE_SUCCESS)
                    {
                        RecordWarning("IMC_OpenCardHandle", ret);
                    }

                    // 2) 关闭一次，用于复位句柄。未开卡时关闭失败是正常现象。
                    UInt32 retClose = ImcApi.IMC_CloseCard(Sys_Define.m_cardHandle);
                    if (retClose != ImcApi.EXE_SUCCESS)
                    {
                        RecordWarning("IMC_CloseCard(reset)", retClose);
                    }

                    // 3) 重新打开，这一步失败则开卡失败。
                    ret = ImcApi.IMC_OpenCardHandle(nCardNumberID, ref Sys_Define.m_cardHandle);
                    if (ret != ImcApi.EXE_SUCCESS)
                    {
                        RecordError("IMC_OpenCardHandle(2)", ret);
                        return false;
                    }

                    // 4) 检查主站状态。
                    UInt32 masterStatus = 0;
                    ret = ImcApi.IMC_GetECATMasterSts(Sys_Define.m_cardHandle, ref masterStatus);
                    if (ret != ImcApi.EXE_SUCCESS)
                    {
                        RecordError("IMC_GetECATMasterSts", ret);
                        return false;
                    }

                    if (masterStatus == ImcApi.EC_MASTER_OP)
                    {
                        m_bisOpenCard = true;
                        return true;
                    }

                    // 5) 非 OP：下载配置、扫描总线、等待 OP。
                    m_bisOpenCard = CardInit();
                    return m_bisOpenCard;
                }
                catch (Exception ex)
                {
                    RecordError("OpenCard", 0, "OpenCard exception: " + ex.Message);
                    return false;
                }
            }
        }

        /// <summary>
        /// 关闭控制卡句柄，并清除全局卡状态。
        /// 卡本来就未打开时返回 false。
        /// </summary>
        virtual public bool CloseCard()
        {
            lock (OpenLock)
            {
                if (!m_bisOpenCard)
                {
                    return false;
                }

                UInt32 ret = ImcApi.IMC_CloseCard(Sys_Define.m_cardHandle);
                if (ret != ImcApi.EXE_SUCCESS)
                {
                    RecordError("IMC_CloseCard", ret);
                    return false;
                }

                m_bisOpenCard = false;
                return true;
            }
        }

        /// <summary>
        /// 初始化 EtherCAT 主站：
        /// 1. 下载 deviceconfig.xml；
        /// 2. 阻塞式扫描总线；
        /// 3. 下载 systemconfig.xml；
        /// 4. 等待主站进入 OP（默认 5 秒）。
        /// </summary>
        public bool CardInit()
        {
            bool ok = true;

            // 1) 设备参数
            UInt32 ret = ImcApi.IMC_DownLoadDeviceConfig(Sys_Define.m_cardHandle, Sys_Define.m_strDeviceConfig);
            if (ret != ImcApi.EXE_SUCCESS)
            {
                RecordError("IMC_DownLoadDeviceConfig", ret);
                ok = false;
            }

            // 2) 扫描总线；1 = 阻塞式
            ret = ImcApi.IMC_ScanCardECAT(Sys_Define.m_cardHandle, 1);
            if (ret != ImcApi.EXE_SUCCESS)
            {
                RecordError("IMC_ScanCardECAT", ret);
                ok = false;
            }

            // 3) 系统参数
            ret = ImcApi.IMC_DownLoadSystemConfig(Sys_Define.m_cardHandle, Sys_Define.m_strSystemConfig);
            if (ret != ImcApi.EXE_SUCCESS)
            {
                RecordError("IMC_DownLoadSystemConfig", ret);
                ok = false;
            }

            if (!ok)
            {
                return false;
            }

            // 4) 等待主站进入 OP
            return WaitForMasterOp(5000);
        }

        /// <summary>
        /// 查询主站是否在线且处于 OP。
        /// 供健康监控使用，不改变开卡状态。
        /// </summary>
        public bool CheckMasterOnline(out uint masterStatus)
        {
            masterStatus = 0;
            if (!m_bisOpenCard)
            {
                return false;
            }

            UInt32 ret = ImcApi.IMC_GetECATMasterSts(Sys_Define.m_cardHandle, ref masterStatus);
            return ret == ImcApi.EXE_SUCCESS && masterStatus == ImcApi.EC_MASTER_OP;
        }

        /// <summary>
        /// 轮询等待主站进入 OP。
        /// 超时会记录 LastError，方便上层显示失败阶段。
        /// </summary>
        private bool WaitForMasterOp(int timeoutMs)
        {
            Stopwatch watch = Stopwatch.StartNew();
            uint status = 0;

            while (watch.ElapsedMilliseconds < timeoutMs)
            {
                UInt32 ret = ImcApi.IMC_GetECATMasterSts(Sys_Define.m_cardHandle, ref status);
                if (ret == ImcApi.EXE_SUCCESS && status == ImcApi.EC_MASTER_OP)
                {
                    return true;
                }

                Thread.Sleep(100);
            }

            RecordError("WaitForMasterOp", status,
                "EtherCAT master not OP, status=0x" + status.ToString("x8"));
            return false;
        }

        /// <summary>返回当前卡号。</summary>
        public ushort GetCardNo()
        {
            return gCardNo;
        }

        /// <summary>清空错误记录。</summary>
        private static void ClearLastError()
        {
            LastErrorStage = "";
            LastErrorCode = 0;
            LastErrorMessage = "";
        }

        /// <summary>记录致命错误：更新 LastError* 并写日志。</summary>
        private static void RecordError(string stage, uint code, string message = null)
        {
            LastErrorStage = stage;
            LastErrorCode = code;
            LastErrorMessage = message ?? (stage + " failed, NG_Code: 0x" + code.ToString("x8"));
            Sys_Define.RecordMessageLog("API_ErrorRecord", LastErrorMessage);
        }

        /// <summary>记录非致命警告（例如复位时的关闭失败）。</summary>
        private static void RecordWarning(string stage, uint code)
        {
            Sys_Define.RecordMessageLog(
                "API_ErrorRecord",
                stage + " warning, NG_Code: 0x" + code.ToString("x8"));
        }
    }
}
