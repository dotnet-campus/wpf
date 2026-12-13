# C01-P01 control DLL 入口：签名与职责

Owner `M10-S2-C01` · [领取](d07-p01-dll-project.md#next) · [物理键](../../inventory/m10-abi/files-002.md#L13) · [原队列](../../plans/m10-abi/queue-001.md#L35) · [原账](checklist-002.md#c01-task) · [权威账](index.md#c01-local) · [动态](../../reviews/m01-av/index.md#m10-c01-p01-next)。仅 `core/control/dll/dllentry.cpp:1–28` 至 EOF；与 D01 的同名入口按物理文件区分。

- `C01:19` · `extern "C" BOOL DllMain(HINSTANCE, ULONG, CONTEXT*)`，定义 :17–26，未显式写 `WINAPI` 或 `__stdcall`。三个参数均未命名、未读取；函数体直接返回 `TRUE`，没有 attach/detach 分派、局部状态、初始化调用、失败路径或卸载清理。无局部条件分支；这只描述该方法体，不能排除 CRT、其他代码或实际 DLL 存在生命周期职责。
- :15 包含 `precomp.hpp`，包含边归 C07。`milctrl.vcxproj:20–35` 将 `_DllMainCRTStartup` 声明在 `Lib` 而非 `Link`；显式 `ClCompile` 只有 `exports.cpp`。是否通过导入纳入 `dllentry.cpp`、实际符号/调用约定以及 CRT 到该方法的绑定保持待证，留 C06 核有效项目与产物，不据此判定未编入。
- 在 `WpfGfxShape/Code` 查 `DllMain`、`DLL_PROCESS_ATTACH`、`ModuleInitializer`、`milctrl` 无命中；候选共享库项目声明（`WpfGfxShape.csproj:7–10`）不是 control DLL 生成入口或等价证据。后续须核原/候选实际入口与职责映射；不将未定位判为缺实现。

`SourceLocated / NeedsEvidence(mapping) / Reviewed / NeedsEvidence(finding)`。方法 +1／+1，C01 **1／1**，M10 **364／364**；C01 `PendingExpansion`，正式分母 `Unknown / MethodInventoryIncomplete`，正式门不动，四格 `NotRun`，`Stage3=GlobalLocked`。

<a id="next"></a>
唯一后继 C02-P01：按[原队列 C02](../../plans/m10-abi/queue-001.md#L36)核 `core/control/dll/exports.cpp` 的四个平面出口、参数/out 与释放配对；其他 owner 实现只回链，实际绑定待证。
