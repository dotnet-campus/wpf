# M03/D/Q69 · PointLight

[物理 F132/F133](../../inventory/m03-resources/files-002.md#L69) · [组任务](../../checklists/m03-resources/checklist-004.md#q69-expansion)。核实现至 95、头至 70；以下均属 `CMilPointLightDuce`。

- [x] F132:M001 `~CMilPointLightDuce()`（26–29）：生成解绑。
- [x] F132:M002 `__out_ecount_opt(1) CMilTransform3DDuce *GetTransform()`（31–34）：借出可空变换，不增引用。
- [x] F132:M003 `HRESULT PreRender(__in_ecount(1) CPrerenderWalker *pPrerenderer, __in_ecount(1) CMILMatrix *pTransform)`（36–61）：实现失败即退出；取 3×3 行列式绝对值的立方根作为尺度，非零才变换到视空间并加入 walker。零尺度成功跳过，不在此拒非有限值。
- [x] F132:M004 `void ClearRealization()`（63–65）：空本体。
- [x] F132:M005 `HRESULT GetRealization(__deref_out_ecount_opt(1) CMILLightPoint **ppRealizationNoRef)`（67–93）：先置空，同步动画成功后将颜色、位置、范围和三项衰减写内嵌实现，后四项窄化 float；借出成员，不加引用。同步失败不发布。
- [x] F133:M007 `CMilPointLightDuce(__in_ecount(1) CComposition* pComposition)`（30–33）：只转交基类。
- [x] F133:M008 `override virtual bool IsOfType(MIL_RESOURCE_TYPE type) const`（45–48）：本类型或光源基类。
- [x] F133:M001 `void* operator new(size_t cb)`（28）：同堆清零分配。
- [x] F133:M002 `void* operator new[](size_t cb)`（28）：同堆清零数组分配。
- [x] F133:M003 `void operator delete(void* pv)`（28）：同堆释放。
- [x] F133:M004 `void operator delete[](void* pv)`（28）：同堆数组释放。
- [x] F133:M005 `void* operator new(size_t cb, void* pv)`（28）：清指定区间，返回原址。
- [x] F133:M006 `void operator delete(void* pv, void*)`（28）：匹配定位失败释放；完整共享宏见 Q40。

S01/F132：PCH、dxlayer、计量。S02/F133：计量 extern、友元、声明及生成/实现字段。复用 [Q51 M033–M036](q51-point-spot-lights.md)，不重审重计。候选沿该片固定载荷入口与 Q71 预遍历，未证奇异尺度、衰减及借用实现寿命等价。13 本地定义、2 支持片，显式本体完成。正式门未勾，四格 NotRun，Stage3GlobalLocked。
