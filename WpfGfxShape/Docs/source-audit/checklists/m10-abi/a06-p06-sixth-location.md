# A06-P06 light data 源第六窗：仅盘点

Owner `M10-S2-A06` · [领取](a06-p05-fifth-location.md#next-scope) · [签名账](checklist-001.md#a06-task) · [权威账](index.md#a06-local) · [动态](../../reviews/m01-av/index.md#m10-a06-p06-next)。

<a id="evidence"></a>

实读 A06a:401–480，承接 [P05](a06-p05-fifth-location.md#evidence) 的 :390–400；头声明沿用 A06b:55–74。

| 新键 | 签名及定义范围 | 声明或边界 |
|---|---|---|
| A06a:391 | `bool CMILLightData::SetMaterialSpecularColor(const MilColorF &specularColorScRGB)`，390–406 | A06b:55；前窗未计，本窗闭合 |
| A06a:422 | `void CMILLightData::SetMaterialEmissiveColor(const MilColorF &emissiveColorScRGB)`，421–429 | A06b:56；以 `void` 签名为准，不沿用 :415–416 旧注释 |
| A06a:440 | `MilColorF CMILLightData::GetMaterialEmissiveColor() const`，439–443 | A06b:58 |

A06a:478–480 是 `Transform` 截断签名，头声明 A06b:70–74；本窗不计。:445–477 注释不作为调用者证据；标注和共享调用不展开。

+3 定位／+0 有限静态 Reviewed；三键 `SourceLocated / NeedsEvidence(mapping) / NotReviewed / NoneRecorded`。A06 `PendingExpansion`、正式分母、原待证、正式门、四格 `NotRun`、`Stage3=GlobalLocked` 不动。

<a id="next-scope"></a>

唯一后继 A06-P07：仅盘点 A06a:481–560，承接 :478–480 与已读头声明；只计闭合定义。
