# NewProject — 干净框架骨架

这是从旧项目 `Cowain_AutoMotion` 抽出的新项目骨架，用于替换 `Machine/Process` 下的全部旧流程。

当前骨架可以编译、可以运行（仿真 IO），不依赖运动卡，适合先验证流程树、UI、日志、MES/HIVE 接口。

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
│  │   IMesClient
│  │   IHiveClient
│  │   IUiStatus
│  │   MesResult
│  └─ Cowain.Framework.Infrastructure/   # 基础实现
│      FileLogService
│      InMemoryConfigStore
│      NullMesClient
│      NullHiveClient
├─ Application/
│  ├─ NewProject.Machine/                # 机器根节点 + 空工位 + 仿真硬件
│  │   MachineRoot
│  │   EmptyStation
│  │   MachineContext
│  │   SimulationHardwareService
│  └─ NewProject.App/                    # WinExe 壳
│      Program
│      MainForm
└─ (引用) 2297/2297/MotionBase           # 现有流程引擎（Base / Drv*）
```

依赖方向：

```
NewProject.App
   ├─ NewProject.Machine
   ├─ Cowain.Framework.Infrastructure
   └─ Cowain.Framework.Abstractions
          ▲
          └─ MotionBase (Base / Drv*)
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
> 旧 `MotionBase` 仍使用旧式 csproj，通过 ProjectReference 引入。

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
- `IFlowContext` 注入：硬件、日志、配置、MES、HIVE、UI。
- 仿真 IO 与 WinForms 状态输出。
- SDK-style 分层项目，编译期强制 Framework/Application 依赖方向。

### 尚未接入
- 真实 MotionBase 硬件初始化（`StartInitial()`、`Machine.mdb`、EtherCAT 卡）。
- JSON 配置持久化（当前 `InMemoryConfigStore`）。
- 真实的 MES / HIVE 实现（当前 `NullMesClient` / `NullHiveClient`）。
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
   - `HIVE.HIVEInstance`
   - `HardWareControl` 静态查找

   全部通过 `IFlowContext` / 接口访问。

---

## 5.1 非阻塞等待（FlowWait）

旧项目常用 `timerDelay.Enabled` 表示“还在等待”。新骨架提供 `FlowWait`，语义更直观：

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

## 6. 接入真实硬件的下一步

1. **实现 `MotionHardwareService : IHardwareService`**
   - 基于 `MotionBase.DrvIO` / `DrvMotor` / `DrvValve`。
   - 保留按名称查找，但启动时校验名称是否存在于 `Machine.mdb`。
2. **替换调度器**
   - 当前 `MachineRoot` 使用自有 `SchedulerLoop`，避免无卡环境启动 EtherCAT。
   - 真机版本可改为 `StartInitial()` / `StartStepCycle()`，或继续使用自有调度器并单独初始化硬件。
3. **接入配置**
   - 用 JSON 实现替换 `InMemoryConfigStore`。
   - 参考旧项目 `JsonHelper` 的主文件 + 开机备份机制。
4. **接入 MES/HIVE**
   - 把旧项目 `Mes/Core`、`Mes/Tool`、`Mes/Hive` 中通用部分迁入 `Cowain.Framework.Mes`。
   - 用 `IMesClient` / `IHiveClient` 接口适配，避免工位直接依赖 `HTTPRequest` 或静态单例。
5. **拆分 UI**
   - 当前 `MainForm` 是骨架壳。
   - 后续可把旧 `frm_Main` / `SettingForm` 的通用部分迁入 `Cowain.Framework.UI`，业务页面放回 `NewProject.App`。

---

## 7. 设计约束

1. `Framework` 不得引用 `Application`。
2. 工位流程不得直接访问窗体、静态配置或单例。
3. 每个工位只通过 `IFlowContext` 获取依赖。
4. 新流程不要复制旧 `Machine/Process` 代码后修改；从空工位模板开始。
5. 涉及安全门、急停、互锁的逻辑必须单独评审，不随普通流程重构一起改。
