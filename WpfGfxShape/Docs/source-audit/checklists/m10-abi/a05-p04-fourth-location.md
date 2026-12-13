# A05-P04 源第四窗：仅盘点

Owner `M10-S2-A05` · [领取范围](a05-p03-third-location.md#next-scope) · [签名账](checklist-001.md#a05-task) · [权威账](index.md#a05-local) · [动态](../../reviews/m01-av/index.md#m10-a05-p04-next)。

<a id="evidence"></a>

实读 A05a:241–320；:241 闭合 P03 切断体，头声明取自 P01。新增两键：

| 键 | 原定义签名及范围 | 配对与条件边界 |
|---|---|---|
| A05a:202 | `STDMETHODIMP_(void) CMILFactory::QueryCurrentGraphicsAccelerationCaps(bool fReturnCommonMinimum, __out_ecount(1) ULONG *pulDisplayUniqueness, __out_ecount(1) MilGraphicsAccelerationCaps *pCaps)`，202–241 | A05b:47–51 `STDMETHOD_(void, …)` 不另计 |
| A05a:250 | `STDMETHODIMP CMILFactory::CreateBitmapRenderTarget(UINT width, UINT height, MilPixelFormat::Enum format, FLOAT dpiX, FLOAT dpiY, MilRTInitialization::Flags dwFlags, __deref_out_ecount(1) IMILRenderTargetBitmap **ppIRenderTargetBitmap)`，250–311 | A05b:54–62 不另计；:300 为参数宏，未展开 |

两体没有可见的局部预处理围栏；宏的有效展开及入口 ABI 不由文本拼写推定。A05a:313–320 只有下一定义注释及返回宏，`CreateMediaPlayer` 不计。候选 K1/K2 未核。

两键 `SourceLocated / NeedsEvidence(mapping) / NotReviewed / NoneRecorded`；**+2 定位／+0 有限静态 Reviewed**。A05 `PendingExpansion`、完整方法分母 `Unknown / MethodInventoryIncomplete`、A04-NE01、正式门、四格 `NotRun`、`Stage3=GlobalLocked` 不变。

<a id="next-scope"></a>

唯一后继范围：A05a:321–400（不足至 EOF），回接 :320，按已读 A05b 配对；仅盘点闭合定义、条件及切断体，不审查。
