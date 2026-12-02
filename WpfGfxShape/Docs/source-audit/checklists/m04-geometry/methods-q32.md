# M04/Q32：形状展平适配

[任务](checklist-002.md#L50) · [原队列](../../plans/m04-geometry/queue-001.md#L42)

<a id="q32-closeout"></a>

F051 `ShapeFlattener.h`:29–132 为本地类体，以下均属 `CShapeFlattener`；Q07 基类及展平器、Q23 sink、Q29 生产者不复计。

- [x] F051:L34 `CShapeFlattener(IPopulationSink *pSink, double rTolerance)` — 保存借用目的 sink 及绝对容差；不在构造写当前点。
- [x] F051:L44 `virtual ~CShapeFlattener()` — 空体，不释放借用 sink。
- [x] F051:L46 `HRESULT StartFigure(const GpPointR &pt)` — 先存当前点并透传起点和结果。
- [x] F051:L53 `HRESULT AddLine(const GpPointR &ptNew)` — 先存末点再转发直线；成功前不保留旧当前点。
- [x] F051:L61 `HRESULT AddCurve(const GpPointR *ptNew)` — 以当前点加余三点组装局部展平器，先保存真实曲线末点，再无切向展平；借回调产折线、不发 cubic。
- [x] F051:L82 `void SetCurrentVertexSmooth(bool val)` — 直接转发，不自行给每个采样点设 smooth。
- [x] F051:L87 `void SetStrokeState(bool val)` — 直接转发描边状态。
- [x] F051:L92 `HRESULT EndFigure(bool fClosed)` — 将闭合标志与返回值透传，不在本体补末边。
- [x] F051:L99 `void SetFillMode(MilFillMode::Enum eFillMode)` — 直接转发填充模式。
- [x] F051:L107 `HRESULT Begin(const GpPointR &)` — 起点已处理，忽略重复通知并成功。
- [x] F051:L115 `HRESULT AcceptPoint(const GpPointR &ptNew, GpReal t, bool &fAbort)` — 忽略参数 t，置 abort 假并按直线发采样点；依 sink 的返回状态停止，而非主动中止。

**Q32-NE01**：候选 `SoftwareBezierFlattener.cs`:13–75 用枚举输出点，不能据此证明原填充/描边/smooth 转发、实际绝对容差、借用或 HRESULT 序列等价。Q29 将 Q24 adapter 放在下游，故平滑标志作用于最后缓存的细分段，不证明其作用于所有中间段。组末 11 条／1 类；正式门未勾，四格 NotRun，Stage3GlobalLocked。
