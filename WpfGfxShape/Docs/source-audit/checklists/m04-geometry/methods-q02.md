# M04/Q02 紧凑组账：CArea

[组任务](checklist-001.md#L10) · [原队列](../../plans/m04-geometry/queue-001.md#L12) · [清册](../../inventory/m04-geometry/files-001.md#L14) · [权威汇总](class-progress.md) · [唯一入口](../../reviews/m01-av/index.md#stage2-evidence-blocker)

覆盖：F003 `area.cpp`:1–148、F004 `area.h`:1–68，文本核读仅一个原类 `CArea`。F003 三体与 F004:40/42/59 配对，各计一次；F004 另有三头内体；未见本地条件编译、可执行宏实例、自由函数或嵌套类型。F003:42 PCH 引入，其他原依赖边不重分配 owner。按原队列记录面积累积、方向、闭合/退化。

<a id="q02-area-first"></a>

## B01 · `CArea` 面积累积首片

- [x] F004:M001 `CArea::CArea(double rTolerance)` — 29–33；容差传 `CScanner`，累加器归零。原 `shapebase.cpp`:1145–1164 以绝对容差建栈对象、设工作区并扫描；候选 `GeometryExports.cs`:103–118 把容差交 Figures，`GeometryUtility.cs`:174–183 在读完归一轮廓后以局部 double 零值开始累积，不复用原扫描状态。
- [x] F004:M002 `virtual CArea::~CArea()` — 35–37；派生类空体，成员仅标量；不在本体释放借用链/点；基类析构独立归属。候选 Area 没有原扫描对象或对应释放入口；本地归一结果用于求和，失败与异常走导出返回路径（105–122）。
- [x] F003:M001 `virtual HRESULT CArea::ProcessCurrentVertex(CChain *pChain)` — 54–65 ↔ F004:42；链和前驱由调用前提保证（仅断言），用前驱起始边累计后返回 `S_OK`，不负责链尾；`scanner.h`:648–652 给出相邻点叉积。候选 `GeometryUtility.cs`:155–156、174–183 先按填充规则归一轮廓，再以相邻下标枚举，没有对应扫描回调。不是直接对原始自交轮廓求鞋带和。

实际核读 F003:18–33、42–145、F004:25–67、原 `shapebase.cpp`:1127–1169、`scanner.h`:648–652；候选 `GeometryExports.cs`:102–123、`GeometryUtility.cs`:155–156、174–184，候选根检索 `GetArea|SignedArea` 定位同名导出。**Q02-NE01**：原扫描分边与候选轮廓归一是不同算法；需沿 `SoftwareBooleanContours` 核实际闭合、交点与重边/孔的方向，以及与扫描结果的容差边界。分别以自交和重合边在 Alternate/Winding 下的面积、退化成功是否保留原输出、失败 HRESULT 为验收判据；无运行结论。

<a id="q02-closeout"></a>

## B02 · 方向、闭合与退化

- [x] F003:M003 `void CArea::UpdateWithEdge(const CChain &chain, const CVertex &vertex)` — 131–145 ↔ F004:59；右链减、其余加，取起始点与下一点叉积（`scanner.h`:648–652）；体内不判冗余。候选 `SoftwareBooleanContours.cs`:75–89、135–146 在子边两侧采样，内外不同时定向为内部在左；`GeometryUtility.cs`:174–183 以该方向累计叉积。不是直接复制扫描侧别。
- [x] F003:M002 `virtual HRESULT CArea::ProcessTheJunction()` — 81–120 ↔ F004:40；从左尾链向右至右尾链，跳过自身冗余；已到尾用前驱，未到尾用当前点并断言下一点正是尾；无尾不累计，正常返回 `S_OK`。候选 `SoftwareBooleanContours.cs`:48–73、75–109、120–132 先拆交叉与共线边，去零长片，以有向集合去重并接环；缺后继返回 false，由 `Normalize` 转 BadNumber，面积指针尚未写入。输入可填充轮廓的最后一边通过取模闭合，接环并不等同于扫描尾链回调。
- [x] F004:M003 `double CArea::GetResult() const` — 47–56；负累计截零，非负乘逆比例平方及 0.5；候选先反变换顶点，再取总和绝对值乘 0.5（`SoftwareBooleanContours.cs`:25–34、107；`GeometryUtility.cs`:174–184）。若归一结果方向出错，负和在两个层次不会有相同处置；尚未证明有效输入可触发。外层原 `shapebase.cpp`:1131–1168 矩形走解析面积乘行列式绝对值，非矩形工作区退化则不写结果；候选 `GeometryExports.cs`:102–123 在归一前按展平点跨度判退化，非空且未提前返回的空边界可写 0。不可把这两处早退当等价。

**Q02-NE01/02（Q02）**：核读原 `geometry_api.cpp`:809–849、`shapebase.cpp`:1127–1169、F003:81–145、F004:47–56，候选 `SoftwareBooleanContours.cs`:1–148、`GeometryUtility.cs`:155–156/174–184、`GeometryExports.cs`:102–123。后续验收用自交、接触孔、重边（Alternate/Winding），以及矩形与非矩形在接近退化阈值或奇异变换时的面积、HRESULT 和初始输出哨兵；分别区分方向抵消、接环失败和有效零面积。尚未核实扫描器完整事件合同及实际 ABI。

**支持与组末**：F003:42 通过 `precomp.hpp`:28–39 引入 `geometry.h`:64 的 `Area.h`；`Geometry.vcxproj`:69、`sources.inc`:27 列 `Area.cpp`。物理文件按清册为 `area.h`/`area.cpp`，大小写解析、实际 PCH/产物和 ABI 属 **Q02-NE03**，留待核验；包含、类字段及配对声明没有额外定义。F003 M001–003 + F004 M001–003 均已反链 Q02、独立勾框及本账；共享扫描和 shape 控制流只作依赖，不计入。该组文本静态对账结束，支持及待证正式验收仍开放。

正式组门未勾；四格 NotRun，Stage3GlobalLocked。
