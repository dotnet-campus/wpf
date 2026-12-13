# A06-P05 light data 源第五窗：仅盘点

Owner `M10-S2-A06` · [领取](a06-p04-fourth-location.md#next-scope) · [签名账](checklist-001.md#a06-task) · [权威账](index.md#a06-local) · [动态](../../reviews/m01-av/index.md#m10-a06-p05-next)。

<a id="evidence"></a>

实读 A06a:321–400，回接前窗 :310–320；与 A06b:53–55 配对。

| 新键 | 签名及定义范围 | 声明 |
|---|---|---|
| A06a:326 | `bool CMILLightData::SetMaterialAmbientColor(const MilColorF &ambientColorScRGB)`，325–341 | A06b:53 |
| A06a:359 | `bool CMILLightData::SetMaterialDiffuseColor(const MilColorF &diffuseColorScRGB)`，358–373 | A06b:54 |

`SetMaterialSpecularColor` 为 A06a:391／A06b:55，定义体在 :400 切断，不计。`RGBAreEqual` 这里是调用，回链 [P04 定义键](a06-p04-fourth-location.md#evidence)，不重复登记；标注与共享实现不展开，不认定转换或 ABI 合同。

+2 定位／+0 有限静态 Reviewed；两键 `SourceLocated / NeedsEvidence(mapping) / NotReviewed / NoneRecorded`。A06 `PendingExpansion`、正式分母、原待证、正式门、四格 `NotRun`、`Stage3=GlobalLocked` 不动。

<a id="next-scope"></a>

唯一后继 A06-P06：仅盘点 A06a:401–480，承接 :390–400，沿用头声明；只计闭合定义。
