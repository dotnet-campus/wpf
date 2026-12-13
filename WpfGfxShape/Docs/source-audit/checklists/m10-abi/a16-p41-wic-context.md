# A16-P41 WIC 颜色上下文代理

Owner `M10-S2-A16` · [领取](a16-p40-system-update.md#next) · [签名账](checklist-001.md#a16-task) · [权威账](index.md#a16-local) · [动态](../../reviews/m01-av/index.md#m10-a16-p41-next)。仅 `:948`、`:976`、`:1002`。

原 `core/api/exports.cpp:947–1016`、`core/dll/wpfgfx.def:132–134`：先验上下文、再验实际长度/类型/EXIF 出参，空为 `E_INVALIDARG`，不预清；ProfileBytes 不验可选缓冲，原样传容量、缓冲及实际长度；另两条只传对应出参。虚方法 HRESULT 通过 IFC/RRETURN 返回；出口不增引用或转换数据。

限深候选 `WpfGfxShape/Code/WpfGfxShape/Abi/ColorContextExports.cs:8–29`：同名 Stdcall，按相同必需指针拒绝空，分别委派槽 7、6、8；不替换缓冲或预清，类型使用 `uint*` 载体。

三键 `SourceLocated / NeedsEvidence(mapping) / Reviewed / NeedsEvidence(finding)`。实际 WIC 对象、容量查询和失败槽、枚举/槽及两架构绑定保留原组；另领从真实对象与导入使用方核取。+0／+3，A16 **57／57**、M10 **353／353**，只覆盖已盘点显式键，正式门及分母不动，四格 `NotRun`，`Stage3=GlobalLocked`。

<a id="next"></a>
唯一后继 A16-P42：核显式签名三账差集，并限深处置 A16 PCH、宏与导出绑定支持；证据不足保留 `PendingExpansion`。
