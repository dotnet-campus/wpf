# M10 C01 — control DLL 入口静态收口

[原账](checklist-002.md#c01-task) · [物理键](../../inventory/m10-abi/files-002.md#L13) · [差集](static-open-difference.md#closeout-delta) · [动态](../../reviews/m01-av/index.md#m10-c01-closeout-next)。

单原键 `core/control/dll/dllentry.cpp:1–28` 核至 EOF，唯一方法 `C01:19`。签名、未显式声明调用约定、直接返回 TRUE 和无本地 attach／detach 职责均回链 [P01](c01-p01-control-entry.md)，不重计；同名的主图形 DLL 入口属于 D01，不可合并。直接 PCH 边归 [C07](c07-control-dll-pch-static-closure.md)。

[C06](c06-control-dll-project-static-closure.md) 的 `_DllMainCRTStartup` 字面在 `Lib` 元数据，显式编译项未列此源；[C04](c04-control-def-static-closure.md) 四出口也不包括启动入口。这两处负证据都不能排除导入纳入、默认 CRT 启动或其他有效入口。候选未定位仅保留原搜索范围，不认定缺实现或等价。

<a id="c01-disposition"></a>
静态父项可勾：1 原键、1 个既有方法，入口职责、项目和候选边界已处置。正式 `NeedsEvidence` 保留实际编译纳入、x86/x64 入口符号和调用约定、CRT 绑定及候选生命周期映射。方法 +0／+0，C01 **1／1**，M10 **562／562**；正式组门不勾，四格 `NotRun`，`Stage3=GlobalLocked`。
