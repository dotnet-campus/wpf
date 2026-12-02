# M03/D/Q63 · OrthographicCamera

[物理](../../inventory/m03-resources/files-002.md#L57) · [任务](../../checklists/m03-resources/checklist-003.md#q63-expansion)。F120 至 261、F121 至 88；以下均属 `CMilOrthographicCameraDuce`（省略部分 SAL）。

- [x] F120:M001 `~CMilOrthographicCameraDuce()`（27 起）：调用生成解绑。
- [x] F120:M002 `HRESULT GetProjectionTransform(const double aspectRatio, const float flNearPlaneDistance, const float flFarPlaneDistance, CMILMatrix *pProjectionMatrixOut) const`（46 起）：高度=width/aspect，窄化宽高，以传入面构右手正交矩阵；不自行检查宽高、aspect 或面。
- [x] F120:M003 `HRESULT GetViewTransform(CMILMatrix *pViewMatrixOut) const`（92 起）：以 position、position+look、up 构右手 view，再前置相机变换的逆；错误返回时输出已经写入 view 基矩阵，布局/退化向量待证。
- [x] F120:M004 `HRESULT EnsureClippingPlaneDistance(float &flNearPlane, float &flFarPlane) const`（124–237）：断言近不远于远；过窄先按两面模长扩大，再按浮点/24 位深度精度取较大扩量。DIRECTXMATH 另外处理中点附近最小间距，以 nextafter 与固定增量取外侧值；仍为一个身体，不重复计条件分支。
- [x] F120:M005 `HRESULT ApplyToContextState(CContextState *pCtxState, const float flViewportWidth, const float flViewportHeight, const bool fUseComputedPlanes, const float flComputedNearPlane, const float flComputedFarPlane, bool &fRenderRequiredOut) const`（239–260）：将资源近远面窄化后连同计算面参数交基类，原样传错。
- [x] F121:M007 `CMilOrthographicCameraDuce(CComposition* pComposition)`（30–33）：仅转交 ProjectionCamera 基类。
- [x] F121:M008 `override virtual bool IsOfType(MIL_RESOURCE_TYPE type) const`（39–42）：本类或基类。
- [x] F121:M009 `override virtual HRESULT SynchronizeAnimations()`（71–74）：直接委派生成动画同步。
- [x] F121:M001 `void* operator new(size_t cb)`（28）：同堆零填充。
- [x] F121:M002 `void* operator new[](size_t cb)`（28）：同堆数组零填充。
- [x] F121:M003 `void operator delete(void* pv)`（28）：同堆释放。
- [x] F121:M004 `void operator delete[](void* pv)`（28）：同堆数组释放。
- [x] F121:M005 `void* operator new(size_t cb, void* pv)`（28）：清调用方区间返原址。
- [x] F121:M006 `void operator delete(void* pv, void*)`（28）：匹配定位失败释放；完整 CLEAR 限定见 Q40。

S01/F120：PCH、cfenv、计量、dxlayer 及 DIRECTXMATH 条件；S02/F121：声明、友元、计量 extern 及生成字段。复用 [Q51/F097:M015–M018](q51-camera-members.md)，不重审重计。候选沿该片相机更新及 Q72 投影链，对照零宽高、同面、奇异变换及实际 DIRECTXMATH 配置；映射不由状态入口推定。14 本地定义、2 支持片，类显式本体完成。正式门未勾，四格 NotRun，Stage3GlobalLocked。
