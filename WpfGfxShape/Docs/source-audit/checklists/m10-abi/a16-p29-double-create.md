# A16-P29 软件双缓冲位图创建

Owner `M10-S2-A16` · [领取](a16-p28-media-notify.md#next) · [签名账](checklist-001.md#a16-task) · [权威账](index.md#a16-local) · [动态](../../reviews/m01-av/index.md#m10-a16-p29-next)。仅 `A16:425`。

- 原 `core/api/exports.cpp:424–455`、`core/dll/wpfgfx.def:47`：先以 `CHECKPTR` 验出参（`shared/util/UtilLib/instrumentationapi.h:690`，空为 `E_POINTER`），再以 `WicPfToMil` 转换格式；失败不调创建；通过后把尺寸、DPI、转换格式、可选调色板和出参交 `CSwDoubleBufferedBitmap::Create`。出口不预清出参，转换失败不写槽。
- 限深候选 `WpfGfxShape/Code/WpfGfxShape/Abi/DoubleBufferedBitmapExports.cs:33–71`：先判输出及 GUID 指针，再清槽；创建背/前位图，格式不同时创建转换器；发布实例后转移三者，失败由 `finally` 清临时资源，OOM 映射 `0x8007000E`。可见预清行为不同，未展开 helper 的格式全集或实际绑定。

`SourceLocated / NeedsEvidence(mapping) / Reviewed / NeedsEvidence(finding)`。支持格式、调色板传播、失败哨兵和构造引用寿命及两架构绑定留原组；影响创建结果与所有权。另领核原格式表、实际生产与导入链。+0／+1，A16 **57／31**、M10 **353／327**；正式门与分母不动，四格 `NotRun`，`Stage3=GlobalLocked`。

<a id="next"></a>
唯一后继 A16-P30：仅 `:458` 软件双缓冲位图取背缓冲出口，核出参及引用。
