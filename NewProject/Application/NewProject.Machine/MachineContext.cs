using Cowain.Framework;

namespace NewProject.Machine
{
    public sealed class MachineContext : IFlowContext
    {
        public MachineContext(
            IHardwareService hardware,
            ILogService log,
            IConfigStore config,
            IMesClient mes,
            IHiveClient hive,
            IUiStatus ui)
        {
            Hardware = hardware;
            Log = log;
            Config = config;
            Mes = mes;
            Hive = hive;
            Ui = ui;
        }

        public IHardwareService Hardware { get; private set; }
        public ILogService Log { get; private set; }
        public IConfigStore Config { get; private set; }
        public IMesClient Mes { get; private set; }
        public IHiveClient Hive { get; private set; }
        public IUiStatus Ui { get; private set; }
    }
}
