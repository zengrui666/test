# NewProject — 干净框架骨架

这是新项目的独立骨架，已从旧项目解耦：流程引擎、驱动、运行数据和原生依赖都已复制进 `NewProject`。

当前骨架可以编译、可以运行（仿真 IO），不依赖运动卡，适合先验证流程树、UI、日志。

---

## 1. 目录结构

```
NewProject/
├─ NewProject.sln
├─ Framework/
│  ├─ Cowain.Framework.Abstractions/     # 接口层，不依赖任何实现
│  │   IFlowContext
│  │   IHardwareService
│  │   ILogService
│  │   IConfigStore
│  │   IUiStatus
│  ├─ Cowain.Framework.Infrastructure/   # 基础实现
│  │   FileLogService
│  │   InMemoryConfigStore
│  └─ Cowain.Framework.Motion/           # 自带流程引擎/驱动(namespace MotionBase)
│      Base / Drv* / ImcApi
│      OpenOffice/AddMDBMachineData.cs
├─ Application/
│  ├─ NewProject.Machine/                # 机器根节点 + 工位 + 硬件服务
│  │   MachineRoot                       # 仿真模式
│  │   HardwareMachineRoot               # 真机模式(StartInitial + 单线程 Tick)
│  │   EmptyStation                      # 空工位模板
│  │   MachineContext
│  │   SimulationHardwareService         # 仿真 IO
│  │   MotionHardwareService             # 真机 IO(Cowain.Framework.Motion 静态列表)
│  │   MachinePaths                      # 查找 Data\Machine.mdb
│  │   FlowWait                          # 非阻塞等待
│  │   EnumParam                         # 硬件枚举(自带)
│  └─ NewProject.App/                    # WinExe 壳
│      Program
│      MainForm
│      HardwareTestForm                  # 真机 IO 测试页
├─ ThirdParty/
│  ├─ NPOI/                              # NPOI DLL
│  └─ Hardware/                          # 原生 DLL 本地放置 + deviceconfig/systemconfig
└─ Data/
   ├─ Machine.mdb                        # 硬件/IO/电机定义
   ├─ WorkData/MYTEST.xml                # 工作数据
   └─ Config/ERROR.xls                   # 电机/阀错误码表
```

依赖方向：

```
NewProject.App
   ├─ NewProject.Machine
   ├─ Cowain.Framework.Infrastructure
   └─ Cowain.Framework.Abstractions
          ▲
          └─ Cowain.Framework.Motion (Base / Drv*)
```

**Framework 不引用 Application。** 新工位只依赖 `IFlowContext`。

---

## 2. 构建

在仓库根目录执行：

```bat
dotnet restore NewProject/NewProject.sln -p:Platform=x64

"C:\Program Files\Microsoft Visual Studio\2022\Community\MSBuild\Current\Bin\MSBuild.exe" ^
  NewProject/NewProject.sln /t:Build /p:Configuration=Debug /p:Platform=x64
```

输出：

```
NewProject/Application/NewProject.App/bin/x64/Debug/net48/NewProject.App.exe
```

Release：

```bat
... /p:Configuration=Release /p:Platform=x64
```

> 新项目是 SDK-style `net48` 项目；首次构建必须 restore 一次。
> 解决方案已自包含：不引用旧项目、`2297` 目录或旧 bin。

---

## 3. 运行

直接运行 `NewProject.App.exe`。

界面按钮：

| 按钮 | 行为 |
|---|---|
| 初始化 | `MachineRoot.Initialize()` + 启动流程调度线程 |
| 回 Home | 停止后执行 `DoHomeStep` |
| 启动 | 置位仿真输入“允许启动”，开始自动循环 |
| 暂停/继续 | 暂停/恢复调度线程 |
| 停止 | 清输入、停止根节点和工位 |

`EmptyStation` 每 500ms 完成一次“动作”，日志写入：

```
<exe目录>\logs\NewProject-yyyyMMdd.log
```

---

## 4. 当前骨架的边界

### 已实现
- 流程树：`MachineRoot -> EmptyStation`，继承 `MotionBase.Base`。
- 自有 `FlowScheduler`（10ms 调度整棵树）。
- Home / Auto / Pause / Stop 生命周期。
- `IFlowContext` 注入：硬件、日志、配置、UI。
- 仿真 IO 与 WinForms 状态输出。
- SDK-style 分层项目，编译期强制 Framework/Application 依赖方向。

### 尚未接入
- 真实 MotionBase 硬件初始化（`StartInitial()`、`Machine.mdb`、EtherCAT 卡）。
- JSON 配置持久化（当前 `InMemoryConfigStore`）。
- 具体工位流程（`Machine/Process` 旧代码已不在此项目内）。

---

## 5. 如何新增一个工位

1. 在 `NewProject.Machine`（或后续拆出的 `NewProject.Flows`）新建类：
   ```csharp
   public sealed class MyStation : Base
   {
       public MyStation(Base parent, IFlowContext ctx)
           : base(parent, 0, "MyStation", "我的工位", 0) { ... }

       public override void StepCycle(ref double dbTime) { ... }
       public override void HomeCycle(ref double dbTime) { ... }
   }
   ```
2. 在 `MachineRoot` 构造函数中创建并 `AddBase`：
   ```csharp
   _myStation = new MyStation(this, ctx);
   AddBase(ref _myStation.m_NowAddress);
   ```
3. 不要在工位里直接访问：
   - `frm_Main.GetInstance()`
   - `MachineDataDefine` 全局静态字段
   - `HardWareControl` 静态查找

   全部通过 `IFlowContext` / 接口访问。

---

## 5.1 非阻塞等待（FlowWait）

传统写法常用 `timerDelay.Enabled` 表示“还在等待”。新骨架提供 `FlowWait`，语义更直观：

```csharp
private readonly FlowWait _wait = new FlowWait();

private enum Step { Start = 0, 等待1秒, 完成 }

public override void StepCycle(ref double dbTime)
{
    switch ((Step)m_nStep)
    {
        case Step.Start:
            _wait.Start(1000);          // 开始等待 1 秒
            m_nStep = (int)Step.等待1秒;
            break;

        case Step.等待1秒:
            if (_wait.IsWaiting)
            {
                return;                 // 未到时间，本次 tick 结束
            }
            m_nStep = (int)Step.完成;
            break;

        case Step.完成:
            m_nStep = (int)Step.Start;
            break;
    }
}
```

规则：
- 进入等待步骤时调用 `Start(ms)`；
- 每个 tick 用 `IsWaiting` 判断；
- `Stop()` / `HomeCycle()` 时调用 `Cancel()`，避免残留等待；
- 不要在 `StepCycle` 里 `Thread.Sleep`。

`EmptyStation` 已经用它实现“动作保持 500ms”。

## 5.2 多工位时的启动 / 回原 / 停止

- **停止**：`MachineRoot.Stop()` 使用 `StopSubtree` 递归停止所有子节点，确保任何工位都能尽快停下。
- **启动**：不要递归调用所有子节点的 `DoStep`。由根节点在 `StepCycle` 中按安全条件和工艺顺序逐个启动。
- **回原**：不要递归调用所有子节点的 `DoHomeStep`。由根节点在 `HomeCycle` 中按“安全位 → 缩回气缸 → 轴回原点”的顺序编排。
- 每个子节点只有在“待命且前置条件满足”时才能 `DoStep/DoHomeStep`。

`MachineRoot.StepCycle` / `HomeCycle` 的注释里保留了多工位编排示例。

## 5.3 真机硬件测试

主界面点击「硬件测试」打开 `HardwareTestForm`：

1. 自动从 exe 目录向上查找 `Data\Machine.mdb`（构建时会复制到输出目录）；
2. 点击「初始化硬件」后，`HardwareMachineRoot` 调用 `Cowain.Framework.Motion` 的 `StartInitial()`：
   - 创建 EtherCAT 卡；
   - 加载 Machine.mdb 的 IO/电机/阀；
   - 启动 Base 根 CycleThread（唯一调度线程）；
3. 初始化完成后：
   - 左侧列出所有输入 IO，并每 200ms 刷新 ON/OFF；
   - 右侧列出所有输出 IO，勾选即可切换。

说明：
- `HardwareMachineRoot.Cycle` 重写为「根节点 + 递归 Tick 子节点」，仍保持单线程调度。
- 初始化前会创建 `clsMotors` / `clsCylinders` / `clsIO_Ports` 读取 MDB，填充 `MotorList` / `ValveList` / `IOList`；`CreateChildStepThreads=false` 阻止 Base 创建旧式节点线程。
- 工位必须在 `InitializeHardware()` 完成后再 `AddStation`，避免 Base 给工位创建独立线程。
- `NewProject.App.csproj` 会把 `ThirdParty\Hardware` 下的 DLL/XML 复制到输出目录，并把 `Data\` 复制到输出目录。
- `ThirdParty\Hardware\*.dll` 不纳入 Git（EtherCAT DLL 各约 98MB），请按 `ThirdParty\Hardware\README.md` 从汇川驱动目录放置。
- 开卡失败会记录最后阶段/返回码；初始化成功后启动 `CardHealthMonitor`，每秒检查主站是否处于 OP，掉线/非 OP 时通过 UI 报警。
- 没有运动卡时，初始化会超时并提示；仿真模式不受影响。

## 5.4 轴 / IO / 气缸调用

工位中通过 `IFlowContext` 获取硬件：

```csharp
// IO：name 与 Machine.mdb 的 CName 一致
bool ready = _ctx.Hardware.GetInput("启动按钮");
_ctx.Hardware.SetOutput("指示灯", true);

// 轴 / 气缸：需要真机实现 IMotionHardwareService
var motion = (IMotionHardwareService)_ctx.Hardware;

motion.MoveMotorAbsolute("Y1", 100.0, 50);
motion.MoveMotorRelative("Z1", -5.0, 30);
motion.HomeMotor("Y1");
bool motorIdle = motion.IsMotorIdle("Y1");
double pos = motion.GetMotorPosition("Y1");

motion.OpenValve("夹爪气缸");
motion.CloseValve("夹爪气缸");
bool valveIdle = motion.IsValveIdle("夹爪气缸");
```

名称必须与 `Machine.mdb` 中的 CName 一致，可使用：

```csharp
motion.GetMotorNames();
motion.GetValveNames();
```

或在定义中引用 `EnumParam_Axis` / `EnumParam_Valve` 的 `ToString()`。
仿真模式下 `SimulationHardwareService` 目前只实现 IO，轴/气缸需要后续补一个仿真实现。

## 6. 接入真实硬件的下一步

已完成：
- `MotionHardwareService`：基于 `Cowain.Framework.Motion` 静态 IO 列表实现 `IHardwareService`。
- `HardwareMachineRoot`：`StartInitial()` 初始化真机 + 单线程 Tick。
- `HardwareTestForm`：输入/输出 IO 手动测试。
- `CardHealthMonitor`：主站 OP 状态监控与掉线提示。
- `DrvECatIO`：IO 编号缓存 + 错误日志 5 秒限频。
- `ErrorCodeTable`：ERROR.xls 只解析一次，供电机/阀共享。
- `EnumParam`：已随项目自带，名称与 `Data\Machine.mdb` 保持一致。

下一步：
1. **实现新机台工位流程**
   - 提供新机台的工位列表、动作顺序、互锁/安全条件。
   - 每个工位继承 `Base`，只使用 `IFlowContext`。
   - 在 `InitializeHardware()` 完成后通过 `AddStation` 加入。
2. **扩展硬件服务**
   - 增加 `IMotor` / `IValve` / `IPoint`，用于轴点动、气缸动作和点位示教。
3. **接入配置**
   - 用 JSON 实现替换 `InMemoryConfigStore`。
   - 参考“主文件 + 开机备份”的 JSON 持久化模式。
4. **拆分 UI**
   - 当前 `MainForm` 是骨架壳。
   - 后续可把旧 `frm_Main` / `SettingForm` 的通用部分迁入 `Cowain.Framework.UI`，业务页面放回 `NewProject.App`。

---

## 7. 设计约束

1. `Framework` 不得引用 `Application`。
2. 工位流程不得直接访问窗体、静态配置或单例。
3. 每个工位只通过 `IFlowContext` 获取依赖。
4. 新流程不要复制旧 `Machine/Process` 代码后修改；从空工位模板开始。
5. 涉及安全门、急停、互锁的逻辑必须单独评审，不随普通流程重构一起改。
