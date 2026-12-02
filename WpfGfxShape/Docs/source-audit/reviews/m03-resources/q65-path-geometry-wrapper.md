# M03/G/Q65 · PathGeometryWrapper

[物理 F124/F125](../../inventory/m03-resources/files-002.md#L61) · [队列](../../plans/m03-resources/queue-002.md#L36) · [组任务](../../checklists/m03-resources/checklist-004.md#q65-expansion)。首片核 `PathGeometryWrapper.cpp:1–230`；仅 `PathFigureData` 的初始化与段内尾游标。

- [x] F124:M001 `PathFigureData::PathFigureData()`（113–116）：委派空图形、零字节及空矩阵初始化，不分配图形存储。
- [x] F124:M002 `PathFigureData::PathFigureData(MilPathFigure *pFigure, UINT nSize, const CMILMatrix *pMatrix)`（127–130）：委派传入视图初始化，无复制或额外校验。
- [x] F124:M003 `VOID PathFigureData::SetFigureData(MilPathFigure *pFigure, UINT nSize, const CMILMatrix *pMatrix)`（141–165）：借存图形及尺寸，identity 矩阵折成空引用；取首段并断言，将当前/停止索引设 sentinel，重置内层索引、点和端点缓存有效位。`GetFirstSegment` 的空输入合同留后继，不由断言推定。
- [x] F124:M004 `void PathFigureData::SetInnerIndexToLast() const`（176–229）：定长段索引零；Arc 依赖预先准备的最后内索引并计算点偏移；三种 poly 按点数、三点组、两点组分别定位尾项。点数范围/整倍数仅断言，未知分支只断言；不替代 Q64 校验。

候选沿 Q64 的路径 ABI/消费链继续核借用寿命、首段状态及方向遍历；不把已定位的路径读取器当作游标等价。4 个定义、0 支持片；`PathFigureData` 与组均部分，`PathGeometryData` 尚未交付；无生成键新增。正式门未勾，四格 NotRun，Stage3GlobalLocked。

## 图形查询、矩形与计数估计（F124:231–622）

以下均属 `PathFigureData`。

- [x] F124:M005 `bool IsEmpty() const`（241–245）：恒 false；起点即图形，不等同有段。
- [x] F124:M006 `bool HasNoSegments() const`（256–261）：断言有图形，只读 Count==0。
- [x] F124:M007 `bool IsClosed() const`（272–276）：只读 IsClosed 位。
- [x] F124:M008 `bool IsAtASmoothJoin() const`（288–296）：当前段 SmoothJoin 或处于 arc 内部时为真，要求有效当前段。
- [x] F124:M009 `bool HasGaps() const`（307–311）：只读图形 HasGaps 位。
- [x] F124:M010 `bool IsAtAGap() const`（322–339）：隐含闭合线不算 gap；其余读当前段标志。
- [x] F124:M011 `bool IsFillable() const`（350–354）：只读图形 IsFillable 位。
- [x] F124:M012 `bool IsAxisAlignedRectangle() const`（365–379）：先判平行四边形，再以变换后四点检查轴对齐。
- [x] F124:M013 `VOID GetAsRectangle(__out_ecount(1) MilRectF &rect) const`（393–405）：轴对齐为断言前提，以点 0/2 赋左右上下，不排序。
- [x] F124:M014 `VOID GetAsWellOrderedRectangle(__out_ecount(1) MilRectF &rect) const`（417–425）：由四点辅助函数写结果，不在此转发辅助函数布尔结果。
- [x] F124:M015 `VOID GetParallelogramVertices(__out_ecount(4) MilPoint2F *pVertices, __in_ecount_opt(1) const CMILMatrix *pMatrix) const`（441–491）：起点加首 poly 三点并窄化；若两矩阵都有，先用内存矩阵构造组合再 Multiply 外部矩阵。单三点 PolyLine 是调用前提，且类型断言读当前段而非局部首段，实际游标前提待证。
- [x] F124:M016 `HRESULT GetCountsEstimate(OUT UINT &cSegments, OUT UINT &cPoints) const`（507–621）：从 0 段/1 起点计，按类型估算，arc 至多按 4/12 计，二次曲线按三次输出计；闭合增量位于循环内。算术失败传出且可部分更新；未知类型 RIP，不在该分支设失败或前进一步。仅估算、不替代 Q64 校验。

本片净增 12 定义，累计 16，仍为部分。候选路径读取与边界处理不证明矩形前提、弧分段或估算一致。

## 段点访问、起止定位与曲线准备（F124:623–1106）

- [x] F124:M017 `bool PathFigureData::GetCurrentSegment(__out_ecount(1) BYTE &bType, __deref_outro_xcount((bType == MilCoreSeg::TypeLine) ? 1 : 3) const MilPoint2F *&pt) const`（639–792）：隐含闭合段输出起点；直线/三次及 poly 按当前子索引读点，二次升阶后变换，arc 借用已准备的点块。返回值只表示外/内索引同时命中停止位置；未知类型 RIP 后给线类型，不保证新写坐标。输出借用可被后续调用覆盖的临时存储。
- [x] F124:M018 `const MilPoint2F &PathFigureData::GetCurrentSegmentStart() const`（804–816）：取段首 double 点，窄化并应用可选矩阵，返共享起点槽。
- [x] F124:M019 `const MilPoint2F &PathFigureData::GetStartPoint() const`（827–839）：由图形起点更新同一槽，随后应用矩阵。
- [x] F124:M020 `const MilPoint2F &PathFigureData::GetEndPoint() const`（850 起）：闭合图形返回起点；开放图形懒取末段终点并缓存变换后的值；无段不在本体兜底。
- [x] F124:M021 `VOID PathFigureData::SetQuadraticBezier(IN MilPoint2D pt0, IN MilPoint2D pt1, IN MilPoint2D pt2) const`（885 附近）：升阶为三次，以三分之一/三分之二权重填两个控制点和末点，不写起点、不做矩阵变换。
- [x] F124:M022 `bool PathFigureData::SetToFirstSegment() const`（923 附近）：Count>0 时选首段、设外索引零，弧准备数据后内索引归零；无段返回 false、不更新这些字段。
- [x] F124:M023 `__notnull const MilPoint2D *PathFigureData::GetCurrentSegmentStartD() const`（953 附近）：首段借图形起点，其他取前一物理段的末点；隐含闭合时当前物理段已是前段，不再回退。
- [x] F124:M024 `__notnull MilPoint2D *PathFigureData::GetSegmentLastPoint(MilSegment *pSegment) const`（989–1038）：按段类型借末点，poly 用末数组项；未知类型 RIP 后可返空，注解不代表任意输入保证。
- [x] F124:M025 `void PathFigureData::SetArcData() const`（1048 起）：以段首/末及弧参数调用 ArcToBezier，空尺寸按零半径，非正件数回落为线，其他为三次；按需一次变换生成点，更新内层尾索引及点偏移。

本片新增 9 定义，累计 25；未计支持或生成键，仍为部分。候选须对照闭合线、二次升阶、退化弧及借用缓冲，尚未证明等价。

## 段导航与 PathFigureData 头内定义

- [x] F124:M026 `bool PathFigureData::SetToNextSegment() const`（1119–1298）：定长段按类型步长跳下一物理段，poly 先走内项，弧内前进同时偏移三个临时点；换物理段时内索引归零、弧重新准备。末段可呈现隐含闭合线；即使端点已合而返回 false，闭合分支仍增加外索引。按已验段布局及有效游标消费，不替代 Q64 校验。
- [x] F124:M027 `bool PathFigureData::SetToLastSegment() const`（1310–1341）：`LINE_SHAPES_ENABLED` 下仅面向开放图形，有段才取物理尾段及尾内项，弧先准备；关闭宏时 RIP/false。不是两个定义键。
- [x] F124:M028 `bool PathFigureData::SetToPreviousSegment() const`（1358–1398）：条件开启时先退内索引（弧点偏移减三），否则按 BackSize 回物理前段并恢复其尾内项；起点 false。关闭宏时 RIP/false。开启分支的 `Asseret` 拼写、实际配置及反向运行均未验证。
- [x] F125:M001 `void* operator new(size_t cb)`（32）：CLEAR 同堆零填充。
- [x] F125:M002 `void* operator new[](size_t cb)`（32）：同堆零填充数组。
- [x] F125:M003 `void operator delete(void* pv)`（32）：同堆释放。
- [x] F125:M004 `void operator delete[](void* pv)`（32）：同堆数组释放。
- [x] F125:M005 `void* operator new(size_t cb, void* pv)`（32）：清给定区间返原址。
- [x] F125:M006 `void operator delete(void* pv, void*)`（32）：定位失败匹配释放；完整共享限定见 Q40。
- [x] F125:M007 `virtual bool PathFigureData::IsAParallelogram() const`（55–58）：只读矩形数据位，不验证点。
- [x] F125:M008 `virtual VOID PathFigureData::GetRectangleCorners(OUT MilPoint2F *pCorners) const`（68–70）：RIP，不写输出。
- [x] F125:M009 `virtual void PathFigureData::SetStop() const`（78–82）：记录当前外/内索引对。
- [x] F125:M010 `virtual void PathFigureData::ResetStop() const`（83–86）：两索引复位至 UINT_MAX。
- [x] F125:M011 `virtual bool PathFigureData::IsStopSet() const`（87–90）：任一索引小于 sentinel 即真；命中判定仍由 M017 同时比较两项。
- [x] F125:M012 `inline MilSegment *PathFigureData::GetFirstSegment() const`（115–118）：取图形头后地址，不检查空或段数，不能从地址非空推出有合法首段。
- [x] F125:M013 `inline MilSegment *PathFigureData::GetLastSegment() const`（120–124）：按图形的尾段偏移取借用地址，不自行校验。

F125:110–113 的 GetSegment/NextSegment/PrevSegment 仅见声明，原 WpfGfx 限域未找到限定定义，不新增键，不判缺实现。PathFigureData 的显式本体共 41 定义（28＋13），本片净增 16；支持全组收账后计。候选沿 Q64 的读取链核退化闭合、弧反向和停止索引，不由读到分支推断实际 ABI/行为等价。

## PathGeometryData、支持与组末对账

- [x] F124:M029 `PathGeometryData::PathGeometryData()`（1409–1412）：委派空视图，默认 Alternate。
- [x] F124:M030 `PathGeometryData::PathGeometryData(MilPathGeometry *pPathData, UINT nSize, MilFillMode::Enum fillRule, CMILMatrix *pMatrix)`（1423–1430）：委派设置，不复制数据。
- [x] F124:M031 `void PathGeometryData::SetPathData(MilPathGeometry *pPathData, UINT nSize, MilFillMode::Enum fillRule, const CMILMatrix *pMatrix)`（1441–1456）：借存路径和矩阵，保存尺寸/填充规则并复位图形游标；不重验布局或清原路径缓存位。
- [x] F124:M032 `bool PathGeometryData::HasGaps() const`（1467 起）：断言路径存在，只读 HasGaps。
- [x] F124:M033 `bool PathGeometryData::HasHollows() const`（1482 起）：只读 HasHollows。
- [x] F124:M034 `bool PathGeometryData::IsEmpty() const`（1497 起）：从首图形用 FigureCount、Size 构局部视图，首个非空即 false；当前 `PathFigureData::IsEmpty()` 恒 false，合法非零计数不等同有段。
- [x] F124:M035 `UINT PathGeometryData::GetFigureCount() const`（1527 附近）：直接读路径头计数。
- [x] F124:M036 `const IFigureData &PathGeometryData::GetFigure(IN UINT index) const`（1542 附近）：复用可变游标，零索引回首图形，其余走前后导航后重设同一内嵌图形视图。索引断言允许等于 Count，不是安全越界回落；导航失败分支试图返回空地址引用。调用者范围及视图寿命待证，不改源码。
- [x] F124:M037 `bool PathGeometryData::NextFigure() const`（1582 附近）：当前索引已到 Count 则 false，否则按当前 Size 前移并递增；能到 Count，不保证游标可解引用。
- [x] F124:M038 `bool PathGeometryData::PrevFigure() const`（1604 附近）：零索引 false，否则按当前 BackSize 后移并递减，要求当前图形可读。
- [x] F124:M039 `MilFillMode::Enum PathGeometryData::GetFillMode() const`（1627 附近）：Alternate 原样；其余断言 Winding 后返回 Winding，不返回错误。
- [x] F124:M040 `bool PathGeometryData::IsAxisAlignedRectangle() const`（1641 附近）：恒 false，与图形级谓词不同。
- [x] F124:M041 `bool PathGeometryData::GetCachedBoundsCore(__out_ecount(1) MilRectF &rect) const`（1659–1673）：仅 BoundsValid 时从路径头转换边界并写输出。
- [x] F124:M042 `void PathGeometryData::SetCachedBounds(__in_ecount(1) const MilRectF &rect) const`（1683–1692）：写回借用路径头的 Bounds 并置有效位；const 视图不代表缓冲不变。跨不同矩阵复用是否安全须看调用链。
- [x] F125:M014 `void* operator new(size_t cb)`（170）：CLEAR 同堆零填充。
- [x] F125:M015 `void* operator new[](size_t cb)`（170）：同堆零填充数组。
- [x] F125:M016 `void operator delete(void* pv)`（170）：同堆释放。
- [x] F125:M017 `void operator delete[](void* pv)`（170）：同堆数组释放。
- [x] F125:M018 `void* operator new(size_t cb, void* pv)`（170）：清给定区间返原址。
- [x] F125:M019 `void operator delete(void* pv, void*)`（170）：定位失败匹配释放；共享签名见 Q40。
- [x] F125:M020 `virtual bool PathGeometryData::IsARegion() const`（195–198）：直接读路径头 IsRegionData 位，不核图形结构。
- [x] F125:M021 `inline MilPathFigure *PathGeometryData::GetFirstFigure() const`（213–216）：取头后地址，不校验空、计数或尺寸。

S01/F124：PCH、表示布局说明、数值常量及 `LINE_SHAPES_ENABLED` 条件，物理核至 EOF 1695。S02/F125：接口声明、字段与两个 CLEAR 实例的上下文；三条 MilUtility_* 仅在本头声明，不计本地定义。沿 Q64/M04 候选消费检查图形范围、前后游标和边界缓存归属；实际配置、ABI、失败行为未验收。无生成回挂。PathGeometryData 22 定义，本组累计 63 定义、2 支持片（41＋22），两类显式本体完成。正式门未勾，四格 NotRun，Stage3GlobalLocked；唯一续接原队列 Q66。
