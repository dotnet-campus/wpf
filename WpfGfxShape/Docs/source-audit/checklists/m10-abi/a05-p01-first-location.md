# A05-P01 factory 首窗：仅盘点

Owner `M10-S2-A05` · [领取范围](a04-codec-factory.md#a05-first-location-scope) · [原签名账](checklist-001.md#a05-task) · [权威账](index.md#a05-local) · [动态](../../reviews/m01-av/index.md#m10-a05-first-location-next)。源码前缀 `src/Microsoft.DotNet.Wpf/src/WpfGfx/core/api/`；A05a=`api_factory.cpp`，A05b=`api_factory.h`。

<a id="evidence"></a>

实读 A05a:1–80、A05b:1–80。唯一闭合定义是 `A05a:29` `HRESULT WINAPI MILCreateFactory(__deref_out_ecount(1) IMILCoreFactory **ppIFactory, UINT SDKVersion)`（29–65），首窗未见包围它的局部预处理分支；A05a:15–16 的包含及本体宏不展开，有效配置、调用约定和入口绑定不据此判定。

A05a:75–80 的 `CMILFactory::Create` 定义切断；A05b:32–36 是其静态声明（出参名不同），不另计。A05b:41–75 是显示、能力查询及三个创建成员的声明；A05b:79–80 的类内 `IsDisplaySetInitialized` 切断，均不计入本包。A05b:15–16 是头守卫；A05b:18–19、38–39 及 A05a:18–20 的共享宏形态不按显式方法计，保留展开待证。

`A05a:29` 登记为 `SourceLocated / NeedsEvidence(mapping) / NotReviewed / NoneRecorded`；[K1/K2](../../plans/m10-abi/mapping.md#L12-L13) 仅为候选线索，未审候选。**+1 定位／+0 有限静态 Reviewed**。A04-NE01 不迁移、不关闭；A05 `PendingExpansion`，完整方法分母 `Unknown / MethodInventoryIncomplete`，正式门不动，四格 `NotRun`，`Stage3=GlobalLocked`。

<a id="next-scope"></a>

唯一后继范围：A05a、A05b 各 :81–160（若不足至 EOF），回接 A05a:75–80、A05b:79–80。仅登记闭合定义、配对声明、共享宏与切断体；不审方法，不推定有效配置。
