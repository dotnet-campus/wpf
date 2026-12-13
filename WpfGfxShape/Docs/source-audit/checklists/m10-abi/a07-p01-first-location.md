# A07-P01 light 对象源／头首窗：仅盘点

Owner `M10-S2-A07` · [领取](a06-p21-reconciliation.md#next-scope) · [签名账](checklist-001.md#a07-task) · [权威账](index.md#a07-local) · [动态](../../reviews/m01-av/index.md#m10-a07-p01-next)。源码前缀 `src/Microsoft.DotNet.Wpf/src/WpfGfx/core/api/`；A07a=`api_lights.cpp`，A07b=`api_lights.h`。

<a id="evidence"></a>

实读 A07a／A07b 各 :1–80。闭合的显式定义仅两键：

| 键 | 签名与读取范围 |
|---|---|
| A07a:35 | `void CMILLightAmbient::Set(__in_ecount(1) const MilColorF *pcolorAmbient)`，:34–44；体内 `DBG_ANALYSIS` 块不另计。 |
| A07b:60 | `CMILLight::CMILLight()`，:60–65；类内定义，`DBG_ANALYSIS` 体内分支及 :67–69 成员不另计。 |

A07a:55–80 `CMILLightAmbient::SendShaderData` 是截断体，留后窗闭合；:19 包含、:22–25 四条 `MtDefine` 与 A07b:19–22 四条 `MtExtern` 为共享支持，不展开、不计方法。A07b:24 前置声明、:37–45 枚举及 :47–57 两条 `PURE` 声明不计；:79–80 环境灯类开头仅续接上下文。

两键 `SourceLocated / NeedsEvidence(mapping) / NotReviewed / NoneRecorded`。+2 定位／+0 有限静态 Reviewed；A07 **2／0**，M10 **205／203**。不迁移 A06 待证，不改 `PendingExpansion`、正式分母 `Unknown / MethodInventoryIncomplete`、正式门、四格 `NotRun` 或 `Stage3=GlobalLocked`。

<a id="next-scope"></a>

唯一后继 A07-P02：A07a／A07b 各 :81–160，仅盘点；接源 :55–80 截断体和头 :79–80 类开头，闭合定义只计一次。