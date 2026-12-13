# M10 C11 — control util 项目及 DLL 链接合同静态收口

[原账](checklist-002.md#c11-task) · [物理键](../../inventory/m10-abi/files-002.md#L25) · [差集](static-open-difference.md#closeout-delta) · [动态](../../reviews/m01-av/index.md#m10-c11-closeout-next)。

唯一原键 `core/control/util/util.vcxproj:1–59` 对账至 EOF。[P01](c11-p01-util-project.md) 已记六种配置、`StaticLibrary`／`gcutil`、CLR 禁用、导入与两项编译声明；不重计。项目本身无原生／托管方法体，无本地链接任务或条件式项目项；PCH 默认 `Use`、对 `precomp.cpp` 单项 `Create` 及 `control.cpp` 消费回链 [C10](c10-control-util-pch-static-closure.md)，不把文件项当作已编译产物。

消费者侧以 `util.vcxproj:38` GUID 对账：`core/control/dll/milctrl.vcxproj:38–40` 通过 `WpfGraphicsDir` 引用，`core/dll/wpfgfx.vcxproj:100–102` 则通过 `WpfGraphicsPath` 引用；两者指向同一字面尾路径和 GUID，但不证明属性取值相同或已链接同一库。`core/dll/WpfGfx.sln:32,180–191` 关联同 GUID：Debug／Release 不改变配置名，x86 映射 Win32、x64 映射 x64，均有 ActiveCfg／Build.0／Deploy.0 条目；这组映射不提供 arm64 构建或部署证据。消费者项目和 solution 留其原 owner。

<a id="c11-disposition"></a>
静态父项可勾：1 原键、零本地方法，配置、PCH 和两个 DLL 的静态引用均已处置。正式 `NeedsEvidence`：冻结属性及导入求值、工具链与实际编译项、生成的库及两个 DLL 的实际链接输入／导出。方法 +0／+0，M10 **562／562**；正式组门不勾，四格 `NotRun`，`Stage3=GlobalLocked`。
