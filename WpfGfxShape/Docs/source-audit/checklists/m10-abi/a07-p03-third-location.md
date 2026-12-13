# A07-P03 light 对象源／头第三窗：仅盘点

Owner `M10-S2-A07` · [领取](a07-p02-second-location.md#next-scope) · [签名账](checklist-001.md#a07-task) · [权威账](index.md#a07-local) · [动态](../../reviews/m01-av/index.md#m10-a07-p03-next)。

<a id="evidence"></a>

实读两文件各 :161–240，接 P02 截断处。闭合显式定义：

| 键 | 签名与定义范围 | 配对 |
|---|---|---|
| A07a:156 | `override void CMILLightDirectional::Transform(TransformType type, __in_ecount(1) const CMILMatrix *pTransform, float flScale)`，:155–193 | A07b:139–143；:179–181 `DBG_ANALYSIS` 不另计。 |
| A07a:203 | `void CMILLightPoint::Set(__in_ecount(1) const MilColorF *pcolorDiffuse, __in_ecount(1) const vector3 *pvec3Position, float flRange, float flAttenuation0, float flAttenuation1, float flAttenuation2)`，:202–223 | A07b:168–175。 |
| A07b:164 | `CMILLightPoint::CMILLightPoint()`，:164 | 类内空体。 |
| A07b:221 | `CMILLightSpot::CMILLightSpot()`，:221 | 类内空体。 |

A07a:234–240 点灯 `SendShaderData` 仅到开括号，与头 :180–184 配对但暂不计；头 :177–178、:186–190、:225–238 为声明，:240 聚光灯 `SendShaderData` 声明截断。头 :166/223 分配宏及 :192–207 字段不计。

四键 `SourceLocated / NeedsEvidence(mapping) / NotReviewed / NoneRecorded`。+4 定位／+0 有限静态 Reviewed；A07 **12／0**，M10 **215／203**。原待证、`PendingExpansion`、正式分母 `Unknown / MethodInventoryIncomplete`、正式门、四格 `NotRun`、`Stage3=GlobalLocked` 不变。

<a id="next-scope"></a>

唯一后继 A07-P04：A07a :241–320、A07b :241–EOF，仅盘点；接源 :234–240 点灯体及头 :240 聚光灯声明。