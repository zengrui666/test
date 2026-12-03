using System;
using System.Timers;
using Inovance.InoMotionCotrollerShop.InoServiceContract.EtherCATConfigApi;

namespace MotionBase
{
    /// <summary>
    /// EtherCAT 主站健康监控。
    ///
    /// 每秒查询一次 IMC_GetECATMasterSts：
    /// - 只有返回成功且状态为 EC_MASTER_OP 才算在线；
    /// - 只有在状态发生变化时才触发 StatusChanged，避免刷屏；
    /// - 使用静态 Sys_Define.m_cardHandle，必须在卡初始化完成后启动。
    /// </summary>
    public sealed class CardHealthMonitor : IDisposable
    {
        private readonly Timer _timer;
        private readonly object _gate = new object();
        private bool _wasOnline;
        private bool _disposed;

        /// <summary>当前主站是否在线（OP）。</summary>
        public bool IsOnline { get; private set; }

        /// <summary>最近一次查询到的主站状态。</summary>
        public uint MasterStatus { get; private set; }

        /// <summary>在线状态发生变化时触发：参数为 (是否在线, 主站状态)。</summary>
        public event Action<bool, uint> StatusChanged;

        /// <summary>
        /// 创建健康监控。
        /// </summary>
        /// <param name="intervalMs">查询周期，默认 1000ms。</param>
        public CardHealthMonitor(int intervalMs = 1000)
        {
            _timer = new Timer(intervalMs);
            _timer.AutoReset = true;
            _timer.Elapsed += OnElapsed;
        }

        /// <summary>开始监控。</summary>
        public void Start()
        {
            _timer.Start();
        }

        /// <summary>停止监控。</summary>
        public void Stop()
        {
            _timer.Stop();
        }

        /// <summary>查询一次并更新状态。</summary>
        private void OnElapsed(object sender, ElapsedEventArgs e)
        {
            lock (_gate)
            {
                if (_disposed)
                {
                    return;
                }
            }

            uint status = 0;
            UInt32 ret = ImcApi.IMC_GetECATMasterSts(Sys_Define.m_cardHandle, ref status);
            bool online = ret == ImcApi.EXE_SUCCESS && status == ImcApi.EC_MASTER_OP;

            bool changed;
            lock (_gate)
            {
                IsOnline = online;
                MasterStatus = status;
                changed = online != _wasOnline;
                _wasOnline = online;
            }

            if (!changed)
            {
                return;
            }

            Sys_Define.RecordMessageLog(
                "CardHealth",
                online
                    ? "EtherCAT master online (OP)"
                    : "EtherCAT master offline/not OP, status=0x" + status.ToString("x8"));

            Action<bool, uint> handler = StatusChanged;
            if (handler != null)
            {
                handler(online, status);
            }
        }

        /// <summary>停止并释放定时器。</summary>
        public void Dispose()
        {
            lock (_gate)
            {
                if (_disposed)
                {
                    return;
                }
                _disposed = true;
            }

            _timer.Stop();
            _timer.Dispose();
        }
    }
}
