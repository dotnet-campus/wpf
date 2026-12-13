# M10 C07 — control DLL 预编译头静态收口

[原账](checklist-002.md#c07-task) · [权威账](index.md#c07-local) · [差集](static-open-difference.md#closeout-delta) · [动态](../../reviews/m01-av/index.md#m10-c07-closeout-next) · [既有 P01](c07-p01-control-pch.md)。

`src/Microsoft.DotNet.Wpf/src/WpfGfx/core/control/dll/precomp.hpp:1–18` 实读至 EOF，与[物理键 C07](../../inventory/m10-abi/files-002.md#L19)及[原队列](../../plans/m10-abi/queue-001.md#L41)双向一致。:14–17 按序包含 `<wpfsdl.h>`、`<windows.h>`、`"..\util\common.h"`、`"..\util\control.h"`，无本地宏定义、条件或方法；传递声明归原 owner。DLL 目录无 `precomp.cpp`；util 的同名头和创建单元归 C10，不能当 C07 生产者。

DLL 目录搜索得到两个字面消费者：`dllentry.cpp:15`、`exports.cpp:15`。`milctrl.vcxproj:1–43` 中 :9–11、:43 为 props/targets 导入，:33 仅显式列 `exports.cpp`，:38–40 引用 util 项目；项目本体不声明 PCH `Create`／`Use`，也不显式列 `dllentry.cpp`。因此静态结论仅为文本消费和生产声明缺口，不能推断生效配置禁用 PCH、入口源不编译或跨项目共用 PCH。候选 `WpfGfxShape/Code` 搜索 `milctrl.vcxproj`、`core/...control/...precomp` 和 `PrecompiledHeader` 无命中，仅说明所查文本边无直接配对。

<a id="c07-disposition"></a>
可勾静态父项：单物理键、零本地方法及生产／消费边均已处置，P01 不重复计数。正式 `NeedsEvidence`：须有冻结的 x86/x64 导入求值、编译项及实际 PCH 选项（如启用则核创建／消费配对与产物）、头搜索和宏集；C06 项目与 C01 入口绑定仍归原组。方法 +0／+0，M10 有限账 **562／562**；正式门不勾，四格 `NotRun`，`Stage3=GlobalLocked`。
