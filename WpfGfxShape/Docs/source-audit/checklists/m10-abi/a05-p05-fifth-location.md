# A05-P05 源第五窗：仅盘点

Owner `M10-S2-A05` · [领取范围](a05-p04-fourth-location.md#next-scope) · [签名账](checklist-001.md#a05-task) · [权威账](index.md#a05-local) · [动态](../../reviews/m01-av/index.md#m10-a05-p05-next)。

<a id="evidence"></a>

实读 A05a:321–400，回接 :320 的 `STDMETHODIMP`。新增两个闭合定义：

| 键 | 原定义签名及范围 | 配对 |
|---|---|---|
| A05a:320 | `STDMETHODIMP CMILFactory::CreateMediaPlayer(__inout_ecount(1) IUnknown *pEventProxy, bool canOpenAnyMedia, __deref_out_ecount(1) IMILMedia **ppMedia)`，320–340 | A05b:65–69，不另计 |
| A05a:349 | `STDMETHODIMP CMILFactory::CreateSWRenderTargetForBitmap(__inout_ecount(1) IWICBitmap *pIBitmap, __deref_out_ecount(1) IMILRenderTargetBitmap **ppIRenderTargetBitmap)`，349–387 | A05b:72–75，不另计 |

两体未见局部预处理围栏；:378 `DBG_STEP_RENDERING_COMMA_PARAM` 是参数宏，与 :327、:355 等共享宏一样未展开。A05a:389–400 仅见下一个定义的注释及 `__success(true) HRESULT`，不计 `UpdateDisplayState`。未核原调用链、候选映射或运行结果。

两键 `SourceLocated / NeedsEvidence(mapping) / NotReviewed / NoneRecorded`；**+2 定位／+0 有限静态 Reviewed**。A05 `PendingExpansion`、完整方法分母 `Unknown / MethodInventoryIncomplete`、A04-NE01、正式门、四格 `NotRun`、`Stage3=GlobalLocked` 不变。

<a id="next-scope"></a>

唯一后继范围：A05a:401–480（不足至 EOF），回接 :400 并以 A05b 已读声明去重；仅盘点闭合定义与切断边界，不审查。
