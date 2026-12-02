# M03/B/Q74 · RadialGradientBrush

[文件](../../inventory/m03-resources/files-003.md#L10) · [组任务](../../checklists/m03-resources/checklist-004.md#q74-expansion)。F142 实现至 676、F143 至 137。下列均属 `CMilRadialGradientBrushDuce`。

- [x] F142:M001 `~CMilRadialGradientBrushDuce()`（41 起）：生成解绑，再释放位图 brush 与专用 realizer。
- [x] F142:M002 `HRESULT GetRealizer(const BrushContext *pBrushContext, CBrushRealizer** ppBrushRealizer)`（60 起）：要求中间面才延迟创建专用 realizer、向调用方加引用，避免与即时实现共用而递归；否则委派基类。
- [x] F142:M003 `HRESULT GetBrushRealizationInternal(const BrushContext *pBrushContext, CMILBrush **ppBrushRealizationNoRef)`（110 起）：多标按上下文走中间面或渐变，单标实色，零标为空。中间面成功非空才置标志，直接渐变记录尺寸；旧渐变降为实色/空才释放资源。错误清缓存尺寸，不保证撤回此前已写输出。
- [x] F142:M004 `BOOL HasRealizationContextChanged(const BrushContext *pBrushContext) const`（243 起）：仅当前不请求且已存不是中间面，并且绝对映射或尺寸精确相等才判不变；不单验相对变换。
- [x] F142:M005 `HRESULT UpdateGradientRealization(const MilPointAndSizeD *pBrushSizingBounds, CGradientColorData *pColorData, CMILBrushRadialGradient *pGradientBrush)`（295 起）：先求点，后复制色标、写端点与焦点，再设 wrap 与插值；传错，不回滚已写实现。
- [x] F142:M006 `HRESULT RealizeGradientPoints(const MilPointAndSizeD *pBrushSizingBounds, MilPoint2F *pCenter, MilPoint2F *pRightExtent, MilPoint2F *pTopExtent, MilPoint2F *pGradientOrigin, BOOL *pfHasSeparateOriginFromCenter)`（363 起）：按动画现值求中心、半径及焦点；窄化前用精确相等决定焦点分支，再换相对坐标、组合变换。矩阵错误可留已写点；不在此钳半径。
- [x] F142:M007 `HRESULT GetIntermediateSurfaceRealization(const BrushContext *pBrushContext, CMILBrush **ppBrushRealizationNoRef)`（487 起）：3D 为断言前提，以尺寸矩形建面；空面输出空。开始帧、压 aliased、绘制后即使 DrawShape 失败也执行 Pop/EndFrame；更早压栈失败走统一接口释放，不明示 EndFrame。成功取得位图、延迟建 brush、设 Extend 及坐标变换，借出成员。
- [x] F142:M008 `void FreeRealizationResources()`（662 起）：中间标志为真才清位图、重置 dirty；不释放 brush 对象或清标志。
- [x] F143:M007 `CMilRadialGradientBrushDuce(CComposition* pComposition)`（35 起）：转基类、置 dirty；断言中间相关字段已由 CLEAR 初始化。
- [x] F143:M008 `override bool IsOfType(MIL_RESOURCE_TYPE type) const`（49 起）：本类型或基类。
- [x] F143:M009 `override bool NeedsBounds(const BrushContext *pBrushContext) const`（64 起）：相对映射、存在相对变换或要求中间面则真。
- [x] F143:M010 `override bool IsConstantOpaque()`（88 起）：委派 Q42 模板，不重计其本体。
- [x] F143:M001 `void* operator new(size_t cb)`：同堆零填充。
- [x] F143:M002 `void* operator new[](size_t cb)`：同堆数组零填充。
- [x] F143:M003 `void operator delete(void* pv)`：同堆释放。
- [x] F143:M004 `void operator delete[](void* pv)`：同堆释放数组。
- [x] F143:M005 `void* operator new(size_t cb, void* pv)`：清区间返址。
- [x] F143:M006 `void operator delete(void* pv, void*)`：定位失败匹配释放。均 F143:33 CLEAR，共享限定见 Q40。

S01/F142：PCH、计量、条件断言与坐标调试实参；S02/F143：友元、计量、声明和状态字段。复用 [Q51 M146–M148](q51-gradient-brush-members.md)，不重计。候选沿该片径向资源路径核焦点与中间面生命周期；实际等价和失败展开待证。18 本地定义、2 支持片，整类显式本体完成。正式门未勾，四格 NotRun，Stage3GlobalLocked。
