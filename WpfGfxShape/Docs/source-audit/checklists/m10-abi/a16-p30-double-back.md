# A16-P30 软件双缓冲位图取背缓冲

Owner `M10-S2-A16` · [领取](a16-p29-double-create.md#next) · [签名账](checklist-001.md#a16-task) · [权威账](index.md#a16-local) · [动态](../../reviews/m01-av/index.md#m10-a16-p30-next)。仅 `A16:458`。

- 原 `core/api/exports.cpp:457–474`、`core/dll/wpfgfx.def:48`：先验对象和位图出参（`CHECKPTR`，空则 `E_POINTER`），不验大小指针；调用 `void GetBackBuffer` 后回 `S_OK`。`core/sw/swlib/doublebufferedbitmap.cpp:269–280` 写原背缓冲并仅在大小指针非空时写保存的大小；`shared/util/UtilLib/UtilMisc.h:68` 的 `SetInterface` 赋值并为非空接口 AddRef，不释放出参的旧值。
- 限深候选 `WpfGfxShape/Code/WpfGfxShape/Abi/DoubleBufferedBitmapExports.cs:73–81`：同名 Stdcall，空对象或出参回 `E_POINTER`，先 Retain 背缓冲再写句柄，可选写内部 `Size`，回 0。无额外复制；本包未认证 Retain 与外部 WIC 释放链。

`SourceLocated / NeedsEvidence(mapping) / Reviewed / NeedsEvidence(finding)`。真实对象来源、大小口径、调用方释放及两架构绑定留原组，影响访问边界和引用平衡。另领从创建者及 WIC 使用方核取。+0／+1，A16 **57／32**、M10 **353／328**；正式门及分母不动，四格 `NotRun`，`Stage3=GlobalLocked`。

<a id="next"></a>
唯一后继 A16-P31：仅 `:477` 软件双缓冲位图添加脏矩形出口，核转换与失败传播。
