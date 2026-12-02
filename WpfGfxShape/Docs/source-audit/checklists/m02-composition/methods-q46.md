# M02-S2-Q46：UCE 图层类型

[组](checklist-002.md#q46-expansion-next) · [队列](../../plans/m02-composition/queue-002.md#L30) · [物理登记](../../inventory/m02-composition/files-002.md#L46) · [证据账](../../reviews/m02-composition/q46-uce-types.md)。owner M02/F/Q46。

F083 `core/uce/UceTypes.h:1–113` 含一个显式内联构造；前置声明、字段、隐式成员与 DBG_ANALYSIS 布局不增键。外部 Q14 图层消费者不重计。

- [x] <a id="q46-b01"></a>B01 · F083:M001 `CLayer::CLayer(FLOAT rAlphaIn = 1.0f, CShape* pGeometricMaskShapeIn = NULL, CMilSlaveResource* pAlphaMaskBrushIn = NULL, CMilEffectDuce* pEffectIn = NULL, const CRectF<CoordinateSpace::LocalRendering>* pBoundsIn = NULL)` · 30–63，独占；省略 SAL。[证据](../../reviews/m02-composition/q46-uce-types.md#q46-b01)
- [x] <a id="q46-s01"></a>S01 · 字段、条件布局、聚合和图层消费支持。[证据](../../reviews/m02-composition/q46-uce-types.md#q46-s01)
- [x] <a id="q46-reconciliation"></a>[局部静态对账](../../reviews/m02-composition/q46-uce-types.md#q46-reconciliation)，不代替正式验收。
- [ ] 正式布局及映射验收；四格 NotRun，Stage3GlobalLocked。
