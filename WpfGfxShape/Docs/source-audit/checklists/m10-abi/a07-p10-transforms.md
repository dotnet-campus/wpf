# A07-P10 四个空间变换：有限静态审查

Owner `M10-S2-A07` · [领取](a07-p09-setters.md#next-scope) · [签名账](checklist-001.md#a07-task) · [权威账](index.md#a07-local) · [动态](../../reviews/m01-av/index.md#m10-a07-p10-next)。

<a id="evidence"></a>

| 原键 | 有限静态证据 |
|---|---|
| A07b:97 `CMILLightAmbient::Transform` | :97–108 仅标记三参数未使用；不解引用矩阵，不按空间分支，不写灯或调试标志。 |
| A07a:156 `CMILLightDirectional::Transform` | :155–193：LightingSpace 以视图方向作法向变换并归一化到工作方向；ViewSpace 反向选源与目标（工作方向→视图方向）并在 `DBG_ANALYSIS` 下置标志；Copy 直接视图→工作，不用矩阵。缩放只参与非零断言，未知枚举走 `RIP`。 |
| A07a:285 `CMILLightPoint::Transform` | :284–342：LightingSpace 视图→工作，ViewSpace 工作→视图；均以坐标变换处理位置、乘比例处理距离，衰减零次项不变，一次和二次项分别乘 `1/scale` 和其平方。Copy 复制视图字段到工作字段，不走矩阵或倒数；未知枚举走 `RIP`。调试标志仅在 ViewSpace 条件内设置；断言写法 `!(scale <= 0)` 不等价于拦截 NaN。 |
| A07a:479 `CMILLightSpot::Transform` | :478–505：先限定调用方向灯变换，再调用点灯变换。`DBG_ANALYSIS` 下仅 ViewSpace 在两调用之间清标志，以使点灯入口看到未变换状态；不改圆锥角字段。不把调用边再计为审查键。 |

断言及 `RIP` 只记录源位置，不假定生产配置或恢复行为。四键 `SourceLocated / NeedsEvidence(mapping) / Reviewed / NeedsEvidence(finding)`。+0 定位／+4 有限静态 Reviewed；A07 **21／13**，M10 **224／216**。原待证、`PendingExpansion`、正式分母 `Unknown / MethodInventoryIncomplete`、正式门、四格 `NotRun`、`Stage3=GlobalLocked` 不变。

<a id="a07-ne03"></a>

**A07-NE03（待证，owner `M10-S2-A07`）：** 另获授权后核对实际空间状态与更新顺序、矩阵输入及比例边界、诊断宏有效配置、候选绑定与 ABI；不据局部实现认定等价或直接判故障。

<a id="next-scope"></a>

唯一后继 A07-P11：只审四个 `SendShaderData`（A07a:56/123/235/428），核对常量顺序、寄存器推进与错误路径；不转领 shader 片段或流水线帮助函数。