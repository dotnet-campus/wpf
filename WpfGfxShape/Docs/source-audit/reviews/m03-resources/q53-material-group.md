# M03/D/Q53 · MaterialGroup

[物理](../../inventory/m03-resources/files-002.md#L37) · [任务](../../checklists/m03-resources/checklist-003.md#q53-expansion)。核 F100 至 158、F101 至 80。以下方法均属 `CMilMaterialGroupDuce`。

- [x] F100:M001 `~CMilMaterialGroupDuce()`（25–28）：调用生成解绑，不重计。
- [x] F100:M002 `override bool ShouldRender()`（39–61）：进入访问保护后按序问子项，首个 true 停止，循环或空集返回 false；统一 LeaveResource，配对原合同见 Q27。
- [x] F100:M003 `override HRESULT Realize(__inout_ecount(1) CMILMesh3D *pMesh3D, __in_ecount(1) CDrawingContext *pDrawingContext, __in_ecount(1) CContextState *pContextState, __in_ecount(1) const BrushContext *pBrushContext, __deref_out_ecount_opt(1) CMILShader **ppShader)`（74–88）：断言不应进入并返回 E_UNEXPECTED，不写输出；应先扁平化。
- [x] F100:M004 `override HRESULT Flatten(__inout_ecount(1) DynArray<CMilMaterialDuce *> *pMaterialList, __inout_ecount(1) bool *pfDiffuseMaterialFound, __inout_ecount(1) bool *pfSpecularMaterialFound, __out_ecount(1) float *pflFirstSpecularPower, __out_ecount(1) MilColorF *pFirstAmbientColor, __out_ecount(1) MilColorF *pFirstDiffuseColor, __out_ecount(1) MilColorF *pFirstSpecularColor)`（100–156）：断言可进入，按数组顺序只展开 ShouldRender 为真的子项，共用累积结果；失败不回滚既有输出，统一 LeaveResource。DBG 查至少一个可渲染项；本体不把 EnterResource 的布尔返回用作运行分支。
- [x] F101:M007 `CMilMaterialGroupDuce(__in_ecount(1) CComposition* pComposition, __in_ecount(1) CMilSlaveHandleTable *pHTable)`（30–36）：转交两基类，无本地额外写入。
- [x] F101:M008 `override virtual bool IsOfType(MIL_RESOURCE_TYPE type) const`（62–65）：本类型或材质基类。
- [x] F101:M001 `void* operator new(size_t cb)`：同堆零填充。
- [x] F101:M002 `void* operator new[](size_t cb)`：同堆零填充数组。
- [x] F101:M003 `void operator delete(void* pv)`：同堆释放。
- [x] F101:M004 `void operator delete[](void* pv)`：同堆数组释放。
- [x] F101:M005 `void* operator new(size_t cb, void* pv)`：清给定区间并返原址。
- [x] F101:M006 `void operator delete(void* pv, void*)`：匹配定位失败释放。六实例均 F101:28 CLEAR，共享限定见 Q40。

S01/F100：PCH、计量；S02/F101：计量 extern、声明、数据字段。F101:67–76 复用 [Q51/F097:M047–M050](q51-model-mesh-material-group.md)，不重审、不重计。候选入口沿该片 `Generated3DResources.cs`；包消费不证明遍历顺序、首次材质值、循环边界或失败后输出等价，实际链待证。12 本地定义、2 支持片，整类显式本体完成。正式门未勾，四格 NotRun，Stage3GlobalLocked。
