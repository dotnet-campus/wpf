# A05-P02 头／源第二窗：仅盘点

Owner `M10-S2-A05` · [领取范围](a05-p01-first-location.md#next-scope) · [签名账](checklist-001.md#a05-task) · [权威账](index.md#a05-local) · [动态](../../reviews/m01-av/index.md#m10-a05-p02-next)。A05a/A05b 沿用 P01 文件键。

<a id="evidence"></a>

实读 A05a:81–160、A05b:81–140（EOF），回接首窗两处切断体。以下五键为闭合显式定义，原签名按文本记载；头声明不重计。

| 键 | 签名及定义范围 | 条件／配对 |
|---|---|---|
| A05a:75 | `HRESULT CMILFactory::Create(__deref_out_ecount(1) CMILFactory **ppFactory)`，75–97 | A05b:32–36 静态声明，出参名不同 |
| A05a:106 | `CMILFactory::CMILFactory()`，106–113 | A05b:113 声明；初始化列表不是独立键 |
| A05a:122 | `CMILFactory::~CMILFactory()`，122–129 | A05b:114 虚析构声明，不增键 |
| A05a:138 | `HRESULT CMILFactory::Init(void)`，138–157 | A05b:116–119 声明 |
| A05b:79 | `inline bool CMILFactory::IsDisplaySetInitialized() const`，79–82 | 类内定义，在 15–138 头守卫内 |

源窗口未见上述四体的局部预处理分支；A05a:159–160 仅开始注释，不登记定义。A05b:89–109、122 尚仅声明；:126–135 是数据成员，头守卫与首窗共享宏均不另计，宏／包含的有效展开仍待证。K1/K2 未核候选。

各新增键 `SourceLocated / NeedsEvidence(mapping) / NotReviewed / NoneRecorded`；**+5 定位／+0 有限静态 Reviewed**。A05 `PendingExpansion`、完整方法分母 `Unknown / MethodInventoryIncomplete`、A04-NE01、正式门、四格 `NotRun`、`Stage3=GlobalLocked` 不变。

<a id="next-scope"></a>

唯一后继范围：A05a:161–240（不足至 EOF），A05b 已到 EOF，仅用作声明配对。只盘点闭合定义、条件宏和跨窗边界，无方法审查。
