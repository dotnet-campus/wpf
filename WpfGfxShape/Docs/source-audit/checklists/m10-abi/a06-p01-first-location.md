# A06-P01 light data 头／源首窗：仅盘点

Owner `M10-S2-A06` · [领取范围](a05-p22-reconciliation.md#next-scope) · [签名账](checklist-001.md#a06-task) · [权威账](index.md#a06-local) · [动态](../../reviews/m01-av/index.md#m10-a06-first-location-next)。源码前缀 `src/Microsoft.DotNet.Wpf/src/WpfGfx/core/api/`；A06a=`api_lightdata.cpp`，A06b=`api_lightdata.h`。

<a id="evidence"></a>

实读 A06a:1–80、A06b:1–80。闭合的显式定义如下；类内定义虽未写 `inline` 关键字，仍按定义独立定位。

| 键 | 签名与定义范围 | 配对或条件 |
|---|---|---|
| A06a:29 | `void CMILLightData::Reset(bool fDeleteLights)`，29–74 | A06b:35 声明含默认值 `false`，不另计；体内 :68–70 `#if DBG` 不是独立定义 |
| A06b:30 | `CMILLightData::CMILLightData()`，30 | 类内定义；`Reset()` 是调用，不另计 |
| A06b:31 | `CMILLightData::~CMILLightData()`，31 | 类内定义，空体仍计一键 |
| A06b:42 | `bool CMILLightData::IsDiffuseEnabled() const`，42–45 | 类内定义 |
| A06b:47 | `bool CMILLightData::IsSpecularEnabled() const`，47–50 | 类内定义 |

A06b:23–24 前置声明、:35–40、:52–74 成员声明不另计；:76–80 为 `GetLightContribution` 的未读完整声明，不记定义。A06a:76–80 仅是下一方法注释。A06b:14,33 和 A06a:19 的共享宏未展开；A06a:14–15 包含和 `DBG` 有效配置待证。K4 仅线索，未查候选或审方法。

五键 `SourceLocated / NeedsEvidence(mapping) / NotReviewed / NoneRecorded`；**+5 定位／+0 有限静态 Reviewed**。A06 `PendingExpansion`、正式方法分母 `Unknown / MethodInventoryIncomplete`、A04-NE01、A05-NE01、正式门、四格 `NotRun`、`Stage3=GlobalLocked` 不变。

<a id="next-scope"></a>

唯一后继：A06a、A06b 各 :81–160（不足至 EOF），回接头声明 :76–80 与源注释 :76–80。仅盘点闭合定义、声明配对、共享宏及切断边界，不审方法。
