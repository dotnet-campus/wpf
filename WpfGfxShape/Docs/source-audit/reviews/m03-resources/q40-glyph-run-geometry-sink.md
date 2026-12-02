# M03/G/Q40 · GlyphRunGeometrySink 类组账

[物理 F076/F077](../../inventory/m03-resources/files-002.md#L13) · [队列](../../plans/m03-resources/queue-002.md#L11) · [组任务](../../checklists/m03-resources/checklist-002.md#q40-expansion)。证据由两片组成：既有生命周期片核 `GlyphRunGeometrySink.cpp:16–313` 与 `GlyphRunGeometrySink.h:1–147`；续片核 `.cpp:314–837` 与头内物理宏实例。

## 已交付：F076 生命周期和产物转移

- [x] F076:M001 `CGlyphRunGeometrySink::CGlyphRunGeometrySink()`（45–72）：设 S_OK、未关闭、未交付，默认 Alternate；初始化当前 figure/segment 指针、偏移和前件尺寸，几何头从 `sizeof(MilPathGeometry)` 起。计数等未显式赋值字段须结合 CLEAR。
- [x] F076:M002 `HRESULT CGlyphRunGeometrySink::Initialize()`（83–107）：分配并初始化路径头，计数置一再入数组；失败释放路径头并置空。若数组加入失败，计数在本体未回滚，而析构按该计数访问数组；须结合 DynArray 失败合同确认实际后果。
- [x] F076:M003 `HRESULT CGlyphRunGeometrySink::Create(__deref_out CGlyphRunGeometrySink **ppGeometrySink)`（118–138）：新建/AddRef/初始化，成功写输出并转移引用，失败走局部 Release；不承诺失败时预清输出槽。
- [x] F076:M004 `CGlyphRunGeometrySink::~CGlyphRunGeometrySink()`（149–171）：未关闭释放累计结构；已关闭且未交付释放连续 figures；已交付不再释放其存储。失败关闭时以实际 flag 为准，留后续职责片核对。
- [x] F076:M005 `HRESULT CGlyphRunGeometrySink::ProduceGeometry(__in MilPoint2F* pBaselineOrigin, __deref_out CMilGeometryDuce **ppGeometry)`（183–238）：拒绝第二次交付，未关闭先 Close；创建基线平移和路径对象，成功转移 figures 分配及路径引用、清 figures 指针并标记已交付。失败清局部接口，不承诺输出槽清空；路径工厂失败时的分配所有权另核。
- [x] F076:M006 `HRESULT CGlyphRunGeometrySink::ProduceGeometryData(__deref_out MilPathGeometry **ppGeometryData, OUT UINT *pSize, OUT MilFillMode::Enum *pFillRule)`（250–291）：同一单次交付/关闭前提；直接交地址、大小和 fill rule，标记已交付，虽保留内部地址，析构不再释放。失败前不改三个输出。
- [x] F076:M007 `HRESULT CGlyphRunGeometrySink::HrFindInterface(__in_ecount(1) REFIID riid, __deref_out void **ppvObject)`（302–308；F077:57–59 `override STDMETHOD` 声明）：固定 E_NOTIMPL、不写输出；不可据此认定 COM 基类 QueryInterface 整体行为或候选缺实现。

## F076 · 轮廓写入与封口（续读 314–837）

- [x] F076:M008 `void CGlyphRunGeometrySink::AddLine(D2D1_POINT_2F point)`（320–339）：状态成功才拓宽单点坐标并交给 Line 路径。
- [x] F076:M009 `void CGlyphRunGeometrySink::AddBezier(__in CONST D2D1_BEZIER_SEGMENT *bezier)`（350–377）：状态成功才拓宽三点并交给曲线段路径，指针有效为前提。
- [x] F076:M010 `void CGlyphRunGeometrySink::SetFillMode(D2D1_FILL_MODE fillMode)`（388–413）：闭合或非 Alternate/Winding 写 E_FAIL；状态成功时才改规则。
- [x] F076:M011 `void CGlyphRunGeometrySink::SetSegmentFlags(D2D1_PATH_SEGMENT vertexFlags)`（424–455）：闭合或无段写 E_FAIL；以相应 FORCE 位为零求 gap/smooth，变化时先结束旧段再存新值，不能按枚举名称推断方向。
- [x] F076:M012 `void CGlyphRunGeometrySink::BeginFigure(D2D1_POINT_2F startPoint, D2D1_FIGURE_BEGIN figureBegin)`（467–507）：拒绝闭合、嵌套；初始化 figure/反向尺寸/起点并追加。分配后直接解引用，数组 Add 后无条件增加独立计数，失败路径余额待证。
- [x] F076:M013 `void CGlyphRunGeometrySink::AddLines(__in_ecount(pointsCount) CONST D2D1_POINT_2F *points, UINT pointsCount)`（518–536）：闭合写 E_FAIL；成功后逐项派发，内层报错后循环本身不 break，后续 AddLine 不再写入。
- [x] F076:M014 `void CGlyphRunGeometrySink::AddBeziers(__in_ecount(beziersCount) CONST D2D1_BEZIER_SEGMENT *beziers, UINT beziersCount)`（547–565）：同一入口状态门，逐项派发三点段，内层状态失败后不再写入。
- [x] F076:M015 `void CGlyphRunGeometrySink::EndFigure(D2D1_FIGURE_END figureEnd)`（576–612）：拒绝闭合/无 figure；进入成功分支后先 EndSegment，但不重新检查其状态，仍更新 figure/几何摘要及游标。空 figure 时的错误和后续 Close 待证。
- [x] F076:M016 `void CGlyphRunGeometrySink::AddGenericPoly(MilPoint2D *point1, MilPoint2D *point2, MilPoint2D *point3, bool hasCurves, MilSegmentType::Enum segmentType)`（623–689）：要求当前 figure；结束旧段，按 Line/Bezier 分配并设点、类型、标志、反向尺寸。分配未显式判空；数组 Add 后计数仍增加。其他段型只断言，不是通用多段入口。
- [x] F076:M017 `void CGlyphRunGeometrySink::EndSegment()`（700–740）：无段写 E_FAIL；成功时结算标志、数量、长度和反向偏移，再清当前段。716–717 在对应段位为零时设置 figure 的 HasGaps/HasCurves，保留源码语义，消费影响待证。
- [x] F076:M018 `HRESULT CGlyphRunGeometrySink::Close()`（751–836）：已有错误跳过序列化；重复关闭写 E_FAIL；连续块分配失败记录 E_OUTOFMEMORY，尚未释放分散结构且未置 closed，析构仍走分散结构分支。成功依 figure.Count 复制并逐项释放，再发布块和大小、置 closed；本体无独立开放 figure/segment 检查。两种 Produce 仅未关闭时调 Close，不能将闭合后写错等同于第一次 Close 失败；关闭与交付次序及所有权仍待证。

## F077 · 物理宏实例

F077:34 的 CLEAR，共享 `MemUtils.h:230–235` 不重计：

- [x] F077:M001 `__allocator inline __bcount(cb) void* __cdecl operator new(size_t cb)`：同堆零填充。
- [x] F077:M002 `__allocator inline __bcount(cb) void* __cdecl operator new[](size_t cb)`：同堆零填充数组。
- [x] F077:M003 `inline void __cdecl operator delete(void* pv)`：同堆归还。
- [x] F077:M004 `inline void __cdecl operator delete[](void* pv)`：同堆归还数组。
- [x] F077:M005 `inline __bcount(cb) void* __cdecl operator new(size_t cb, __bcount(cb) void* pv)`：清零给定区间、返原址。
- [x] F077:M006 `inline void __cdecl operator delete(void* pv, void*)`：匹配定位失败释放。

F077:55 的 `DECLARE_COM_BASE`（`milcom.h:53–57`），共享基类本体不重计：

- [x] F077:M007 `STDMETHOD_(ULONG, AddRef)(void)`：返回 InternalAddRef。
- [x] F077:M008 `STDMETHOD_(ULONG, Release)(void)`：返回 InternalRelease；终结委托基类。
- [x] F077:M009 `STDMETHOD(QueryInterface)(REFIID riid, void **ppvObject)`：转交 InternalQueryInterface；不等同本类 HrFindInterface 固定 E_NOTIMPL。

## 对账与待证

- S01/F076：PCH、几何/图形/段和连续块计量（25–33）及注释；S02/F077：计量 extern、接口声明与序列化状态字段，实际布局、分配配置及 COM ABI 待证。原 WpfGfx 限域限定名无额外本类本体，未见 Q51 待挂。
- `glyphrunslave.cpp:1338` 和 `apifunc.cpp:986` 是原生创建调用；`WpfGfxShape/Code` 搜 `GlyphRunOutline|GlyphRunGeometrySink` 未命中，不判缺实现。沿 Q41/M04/M07 与实际 ABI 消费核未封口路径、分配失败余额、一次交付和图形标志解释。
- 既有 7＋本片 11 外置＋9 宏＝27 定义（本次净增 20），新增 2 支持片。整类显式本体已对账，正式门未勾，四格 NotRun，Stage3GlobalLocked。
