# M10 D07 — 主图形 DLL 项目静态收口

[原账](checklist-002.md#d07-task) · [物理键](../../inventory/m10-abi/files-001.md#L48) · [差集](static-open-difference.md#closeout-delta) · [动态](../../reviews/m01-av/index.md#m10-d07-closeout-next)。

单原键 `core/dll/wpfgfx.vcxproj:1–162` 核至 EOF，无本地方法。[P01](d07-p01-dll-project.md) 回链六配置、导入顺序、14 个库、延迟加载、项目引用及条件，保留 OSVersionHelper 条件分流、GUID 差异和路径尾空格为文字事实，不重计。Debug／Release 的入口元数据与 `Architecture=x86` 的 `@12` 追加属于 `Link`，并非 C06 的 `Lib` 元数据，也不以 `Platform=Win32` 替代 `Architecture` 求值。

静态生产消费对账：`:156–160` 的 `.def` 输入、`.i` 输出及生成 targets 接到 `:52` 的中间路径输入，实际预处理留 [D05 原账](checklist-002.md#d05-task)；`:67–73` 的 PCH／入口／资源项回链 [D04](d04-pch-static-closure.md)、[D01](d01-p03-entry-support.md)、[D03](d03-p01-dll-resource.md)。`:100–102` 的 control util 静态引用回链 [C11](c11-control-util-project-static-closure.md)；不把声明的库输入判为已链接，不用 arm64 项目声明填补 solution 映射。

<a id="d07-disposition"></a>
静态父项可勾：1 原键、零本地方法，配置和架构条件、输入输出与项目引用已处置。正式 `NeedsEvidence` 保留有效导入／配置、实际库和入口解析，以及资源、DEF 预处理与最终 PE。方法 +0／+0，M10 **562／562**；正式组门不勾，四格 `NotRun`，`Stage3=GlobalLocked`。
