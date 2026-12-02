# M04/Q11 紧凑组账：笔状态

[组任务](checklist-001.md#L46) · [原队列](../../plans/m04-geometry/queue-001.md#L21) · [清册](../../inventory/m04-geometry/files-001.md#L30) · [权威汇总](class-progress.md)

<a id="q11-pen-geometry"></a>

## B01 · `CPenGeometry` 值状态、端帽与范围

F020 `cpen.h`:40–185 是值状态类，无独立资源寿命；`Set`、`GetInflateFactor` 两条声明配到 F019 `cpen.cpp`，不重计。下列仅比较正常有限参数的行为，不把 ABI 字段存在当作方法映射。

- [x] F020:L43 `CPenGeometry()` — 宽高 1、角 0，三帽 Flat、Miter 连接、限制 10。
- [x] F020:L55 `CPenGeometry(const CPenGeometry &other)` — 复制宽高、角、起止帽、连接与限制，但虚线帽重新设 Flat，不保留原帽。
- [x] F020:L68 `bool IsCircular() const` — 宽高相等。
- [x] F019:L737 `void Set(REAL width, REAL height, REAL angle)` ↔ F020:73–76 — 宽高分别取绝对值，角按值保存。
- [x] F020:L78 `REAL GetWidth() const` — 取宽。
- [x] F020:L83 `void SetWidth(REAL rWidth)` — 只更新宽的绝对值。
- [x] F020:L88 `REAL GetHeight() const` — 取高。
- [x] F020:L93 `void SetHeight(REAL rHeight)` — 只更新高的绝对值。
- [x] F020:L98 `REAL GetAngle() const` — 取旋转角。
- [x] F020:L103 `void SetAngle(REAL val)` — 只写角。
- [x] F020:L109 `bool IsEmpty() const` — 任一轴为零即为空笔。
- [x] F020:L114 `MilPenCap::Enum GetStartCap() const` — 取起帽。
- [x] F020:L119 `void SetStartCap(MilPenCap::Enum eCap)` — 更新起帽独立状态。
- [x] F020:L124 `MilPenCap::Enum GetEndCap() const` — 取止帽。
- [x] F020:L129 `void SetEndCap(MilPenCap::Enum eCap)` — 更新止帽独立状态。
- [x] F020:L134 `MilPenCap::Enum GetDashCap() const` — 取虚线帽。
- [x] F020:L139 `void SetDashCap(MilPenCap::Enum eCap)` — 只更新虚线帽。
- [x] F020:L144 `MilLineJoin::Enum GetJoin() const` — 取连接枚举。
- [x] F020:L149 `void SetJoin(MilLineJoin::Enum eJoin)` — 只写连接枚举。
- [x] F020:L154 `REAL GetMiterLimit() const` — 取当前限制。
- [x] F020:L159 `void SetMiterLimit(REAL val)` — 正常有限输入下下限为 1。
- [x] F019:L40 `REAL GetInflateFactor() const` ↔ F020:164 — Miter/MiterClipped 优先，系数为限制乘 √2；其他连接若任一帽 Square 则取 √2，否则为 1。
- [x] F020:L166 `REAL GetExtents() const` — 以上系数乘较宽轴，非实际描边轮廓。

**Q11-NE01**：`NativePlainPen.cs`:6–18 可定位候选 ABI 视图的宽、高、角、三帽及连接/限制字段；不是原默认、复制重置或 extents 的实现证据。`GeneratedStrokeGeometry.cs`:90–104 对常规线段用托管单厚度与端帽分派描边，不能证明椭圆笔或原膨胀系数等价。后续沿 `CPlainPen` 的复制、宽度/虚线及消费路径对照。B01 新增 23 条（F019 2＋F020 21）、1 类；Q11 尚非组末，正式门不勾，四格 NotRun，Stage3GlobalLocked。

<a id="q11-plain-state"></a>

## B02 · `CPlainPen` 建立、复制与笔状态（部分类）

- [x] F019:L67 `CPlainPen::CPlainPen()` :67–75 ↔ F020:200 — 初始实线、偏移 0、两标记类型 None 且形状指针空；几何默认值由 B01 定义，不重计。
- [x] F019:L82 `CPlainPen::CPlainPen(const CPlainPen &other)` :82–95 ↔ F020:206 — 复制几何值及虚线偏移，状态先为实线；不复制动态虚线数组、复合数组或标记形状。几何拷贝还会将虚线帽设回 Flat（B01）。
- [x] F019:L105 `CPlainPen::~CPlainPen()` :105–111 ↔ F020:202 — `LINE_SHAPES_ENABLED` 下删除两标记形状；成员随后按其自身析构合同处理，勿将与实线状态无关的动态存储归给本体。
- [x] F019:L120 `HRESULT CPlainPen::Clone(CPlainPen *&pClone) const` :120–187 ↔ F020:241–242 — 先建值副本，非实线再复制虚线数组及样式；复合数组和起始标记的复制受 `COMPOUND_PEN_IMPLEMENTED` 控制，终止标记受 `LINE_SHAPES_ENABLED` 控制。成功时才转交完整副本；无额外恢复虚线帽的语句。条件分支不另立定义，实际配置待证。
- [x] F020:L208 `void CPlainPen::Set(REAL width, REAL height, REAL angle)` :208–214 — 只委托 B01 更新尺寸和角，保留帽、连接及虚线状态。
- [x] F020:L216 `bool CPlainPen::IsEmpty() const` :216–219 — 由几何任一轴为零决定。
- [x] F020:L221 `BOOL CPlainPen::IsCircular() const` :221–224 — 宽高相等，返回转换后的 BOOL。
- [x] F020:L226 `BOOL CPlainPen::IsSimple() const` :226–230 — 实线且两标记指针均空；不以截面圆形为条件。
- [x] F020:L232 `BOOL CPlainPen::IsCompound() const` :232–239 — 复合分支按数组计数；未启用时固定假。

F020:204 的 `DECLARE_METERHEAP_ALLOC` 据 `MemUtils.h`:221–227 按本调用点登记，不重计模板；F019:26 meter 标记不加定义。

- [x] F020:L204/01 `operator new(size_t)` — 单体 ProcessHeap 分配。
- [x] F020:L204/02 `operator new[](size_t)` — 同堆数组分配。
- [x] F020:L204/03 `operator delete(void *)` — 单体归还同堆。
- [x] F020:L204/04 `operator delete[](void *)` — 数组归还同堆。
- [x] F020:L204/05 `operator new(size_t, void *)` — 直接返回 placement 地址。
- [x] F020:L204/06 `operator delete(void *, void *)` — 配对 placement 释放体归还同堆，不视为无操作。

**Q11-NE02**：`NativePlainPen.cs`:8–27 是布局/数组指针视图，不证明副本拥有独立数组或标记；候选 `GeneratedStrokeGeometry.cs`:23–35 以半径、虚线长度及 miter 条件分流，与原 `IsSimple` 不是同一谓词。正常对照仍需核复合开关、虚线帽重置和笔选择的消费结果，不宣布等价。B02 新增 15 条（9 显式＋6 宏体），`CPlainPen` 部分；B02 末 Q11 局部 38 条。正式门未勾，四格 NotRun，Stage3GlobalLocked。

<a id="q11-caps"></a>

## B03 · `CPlainPen` 端帽、标记与连接

- [x] F020:L279 `HRESULT SetStartShape(MilLineShape::Enum eType)` — 绑定起端指针、类型和起帽到预设标记入口。
- [x] F020:L284 `MilLineShape::Enum GetStartShape()` — 非 const 重载返回起标记类型。
- [x] F020:L289 `HRESULT SetEndShape(MilLineShape::Enum eType)` — 同路径但只绑定止端状态。
- [x] F020:L294 `MilLineShape::Enum GetEndShape()` — 非 const 重载返回止标记类型。
- [x] F020:L299 `HRESULT SetCustomStartShape(const CShape &shape, FLOAT rInset, FLOAT rAnchorDistance, bool fFill, bool fStroke, CPlainPen *pPen)` — 把自定义形状参数交起端槽，不经过预设帽分流。
- [x] F020:L324 `HRESULT SetCustomEndShape(const CShape &shape, FLOAT rInset, FLOAT rAnchorDistance, bool fFill, bool fStroke, CPlainPen *pPen)` — 同合同，目的槽为止端。
- [x] F020:L382 `const CLineShape *GetStartShape() const` — 借用起端对象指针，非类型查询或副本。
- [x] F020:L387 `const CLineShape *GetEndShape() const` — 同样借用止端对象指针。
- [x] F020:L392 `MilPenCap::Enum GetStartCap() const` — 读几何起帽。
- [x] F020:L397 `void SetStartCap(MilPenCap::Enum val)` — 只改几何起帽。
- [x] F020:L403 `MilPenCap::Enum GetEndCap() const` — 读几何止帽。
- [x] F020:L408 `void SetEndCap(MilPenCap::Enum val)` — 只改几何止帽。
- [x] F020:L414 `MilPenCap::Enum GetDashCap() const` — 读几何虚线帽。
- [x] F020:L419 `void SetDashCap(MilPenCap::Enum val)` — 只改虚线帽。
- [x] F020:L425 `MilLineJoin::Enum GetJoin() const` — 读几何连接枚举。
- [x] F020:L430 `void SetJoin(MilLineJoin::Enum val)` — 只改连接枚举。
- [x] F020:L436 `REAL GetMiterLimit() const` — 读几何斜接限制。
- [x] F020:L441 `void SetMiterLimit(REAL val)` — 委托几何层限制最小值。
- [x] F020:L478 `REAL Get90DegreeBevelOffset() const` :478–516 — 对圆笔的非 Round 连接，Miter 用夹紧的 `2 − √2×limit`，MiterClipped 按 `√2/2` 阈值选 0/1，Bevel 取 1，再乘半宽。该偏移供矩形描边边界，不等同笔的整体膨胀因子。
- [x] F019:L416 `HRESULT SetCustomLineShape(const CShape &shape, FLOAT rInset, FLOAT rAnchorDistance, bool fFill, bool fStroke, CPlainPen *pPen, CLineShape *&pDest, MilLineShape::Enum &eTypeToSet)` :416–461 ↔ F020:540–556 — 启用标记时两个距离下限为零，构造临时形状并设置路径后才转交目的槽并标 Custom；本体未显示释放被覆盖的旧槽。未启用时是条件 stub。
- [x] F019:L620 `HRESULT SetCannedLineShape(MilLineShape::Enum eType, CLineShape *&pDest, MilLineShape::Enum &eTypeToSet, MilPenCap::Enum &eCap)` :620–675 ↔ F020:530–537 — 启用时按预设形状构造并设置类型；Arrow 同步 Round 帽，其余三个设 Flat，未匹配常规分支不替换；未启用时是条件 stub。四个自由构造助手待独立登记，不以调用计定义。

**Q11-NE03**：候选 `NativePlainPen.cs`:10–18 区分三帽、连接和两个形状槽；`GeneratedStrokeGeometry.cs`:101–104/110–113 消费线帽设置，不能证明标记构造、类型改写、形状借用或 90° 斜角公式等价。B03 新增 21 条，`CPlainPen` 部分 36；B03 末 Q11 局部 59 条。

<a id="q11-closeout"></a>

## B04 · `CPlainPen` 尺寸、虚线、复合数组与组末

- [x] F020:L349 `REAL GetWidth() const` — 读几何宽度。
- [x] F020:L354 `void SetWidth(REAL val)` — 委托几何宽度绝对值写入。
- [x] F020:L360 `REAL GetHeight() const` — 读几何高度。
- [x] F020:L365 `void SetHeight(REAL val)` — 委托几何高度绝对值写入。
- [x] F020:L371 `REAL GetAngle() const` — 读几何角度。
- [x] F020:L376 `void SetAngle(REAL val)` — 独立更新几何角度。
- [x] F020:L447 `MilDashStyle::Enum GetDashStyle() const` — 读当前样式枚举，与数组计数分开。
- [x] F020:L452 `REAL GetDashOffset() const` — 读当前偏移。
- [x] F020:L457 `void SetDashOffset(REAL val)` — 只写偏移，不重建样式。
- [x] F020:L463 `INT GetDashCount() const` — 读存储计数，不根据样式重算。
- [x] F020:L468 `REAL GetDash(INT i) const` — 按索引读一项值。
- [x] F020:L473 `const CPenGeometry &GetGeometry() const` — 借用内嵌几何，不转移所有权。
- [x] F020:L520 `bool CanFillBoundsExceedStrokeBounds(const IShapeData &refData) const` — 空笔、复合、非实线或形状有 gaps 任一成立时返回真。
- [x] F019:L194 `HRESULT SetDashStyle(MilDashStyle::Enum style)` ↔ F020:245–246 — 预设按 `[2,2]`、`[0,2]` 或拼接为四/六项；非实线先取首项一半为 offset，再重填数组。切为实线只更新样式，不清数组/偏移。
- [x] F019:L270 `HRESULT SetDashArray(const REAL *dashes, INT count)` ↔ F020:254–257 — 正常有效偶数项以绝对值逐项 `Add`，本体无 Reset；不能以“替换”描述重复设置。末尾标记 Custom，不改 offset。
- [x] F019:L306 `HRESULT GetDashArray(UINT count, REAL *dashes)` ↔ F020:248–251 — 正常目标容量覆盖全部存储项时复制全部，不借用原数组。
- [x] F019:L335 `HRESULT SetCompoundArray(const REAL *array, INT count)` ↔ F020:267–270 — 仅复合配置；接受 [0,1] 内非降序偶数项，以 Reset 后重填的方式替换。
- [x] F019:L385 `HRESULT GetCompoundArray(UINT count, REAL *array)` ↔ F020:261–264 — 仅复合配置；正常匹配计数时复制全部。源码守卫比较 `count > storedCount`，不能按 `GetDashArray` 的容量合同外推。
- [x] F020:L273 `INT GetCompoundCount() const` — 复合配置下按存储返回计数。
- [x] F019:L686 `HRESULT GetExtents(REAL &rExtents) const` ↔ F020:518 — 最大轴取半厚乘几何膨胀系数；标记配置下再纳入两端扩张最大值，不等同几何值类的全宽 extents，也不是实际生成轮廓。

### 条件预设助手（不计类）

- [x] F019:L474 `HRESULT SetArrowLineShape(CLineShape *&pDest)` — 在标记配置下以沿负 Y 的三点等边三角构造仅填充标记，成功转交目标。
- [x] F019:L513 `HRESULT SetDiamondLineShape(CLineShape *&pDest)` — 同配置，以原点为中心的四点菱形，对角沿中心线，成功转交目标。
- [x] F019:L552 `HRESULT SetSquareLineShape(CLineShape *&pDest)` — 同配置，四角各分量为 ±√2/2，成功转交目标。
- [x] F019:L588 `HRESULT SetRoundLineShape(CLineShape *&pDest)` — 同配置，生成原点、单位半径圆，成功转交目标。

**Q11-NE04**：`NativeStrokeReader.cs`:18–59 从布局读宽高和角，非实线复制有限样本及 offset 到候选数组，不负责原预设构成或重复设置。该入口明确不消费非零标记槽，椭圆笔与虚线并用也不经同一候选路径；不得据此认定全部候选路径均缺实现。正常对照重点是实线切换是否忽略残留样本、初始偏移相位、复合配置及边界究竟用估计还是实际轮廓。Q11-NE01–04 保留，实际配置和 ABI 未验收。

**组末**：B04 新增 24 条（20 类成员＋4 条条件自由函数）。Q11 文本累计 **83 条 / 2 类**：`CPenGeometry` 23、`CPlainPen` 56（含 6 个宏体）、自由函数 4。条件定义与声明不重复计；正式组及上级门不勾，四格 NotRun，Stage3GlobalLocked。
