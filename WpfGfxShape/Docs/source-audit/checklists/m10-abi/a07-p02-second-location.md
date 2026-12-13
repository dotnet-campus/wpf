# A07-P02 light 对象源／头第二窗：仅盘点

Owner `M10-S2-A07` · [领取](a07-p01-first-location.md#next-scope) · [签名账](checklist-001.md#a07-task) · [权威账](index.md#a07-local) · [动态](../../reviews/m01-av/index.md#m10-a07-p02-next)。

<a id="evidence"></a>

实读 A07a／A07b 各 :81–160，接 P01 已见窗口。新增闭合显式定义：

| 键 | 定义签名与范围 | 配对 |
|---|---|---|
| A07a:56 | `override HRESULT CMILLightAmbient::SendShaderData(__in_ecount(1) CHwPipelineShader *pShader, __in_ecount(1) const MilColorF &materialColor, __inout_ecount(1) MILSPHandle &hCurrentRegister) const`，:55–91 | A07b:91–95；参数名差异不另计。 |
| A07a:101 | `void CMILLightDirectional::Set(__in_ecount(1) const MilColorF *pcolorDiffuse, __in_ecount(1) const vector3 *pvec3Direction)`，:100–111 | A07b:128–131，`dxlayer::vector3` 对应源 :20 的命名空间。 |
| A07a:123 | `override HRESULT CMILLightDirectional::SendShaderData(__in_ecount(1) CHwPipelineShader *pShader, __in_ecount(1) const MilColorF &materialColor, __inout_ecount(1) MILSPHandle &hCurrentRegister) const`，:122–145 | A07b:133–137；参数名差异不另计。 |
| A07b:83 | `CMILLightAmbient::CMILLightAmbient()`，:83 | 类内空体。 |
| A07b:97 | `void CMILLightAmbient::Transform(TransformType type, __in_ecount(1) const CMILMatrix *pTransform, float flScale) override`，:97–108 | 类内体；三处参数宏不是独立定义。 |
| A07b:124 | `CMILLightDirectional::CMILLightDirectional()`，:124 | 类内空体。 |

A07b:87–89 回配既有 A07a:35，不重计。A07a:155–160 方向灯 `Transform` 仅见签名，A07b:139–143 为声明，待体闭合再计。A07b:85/126 分配宏留共享支持；成员和继承声明不计，头 :160 留后窗续接。

六键 `SourceLocated / NeedsEvidence(mapping) / NotReviewed / NoneRecorded`。+6 定位／+0 有限静态 Reviewed；A07 **8／0**，M10 **211／203**。原待证、`PendingExpansion`、正式分母 `Unknown / MethodInventoryIncomplete`、正式门、四格 `NotRun`、`Stage3=GlobalLocked` 不变。

<a id="next-scope"></a>

唯一后继 A07-P03：A07a／A07b 各 :161–240，仅盘点；接源 :155–160 方向灯签名和头 :160 点灯类开头。