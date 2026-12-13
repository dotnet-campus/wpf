# M10 C03 — control DLL 托管使用方静态收口

[原账](checklist-002.md#c03-task) · [物理键](../../inventory/m10-abi/files-002.md#L15) · [差集](static-open-difference.md#closeout-delta) · [动态](../../reviews/m01-av/index.md#m10-c03-closeout-next)。

单原键 `core/control/dll/exports.cs` 的全文件 `:1–609`、47 个唯一方法键、非方法声明及项目纳入边界以 [P19](c03-p19-source-reconciliation.md) 为证；P01–P13 保留原签名和分支。四个 `milctrl.dll` 导入是声明，不并入方法账；反查该 DLL 字面名在 `src/Microsoft.DotNet.Wpf` 仅见本文件四处。未证项目直接纳入，不将 Common/Graphics 同名文件当成本原键，也不据此判死代码。

跨侧合同只回链 [P14 槽位](c03-p14-shared-layout.md)、[P15 借用](c03-p15-data-pointer-borrow.md)、[P16 异名标志](c03-p16-recolor-flag.md)、[P17 节名和版本](c03-p17-section-name-version.md)、[P18 导入／封送](c03-p18-import-export-marshalling.md)。对象句柄与借用 payload 不是同一所有权；声明偏移候选、节名前缀和源码配对不能替代生效布局、实际生产方或加载绑定。[C02](c02-control-exports-static-closure.md)／[C09](c09-control-util-static-closure.md) 保留各自原生职责。

<a id="c03-disposition"></a>
静态父项可勾：1 原键、47 个既有方法和 4 个既有导入声明，布局、消费与未解析边界已处置。正式 `NeedsEvidence` 保留纳入及 checked 配置、ABI 和封送、`MilCore-` 生产方和兼容性、更新／复位时序、跨调用借用期及候选映射。方法 +0／+0，C03 **47／47**，M10 **562／562**；正式组门不勾，四格 `NotRun`，`Stage3=GlobalLocked`。
