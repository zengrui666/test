# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## Project overview

`Cowain_AutoMotion` is a legacy **.NET Framework 4.8 WinForms (x64 only)** industrial machine-control application for a two-gantry, dual-station adhesive dispenser (点胶机). It drives an Inovance IMC EtherCAT motion card, MS Access configuration databases, MySQL production data, and integrates with a customer MES / PDCA / HIVE (立讯) manufacturing backend. The UI and comments are primarily Chinese, with CN/UK/VN localization. There is no automated test project and no CI configuration.

## Build & run

The solution is `Cowain_AutoMotion.sln` at the repo root.

Visual Studio 2022 Community is installed; `msbuild` is not on PATH. From a Developer PowerShell / cmd:

```bat
"C:\Program Files\Microsoft Visual Studio\2022\Community\MSBuild\Current\Bin\MSBuild.exe" Cowain_AutoMotion.sln /t:Build /p:Configuration=Debug /p:Platform=x64
```

- Build **Debug|x64** (or Release|x64). The code is x64-only: `MotionBase.ImcApi` P/Invokes `IMC_API_x64.dll`. Some projects map the `x64` solution platform to Any CPU internally, which is fine; do not produce 32-bit builds.
- Output: `Cowain_AutoMotion\bin\x64\Debug\Cowain_AutoMotion.exe`. Most third-party DLLs (HslCommunication, SqlSugar, NPOI, DotNetty, IMC API, etc.) are checked into this `bin` folder. Charts use the built-in `System.Windows.Forms.DataVisualization` assembly.
- Third-party references resolve from `bin\x64\Debug`; the three former `..\packages` HintPaths (`Microsoft.Bcl.HashCode`, `System.IO.FileSystem.Primitives`, `System.Runtime.CompilerServices.Unsafe`) now also point there. `lixun_upload_HIVE` resolves Newtonsoft.Json/RestSharp from its own `bin\Debug`. A clean checkout still needs those `bin` folders (or a NuGet restore) to compile.
- Run the EXE **in place** from `Cowain_AutoMotion\bin\x64\Debug`. Startup derives the repo root by literally replacing `\Cowain_AutoMotion\bin\x64\Debug` in `Directory.GetCurrentDirectory()`; moving/renaming the output folder breaks all data/config paths.
- For a clean verification use `/t:Rebuild`. A full rebuild currently succeeds with **0 errors** (legacy code emits ~450 warnings; they are pre-existing).

Runtime prerequisites (beyond normal Windows/VS): 64-bit **Microsoft ACE OLEDB 12.0** provider (Access `.mdb`), a configured **MySQL** server, the Inovance motion-card driver plus `IMC_API_x64.dll`, serial ports for scanners, and network access to MES/PDCA/HIVE. The app also reads/writes `C:\Hive\LatestHiveState.ini` (see `HIVE放C盘`) and logs HIVE traffic under `D:\DATA\HIVE Log\` and `D:\DATA\HIVE记录\`; these directories matter for machine-state reporting.

There is no lint or test command.

## Architecture

### Startup

`Cowain_AutoMotion/Program.cs`:

1. Sets the HslCommunication authorization code and enforces a single instance.
2. Computes `Program.StrBaseDic` (`DataBaseData\CowainConfig\ParamFile`) and `Program.AccessControl` (`DataBaseData\CowainConfig\Access Control`) from the current directory.
3. Loads static parameter/state singletons: `MESDataDefine.initial()` (loads MES/HIVE templates and MES params), `MachineDataDefine.ReadParams()`, `HIVEDataDefine.ReadParams()`.
4. `Connections.Instance.initial()` opens all configured serial/TCP connections (from `ConnectionControlParam.json`); `MySqlSQLSugar.InitMysql()` connects MySQL.
5. Runs the singleton main form `frm_Main.GetInstance()`.

`frm_Main`'s constructor creates `MachineDataDefine.pMachine = new clsMachine()` **before** `InitializeComponent()`, then shows `frm_LoadingDlg` while `clsMachine` initializes. The main form now hosts two top-level views under `UI\Pages`: `HomeForm` and `SettingForm`; dialogs live in `UI\Dialogs`, teaching/manual screens in `UI\Settings` and `UI\Manual`. `HomeForm` is intentionally an empty shell (all controls and its refresh/chart logic were removed); only the constructor and `pMachine` reference remain. (The DataReview, Alarm and Control pages, the `ShowInfo` dialog and the old `Others` popup helper were removed at the operator's request; alarm-queue errors are still surfaced through `frm_ErrorDlg`.)

### Parameter persistence

`Infrastructure\Data\JsonHelper.cs` is the base for parameter classes. Each class is serialized to `DataBaseData\CowainConfig\ParamFile\<ClassName>.json` and mirrored to a `开机备份` (boot backup) subfolder; `ReadParams()` offers to restore the backup if the main JSON fails to deserialize. `SettingData` is stored instead under `Access Control`. `MachineDataDefine` (class `Cowain_AutoMotion.Machine.MachineDataDefine`) is the global static hub: feature switches (`machineState`), machine/MySQL/LAD config (`MachineCfgS`), runtime flags (`pause`, `IsAutoing`, `IsMainFormLoading`, `machineDatas`, ...). Global mutable statics are the normal cross-thread communication mechanism here.

### Hardware description and IO lookup

Physical IO, motors, cylinders and machine points are defined in the MS Access file `DataBaseData\Machine.mdb` and loaded at startup (`clsMachine.loadIO`, `Base.LoadIOMachineData`, `Base.LoadMachineData`) through `SQLSugarHelper` (`Provider=Microsoft.ACE.OLEDB.12.0`) and `MotionBase.AddMDBMachineData`. `Machine\Core\EnumParam.cs` declares enums such as `EnumParam_Axis`, `EnumParam_InputIO`, `EnumParam_OutputIO`, `EnumParam_Valve`, `EnumParam_Point`. `HardWareControl`/`IOConvert` resolve those enum values **by `ToString()` name** against the dictionaries loaded from the `.mdb` (and `MachineDataDefine.machineDatas`). Enum names and `.mdb` row names must stay exactly in sync; renaming either breaks lookup at runtime.

### Flow engine (`2297\2297\MotionBase\MotionBase\Base.cs`)

This is the core pattern to understand before touching machine logic:

- Every machine/flow object derives from `MotionBase.Base`. Objects form a parent→child tree (`AddBase` populates `ChildList`).
- Each `Base` has a status (`初始化`, `待命`, `動作中`, `回HOME中`, `錯誤發生`, ...). `DoStep(i)` moves it to `動作中`; `DoHomeStep(i)` moves it to `回HOME中`.
- `Base.Cycle()` dispatches to `StepCycle()` when status is `動作中`, or `HomeCycle()` when `回HOME中`. The concrete class implements those as giant `switch` state machines over a step enum.
- Threading is unusual: the first `StartInitial()` spawns the process-wide `CycleThread`, which loops `Cycle()` on that root. `clsMachine` calls it, so the root runs at ~15 ms. `StartStepCycle()` then creates **one background thread per child** (recursively, one level per object) that loops `Child.Cycle()` at ~10 ms. Flow steps therefore execute concurrently across nodes; coordination is via static flags/fields on the flow classes (e.g. `Alignment.调整要料信号`, `RunnerIn.product`, `RunnerOut.outputDownProduct`), valve/IO `isIDLE()`/`GetValue()` polling, and `timerDelay`. Changes to shared state are mostly unsynchronized — preserve existing ordering assumptions.
- Home sequence is started by `clsMachine.DoHome()`; automatic cycle by `clsMachine.StartAuto()` → `DoStep(StartAuto)`.

### Machine composition and work flow

`Machine\Core\clsMachine.cs` is the root flow. It creates the signal tower, motors, cylinders and IO sets, the point manager, then the work processes:

- `Machine\Process\RunnerIn.cs` — infeed conveyor / carrier handling.
- `Machine\Process\AxisTakeIn.cs` — pick from infeed.
- `Machine\Process\Alignment.cs` — adjustment station, CCD alignment, MES/PDCA/HIVE product flow hooks.
- `Machine\Process\AxisTakeOut.cs` — outfeed pick.
- `Machine\Process\RunnerManager.cs` — selects station layout: station `"1"` uses `MachineOneRunner` (`PlcRunnerIn`, `RunnerOut`, `RunnerOutBuffer`) or station `"2"` uses `MachineTwoRunner` (`OutPlcRunnerIn`, `OutRunnerOut`, `RunnerInBuffer`). Selection depends on `MachineDataDefine.machineState.b_UseStation2`; single-machine vs. inline (串机) mode depends on `b_SignalMode`.
- `Machine\Process\OtherMachineFlow.cs` — timer-driven inter-machine/line communication (MES state exchange with the neighboring machine).

`clsMachine.StepCycle` starts all of these with `DoStep(0)` and then monitors static flags; each work process advances through its own enum (`RunnerOut_WorkStep`, `AxisTakeOut_WorkStep`, etc.). `clsMachine.Cycle` also handles the physical start/stop/reset/e-stop buttons, safety doors, HIVE connectivity checks and light tower.

### UI conventions

`UI\Shell\frm_Main.cs` is ~1,500 lines and central. All screens now use standard WinForms controls (no third-party UI suite). Chart code goes through the thin `Cowain_Charts` adapter (`Shared\CowainCharts.cs`, built on `System.Windows.Forms.DataVisualization`). Cross-thread UI access is explicitly allowed (`Form.CheckForIllegalCrossThreadCalls = false`). Machine code posts `public const int WM_*` messages to the main form's handle via `PostMessage` (e.g. `WM_ShowErrorDlg`, `WM_HomeCompleted`, `WM_DoorisNotClosed`) instead of raising events. Timers and background flow threads update status. Three-language text lives in `Cowain_AutoMotion\configuration.xml` (`Paramter/Language`: 1=CN, 2=UK, 3=VN); wrap user-visible strings in `JudgeLanguage.JudgeLag(...)` / `GetLanguage.getLanguage(...)` to keep localization working.

### MES / PDCA / HIVE integration

- Site selection: `MachineDataDefine.settingData.Site` is `"GTK"` or anything else (ICT). `frm_Main` and `OtherMachineFlow` instantiate `GTKMESFlow` or `ICTMESFlow`; both implement `IMESFlow` (`Mes\Flows\IMESFlow.cs`) using the `MESAndHIVEType.运行阶段` stage enum. Shared base: `MESFlowBase` runs a background `StepLoop` thread.
- Endpoint templates live in `RequestConfig\{ICT,GTK,HIVE,PDCA}\*.txt`. Per `RequestConfig\配置文件说明.txt`: **file name = request name**, the **first line = URL**, the remaining lines = request body; keywords in the body are replaced with runtime parameters. `Mes\Core\HTTPRequest.cs` loads the whole folder for the active site; `FileTool.LoadRequestConfig` resolves it from `\RequestConfig\...` relative to the repo root. Commented-out code also points at `DataBaseData\RequestConfig`.
- `DataBaseData\MESType\{MES,HIVE}` holds data-field template text files read by `MESDataDefine.readMESAndHIVEDataType`.
- `Mes\Hive\HIVE.cs` is the singleton that uploads machine data/state/errors to HIVE (via `lixun_upload_HIVE`), writes logs under `D:\DATA\HIVE Log\` / `D:\DATA\HIVE记录\`, and tracks product in/out timestamps for CT. `Chart\Chart\ChartTime.cs` persists run status to `C:\Hive\LatestHiveState.ini` and raises status changes consumed by HIVE reporting.
- MySQL access uses SqlSugar (`Infrastructure\Data\MySqlSQLSugar.cs`); connection settings come from `MachineCfgS` (`MySQLIP`, `MySQLUserID`, ...), not from `App.config`'s `connString`.
- `Mes\Legacy` now only holds `MESDataDefine.cs` (tokens/station/hash config). PDCA support has been removed (Alignment PDCA steps, `POSTClass`, `PDCAFlow`, and the PDCA request folder); the legacy PDCA enum values are retained only to avoid renumbering.

### Supporting projects

- `2297\2297\MotionBase\MotionBase\` — `MotionBase` class library: base flow engine, EtherCAT/IO/motor/valve drivers (`Drv*.cs`), `ImcApi.cs`, Access DB helpers. Included in the root solution.
- `Cowain_AutoMotion\Chart\Chart\` — `Chart` project (`OutputType=WinExe`, Any CPU, but consumed as a referenced assembly): CT charts, status tracking, `LogExcel`. Included in the root solution.
- `Cowain_AutoMotion\lixun_upload_HIVE\` — helper library for HIVE file upload (RestSharp/HTTP). Now included in the root solution, retargeted to .NET Framework 4.8 with an explicit RestSharp reference. Its own `bin\Debug` supplies Newtonsoft.Json/RestSharp; the main app still references `bin\x64\Debug\lixun_upload_HIVE.dll`, so copy the rebuilt DLL there after changing the library.
- `2297\2297\clsL_OpenOffice\` — prebuilt Excel/OpenOffice helper DLL; separate solution, not in the root solution.

## Repo conventions and gotchas

- The main project is an old-style (non-SDK) `.csproj`. **Only files explicitly listed in `Cowain_AutoMotion.csproj` are compiled.** When adding a `.cs` file, add it (and any `.resx`/`Designer.cs` pair) to the csproj.
- Namespaces are unified per layer: `Cowain_AutoMotion.UI`, `.Machine`, `.Mes`, `.Infrastructure`, `.Shared`. A file's namespace must match its top-level folder; the root `Cowain_AutoMotion` namespace is only used by `Program.cs` and `Properties`.
- Many paths are hard-coded or derived from the build-output suffix; `D:\DATA\...`, `C:\Hive\...`, `D:\Cowain_AutoDispenser\...` (in `DataSet.xml`) are legacy and may not exist on a development machine. Avoid "fixing" them globally without checking all call sites.
- `.vs\`, `bin\` and `obj\` exist on disk but are git-ignored. `bin\x64\Debug` is 600+ MB and holds the third-party DLLs required at runtime — do not "clean" it wholesale and do not run `git clean -xdf`. The runtime database is `DataBaseData\Machine.mdb`; `Machine_量产IO点.mdb` is a legacy variant, not the active DB.
- `RequestConfig\{ICT,GTK,HIVE,PDCA}` and `DataBaseData\MESType\{MES,HIVE}` are loaded **wholesale**: every file in the folder becomes an API/data definition keyed by file name. Do not leave stray/duplicate files there or rename one without checking the flow code.
- A git repository is initialized (`.gitignore` excludes `.vs/`, `bin/`, `obj/`, `Cowain_AutoMotion/Record/`, `*.bak`, `*.log`, `*.ldb`). `DoHome`/flow code is safety-critical; keep a commit or snapshot before behaviour-changing edits.
- Flow code relies on polling (`isIDLE`, `GetValue`) and `Thread.Sleep`; "improving" a step usually needs an understanding of the downstream/upstream process flags, not just local logic. Machine safety logic (doors, e-stop, interlocks) should be treated as safety-critical.
