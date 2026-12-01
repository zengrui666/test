using Cowain_AutoMotion.UI;
using Cowain_AutoMotion.Machine;
using Cowain_AutoMotion.Mes;
using Cowain_AutoMotion.Infrastructure;
using Cowain_AutoMotion.Shared;
using MotionBase;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using static Cowain_AutoMotion.Infrastructure.SQLSugarHelper;

namespace Cowain_AutoMotion.Machine
{
    public class clsPointsMoveManage : Base
    {
        public Dictionary<string, clsPointMove> pointThreads = new Dictionary<string, clsPointMove>();
        public clsPointsMoveManage() : base()
        {
            foreach (var item in MachineDataDefine.machineDatas)
            {
                clsPointMove clsPointMove = new clsPointMove();
                AddBase(ref clsPointMove.m_NowAddress);
                pointThreads.Add(item.CName, clsPointMove);
            }
        }
        public bool getPointIdel(EnumParam_Point point)
        {
            string CName = point.ToString();
            foreach (var item in pointThreads)
            {
                if (item.Key == CName)
                {
                    return item.Value.isIDLE();
                }
            }
            return false;
        }
        public bool movePoint(EnumParam_Point point)
        {
            string CName = point.ToString();
            MachineData machineData = null;
            foreach (var item in pointThreads)
            {
                if (item.Key == CName)
                {
                    foreach (var item11 in MachineDataDefine.machineDatas)
                    {
                        if (item11.CName == CName)
                        {
                            machineData = item11;
                        }
                    }
                    item.Value.Action(0, machineData);
                    return true;
                }
            }
            if(machineData==null)
            {
                clsPointMove clsPointMove = new clsPointMove();
                AddBase(ref clsPointMove.m_NowAddress);
                pointThreads.Add(CName, clsPointMove);
                movePoint(point);
            }
            return false;
        }
        public override void Stop()
        {
            foreach (var item in pointThreads)
            {
                item.Value.Stop();
            }
            base.Stop();
        }
    }
}
