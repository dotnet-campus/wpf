# A06-P03 light data 头／源第三窗：仅盘点

Owner `M10-S2-A06` · [领取](a06-p02-second-location.md#next-scope) · [签名账](checklist-001.md#a06-task) · [权威账](index.md#a06-local) · [动态](../../reviews/m01-av/index.md#m10-a06-p03-next)。

<a id="evidence"></a>

实读 A06a:161–240、A06b:161–194（EOF）；回接 [P02](a06-p02-second-location.md#evidence) 的源注释 :156–160 和头声明。

| 新键 | 签名及闭合定义 | 声明 |
|---|---|---|
| A06a:164 | `HRESULT CMILLightData::AddDirectionalLight(CMILLightDirectional *pDirectionalLight)`，163–177 | A06b:92–94 |
| A06a:187 | `HRESULT CMILLightData::AddPointLight(CMILLightPoint *pPointLight)`，186–206 | A06b:96–98 |

A06a:220 `AddSpotLight` 与 A06b:100–102 声明配对，但体在 :240 切断，不计；体内 :235–240 `DBG` 不另计。A06b:161–189 仅数据成员（:184–186 `DBG` 保护调试计数），类在 :190 闭合；模板成员不是方法定义。`__in_ecount`、`IFC`、`RRETURN`、`DBG` 不展开或认定配置。

+2 定位／+0 有限静态 Reviewed；两键 `SourceLocated / NeedsEvidence(mapping) / NotReviewed / NoneRecorded`。A06 `PendingExpansion`，完整分母、原待证、正式门、四格 `NotRun` 与 `Stage3=GlobalLocked` 不变。

<a id="next-scope"></a>

唯一后继 A06-P04：仅盘点 A06a:241–320，承接已读的 :219–240；头文件已至 EOF，只回接配对声明，不重计。
