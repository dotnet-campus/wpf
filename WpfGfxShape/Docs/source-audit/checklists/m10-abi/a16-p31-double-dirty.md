# A16-P31 软件双缓冲位图添加脏矩形

Owner `M10-S2-A16` · [领取](a16-p30-double-back.md#next) · [签名账](checklist-001.md#a16-task) · [权威账](index.md#a16-local) · [动态](../../reviews/m01-av/index.md#m10-a16-p31-next)。仅 `A16:477`。

- 原 `core/api/exports.cpp:476–506`、`core/dll/wpfgfx.def:49`：验对象/矩形（空为 `E_POINTER`），按 X/Y/Width/Height 逐一 `IntToUInt`，首个失败即结束，不调对象；再按 XYWH 构造矩形，返回对象 `AddDirtyRect` 结果。有限读 `core/sw/swlib/doublebufferedbitmap.cpp:343–403`：空矩形不改列表；非空越界 `E_INVALIDARG`、满幅替换、已包含则忽略，达上限时合并。
- 候选 `WpfGfxShape/Code/WpfGfxShape/Abi/DoubleBufferedBitmapExports.cs:86–118`：同名 Stdcall；空指针拒绝，任一负分量回 `0x80070216`，零面积返回成功，用 64 位算右/下边后按背缓冲尺寸拒绝越界；满幅替换、包含则忽略，第六条进入合并。未认证实际矩形结构绑定或列表消费者。

`SourceLocated / NeedsEvidence(mapping) / Reviewed / NeedsEvidence(finding)`。布局、阈值、复制/提交端如何消费脏区以及两架构绑定仍归原组；影响重绘覆盖。另领核实际导入及复制路径。+0／+1，A16 **57／33**、M10 **353／329**；正式门与分母不动，四格 `NotRun`，`Stage3=GlobalLocked`。

<a id="next"></a>
唯一后继 A16-P32：仅 `:510` 软件双缓冲位图保护背缓冲出口。
