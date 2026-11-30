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
    public class DrvECatCard:DrvCard
    {
        public DrvECatCard(Base parent, String strEName, String strCName, ushort CardNumberID, int ErrCodeBase)   //第一張 DncNet CardNumberID由0開始
            : base(parent, strEName, strCName, ErrCodeBase)
        {
            nCardNumberID = CardNumberID;
            m_strEName = strEName;
            m_strCName = strCName;
            //--------------
            for (int i = 0; i < 16; i++)
                gCardNoList[i] = 99; //無開卡預設狀態為99
            //--------------
            m_bisOpen = false;
        }
        public DrvECatCard(Base parent, String strEName, String strCName, ushort CardNumberID,bool bOpenCard ,int ErrCodeBase)   //第一張 DncNet CardNumberID由0開始
            : base(parent, strEName, strCName, ErrCodeBase)
        {
            nCardNumberID = CardNumberID;
            m_strEName = strEName;
            m_strCName = strCName;
            //--------------
            for (int i = 0; i < 16; i++)
                gCardNoList[i] = 99; //無開卡預設狀態為99
            //-------------
            m_bisOpen = false;
            if (bOpenCard)  //開卡 & Init
                OpenCard();
        }
        ~DrvECatCard()
        {
            CloseCard();
        }
        //---------------------------

        static bool m_bisOpenCard = false;
        static ushort m_existcard = 0;
        //--------
        ushort nCardNumberID;
        ushort  rc;
        ushort gCardNo = 0;
        ushort[] gCardNoList = new ushort[16];
        //---------------------------
        protected bool m_bisOpen;
        //---------------------------
        public bool CardisOpen()
        {
            return m_bisOpenCard;
        }

        virtual public bool OpenCard()
        {
            UInt32 m_retRtn, m_retRtn1, m_retRtn2;             //函数接口返回值
            UInt32 masterStatus = 0;
            if (!m_bisOpenCard)
            {
                try
                {    
                    //【1】取得卡片Handle
                    m_retRtn = ImcApi.IMC_OpenCardHandle(nCardNumberID, ref  Sys_Define.m_cardHandle);
                    if (m_retRtn != ImcApi.EXE_SUCCESS)
                        Sys_Define.RecordMessageLog("API_ErrorRecord", "dllAPI : OpenCard  ,IMC_OpenCardHandle  Fail, NG_Code: 0x" + m_retRtn.ToString("x8"));

                    m_retRtn1 = ImcApi.IMC_CloseCard(Sys_Define.m_cardHandle);
                    if (m_retRtn1 != ImcApi.EXE_SUCCESS)
                        Sys_Define.RecordMessageLog("API_ErrorRecord", "dllAPI : OpenCard  ,IMC_CloseCard  Fail, NG_Code: 0x" + m_retRtn1.ToString("x8"));

                    m_retRtn2 = ImcApi.IMC_OpenCardHandle(nCardNumberID, ref Sys_Define.m_cardHandle);
                    if (m_retRtn2 != ImcApi.EXE_SUCCESS)
                        Sys_Define.RecordMessageLog("API_ErrorRecord", "dllAPI : OpenCard  ,IMC_OpenCardHandle  Fail, NG_Code: 0x" + m_retRtn2.ToString("x8"));


                    if (m_retRtn != ImcApi.EXE_SUCCESS && m_retRtn1 != ImcApi.EXE_SUCCESS && m_retRtn2 != ImcApi.EXE_SUCCESS)
                    {
                        m_bisOpenCard = false;
                        return false;
                    }
                    //-------------------
                    //【2】获取主站状态
                    m_retRtn = ImcApi.IMC_GetECATMasterSts(Sys_Define.m_cardHandle, ref masterStatus);
                    if (m_retRtn != ImcApi.EXE_SUCCESS)
                        Sys_Define.RecordMessageLog("API_ErrorRecord", "dllAPI : OpenCard  ,IMC_GetECATMasterSts  Fail, NG_Code: 0x" + m_retRtn.ToString("x8"));


                    if (m_retRtn != ImcApi.EXE_SUCCESS)
                        return false;
                    else
                    {
                        if (masterStatus == ImcApi.EC_MASTER_OP)
                            m_bisOpenCard = true;
                        else
                            m_bisOpenCard = false;
                    }

                }catch (Exception ex){
                    return false;
                }
            }
            //-------------
            if(m_bisOpenCard !=true )
                m_bisOpenCard = CardInit();
            //-------------
            return m_bisOpenCard;
        }  //OpenCard & Init
        virtual public bool CloseCard()
        {
            UInt32 m_retRtn;             //函数接口返回值
            bool bRet = false;
            if (m_bisOpenCard)
            {

                m_retRtn = ImcApi.IMC_CloseCard(Sys_Define.m_cardHandle);
                 if (m_retRtn != ImcApi.EXE_SUCCESS)
                {
                    Sys_Define.RecordMessageLog("API_ErrorRecord", "dllAPI : CloseCard  ,IMC_CloseCard  Fail, NG_Code: 0x" + m_retRtn.ToString("x8"));

                    //ShowMessage("IMC_CloseCard failed 故障代码为：0x" + m_retRtn.ToString("x8"));
                    return false;
                }
                m_bisOpenCard = false;
                bRet = true;
            }
            return bRet;
        }
        public bool CardInit()
        {
            bool bRet = true;
            bool bRet1 = true, bRet2 = true,bRet3 = true;

            UInt32 m_retRtn;             //函数接口返回值
            //【3】下载设备参数
            //deviceconfig.xml文件是由控制卡后台软件配置生成然后手动放到编译路径下，路径可自由选择；
            m_retRtn = ImcApi.IMC_DownLoadDeviceConfig(Sys_Define.m_cardHandle, Sys_Define.m_strDeviceConfig);
            if (m_retRtn != ImcApi.EXE_SUCCESS)
                Sys_Define.RecordMessageLog("API_ErrorRecord", "dllAPI : CardInit  ,IMC_DownLoadDeviceConfig  Fail, NG_Code: 0x" + m_retRtn.ToString("x8"));


            if (m_retRtn != ImcApi.EXE_SUCCESS)
                bRet1 = false;
                //ShowMessage("IMC_DownLoadDeviceConfig failed 故障代码为：0x" + m_retRtn.ToString("x8"));

            //【4】启动总线
            m_retRtn = ImcApi.IMC_ScanCardECAT(Sys_Define.m_cardHandle, 1);            //0表示非阻塞式开卡，1表示阻塞式开卡；
            if (m_retRtn != ImcApi.EXE_SUCCESS)
                Sys_Define.RecordMessageLog("API_ErrorRecord", "dllAPI : CardInit  ,IMC_ScanCardECAT  Fail, NG_Code: 0x" + m_retRtn.ToString("x8"));

            if (m_retRtn != ImcApi.EXE_SUCCESS)
                bRet2 = false;
                //ShowMessage("IMC_ScanCardECAT failed 故障代码为：0x" + m_retRtn.ToString("x8"));
          

            //【5】下载系统参数
            //systemconfig.xml文件是由控制卡后台软件配置生成然后手动放到编译路径下，路径可自由选择；
            m_retRtn = ImcApi.IMC_DownLoadSystemConfig(Sys_Define.m_cardHandle, Sys_Define.m_strSystemConfig);
            if (m_retRtn != ImcApi.EXE_SUCCESS)
                Sys_Define.RecordMessageLog("API_ErrorRecord", "dllAPI : CardInit  ,IMC_DownLoadSystemConfig  Fail, NG_Code: 0x" + m_retRtn.ToString("x8"));



            if (m_retRtn != ImcApi.EXE_SUCCESS)
                bRet3 = false;
                //ShowMessage("IMC_DownLoadSystemConfig failed 故障代码为：0x" + m_retRtn.ToString("x8"));

            if ( bRet1==false || bRet2 == false || bRet3 == false)
                bRet = false;
            //---------------
            return bRet;
        }
        public ushort GetCardNo()
        {
            return gCardNo;
        }
    }
}
