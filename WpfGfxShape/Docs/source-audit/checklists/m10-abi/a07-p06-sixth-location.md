# A07-P06 源第六窗：仅盘点

Owner `M10-S2-A07` · [领取](a07-p05-fifth-location.md#next-scope) · [签名账](checklist-001.md#a07-task) · [权威账](index.md#a07-local) · [动态](../../reviews/m01-av/index.md#m10-a07-p06-next)。

<a id="evidence"></a>

实读 A07a:401–480；头仅回配既见声明。闭合两键：

| 键 | 签名与定义范围 | 头声明 |
|---|---|---|
| A07a:385 | `void CMILLightSpot::Set(__in_ecount(1) const MilColorF *pcolorDiffuse, __in_ecount(1) const vector3 *pvec3Direction, __in_ecount(1) const vector3 *pvec3Position, float flRange, float flTheta, float flPhi, float flAttenuation0, float flAttenuation1, float flAttenuation2)`，:384–416 | A07b:225–235。 |
| A07a:428 | `override HRESULT CMILLightSpot::SendShaderData(__in_ecount(1) CHwPipelineShader *pShader, __in_ecount(1) const MilColorF &materialColor, __inout_ecount(1) MILSPHandle &hCurrentRegister) const`，:427–468 | A07b:240–244；参数名差异不另计。 |

A07a:478–480 聚光灯 `Transform` 截在签名，A07b:246–250 仅为声明，暂不计。前两定义体中的调用不另计，未审 shader 布局或生产绑定。

两键 `SourceLocated / NeedsEvidence(mapping) / NotReviewed / NoneRecorded`。+2 定位／+0 有限静态 Reviewed；A07 **18／0**，M10 **221／203**。原待证、`PendingExpansion`、正式分母 `Unknown / MethodInventoryIncomplete`、正式门、四格 `NotRun`、`Stage3=GlobalLocked` 不变。

<a id="next-scope"></a>

唯一后继 A07-P07：仅盘点 A07a:481–EOF，接聚光灯 `Transform` 的 :478–480，头仅回配既见声明。