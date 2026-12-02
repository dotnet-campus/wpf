# M04/Q34：条带裁剪

[任务](checklist-002.md#L58) · [队列](../../plans/m04-geometry/queue-001.md#L44)

F053 `StripClipper.cpp`、F054 `StripClipper.h`；单 `CStripClipper`，九个 cpp 体及六个头内体。Q03 轴向覆写与 Q07 展平器不重计。

## B01 · 状态与输入

- [x] F054:L116 `CStripClipper(double a, double b, double c, double d, IPopulationSink *pSink, double rTolerance)` — 保存法向、借用 sink、容差和空图形起态；必要时交换边界顺序。
- [x] F054:L139 `CStripClipper(double c, double d, IPopulationSink *pSink, double rTolerance)` — 同样处理边界和状态，法向留派生初始化（Q03）。
- [x] F054:L160 `virtual ~CStripClipper()` — 空体，不释放 sink。
- [x] F053:L40 `HRESULT StartFigure(const GpPointR &pt)` — 清已发首点状态，仅带内才立即输出首点；随后保存原来首/末点及区域。
- [x] F053:L71 `HRESULT AddLine(const GpPointR &ptNew)` — 先按旧点和新区分类输出交点/末点，成功才推进当前输入位置。
- [x] F053:L102 `HRESULT AddCurve(const GpPointR *rgPoints)` — 四点同区时带内直接发 cubic、带外跳过并推进末点；跨区则局部展平并由 AddLine 消费采样。
- [x] F053:L189 `HRESULT AcceptPoint(const GpPointR &pt, GpReal t, bool &fAbort)` — 忽略 t，置不主动中止再交 AddLine。
- [x] F054:L180 `void SetCurrentVertexSmooth(bool val)` — 只在上个输入点处于带内时转发。
- [x] F054:L188 `void SetStrokeState(bool val)`、L197 `void SetFillMode(MilFillMode::Enum eFillMode)` — 各自直接转发，互不替代。

## B02 · 交点与输出

- [x] F053:L217 `PointRegion GetPointRegion(const GpPointR &pt) const` — 投影 `a*x+b*y`，按 c、d 判断负侧/闭带内/正侧。
- [x] F053:L259 `GpPointR GetIntersectionWithBound(const GpPointR &pt1, const GpPointR &pt2, PointRegion side)` — 按侧选边界，解仿射参数 t 并夹 [0,1]，用 t 对首点加权重构。一般式不等于 Q03 在裁剪轴直接赋边界。
- [x] F053:L332 `HRESULT AddIntersectionPointsOnSegment(const GpPointR &pt1, PointRegion ePtRegion1, const GpPointR &pt2, PointRegion ePtRegion2, bool fIncludePt2)` — 内内按需发末点；内外发退出交点；外内先发进入交点再按需发末点；双外异侧按首侧→末侧发两交点，同侧无输出。
- [x] F053:L300 `HRESULT AddPoint(const GpPointR &pt)` — 第一点先置标志再 StartFigure，后续 AddLine，不从输入首点必然推出输出开图。
- [x] F053:L152 `HRESULT EndFigure(bool fClosed)` — 曾输出首点才检查回首边的交点（不重复发首点），再把原 fClosed 传给 sink；始终带外的图形完全静默。

<a id="q34-closeout"></a>

**Q34-NE01**：候选 `SoftwareImageCoverage.cs`:47–110 针对变换后图像四角，用轴向半平面处理点多边形，不证明一般条带法向、保留带内 cubic、跨区展平或 sink 的开闭/属性次序。Q29 的双条带生产边仅引用。组末 15 条／1 类，实际输出兼容性与配置仍待证。正式门不勾，四格 NotRun，Stage3GlobalLocked。
