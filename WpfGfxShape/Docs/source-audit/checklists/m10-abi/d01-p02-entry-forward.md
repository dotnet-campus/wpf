# D01-P02 DLL 入口转发

Owner `M10-S2-D01` · [领取](d01-p01-entry-inventory.md#next) · [签名账](checklist-001.md#d01-task) · [权威账](index.md#d01-local) · [动态](../../reviews/m01-av/index.md#m10-d01-p02-next)。仅 `D01:20`。

原 `core/dll/dllentry.cpp:17–30`：C 链接、`__stdcall`、返回 `BOOL`；不读取第三参数，不筛选原因或校验句柄，将二者原样交给 `MILCoreDllMain`，直接返回其结果。`core/common/milcoredllentry.cpp:50–71,90–96` 仅作支持边，说明原因分派与启动委派在下游，不转归 D01 或圈定完整初始化合同。

限深候选在 `WpfGfxShape/Code` 以 `DllMain`、`DLL_PROCESS_ATTACH`、`ModuleInitializer`、`NativeLib` 查得 `WpfGfxShape.csproj:7–10` 的 NativeAOT 共享库声明，未定位显式同职责入口；项目属性不是生成入口、初始化顺序或生命周期证据。不能判缺实现。

`SourceLocated / NeedsEvidence(mapping) / Reviewed / NeedsEvidence(finding)`。实际加载器入口、NativeAOT 支持、初始化/失败回滚/退出职责归原组；另领核原/候选项目生成链及实际入口。+0／+1，D01 **1／1**、M10 **363／363**；正式门及分母不动，四格 `NotRun`，`Stage3=GlobalLocked`。

<a id="next"></a>
唯一后继 D01-P03：只核入口 PCH 与链接支持、物理键对账和原待证分流，不审其他 owner 方法。
