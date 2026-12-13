# A07-P07 源尾：仅盘点

Owner `M10-S2-A07` · [领取](a07-p06-sixth-location.md#next-scope) · [签名账](checklist-001.md#a07-task) · [权威账](index.md#a07-local) · [动态](../../reviews/m01-av/index.md#m10-a07-p07-next)。

<a id="evidence"></a>

实读 A07a:481–554（EOF）；头仅回配既见声明。闭合三键：

| 键 | 签名与定义范围 | 头声明 |
|---|---|---|
| A07a:479 | `override void CMILLightSpot::Transform(TransformType type, __in_ecount(1) const CMILMatrix *pTransform, float flScale)`，:478–505 | A07b:246–250；源 :491–498 `DBG_ANALYSIS` 不另计。 |
| A07a:518 | `float CMILLightSpot::GetSpotlightFactor(__in_ecount(1) vector3 const *vec3ToLight) const`，:517–536 | A07b:237。 |
| A07a:548 | `bool CMILLightSpot::IsSpot() const`，:547–551 | A07b:238。 |

:552–554 无定义。P01–P07 窗口计数 2+6+4+1+3+2+3=21（源 15，头 6），两文件均盘到 EOF；声明、共享宏、隐式成员及调用边未计，不据此得出正式分母。

三键 `SourceLocated / NeedsEvidence(mapping) / NotReviewed / NoneRecorded`。+3 定位／+0 有限静态 Reviewed；A07 **21／0**，M10 **224／203**。原待证、`PendingExpansion`、正式分母 `Unknown / MethodInventoryIncomplete`、正式门、四格 `NotRun`、`Stage3=GlobalLocked` 不变。

<a id="next-scope"></a>

唯一后继 A07-P08：仅静态审查五个头内显式构造 `A07b:60/83/124/164/221`，并记录构造链与调试标志边界；不转领分配宏、隐式析构或候选绑定。