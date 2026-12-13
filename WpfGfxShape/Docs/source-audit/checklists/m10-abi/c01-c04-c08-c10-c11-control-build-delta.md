# M10 control DLL／util：入口、构建与 DEF 支持余差

范围：C01、C04–C08、C10–C11，共 8 个原 owner、9 个既有物理键、8 个 P01／8 个开放簇。依据 [C 原问题账](module-issue-reconciliation-c01-c11.md)；复用 [主 DLL 共享导入证据](d02-d04-d07-main-dll-support-delta.md)、[D03 资源生产](d03-native-version-producer-delta.md)。不结转 C02/C03/C09 的消费、封送或共享区行为，不借主 DLL 的入口/DEF/PCH 代 control。

## 仓内前置

| 原归口 | 补足或复用的文本判断 |
|---|---|
| C06 工程 | `core/control/dll/milctrl.vcxproj:4–11,17,20–43` 声明单独 DynamicLibrary、禁 CLR、排除 NuGet；`WpfCppProps` 及共享 SDK 路径分支与主 DLL 共源。保留 `Lib`/`Link` 的区分：本地 `Link` 仅加 `/ignore:4199`，共享 `Wpf.Cpp.props:251–273` 和 `Wpf.Cpp.targets:38–40` 另外提供条件机器型/CRT 项，不能从这些文本推出把 `Lib` 的 DEF 或入口元数据转交 `Link`。按工程名/GUID 反查，仓内命中除该工程和文档外未见外部登记；这不是外部入口不存在或项目弃用的证据。 |
| C01 入口 | 复用 [本地桩](c01-control-entry-static-closure.md)：`dllentry.cpp:15,17–27` 的 `extern C` 桩返回 TRUE，未显式列入 C06。共享 `Wpf.Cpp.props:243–244` 在本机 x86 条件声明 StdCall，是编译默认候选，不是 C01 已纳入、实际符号或 CRT 绑定。C06 `Lib` 的 `_DllMainCRTStartup` 与 D01 的定制 `Link` 桩是不同接线；候选无同形入口文本不作缺实现结论。 |
| C04 DEF | 复用 [四名配对](c04-control-def-static-closure.md)、[候选负证](module-candidate-residual-contracts.md#milctrl-handoff)。`milctrl.def:7–13` 与 C02 定义及 C03 导入有四条文本对照；`milctrl.vcxproj:22,33` 分别为 `Lib` 元数据和编译项，未见类似 D07 的两步生成导入或本地 `Link.ModuleDefinitionFile`。有效 DEF 消费不能由项目同目录或四名匹配推定；四原名仍 `Unmapped / NeedsEvidence`。 |
| C05 资源 | `milctrl.vcxproj:34` → `milctrl.rc:1` → `<NativeVersion.rc>`。当仓内 SDK targets 导入生效时，`Sdk.targets:27` → `Wpf.Cpp.targets:2–6,42–44,78–109,185–195` 给中间目录、缺件时调用外部生成目标及动态库非 Redist 的扩展资源条件。D03 是同源证据，不替代本项目的资源身份；此 `.rc` 不含主 DLL 的 ETW 输入。 |
| C07／C10 PCH、C08 公共宏 | 复用 [C07 DLL 直接边](c07-control-dll-pch-static-closure.md)、[C10 util 创建/消费](c10-control-util-pch-static-closure.md)与 [C08 消费位置](c08-control-common-static-closure.md)。从共享 `Graphics.props:14–39` 和 `Wpf.Cpp.targets:17–28` 补图形根、共享/transported include 与强制头前置；DLL 只有 `exports.cpp` 显式纳入，不见本地 Create/Use；util 明确 Create/Use 的 `precomp.hpp` 是另一文件。两条各自的引入次序都是本地公共头先于 `control.h`；先撤同名 `IFC/IFCW32` 再定义，DLL `exports.cpp` 仅用 IFC，util `control.cpp` 两种均用。不据此断言最终展开、同头或共享 PCH。 |
| C11 静态库 | [两条引用](c11-control-util-project-static-closure.md)在仓内 `FolderPaths.props:11–14` 下分别用 `WpfGraphicsDir` 别名和 `WpfGraphicsPath` 指同项目/GUID；`util.vcxproj:29–40,49–57` 为静态 `gcutil` 及两个编译项。子 solution 的 util 映射不是 C06 本体登记，更不是实际库输出或任一 DLL 已链接。 |

## 未物化产物与运行分别递延

- **有效输入/产物：** 按 Win32/x64 取得 C06 的实际入口工程、SDK/VC 展开、C01 源纳入和符号/CRT 解析，C04 的有效 DEF、链接输入和 PE 四名/修饰；C05 核外部版本目标、有效值、基础/扩展 RC 与实际资源；C07/C08/C10 核包含、宏、PCH 启用和（若启用）创建/消费实物；C11 核生成库及两侧实际链接。若没有可冻结的 sidecar，先保留该输入缺口，不用主 DLL 或候选同名文件替代。
- **运行：** 入口/加载、四调用封送与失败、共享区借用和释放另行授权，分别留 C01/C02/C03/C09 的实际 owner；PE 和资源存在也不证明这些行为。

**限定差集：** 本段 8 组的已登记仓内构建/入口/DEF 支持余差为 0，8 个原簇保留；不变更 4 条控制出口映射、不增物理键或方法。C 域其余 16 个原簇（C02 1、C03 8、C09 7）未结转直接合同；正式门不勾，四格 `NotRun`、`Stage3=GlobalLocked`。调度只见[唯一动态](../../reviews/m01-av/index.md#m10-module-static-verification-next)。