# A06-P04 light data 源第四窗：仅盘点

Owner `M10-S2-A06` · [领取及前窗](a06-p03-third-location.md#next-scope) · [签名账](checklist-001.md#a06-task) · [权威账](index.md#a06-local) · [动态](../../reviews/m01-av/index.md#m10-a06-p04-next)。

<a id="evidence"></a>

实读 A06a:241–320，承接 P03 的 :219–240；A06b 已至 EOF，复用 P01–P03 声明证据。

| 新键 | 签名及闭合范围 | 配对 |
|---|---|---|
| A06a:220 | `HRESULT CMILLightData::AddSpotLight(CMILLightSpot *pSpotLight)`，219–244 | A06b:100–102；前窗未计，本窗闭合；体内 `DBG` 不另计 |
| A06a:254 | `void CMILLightData::SubtractAmbientLight(const CMILLightAmbient *pAmbientLight)`，253–263 | A06b:88–90；不沿用 :248 注释名 |
| A06a:282 | `bool CMILLightData::SetMaterialSpecularPower(float flSpecularPower)`，281–291 | A06b:52 |
| A06a:302 | `bool RGBAreEqual(const MilColorF &color1, const MilColorF &color2)`，302–308 | `MIL_FORCEINLINE` 自由函数，非 CMILLightData 成员；头中无独立配对声明 |

A06a:310–320 仅 `SetMaterialAmbientColor` 的注释前段，未计；`MIL_FORCEINLINE`、`RRETURN`、标注宏与有效配置未展开。四键仅 `SourceLocated / NeedsEvidence(mapping) / NotReviewed / NoneRecorded`；+4 定位／+0 有限静态 Reviewed。A06 `PendingExpansion`、正式分母、待证、正式门、四格 `NotRun` 与 `Stage3=GlobalLocked` 不变。

<a id="next-scope"></a>

唯一后继 A06-P05：仅盘点 A06a:321–400，回接 :310–320 与 A06b 声明；只计闭合定义。
