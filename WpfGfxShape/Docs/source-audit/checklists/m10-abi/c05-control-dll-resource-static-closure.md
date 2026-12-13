# M10 C05 — control DLL 资源静态收口

[原账](checklist-002.md#c05-task) · [物理键](../../inventory/m10-abi/files-002.md#L17) · [差集](static-open-difference.md#closeout-delta) · [动态](../../reviews/m01-av/index.md#m10-c05-closeout-next)。

单原键 `core/control/dll/milctrl.rc:1` 至 EOF。唯一输入 `<NativeVersion.rc>`，无本地版本字面值、分支或方法，证据回链 [P01](c05-p01-control-resource.md)；本轮对账不重计。源树同名引用反查只见此文件、`PenImc/dll/PenImc.rc:13`、`WpfGfx/core/dll/milcore.rc:6`，后两者是并列消费者，不是本资源的生成器；共同来源仍未知，参见 [D03](d03-p01-dll-resource.md)。

输出边限字面 `milctrl.vcxproj:34` 的无本地条件 `ResourceCompile` 项，目标名及导入边回链 [C06](c06-control-dll-project-static-closure.md)。不把资源项视作已链接，也不把另两个消费者的版本传播推作 milctrl 的结果。

<a id="c05-disposition"></a>
静态父项可勾：1 原键、零本地方法，唯一包含、来源边界和资源消费已处置。正式 `NeedsEvidence`：有效资源包含路径、实际输入身份与版本值、产物中的版本资源及架构收据。方法 +0／+0，M10 **562／562**；正式组门不勾，四格 `NotRun`，`Stage3=GlobalLocked`。
