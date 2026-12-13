# C10-P01 control util 预编译头

Owner `M10-S2-C10` · [领取](c09-p07-native-layout-reconciliation.md#next) · [物理键](../../inventory/m10-abi/files-002.md#L23) · [原账](checklist-002.md#c10-task) · [权威账](index.md#c10-local) · [动态](../../reviews/m01-av/index.md#m10-c10-p01-next)。以下路径相对 `core/control/util/`，只计支持。

`precomp.cpp:1–6` 全文只有许可证和 `<precomp.hpp>` 包含；`precomp.hpp:1–27` 全文无本地条件、宏定义或方法，:20–26 依次包含 `wpfsdl.h`、`std.h`、`shared\basetypes.h`、`common.h` 和 `control.h`。用户模式是注释，不是条件。`control.cpp:16` 是使用同名头的源码边；与 C07 的 DLL 头不是同一文件。

`util.vcxproj:42–57` 声明默认使用 `precomp.hpp`，为 `precomp.cpp` 覆写 `Create`，补入项目目录并单列 `control.cpp`。这些是静态生产／消费边；实际头搜索、继承覆盖、宏展开和 PCH 产物仍 `NeedsEvidence`，不复计 C08/C09。

支持 +1、方法 +0／+0；C09 **15／15**，M10 **430／430**；C10 `PendingExpansion`，正式分母和门不动，四格 `NotRun`，`Stage3=GlobalLocked`。

<a id="next"></a>
唯一后继 C11-P01：核 `util.vcxproj` 六个配置、静态库输出、编译输入和 `milctrl` 引用合同；只计支持。
