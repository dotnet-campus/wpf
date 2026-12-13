# M10 C10 — control util 预编译头静态收口

[原账](checklist-002.md#c10-task) · [权威账](index.md#c10-local) · [差集](static-open-difference.md#closeout-delta) · [动态](../../reviews/m01-av/index.md#m10-c10-closeout-next) · [既有 P01](c10-p01-util-pch.md)。

`src/Microsoft.DotNet.Wpf/src/WpfGfx/core/control/util/` 中 `precomp.cpp:1–6`、`precomp.hpp:1–27` 均实读至 EOF，与[物理清单 C10a/b](../../inventory/m10-abi/files-002.md#L23-L24)及[原队列](../../plans/m10-abi/queue-001.md#L44)双向一致。源仅 :6 包含 `<precomp.hpp>`；头 :20–26 按序包含 `wpfsdl.h`、`std.h`、`shared\basetypes.h`、`common.h`、`control.h`。两键无本地方法、宏定义或条件块，用户模式只见于注释；传递项留 C08、C09 等原 owner。

`util.vcxproj:42–47` 声明默认 `Use`、`precomp.hpp` 和追加项目目录；:49–53 对 `precomp.cpp` 指定 `Create` 和同名头；:55–57 列 `control.cpp`，其 :16 以引号直接包含头。目录内源码引用与这对创建／消费声明对应；尖括号与引号最终解析待证，不借用 C07 同名头，也不由 `milctrl` 的项目引用推断 PCH 跨库共享。候选 PCH 文本搜索边界沿用 [C07](c07-control-dll-pch-static-closure.md)：无直接配对边，不判缺实现或产物等价。

<a id="c10-disposition"></a>
可勾静态父项：两原键、零本地方法、声明生产／消费和归属已处置，P01 不重计。正式 `NeedsEvidence`：须核冻结 x86/x64 实际导入求值、头搜索和宏集、创建与消费是否绑定同一头及 PCH 产物；静态库配置和 DLL 链接仍归 C11。方法 +0／+0，M10 有限账 **562／562**；正式门不勾，四格 `NotRun`，`Stage3=GlobalLocked`。
