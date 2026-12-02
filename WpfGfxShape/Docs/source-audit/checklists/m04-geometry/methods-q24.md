# M04/Q24：Population sink 适配器

[任务](checklist-002.md#L18) · [队列](../../plans/m04-geometry/queue-001.md#L34) · [清册](../../inventory/m04-geometry/files-001.md#L50)

<a id="q24-closeout"></a>

F039 `PopulationSinkAdapter.h`:49–216 为本地类体，无条件化的独立定义。Q23 只提供接口，Q14 只引用生产者，不重计。

- [x] F039:L52 `CPopulationSinkAdapter(IShapeBuilder *pResult)` — 借用 shape，当前 figure 空，段类型 None，smooth 假，默认描边开、无待更新。
- [x] F039:L61 `virtual ~CPopulationSinkAdapter()` — 断言 figure 已结束，不拥有/析构 builder。
- [x] F039:L66 `HRESULT StartFigure(const GpPointR &pt)` — 申请 figure 后窄化首点并调用 StartAt；成功才将段类型置 None，不一并重置所有描边字段。
- [x] F039:L82 `HRESULT AddLine(const GpPointR &pt)` — 先提交旧段，再把新端点按值缓存，类型为 Line、smooth 重置。
- [x] F039:L100 `HRESULT AddCurve(const GpPointR *pts)` — 先提交旧段，随后复制三个值到本地，类型为 Bezier、smooth 重置。
- [x] F039:L121 `void SetCurrentVertexSmooth(bool val)` — 更新已缓存段的接合标志，尚不提交。
- [x] F039:L129 `void SetStrokeState(bool val)` — 状态变化时标记待更新；不提前修改 figure。
- [x] F039:L138 `HRESULT EndFigure(bool fClosed)` — 先冲刷最后段，必要时调用 Close，均成功后才清当前 figure；失败经 IFC 提前返回，不能视为无条件结束。
- [x] F039:L157 `void SetFillMode(MilFillMode::Enum eFillMode)` — 直接转发给 shape，不等下一段。
- [x] F039:L166 `HRESULT AddLastSegment()` — 按段种类将缓存值窄化并传 smooth，None 不写段；成功后才把待更新描边状态施于 figure，供后续段使用。旧段调用失败时不清待更新；AddLine/AddCurve 也不会覆盖旧缓存。

**Q24-NE01**：与 `FigureBase.cpp`:109–145 的先 SetStrokeState、再发段、后 SetCurrentVertexSmooth 组合后，一段延迟使本段 smooth 和下一段 stroke 生效时点分离。`NativeGeneratedPath.cs`:51–92 快照逐段保存属性，不证明原适配状态、创建/冲刷/Close 的失败传播或 builder 所有权等价。正常跨图形/连续状态切换及候选调用链仍需验收。

组末 **10 条／1 类**，正式门不勾，四格 NotRun，Stage3GlobalLocked。
