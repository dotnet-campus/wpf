# A16-P32 软件双缓冲位图保护背缓冲

Owner `M10-S2-A16` · [领取](a16-p31-double-dirty.md#next) · [签名账](checklist-001.md#a16-task) · [权威账](index.md#a16-local) · [动态](../../reviews/m01-av/index.md#m10-a16-p32-next)。仅 `A16:510`。

- 原 `core/api/exports.cpp:509–523`、`core/dll/wpfgfx.def:50`：判对象空回 `E_POINTER`，否则调用 `ProtectBackBuffer`，以 IFC/RRETURN 走统一清理并返回 HRESULT；无复制或引用调整。`core/sw/swlib/doublebufferedbitmap.cpp:488–507` 的实现将写保护委派给现有背缓冲的 `ProtectBitmap`，不是注释提到的复制方案。
- 限深候选 `WpfGfxShape/Code/WpfGfxShape/Abi/DoubleBufferedBitmapExports.cs:83–84` 与 `Abi/SoftwareBitmap.cs:129–134`：同名 Stdcall，空对象 `E_POINTER`；通过现有背位图对 `Pixels/Size` 请求只读保护，成功回 0、失败走 `LastError()`；未审实际保护页、后续锁及恢复。

`SourceLocated / NeedsEvidence(mapping) / Reviewed / NeedsEvidence(finding)`。实际尺寸/地址、失败转换、旧指针上的写保护和后续释放、两架构绑定仍归原组；影响背缓冲可变性。另领沿实际背缓冲生产与写锁生命周期取证。+0／+1，A16 **57／34**、M10 **353／330**；正式门及分母不动，四格 `NotRun`，`Stage3=GlobalLocked`。

<a id="next"></a>
唯一后继 A16-P33：仅 `:705`、`:711` 流包装器构造与析构，核描述符快照及关闭回调。
