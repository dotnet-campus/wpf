# M02-S2-Q25：绘图上下文接口证据账

[签名与支持](../../checklists/m02-composition/methods-q25.md) · [唯一续接](../m01-av/index.md#stage2-evidence-blocker)。owner M02/C/Q25。仅静态交付。

逐批签名及支持：[B01](../../checklists/m02-composition/methods-q25.md#q25-b01) · [S01](../../checklists/m02-composition/methods-q25.md#q25-s01) · [S02](../../checklists/m02-composition/methods-q25.md#q25-s02)

<a id="q25-b01"></a>
## B01 · 默认边界查询

**F045:M001**（136–139）：`IDrawingContext::IsBounding()` 的默认虚内联恒返 FALSE，不读取状态、持有引用、加锁或报告 HRESULT。`drawingcontext.h:253–256` 的 CDrawingContext 覆盖按 BoundsRenderTarget 位判断，归 [Q14/F026:M008](../../checklists/m02-composition/methods-q14-lifecycle.md)，不重计。`renderdata.cpp:852–882` 通过接口虚分派：true 开边界帧并填缓存，false 把缓存传给 PushOpacityMask；所见调用不证明发生默认实现落地。

候选 `WpfGfxShape/Code/WpfGfxShape` 未命中 `IsBounding`、`PushOpacityMask(`、`boundingBoxCacheLocalSpace`；`GeneratedRenderDataVisual3DResources.cs:185` 解码 mask 记录，`GeneratedImageContentBounds.cs:108–120` 的边界遍历把 mask 当栈操作。它们是相关消费者而非默认虚钩子的等价映射。待证：默认实现、普通/边界上下文、mask 缓存产生与消费分别观察分派和栈状态，并确认候选是否通过其他入口实现两遍合同。

<a id="q25-s01"></a>
## S01 · 绘图纯虚声明

F045:12–30 前置类型及 novtable 接口；36–98 声明顺序为 DrawLine、DrawRectangle、DrawRoundedRectangle、DrawEllipse、DrawGeometry、DrawImage、DrawVideo、DrawGlyphRun、DrawDrawing。可选 pen/brush/动画与 image/video 所需的对象及目标矩形区分；声明不负责校验、持有或 HRESULT 转换。`renderdata.cpp:573–845` 是虚分派消费（基本/动画记录），实现分别归 [Q14](../../checklists/m02-composition/methods-q14-drawing.md) F025:M015–M019、M025、M030、M032–M033，不将近邻重载 M029 算作 DrawDrawing 对应。候选 `GeneratedRenderDataVisual3DResources.cs:97,185` 为记录类目/解码，非此 vtable。验收待证：声明顺序、双架构 ABI、可选动画/资源借用与下游 HRESULT；支持片不加定义键。

<a id="q25-s02"></a>
## S02 · 栈与状态纯虚声明

F045:103–130 依次为 PushClip、Pop、PushOpacity、PushOpacityMask、PushTransform、两条 PushGuidelineCollection；最后一组区分直接集合加 `bool&` 输出和资源指针重载。141–147 的 ApplyRenderState 返回 void，注释说明延迟实现 clip，不是本头的执行体。`renderdata.cpp:852–889` 的 mask 分支例证缓存及栈深消费；覆盖归 Q14 F025:M034/M036/M041/M042/M047/M048、[M063](../../checklists/m02-composition/methods-q14-render.md) 和 [M012](../../checklists/m02-composition/methods-q14-lifecycle.md)。候选 `GeneratedImageContentBounds.cs:108–120` 的 transform/clip/mask 栈是边界遍历，不证明 surface clip 延迟应用或 guideline 回报。待证嵌套 push/pop、失败后的深度、clip 实现时点、guideline 输出与双架构分派；本片不新增定义。

<a id="q25-reconciliation"></a>
## 局部静态对账

[物理登记](../../inventory/m02-composition/files-001.md#L57) ↔ [原队列](../../plans/m02-composition/queue-001.md#L36) ↔ [组门](../../checklists/m02-composition/checklist-001.md#q25-expansion-next) ↔ [签名及支持](../../checklists/m02-composition/methods-q25.md) ↔ 本账：唯一可执行定义 F045:M001 已勾；九个绘图声明归 S01，七个栈声明和 ApplyRenderState 归 S02，均不增键。Q14 覆盖是另一物理定义，跨组无重计；F045 范围内无遗漏、重复或未分派。M02/C/Q25 保留候选映射、两遍分派、资源栈和 ABI 取证，正式门不动，四格 NotRun，Stage3GlobalLocked。
