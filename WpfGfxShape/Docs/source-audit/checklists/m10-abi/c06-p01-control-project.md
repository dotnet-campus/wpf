# C06-P01 control DLL 项目配置与依赖

Owner `M10-S2-C06` · [领取](c05-p01-control-resource.md#next) · [物理键](../../inventory/m10-abi/files-002.md#L18) · [原账](checklist-002.md#c06-task) · [权威账](index.md#c06-local) · [动态](../../reviews/m01-av/index.md#m10-c06-p01-next)。实读 `core/control/dll/milctrl.vcxproj:1–43` 全文；只计支持。

- :2–7,13–18：默认 `Build`，声明动态库、关闭 CLR、排除 NuGet、目标名 `milctrl`；本文件未列显式项目配置或平台条件。
- :9–11,43：直接导入 C++ 默认属性、`WpfCppProps`、C++ 属性和目标；保留导入顺序，不推断生效求值。
- :20–30：`Lib` 段声明 `milctrl.def`、`_DllMainCRTStartup`；`Link` 段另加忽略 4199 并保留继承选项。不能仅据 XML 断定最终链接器命令收到 `Lib` 段值。
- :32–41：显式 C++ 源为 `exports.cpp`、资源为 `milctrl.rc`，未显式列 `dllentry.cpp` 或托管 `exports.cs`；`WpfGraphicsDir` 拼接的 util 引用与 `core/control/util/util.vcxproj:38` GUID 一致。实际编译项、平台配置、入口、资源和引用解析仍 `NeedsEvidence`，不重复计相邻 owner。

支持 +1、方法 +0／+0；C03 **47／47**，M10 **415／415**。C06 `PendingExpansion`；正式分母及门不动，四格 `NotRun`，`Stage3=GlobalLocked`。

<a id="next"></a>
唯一后继 C07-P01：按[原队列 C07](../../plans/m10-abi/queue-001.md#L41)限核 `core/control/dll/precomp.hpp` 的直接包含、宏条件和消费边，只计支持。
