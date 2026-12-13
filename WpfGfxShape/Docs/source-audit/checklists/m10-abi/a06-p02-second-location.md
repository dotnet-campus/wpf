# A06-P02 light data 头／源第二窗：仅盘点

Owner `M10-S2-A06` · [领取](a06-p01-first-location.md#next-scope) · [签名账](checklist-001.md#a06-task) · [权威账](index.md#a06-local) · [动态](../../reviews/m01-av/index.md#m10-a06-p02-next)。文件键沿用 P01。

<a id="evidence"></a>

实读 A06a、A06b 各 :81–160，回接各 :76–80；声明配对复核 A06b:37–68。闭合定义如下。

| 键 | 签名与范围 | 配对或边界 |
|---|---|---|
| A06a:87 | `void CMILLightData::EnableDiffuseAndSpecularCalculation(bool fCalcDiffuse, bool fCalcSpecular)`，86–94 | A06b:37–40 |
| A06a:107 | `void CMILLightData::SetCameraPosition(float flX, float flY, float flZ)`，106–116 | A06b:60–64 |
| A06a:130 | `void CMILLightData::SetReflectNormals(bool fReflectNormals)`，129–135 | A06b:66–68；以实际签名为准，不取 :120 注释名 |
| A06a:145 | `void CMILLightData::AddAmbientLight(const CMILLightAmbient *pAmbientLight)`，144–154 | A06b:83–85；两处 `__in_ecount(1)`；[M03 已有环境光调用边](../../reviews/m03-resources/q02-ambient-light.md#L31)，不转记 Reviewed |
| A06b:111 | `float CMILLightData::GetNormalScale() const`，111–114 | 类内定义 |
| A06b:116 | `int CMILLightData::GetLightingPass() const`，116–119 | 类内定义 |
| A06b:121 | `UINT CMILLightData::GetNumDirectionalLights() const`，121–124 | 类内定义 |
| A06b:126 | `UINT CMILLightData::GetNumPointLights() const`，126–129 | 类内定义 |
| A06b:131 | `UINT CMILLightData::GetNumSpotLights() const`，131–137 | 类内定义；:133–135 `DBG` 不是另一方法 |

A06b:76–81 闭合的是声明；:88–109、:139–155 其余声明不计定义。A06a:156–160 是 `AddDirectionalLight` 注释前段，未计。`DBG`、`Assert`、标注宏和 P01 共享宏不展开；配置和 K4 映射仍待证。

九键仅 `SourceLocated / NeedsEvidence(mapping) / NotReviewed / NoneRecorded`；+9 定位／+0 有限静态 Reviewed。A06 `PendingExpansion`，正式分母、原待证、正式门、四格 `NotRun`、`Stage3=GlobalLocked` 不动。

<a id="next-scope"></a>

唯一后继 A06-P03：A06a、A06b 各 :161–240（不足至 EOF），承接源 :156–160 与头部类尾；仅盘点闭合定义、声明配对、条件和切断边界。
