# M03/V/Q76 · RenderData

[物理 F146/F147](../../inventory/m03-resources/files-003.md#L14) · [组任务](../../checklists/m03-resources/checklist-004.md#q76-expansion)。首片核 `renderdata.cpp:1–131`，限 `CMilSlaveRenderData` 的更新与寿命。

- [x] F146:M001 `CMilSlaveRenderData::CMilSlaveRenderData(__in_ecount(1) CComposition* pComposition)`（33–39）：保存 composition 指针、清调度槽，不在本体增引用或建立指令。
- [x] F146:M002 `CMilSlaveRenderData::~CMilSlaveRenderData()`（41–44）：委派统一销毁，成员析构不另计。
- [x] F146:M003 `void CMilSlaveRenderData::DestroyRenderData()`（46–76）：依次撤掉资源通知、重置资源数组、删 guideline kits、按需取消调度、重置指令；不是事务撤销。
- [x] F146:M004 `HRESULT CMilSlaveRenderData::ProcessUpdate(__in_ecount(1) CMilSlaveHandleTable* pHandleTable, __in_ecount(1) const MILCMD_RENDERDATA* prd, __in_bcount_opt(cbPayload) LPCVOID pPayload, UINT cbPayload)`（79–131）：开头销毁旧流；仅 cbData>0 才要求尾长精确相等、复制指令、委派 GetHandles。成功通知；失败再销毁，不恢复旧流、不走成功通知；cbData==0 时本体不比较尾长。GetHandles 的生成本体留 Q77/F148，不在本片计。

候选沿 Q27 曾核指令消费及 `GeneratedProtocol` 更新路由验证尾长、部分附着清理与失败通知，未判等价。本片 4 手写定义、0 支持片，类及组部分；正式门未勾，四格 NotRun，Stage3GlobalLocked。

## 求界限帧与上下文切换（F146:132–456）

`Frame` 指 `CRenderDataDrawFrame`，`Bounds` 指 `CRectF<CoordinateSpace::LocalRendering>`；签名省略 SAL。

- [x] F146:M005 `static HRESULT Frame::Create(CSwRenderTargetGetBounds *pBoundsRenderTarget, CDrawingContext *pDrawingContext, int iPrevFrameStackDepth, Bounds *prcBounds, Frame *pPrev, Frame **ppNewFrame)`（154–182）：分配并建立首个引用，成功才发布。
- [x] F146:M006 `ULONG Frame::AddRef()`（184–187）：原子递增。
- [x] F146:M007 `ULONG Frame::Release()`（189–204）：原子递减，到零销毁。
- [x] F146:M008 `CSwRenderTargetGetBounds* Frame::GetBoundsRenderTargetNoRef() const`（206–209）：借用目标。
- [x] F146:M009 `CDrawingContext* Frame::GetDrawingContextNoRef() const`（211–214）：借用上下文。
- [x] F146:M010 `int Frame::GetPrevFrameStackDepth() const`（216–219）：读保存的深度。
- [x] F146:M011 `Bounds* Frame::GetBoundsPtr() const`（221–224）：借用结果槽。
- [x] F146:M012 `Frame* Frame::GetPreviousFrame() const`（226–234）：非空前帧加引用后返回。
- [x] F146:M013 `void* Frame::operator new(size_t cb)`（237）：ALLOC 同堆分配。
- [x] F146:M014 `void* Frame::operator new[](size_t cb)`（237）：同堆数组分配。
- [x] F146:M015 `void Frame::operator delete(void* pv)`（237）：同堆释放。
- [x] F146:M016 `void Frame::operator delete[](void* pv)`（237）：同堆数组释放。
- [x] F146:M017 `void* Frame::operator new(size_t cb, void* pv)`（237）：原样返址。
- [x] F146:M018 `void Frame::operator delete(void* pv, void*)`（237）：定位失败匹配释放；完整宏限定见 Q43。
- [x] F146:M019 `Frame::CRenderDataDrawFrame(CSwRenderTargetGetBounds *pBoundsRenderTarget, CDrawingContext *pDrawingContext, int iPrevFrameStackDepth, Bounds *prcBounds, Frame *pPrev)`（239–261）：持有目标和上下文引用、可选前帧引用；结果槽借用，引用计数初值零。
- [x] F146:M020 `Frame::~CRenderDataDrawFrame()`（263–268）：释放目标、上下文及前帧，不释放借用结果槽。
- [x] F146:M021 `HRESULT CMilSlaveRenderData::BeginBoundingFrame(int *piCurrentFrameStackDepth, Bounds *prcBounds, Frame **ppCurrentFrame, IDrawingContext **ppCurrentDC)`（292–348）：创建目标、上下文和帧，BeginFrame 成功才切换、深度归零；统一释放局部引用，新的借用 DC 由帧持有。
- [x] F146:M022 `HRESULT CMilSlaveRenderData::EndBoundingFrame(int *piCurrentFrameStackDepth, Frame **ppCurrentFrame, IDrawingContext **ppCurrentDC, IDrawingContext *pOriginalDC)`（362–456）：写累计边界（无序置空），结束并释放当前帧，恢复前帧或原 DC 及深度，再用临时白刷将矩形写入父上下文；临时刷统一释放。父写入错误返回时帧切换已完成。

本片新增 18 个手写定义，其中帧类 16 个，显式本体完成；RenderData 新增 2 个，仍部分。候选沿既有 Q27 绘制链核嵌套边界及引用/状态范围，未认定等价。支持及生成键未增。

## 绘制、调度与头内支持

- [x] F146:M023 `HRESULT CMilSlaveRenderData::Draw(__in_ecount(1) IDrawingContext *pIDC)`（470–1102）：按流顺序应用状态并派发，图元将静态值与可选动画交 DC，Drawing 空引用跳过。遮罩在求界限时开帧并写回边界，绘制时消费该缓存；普通 Push 更新深度，Pop 按深度选择弹状态或结束求界限帧。动态指南可请求重绘；旧效果表现为不透明度 1 的配对状态。不继续消费绘制返回 S_FALSE 后的指令，S_FALSE 统一归 S_OK；清理释放帧链，本层不把释放等同于补发 EndBoundingFrame。条件分析变量不拆键。
- [x] F146:M024 `HRESULT CMilSlaveRenderData::ScheduleRender()`（1114–1125）：委派相对调度，使用动态指南时间量及本资源调度槽。
- [x] F147:M001 `void* operator new(size_t cb)`：ALLOC 同堆分配。
- [x] F147:M002 `void* operator new[](size_t cb)`：同堆数组分配。
- [x] F147:M003 `void operator delete(void* pv)`：同堆释放。
- [x] F147:M004 `void operator delete[](void* pv)`：同堆数组释放。
- [x] F147:M005 `void* operator new(size_t cb, void* pv)`：原样返址。
- [x] F147:M006 `void operator delete(void* pv, void*)`：定位失败匹配释放；同属 CMilSlaveRenderData 的 ALLOC 物理实例，共享限定见 Q43。
- [x] F147:M007 `__override virtual bool CMilSlaveRenderData::IsOfType(MIL_RESOURCE_TYPE type) const`：仅 TYPE_RENDERDATA。
- [x] F147:M008 `DynArray<CMilSlaveResource*, TRUE> *CMilSlaveRenderData::GetResourcePtrArray()`：借出可变资源数组，不增引用。
- [x] F147:M009 `CGuidelineCollection* CMilSlaveRenderData::GetGuidelineCollection(UINT index)`：借出已建立的 kit 槽，索引由指令链保证。

S01/F146：PCH、计量、流尺寸宏及条件分析变量，至 1128/EOF；S02/F147：计量 extern、声明及指令流/两张资源表的成员，至 108/EOF。GetHandles 声明回挂 Q77/F148，当前不计。兼容性沿 Q27 的候选绘制入口核指令顺序、嵌套边界和释放，不以类型名推出等价。续片新增 11 手写定义、2 支持片；Q76 本地共 33 定义，帧类 16、RenderData 17。物理范围闭合；此片交付时 RenderData 类仍部分，现已由 [Q77/F148:M001](q77-render-data-generated.md) 补齐显式本体，生成键不计入本地 33。正式门未勾，四格 NotRun，Stage3GlobalLocked；本页不调度。
