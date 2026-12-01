using System.Diagnostics;

namespace NewProject.Machine
{
    /// <summary>
    /// 非阻塞等待辅助类，替代旧项目里 timerDelay 的“等待 N 毫秒”用法。
    ///
    /// 用法：
    /// 1. 进入等待步骤时调用 Start(ms)；
    /// 2. 每个 StepCycle 检查 IsWaiting；
    /// 3. 流程停止/回 Home 时调用 Cancel()。
    ///
    /// 与旧 timerDelay 的区别：
    /// - 不依赖 System.Timers.Timer，不占用线程池线程；
    /// - 使用 Stopwatch 单调计时，不受系统时间调整影响；
    /// - 只在调度线程里读写，不存在定时器回调的跨线程问题；
    /// - 精度受调度周期影响（新骨架约 10ms），与旧项目的轮询精度相当。
    /// </summary>
    public sealed class FlowWait
    {
        /// <summary>进程级单调时钟，所有 FlowWait 共享。</summary>
        private static readonly Stopwatch Clock = Stopwatch.StartNew();

        /// <summary>
        /// 等待截止时间（Clock.ElapsedMilliseconds 的绝对毫秒值）。
        /// 0 表示没有在等待。
        /// </summary>
        private long _deadline;

        /// <summary>
        /// true：还在等待；
        /// false：已到期或已取消。
        /// </summary>
        public bool IsWaiting
        {
            get { return Clock.ElapsedMilliseconds < _deadline; }
        }

        /// <summary>
        /// 开始等待指定毫秒数。
        /// 重复调用会覆盖上一次的截止时间，不会叠加。
        /// </summary>
        public void Start(int milliseconds)
        {
            _deadline = Clock.ElapsedMilliseconds + milliseconds;
        }

        /// <summary>
        /// 取消等待，使 IsWaiting 立即变为 false。
        /// 停止/回 Home/异常退出等待步骤时调用。
        /// </summary>
        public void Cancel()
        {
            _deadline = 0;
        }
    }
}
