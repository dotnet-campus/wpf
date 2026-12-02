# M03/D/Q60 · ModelRenderWalker

[队列](../../plans/m03-resources/queue-002.md#L31) · [组任务](../../checklists/m03-resources/checklist-003.md#q60-expansion)。F114 本片核 `modelrenderwalker.cpp:1–113`，仅入口和前序派发，键此前未分配。

- [x] F114:M001 `CModelRenderWalker::CModelRenderWalker(__inout_ecount(1) CDrawingContext *pRC)`（30–37）：保存绘制上下文指针，当前 context state、target 和尺寸置空/零；本体不加引用。
- [x] F114:M002 `HRESULT CModelRenderWalker::RenderModels(__in_ecount(1) CMilModel3DDuce *pRoot, __in_ecount(1) IRenderTargetInternal* pRenderTarget, __in_ecount(1) CContextState *pCtxState, float viewportWidth, float viewportHeight)`（51–78）：保存借用状态和目标，清变换栈，再压 WorldTransform3D、调用 iterator。压栈失败不进入遍历；遍历失败透传。统一清状态与目标指针，不在清理弹栈；下一入口才清旧栈，失败恢复须结合 Q61。
- [x] F114:M003 `HRESULT CModelRenderWalker::PreSubgraph(__in_ecount(1) CMilModel3DDuce *pModel, __out_ecount(1) bool *pfVisitChildren)`（93–112）：先写 true，再虚调 Render；失败透传，输出 true 不意味 iterator 会继续。本方法不恢复模型状态；[Q59](q59-model3d-group.md) 的有变换压栈及 `PostRender` 配对由调用链验证。

候选沿 Q38/Q59 的模型资源状态入口定位，未证明同一前后序遍历、失败状态和设备消费。
## 几何、材质和后序（F114:114–463）

- [x] F114:M004 `HRESULT CModelRenderWalker::RenderGeometryModel3D(__in_ecount(1) CMilGeometryModel3DDuce *pModel)`（123–208）：无几何、无可用材质或实现成功为空则跳过。成功压局部变换才设恢复标志；普通绘制背面先于正面，求界限直接 DrawMesh3D，不实现材质。统一按标志弹栈恢复 WorldTransform3D，释放取得的 mesh 引用。
- [x] F114:M005 `HRESULT CModelRenderWalker::ProcessMaterialAndRender(__in_ecount(1) CMilMaterialDuce *pMaterial, __in_ecount(1) CMILMesh3D *pMesh3D, bool fFlipCullMode)`（220–309）：空或不可渲染跳过；扁平化后以首个 diffuse/specular 属性设光照，绕序取当前模式、负 world 行列式和背面三项异或，并按背面标志反射法线、令颜色缓存失效。清理恢复 cull，未在本体回滚 LightData 或颜色缓存。
- [x] F114:M006 `HRESULT CModelRenderWalker::RealizeMaterialAndRender(__in_ecount(1) const DynArray<CMilMaterialDuce *> *pMaterialList, __in_ecount(1) CMILMesh3D *pMesh3D)`（322–443）：空 clip 或不可见成功跳过；计算采样态并借用 brush context，将插值改为 anisotropic 后按序实现、绘制。每项在成功或失败路径均释放非空 shader 的 brush 实现和引用；首错终止，统一恢复插值。未证明投影辅助函数的整份上下文恢复。
- [x] F114:M007 `HRESULT CModelRenderWalker::PostSubgraph(__in_ecount(1) CMilModel3DDuce *pModel)`（457–462）：虚调 PostRender 后固定 S_OK；失败遍历是否到达本回调由 Q61 决定。

## F115 内联、分配与支持

- [x] F115:M007 `HRESULT CModelRenderWalker::PushTransform(__in_ecount(1) const CMILMatrix *pTransform)`（39–49）：压栈成功才更新 world，失败透传。
- [x] F115:M008 `void CModelRenderWalker::PopTransform()`（51–55）：弹出并以新栈顶更新 world；栈和上下文有效是前提。
- [x] F115:M001 `void* operator new(size_t cb)`（27）：ALLOC 同堆分配，不保证清零。
- [x] F115:M002 `void* operator new[](size_t cb)`（27）：同堆数组分配，不保证清零。
- [x] F115:M003 `void operator delete(void* pv)`（27）：同堆释放。
- [x] F115:M004 `void operator delete[](void* pv)`（27）：同堆数组释放。
- [x] F115:M005 `void* operator new(size_t cb, void* pv)`（27）：原样返地址，不清零。
- [x] F115:M006 `void operator delete(void* pv, void*)`（27）：定位构造失败匹配释放；共享限定见 Q43 的 ALLOC。

S01/F114：PCH、计量、NULL_HANDLE 定义和注释；S02/F115：计量 extern、接口声明及状态字段。与 Q51 的模型依赖更新分属不同类型，不新增生成键。沿 Q61 核失败后序与栈余额，候选实际混合、绕序、设备与 ABI 待证。局部续片新增 12 定义、2 支持片；全组 15 定义，整类显式本体完成。正式门未勾，四格 NotRun，Stage3GlobalLocked。
