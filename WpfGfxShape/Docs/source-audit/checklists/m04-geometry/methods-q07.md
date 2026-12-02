# M04/Q07 紧凑组账：展平 sink 与双精度递推

[组任务](checklist-001.md#L30) · [原队列](../../plans/m04-geometry/queue-001.md#L17) · [清册](../../inventory/m04-geometry/files-001.md#L23) · [权威汇总](class-progress.md)

F012 `bezierflattener.cpp` 七个体，对应 F013 `BezierFlattener.h`:111–114/127–134/144–149；F013 另有九个头内体。未见本地条件编译、自由函数或嵌套类型；外部 RIP/Assert/IFC 与基类 Q06、Q19 消费者不重计。

## `CFlatteningSink` · 回调、寿命与失败

- [x] F013:M001 `CFlatteningSink::CFlatteningSink()` :43 — 空本体，无本地资源获取。
- [x] F013:M002 `virtual CFlatteningSink::~CFlatteningSink()` :45 — 虚析构空体；不代派生实现释放资源。
- [x] F013:M003 `virtual HRESULT CFlatteningSink::Begin(const GpPointR &)` :47–54 — 基类防误调用 stub，RIP 后 `E_NOTIMPL`；不是 Flatten 中发出的通知。
- [x] F013:M004 `virtual HRESULT CFlatteningSink::AcceptPoint(const GpPointR &pt, GpReal t, bool &fAborted)` :56–71 — 同为 stub，不写停止标志；实际消费者可传回中止或失败（`scanner.cpp`:2341–2379 有舍入、坏值拒绝、片段参数和 AddVertex）。
- [x] F013:M005 `virtual HRESULT CFlatteningSink::AcceptPointAndTangent(const GpPointR &, const GpPointR &, bool fLast)` :73–83 — 同为 stub；切向路径有末点标志，无 bool& 停止协议。基类保留的 stub 不算迁移缺实现。

## `CBezierFlattener` · 容差、状态与端点切向

- [x] F013:M006 `CBezierFlattener::CBezierFlattener(CFlatteningSink *pSink, GpReal rTolerance)` :97–104 — 委托初始化，允许空 target，调用 Flatten 时另判。
- [x] F013:M007 `void CBezierFlattener::SetTarget(CFlatteningSink *pSink)` :106–109 — 替换借用指针，不拥有或释放旧 target，不改容差。
- [x] F013:M008 `void CBezierFlattener::SetPoint(UINT i, const GpPointR &pt)` :117–125 — 断言索引后写一个控制点，不作释放态 HRESULT 检查。
- [x] F013:M009 `CBezierFlattener::CBezierFlattener(const CBezierFlattener &)` :138–141 — 私有防拷贝，体仅 RIP；仍是显式定义，不当成派生可复制路径。
- [x] F012:M001 `void CBezierFlattener::Initialize(CFlatteningSink *pSink, GpReal rTolerance)` :40–55 — 负或 NaN 输入用零误差阈值，但 fuzz 仍由原值平方计算；按 HFD 乘六并留四分之一阈值，不把 NaN 的两条路径混同。
- [x] F012:M006 `HRESULT CBezierFlattener::GetFirstTangent(GpPointR &vecTangent) const` :328–356 — 依次试 P1/P2/P3−P0 的平方长度；最后仍不超 fuzz 时返回预期 `WGXERR_ZEROVECTOR`，输出仍已写；最后判断 `<=`，不等同有限性检查。
- [x] F012:M007 `GpPointR CBezierFlattener::GetLastTangent() const` :375–405 — 依次试 P3−P2/P1/P0，用 fuzz/8，末端无 HRESULT；断言允许 NaN 越过严格小于比较，正常预期首端先筛退化。

## `CBezierFlattener` · 递推到输出

- [x] F012:M002 `HRESULT CBezierFlattener::Flatten(bool fWithTangents)` :108–175 — 空 sink 报 `E_UNEXPECTED`，重置 HFD 并按端误差和最小步宽细分。中间点可成功中止且不发末点；sink 失败传播。最终直接用 P3（切向模式调用末端切向，否则参数 1）；最终 callback 的 abort 值不再参与控制流。
- [x] F012:M003 `HRESULT CBezierFlattener::Step(bool &fAbort)` :199–232 — 先推进基与参数，再发送点；带切向时中间向量是局部导数的两倍，不发 abort 通道；回调失败时不减余步，已推进状态也不回滚。
- [x] F012:M004 `void CBezierFlattener::HalveTheStep()` :254–263 — 更新 e2 后用新 e2 修正 e1，e3 缩四倍，余步翻倍、参数步长减半。
- [x] F012:M005 `bool CBezierFlattener::TryDoubleTheStep()` :286–309 — 仅偶数余步且两误差不超四分之一阈值时逆向更新基并放大步长，失败不改状态。

<a id="q07-closeout"></a>

## 候选、支持与待证

- **Q07-NE01 容差/输出**：候选 `SoftwareBezierFlattener.cs`:13–36 含共线直接返回及固定 0.25×6、可选设备变换误差；:37–75 有相近半分/倍步和精确末点。原 `utils.h`:39 的步长阈值也是 1e−3。需对齐不同容差、平移/缩放、NaN/负值、有界共线与退化曲线的采样和 HRESULT；相同阈值不证明相同输出。
- **Q07-NE02 sink/切向**：候选返回点序列，可停止枚举，但没有本函数的参数、切向和显式 HRESULT/abort 双通道。需沿 Q19/Q26 及候选实际消费者区分开始通知、成功中止、失败前部分输出与退化切向。不能以迭代提前停止替代原回调协议。
- **Q07-NE03 支持**：`geometry.h`:45 包含头，`Geometry.vcxproj`:74 / `sources.inc`:32 列 `BezierFlattener.cpp`；清册物理名 `bezierflattener.cpp`。大小写、PCH、宏实际展开、产物和 ABI 待证。

F012 7 + F013 9 = 16/16；`CFlatteningSink` 5、`CBezierFlattener` 11。Confirmed 0 / NotImplemented 0，正式门未勾，四格 NotRun，Stage3GlobalLocked。
