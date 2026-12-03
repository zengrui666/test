using System.Diagnostics;
using System.Threading;
using Cowain.Framework;
using Cowain_AutoMachine.Flow.IO_Cylinder;
using Cowain_AutoMachine.Flow.IO_Cylinder_Motor;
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
    /// 这样仍保持“单线程 Tick”的模型，同时复用 Cowain.Framework.Motion 的硬件初始化。
    /// </summary>
    public sealed class HardwareMachineRoot : Base
    {
        /// <summary>流程上下文（日志、UI、配置等）。</summary>
        private readonly IFlowContext _ctx;

        /// <summary>运行时路径（Machine.mdb / WorkData）。</summary>
        private readonly MachinePaths _paths;

        /// <summary>是否已经成功完成硬件初始化。</summary>
        private bool _initialized;

        /// <summary>EtherCAT 主站健康监控；初始化成功后启动。</summary>
        private CardHealthMonitor _health;

        /// <summary>电机表加载节点：读取 MDB 并创建 DrvMotor。</summary>
        private clsMotors _motorLoader;

        /// <summary>气缸/阀表加载节点：读取 MDB 并创建 DrvValve。</summary>
        private clsCylinders _cylinderLoader;

        /// <summary>IO 表加载节点：读取 MDB 并创建 DrvIO。</summary>
        private clsIO_Ports _ioLoader;

        /// <summary>是否已经创建过硬件加载节点。</summary>
        private bool _loadersCreated;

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

            // 新框架使用根节点单线程递归 Tick，不让 Base 给每个节点创建线程。
            CreateChildStepThreads = false;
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

            // 先读取 MDB 表并创建 DrvMotor/DrvValve/DrvIO。
            // 这些节点不创建独立线程，后续由本类 Cycle 递归 Tick。
            CreateHardwareLoaders();

            StartInitial();

            Stopwatch watch = Stopwatch.StartNew();
            int retCode = 0;

            while (watch.ElapsedMilliseconds < timeoutMs)
            {
                // 既要求流程初始化完成，也要求返回码为 Initial成功。
                if (GetInitCompleted() && GetInitialStatus(ref retCode))
                {
                    _initialized = true;
                    StartHealthMonitor();
                    _ctx.Ui.SetMachineState("待命");
                    _ctx.Ui.Log("硬件初始化完成");
                    return true;
                }

                Thread.Sleep(50);
            }

            _ctx.Ui.SetMachineState("初始化失败");
            string detail = string.IsNullOrEmpty(DrvECatCard.LastErrorMessage)
                ? "返回码: " + retCode
                : DrvECatCard.LastErrorMessage;
            _ctx.Ui.ShowError("硬件初始化超时: " + detail);
            return false;
        }

        /// <summary>
        /// 创建硬件表加载节点：
        /// - clsMotors 读取 Motors 表并创建 DrvMotor；
        /// - clsCylinders 读取 Cylinders 表并创建 DrvValve；
        /// - clsIO_Ports 读取 InPuts/OutPuts 表并创建 DrvIO。
        ///
        /// 这些节点本身也会加入 ChildList，Base.DoThread 会加载它们的参数；
        /// CreateChildStepThreads=false 保证不会给它们创建独立线程。
        /// </summary>
        private void CreateHardwareLoaders()
        {
            if (_loadersCreated)
            {
                return;
            }

            _loadersCreated = true;

            _motorLoader = new clsMotors(this, 0, _paths.MachineMdb, "", 2000);
            AddBase(ref _motorLoader.m_NowAddress);

            _cylinderLoader = new clsCylinders(this, 0, _paths.MachineMdb, "", 2000);
            AddBase(ref _cylinderLoader.m_NowAddress);

            _ioLoader = new clsIO_Ports(this, 0, _paths.MachineMdb, "", 2000);
            AddBase(ref _ioLoader.m_NowAddress);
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

        /// <summary>
        /// 启动主站健康监控。只在初始化成功后调用一次。
        /// </summary>
        private void StartHealthMonitor()
        {
            if (_health != null)
            {
                return;
            }

            _health = new CardHealthMonitor(1000);
            _health.StatusChanged += OnCardHealthChanged;
            _health.Start();
        }

        /// <summary>
        /// 主站状态变化：
        /// - 恢复 OP：写日志并回到待命状态；
        /// - 掉线/非 OP：写日志、提示 UI，由上层决定是否停机。
        /// </summary>
        private void OnCardHealthChanged(bool online, uint status)
        {
            if (online)
            {
                _ctx.Log.Info("EtherCAT 主站恢复 OP");
                _ctx.Ui.SetMachineState("待命");
                return;
            }

            string message = "EtherCAT 主站异常，状态=0x" + status.ToString("x8");
            _ctx.Log.Error(message);
            _ctx.Ui.SetMachineState("主站异常");
            _ctx.Ui.ShowError(message);
        }

        /// <summary>
        /// 关闭健康监控。窗体/程序退出时调用。
        /// </summary>
        public void Shutdown()
        {
            if (_health == null)
            {
                return;
            }

            _health.StatusChanged -= OnCardHealthChanged;
            _health.Stop();
            _health.Dispose();
            _health = null;
        }
    }
}
