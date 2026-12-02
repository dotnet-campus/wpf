# M04/Q06 紧凑组账：双精度 Bézier 与片段

[组任务](checklist-001.md#L26) · [原队列](../../plans/m04-geometry/queue-001.md#L16) · [清册](../../inventory/m04-geometry/files-001.md#L21) · [权威汇总](class-progress.md)

F010 `BezierD.cpp`:22–278、F011 `BezierD.h`:31–197 为实现及声明范围。F011:86–107、179–188 配 F010 七体，另有 F011 十五头内体。文本未见本地条件编译、自由函数、嵌套类型或实例化宏定义；Assert/SAL 不另计。Q04/Q08 依赖不并入定义归属。

## `CBezier` · 表示与求值

- [x] F011:M001 `CBezier::CBezier()` :34–36 — 空本体，无显式填充四点；调用方先赋值后读。
- [x] F011:M002 `CBezier::CBezier(const GpPointR *pPt)` :38–44 — 断言非空，按值搬入四点，不保存调用者指针。
- [x] F011:M003 `CBezier::CBezier(const CBezier &other)` :46–51 — 委托 Copy 得到独立四点快照。
- [x] F011:M004 `void CBezier::Copy(const CBezier &other)` :53–58 — `memcpy` 四点，未专门处理自拷；不把候选值表示当成布局/别名合同。
- [x] F011:M005 `void CBezier::Initialize(const GpPointR &ptFirst, const GpPointR *pPt)` :60–68 — 首点赋值再复制余三点，调用方保证有效来源及范围。
- [x] F011:M006 `const GpPointR &CBezier::GetControlPoint(UINT i) const` :70–74 — 断言索引小于四，借用内部点，不返回有独立寿命的值。
- [x] F011:M007 `const GpPointR &CBezier::GetFirstPoint() const` :76–79 — 借用槽 0。
- [x] F011:M008 `const GpPointR &CBezier::GetLastPoint() const` :81–84 — 借用槽 3。
- [x] F011:M009 `bool CBezier::operator==(const CBezier &other) const` :110–116 — 四点依次比较，短路；不是近似几何等价。
- [x] F011:M010 `void CBezier::AssertEqualOrNaN(const CBezier &other) const` :118–124 — 逐点委托断言，与布尔相等边分开；实际展开待证。
- [x] F010:M001 `void CBezier::GetPoint(double t, GpPointR &pt) const` :34–47 — Bernstein 权重后一次写目标，不夹紧 t；可供退化修剪计算起点。
- [x] F010:M002 `void CBezier::GetPointAndDerivatives(double t, GpPointR *pValues) const` :57–91 — 顺序写点、一阶、二阶槽；输出指针只见断言。源码二阶槽外系数为 3，按字面登记；标准二阶导数系数为 6，需先核消费者是否正有缩放约定，不认定缺陷。

## `CBezier` · 分割（原地更新）

- [x] F010:M003 `void CBezier::TrimToStartAt(double t)` :107–126 — 断言开区间，De Casteljau 原地保留右半 [t,1]，末点不改。
- [x] F010:M004 `void CBezier::TrimToEndAt(double t)` :142–161 — 断言开区间，从末点反向分层更新，实际保留左半 [0,t]，首点不改；:151 局部注释与代码及函数说明不一致。
- [x] F010:M005 `bool CBezier::TrimBetween(double rStart, double rEnd)` :177–208 — 有序闭区间由断言保证；跨度小于 FUZZ 时四点全设为原曲线起参数点并返回 false（有输出）；否则先截尾，再以 start/end 重参数化截头，完整区间不改点。

## `CBezierFragment` · 借用、拼接、重建

- [x] F011:M011 `CBezierFragment::CBezierFragment()` :149–151 — 空父指针，参数归零。
- [x] F011:M012 `CBezierFragment::CBezierFragment(const CBezier &bezier, double startParameter, double endParameter)` :153–160 — 借用父指针，不增引用、不规范化区间。
- [x] F011:M013 `CBezierFragment::CBezierFragment(const CBezierFragment &fragment)` :162–167 — 复制借用和参数，非父曲线快照。
- [x] F011:M014 `void CBezierFragment::Clear()` :169–172 — 只撤父指针，保留两个旧参数，不释放父。
- [x] F011:M015 `bool CBezierFragment::Assigned() const` :174–177 — 只判断非空，不证明区间、寿命有效。
- [x] F010:M006 `bool CBezierFragment::TryExtend(const CBezierFragment &other, bool fAppend)` :224–256 — 当前已赋且同一父对象，端点精确相等才向前/后更新一个参数；失败不改当前片。`Boolean.cpp`:758–777 按方向选择，未合并先冲刷旧片。
- [x] F010:M007 `bool CBezierFragment::ConstructBezier(CBezier *pBezier) const` :270–278 — 假定父与输出有效，复制父后修剪并返回其布尔结果。`Boolean.cpp`:806–834 先断言已赋，非退化才取中间控制点；逆向交换两控制点，正常清片，AddCurve 失败走清理返回而绕过 Clear。

<a id="q06-closeout"></a>

## 候选、支持与待证

- **Q06-NE01 求值/分割**：`SoftwareBezierFlattener.cs`:5–10/13–50/51–75 以四个值点产生采样点，不输出可重参数化的曲线或两阶导数。已在候选树查 `DeCasteljau|CubicPoint|SplitCubic|TrimBetween|SecondDerivative`，无命中不等于未实现。后续追导数二阶缩放、端点与 FUZZ 双侧、非有限值和自别名合同。
- **Q06-NE02 重建与所有权**：`SoftwareBooleanContours.cs`:120–132 从点序列建边，不能证明同父对象的连续片合并、反向重建和异常输出等价；验收包括邻接仅差一个可表示值、不同父对象同控制点、退化仍写与 AddCurve 失败的待清状态。算法说明归 Q08，不读取二进制推测公式。
- **Q06-NE03 支持**：F010:22 经 PCH，`geometry.h`:44 包含 F011，`Geometry.vcxproj`:73 / `sources.inc`:31 列 F010；实际编译配置、产物、布局/ABI 待证。

F010 7 + F011 15 = 22/22 独立定义；`CBezier` 15、`CBezierFragment` 7；Confirmed 0 / NotImplemented 0。正式父门及三个子门不勾；四格 NotRun，Stage3GlobalLocked。
