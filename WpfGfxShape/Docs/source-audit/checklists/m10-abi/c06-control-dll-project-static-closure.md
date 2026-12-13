# M10 C06 — control DLL 项目静态收口

[原账](checklist-002.md#c06-task) · [物理键](../../inventory/m10-abi/files-002.md#L18) · [差集](static-open-difference.md#closeout-delta) · [动态](../../reviews/m01-av/index.md#m10-c06-closeout-next)。

单原键 `core/control/dll/milctrl.vcxproj:1–43` 核至 EOF，无本地方法、平台条件或显式配置矩阵。[P01](c06-p01-control-project.md) 回链动态库、禁 CLR、NuGet 排除、默认目标及四处导入顺序，不重计；`src/Microsoft.DotNet.Wpf` 中对项目文件名／自身 GUID 的字面反查未找到外部匹配，不据此推定项目不参与有效构建，也不继承 C11 的解决方案配置。

支持归属：`:20–30` 的 DEF 和 `_DllMainCRTStartup` 是 `Lib` 元数据，`Link` 只显式追加忽略 4199 并保留继承项；不判定最终动态链接入口或 DEF 已生效。`:32–35` 的 `exports.cpp` 和 `milctrl.rc` 是直接编译声明，`dllentry.cpp` 和托管 `exports.cs` 未显式列入；可见性留 [C07](c07-control-dll-pch-static-closure.md)，符号和资源留原 owner。`:38–40` 的 util 引用回链 [C11](c11-control-util-project-static-closure.md)，不据其 GUID 推断实际库路径。

<a id="c06-disposition"></a>
静态父项可勾：1 原键、零本地方法，配置声明／导入、DEF／入口元数据及项目项边界已处置。正式 `NeedsEvidence`：冻结平台及导入求值、实际编译项、资源／静态库输入和真实链接器入口／DEF 绑定。方法 +0／+0，M10 **562／562**；正式组门不勾，四格 `NotRun`，`Stage3=GlobalLocked`。
