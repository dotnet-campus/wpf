# A07-P05 源第五窗：仅盘点

Owner `M10-S2-A07` · [领取](a07-p04-fourth-location.md#next-scope) · [签名账](checklist-001.md#a07-task) · [权威账](index.md#a07-local) · [动态](../../reviews/m01-av/index.md#m10-a07-p05-next)。

<a id="evidence"></a>

实读 A07a:321–400；头已至 EOF。接上窗后闭合三键：

| 键 | 签名与定义范围 | 头声明 |
|---|---|---|
| A07a:285 | `override void CMILLightPoint::Transform(TransformType type, __in_ecount(1) const CMILMatrix *pTransform, float flScale)`，:284–342 | A07b:186–190；源 :322–324 `DBG_ANALYSIS` 不另计。 |
| A07a:355 | `float CMILLightPoint::GetSpotlightFactor(__in_ecount(1) vector3 const *vec3ToLight) const`，:354–360 | A07b:177。 |
| A07a:372 | `bool CMILLightPoint::IsSpot() const`，:371–375 | A07b:178。 |

A07a:384–400 聚光灯 `Set` 截在对点灯 `Set` 的调用，暂不计；预配头 :225–235。声明及函数调用不重计。

三键 `SourceLocated / NeedsEvidence(mapping) / NotReviewed / NoneRecorded`。+3 定位／+0 有限静态 Reviewed；A07 **16／0**，M10 **219／203**。原待证、`PendingExpansion`、正式分母 `Unknown / MethodInventoryIncomplete`、正式门、四格 `NotRun`、`Stage3=GlobalLocked` 不变。

<a id="next-scope"></a>

唯一后继 A07-P06：仅盘点 A07a:401–480，接聚光灯 `Set` 的 :384–400 截断体，头仅回配既见声明。