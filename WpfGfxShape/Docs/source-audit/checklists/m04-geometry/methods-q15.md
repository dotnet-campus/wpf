# M04/Q15 紧凑组账：图形任务

[任务](checklist-001.md#L62) · [队列](../../plans/m04-geometry/queue-001.md#L25) · [清册](../../inventory/m04-geometry/files-001.md#L38) · [权威汇总](class-progress.md)

## B01 · `CFigureTask`：状态与派发

- [x] F028:L120 `CFigureTask()` — 中止状态初始为假。
- [x] F028:L125 `virtual ~CFigureTask()` — 空体，无图形所有权。
- [x] F028:L154 `bool WasAborted() const` — 读任务状态，不解释 HRESULT。
- [x] F028:L161 `const CFigureTask &operator=(const CFigureTask &other)` — 私有诊断体，不复制状态。
- [x] F027:L512 `HRESULT TraverseForward(const IFigureData &figure)` — 重置中止状态，无首段则正常退出；派发直线端点或 cubic 三点，回调失败或中止时停止；不用 `GetCurrentSegment` 的布尔值作为停止条件。
- [x] F027:L559 `HRESULT TraverseBackward(const IFigureData &figure)` — 条件 `LINE_SHAPES_ENABLED`，从末段开始；直线目标改为原起点，cubic 交换两控制点并以原起点作末点；同样按任务中止及回调结果停止。

F028:131–139 两纯虚声明无独立体；F028:142–152 配 F027，不重计。**Q15-NE01**：候选 `NativeGeneratedPath.cs`:209–238 有 ABI 枚举，但不证明上述任务的反向控制点、stop 处理或中止/完成合同；Q13/Q14 的借用与枚举定义不重复计。

## B02 · 曲线准备与边界任务

### `CMILBezierFlattener`

- [x] F028:L42 `CMILBezierFlattener(CFlatteningSink *pSink, GpReal rTolerance)` — 将借用 sink 与容差传基类，不填控制点。
- [x] F028:L52 `CMILBezierFlattener(const GpPointR &ptFirst, const MilPoint2F *pt, CFlatteningSink *pSink, GpReal rTolerance, const CMILMatrix *pMatrix)` — 初始化基类后按完整 [0,1] 填点。
- [x] F027:L339 `CMILBezierFlattener(const GpPointR &ptFirst, const GpPointR &ptControl1, const GpPointR &ptControl2, const GpPointR &ptEnd, CFlatteningSink *pSink, const CMILMatrix &matrix)` — 默认容差；首点已变换，只对其余三点应用矩阵。
- [x] F027:L380 `void SetPoints(double rStart, double rEnd, const GpPointR &ptFirst, const MilPoint2F *pt, const CMILMatrix *pMatrix)` — 首点直接写、余三点可变换；近零子区间取起参数点填满四槽，否则先截头，再将截尾参数映射到残余区间。不把此顺序等同 Q06 的先截尾。

### `CBoundsTask`

- [x] F028:L186 `CBoundsTask(CBounds &bounds, const MilPoint2F &pt, const CMILMatrix *pMatrix)` — 借用累加器与可选矩阵，并用首点初始化当前点及范围。
- [x] F028:L198 `virtual ~CBoundsTask()` — 空体，不释放借用对象。
- [x] F028:L205 `HRESULT DoLine(const MilPoint2F &ptEnd)` — 委托无 HRESULT 入口，正常返回成功。
- [x] F027:L43 `void DoLineNoHRESULT(const MilPoint2F &ptEnd)` — 可选变换后更新当前点，并纳入边界。
- [x] F027:L68 `HRESULT DoBezier(const MilPoint2F *pt)` — 可选变换三点，用此前当前点和三点更新曲线 bounds，再以曲线末点推进状态。

**Q15-NE02**：候选 `SoftwareBezierFlattener.cs`:13–50/75 由四点输出采样，设备变换用于误差判断；不是原变换后截取子曲线或曲线极值累加。正常旋转、剪切及非完整子区间的边界须沿实际消费者核对。

## B03 · 命中任务与诊断结果

### `CHitTest`

- [x] F027:L108 `CHitTest(const GpPointR &ptHit, const CMILMatrix *pMatrix, double rThreshold)` — winding 归零，平方阈值有下限；复制矩阵或置单位阵，再把命中点移至原点。
- [x] F028:L259 `virtual ~CHitTest()` — 空体，矩阵按值持有。
- [x] F028:L308 `bool StartAt(const MilPoint2F &ptFirst)` — 变换首点并按距离设中止，不清 winding。
- [x] F028:L319 `HRESULT StartAtR(const GpPointR &ptFirst)` — 双精度入口额外清 winding；通过状态而非 HRESULT 表示近边界命中。
- [x] F028:L262 `HRESULT DoLine(const MilPoint2F &ptEnd)` — 变换末点交 AcceptPoint。
- [x] F028:L333 `HRESULT DoLineR(const GpPointR &ptEnd)` — 同样变换双精度末点交 AcceptPoint。
- [x] F028:L272 `HRESULT DoBezier(const MilPoint2F *pt)` — 当前点和剩余三点构造无切向展平器，以本对象为 sink。
- [x] F028:L344 `HRESULT DoBezierR(const GpPointR &ptControl1, const GpPointR &ptControl2, const GpPointR &ptEnd)` — 源码将 `ptControl1` 连续传两次，`ptControl2` 未传；静态记录，不推定实际调用可达性或缺陷。
- [x] F028:L290 `HRESULT AcceptPoint(const GpPointR &ptEnd, GpReal t, bool &fHit)` — 转无 HRESULT 逻辑后返回成功，命中经输出位传递。
- [x] F027:L177 `void AcceptPointNoHRESULT(const GpPointR &ptEnd, GpReal, bool &fHit)` — 先查近边界，未中再累加 winding，最后推进当前点；参数 t 不参与判断。
- [x] F027:L211 `void CheckIfNearTheOrigin(const GpPointR &ptEnd)` — 先查末点平方距离，再对线段内投影作无除法的阈值比较，写中止位。
- [x] F027:L269 `void UpdateWith(const GpPointR &ptEnd)` — 依 Y 半开跨轴条件与乘积符号判正射线；方向决定 winding 增减。
- [x] F027:L153 `bool EndAt(const MilPoint2F &ptFirst)` — 正常未中止时将首点变换后作最后一段并返回命中状态。
- [x] F028:L367 `int GetWindingNumber() const` — 未提前退出才具有完整计数合同。
- [x] F028:L373 `const CMILMatrix &GetTransform() const` — 借用已平移的内部矩阵。
- [x] F028:L378 `void SetTransform(const CMILMatrix &matrix)` — 复制新矩阵，再用原命中点作平移，不改 winding。

### `CFigureDumper`（DBG）

- [x] F028:L424 `CFigureDumper()` — 空体，沿用基类初始状态。
- [x] F027:L462 `HRESULT DoLine(const MilPoint2F &pt)` — 打印直线末点并返回 `S_OK`。
- [x] F027:L484 `HRESULT DoBezier(const MilPoint2F *pt)` — 打印三个后续点并返回 `S_OK`。

**Q15-NE03**：`SoftwareBooleanContours.cs`:135–146 的 winding 只作方向和奇偶的候选对照，不证明 CHitTest 的阈值、坐标变换、边界早停、隐式闭合或双精度入口控制点选择。实际消费者、DBG/LINE_SHAPES 配置及产物仍待证。

<a id="q15-closeout"></a>

组末 **34 条 / 5 类**：CFigureTask 6、CMILBezierFlattener 4、CBoundsTask 5、CHitTest 16、CFigureDumper 3。F027:25 的 PCH 与 :27 pragma 只作支持；条件定义只计一体，配对声明不计。正式门不勾，四格 NotRun，Stage3GlobalLocked。
