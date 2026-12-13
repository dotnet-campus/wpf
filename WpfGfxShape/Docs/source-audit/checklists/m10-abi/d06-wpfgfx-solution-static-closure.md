# M10 D06 — 主图形 DLL solution 静态收口

[原账](checklist-002.md#d06-task) · [物理键](../../inventory/m10-abi/files-001.md#L47) · [差集](static-open-difference.md#closeout-delta) · [动态](../../reviews/m01-av/index.md#m10-d06-closeout-next)。

唯一原键 `core/dll/WpfGfx.sln`，职责限定主 DLL 的项目登记、配置和归组，无本地方法。[P01](d06-p01-dll-solution.md) 回链 `:6–75` 的登记及 `:395,397` 的展示层归组；主 DLL GUID 与 [D07](d07-wpfgfx-project-static-closure.md) 一致。不得以展示层关系替代项目引用，其他项目的配置不计本项；control util 的映射只回链 [C11](c11-control-util-project-static-closure.md)。

`:77–95` 四格逐项对齐，Debug／Release 保持配置名，x86 → Win32，x64 → x64；每组有相同取值的 ActiveCfg／Build.0／Deploy.0，均是声明，不当作已构建或部署。项目额外有 arm64，但 solution 没有对应配置；不扩大验收范围或推断有效选项。

<a id="d06-disposition"></a>
静态父项可勾：1 原键、零本地方法，主 DLL 对应关系及配置已处置；P01 不重计。正式 `NeedsEvidence` 保留实际 solution 解析、配置映射生效、导入和各格产物身份。方法 +0／+0，M10 **562／562**；正式组门不勾，四格 `NotRun`，`Stage3=GlobalLocked`。
