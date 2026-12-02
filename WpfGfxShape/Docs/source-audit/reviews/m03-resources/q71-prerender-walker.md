# M03/D/Q71 · PrerenderWalker

[物理 F136/F137](../../inventory/m03-resources/files-002.md#L73) · [任务](../../checklists/m03-resources/checklist-004.md#q71-expansion)。F136 核至 215、F137 至 89；以下均属 `CPrerenderWalker`。

- [x] F136:M001 `CPrerenderWalker()`（53–57）：深度设空区间哨兵 +FLT_MAX/-FLT_MAX。
- [x] F136:M002 `HRESULT RenderLightsAndPossiblyComputeDepthSpan(__in_ecount(1) CMilModel3DDuce *pRoot, __in_ecount_opt(1) const CMILMatrix* pWorldTransform, __in_ecount(1) const CMILMatrix &viewTransform, __in_ecount(1) CMILLightData *pLightData, bool fComputeDepthSpan)`（75–102）：借用光照集合，清栈，压 view 及可选 world；两次初始 Push 不检查返回，Walk 则传错。不重置深度或回滚累计光照；已见 `Prerender3DContext.cpp:157–169` 每次建局部 walker 后调用。
- [x] F136:M003 `HRESULT PreSubgraph(__in_ecount(1) CMilModel3DDuce *pModel, __out_ecount(1) bool *pfVisitChildren)`（117–153）：先写 true，取/压可选局部矩阵，按开关累深度，再以栈顶调用模型 PreRender。首错退出，不本地弹已压变换；Q61 不在失败时补后序。
- [x] F136:M004 `HRESULT AddDepthSpan(__in_ecount(1) CMilModel3DDuce *pModel)`（165–192）：给模型空区间和栈顶矩阵，成功以比较合入两端；模型失败不提交该局部区间。不在此裁成正深度或过滤非有限值。
- [x] F136:M005 `HRESULT PostSubgraph(__in_ecount(1) CMilModel3DDuce *pModel)`（205–214）：按当前 GetTransform 是否非空弹栈，固定 S_OK，依赖前后变换状态稳定及成功遍历。
- [x] F137:M007 `const float *GetSpan() const`（39–42）：借出两端数组，不复制。
- [x] F137:M008 `void AddLight(__in_ecount(1) const CMILLightAmbient *pLight)`（44–47）：转交 AddAmbientLight。
- [x] F137:M009 `void AddLight(__in_ecount(1) CMILLightDirectional *pLight)`（49–52）：转交 AddDirectionalLight。
- [x] F137:M010 `void AddLight(__in_ecount(1) CMILLightPoint *pLight)`（54–57）：转交 AddPointLight。
- [x] F137:M011 `void AddLight(__in_ecount(1) CMILLightSpot *pLight)`（59–62）：转交 AddSpotLight。四者依赖入口绑定集合，不在本层接管灯引用。
- [x] F137:M001 `void* operator new(size_t cb)`（27）：ALLOC 同堆分配、不清零。
- [x] F137:M002 `void* operator new[](size_t cb)`（27）：同堆数组分配。
- [x] F137:M003 `void operator delete(void* pv)`（27）：同堆释放。
- [x] F137:M004 `void operator delete[](void* pv)`（27）：同堆数组释放。
- [x] F137:M005 `void* operator new(size_t cb, void* pv)`（27）：原样返址。
- [x] F137:M006 `void operator delete(void* pv, void*)`（27）：定位失败匹配释放；共享限定见 Q43。

S01/F136：PCH、计量、NULL_HANDLE；S02/F137：计量 extern、接口声明、栈/游标成员，不计其共享本体。无 Q51 生成回挂；候选沿 Q69 灯资源与 Q38 模型更新对照，不能由依赖状态证明预遍历、失败与深度累积等价。16 手写定义、2 支持片，显式本体完成；正式门未勾，四格 NotRun，Stage3GlobalLocked。
