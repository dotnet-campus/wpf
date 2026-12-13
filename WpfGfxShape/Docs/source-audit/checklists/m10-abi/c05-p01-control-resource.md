# C05-P01 control DLL 资源与版本输入

Owner `M10-S2-C05` · [领取](c04-p01-control-def.md#next) · [物理键](../../inventory/m10-abi/files-002.md#L17) · [原账](checklist-002.md#c05-task) · [权威账](index.md#c05-local) · [动态](../../reviews/m01-av/index.md#m10-c05-p01-next)。只计支持。

- `core/control/dll/milctrl.rc:1` 是全文，唯一输入为 `<NativeVersion.rc>`；本地无版本值、方法或平台／配置分支。
- 同目录 `milctrl.vcxproj:4,17,32–35` 静态声明动态库、`milctrl` 目标和无局部条件的 `ResourceCompile Include="milctrl.rc"`；:9–11、:43 导入属性及目标，不能以本地无条件推断所有生效配置都相同。
- 工作区按文件名未定位 `NativeVersion.rc`；`src/Microsoft.DotNet.Wpf` 文本仅见本处和 `PenImc.rc`、`milcore.rc` 引用。参见 [D03](d03-p01-dll-resource.md)，不把其他消费者当生产者，也不据名称判缺失。需核有效包含搜索路径、选定文件与版本值、目标产物的资源，均 `NeedsEvidence`。

支持 +1、方法 +0／+0；C03 **47／47**，M10 **415／415**。C05 `PendingExpansion`；正式分母及门不动，四格 `NotRun`，`Stage3=GlobalLocked`。

<a id="next"></a>
唯一后继 C06-P01：按[原队列 C06](../../plans/m10-abi/queue-001.md#L40)核 `milctrl.vcxproj` 的配置、入口、资源与 util 项目引用和直接导入边；只计支持，不执行构建或求值。
