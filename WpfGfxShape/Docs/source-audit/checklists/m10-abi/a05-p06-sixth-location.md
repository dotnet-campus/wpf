# A05-P06 源第六窗：切断体盘点

Owner `M10-S2-A05` · [领取范围](a05-p05-fifth-location.md#next-scope) · [签名账](checklist-001.md#a05-p06-boundary) · [权威账](index.md#a05-local) · [动态](../../reviews/m01-av/index.md#m10-a05-p06-next)。

<a id="evidence"></a>

实读 A05a:401–480，回接 :400，确认待闭合签名为 `__success(true) HRESULT CMILFactory::UpdateDisplayState(__out_ecount(1) bool *pDisplayStateChanged, __out_ecount(1) int *pDisplayCount)`，体自 :405 起；:479 只闭合 `if (FAILED(hr))`，不是定义终点。A05b:41–44 的 `__success(true) STDMETHOD(UpdateDisplayState)` 声明仅配对，`override` 与 SAL 不产生额外键，不推导 ABI。:412、:414 的调用也不另计，未见本段的局部预处理围栏，宏不展开。

本包交付的是切断边界，**+0 定位／+0 有限静态 Reviewed**，未将未闭合体登记为 `SourceLocated`。A05 `PendingExpansion`、完整方法分母 `Unknown / MethodInventoryIncomplete`、A04-NE01、正式门、四格 `NotRun`、`Stage3=GlobalLocked` 不变。

<a id="next-scope"></a>

唯一后继范围：A05a:481–560（不足至 EOF），回接 :400–480；仅登记闭合定义、声明配对、条件与切断边界，不审查。
