# A07-P08 五个显式构造：有限静态审查

Owner `M10-S2-A07` · [领取](a07-p07-source-tail.md#next-scope) · [签名账](checklist-001.md#a07-task) · [权威账](index.md#a07-local) · [动态](../../reviews/m01-av/index.md#m10-a07-p08-next)。A07b 为 `core/api/api_lights.h`。

<a id="evidence"></a>

| 既有键 | 原定义证据 |
|---|---|
| A07b:60 `CMILLight::CMILLight()` | :33–35、:59–70：受保护，无参数、无显式初始化列表。仅 `DBG_ANALYSIS` 下置 `m_fDbgHasBeenViewTransformed=false`；同条件才声明该成员。关闭时用户写出的构造体为空。 |
| A07b:83 `CMILLightAmbient::CMILLightAmbient()` | :79–85、:110：公开空体，隐式默认初始化直接基类 `CMILLight`；此构造未显式为 `m_colorDiffuse` 设值。 |
| A07b:124 `CMILLightDirectional::CMILLightDirectional()` | :120–126、:145–146：公开空体，默认初始化直接基类 `CMILLightAmbient`；未显式设置两个方向字段，不推断向量类型默认值。 |
| A07b:164 `CMILLightPoint::CMILLightPoint()` | :160–166、:192–207：公开空体，默认初始化直接基类 `CMILLightDirectional`；未显式设置位置、距离、衰减、衰减指数或圆锥余弦。 |
| A07b:221 `CMILLightSpot::CMILLightSpot()` | :217–223、:225–251：公开空体，默认初始化直接基类 `CMILLightPoint`；派生体未另设角度或方向，也不调用属性设置入口。 |

构造链沿直接基类逐级初始化；不把空体解释成整体清零或可立即消费全部字段。五键 `SourceLocated / NeedsEvidence(mapping) / Reviewed / NeedsEvidence(finding)`，+0 定位／+5 有限静态 Reviewed；A07 **21／5**，M10 **224／208**。正式分母仍 `Unknown / MethodInventoryIncomplete`，组 `PendingExpansion`、正式门、四格 `NotRun`、`Stage3=GlobalLocked` 不变。

<a id="a07-ne01"></a>

**A07-NE01（待证，owner `M10-S2-A07`）：** 另获授权后从实际构造生产者与首次消费边核对有效 `DBG_ANALYSIS`、成员初始化先后、候选身份及 x86/x64 布局/绑定；分配和销毁合同仅待证，未审宏、隐式析构或候选。A06 原待证不迁移。

<a id="next-scope"></a>

唯一后继 A07-P09：只审四个显式 `Set`（A07a:35/101/203/385）的属性写入和边界；外部帮助函数只作调用边。