using Cowain_AutoMotion.UI;
using Cowain_AutoMotion.Machine;
using Cowain_AutoMotion.Mes;
using Cowain_AutoMotion.Infrastructure;
using Cowain_AutoMotion.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Cowain_AutoMotion.Mes
{
    /// <summary>
    /// MES流程基础类
    /// </summary>
    public class MESFlowBase
    {
        /// <summary>
        /// 构造方法
        /// </summary>
        public MESFlowBase()
        {
            Thread th = new Thread(() =>
            {
                while (true)
                {
                    //执行步骤循环
                    StepLoop();
                    Thread.Sleep(5);
                }
            });
            th.IsBackground = true;
            th.Start();
        }

        //流程参数
        public Dictionary<string, string> parameters;

        /// <summary>
        /// 虚方法-步骤循环,子类需要重新实现
        /// </summary>
        virtual public void StepLoop() { }

        /// <summary>
        /// 虚方法-判断流程是否执行完成,子类需要重新覆盖
        /// </summary>
        virtual public bool IsIdle()
        {
            return false;
        }
    }
}
