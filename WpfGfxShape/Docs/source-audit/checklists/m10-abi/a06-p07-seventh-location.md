# A06-P07 light data 源第七窗：仅盘点

Owner `M10-S2-A06` · [领取](a06-p06-sixth-location.md#next-scope) · [签名账](checklist-001.md#a06-task) · [权威账](index.md#a06-local) · [动态](../../reviews/m01-av/index.md#m10-a06-p07-next)。

<a id="evidence"></a>

实读 A06a:481–560，承接 P06 的 :478–480。

| 新键 | 签名及范围 | 配对或回链 |
|---|---|---|
| A06a:479 | `void CMILLightData::Transform(CMILLight::TransformType type, const CMILMatrix *pmatTransform, float flScale)`，478–500 | A06b:70–74 第三参数名为 `flDistanceScale`，类型相同；前窗未计 |
| A06a:512 | `void AddColorRGB(dxlayer::color *pcolOut, const MilColorF *pcolIn)`，511–519 | `MIL_FORCEINLINE` 自由函数；[M08 已有原键引用](../m08-device/methods-color-base.md#L75)、[特化对照](../m08-device/support-color-specializations.md#L36)，不转记 Reviewed |
| A06a:538 | `void MAddColorRGB(MilColorF *pcolOut, const MilColorF *pcolLight, float flScalar)`，537–546 | `MIL_FORCEINLINE` 自由函数；不与上一函数合并 |

A06a:556–560 的 `GetLightContribution` 签名未闭合；A06b:76–81 已有声明，本窗不计。`MIL_FORCEINLINE`、`Assert`、标注及实际配置不展开，成员调用不另计。

+3 定位／+0 有限静态 Reviewed；三键 `SourceLocated / NeedsEvidence(mapping) / NotReviewed / NoneRecorded`。A06 `PendingExpansion`、正式分母、原待证、正式门、四格 `NotRun`、`Stage3=GlobalLocked` 不动。

<a id="next-scope"></a>

唯一后继 A06-P08：仅盘点 A06a:561–640，承接 :556–560 与 A06b:76–81；只计闭合定义。
