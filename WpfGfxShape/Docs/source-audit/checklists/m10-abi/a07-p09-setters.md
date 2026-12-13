# A07-P09 四个属性设置：有限静态审查

Owner `M10-S2-A07` · [领取](a07-p08-constructors.md#next-scope) · [签名账](checklist-001.md#a07-task) · [权威账](index.md#a07-local) · [动态](../../reviews/m01-av/index.md#m10-a07-p09-next)。

<a id="evidence"></a>

| 原键 | 有限静态证据（`api_lights.cpp`） |
|---|---|
| A07a:35 `CMILLightAmbient::Set` | :34–44 将输入指针交给 scRGB→sRGB 转换，赋给 `m_colorDiffuse`；仅 `DBG_ANALYSIS` 清除已转视图空间标志。无本地空指针分支、失败返回或自有颜色转换逻辑。 |
| A07a:101 `CMILLightDirectional::Set` | :100–111 显式调用环境灯设置，再将输入方向取反并归一化到 `m_vec3InvDirection`。未写视图空间方向；本体无零向量或非有限输入回退，不推断归一化帮助函数合同。 |
| A07a:203 `CMILLightPoint::Set` | :202–223 直接调用环境灯设置而非方向灯设置；解引用并复制位置，以 `max(min(flRange, sqrtf(FLT_MAX)), 0.0f)` 限制距离，直接赋三个衰减系数，两个圆锥余弦置零。无视图空间写入，也没有对衰减系数或 `m_flFalloff` 的额外初始化。 |
| A07a:385 `CMILLightSpot::Set` | :384–416 先显式调用点灯设置，再取反并归一化方向。先将 `flPhi` 限至 `[0, π]`，再用更新后的 `flPhi` 限 `flTheta`，最后分别储存半角余弦；区间描述只针对通常可比较的有限输入，不外推 NaN。无视图空间写入。 |

四键 `SourceLocated / NeedsEvidence(mapping) / Reviewed / NeedsEvidence(finding)`。+0 定位／+4 有限静态 Reviewed；A07 **21／9**，M10 **224／212**。原待证、正式分母 `Unknown / MethodInventoryIncomplete`、`PendingExpansion`、正式门、四格 `NotRun`、`Stage3=GlobalLocked` 不变。

<a id="a07-ne02"></a>

**A07-NE02（待证，owner `M10-S2-A07`）：** 另获授权后沿生产属性输入、首次消费和更新边核实名义有效配置、颜色转换、归一化与比较帮助函数的异常输入合同、候选身份、绑定和 ABI。不从本包判等价或缺实现。

<a id="next-scope"></a>

唯一后继 A07-P10：仅审四个 `Transform`（A07b:97、A07a:156/285/479），限空间状态、缩放和调试分支；外部矩阵函数只作调用边。