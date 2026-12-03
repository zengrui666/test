using System.Diagnostics;
using System.Threading;
using Cowain.Framework;
using MotionBase;

namespace NewProject.Machine
{
    /// <summary>
    /// 真机模式的机器根节点。
    ///
    /// 与仿真模式的区别：
    /// - 使用 MotionBase.StartInitial() 创建 EtherCAT 卡并加载 Machine.mdb；
    /// - 复用 Base 的根 CycleThread 作为唯一调度线程，不启动自己的 SchedulerLoop；
    /// - 重写 Cycle：先执行根节点自身，再递归 Tick 所有子节点；
    /// - 工位在初始化完成后再 AddStation，避免 Base 为旧子节点创建独立步骤线程。
    ///
    /// 这样仍保持“单线程 Tick”的模型，同时复用旧项目的硬件初始化。
    /// </summary>
    public sealed class HardwareMachineRoot : Base
    {
        /// <summary>流程上下文（日志、UI、配置等）。</summary>
        private readonly IFlowContext _ctx;

        /// <summary>运行时路径（Machine.mdb / WorkData）。</summary>
        private readonly MachinePaths _paths;

        /// <summary>是否已经成功完成硬件初始化。</summary>
        private bool _initialized;

        /// <summary>
        /// 创建真机根节点。
        /// 此时只设置路径，不启动初始化线程。
        /// </summary>
        public HardwareMachineRoot(IFlowContext ctx, MachinePaths paths)
            : base()
        {
            _ctx = ctx;
            _paths = paths;

            // Base 初始化线程会读取这两个路径。
            SetMachineDataPath(paths.MachineMdb);
            m_strWorkPath = paths.WorkDataFile;
        }

        /// <summary>
        /// 初始化真机硬件：创建 EtherCAT 卡、读取 Machine.mdb、启动根 CycleThread。
        ///
        /// 该方法会阻塞等待初始化完成，建议在后台 Task 中调用，
        /// 不要在 UI 线程直接调用（否则界面会卡住）。
        /// </summary>
        /// <param name="timeoutMs">等待超时时间（毫秒）。</param>
        /// <returns>初始化成功返回 true。</returns>
        public bool InitializeHardware(int timeoutMs = 30000)
        {
            if (_initialized)
            {
                return true;
            }

            _ctx.Ui.SetMachineState("硬件初始化中");
            _ctx.Ui.Log("开始初始化硬件: " + _paths.MachineMdb);

            StartInitial();

            Stopwatch watch = Stopwatch.StartNew();
            int retCode = 0;

            while (watch.ElapsedMilliseconds < timeoutMs)
            {
                // 既要求流程初始化完成，也要求返回码为 Initial成功。
                if (GetInitCompleted() && GetInitialStatus(ref retCode))
                {
                    _initialized = true;
                    _ctx.Ui.SetMachineState("待命");
                    _ctx.Ui.Log("硬件初始化完成");
                    return true;
                }

                Thread.Sleep(50);
            }

            _ctx.Ui.SetMachineState("初始化失败");
            _ctx.Ui.ShowError("硬件初始化超时，返回码: " + retCode);
            return false;
        }

        /// <summary>
        /// 在硬件初始化完成后添加工位。
        ///
        /// 必须在 InitializeHardware 之后调用：
        /// - 初始化时 ChildList 为空，Base 不会给工位创建独立线程；
        /// - 之后由本类的 Cycle 递归 Tick 工位，保持单线程调度。
        /// </summary>
        public void AddStation(Base station)
        {
            AddBase(ref station.m_NowAddress);
            station.Init();
        }

        /// <summary>
        /// 根节点周期：Base 的根线程每约 15ms 调用一次。
        ///
        /// 1. base.Cycle 处理根节点自身的自动/回 Home 状态；
        /// 2. 递归 Tick 所有子节点，保持单线程顺序推进。
        /// </summary>
        public override void Cycle(ref double dbTime)
        {
            base.Cycle(ref dbTime);

            foreach (Base child in ChildList.Values)
            {
                Tick(child, ref dbTime);
            }
        }

        /// <summary>递归调用一个子节点及其所有后代。</summary>
        private static void Tick(Base node, ref double dt)
        {
            node.Cycle(ref dt);

            foreach (Base child in node.ChildList.Values)
            {
                Tick(child, ref dt);
            }
        }
    }
}
