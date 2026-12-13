# A06-P12 light data 源尾：仅盘点

Owner `M10-S2-A06` · [领取](a06-p11-shader-location.md#next-scope) · [签名账](checklist-001.md#a06-task) · [权威账](index.md#a06-local) · [动态](../../reviews/m01-av/index.md#m10-a06-p12-next)。

<a id="evidence"></a>

实读 A06a:881–1056 至文件尾；回核 A06b:1–194。闭合定义及声明配对如下，声明不增键。

| 键 | 完整签名及定义范围 | A06b 配对 |
|---|---|---|
| A06a:889 | `bool CMILLightData::RequiresDestinationBlending() const`，889–906 | :139 |
| A06a:917 | `MIL_FORCEINLINE void CMILLightData::ComputeHalfVector(__in_ecount(1) const dxlayer::vector3 *pvec3CameraPos, __in_ecount(1) const dxlayer::vector3 *pvec3VertexPos, __in_ecount(1) const dxlayer::vector3 *pvec3L, __out_ecount(1) dxlayer::vector3 *pvec3H)`，917–930 | :145–150，私有 `static` 声明 |
| A06a:943 | `HRESULT CMILLightData::AddPointOrSpotLightInternal(__in_ecount(1) CMILLightPoint *pPointLight, bool &fLightAdded)`，943–984 | :152–155；:934 注释中的近似名不是另一定义 |
| A06a:995 | `void CMILLightData::SetLightingPass(int lvLightingPass)`，995–999 | :109 |
| A06a:1010 | `HRESULT CMILLightData::Copy(__in_ecount(1) CMILLightData const &rvalue)`，1010–1051 | :141 |

A06a:1052–1056 仅空行；A06b:157–190 仅成员布局及注释，其中 :184–186 的 `DBG` 字段不另计方法。A06b:14,33 和 A06a:19 共享宏支持、有效 `DBG` 配置及布局/ABI 仍待证；本窗不将宏调用当显式定义，也不穷尽宏展开。

+5 定位／+0 有限静态 Reviewed；五键 `SourceLocated / NeedsEvidence(mapping) / NotReviewed / NoneRecorded`。A06 `PendingExpansion`，正式分母 `Unknown / MethodInventoryIncomplete`；原待证、正式门、四格 `NotRun`、`Stage3=GlobalLocked` 不变。

<a id="next-scope"></a>

唯一后继 A06-P13：有界静态审查 shader pass 选择及常量上传职责片，只领取 `A06a:761/889/995`、`A06b:116` 四签名。A06 之外仅取必要候选定位线索，不另开组；CPU 光照、灯集合、材质状态与宏支持不在本批。