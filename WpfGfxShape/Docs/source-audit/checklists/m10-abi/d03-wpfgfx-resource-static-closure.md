# M10 D03 — 主图形 DLL 资源静态收口

[原账](checklist-002.md#d03-task) · [物理键](../../inventory/m10-abi/files-001.md#L43) · [差集](static-open-difference.md#closeout-delta) · [动态](../../reviews/m01-av/index.md#m10-d03-closeout-next)。

唯一原键 `core/dll/milcore.rc:1–9`，全文件及零方法依据回链 [P01](d03-p01-dll-resource.md)。两条包含分别是版本和 ETW 输入；本文件无本地版本值或架构条件。`NativeVersion.rc` 生成文件未定位，但[后续补证](d03-native-version-producer-delta.md)已定位仓内 SDK 的生产调用、默认路径及 RC 搜索边；外部目标定义和生成产物仍待证。[C05](c05-control-dll-resource-static-closure.md) 不作为主 DLL 的版本结果。

ETW 输入的语言、消息表及模板资源和生成脚本文本边均回链 P01，不复计传递产物，不推定生成或物理路径已被选择。[D07](d07-wpfgfx-project-static-closure.md) 的资源搜索及 `ResourceCompile` 声明只证明直接项目消费边。

<a id="d03-disposition"></a>
静态父项可勾：1 原键、零本地方法，版本来源缺口、ETW 声明生产／消费及条件边界已处置。正式 `NeedsEvidence` 保留有效版本输入、资源路径和宏、原／候选产物中的实际版本与 ETW 资源。方法 +0／+0，M10 **562／562**，四格 `NotRun`，`Stage3=GlobalLocked`。
