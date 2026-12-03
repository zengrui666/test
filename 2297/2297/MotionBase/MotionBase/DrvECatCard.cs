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
    /// <summary>
    /// 汇川（Inovance）EtherCAT 轴卡驱动。
    ///
    /// 职责：
    /// - 打开/关闭控制卡句柄（ImcApi.IMC_OpenCardHandle / IMC_CloseCard）；
    /// - 下载 deviceconfig.xml、systemconfig.xml；
    /// - 扫描 EtherCAT 总线，使主站进入 OP 状态；
    /// - 维护全局“卡是否已打开”的标志。
    ///
    /// 注意：
    /// - 卡句柄保存在静态 Sys_Define.m_cardHandle；
    /// - m_bisOpenCard 也是静态的，因此一个进程内通常只由第一个实例真正开卡；
    /// - 真实硬件依赖 IMC_API_x64.dll / EtherCAT_DLL*.dll。
    /// </summary>
    public class DrvECatCard:DrvCard
    {
        /// <summary>
        /// 创建轴卡对象，但不自动开卡。
        /// </summary>
        /// <param name="parent">父节点。</param>
        /// <param name="strEName">英文名。</param>
        /// <param name="strCName">中文名。</param>
        /// <param name="CardNumberID">卡序号，第一张卡从 0 开始。</param>
        /// <param name="ErrCodeBase">错误码基准值。</param>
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
        /// <summary>
        /// 创建轴卡对象。
        /// </summary>
        /// <param name="parent">父节点。</param>
        /// <param name="strEName">英文名。</param>
        /// <param name="strCName">中文名。</param>
        /// <param name="CardNumberID">卡序号，第一张卡从 0 开始。</param>
        /// <param name="bOpenCard">true 时构造后立即 OpenCard()。</param>
        /// <param name="ErrCodeBase">错误码基准值。</param>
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
        /// <summary>析构时尝试关闭卡，避免句柄泄漏。</summary>
        ~DrvECatCard()
        {
            CloseCard();
        }
        //---------------------------

        /// <summary>
        /// 全局卡状态：true 表示控制卡已打开并初始化成功。
        /// 静态字段意味着同一进程内多个 DrvECatCard 共享同一个开卡状态。
        /// </summary>
        static bool m_bisOpenCard = false;

        /// <summary>历史字段：检测到的卡数量，当前代码未使用。</summary>
        static ushort m_existcard = 0;
        //--------

        /// <summary>卡序号，第一张卡为 0。</summary>
        ushort nCardNumberID;

        /// <summary>历史/预留字段，当前代码未使用。</summary>
        ushort rc;

        /// <summary>卡号，供 GetCardNo() 返回。</summary>
        ushort gCardNo = 0;

        /// <summary>
        /// 卡号列表，默认 99 表示“未开卡”。
        /// 预留给多卡场景，当前代码只使用 gCardNo。
        /// </summary>
        ushort[] gCardNoList = new ushort[16];
        //---------------------------

        /// <summary>
        /// 实例级开卡标记。
        /// 注意：它隐藏了基类 DrvCard.m_bisOpen（CS0108），实际开卡状态以静态
        /// m_bisOpenCard 为准。
        /// </summary>
        protected bool m_bisOpen;
        //---------------------------
        /// <summary>
        /// 控制卡是否已经打开并初始化成功。
        /// 读取的是静态 m_bisOpenCard，所有实例共享。
        /// </summary>
        public bool CardisOpen()
        {
            return m_bisOpenCard;
        }

        /// <summary>
        /// 打开控制卡并完成初始化。
        ///
        /// 流程：
        /// 1. IMC_OpenCardHandle 取得句柄；
        /// 2. IMC_CloseCard 先关闭一次，再重新打开，用于复位句柄；
        /// 3. IMC_GetECATMasterSts 检查主站是否处于 OP；
        /// 4. 如果还没有 OP，调用 CardInit() 下载配置并扫描总线。
        ///
        /// 返回：最终卡处于可用状态返回 true。
        /// </summary>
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
        /// <summary>
        /// 关闭控制卡句柄，并把全局 m_bisOpenCard 置为 false。
        /// 返回 true 表示关闭成功；卡本来就没打开时返回 false。
        /// </summary>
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
        /// <summary>
        /// 初始化 EtherCAT 主站：
        ///
        /// 1. IMC_DownLoadDeviceConfig：下载 deviceconfig.xml（设备参数）；
        /// 2. IMC_ScanCardECAT(..., 1)：阻塞式扫描总线，建立从站连接；
        /// 3. IMC_DownLoadSystemConfig：下载 systemconfig.xml（系统参数）。
        ///
        /// 三步任一失败则返回 false。
        /// </summary>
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
        /// <summary>返回当前卡号。</summary>
        public ushort GetCardNo()
        {
            return gCardNo;
        }
    }
}
