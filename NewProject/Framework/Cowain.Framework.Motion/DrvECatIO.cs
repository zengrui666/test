using System;
using System.Linq;
using System.Data;
using System.Text;
using System.IO.Ports;
using System.ComponentModel;
using System.Collections.Generic;
using System.Threading;
using System.IO;
using Inovance.InoMotionCotrollerShop.InoServiceContract.EtherCATConfigApi;

namespace MotionBase
{
    public class DrvECatIO : DrvIO
    {
        #region 建構&解構式
        /// <summary>
        /// 声明IO必须参数。
        /// </summary>
        public DrvECatIO(Base parent, int nStation, string strID, string TableName, string strCName) //IO由資料庫取得
            : base(parent, nStation, strID, TableName, strCName)
        {
        }

        public DrvECatIO(Base parent, int nStation, string strID, string TableName) //IO由資料庫取得
            : base(parent, nStation, strID, TableName)
        {
        }

        public DrvECatIO(Base parent, int nStation, string strID, string strEName, string strCName, ref DrvECatCard drvCard, ushort uNodeID, ushort uPortID, ushort uPinID, bool bisOut)
            : base(parent, nStation, strID, strEName, strCName, bisOut)
        {
            m_drCard = drvCard;
            m_uNodeID = uNodeID;
            m_uPortID = uPortID;
            m_uPinID = uPinID;
        }

        ~DrvECatIO()
        {
        }
        #endregion
        //-------------------------

        DrvECatCard m_drCard = null;

        /// <summary>缓存的 IO 编号，避免每次读写都重新计算。</summary>
        private int m_cachedIoNumber = -1;

        /// <summary>缓存对应的 NodeID，用于判断缓存是否失效。</summary>
        private ushort m_cachedNodeId = ushort.MaxValue;

        /// <summary>缓存对应的 PinID，用于判断缓存是否失效。</summary>
        private ushort m_cachedPinId = ushort.MaxValue;

        /// <summary>缓存对应的输入/输出属性。</summary>
        private bool m_cachedIsOut;

        /// <summary>上一次错误日志时间，用于限频。</summary>
        private DateTime m_lastErrorLogTime = DateTime.MinValue;

        /// <summary>限频期间被抑制的错误次数。</summary>
        private long m_suppressedErrorCount;

        /// <summary>同一 IO 的错误日志最小间隔（秒）。</summary>
        private const int ErrorLogIntervalSeconds = 5;

        /// <summary>
        /// 读取输入或输出当前值。
        /// 失败时返回 false，并按 5 秒限频写错误日志。
        /// </summary>
        public override bool GetValue()
        {
            short pRetValue = 0;

            try
            {
                int ioNumber = GetIoNumber();
                short pDiDoNum = (short)ioNumber;

                UInt32 ret = m_bisOut
                    ? ImcApi.IMC_GetEcatDoBit(Sys_Define.m_cardHandle, pDiDoNum, ref pRetValue)
                    : ImcApi.IMC_GetEcatDiBit(Sys_Define.m_cardHandle, pDiDoNum, ref pRetValue);

                if (ret != ImcApi.EXE_SUCCESS)
                {
                    ReportIoError(m_bisOut ? "IMC_GetEcatDoBit" : "IMC_GetEcatDiBit",
                        ret, ioNumber, pRetValue);
                    return false;
                }

                bool value = pRetValue == 1;
                return m_bInverter ? !value : value;
            }
            catch
            {
                return false;
            }
        }

        /// <summary>
        /// 设置输出 IO。输入 IO 直接返回 false。
        /// 失败时按 5 秒限频写错误日志。
        /// </summary>
        public override bool SetIO(bool bValue)
        {
            if (!m_bisOut)
            {
                return false;
            }

            try
            {
                int ioNumber = GetIoNumber();
                short pDoNum = (short)ioNumber;

                UInt32 ret = bValue
                    ? ImcApi.IMC_SetEcatDoBit(Sys_Define.m_cardHandle, pDoNum, 1)
                    : ImcApi.IMC_SetEcatDoBit(Sys_Define.m_cardHandle, pDoNum, 0);

                if (ret != ImcApi.EXE_SUCCESS)
                {
                    ReportIoError("IMC_SetEcatDoBit", ret, ioNumber, bValue ? 1 : 0);
                    return false;
                }

                return true;
            }
            catch
            {
                return false;
            }
        }

        /// <summary>
        /// 计算 EtherCAT 的 DI/DO 编号：
        /// - PinID &lt; 8 时：NodeID * 8 + PinID；
        /// - PinID &gt;= 8 时：使用下一个 Node，并减去 8。
        /// 结果缓存，只有 NodeID/PinID/输入输出属性变化时才重算。
        /// </summary>
        private int GetIoNumber()
        {
            if (m_cachedIoNumber >= 0 &&
                m_cachedNodeId == m_uNodeID &&
                m_cachedPinId == m_uPinID &&
                m_cachedIsOut == m_bisOut)
            {
                return m_cachedIoNumber;
            }

            int groupNo = m_uNodeID;
            int pinId = m_uPinID;

            if (m_uPinID >= 8)
            {
                pinId = m_uPinID - 8;
                groupNo = groupNo + 1;
            }

            int ioNumber = (groupNo * 8) + pinId;

            m_cachedIoNumber = ioNumber;
            m_cachedNodeId = m_uNodeID;
            m_cachedPinId = m_uPinID;
            m_cachedIsOut = m_bisOut;

            return ioNumber;
        }

        /// <summary>
        /// 记录 IO 错误。
        /// 同一 IO 在 5 秒内只写一次详细日志，并附带被抑制的次数；
        /// 避免 IO 异常时每 10ms 刷日志。
        /// </summary>
        private void ReportIoError(string api, uint code, int ioNumber, int retValue)
        {
            DateTime now = DateTime.Now;

            if ((now - m_lastErrorLogTime).TotalSeconds < ErrorLogIntervalSeconds)
            {
                m_suppressedErrorCount++;
                return;
            }

            m_lastErrorLogTime = now;

            string suppressed = m_suppressedErrorCount > 0
                ? ", suppressed=" + m_suppressedErrorCount
                : "";
            m_suppressedErrorCount = 0;

            Sys_Define.RecordMessageLog(
                "API_ErrorRecord",
                "dllAPI : " + api + " Fail, NG_Code: 0x" + code.ToString("x8") +
                ", ioNo:" + ioNumber + ", value:" + retValue + suppressed);

            // 只有真正记录错误时才查询诊断信息，减少异常时的 API 调用。
            uint cardStatus = 0;
            uint ret = ImcApi.IMC_GetCardSts(Sys_Define.m_cardHandle, ref cardStatus);
            Sys_Define.RecordMessageLog(
                "API_ErrorRecord",
                "    IMC_GetCardSts Rt_Code: 0x" + ret.ToString("x8") +
                " pStatus: " + cardStatus);

            uint errorCode = 0;
            ret = ImcApi.IMC_GetEcatErrCode(Sys_Define.m_cardHandle, ref errorCode);
            Sys_Define.RecordMessageLog(
                "API_ErrorRecord",
                "    IMC_GetEcatErrCode Rt_Code: 0x" + ret.ToString("x8") +
                " pErrCode: " + errorCode);

            ImcApi.TRsouresNum resources = new ImcApi.TRsouresNum();
            ret = ImcApi.IMC_GetCardResource(Sys_Define.m_cardHandle, ref resources);
            Sys_Define.RecordMessageLog(
                "API_ErrorRecord",
                "    IMC_GetCardResource Rt_Code: 0x" + ret.ToString("x8") +
                " AxNum: " + resources.axNum +
                " DiNum: " + resources.diNum +
                " DoNum: " + resources.doNum);
        }
    }
}
