# M03/V/Q62 · Visual 节点

[物理 F118/F119](../../inventory/m03-resources/files-002.md#L55) · [队列](../../plans/m03-resources/queue-002.md#L33) · [组任务](../../checklists/m03-resources/checklist-003.md#q62-expansion)。首片只核 `node.cpp:1–205`，限寿命、父节点查询、调度与脏标记。下列键均为 `CMilVisual` 成员。

- [x] F118:M001 `~CMilVisual()`（32–58）：先拆子项，再解除内容、变换、效果、裁剪和 alpha mask 的通知；删除 guideline、附加脏区及 mask wrapper，撤缓存通知并释放 scroll bag。仅有调度记录才通过 composition 取消。子项拆除和借用资源寿命接后续片。
- [x] F118:M002 `CMilVisual* GetParent()`（66–70）：返回可空父指针，不增引用、不改父子关系。
- [x] F118:M003 `HRESULT ScheduleRender()`（78–88）：借 composition 的调度器，按动态 guideline 时间量传 this 与调度槽，透传 HRESULT。
- [x] F118:M004 `void PropagateFlags(__in CMilVisual* pNode, BOOL fNeedsBoundingBoxUpdate, BOOL fDirtyForRender, BOOL fAdditionalDirtyRegion, BOOL fUpdatePreventingScroll)`（97–163）：先通知本节点监听者，再沿父链传播 bounds/subgraph-dirty；父已满足所需标记时停止。最后合并本节点标记，已脏且不可滚动才清附加脏区；滚动路径保留它。回调重入和父链稳定性待证。
- [x] F118:M005 `void MarkDirtyForPrecompute()`（171–182）：仅传播 render dirty、不要求 bounds；随后置内容已变以重建缓存。
- [x] F118:M006 `BOOL OnChanged(CMilSlaveResource *pSender, NotificationEventArgs::Flags e)`（188–205）：内容发件者才标记内容变化，但各通知均传播 bounds 与 render 脏标记；不读 flags，返回 FALSE。

候选沿 Q27/Q33 已定位的视觉与输出链后续查实；不能由已定位候选推断同一父链截断、调度或脏区消费。未计支持片、F119 或生成定义。新增 6 定义，类和组仍部分。正式门未勾，四格 NotRun，Stage3GlobalLocked。

## 监听、父子所有权与图访问（F118:206–406）

下列方法均属 `CMilVisual`：

- [x] F118:M007 `void NotifyVisualTreeListeners()`（214–231）：枚举监听集合，跳过由 M004 专门传播的父节点，其余发 `NotifyOnChanged(this)`；重入时的枚举合同待证。
- [x] F118:M008 `HRESULT SetContent(__in_ecount_opt(1) CMilSlaveResource* pContent)`（237–261）：同指针空操作；登记新内容失败不撤旧，成功才替换并传播 bounds/render 脏标记。
- [x] F118:M009 `void SetParent(__in_opt CMilVisual *pParentNode)`（268–280）：断言先断后接，父指针借用，不增引用或改子表。
- [x] F118:M010 `HRESULT InsertChildAt(__in CMilVisual *pNewChild, UINT iPosition)`（286–308）：已有父拒绝 E_INVALIDARG；插入成功才 AddRef、设父。本体不显式检查自身或祖先，不能据注释证明完整防环。
- [x] F118:M011 `HRESULT RemoveChild(__in CMilVisual *pChild)`（314–331）：未找到 E_INVALIDARG；成功先清父再释放子引用。
- [x] F118:M012 `VOID RemoveAllChildren()`（337–351）：逐非空槽清父、释放，最后清子表。
- [x] F118:M013 `override IGraphNode* GetChildAt(UINT index)`（358–368）：越界返空，否则借出槽值。
- [x] F118:M014 `override bool EnterNode()`（392–395）：委派 EnterResource；false 也须配对 Leave，沿 Q27 基类计数。
- [x] F118:M015 `override void LeaveNode()`（397–400）：委派 LeaveResource，不改结构。
- [x] F118:M016 `override bool CanEnterNode() const`（402–405）：只查询基类，不改变计数。

本片新增 10 定义、0 支持片。命令入口的父子校验和候选实际消费尚待对照，不把直接 helper 当作完整入口。累计 16 定义，类和组仍部分。

## 命令：偏移、依赖替换、裁剪与 alpha（F118:407–697）

以下均属 `CMilVisual`；`Table` 是 `__in_ecount(1) CMilSlaveHandleTable* pHandleTable`，`ConstTable` 为其 const 指针版本，pCmd 均有 `__in_ecount(1)`。

- [x] F118:M017 `HRESULT ProcessCreate(Table, const MILCMD_VISUAL_CREATE* pCmd)`（414–422）：RIP 并返回 E_UNEXPECTED，不创建节点。
- [x] F118:M018 `HRESULT ProcessSetOffset(Table, const MILCMD_VISUAL_SETOFFSET* pCmd)`（425–439）：窄化两轴为 float，委派 M019，固定 S_OK。
- [x] F118:M019 `void SetOffset(float offsetX, float offsetY)`（441–467）：精确不等才写，能滚且尚未记录时保存首次旧偏移；传播 bounds/render，但此更新不设阻止滚动的标记。最终能否滚动留预计算。
- [x] F118:M020 `HRESULT ProcessSetTransform(ConstTable, const MILCMD_VISUAL_SETTRANSFORM* pCmd)`（469–501）：空句柄可清，非法非零报 MALFORMEDPACKET；不同则先登记新变换，再撤旧赋值并传播 bounds/render，登记失败不改旧槽。
- [x] F118:M021 `HRESULT ProcessSetEffect(ConstTable, const MILCMD_VISUAL_SETEFFECT* pCmd)`（503–535）：按 TYPE_EFFECT 检查，替换和失败顺序同 M020，不在此执行效果。
- [x] F118:M022 `HRESULT ProcessSetCacheMode(ConstTable, const MILCMD_VISUAL_SETCACHEMODE* pCmd)`（537–587）：先校验可空 CacheMode，缺 wrapper 时创建并登记；不同模式设置成功才标重算。子清理先释放创建引用，失败或 wrapper 无缓存时撤通知；不把此路径视作恢复旧缓存，失败后的引用/消费需沿 Q04/Q05 核实。
- [x] F118:M023 `HRESULT ProcessSetScrollableAreaClip(Table, const MILCMD_VISUAL_SETSCROLLABLEAREACLIP* pCmd)`（589–636）：将 XYWH 转 float LTRB；禁用且已有 bag 时释放并标脏，启用仅在非 infinite 且 well-ordered 时分配/更新，分配失败传出；无效矩形留原状态、S_OK。
- [x] F118:M024 `HRESULT ProcessSetClip(Table, const MILCMD_VISUAL_SETCLIP* pCmd)`（638–661）：可空 Geometry，非法非零报 MALFORMEDPACKET；合法委派 M025。
- [x] F118:M025 `HRESULT SetClip(__in_ecount_opt(1) CMilGeometryDuce *pClip)`（663–683）：不同才先登记新、后撤旧并标脏，登记失败不改旧槽。
- [x] F118:M026 `HRESULT ProcessSetAlpha(Table, const MILCMD_VISUAL_SETALPHA* pCmd)`（685–696）：直接赋值、不检查变化或钳值，传播 render 而非 bounds，S_OK。

本片新增 10 定义、0 支持片，Q62 累计 26 定义；类和组仍部分。候选实际状态提交、失败恢复和滚动消费仍待证。

## 渲染选项、内容、遮罩与子项命令（F118:698–944）

沿用上片 `Table`、`ConstTable` 与 `pCmd` 注解。

- [x] F118:M027 `HRESULT ProcessSetRenderOptions(Table, const MILCMD_VISUAL_SETRENDEROPTIONS* pCmd)`（698–717）：复制 flags、edge/compositing、缩放、ClearType、文本渲染及 hinting；断言 flags 无丢失，不在本体拒绝枚举，标 render dirty 而非 bounds。
- [x] F118:M028 `HRESULT ProcessSetContent(ConstTable, const MILCMD_VISUAL_SETCONTENT* pCmd)`（719–754）：空句柄可清；非零先查 RenderData，未命中再查 Drawing，两者皆未中报 MALFORMEDPACKET，合法委派 M008 的登记后替换。
- [x] F118:M029 `HRESULT ProcessSetAlphaMask(Table, const MILCMD_VISUAL_SETALPHAMASK* pCmd)`（757–803）：先查可空 Brush，非法非零直接退出；需要时建 wrapper，变更才登记新、撤旧、更新并标 render dirty。创建/登记失败或目标为空走子清理删除 wrapper；不能据此保证失败保留旧遮罩或通知余额。
- [x] F118:M030 `HRESULT ProcessRemoveAllChildren(ConstTable, const MILCMD_VISUAL_REMOVEALLCHILDREN* pCmd)`（805–815）：调用 M012 然后无条件传播 bounds/render，固定 S_OK。
- [x] F118:M031 `HRESULT ProcessRemoveChild(ConstTable, const MILCMD_VISUAL_REMOVECHILD* pCmd)`（817–856）：须解析 TYPE_VISUAL；未全脏时先加入该节点旧边界，再尝试从子表移除。移除失败不回滚可能已加的脏区；成功只另传播 bounds，不禁止加速滚动。
- [x] F118:M032 `HRESULT AddAdditionalDirtyRects(__in_ecount(1) MilRectF const *pRegion)`（868–914）：按需建数组；达阈值后合并到首项并置超限，后续直接合并不重复传播。未超限插入成功才传播附加脏区，保持可滚动；分配/追加失败传出。
- [x] F118:M033 `HRESULT ProcessInsertChildAt(ConstTable, const MILCMD_VISUAL_INSERTCHILDAT* pCmd)`（916–942）：校验 TYPE_VISUAL 后委派 M010，成功才先标本节点 bounds、再标子项 render；不把句柄检查当作祖先环校验。

本片新增 7 定义、0 支持片，Q62 累计 33 定义；类和组仍部分。候选需分别追内容类型回退、移除失败后附加脏区及遮罩引用；暂不判等价。

## 指南、滚动脏区、绘制和缓存（F118:945–1323，EOF）

- [x] F118:M034 `HRESULT ProcessSetGuidelineCollection(Table, const MILCMD_VISUAL_SETGUIDELINECOLLECTION* pCmd, __in_bcount(cbPayload) LPCVOID pcvPayload, UINT cbPayload)`（945–991）：要求 float 载荷恰等于两轴项数，不合则保留旧集合；长度合格先删旧，非空创建静态集合，畸形指南映射为 MALFORMEDPACKET，创建失败不恢复旧集合；仅成功标脏。不与 Q43 的 DOUBLE 动态指南合同混计。
- [x] F118:M035 `HRESULT CollectAdditionalDirtyRegion(__in_ecount(1) CDirtyRegion2 *pDirtyRegion, __in_ecount(1) const CMatrix<CoordinateSpace::LocalRendering,CoordinateSpace::PageInPixels> *pWorldTransform, int scrollX, int scrollY, CRectF<CoordinateSpace::PageInPixels> clipRect, __in_ecount_opt(1) const CRectF<CoordinateSpace::PageInPixels> *pWorldClip)`（994–1050）：保守变换，按可选 world clip 相交后追加旧区域；有滚动时平移，再与 clipRect 相交后按需追加。Add 失败传出，已收区域不回滚；无论成败均删附加数组并清超限标志。
- [x] F118:M036 `BOOL HasEffects()`（1057–1090）：窄化 alpha，低于一且不近一、或有 alpha mask/clip/effect 即真；负 alpha 可触发，不校验范围。前后序调用间效果状态须稳定。
- [x] F118:M037 `void TransformAndSnapScrollableRect(__in CMatrix<CoordinateSpace::LocalRendering,CoordinateSpace::PageInPixels> *pTransform, __in_opt CMilRectF *pClip, __in CRectF<CoordinateSpace::LocalRendering> *pRectIn, __out CRectF<CoordinateSpace::PageInPixels> *pRectOut)`（1095–1122）：保守变换，可选页空间交集，左上向上、右下向下取整；若顺序失效置空。
- [x] F118:M038 `HRESULT TransformAndSnapOffset(__in CMatrix<CoordinateSpace::LocalRendering,CoordinateSpace::PageInPixels> *pTransform, __inout MilPoint2F *pOffset, bool fReturnToLocalSpace)`（1126–1159）：原地变换并逐轴 floor，可选逆回局部；逆不可得返回 E_UNEXPECTED，仍留下已取整页空间值。
- [x] F118:M039 `HRESULT GetContentBounds(__in_ecount(1) CContentBounder *pContentBounder, __out_ecount(1) CMilRectF *prcBounds)`（1170–1180）：委派 bounder，透传 HRESULT，不特判空内容。
- [x] F118:M040 `HRESULT RenderContent(__in_ecount(1) CDrawingContext* pDrawingContext)`（1190–1222）：按 RenderData/Drawing 虚调 Draw、传错；空内容成功无操作，未知类型仅断言。
- [x] F118:M041 `__out_ecount_opt(1) CMilBrushDuce* GetAlphaMask()`（1233–1237）：经 wrapper 借出 mask，无 wrapper 返空。
- [x] F118:M042 `__out_ecount_opt(1) CMilVisualCacheSet* GetCacheSet()`（1248–1252）：借出可空 cache set。
- [x] F118:M043 `HRESULT RegisterCache(__in_opt CMilBitmapCacheDuce *pCacheMode)`（1262–1288）：按需创建/登记 cache set，再 AddCache；清理释放创建引用，登记或追加失败不在本体回滚字段。失败余额待证。
- [x] F118:M044 `void UnRegisterCache(__in_opt CMilBitmapCacheDuce *pCacheMode)`（1298–1320）：断言已登记，移除后 DBG 核成功；无剩余项才撤 set 通知。

本片 11 定义，F118 累计 44 定义；未交付 F119 或支持片。候选沿 Q43、Q04 和绘制链比对静态指南、奇异逆变换、脏区失败清理与缓存状态，不以同名判等价。类和组仍部分。

## F119 内联、分配与文件支持（node.h:1–450）

- [x] F119:M001 `void* operator new(size_t cb)`（80）：CLEAR 同堆零填充。
- [x] F119:M002 `void* operator new[](size_t cb)`（80）：同堆零填充数组。
- [x] F119:M003 `void operator delete(void* pv)`（80）：同堆释放。
- [x] F119:M004 `void operator delete[](void* pv)`（80）：同堆数组释放。
- [x] F119:M005 `void* operator new(size_t cb, void* pv)`（80）：清指定区间返原址。
- [x] F119:M006 `void operator delete(void* pv, void*)`（80）：定位失败匹配释放；共享签名见 Q40。
- [x] F119:M007 `CMilVisual(__in_ecount(1) CComposition* pComposition)`（82–91）：存 composition 指针，不在本体加引用；清调度记录、alpha 置一；`DBG==1` 另清 dirty-region 计数，同一定义不拆键。
- [x] F119:M008 `__override virtual bool IsOfType(MIL_RESOURCE_TYPE type) const`（97–100）：仅匹配 TYPE_VISUAL。
- [x] F119:M009 `__out_ecount(1) const CMilRectF &GetBounds() const`（107–110）：借出缓存边界，不重算。
- [x] F119:M010 `override UINT GetChildrenCount() const`（207）：读子表项数并转 UINT，不逐项检查。
- [x] F119:M011 `const CMilRectF& GetOuterBounds() const`（227）：借出同一边界；约定调用前已预计算，不在本体变换/裁剪。
- [x] F119:M012 `bool CanBeScrolled() const`（298–303）：有滚动属性且无非 offset 变化才真；不证明预计算最终接受。
- [x] F119:M013 `CPtrArray<CMilVisual>& GetChildren()`（305）：借出可修改数组，本体不维护父链或引用。
- [x] F119:M014 `bool HasScrollableArea() const`（332–335）：仅判 scroll bag 非空，不验证 clip。

- S01/F118：PCH、计量、外置定义间注释及条件断言；路径已核至 1323/EOF，原 44 键不重计。S02/F119：计量 extern、前置声明、友元、命令与 helper 声明、位宽宏及静态断言、纯数据 ScrollableAreaPropertyBag、位域和 DBG 成员。F119:127 的 `ProcessCreate` 与 F118:M017 配对，声明为 static；包派发及调用不算本类新定义。
- WpfGfx 限域搜 `CMilVisual::` 仅见本组本体及外部调用（如 precompctx/drawingcontext），无 Q51 回挂。候选仍沿已有视觉更新与预计算链核父子关系、效果、滚动及失败后的状态差异，不从读取头文件推断实际 ABI/绑定。
- 本片新增 14 定义、2 支持片；Q62 共 58 定义，`CMilVisual` 显式本体完成。正式门未勾，四格 NotRun，Stage3GlobalLocked；续接原队列 Q63。
