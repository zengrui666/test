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
using System.Globalization;

namespace MotionBase
{
    public class DrvECatMotor : DrvMotor
    {
        public DrvECatMotor(Base parent, int nStation, String strID, String strEName, String strCName,  int ErrCodeBase = 0)   //馬達CardID由資料庫取得
            : base(parent, nStation, strID, strEName, strCName, ErrCodeBase)
        {
        }
        public DrvECatMotor(Base parent, int nStation, String strID, String strEName, String strCName, ref DrvECatCard drvCard, int ErrCodeBase = 0)   //CardID由建構式時帶入 
             : base(parent, nStation,strID,strEName,strCName , ErrCodeBase)
        {
            nDrvCard = drvCard;
        }     
        //---------------------------
        DrvECatCard nDrvCard=null;
        //-------------------------------------
        bool m_bisDoHome = false;
        //------------------------------------
        /// <summary>
        /// 设置电子齿轮比
        /// </summary>
        /// <param name="n分子 编码器的分辨率"></param>
        /// <param name="n分母 随便填 会读取数据库"></param>
        /// <returns></returns>
        public override bool Set齒輪比(uint n分子, uint n分母)
        {
            //设置电子齿轮比
            //【1】更新轴号
            ushort tAxisNo = m_AxisID; //实时读取轴选择
            //【2】获取电子齿轮分子分母
                                                          //电子齿轮分子：电机分辨率
            int Shaft_Revolution = (int)m_dbPluseRev;     //电子齿轮分母：一圈脉冲数

            //【3】获取轴号对应的实际地址
            short nphyStationId = 0, nphySlotId = 0;
            uint abort_code = 0;
         uint   ret = ImcApi.IMC_GetAxEcatStation(Sys_Define.m_cardHandle, tAxisNo, ref nphyStationId, ref nphySlotId);
            if (ret != 0)
            {
                Sys_Define.RecordMessageLog("API_ErrorRecord", "IMC_GetAxEcatStation失败,错误代码为0x" + ret.ToString("x8"));
                return false;
            }

            //【4】设置电子齿轮分子
            ret = ImcApi.IMC_SetEcatSdo(Sys_Define.m_cardHandle, nphyStationId, 0x6091, 0x01, BitConverter.GetBytes(n分子), 4, ref abort_code);
            if (ret != 0 | abort_code != 0)
            {
                if (ret != 0)
                {
                    Sys_Define.RecordMessageLog("API_ErrorRecord", "IMC_SetEcatSdo_1失败,错误代码为0x" + ret.ToString("x8"));
                    return false;
                }
                else
                {
                    Sys_Define.RecordMessageLog("API_ErrorRecord", "IMC_SetEcatSdo_1失败,错误代码为0x" + abort_code.ToString("x8"));
                    return false;
                }

            }

            //【4】设置电子齿轮分母
            ret = ImcApi.IMC_SetEcatSdo(Sys_Define.m_cardHandle, nphyStationId, 0x6091, 0x02, BitConverter.GetBytes(Shaft_Revolution), 4, ref abort_code);
            if (ret != 0 | abort_code != 0)
            {
                if (ret != 0)
                {
                    Sys_Define.RecordMessageLog("API_ErrorRecord", "IMC_SetEcatSdo_2失败,错误代码为0x" + ret.ToString("x8"));
                    return false;
                }
                else
                {
                    Sys_Define.RecordMessageLog("API_ErrorRecord", "IMC_SetEcatSdo_2失败,错误代码为0x" + abort_code.ToString("x8"));
                    return false;
                }
            }
            return true;
        }
        public override bool SetPosPosition(double dbPos)
        {
            try
            {
                UInt32 m_retRtn, m_retRtn1;
                short pStatus = 0;
                if (m_PluseModule == 1)
                {
                    short AxisID = (short)m_AxisID;
                    int[] axisSts = { 0 };

                    ImcApi.THomingPara tHomePara = new ImcApi.THomingPara();
                    tHomePara.homeMethod = (short)35;
                    tHomePara.lowVel = 500000;// m_HomeLoSpeed;
                    tHomePara.highVel = 1000000;// m_HomeHiSpeed;
                    tHomePara.offset = 0;
                    tHomePara.acc = 5000000;// (uint)m_dbHomeAccTime;
                    tHomePara.overtime = 0;
                    //------------------------------
                    m_retRtn = ImcApi.IMC_AxServoOn(Sys_Define.m_cardHandle, AxisID);
                    if (m_retRtn != ImcApi.EXE_SUCCESS)
                        Sys_Define.RecordMessageLog("API_ErrorRecord", "dllAPI : SetPosPosition  ,IMC_AxServoOn  Fail, NG_Code: 0x" + m_retRtn.ToString("x8"));

                    //------------------------------
                    if (Sys_Define.m_bCloseAutoHomingFinish == false)
                    {
                        m_retRtn = ImcApi.IMC_CloseAutoHomingFinish(Sys_Define.m_cardHandle);
                        if (m_retRtn != ImcApi.EXE_SUCCESS)
                            Sys_Define.RecordMessageLog("API_ErrorRecord", "dllAPI : SetPosPosition  ,IMC_CloseAutoHomingFinish  Fail, NG_Code: 0x" + m_retRtn.ToString("x8"));

                        Sys_Define.m_bCloseAutoHomingFinish = true;
                    }

                    m_retRtn = ImcApi.IMC_StartHoming(Sys_Define.m_cardHandle, AxisID, ref tHomePara);
                    if (m_retRtn != ImcApi.EXE_SUCCESS)
                        Sys_Define.RecordMessageLog("API_ErrorRecord", "dllAPI : SetPosPosition  ,IMC_StartHoming  Fail, NG_Code: 0x" + m_retRtn.ToString("x8"));

                    while (m_retRtn== ImcApi.EXE_SUCCESS)
                    {
                        m_retRtn1 = ImcApi.IMC_GetHomingStatus(Sys_Define.m_cardHandle, AxisID, ref pStatus);
                        if (m_retRtn1 != ImcApi.EXE_SUCCESS)
                            Sys_Define.RecordMessageLog("API_ErrorRecord", "dllAPI : SetPosPosition  ,IMC_GetHomingStatus  Fail, NG_Code: 0x" + m_retRtn1.ToString("x8"));

                        if (m_retRtn1 == ImcApi.EXE_SUCCESS)
                        {
                            bool isHomeCompleted = (pStatus == 3) ? true : false;
                            if (isHomeCompleted)
                            {
                                m_retRtn1= ImcApi.IMC_FinishHoming(Sys_Define.m_cardHandle, AxisID);
                                if (m_retRtn1 != ImcApi.EXE_SUCCESS)
                                    Sys_Define.RecordMessageLog("API_ErrorRecord", "dllAPI : SetPosPosition  ,IMC_FinishHoming  Fail, NG_Code: 0x" + m_retRtn1.ToString("x8"));

                                return true;
                            }
                        }
                        else {
                            return false;
                        }
                    }

                    return false;             
                }
                else
                {

                    double db1Pluse_mm = m_dbUnitRev / m_dbPluseRev;
                    double dbSetPos = dbPos / db1Pluse_mm;
                    int iSetPos = (int)dbSetPos;
                    short AxisID = (short)m_AxisID;
                    //------------------------------
                    m_retRtn = ImcApi.IMC_SetAxCurPos(Sys_Define.m_cardHandle, AxisID, dbSetPos);
                    if (m_retRtn != ImcApi.EXE_SUCCESS)
                        Sys_Define.RecordMessageLog("API_ErrorRecord", "IMC_SetAxCurPos  Fail, NG_Code: 0x" + m_retRtn.ToString("x8"));


                    if (m_retRtn != ImcApi.EXE_SUCCESS)
                        return false;
                    //----------
                    return true;
                }
            }
            catch {
                return false;
            }              
        }
 
        public override bool SetPPSPosition(int nPPS)
        {
            try
            {
                UInt32 m_retRtn;
                double dbSetPPS = (double)nPPS;
                short AxisID = (short)m_AxisID;
                //------------------------------
                m_retRtn = ImcApi.IMC_SetAxCurPos(Sys_Define.m_cardHandle, AxisID, dbSetPPS);
                if (m_retRtn != ImcApi.EXE_SUCCESS)
                    Sys_Define.RecordMessageLog("API_ErrorRecord", "dllAPI : SetPPSPosition  ,IMC_SetAxCurPos  Fail, NG_Code: 0x" + m_retRtn.ToString("x8"));

                if (m_retRtn != ImcApi.EXE_SUCCESS)
                    return false;
                //----------
                return true;
            }
            catch {
                return false;
            }
        }

        public override bool SetPPSCommand(int nPPS)
        {
            try
            {
                UInt32 m_retRtn;
                double dbSetPPS = (double)nPPS;
                short AxisID = (short)m_AxisID;
                //------------------------------
                m_retRtn = ImcApi.IMC_SetAxCurPos(Sys_Define.m_cardHandle, AxisID, dbSetPPS);
                if (m_retRtn != ImcApi.EXE_SUCCESS)
                    Sys_Define.RecordMessageLog("API_ErrorRecord", "dllAPI : SetPPSCommand  ,IMC_SetAxCurPos  Fail, NG_Code: 0x" + m_retRtn.ToString("x8"));


                if (m_retRtn != ImcApi.EXE_SUCCESS)
                    return false;
                //----------
                return true;
            }
            catch {
                return false;
            }

        }
        /// <summary>
        /// 凌臣编码器模块
        /// </summary>
        /// <param name="nPPS"></param>
        /// <returns></returns>
        public override bool SetPDOCommand(int nPPS)
        {
            try
            {
                UInt32 m_retRtn;
                double dbSetPPS = (double)nPPS;
                short AxisID = (short)m_AxisID;
                byte[] data = BitConverter.GetBytes(Convert.ToInt32(nPPS));
                ushort index = Convert.ToUInt16("7000", 16);
                //------------------------------
                m_retRtn = ImcApi.IMC_SetEcatSlavePdoData(Sys_Define.m_cardHandle, AxisID, index, 0, data);
                if (m_retRtn != ImcApi.EXE_SUCCESS)
                {
                    Sys_Define.RecordMessageLog("API_ErrorRecord", ("设置Ecat从站PDO失败，错误码为：0x" + m_retRtn.ToString("x8")));
                }

                if (m_retRtn != ImcApi.EXE_SUCCESS)
                    return false;
                //----------
                return true;
            }
            catch
            {
                return false;
            }

        }
        public override bool AlarmReset()
        {
            try
            {
                UInt32 m_retRtn = 999;
                short AxisID = (short)m_AxisID;

                try
                {
                    m_retRtn = ImcApi.IMC_ClrAxSts(Sys_Define.m_cardHandle, AxisID);
                    if (m_retRtn != ImcApi.EXE_SUCCESS)
                        Sys_Define.RecordMessageLog("API_ErrorRecord", "dllAPI : AlarmReset  ,IMC_ClrAxSts  Fail, NG_Code: 0x" + m_retRtn.ToString("x8"));

                }
                catch (Exception)
                {
                    return false;
                }
                //----------------
                if (m_retRtn != ImcApi.EXE_SUCCESS)
                    return false;
                //----------------
                return true;
            }
            catch {
                return false;
            }
        }
        //-----------------------------------
        public override int GetNowPositionPPS()
        {
            try
            {
                int m_nNowPosPPS = 999999999;
                UInt32 m_retRtn;
                short AxisID = (short)m_AxisID;
                double[] dbAxisRetPos = { 0 };
                //------------------------------
                m_retRtn = ImcApi.IMC_GetAxEncPos(Sys_Define.m_cardHandle, AxisID, dbAxisRetPos);
                if (m_retRtn != ImcApi.EXE_SUCCESS)
                    Sys_Define.RecordMessageLog("API_ErrorRecord", "dllAPI : GetNowPositionPPS  ,IMC_GetAxEncPos  Fail, NG_Code: 0x" + m_retRtn.ToString("x8"));


                if (m_retRtn == ImcApi.EXE_SUCCESS)
                    m_nNowPosPPS = Convert.ToInt32(dbAxisRetPos[0]);
                //------------
                return m_nNowPosPPS;
            }
            catch {
                return 0;
            }
        }
        public override int GetNowCommandPPS()
        {
            try
            {
                int m_nNowCommandPPS = 999999999;
                UInt32 m_retRtn;
                short AxisID = (short)m_AxisID;
                double[] dbAxisRetCommand = { 0 };
                //------------------------------
                m_retRtn = ImcApi.IMC_GetAxPrfPos(Sys_Define.m_cardHandle, AxisID, dbAxisRetCommand);
                if (m_retRtn != ImcApi.EXE_SUCCESS)
                    Sys_Define.RecordMessageLog("API_ErrorRecord", "dllAPI : GetNowCommandPPS  ,IMC_GetAxPrfPos  Fail, NG_Code: 0x" + m_retRtn.ToString("x8"));


                if (m_retRtn == ImcApi.EXE_SUCCESS)
                    m_nNowCommandPPS = Convert.ToInt32(dbAxisRetCommand[0]);

                return m_nNowCommandPPS;
            }
            catch {
                return 0;
            }
        }
        public override double GetPosition()
        {
            try
            {
                int m_iNowCommandPPS = 999999999;
                double db1Pluse_mm = m_dbUnitRev / m_dbPluseRev;
                UInt32 m_retRtn;
                short AxisID = (short)m_AxisID;
                double[] dbAxisRetCommand = { 0 };
                //------------------------------
                m_retRtn = ImcApi.IMC_GetAxEncPos(Sys_Define.m_cardHandle, AxisID, dbAxisRetCommand);
                if (m_retRtn != ImcApi.EXE_SUCCESS)
                    Sys_Define.RecordMessageLog("API_ErrorRecord", "dllAPI : GetPosition  ,IMC_GetAxEncPos  Fail, NG_Code: 0x" + m_retRtn.ToString("x8"));

                if (m_retRtn == ImcApi.EXE_SUCCESS)
                    m_iNowCommandPPS = Convert.ToInt32(dbAxisRetCommand[0]);

                double dbRetPos = ((double)m_iNowCommandPPS) * db1Pluse_mm;
                return dbRetPos;
            }
            catch {
                return 0;
            }
        }
        public override double GetCommand()
        {
            try
            {
                int m_nNowCommandPPS = 999999999;
                UInt32 m_retRtn;
                short AxisID = (short)m_AxisID;
                double[] dbAxisRetCommand = { 0 };
                //------------------------------
                m_retRtn = ImcApi.IMC_GetAxPrfPos(Sys_Define.m_cardHandle, AxisID, dbAxisRetCommand);
                if (m_retRtn != ImcApi.EXE_SUCCESS)
                    Sys_Define.RecordMessageLog("API_ErrorRecord", "dllAPI : GetCommand  ,IMC_GetAxPrfPos  Fail, NG_Code: 0x" + m_retRtn.ToString("x8"));


                if (m_retRtn == ImcApi.EXE_SUCCESS)
                    m_nNowCommandPPS = Convert.ToInt32(dbAxisRetCommand[0]);

                double db1Pluse_mm = m_dbUnitRev / m_dbPluseRev;
                double dbRetCmd = ((double)m_nNowCommandPPS) * db1Pluse_mm;
                return dbRetCmd;
            }
            catch {
                return 0;
            }
        }
        /// <summary>
        /// 凌臣编码器模块
        /// </summary>
        /// <param name="nPPS"></param>
        /// <returns></returns>
        public override double GetPDOCommand()
        {
            try
            {
               
                UInt32 m_retRtn;
                short AxisID = (short)m_AxisID;
              
                byte[] target = new byte[4];
                //------------------------------
                ushort index = Convert.ToUInt16("6000", 16);
                m_retRtn = ImcApi.IMC_GetEcatSlavePdoData(Sys_Define.m_cardHandle, AxisID, index, 0, target);
                if (m_retRtn != ImcApi.EXE_SUCCESS)
                {
                    Sys_Define.RecordMessageLog("API_ErrorRecord", "获取Ecat从站PDO失败，错误码为：0x" + m_retRtn.ToString("x8"));
                }

                // 获取数据值解析显示
                string getData = string.Empty;
                for (int i = target.Length - 1; target.Length > i && i > 0; i--)
                {
                    getData += target[i].ToString("X2");
                    i--;
                    getData += target[i].ToString("X2");
                }

                int getDataNum = int.Parse(getData, NumberStyles.AllowHexSpecifier);

                double db1Pluse_mm = m_dbUnitRev / m_dbPluseRev;
                double dbRetCmd = ((double)getDataNum) * db1Pluse_mm;
                return dbRetCmd;
            }
            catch
            {
                return 0;
            }
        }
        //------------------------
        public override bool MotorDoHome()
        {
            try
            {
                UInt32 m_retRtn;
                short AxisID = (short)m_AxisID;
                int[] axisSts = { 0 };

                ImcApi.THomingPara tHomePara = new ImcApi.THomingPara();
                tHomePara.homeMethod = (short)m_HomeMode;
                tHomePara.lowVel = m_HomeLoSpeed;
                tHomePara.highVel = m_HomeHiSpeed;
                tHomePara.offset = 0;
                tHomePara.acc = (uint)m_dbHomeAccTime;
                tHomePara.overtime = 0;
                //------------------------------
                if (Sys_Define.m_bCloseAutoHomingFinish == false)
                {
                    m_retRtn=ImcApi.IMC_CloseAutoHomingFinish(Sys_Define.m_cardHandle);
                    if (m_retRtn != ImcApi.EXE_SUCCESS)
                        Sys_Define.RecordMessageLog("API_ErrorRecord", "dllAPI : MotorDoHome  ,IMC_CloseAutoHomingFinish  Fail, NG_Code: 0x" + m_retRtn.ToString("x8"));

                    Sys_Define.m_bCloseAutoHomingFinish = true;
                }

                m_retRtn = ImcApi.IMC_StartHoming(Sys_Define.m_cardHandle, AxisID, ref tHomePara);
                if (m_retRtn != ImcApi.EXE_SUCCESS)
                    Sys_Define.RecordMessageLog("API_ErrorRecord", "dllAPI : MotorDoHome  ,IMC_StartHoming  Fail, NG_Code: 0x" + m_retRtn.ToString("x8"));



                if (m_retRtn == ImcApi.EXE_SUCCESS)
                {
                    m_bisDoHome = true;
                    return true;
                }
                else
                    return false;
            }
            catch {
                return false;
            }

        }
        public override bool isHomeCompletedForAPI()
        {
            try
            {
                UInt32 m_retRtn;
                short AxisID = (short)m_AxisID;
                short pStatus = 0;
                //------------------------------
                m_retRtn = ImcApi.IMC_GetHomingStatus(Sys_Define.m_cardHandle, AxisID, ref pStatus);
                if (m_retRtn != ImcApi.EXE_SUCCESS)
                    Sys_Define.RecordMessageLog("API_ErrorRecord", "dllAPI : isHomeCompleted  ,IMC_GetHomingStatus  Fail, NG_Code: 0x" + m_retRtn.ToString("x8"));


                if (m_retRtn == ImcApi.EXE_SUCCESS)
                {
                    bool isHomeCompleted = (pStatus == 3) ? true : false;
                    if (isHomeCompleted)
                    {
                        m_retRtn=ImcApi.IMC_FinishHoming(Sys_Define.m_cardHandle, AxisID);
                        if (m_retRtn != ImcApi.EXE_SUCCESS)
                            Sys_Define.RecordMessageLog("API_ErrorRecord", "dllAPI : isHomeCompleted  ,IMC_FinishHoming  Fail, NG_Code: 0x" + m_retRtn.ToString("x8"));


                        return true;
                    }
                    else
                        return false;
                }

                return false;
            }
            catch {
                return false;
            }
        }
        public override bool isHomeCompleted()
        {
            return m_bHomeCompleted;
        }
        public override bool SetSevON(bool bOn)
        {
            try
            {
                UInt32 m_retRtn = 999;
                short AxisID = (short)m_AxisID;
                //------------------------------

                if (bOn)
                    m_retRtn = ImcApi.IMC_AxServoOn(Sys_Define.m_cardHandle, AxisID);
                else
                    m_retRtn = ImcApi.IMC_AxServoOff(Sys_Define.m_cardHandle, AxisID);


                if (m_retRtn != ImcApi.EXE_SUCCESS)
                {
                    if (bOn)
                        Sys_Define.RecordMessageLog("API_ErrorRecord", "dllAPI : SetSevON  ,IMC_AxServoOn  Fail, NG_Code: 0x" + m_retRtn.ToString("x8"));
                    else
                        Sys_Define.RecordMessageLog("API_ErrorRecord", "dllAPI : SetSevON  ,IMC_AxServoOff  Fail, NG_Code: 0x" + m_retRtn.ToString("x8"));

                    return false;
                }
                //-----------
                return true;
            }
            catch {
                return false;
            }
        }
        public override bool MotorStop()
        {
            try
            {
                UInt32 m_retRtn = 999;
                short AxisID = (short)m_AxisID;

                try
                {
                    if (m_bisDoHome)
                    {
                        m_retRtn = ImcApi.IMC_StopHoming(Sys_Define.m_cardHandle, AxisID, 1);
                        if (m_retRtn != ImcApi.EXE_SUCCESS)
                            Sys_Define.RecordMessageLog("API_ErrorRecord", "dllAPI : MotorStop  ,IMC_StopHoming  Fail, NG_Code: 0x" + m_retRtn.ToString("x8"));

                        m_retRtn = ImcApi.IMC_FinishHoming(Sys_Define.m_cardHandle, AxisID);
                        if (m_retRtn != ImcApi.EXE_SUCCESS)
                            Sys_Define.RecordMessageLog("API_ErrorRecord", "dllAPI : MotorStop  ,IMC_FinishHoming  Fail, NG_Code: 0x" + m_retRtn.ToString("x8"));

                        m_bisDoHome = false;
                    }
                    else {
                        ImcApi.TMtPara pAxMtPara = new ImcApi.TMtPara();                         
                        m_retRtn = ImcApi.IMC_GetAxMaxMtPara(Sys_Define.m_cardHandle, AxisID, ref pAxMtPara);
                        if (m_retRtn != ImcApi.EXE_SUCCESS)
                            Sys_Define.RecordMessageLog("API_ErrorRecord", "dllAPI : MotorStop  ,IMC_GetAxMaxMtPara  Fail, NG_Code: 0x" + m_retRtn.ToString("x8") + ", axNo:" + AxisID.ToString());

                        pAxMtPara.stopDec = 200000000;
                        m_retRtn = ImcApi.IMC_SetAxMaxMtPara(Sys_Define.m_cardHandle, AxisID, ref pAxMtPara);
                        if (m_retRtn != ImcApi.EXE_SUCCESS)
                            Sys_Define.RecordMessageLog("API_ErrorRecord", "dllAPI : MotorStop  ,IMC_SetAxMaxMtPara  Fail, NG_Code: 0x" + m_retRtn.ToString("x8") + ", axNo:" + AxisID.ToString());


                        m_retRtn = ImcApi.IMC_AxMoveStop(Sys_Define.m_cardHandle, AxisID, 0);
                        if (m_retRtn != ImcApi.EXE_SUCCESS)
                            Sys_Define.RecordMessageLog("API_ErrorRecord", "dllAPI : MotorStop  ,IMC_AxMoveStop  Fail, NG_Code: 0x" + m_retRtn.ToString("x8") + ", axNo:" + AxisID.ToString());
                        //---------------
                        if (Sys_Define.m_bCommandLogEnable)
                            Sys_Define.RecordMessageLog("Stop_ApiRecord", "dllAPI : MotorStop  ,IMC_AxMoveStop , NG_Code: 0x" + m_retRtn.ToString("x8") + ", axNo:" + AxisID.ToString());
                    }
                }
                catch (Exception)
                {
                    return false;
                }
                //----------------
                if (m_retRtn != ImcApi.EXE_SUCCESS)
                    return false;
                //----------------
                return true;
            }
            catch {
                return false;
            }
        }
        protected override bool MotorAMove(double dbPos, double dbSp = 100)
        {
            try
            {

                ushort ret;
                UInt32 m_retRtn1 = 999, m_retRtn2 = 999;
                short AxisID = (short)m_AxisID;

                double db1Pluse_mm = m_dbUnitRev / m_dbPluseRev;
                double dbMoveToPos = dbPos / db1Pluse_mm;
                int iMoveToPos = (int)dbMoveToPos;
                //------------------------
                //double dbTacc = (m_bisHiSpeed) ? m_dbHiAccTime : m_dbLoAccTime;
                //double dbTDes = (m_bisHiSpeed) ? m_dbHiDesTime : m_dbLoDesTime;
                //------------------------
                uint iSpeed = (m_bisHiSpeed) ? m_HiSpeed : m_LoSpeed;
                double dblSpeed = iSpeed * (dbSp / 100);
                double dbTacc = dblSpeed * 10;
                double dbTDes = dblSpeed * 10;
                //------------------------
                m_retRtn1 = ImcApi.IMC_SetSingleAxMvPara(Sys_Define.m_cardHandle, AxisID, dblSpeed, dbTacc, dbTDes);
                if (m_retRtn1 != ImcApi.EXE_SUCCESS)
                    Sys_Define.RecordMessageLog("API_ErrorRecord", "dllAPI : MotorAMove  ,IMC_SetSingleAxMvPara  Fail, NG_Code: 0x" + m_retRtn1.ToString("x8"));


                //------------------------
                if (m_retRtn1 == ImcApi.EXE_SUCCESS)
                    m_retRtn2 = ImcApi.IMC_StartPtpMove(Sys_Define.m_cardHandle, AxisID, iMoveToPos);

                if (m_retRtn2 != ImcApi.EXE_SUCCESS)
                    Sys_Define.RecordMessageLog("API_ErrorRecord", "dllAPI : MotorAMove  ,IMC_StartPtpMove  Fail, NG_Code: 0x" + m_retRtn2.ToString("x8"));
                //----------
                if (m_retRtn1 != ImcApi.EXE_SUCCESS || m_retRtn2 != ImcApi.EXE_SUCCESS)
                    return false;
                //----------
                return true;
            }
            catch {
                return false;
            }
        }
        protected override bool MotorRMove(double dbDist, double dbSp = 100)
        {
            try
            {
                ushort ret;
                UInt32 m_retRtn1 = 999, m_retRtn2 = 999;
                short AxisID = (short)m_AxisID;

                double db1Pluse_mm = m_dbUnitRev / m_dbPluseRev;
                double dbRMovePos = dbDist / db1Pluse_mm;
                int iRMoveToPos = (int)dbRMovePos;
                //------------------------
                //double dbTacc = (m_bisHiSpeed) ? m_dbHiAccTime : m_dbLoAccTime;
                //double dbTDes = (m_bisHiSpeed) ? m_dbHiDesTime : m_dbLoDesTime;
                //------------------------
                uint iSpeed = (m_bisHiSpeed) ? m_HiSpeed : m_LoSpeed;
                double dblSpeed = iSpeed * (dbSp / 100);
                double dbTacc = dblSpeed * 10;
                double dbTDes = dblSpeed * 10;
                //------------------------
                m_retRtn1 = ImcApi.IMC_SetSingleAxMvPara(Sys_Define.m_cardHandle, AxisID, dblSpeed, dbTacc, dbTDes);
                if (m_retRtn1 != ImcApi.EXE_SUCCESS)
                    Sys_Define.RecordMessageLog("API_ErrorRecord", "dllAPI : MotorRMove  ,IMC_SetSingleAxMvPara  Fail, NG_Code: 0x" + m_retRtn1.ToString("x8"));


                //------------------------
                if (m_retRtn1 == ImcApi.EXE_SUCCESS)
                    m_retRtn2 = ImcApi.IMC_StartPtpMove(Sys_Define.m_cardHandle, AxisID, iRMoveToPos, 1); //posType=1 ,相對位置移動

                if (m_retRtn2 != ImcApi.EXE_SUCCESS)
                    Sys_Define.RecordMessageLog("API_ErrorRecord", "dllAPI : MotorRMove  ,IMC_StartPtpMove  Fail, NG_Code: 0x" + m_retRtn2.ToString("x8"));


                //----------
                if (m_retRtn1 != ImcApi.EXE_SUCCESS || m_retRtn2 != ImcApi.EXE_SUCCESS)
                    return false;
                //----------
                return true;
            }
            catch {
                return false;
            }
        }
        public override bool isMotionDone()
        {
            try
            {
                bool bRet = false;
                UInt32 m_retRtn;
                short AxisID = (short)m_AxisID;
                int[] axisSts = { 0 };
                //------------------------------
                m_retRtn = ImcApi.IMC_GetAxSts(Sys_Define.m_cardHandle, AxisID, axisSts);
                if (m_retRtn != ImcApi.EXE_SUCCESS)
                    Sys_Define.RecordMessageLog("API_ErrorRecord", "dllAPI : isMotionDone  ,IMC_GetAxSts  Fail, NG_Code: 0x" + m_retRtn.ToString("x8"));

                if (m_retRtn == ImcApi.EXE_SUCCESS)
                {
                    bool bisBusy = ((axisSts[0] & 0x4) == 0x4) ? true : false;        //Bit2 ->Motor是否Busy
                    bool bisMotionDone = ((axisSts[0] & 0x8) == 0x8) ? true : false;  //Bit3 ->Motor到位TargetReach
                                                                                      //---------
                    if (m_PluseModule == 1)
                    {
                        if (!bisBusy)
                            bRet = true;
                    }
                    else
                    {
                        if (!bisBusy && bisMotionDone)
                            bRet = true;
                    }
                    return bRet;
                }
                return false;
            }
            catch {
                return false;
            }
        }
        public override bool isAlarm()
        {
            try
            {
                UInt32 m_retRtn;
                short AxisID = (short)m_AxisID;
                int[] axisSts = { 0 };
                //------------------------------
                m_retRtn = ImcApi.IMC_GetAxSts(Sys_Define.m_cardHandle, AxisID, axisSts);
                if (m_retRtn != ImcApi.EXE_SUCCESS)
                    Sys_Define.RecordMessageLog("API_ErrorRecord", "dllAPI : isAlarm  ,IMC_GetAxSts  Fail, NG_Code: 0x" + m_retRtn.ToString("x8"));

                if (m_retRtn == ImcApi.EXE_SUCCESS)
                {
                    bool bisAlarm = ((axisSts[0] & 0x1) == 0x1) ? true : false;        //Bit1 ->Motor 是否Alarm
                    if (bisAlarm)
                        return true;
                    else
                        return false;
                }

                return false;
            }
            catch {
                return false;
            }

        }
        public override bool isSevOn()
        {
            try
            {
                UInt32 m_retRtn;
                short AxisID = (short)m_AxisID;
                int[] axisSts = { 0 };
                //------------------------------
                m_retRtn = ImcApi.IMC_GetAxSts(Sys_Define.m_cardHandle, AxisID, axisSts);
                if (m_retRtn != ImcApi.EXE_SUCCESS)
                    Sys_Define.RecordMessageLog("API_ErrorRecord", "dllAPI : isSevOn  ,IMC_GetAxSts  Fail, NG_Code: 0x" + m_retRtn.ToString("x8"));


                if (m_retRtn == ImcApi.EXE_SUCCESS)
                {
                    bool bisSevOn = ((axisSts[0] & 0x2) == 0x2) ? true : false;        //Bit1 ->Motor 是否ServoON
                    if (bisSevOn)
                        return true;
                    else
                        return false;
                }

                return false;
            }
            catch {
                return false;
            }

        }
        public override bool isPEL() 
        {
            try {
                UInt32 m_retRtn;
                short AxisID = (short)m_AxisID;
                int[] axisSts = { 0 };
                //------------------------------
                m_retRtn = ImcApi.IMC_GetAxSts(Sys_Define.m_cardHandle, AxisID, axisSts);
                if (m_retRtn != ImcApi.EXE_SUCCESS)
                    Sys_Define.RecordMessageLog("API_ErrorRecord", "dllAPI : isPEL  ,IMC_GetAxSts  Fail, NG_Code: 0x" + m_retRtn.ToString("x8"));



                if (m_retRtn == ImcApi.EXE_SUCCESS)
                {
                    bool bisPEL = ((axisSts[0] & 0x10) == 0x10) ? true : false;        //Bit4 ->Motor 是否PEL ON
                    if (bisPEL)
                        return true;
                    else
                        return false;
                }

                return false;
            }catch
            {
                return false;
            }
        }
        public override bool isMEL() 
        {
            try
            {
                UInt32 m_retRtn;
                short AxisID = (short)m_AxisID;
                int[] axisSts = { 0 };
                //------------------------------
                m_retRtn = ImcApi.IMC_GetAxSts(Sys_Define.m_cardHandle, AxisID, axisSts);
                if (m_retRtn != ImcApi.EXE_SUCCESS)
                    Sys_Define.RecordMessageLog("API_ErrorRecord", "dllAPI : isMEL  ,IMC_GetAxSts  Fail, NG_Code: 0x" + m_retRtn.ToString("x8"));



                if (m_retRtn == ImcApi.EXE_SUCCESS)
                {
                    bool bisMEL = ((axisSts[0] & 0x20) == 0x20) ? true : false;        //Bit5 ->Motor 是否MEL ON
                    if (bisMEL)
                        return true;
                    else
                        return false;
                }

                return false;
            }
            catch {
                return false;
            }
        }

        public override bool isMELorPEL()
        {
            try
            {

                UInt32 m_retRtn;
                short AxisID = (short)m_AxisID;
                int[] axisSts = { 0 };
                //------------------------------
                m_retRtn = ImcApi.IMC_GetAxSts(Sys_Define.m_cardHandle, AxisID, axisSts);
                if (m_retRtn != ImcApi.EXE_SUCCESS)
                    Sys_Define.RecordMessageLog("API_ErrorRecord", "dllAPI : isMELorPEL  ,IMC_GetAxSts  Fail, NG_Code: 0x" + m_retRtn.ToString("x8"));



                if (m_retRtn == ImcApi.EXE_SUCCESS)
                {
                    bool bisPEL = ((axisSts[0] & 0x10) == 0x10) ? true : false;        //Bit4 ->Motor 是否PEL ON
                    bool bisMEL = ((axisSts[0] & 0x20) == 0x20) ? true : false;        //Bit5 ->Motor 是否MEL ON
                    if (bisPEL || bisMEL)
                        return true;
                    else
                        return false;
                }

                return false;
            }
            catch {
                return false;
            }
        }

        public override bool isHome()
        {
            try
            {
                UInt32 m_retRtn;
                short AxisID = (short)m_AxisID;
                int[] axisSts = { 0 };
                //------------------------------
                m_retRtn = ImcApi.IMC_GetAxSts(Sys_Define.m_cardHandle, AxisID, axisSts);
                if (m_retRtn != ImcApi.EXE_SUCCESS)
                    Sys_Define.RecordMessageLog("API_ErrorRecord", "dllAPI : isHome  , IMC_GetAxSts  Fail, NG_Code: 0x" + m_retRtn.ToString("x8"));

                if (m_retRtn == ImcApi.EXE_SUCCESS)
                {
                    bool bisHome = ((axisSts[0] & 0x2000) == 0x2000) ? true : false;        //Bit13 ->Motor 是否Home ON
                    if (bisHome)
                        return true;
                    else
                        return false;
                }

                return false;
            }
            catch {
                return false;
            }
        }
        public override string getErrorCode()
        {
            try
            {
                UInt32 m_retRtn;
                short AxisID = (short)m_AxisID;
                int[] axisSts = { 0 };
                short code = 0 ;
                string errorCode;
                //------------------------------
                m_retRtn = ImcApi.IMC_GetAxErrCode(Sys_Define.m_cardHandle, AxisID,ref code);
                errorCode = code.ToString("X6");
                if (m_retRtn != ImcApi.EXE_SUCCESS)
                    Sys_Define.RecordMessageLog("API_ErrorRecord", "dllAPI : getErrorCode , IMC_GetAxErrCode  Fail, NG_Code: 0x" + m_retRtn.ToString("x8"));

                if (m_retRtn == ImcApi.EXE_SUCCESS)
                {
                    return errorCode;
                }

                return "";
            }
            catch
            {
                return "";
            }
        }



    }
}
