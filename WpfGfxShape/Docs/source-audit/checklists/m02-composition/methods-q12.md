# M02-S2-Q12：脏区域签名与支持

[组清单](checklist-001.md#q12-expansion-next) · [原队列](../../plans/m02-composition/queue-001.md#L23) · [物理清单](../../inventory/m02-composition/files-001.md#L33) · [续接](../../reviews/m01-av/index.md#stage2-evidence-blocker)

唯一 owner M02/C/Q12。原生根 `src/Microsoft.DotNet.Wpf/src/WpfGfx/core/uce/`。F021 `dirtyregion.cpp:1–569` 有 16 个定义（13 类外成员、3 自由函数）；F022 `dirtyregion.h:1–166` 有 10 个定义（6 分配宏、3 类内访问器、1 嵌套构造）。声明按类与完整签名配对不重计，两个 Inflate 重载各计一次；DBG==1 方法单列。没有 lambda、模板或额外匿名体；无 CandidateOnly。已展开，26/26 静态 Reviewed（F021 16/16，F022 10/10；仅静态方法完成），14 个有限批。

<a id="dirty-region-constructor-next"></a>

## B01 · 区域构造（静态已审）
- [x] **M02-F021-M005** `CDirtyRegion2::CDirtyRegion2()` · cpp:115–123，h:37 · [review](../../reviews/m02-composition/M02-F021-M005.md)。

<a id="dirty-region-init-next"></a>

## B02 · 区域初始化（独占，静态已审）
- [x] **M02-F021-M008** `void CDirtyRegion2::Initialize(__in_ecount_opt(1) const CMilRectF *prcNewSurfaceBounds, float allowedDirtyRegionOverhead)` · cpp:157–179，h:52–55 · [review](../../reviews/m02-composition/M02-F021-M008.md)。

<a id="dirty-region-allocation-next"></a>

## B03 · 常规分配与释放（静态已审）
- [x] **M02-F022-M004** `__allocator inline __bcount(cb) void * __cdecl CDirtyRegion2::operator new(size_t cb)` · h:118，MemUtils.h:230 · [review](../../reviews/m02-composition/M02-F022-M004-M007.md)。
- [x] **M02-F022-M005** `__allocator inline __bcount(cb) void * __cdecl CDirtyRegion2::operator new[](size_t cb)` · h:118，MemUtils.h:231 · [review](../../reviews/m02-composition/M02-F022-M004-M007.md)。
- [x] **M02-F022-M006** `inline void __cdecl CDirtyRegion2::operator delete(void *pv)` · h:118，MemUtils.h:232 · [review](../../reviews/m02-composition/M02-F022-M004-M007.md)。
- [x] **M02-F022-M007** `inline void __cdecl CDirtyRegion2::operator delete[](void *pv)` · h:118，MemUtils.h:233 · [review](../../reviews/m02-composition/M02-F022-M004-M007.md)。

<a id="dirty-region-placement-next"></a>

## B04 · 定位分配与释放（静态已审）
- [x] **M02-F022-M008** `inline __bcount(cb) void * __cdecl CDirtyRegion2::operator new(size_t cb, __bcount(cb) void *pv)` · h:118，MemUtils.h:234 · [review](../../reviews/m02-composition/M02-F022-M008-M009.md)。
- [x] **M02-F022-M009** `inline void __cdecl CDirtyRegion2::operator delete(void *pv, void*)` · h:118，MemUtils.h:235 · [review](../../reviews/m02-composition/M02-F022-M008-M009.md)。

<a id="dirty-region-disable-next"></a>

## B05 · 嵌套禁用与查询（静态已审）
- [x] **M02-F021-M015** `void CDirtyRegion2::Disable()` · cpp:547–551，h:72 · [review](../../reviews/m02-composition/M02-Q12-B05.md)。
- [x] **M02-F021-M016** `void CDirtyRegion2::Enable()` · cpp:558–563，h:80 · [review](../../reviews/m02-composition/M02-Q12-B05.md)。
- [x] **M02-F022-M001** `bool CDirtyRegion2::IsDisabled() const` · h:85 · [review](../../reviews/m02-composition/M02-Q12-B05.md)。
- [x] **M02-F022-M002** `UINT CDirtyRegion2::GetEnabledNestingCount() const` · h:87–92，仅 `DBG==1` · [review](../../reviews/m02-composition/M02-Q12-B05.md)。

<a id="dirty-region-empty-count-next"></a>

## B06 · 空性与结果计数（静态已审）
- [x] **M02-F021-M007** `bool CDirtyRegion2::IsEmpty() const` · cpp:137–151，h:97 · [review](../../reviews/m02-composition/M02-Q12-B06.md)。
- [x] **M02-F022-M003** `UINT CDirtyRegion2::GetRegionCount() const` · h:108 · [review](../../reviews/m02-composition/M02-Q12-B06.md)。

<a id="dirty-region-area-overhead-next"></a>

## B07 · 面积、合并结果与开销槽（静态已审）
- [x] **M02-F021-M001** `float RectArea(__in_ecount(1) const MilRectF* pR)` · cpp:26–29；自由函数 · [review](../../reviews/m02-composition/M02-Q12-B07.md)。
- [x] **M02-F022-M010** `CDirtyRegion2::CUnionResult::CUnionResult(float overhead, float area, MilRectF unionRect)` · h:122–125 · [review](../../reviews/m02-composition/M02-Q12-B07.md)。
- [x] **M02-F021-M010** `void CDirtyRegion2::SetOverhead(UINT i, UINT j, float value)` · cpp:217–230，h:137 · [review](../../reviews/m02-composition/M02-Q12-B07.md)。
- [x] **M02-F021-M011** `float CDirtyRegion2::GetOverhead(UINT i, UINT j) const` · cpp:236–252，h:138 · [review](../../reviews/m02-composition/M02-Q12-B07.md)。

<a id="dirty-region-union-next"></a>

## B08 · 合并计算（独占，静态已审）
- [x] **M02-F021-M009** `static CDirtyRegion2::CUnionResult CDirtyRegion2::Union(__in_ecount(1) const MilRectF* pR0, __in_ecount(1) const MilRectF* pR1)` · cpp:185–211，h:132–135；非正/NaN 开销归零 · [review](../../reviews/m02-composition/M02-F021-M009.md)。

<a id="dirty-region-update-overhead-next"></a>

## B09 · 开销刷新（静态已审）
- [x] **M02-F021-M013** `void CDirtyRegion2::UpdateOverhead(UINT regionIndex)` · cpp:430–442，h:140 · [review](../../reviews/m02-composition/M02-F021-M013.md)。

<a id="dirty-region-add-next"></a>

## B10 · 增加区域（独占，静态已审）
- [x] **M02-F021-M012** `HRESULT CDirtyRegion2::Add(__in_ecount(1) const MilRectF *pNewRegion)` · cpp:258–424，h:63；禁用、无效全表面、裁切/合并 · [review](../../reviews/m02-composition/M02-F021-M012.md)。

<a id="dirty-region-resolve-next"></a>

## B11 · 解析区域（独占，静态已审）
- [x] **M02-F021-M014** `__out_ecount(m_regionCount) const MilRectF* CDirtyRegion2::GetUninflatedDirtyRegions()` · cpp:452–540，h:102；全表面、已有缓存、合并，C_ASSERT 为编译期约束 · [review](../../reviews/m02-composition/M02-F021-M014.md)。

<a id="dirty-region-inflate-next"></a>

## B12 · 矩形扩边重载（静态已审）
- [x] **M02-F021-M003** `void InflateRectF_InPlace(__inout_ecount(1) CMilRectF* pRect, float margin)` · cpp:96–104，h:30 · [review](../../reviews/m02-composition/M02-F021-M003-M004.md)。
- [x] **M02-F021-M004** `void InflateRectF_InPlace(__inout_ecount(1) CMilRectF* pRect)` · cpp:106–109，h:28 · [review](../../reviews/m02-composition/M02-F021-M003-M004.md)。

<a id="dirty-region-frame-stats-next"></a>

## B13 · 帧统计（静态已审）
- [x] **M02-F021-M002** `static void CDirtyRegion2::UpdatePerFrameStatistics()` · cpp:46–54，h:46；媒体控制运行门 · [review](../../reviews/m02-composition/M02-F021-M002.md)。

<a id="dirty-region-destruction-next"></a>

## B14 · 析构（静态已审）
- [x] **M02-F021-M006** `CDirtyRegion2::~CDirtyRegion2()` · cpp:129–131，h:42 · [review](../../reviews/m02-composition/M02-F021-M006.md)。

**已交付：[Q12 局部静态对账](../../reviews/m02-composition/q12-static-reconciliation.md)**；不替代正式处置。

<a id="pending-evidence"></a>

## 支持与映射（未验收）

- [ ] **F021:M006 析构。** [B14](../../reviews/m02-composition/M02-F021-M006.md) 已核空本体与借用寿命；实际所有者、并发销毁、ABI 及映射待证。

- [ ] **F021:M002 帧统计。** [B13](../../reviews/m02-composition/M02-F021-M002.md) 已核门与计数窗；时基/并发、映射寿命及 ABI 待证。

- [ ] **F021:M003–M004 矩形扩边。** [B12](../../reviews/m02-composition/M02-F021-M003-M004.md) 已核原位修改与外向舍入；浮点、配置和映射待证。

- [ ] **F021:M014 解析区域。** [B11](../../reviews/m02-composition/M02-F021-M014.md) 已核回退/合并/缓存借用；计数及借用有效期、ABI 与映射待证。

- [ ] **F021:M012 增加区域。** [B10](../../reviews/m02-composition/M02-F021-M012.md) 已核退化和选择分支；浮点、阈值、诊断与候选待证。

- [ ] **F021:M013 开销刷新。** [B09](../../reviews/m02-composition/M02-F021-M013.md) 已核受影响槽；索引有效、实际更新时序和候选待证。

- [ ] **F021:M009 合并计算。** [B08](../../reviews/m02-composition/M02-F021-M009.md) 已核包围/交叠与 NaN 开销；浮点、结构返回 ABI 及映射待证。

- [ ] **B07 面积与开销槽。** [报告](../../reviews/m02-composition/M02-Q12-B07.md) 已核浮点输入及三角索引结构，调用前置、绑定与候选仍待证。

- [ ] **B06 空性与计数。** [报告](../../reviews/m02-composition/M02-Q12-B06.md) 已核源槽与解析字段差异；退化及有效期待证。

- [ ] **B05 嵌套禁用与查询。** [报告](../../reviews/m02-composition/M02-Q12-B05.md) 已核计数/诊断；失败配对、DBG 配置与映射待证。

- [ ] **F022:M008–M009 定位分配与释放。** [B04](../../reviews/m02-composition/M02-F022-M008-M009.md) 已核外供存储和堆释放；调用、选槽及配对待证。

- [ ] **F022:M004–M007 常规分配与释放。** [B03](../../reviews/m02-composition/M02-F022-M004-M007.md) 已核 private 实例及堆边；真实选槽、计量、存储配对仍待证。

- [ ] **F021:M008 区域初始化。** [B02](../../reviews/m02-composition/M02-F021-M008.md) 已核重置、空边界与别名；结果有效期、浮点及绑定待证。

- [ ] **F021:M005 构造。** [B01](../../reviews/m02-composition/M02-F021-M005.md) 已核链头与内嵌实例；首轮初始化、布局与候选映射待证。

- [ ] **编译/PCH、计量与宏。** `uce.vcxproj:66` 编译 F021；cpp:14 → `precomp.hpp:87` → `uce.h:75` → F022；h:17 `MtExtern` 对 cpp:18 `MtDefine`。h:118 的 private `DECLARE_METERHEAP_CLEAR` 来自 `shared/util/UtilLib/MemUtils.h:229–235,244`，计本类六个宏实例，注释“禁堆”不替代访问控制/展开发现。有效 Win32/x64 分支、计量和实际 ABI 待证。
- [ ] **区域状态与统计。** h:114,120–164 的常量、嵌套数据和数组/状态字段，cpp:35–36 的计数器/指针是支持项；嵌套构造另计。Initialize/Add/解析方法负责状态生产/消费；统计 Add→UpdatePerFrameStatistics→Q11 已审性能采集是已有边，实际时基及布局待证。cpp 的过时统计/Union 注释不造方法。
- [ ] **候选与依赖。** Q34/Q51 仅直接依赖，不展开。按签名核几何边界、缓冲借用和差异；无最终处置，正式门未勾、四格 NotRun、Stage3GlobalLocked。
