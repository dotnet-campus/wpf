# A05-P03 源第三窗：仅盘点

Owner `M10-S2-A05` · [领取范围](a05-p02-second-location.md#next-scope) · [签名账](checklist-001.md#a05-task) · [权威账](index.md#a05-local) · [动态](../../reviews/m01-av/index.md#m10-a05-p03-next)。

<a id="evidence"></a>

实读 A05a:161–240，回接 :159–160 的注释，配对使用 P02 已读 A05b:122 和 P01 已读 A05b:47–51。唯一闭合键 `A05a:166` `HRESULT CMILFactory::HrFindInterface(__in_ecount(1) REFIID riid, __deref_out void **ppvObject)`（166–190）；头用 `STDMETHOD(HrFindInterface)`，且出参注解拼写不同，按同名、参数类型和次序配对，不另计，实际调用约定待证。该体未见局部预处理分支。

A05a:202–240 的 `STDMETHODIMP_(void) CMILFactory::QueryCurrentGraphicsAccelerationCaps` 体切断，仅回接；A05b:47–51 是配对声明。共享宏的有效展开不在本包；不核候选、调用链或运行结果。

新增键 `SourceLocated / NeedsEvidence(mapping) / NotReviewed / NoneRecorded`；**+1 定位／+0 有限静态 Reviewed**。A05 `PendingExpansion`、完整方法分母 `Unknown / MethodInventoryIncomplete`、A04-NE01、正式门、四格 `NotRun`、`Stage3=GlobalLocked` 不变。

<a id="next-scope"></a>

唯一后继范围：A05a:241–320（不足至 EOF），回接 :202–240 的能力查询体，仅登记闭合定义、声明配对与宏／切断边界，不审查。
