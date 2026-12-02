# M03/B/Q49 · LinearGradientBrush

[物理 F093/F094](../../inventory/m03-resources/files-002.md#L30) · [队列](../../plans/m03-resources/queue-002.md#L20) · [任务](../../checklists/m03-resources/checklist-003.md#q49-expansion)。执行定义见 `lineargradient.cpp:41–303`、`lineargradient.h:33–110`。

- [x] F093:M001 `CMilLinearGradientBrushDuce::~CMilLinearGradientBrushDuce()`（41 起）：生成解绑，不重计。
- [x] F093:M002 `HRESULT CMilLinearGradientBrushDuce::GetBrushRealizationInternal(__in_ecount(1) const BrushContext *pBrushContext, __deref_inout_ecount_opt(1) CMILBrush **ppBrushRealizationNoRef)`（56 起）：沿 Q42 取实际色标；多标返成员渐变、单标返成员实色、无标置空；渐变退化后释放旧渐变资源，若释放失败输出可能已切换。成功缓存 sizing bounds，失败清 bounds；返回借用，无额外引用。
- [x] F093:M003 `HRESULT CMilLinearGradientBrushDuce::GetLinearGradientRealization(__in_ecount(1) const MilPointAndSizeD *pBrushSizingBounds, __in_ecount(1) CGradientColorData *pColorData, __inout_ecount(1) CMILBrushLinearGradient *pLinearGradientRealization)`（146 起）：依次求点、复制色标、设端点、wrap 和插值；失败透传，不回滚已写成员。
- [x] F093:M004 `HRESULT CMilLinearGradientBrushDuce::RealizeGradientPoints(__in_ecount(1) const MilPointAndSizeD *pBrushSizingBounds, __out_ecount(1) MilPoint2F *pStartPoint, __out_ecount(1) MilPoint2F *pEndPoint, __out_ecount(1) MilPoint2F *pDirectionPoint)`（209 起）：按动画现值取端点并窄化，必要时按 bounds 绝对化，构造垂线方向点，再施相对/绝对合成变换。矩阵失败可留已写点，不在本体拒绝重合端点。
- [x] F094:M007 `CMilLinearGradientBrushDuce(__in_ecount(1) CComposition* pComposition)`（35–38）：转交基类。
- [x] F094:M008 `override bool IsOfType(MIL_RESOURCE_TYPE type) const`（44–47）：本类或基类。
- [x] F094:M009 `override bool NeedsBounds(__in_ecount(1) const BrushContext *pBrushContext) const`（49–57）：相对 mapping 或相对 transform 才要求 bounds，不读上下文。
- [x] F094:M010 `override bool IsConstantOpaque()`（74–77）：委派 Q42 模板，不重计模板。
- [x] F094:M011 `override BOOL HasRealizationContextChanged(__in_ecount(1) const BrushContext *pBrushContext) const`（79–98）：有相对依赖且 sizing bounds 精确不等才真。
- [x] F094:M001 `void* operator new(size_t cb)`：同堆零填充。
- [x] F094:M002 `void* operator new[](size_t cb)`：同堆零填充数组。
- [x] F094:M003 `void operator delete(void* pv)`：同堆释放。
- [x] F094:M004 `void operator delete[](void* pv)`：同堆数组释放。
- [x] F094:M005 `void* operator new(size_t cb, void* pv)`：清调用方区间返原址。
- [x] F094:M006 `void operator delete(void* pv, void*)`：定位失败匹配释放。六实例均 F094:33 CLEAR，完整共用签名见 Q40。

S01/F093：PCH、两项计量；S02/F094：计量 extern、声明、内嵌成员和生成数据占位，布局归 Q20。类限定名搜索另有 Q51/F097 `marshal_generated.cpp:5629 ProcessUpdate、5801 RegisterNotifiers、5817 UnRegisterNotifiers`，不计。复用 Q42 候选 `GeneratedBrushResources.cs:161`，沿实际消费者对照色标退化、动画、非均匀变换、失败和缓存；不判等价或缺实现。

4 外置＋5 内联＋6 宏＝15 定义、2 支持片，整类部分。正式门未勾，四格 NotRun，Stage3GlobalLocked。
