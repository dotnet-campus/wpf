# A05-P08 源第八窗：仅盘点

Owner `M10-S2-A05` · [范围](a05-p07-seventh-location.md#next-scope) · [签名账](checklist-001.md#a05-task) · [权威账](index.md#a05-local) · [动态](../../reviews/m01-av/index.md#m10-a05-p08-next)。

<a id="evidence"></a>

实读 A05a:561–640，接 P07 :517–560。:616 闭合唯一新键 `A05a:517` `HRESULT CMILFactory::ComputeRenderTargetTypeAndPresentTechnique(__in_opt HWND hwnd, MilWindowProperties::Flags flWindowProperties, MilWindowLayerType::Enum eWindowLayerType, MilRTInitialization::Flags InFlags, __out_ecount(1) MilRTInitialization::Flags * const pOutFlags)`（517–616）。A05b:89–96 的静态声明不另计。OS 版本调用不是预处理围栏；未见本体局部预处理分支，宏和调用实现未展开。

A05a:626–640 的 `CreateDesktopRenderTarget` 体未闭合，A05b:98–104 仅配对；:634 的 `API_ENTRY(CMILTestFactory::CreateDesktopRenderTarget)` 是宏实参拼写，不创建第二个方法键，也不据此确定绑定。

新增键 `SourceLocated / NeedsEvidence(mapping) / NotReviewed / NoneRecorded`；**+1 定位／+0 有限静态 Reviewed**。A05 `PendingExpansion`、完整方法分母 `Unknown / MethodInventoryIncomplete`、原待证、正式门、四格 `NotRun`、`Stage3=GlobalLocked` 不变。

<a id="next-scope"></a>

唯一后继：A05a:641–720（不足至 EOF），续接 :626–640，仅盘点闭合定义、声明配对、宏和切断边界。
