# M04/Q01 紧凑组账：AnimationPath

[组任务](checklist-001.md#L6) · [原队列](../../plans/m04-geometry/queue-001.md#L11) · [物理清册](../../inventory/m04-geometry/files-001.md#L12) · [权威计数](class-progress.md) · [唯一领取入口](../../reviews/m01-av/index.md#stage2-evidence-blocker)

## 物理覆盖预核

F001 `AnimationPath.cpp` 1–1112：按限定定义行定位 20 个显式体，F002 `AnimationPath.h` 1–299：配对声明不重复计，另有 10 个头内显式体、2 处各 6 个分配运算符的宏展开。限定类型为 `CAnimationPath`、`CAnimationSegment`、`CAnimationSegment::CSquaredSpeedDerivative`；未定位到独立自由函数。F001:60 PCH、62–64 meter 登记、73/82 积分采样和断点常量；F002:25–26 meter 外部声明、90/241 分配宏，分别是包含/计量/常量/可执行展开，不混计。宏模板见 `shared/util/UtilLib/MemUtils.h`:219–227，DBG/RETAILDEBUGLIB/PERFMETER 上下文自 247 起；实际包含、配置和展开产物仍待证。未在两物理文件文本定位本地条件编译体；`Assert` 和计量宏不是独立原定义。按物理起点顺序首次登记下列键；宏实例按调用点及模板体序排序，不另计共享模板。候选局部函数和候选 `Segment` 均不计入原定义数。预核不等于完整方法清单或正式展开。

<a id="q01-path-state"></a>

## B01 · `CAnimationPath` 路径状态

- [x] F002:M020 `CAnimationPath::CAnimationPath()` — 243–250；空两指针、计数与游标归零，总长由 `SetUp` 写入。候选 `TryGetPoint` 46、53 每调用初始化默认输出和新列表，不提供独立可重复 `SetUp` 对象合同。
- [x] F002:M021 `virtual CAnimationPath::~CAnimationPath()` — 252–256；释放两数组（先段再点），覆盖已分配一侧后失败的栈退出。候选列表和点值随托管引用可达性管理，没有对应的立即释放方法；实际堆/ABI 待证。
- [x] F001:M016 `HRESULT CAnimationPath::SetUp(const IShapeData &shape)` — 868–914，声明 F002:258；先归零总长，再估数、检查加法、两次分配，复制各 figure 起点并前向派发。估数/溢出/分配/遍历可提前返回；无有效段返回 `E_INVALIDARG`，仅成功后复位查询游标。候选 46–77 解码后动态收集值段、无段返回 false，导出 253–261 转译错误。原栈调用每次新对象；不推定复用安全。头注释的借用说明不能盖过这里实际分配和复制。
- [x] F001:M017 `virtual HRESULT CAnimationPath::DoLine(const MilPoint2F &ptEnd)` — 928–944，声明 F002:269；写暂存终点，初始化成功才提交点/段游标；拒绝仍返回 `S_OK`。段初始化 F001:510–543 对长度 `< FUZZ`（`utils.h`:29 为 `1.e-6`）不增加累计长度；候选 59–67 对非零长度仍入表且总是推进 current。
- [x] F001:M018 `virtual HRESULT CAnimationPath::DoBezier(const MilPoint2F *ppt)` — 958–974，声明 F002:273；复制三个点，曲线初始化成功才提交段及三个点，拒绝仍返回 `S_OK`。F001:426–498 先尝试备选切向，失败早退；候选 59–67 以积分长度非零入表且仍推进 current。两者退化判据不同；具体曲线边界留段长度片。

实际对照：F002:237–298；F001:426–543、868–974；原 `FigureTask.cpp`:513–543 只作回调前置，`geometry_api.cpp`:278–329 的栈对象 `SetUp` 失败不写点/切向，成功才扩宽 float 输出。候选 `Core/SoftwareAnimationPath.cs`:43–77、`Abi/GeometryExports.cs`:247–262（同名声明级导出）；候选根搜索 `SoftwareAnimationPath` 命中类与该 ABI 调用；原 WpfGfx 搜索 `CAnimationPath` 另见 `core/resources/geometry.cpp`:133，仅定位、不重审 M03。共同前提：无可见显式互斥；原游标与缓存为可变对象状态，已见 ABI 调用每次建栈对象，候选每调用建局部段表；不据此认证并发、装载绑定或 ABI。

**Q01-NE01（归 Q01）**：在可表达坐标上，以非零小于 `FUZZ` 的首直线接改变方向的有效线，以及仅含短线的 figure 为判据：原前者后段沿用已提交起点，候选从短线终点继续；后者原路径无段返回 `E_INVALIDARG`，候选可保留段。影响为 HRESULT、路径位置/切向差异；先确认两侧解码与变换保留该输入，再在获准阶段比对输出与失败时输出是否被写。曲线备选切向、分配失败和原计数估算边界也待验收；未宣称运行通过或关闭正式门。

<a id="q01-path-length"></a>

## B02 · `CAnimationPath` 长度与选段

- [x] F002:M022 `REAL CAnimationPath::GetLength(UINT i) const` — 262–266；`i < m_cSegments` 取段基长（F002:126–129），等于段数取总长哨兵，越界不是受支持输入（只有断言）。候选 64–82 保存每段 double 长度，求总和后逐段减，不暴露前缀索引。
- [x] F001:M019 `void CAnimationPath::BinarySearch(REAL rLength, int bottom, int top)` — 988–1022，声明 F002:285；调用方提供合法长度区间，中点长度严格小于目标才推进下界，精确相等收上界，写回 `m_uCurrentSegment`；NaN 不按有效数值排序。候选 77–101 每次从首段线扫，精确边界在已到达的前段命中，最后一段兜底；84–91 的二分是反求段内 t，不是此选段方法的对应体。

实际对照：F002:121–129、262–266，F001:988–1022、1048–1110，候选 `SoftwareAnimationPath.cs`:53–101；ABI 与搜索范围沿用 [B01](#q01-path-state)。原查询先试当前/邻近段；严格大于/小于才换段，重复调用精确折点可因初始游标不同选到不同相邻段。已读原导出每次新建路径，不把对象级历史效应当 ABI 复现。**Q01-NE02**：以不共线的相邻线段、精确及两侧累计长度为判据，分开比较新路径与复用对象；float 前缀和、候选 double 累加及实际调用寿命均待验收，观察选段差异是否改变折点切向。

<a id="q01-path-point"></a>

## B03 · `CAnimationPath` 位置与切向

- [x] F001:M020 `void CAnimationPath::GetPointAtLengthFraction(REAL rFraction, MilPoint2F &pt, MilPoint2F *pvecTangent)` — 1037–1111，声明 F002:277；要求 `SetUp` 成功，`<=0`/`>=1` 各钳到首尾总长，内部值乘总长后按 [B02](#q01-path-length) 定段，再把绝对长度及可空切向指针传给段。段 F001:827–851 减基长、截上界后分派。候选 `SoftwareAnimationPath.cs`:77–101 对转为 float 的分数钳位，线扫并输出两个值；原类内部可省略切向与两个 ABI 都要求输出指针是不同层次的合同。

实际对照 F001:140–161、827–851、1037–1111；候选 7–12、34–39、77–101；双侧导出和搜索见 [B01](#q01-path-state)。路径未初始化不是受支持输入；本批仅取静态证据。**Q01-NE03**：若两个方向不同且均有效的直线通过解码，首次在成功 `SetUp` 后查询 NaN，原比较均不换段，直线分支仍可回首段已缓存方向；候选逐段条件均不命中直至末段兜底，直线速度不依赖 t，可回末段方向。点坐标可能为 NaN；须分别观察 HRESULT、点各分量及方向，实际非有限值传播与 ABI 待证，曲线切向回退另归段职责。

<a id="q01-path-alloc"></a>

## B04 · `CAnimationPath` 分配运算符

物理调用点 F002:241，模板 `MemUtils.h`:221–227；按模板体顺序。此处审查类展开合同，不证明目标产物中实际实例化。对照原 ABI 以栈实例调用（`geometry_api.cpp`:307–317）；`SetUp` 两数组不是 `CAnimationPath[]`，其中只有段数组属另一类的宏实例。候选 `SoftwareAnimationPath.cs`:3–5、43–77 为静态类、值段及调用内列表，无对应路径对象分配入口；候选导出仅见 `GeometryExports.cs`:247–262，分配异常转 HRESULT 是边界映射而非运算符等价。

- [x] F002:M014 `void * __cdecl CAnimationPath::operator new(size_t cb)` — 展开第 222 行，向 `WPFAlloc` 交付字节数、ProcessHeap 与类 meter；只转回分配器结果，没有本地失败翻译。
- [x] F002:M015 `void * __cdecl CAnimationPath::operator new[](size_t cb)` — 第 223 行，与普通 new 同选堆及 meter，按调用方传入字节数分配，不在这里处理数组元素。
- [x] F002:M016 `void __cdecl CAnimationPath::operator delete(void *pv)` — 第 224 行，转交 ProcessHeap 释放，无本地空值特判。
- [x] F002:M017 `void __cdecl CAnimationPath::operator delete[](void *pv)` — 第 225 行，数组释放同一堆，不在此体遍历元素或析构。
- [x] F002:M018 `void * __cdecl CAnimationPath::operator new(size_t cb, void *pv)` — 第 226 行，直接返回调用方地址，不分配、不校验容量或地址。
- [x] F002:M019 `void __cdecl CAnimationPath::operator delete(void *pv, void *)` — 第 227 行，释放第一地址到 ProcessHeap，第二地址不读取；不是无操作的 placement 配对体。

**Q01-NE04**：实际预处理/堆配置、是否有堆上或 placement 使用、构造失败时匹配释放与可见 ABI 待证。下一步定位实际调用及所属堆，特别区分栈调用与 placement 构造失败；未证明出现非法释放，不记 Confirmed。候选检索边界及外部链见 [B01](#q01-path-state)。

<a id="q01-segment-state"></a>

## B05 · `CAnimationSegment` 段状态与长度初始化

- [x] F002:M003 `CAnimationSegment::CAnimationSegment()` — 81–84；只初始化基长与反解游标/最近解，段类型、点地址与断点须由初始化建立。候选 `Segment` 以值字段同时携带控制点及曲线标志（5、59–65）。
- [x] F002:M004 `CAnimationSegment::~CAnimationSegment()` — 86–88；空体，不释放借用点；路径析构先释放段、后释放点。候选值段持有坐标且无独立点数组释放步骤。
- [x] F002:M011 `REAL CAnimationSegment::GetLength()` — 121–124；最后一个断点的当前缓存长度，无本地失败返回，要求有效断点数。候选 `Segment.Length(1)` 显式计算后由外围 tuple 保存，无同形断点缓存。
- [x] F002:M012 `REAL CAnimationSegment::GetBaseLength() const` — 126–129；返回段起点的累计长度，在路径的前缀读取处消费。候选以逐段减目标长度取代段上的基长字段。
- [x] F001:M009 `HRESULT CAnimationSegment::InitAsCurve(const CMilPoint2F *ppt, REAL &rLength)` — 426–498，声明 F002:99；先建立借用点和默认断点，计算一至三阶导系数，尝试三种起始切向；全失败直接返回失败、不累计。成功找断点再按两半区间累积后写回路径总长。候选 7–32、59–67 用值系数求导、等宽积分，按结果非零判断入表，无初始化切向筛选。
- [x] F001:M010 `HRESULT CAnimationSegment::InitAsLine(const CMilPoint2F *ppt, REAL &rLength)` — 510–543，声明 F002:93；缓存基长、两端长度、借用点与单位方向；`< FUZZ` 返回 `E_FAIL` 且不写累计长度，成功才写回。候选 7–20、59–67 用欧氏长度乘参数，非零即入表，切向归一放到输出时。

实际对照 F001:426–543、887–893、928–974，F002:79–129、197–220、252–256，候选 `SoftwareAnimationPath.cs`:5–32、53–82、93–98；导出与检索边界沿用 [B01](#q01-path-state)。**Q01-NE05**：曲线初始控制点相同或速度驻点附近时，需核 `Unitize` 阈值、积分断点与候选零长判断的组合，按“是否保留段、累计长度、端点切向”分别验收；直线阈值已见 NE01，未证明所有退化输入或堆寿命等价。

<a id="q01-segment-length"></a>

## B06 · `CAnimationSegment` 断点、积分与长度反解

- [x] F001:M003 `REAL CAnimationSegment::GetSpeed(REAL t) const` — 179–191 ↔ F002:157；缓存导数系数求速度模，范围仅断言且允许 NaN。候选 7–12、25–29 从值控制点现算速度及其 double 模。
- [x] F001:M005 `void CAnimationSegment::Get2Derivatives(REAL t, CMilPoint2F &vecD1, CMilPoint2F &vecD2) const` — 271–286 ↔ F002:149；输出二次速度向量与一次加速度，供两种求根函数消费。候选 7–12 只有显式速度，不见加速度求根输入。
- [x] F001:M006 `void CAnimationSegment::GetSpeedAndDerivative(REAL t, REAL &speed, REAL &derivative) const` — 301–329 ↔ F002:160；速度超过 `abs(点积)*FUZZ` 才除，否则导数置零。候选积分/二分不消费速度导数，无对应除零策略。
- [x] F001:M007 `REAL CAnimationSegment::GetLength(REAL from, REAL to) const` — 349–357 ↔ F002:168；单区间两个 Gauss 节点，`to-from` 决定符号；调用方拆区间。候选 15–32 从零到 end 固定 64 等宽区间、每区间两个对应节点；不是同一误差合同。
- [x] F001:M008 `REAL CAnimationSegment::GetExtent() const` — 374–406 ↔ F002:172；四控制点轴对齐跨度取大，用来缩放极值求根 epsilon，不是紧曲线包围盒。候选 15–32、84–91 不用几何跨度制定阈值。
- [x] F001:M011 `void CAnimationSegment::GetValueAndDerivative(double t, double &f, double &df) const` — 584–631 ↔ F002:188；以当前 span 中点选缓存参考端，求有符号积分残差及其导数。候选 84–91 仅拿从零重积分的长度与目标比较。
- [x] F001:M012 `REAL CAnimationSegment::GetParameterFromLength(REAL rLength) const` — 649–702 ↔ F002:179；首尾直接钳位；内部更新缓存 span、夹紧最近解并调用 Newton，调用点未分支检查求根返回值。候选用有限 t 门控、固定 40 次二分，无历史初值。
- [x] F001:M013 `void CAnimationSegment::AcceptBreak(double t)` — 714–737 ↔ F002:182；只收距端点及相邻断点均超 `0.01f` 的内部候选，总数小于 5 才插入，NaN 比较不通过。候选不收集速度极值断点。
- [x] F001:M014 `void CAnimationSegment::SetBreaks()` — 754–812 ↔ F002:185；按 `extent²*delta` 设阈值，用 0/.5/1 三个种子取成功根；内部断点为零或一个时补齐至五个，两或三个时保留。候选直接等宽采样，不靠极值找断点。

实际对照 F001:73–82、179–191、271–357、374–406、426–498、584–812，候选 `SoftwareAnimationPath.cs`:5–32、64–65、77–101；调用边界见 [B01](#q01-path-state)。**Q01-NE06**：对速度近零、多极值及长短段混合路径分别核总长误差、反解位置和沿同一段改变查询顺序的偏差；先核共享求根器在不收敛和非有限输入时写回的合同。算法和精度路径不同，不据静态差异断言可观察误差超限。

<a id="q01-segment-point"></a>

## B07 · 段位置与切向

- [x] F001:M002 `void CAnimationSegment::GetPointAndTangentOnLine(REAL rLength, MilPoint2F &pt, MilPoint2F *pvecTangent) const` — 140–161 ↔ F002:105；零长直接复制起点，否则按缓存单位方向加偏移；仅在非空时写方向。候选 7–12、34–39、83–98 先求相对参数、插值并每次归一。
- [x] F001:M004 `void CAnimationSegment::GetPointAndTangentOnCurve(REAL rLength, MilPoint2F &pt, MilPoint2F *pvecTangent) const` — 202–260 ↔ F002:113；端点直接复制点，内部按三次基函数求值；切向请求才归一，成功缓存、失败复用上次有效值。候选 34–39、84–98 无切向缓存，直接用速度除模。
- [x] F001:M015 `void CAnimationSegment::GetPointAtLength(REAL rLength, MilPoint2F &pt, MilPoint2F *pvecTangent)` — 827–851 ↔ F002:131；绝对长度减基长，截上界，按段类型派发，不在此处下钳或返回 HRESULT。候选 77–101 逐段减长度并在末段兜底，未对线段局部比率另设上界截断。

实际对照据上列原体、`utils.cpp`:1049–1067（仅 `Norm() >= FUZZ` 才归一）及候选 `SoftwareAnimationPath.cs`:7–12、34–39、77–101。**Q01-NE07**：首两控制点重合、后续控制点构成有效曲线时，原端点请求可回初始化备选切向，候选固定二分给近端参数而非明确返回端点，归一结果须分别判定；再检查速度恰为零时的方向分量及反向查询历史。未证明 ABI 输出通过。

<a id="q01-segment-helper"></a>

## B08 · 段分配与嵌套速度极值回调

F002:90 的 6 个独立实例与 [B04](#q01-path-alloc) 共用 `MemUtils.h`:221–227，不重计模板。段数组确见 F001:888 分配、F002:254 释放；候选段是值类型，由调用内列表保存，未见对应类分配入口（候选 5–40、53–74）。

- [x] F002:M005 `void * __cdecl CAnimationSegment::operator new(size_t cb)` — 模板 222；按 ProcessHeap、段 meter 与字节数转发，无本地失败翻译。
- [x] F002:M006 `void * __cdecl CAnimationSegment::operator new[](size_t cb)` — 模板 223；已见 `SetUp` 的数组路径由外层处理 OOM。
- [x] F002:M007 `void __cdecl CAnimationSegment::operator delete(void *pv)` — 模板 224；单对象转堆释放，不在此体析构。
- [x] F002:M008 `void __cdecl CAnimationSegment::operator delete[](void *pv)` — 模板 225；数组转同一堆释放，和已见路径析构衔接。
- [x] F002:M009 `void * __cdecl CAnimationSegment::operator new(size_t cb, void *pv)` — 模板 226；返回传入地址，不分配或校验。
- [x] F002:M010 `void __cdecl CAnimationSegment::operator delete(void *pv, void *)` — 模板 227；转交第一地址给 ProcessHeap，第二地址未用。普通数组边不证明 placement 使用；验收并入 NE04。
- [x] F002:M013 `const CMilPoint2F &CAnimationSegment::GetThirdDerivative() const` — 174–177；借用段内部常三阶导的引用；回调立即取点积，不能推出引用可跨段寿命使用。候选 7–32 不需要外露三阶导。
- [x] F002:M001 `CAnimationSegment::CSquaredSpeedDerivative::CSquaredSpeedDerivative(const CAnimationSegment &curve)` — 56–61；保存借用引用，F001:769–791 在 `SetBreaks` 同步创建、求根，不转移所有权；候选固定采样不创建极值回调。
- [x] F002:M002 `virtual CAnimationSegment::CSquaredSpeedDerivative::~CSquaredSpeedDerivative()` — 62–64；空体，不释放借用段；候选这里无独立回调对象。
- [x] F001:M001 `virtual void CAnimationSegment::CSquaredSpeedDerivative::GetValueAndDerivative(double t, double &f, double &df) const` — 108–123 ↔ F002:66；t 转 REAL，速度与加速度点积作残差，三阶导点积加加速度平方作导数；不除以速度，定义了速度为零时的计算式但不保证求根成功。候选 7–32、84–91 不定位速度极值，不把长度二分当对应回调。误差及失败写回见 NE06。

**Q01-NE08**：F002:141–146 `void CAnimationSegment::GetPointAndTangent(REAL t, CMilPoint2F &pt, CMilPoint2F *vecTangent) const` 仅声明；WpfGfx 目录精确调用/定义模式检索只见声明，不能证明所有配置无生成定义或外部调用。本声明不分配定义键、不勾方法；若发现定义，须归物理 owner 后回链。候选已核位置/速度入口，不因无同名判缺实现。

<a id="q01-closeout"></a>

## S01/S02 · 支持与组末对账

- **F001/S01**：60 包含 PCH；`precomp.hpp`:28–39 决定优化 pragma 和通用头链，`geometry.h`:51 引入 F002；`Geometry.vcxproj`:68 和 `sources.inc`:26 都列 F001，不把源清单当成实际编译证据。62–64 定义路径、段和点的 meter，F001:888/891–892 使用段分配及点 meter；73/82 提供节点与断点阈值，由积分/断点消费（B06）。这些位置没有额外独立方法体。
- **F002/S02**：25–26 是前述 meter 声明；39/53/237 是类型和继承入口，90/241 的分配体已逐项在 B04/B08 计入；引用与可变状态见 197–220、290–297。配对声明回挂 F001；141–146 单列 NE08，不虚算零风险或伪造方法。宏共享配置和 ABI 不由文本清单证实，见 NE04/NE09。
- **NE06 补证**：共享 `utils.cpp`:1075–1284 仅作为前置合同；两求根器先写 seed，最终布尔取决于残差，失败仍可能留下末次估计。`SetBreaks` 检查布尔后才采根，段内反解不检查并读取估计。递增版含 `#ifdef DBG` 端点调用与断言；非有限传播、精度容限和实际配置仍待验收。共享定义不在 Q01 计数。
- **NE09（Q01）**：需核实际预处理、PCH/配置选择、meter 分支和同名导出绑定／ABI；待取得相应授权与证据后，再把源登记与实际产物对齐。支持片已登记静态处置，未关闭正式支持门。

**组末核对**：原队列 Q01 ↔ F001/F002 ↔ checklist Q01 ↔ B01–B08/S01–S02 ↔ NE01–09。对照显式体及宏调用点，F001 M001–020、F002 M001–022 各连续且独立，共 42 项，类归属 14+25+3；无额外自由函数；无新 Confirmed / NotImplemented。Q14/Q07 仍为依赖引用，不转移其 owner。源码文本范围的静态交付结束，不等于正式组验收；NE、正式父子门保持开放。调度只见唯一入口。

类状态见权威汇总。x86 Managed / x64 Managed / x86 Native / x64 Native 四格 NotRun；Stage3GlobalLocked。
