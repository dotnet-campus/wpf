# A07-P12 灯因子与类型查询：有限静态审查

Owner `M10-S2-A07` · [领取](a07-p11-shader-upload.md#next-scope) · [签名账](checklist-001.md#a07-task) · [权威账](index.md#a07-local) · [动态](../../reviews/m01-av/index.md#m10-a07-p12-next)。

<a id="evidence"></a>

| 原键 | 有限静态证据（`api_lights.cpp`） |
|---|---|
| A07a:355 `CMILLightPoint::GetSpotlightFactor` | :354–360 为 const 定义，忽略方向指针，不解引用，不写字段，固定返回 `1.0f`。 |
| A07a:372 `CMILLightPoint::IsSpot` | :371–375 为 const 定义，固定返回 `false`；头 :178 声明虚入口，不把基类结果归给覆盖实现。 |
| A07a:518 `CMILLightSpot::GetSpotlightFactor` | :517–536 解引用方向指针，与工作空间 `m_vec3InvDirection` 点乘得 `ρ`；先判断 `ρ > m_flCosTheta` 返回 1，再判断 `ρ <= m_flCosPhi` 返回 0，其余用 `(ρ−m_flCosPhi)/(m_flCosTheta−m_flCosPhi)`。不读视图方向或 `m_flFalloff`，无本地空指针、归一化或非有限值回退。有限且两阈值相等时，两个比较覆盖全部可比较输入，不进入除法；NaN 不据此保证。 |
| A07a:548 `CMILLightSpot::IsSpot` | :547–551 固定返回 `true`，不依赖角度字段或因子结果；头 :238 对应覆盖声明。 |

四键 `SourceLocated / NeedsEvidence(mapping) / Reviewed / NeedsEvidence(finding)`。+0 定位／+4 有限静态 Reviewed；A07 **21／21**，M10 **224／224**。仅对已定位显式定义计数，原待证、`PendingExpansion`、正式分母 `Unknown / MethodInventoryIncomplete`、正式门、四格 `NotRun`、`Stage3=GlobalLocked` 不变。

<a id="a07-ne05"></a>

**A07-NE05（待证，owner `M10-S2-A07`）：** 另获授权后从实际查询消费者核对分派、输入方向归一化与空间约束、临界角及非有限输入、候选映射与 ABI；不转领或关闭 A06 待证。

<a id="next-scope"></a>

唯一后继 A07-P13：仅核 A07a/A07b 已定位的共享包含、计量声明／定义、分配宏使用及条件诊断边；不运行预处理器、生成器，不扩充正式分母。