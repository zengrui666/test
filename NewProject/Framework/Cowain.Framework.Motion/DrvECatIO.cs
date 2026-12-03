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
        /// 声明IO必须参数
        /// </summary>
        /// <param name="parent">运行环境</param>
        /// <param name="nStation">工位号</param>
        /// <param name="strID">IO的ID</param>
        /// <param name="TableName">IO所在数据库Table名称</param>
        /// <param name="strCName">IO定义</param>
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
            //m_uCardID = m_drCard.GetCardNo();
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
        //-------------------------
        public override bool GetValue()
        {
            bool bOk = false;
            UInt32 m_retRtn1 = 999;

            short pRetValue = 0;
            //----------------
            short pGruopNo = (short)m_uNodeID;
            int ipinID = 0;
            int iGroupNo = 0;
            //----------------

            try
            {
                int iDiDoNum = 0;
                if (m_uPinID >= 8)
                {
                    ipinID = m_uPinID - 8;
                    iGroupNo = pGruopNo + 1;
                    iDiDoNum = (iGroupNo * 8) + ipinID;
                }
                else
                {
                    iDiDoNum = (pGruopNo * 8) + m_uPinID;
                }

                short pDiDoNum = (short)iDiDoNum;
                if (!m_bisOut)
                    m_retRtn1 = ImcApi.IMC_GetEcatDiBit(Sys_Define.m_cardHandle, pDiDoNum, ref pRetValue);
                else
                    m_retRtn1 = ImcApi.IMC_GetEcatDoBit(Sys_Define.m_cardHandle, pDiDoNum, ref pRetValue);
                //------------           
                if (m_retRtn1 != ImcApi.EXE_SUCCESS)
                {
                    if (!m_bisOut)
                        Sys_Define.RecordMessageLog("API_ErrorRecord", "dllAPI : GetValue  ,IMC_GetEcatDiBit  Fail, NG_Code: 0x" + m_retRtn1.ToString("x8") + ", diNo:" + pDiDoNum.ToString() + ", RetValue:" + pRetValue.ToString());
                    else
                        Sys_Define.RecordMessageLog("API_ErrorRecord", "dllAPI : GetValue  ,IMC_GetEcatDoBit  Fail, NG_Code: 0x" + m_retRtn1.ToString("x8") + ", doNo:" + pDiDoNum.ToString() + ", RetValue:" + pRetValue.ToString());
                    //---------
                    uint uCardStatus = 0;
                    m_retRtn1 = ImcApi.IMC_GetCardSts(Sys_Define.m_cardHandle, ref uCardStatus);
                    Sys_Define.RecordMessageLog("API_ErrorRecord", "    dllAPI : GetValue  ,IMC_GetCardSts , Rt_Code: 0x" + m_retRtn1.ToString("x8") + " , pStatus: " + uCardStatus.ToString());
                    //----
                    uint uErrorCode = 0;
                    m_retRtn1 = ImcApi.IMC_GetEcatErrCode(Sys_Define.m_cardHandle, ref uErrorCode);
                    Sys_Define.RecordMessageLog("API_ErrorRecord", "    dllAPI : GetValue  ,IMC_GetEcatErrCode , Rt_Code: 0x" + m_retRtn1.ToString("x8") + " , pErrCode: " + uErrorCode.ToString());
                    //---------
                    ImcApi.TRsouresNum trRsoures = new ImcApi.TRsouresNum();
                    m_retRtn1 = ImcApi.IMC_GetCardResource(Sys_Define.m_cardHandle, ref trRsoures);
                    Sys_Define.RecordMessageLog("API_ErrorRecord", "    dllAPI : GetValue  ,IMC_GetCardResource , Rt_Code: 0x" + m_retRtn1.ToString("x8") + " , AxNum: " + trRsoures.axNum.ToString()
                                                                         + " , DiNum: " + trRsoures.diNum.ToString() + " , DoNum: " + trRsoures.doNum.ToString());

                }
                //-----------
                if (m_retRtn1 == ImcApi.EXE_SUCCESS)
                    bOk = (pRetValue == 1) ? true : false;

                if (m_bInverter)
                    bOk = !bOk;
                //----------------
                return bOk;
            }
            catch
            {
                return false;
            }
        }
        public override bool SetIO(bool bValue)
        {
            if (!m_bisOut)
                return false;
            //----------------
            bool bOk = false;
            UInt32 m_retRtn1 = 999;


            //----------------
            short pGruopNo = (short)m_uNodeID;
            int ipinID = 0;
            int iGroupNo = 0;
            //----------------
            ushort uSetValue = Convert.ToUInt16(bValue);
            try
            {
                int iDoNum = 0;
                if (m_uPinID >= 8)
                {
                    ipinID = m_uPinID - 8;
                    iGroupNo = pGruopNo + 1;
                    iDoNum = (iGroupNo * 8) + ipinID;
                }
                else
                {
                    iDoNum = (pGruopNo * 8) + m_uPinID;
                }

                short pDoNum = (short)iDoNum;
                if (bValue == true)
                    m_retRtn1 = ImcApi.IMC_SetEcatDoBit(Sys_Define.m_cardHandle, pDoNum, 1);
                else
                    m_retRtn1 = ImcApi.IMC_SetEcatDoBit(Sys_Define.m_cardHandle, pDoNum, 0);
                //------------      
                if (m_retRtn1 != ImcApi.EXE_SUCCESS)
                {
                    string strDoSetValue = (bValue == true) ? "1" : "0";
                    Sys_Define.RecordMessageLog("API_ErrorRecord", "dllAPI : SetIO  ,IMC_SetEcatDoBit  Fail, NG_Code: 0x" + m_retRtn1.ToString("x8") + ", doNo:" + pDoNum.ToString() + ", Value:" + strDoSetValue);
                    //---------
                    uint uCardStatus = 0;
                    m_retRtn1 = ImcApi.IMC_GetCardSts(Sys_Define.m_cardHandle, ref uCardStatus);
                    Sys_Define.RecordMessageLog("API_ErrorRecord", "    dllAPI : SetIO  ,IMC_GetCardSts , Rt_Code: 0x" + m_retRtn1.ToString("x8") + " , pStatus: " + uCardStatus.ToString());
                    //---------
                    uint uErrorCode = 0;
                    m_retRtn1 = ImcApi.IMC_GetEcatErrCode(Sys_Define.m_cardHandle, ref uErrorCode);
                    Sys_Define.RecordMessageLog("API_ErrorRecord", "    dllAPI : SetIO  ,IMC_GetEcatErrCode , Rt_Code: 0x" + m_retRtn1.ToString("x8") + " , pErrCode: " + uErrorCode.ToString());
                    //----------
                    ImcApi.TRsouresNum trRsoures = new ImcApi.TRsouresNum();
                    m_retRtn1 = ImcApi.IMC_GetCardResource(Sys_Define.m_cardHandle, ref trRsoures);
                    Sys_Define.RecordMessageLog("API_ErrorRecord", "    dllAPI : SetIO  ,IMC_GetCardResource , Rt_Code: 0x" + m_retRtn1.ToString("x8") + " , AxNum: " + trRsoures.axNum.ToString()
                                                                         + " , DiNum: " + trRsoures.diNum.ToString() + " , DoNum: " + trRsoures.doNum.ToString());

                }

                if (m_retRtn1 == ImcApi.EXE_SUCCESS)
                    bOk = true;
                //----------------
                return bOk;
            }
            catch
            {
                return false;
            }
        }
    }
}
