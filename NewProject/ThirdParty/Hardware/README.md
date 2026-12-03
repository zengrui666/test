# Hardware 原生依赖

真机模式需要以下文件，放在本目录（与 `deviceconfig.xml`、`systemconfig.xml` 同级）：

| 文件 | 说明 |
|---|---|
| `IMC_API_x64.dll` | 汇川 IMC 运动控制卡 API（x64） |
| `EtherCAT_DLL.dll` | EtherCAT 相关 DLL（32 位版本，当前 x64 程序通常不需要，按驱动安装内容保留） |
| `EtherCAT_DLL_x64.dll` | EtherCAT 相关 DLL（x64） |
| `deviceconfig.xml` | 轴卡设备参数 |
| `systemconfig.xml` | 轴卡系统参数 |

## 为什么不提交大 DLL

`EtherCAT_DLL.dll` / `EtherCAT_DLL_x64.dll` 各约 98MB，直接提交会让仓库膨胀约 200MB。
因此 `.gitignore` 排除了本目录下的 `*.dll`：

- 仓库保留 `deviceconfig.xml` / `systemconfig.xml` 和本说明；
- 新机器/新克隆需要从汇川驱动安装目录或设备维护包中复制上述 DLL 到本目录；
- `NewProject.App.csproj` 的 `CopyHardwareDependencies` 会在构建时把本目录的 DLL/XML 复制到输出目录；DLL 不存在时跳过复制，仿真模式不受影响。
