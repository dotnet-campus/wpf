# M04/Q10 紧凑组账：紧凑几何

[组任务](checklist-001.md#L42) · [原队列](../../plans/m04-geometry/queue-001.md#L20) · [清册](../../inventory/m04-geometry/files-001.md#L28) · [权威汇总](class-progress.md)

<a id="q10-compact-figure"></a>

## B01 · 紧凑图形基类 `CCompactFigure`

F018:45–109 基类与 F017:36–101 共享 bounds 体；F018:104–108 为其配对声明，不另计。F018:25–33 定义 DBG 有效标志及置位/断言宏，这里仅核基类构造点，派生调用点及具体展开另核。外部构建配置不推断。

- [x] F018:L49 `CCompactFigure::CCompactFigure()` :49–52 — 执行 `SET_COMPACT_VALID(false)`；DBG 文本给调试有效位起始状态，不把位视作发布态几何状态。
- [x] F018:L54 `virtual CCompactFigure::~CCompactFigure()` :54–56 — 派生本层体空，不清除点缓存或释放外部缓冲区。
- [x] F018:L59 `virtual bool CCompactFigure::IsEmpty() const` :59–62 — 固定 false，表示正常紧凑 primitive 图形接口不报告空。
- [x] F018:L64 `virtual bool CCompactFigure::HasNoSegments() const` :64–67 — 固定 false，区别于一般路径按段数推导。
- [x] F018:L69 `virtual bool CCompactFigure::IsAtASmoothJoin() const` :69–72 — 基类不按当前段报告平滑接点。
- [x] F018:L74 `virtual bool CCompactFigure::HasGaps() const` :74–77 — 基类整体无 gap。
- [x] F018:L79 `virtual bool CCompactFigure::IsAtAGap() const` :79–82 — 单段查询也始终无 gap。
- [x] F018:L86 `virtual void CCompactFigure::SetStop() const` :86–88 — 不记录停止游标。
- [x] F018:L90 `virtual void CCompactFigure::ResetStop() const` :90–92 — 无状态可重置。
- [x] F018:L94 `virtual bool CCompactFigure::IsStopSet() const` :94–97 — 始终 false，与两空操作一致。
- [x] F017:L36 `inline static void CCompactFigure::ComputeBoundsOfPoints(const MilPoint2F *points, UINT cPoints, MilRectF &rect)` :36–101 — 声明为 static；对正常非空有限点集，从首点初始化四边并扫描收紧到分量极值。短时借用输入，不保存点指针，只写结果矩形。

**Q10-NE01**：`GeneratedPrimitiveGeometry.cs`:18–45/48–64 正常按命令种类、资源槽及值参数创建 line、ellipse 或 rectangle 资源；这是资源表示入口，不是原 IFigureData 的 stop、gap、段状态或点界工具。后续沿具体类的枚举、变换及 bounds 调用找候选实际消费，再对照相同输入的起点、段和矩形范围。

B01 新增 1 个静态完成类、11 条显式定义；Q10 尚非组末，不将 11 当全组分母。正式门不勾，四格 NotRun，Stage3GlobalLocked。

<a id="q10-compact-shape"></a>

## B02 · `CCompactShape` 单图形合同

- [x] F018:L124 `CCompactShape::CCompactShape()` :124–126 — 空体；基类本层不分配图形或 bounds 缓存。
- [x] F018:L128 `virtual CCompactShape::~CCompactShape()` :128–130 — 空体；不在本层释放具体图元状态。
- [x] F018:L133 `virtual bool CCompactShape::HasGaps() const` :133–136 — 固定 false，形状不报告段间空隙。
- [x] F018:L138 `virtual bool CCompactShape::HasHollows() const` :138–141 — 固定 false，不报告 hollow figure。
- [x] F018:L143 `virtual bool CCompactShape::IsEmpty() const` :143–146 — 固定 false，不以几何面积或宽高为判据。
- [x] F018:L148 `virtual UINT CCompactShape::GetFigureCount() const` :148–151 — 固定一个 figure；不返回拷贝或新资源。
- [x] F018:L153 `virtual MilFillMode::Enum CCompactShape::GetFillMode() const` :153–157 — 返回 Winding，注释限定简单单图形下的填充规则选择。
- [x] F018:L159 `void CCompactShape::SetCachedBounds(const MilRectF &rect) const` :159–165 — 忽略传入边界，无写入也不保存引用。

F018:120–166 共八体，无本地条件切换或配对外部定义。**Q10-NE02**：候选 `GeneratedPrimitiveGeometry.cs`:18–64 返回分种类图元资源；`FrozenGeometry.cs`:34–43 对 line/rectangle/ellipse 取值副本，不是借用单 figure 或写入形状缓存。正常静态兼容性须按具体图元对照 figure 数、段状态、填充与 bounds；不能用资源数代替 figure 数。B02 新增 8 条、1 类，该批末 Q10 累计 19 条。

<a id="q10-rectangle-figure"></a>

## B03 · `CRectangleFigure` 表示、枚举与边界

F018:177–380 类内 17 体，另有 F017:112–382 的 8 个配对体；以声明/定义唯一计数。该 figure 把段点放在自身 16 点缓冲区内（角矩形只用四点），半径、角标志及可变游标分列。`Set` 重建缓冲但不重置游标，遍历通过显式首/尾定位。

### 表示与查询

- [x] F018:L181 `CRectangleFigure()` :181–184 — 初始化游标 0，不在构造体生成点。
- [x] F018:L186 `virtual ~CRectangleFigure()` :186–188 — 空体，点缓存为对象内值。
- [x] F018:L319 `HRESULT Set(const MilPointAndSizeF &rect, REAL radius)` :319–344 — XYWH 转 LTRB 后走同一设置入口。
- [x] F017:L112 `HRESULT Set(const MilRectF &rect, REAL radius)` :112–143 ↔ F018:346–351 — 取半径绝对值，零半径用四角，非零用双轴同半径的圆角点初始化；标记 DBG 有效。
- [x] F018:L357 `REAL GetRadius() const` :357 — 返回保存的半径值。
- [x] F018:L361 `bool InternalIsAxisAlignedRectangle() const` :361–364 — 直接读角标志。
- [x] F018:L191 `virtual HRESULT GetCountsEstimate(UINT &cSegments, UINT &cPoints) const` :191–208 — 四边/四点或八段/十六点，点估数各加一个重复首点。
- [x] F018:L210 `virtual bool IsClosed() const` :210–213 — 始终闭合。
- [x] F018:L215 `virtual bool IsFillable() const` :215–218 — 始终可填充。
- [x] F018:L220 `virtual bool IsAParallelogram() const` :220–223 — 仅角矩形路径为真。
- [x] F018:L225 `virtual bool IsAxisAlignedRectangle() const` :225–228 — 同样由角标志判断。

### 枚举与借用

- [x] F018:L257 `virtual bool SetToFirstSegment() const` :257–261 — 游标置 0 并返回真。
- [x] F018:L288 `virtual bool SetToLastSegment() const` :288–302 — 角矩形置 3，圆角置 7。
- [x] F017:L250 `bool SetToNextSegment() const` :250–273 ↔ F018:270 — 非末段递增，否则保持并返回假。
- [x] F017:L370 `bool SetToPreviousSegment() const` :370–382 ↔ F018:304 — 非首段递减，否则保持并返回假。
- [x] F018:L274 `virtual const MilPoint2F &GetStartPoint() const` :274–279 — 借用点槽 0。
- [x] F018:L281 `virtual const MilPoint2F &GetEndPoint() const` :281–286 — 闭合所以同借点槽 0。
- [x] F017:L284 `const MilPoint2F &GetCurrentSegmentStart() const` :284–299 ↔ F018:272 — 角矩形直接按游标取点，圆角按每对四槽、奇段加三定位。
- [x] F017:L313 `bool GetCurrentSegment(BYTE &bType, const MilPoint2F *&pt) const` :313–355 ↔ F018:263–268 — 角矩形全直线；圆角偶段 cubic、奇段 line。输出指向内嵌点，末段的直线端点回绕槽 0；布尔返回始终 false，不以此替代 `SetToNextSegment` 的终止信号。
- [x] F018:L306 `virtual bool IsAtASmoothJoin() const` :306–316 — 角矩形为假，圆角在偶数游标为真。

### 变换与 bounds

- [x] F018:L230 `virtual VOID GetAsRectangle(MilRectF &rect) const` :230–237 — 角矩形前提下委托 GetBounds。
- [x] F018:L239 `virtual VOID GetAsWellOrderedRectangle(MilRectF &rect) const` :239–246 — 同一 bounds 入口，无第二次排序。
- [x] F017:L154 `void GetBounds(MilRectF &rect) const` :154–176 ↔ F018:353–355 — 角矩形取槽 0 与 2 两角；圆角按分量取槽 0/3/7/11 对应四边。
- [x] F017:L187 `VOID GetParallelogramVertices(MilPoint2F *pVertices, const CMILMatrix *pMatrix) const` :187–214 ↔ F018:248–251 — 角矩形四点按原序逐点变换或复制到调用方缓冲，不保存矩阵。
- [x] F017:L225 `void GetRectangleCorners(MilPoint2F *pCorners) const` :225–236 ↔ F018:253–255 — 将相对两角 0/2 复制到输出，而非借用。

**Q10-NE03**：候选 `GeneratedPrimitiveGeometry.cs`:48–64 创建矩形资源时可传不同 rx/ry，不等于本类单半径、四/八段遍历或 bounds 槽合同。后续追资源的实际轮廓和 bounds 消费，对照合法零半径、正半径及可选仿射变换的点序、曲直线、闭合和边界；不要以资源存在作等价证明。B03 新增 25 定义、1 类；该批末 Q10 累计 44。

<a id="q10-rectangle-shape"></a>

## B04 · `CRectangle` 形状包装、边界与寿命

- [x] F018:L400 `CRectangle()` :400–402 — 空体；内嵌 figure 随形状构造。
- [x] F018:L404 `virtual ~CRectangle()` :404–406 — 空体；成员随对象析构，无单独缓存释放。
- [x] F018:L411 `virtual const IFigureData &GetFigure(UINT index) const` :411–415 — 索引 0 借用内嵌 figure，未新分配或转移所有权。
- [x] F018:L417 `virtual bool IsAxisAlignedRectangle() const` :417–420 — 转发到本类内部角矩形查询。
- [x] F018:L422 `virtual HRESULT GetTightBounds(CMilRectF &rect) const` :422–426 — 复制 figure 边界到输出，无笔或矩阵。
- [x] F018:L458 `HRESULT Set(const MilPointAndSizeF &rect, REAL radius)` :458–464 — 将 XYWH 加半径转交内嵌 figure，按其状态更新。
- [x] F018:L466 `HRESULT Set(const MilRectF &rect, REAL radius)` :466–472 — LTRB 重载同样就地更新 figure，不保留输入引用。
- [x] F018:L476 `bool InternalIsAxisAlignedRectangle() const` :476–479 — 由 figure 的角标志判断。
- [x] F018:L481 `virtual bool GetCachedBoundsCore(MilRectF &rect) const` :481–487 — 读 figure 边界并返回真，不建立另一个缓存。
- [x] F017:L396 `HRESULT CRectangle::GetTightBounds(CMilRectF &rect, const CPlainPen *pPen, const CMILMatrix *pMatrix, double rTolerance, bool fRelative, bool fSkipHollows) const` :396–494 ↔ F018:428–440 — 简单笔且矩阵保持轴对齐时先扩半宽/高再变换 bounds；非轴对齐且有简单笔则从临时 widened shape 取界；无笔非轴对齐或复杂笔转通用边界逻辑。
- [x] F017:L505 `HRESULT CRectangle::WidenToShape(const CPlainPen &pen, double rTolerance, bool fRelative, CShape &widened, const CMILMatrix *pMatrix, const CMILSurfaceRect *prcClip) const` :505–607 ↔ F018:442–455 — 简单圆笔生成 Alternate 外缘与非退化内缘；外缘按接合或圆角条件选择圆角/斜角并调整半径，最后整体变换；其他笔走通用 widener 并转交可选 clip。输出由调用方持有。

F018:408 的 `DECLARE_METERHEAP_ALLOC` 在 `MemUtils.h`:221–227 有六个体，按调用点计入本类；F017:25 的 meter 标记只作支持，不另计体。

- [x] F018:L408/01 `void * __cdecl operator new(size_t cb)` — 单体调用计量 ProcessHeap 分配。
- [x] F018:L408/02 `void * __cdecl operator new[](size_t cb)` — 数组调用同堆分配。
- [x] F018:L408/03 `void __cdecl operator delete(void *pv)` — 普通单体归还原堆。
- [x] F018:L408/04 `void __cdecl operator delete[](void *pv)` — 数组归还原堆。
- [x] F018:L408/05 `void * __cdecl operator new(size_t cb, void *pv)` — placement 返回传入地址，无另一次分配。
- [x] F018:L408/06 `void __cdecl operator delete(void *pv, void *)` — 配对 placement 释放体调用该堆释放，不把它描述成常规 placement 的空操作。

**Q10-NE04**：`GeneratedStrokeGeometry.cs`:23–77 将圆角矩形交曲线轮廓/通用 widen；满足空虚线与 miter 条件的角矩形先构造外框及可能的内框再变换，用 Exclude 合成覆盖。与原快速路径有可比较的正常内外轮廓，但分支判据、接合样式、轴保持和非轴保持边界须分开核对；托管资源寿命不同于嵌入 figure 及 ProcessHeap。实际宏配置与产物待证。B04 新增 17 条（11 显式＋6 宏体）、1 类；Q10 在 B04 末累计 61。

<a id="q10-parallelogram-figure"></a>

## B05 · `CParallelogramFigure`

四点内嵌、游标独立。F018:503–677 有 17 个内联体，F017:618–1057 有 10 个配对体；不复计声明或 `DBG` 检查。

- [x] F018:L507 `CParallelogramFigure()` — 空体；矩形初始化或显式遍历入口设游标。
- [x] F018:L511 `virtual ~CParallelogramFigure()` — 空体，点随对象存续。
- [x] F018:L516 `HRESULT GetCountsEstimate(UINT &cSegments, UINT &cPoints) const` — 4 段、5 点估数，含重复首点。
- [x] F018:L526 `bool IsClosed() const` — 固定为真。
- [x] F018:L531 `bool IsFillable() const` — 固定为真。
- [x] F018:L536 `bool IsAParallelogram() const` — 固定为真。
- [x] F018:L541 `bool IsAxisAlignedRectangle() const` — 委托轴对齐判断。
- [x] F018:L546 `bool IsARegion() const` — 同一个轴对齐判据。
- [x] F018:L662 `bool InternalIsAxisAlignedRectangle() const` — 以点 0 的两邻边一横一竖为判据，接受两种轴顺序。
- [x] F018:L617 `void Set(const MilPointAndSizeF &rect)` — XYWH 转 LTRB 再设置。
- [x] F017:L618 `void Set(const MilRectF &rect)` — 按左上、右上、右下、左下写四点并置游标 0。
- [x] F017:L646 `void Set(const CParallelogramFigure &other, const CBaseMatrix *pMatrix)` — 复制或逐点变换，不复制/重置游标，不持有来源。
- [x] F018:L574 `bool SetToFirstSegment() const` — 游标置 0。
- [x] F018:L608 `bool SetToLastSegment() const` — 游标置 3。
- [x] F017:L726 `bool SetToNextSegment() const` — 未到 3 时递增，末段停止。
- [x] F017:L785 `bool SetToPreviousSegment() const` — 未到 0 时递减，首段停止。
- [x] F018:L589 `const MilPoint2F &GetCurrentSegmentStart() const` — 借用游标槽。
- [x] F018:L596 `const MilPoint2F &GetStartPoint() const` — 借用槽 0。
- [x] F018:L602 `const MilPoint2F &GetEndPoint() const` — 同借槽 0，闭合。
- [x] F017:L749 `bool GetCurrentSegment(BYTE &bType, const MilPoint2F *&pt) const` — 直线、借用下一槽，末段回绕；false 是无 stop，不是段末标志。
- [x] F018:L551 `VOID GetAsRectangle(MilRectF &rect) const` — 路由到四点 bounds。
- [x] F018:L558 `VOID GetAsWellOrderedRectangle(MilRectF &rect) const` — 同一路由，不另排序点序。
- [x] F017:L687 `VOID GetParallelogramVertices(MilPoint2F *pVertices, const CMILMatrix *pMatrix) const` — 按原序复制/变换到调用方，不改自身。
- [x] F017:L846 `void GetRectangleCorners(MilPoint2F *pCorners) const` — 轴对齐前提下复制对角槽 0、2，不重排。
- [x] F017:L805 `void Transform(const CBaseMatrix *pMatrix)` — 非空非单位矩阵原地变换四点，游标不变。
- [x] F017:L825 `void GetBounds(MilRectF &rect) const` — 对四点取分量极值。
- [x] F017:L878 `bool Contains(const CParallelogramFigure &other, float rTolerance) const` — 轴对齐用加减容差的四边检四点；否则同点存储快速接受（不再比较容差），一般路径按两条边法向作投影区间，容差以法向长度缩放，四点均在区间内才接受。

**Q10-NE05**：候选 `GeneratedStrokeGeometry.cs` 的矩形描边路径构造角点并施加变换，可对照四点次序和变换后的矩形界；不是原游标、借用或 `Contains` 的直接映射。普通仿射剪切/旋转下须区分四点 bounds 与真实包含，后者仍待证。B05 新增 27 条、1 类；该批末 Q10 累计 88。

<a id="q10-parallelogram"></a>

## B06 · `CParallelogram` 包装与分配

- [x] F018:L691 `CParallelogram()` — 空体，图形内嵌。
- [x] F018:L695 `virtual ~CParallelogram()` — 空体，内嵌图形随对象析构。
- [x] F018:L702 `const IFigureData &GetFigure(UINT index) const` — 索引 0 借用内嵌 figure。
- [x] F018:L708 `bool IsAxisAlignedRectangle() const` — 路由到本类内部轴对齐查询。
- [x] F018:L713 `bool IsARegion() const` — 使用同一轴对齐判断。
- [x] F018:L718 `VOID GetRectangleCorners(MilPoint2F *pCorners) const` — 转交 figure 复制两角。
- [x] F018:L725 `HRESULT GetTightBounds(CMilRectF &rect) const` — 读 figure bounds 并返回成功。
- [x] F018:L733 `void Set(const MilRectF &rect)` — 就地按矩形初始化图形。
- [x] F018:L740 `void Set(const CParallelogram &other, const CBaseMatrix *pMatrix)` — 复制或变换来源图形，不保留来源引用。
- [x] F018:L750 `void Transform(const CBaseMatrix *pMatrix)` — 就地变换内嵌四点。
- [x] F018:L757 `bool Contains(const CParallelogram &other, float rTolerance) const` — 把双方 figure 和容差交 B05 判定。
- [x] F018:L768 `VOID GetParallelogramVertices(MilPoint2F *pVertices) const` — 无附加变换，复制现存四点。
- [x] F018:L778 `bool InternalIsAxisAlignedRectangle() const` — 委托 figure，非单纯查类型。
- [x] F018:L783 `bool GetCachedBoundsCore(MilRectF &rect) const` — 直接算 figure bounds，返回真，不引入存储缓存。
- [x] F018:L699/01 `operator new(size_t)` — 单体 ProcessHeap 分配。
- [x] F018:L699/02 `operator new[](size_t)` — 数组同堆分配。
- [x] F018:L699/03 `operator delete(void *)` — 单体归还同堆。
- [x] F018:L699/04 `operator delete[](void *)` — 数组归还同堆。
- [x] F018:L699/05 `operator new(size_t, void *)` — 返回 placement 地址。
- [x] F018:L699/06 `operator delete(void *, void *)` — 调同堆释放，而非空操作。

宏体按调用点独立归本类，模板证据复用 `MemUtils.h`:221–227，不重计模板本身。候选的变换后矩形界没有借用 figure 或同一原生堆合同；正常点序、包含与边界比较仍归 Q10-NE05，实际宏配置另证。B06 新增 20 条（14 显式＋6 宏体）、1 类，Q10 在 B06 末累计 108。

<a id="q10-closeout"></a>

## B07 · `CLineFigure` 与 `CLine`，组末

### `CLineFigure`：单节、两点、无游标

- [x] F018:L809 `CLineFigure()` — 空体，显式 `Set` 后消费点值。
- [x] F018:L813 `virtual ~CLineFigure()` — 空体，端点是内嵌值。
- [x] F018:L818 `HRESULT GetCountsEstimate(UINT &cSegments, UINT &cPoints) const` — 一段两点。
- [x] F018:L828 `bool IsClosed() const` — 假，开放线段。
- [x] F018:L833 `bool IsFillable() const` — 假，不产生填充图形。
- [x] F018:L838 `bool IsAParallelogram() const` — 假。
- [x] F018:L843 `bool IsAxisAlignedRectangle() const` — 假，与端点是否水平/垂直无关。
- [x] F018:L848 `VOID GetAsRectangle(MilRectF &rect) const` — RIP stub，不属正常线段消费。
- [x] F018:L855 `VOID GetAsWellOrderedRectangle(MilRectF &rect) const` — 同为仅诊断分支，不产生矩形。
- [x] F018:L862 `VOID GetParallelogramVertices(MilPoint2F *pVertices, const CMILMatrix *pMatrix) const` — 同为诊断 stub，不写四点。
- [x] F018:L870 `VOID GetRectangleCorners(MilPoint2F *pCorners) const` — 同为诊断 stub，不写对角。
- [x] F018:L877 `bool SetToFirstSegment() const` — 唯一段，成功且无状态写入。
- [x] F018:L882 `bool GetCurrentSegment(BYTE &bType, const MilPoint2F *&pt) const` — 直线类型、借用终点，返回 false 表示无 stop。
- [x] F018:L894 `bool SetToNextSegment() const` — 无后继，返回假。
- [x] F018:L899 `const MilPoint2F &GetCurrentSegmentStart() const` — 借用起点。
- [x] F018:L905 `const MilPoint2F &GetStartPoint() const` — 借用同一起点。
- [x] F018:L911 `const MilPoint2F &GetEndPoint() const` — 借用终点。
- [x] F018:L917 `bool SetToLastSegment() const` — 唯一段，成功且不写游标。
- [x] F018:L922 `bool SetToPreviousSegment() const` — 无前驱，返回假。
- [x] F018:L928 `void Set(FLOAT X0, FLOAT Y0, FLOAT X1, FLOAT Y1)` — 按起止顺序写内嵌值，置 DBG 标志。
- [x] F017:L1068 `void Transform(const CMILMatrix *pMatrix)` ↔ F018:945–947 — 非空非单位时原地分别变换起止点，不保留矩阵。
- [x] F017:L1089 `void GetBounds(MilRectF &rect) const` ↔ F018:941–943 — 对两点取分量极值，不涉及笔宽。

### `CLine`：单图形包装

- [x] F018:L970 `CLine()` — 空体，本层无分配工作。
- [x] F018:L974 `void Set(FLOAT X0, FLOAT Y0, FLOAT X1, FLOAT Y1)` — 就地转交内嵌 figure。
- [x] F018:L981 `virtual ~CLine()` — 空体，figure 寿命随形状。
- [x] F018:L986 `const IFigureData &GetFigure(UINT index) const` — 索引 0 借用，不产生副本。
- [x] F018:L992 `bool IsAxisAlignedRectangle() const` — 固定假。
- [x] F018:L997 `HRESULT GetTightBounds(CMilRectF &rect) const` — 写端点 bounds 后成功。
- [x] F018:L1004 `void Transform(const CMILMatrix *pMatrix)` — 就地委托 figure。
- [x] F018:L1013 `bool GetCachedBoundsCore(MilRectF &rect) const` — 即时读端点界并返回真，无额外缓存。

**Q10-NE06**：`GeneratedPrimitiveGeometry.cs`:18–28 以起止值创建资源；`GeneratedStrokeGeometry.cs`:84–104 先对局部端点做 FLOAT 变换，再按笔处理开放路径。正常线段的点序及局部变换可对照；笔后覆盖边界不等于原无笔端点 bounds，候选也不提供原借用接口。保留 Q10-NE01–06，真实构建配置和映射验收待证。`geometry.h`:57 包含 F018，`Geometry.vcxproj`:72 和 `sources.inc`:30 列 `CompactShapes.cpp`；清册保留实际小写 `compactshapes.cpp`。F017:24–25 meter 标记和 F018:25–33 DBG 状态宏不增加方法体；两个堆宏调用点增 12 个独立体。

B07 新增 30 条、2 类。组末文本对账 **138 条 / 8 类**（126 显式＋12 宏体），配对声明不重计。正式父及三个子门不勾；四格 NotRun，Stage3GlobalLocked。
