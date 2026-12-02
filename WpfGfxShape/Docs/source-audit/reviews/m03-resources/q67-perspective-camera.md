# M03/D/Q67 · PerspectiveCamera

[物理 F128/F129](../../inventory/m03-resources/files-002.md#L65) · [组任务](../../checklists/m03-resources/checklist-004.md#q67-expansion)。核 F128 至 280、F129 至 97，以下均属 `CMilPerspectiveCameraDuce`，部分 SAL 从略。

- [x] F128:M001 `~CMilPerspectiveCameraDuce()`（26–29）：调用生成解绑。
- [x] F128:M002 `HRESULT GetProjectionTransform(const double aspectRatio, const float flNearPlaneDistance, const float flFarPlaneDistance, CMILMatrix *pProjectionMatrixOut) const`（49–90）：按水平视场角构矩阵，使用调用方裁剪面；无除零或有限值守卫，本体固定 S_OK。
- [x] F128:M003 `HRESULT GetViewTransform(CMILMatrix *pViewMatrixOut) const`（111–128）：以 eye、eye+look、up 构右手视图，再前置相机逆变换；失败不回滚已写视图。
- [x] F128:M004 `HRESULT EnsureClippingPlaneDistance(float &flNearPlane, float &flFarPlane) const`（144–206）：先保证比例，再按 24 位深度容差重算并与该次扩宽后的原范围取外包；反向比较使 NaN 新结果回退到对应原值，不确保原输入有限。
- [x] F128:M005 `HRESULT ApplyToContextState(CContextState *pCtxState, const float flViewportWidth, const float flViewportHeight, const bool fUseComputedPlanes, const float flComputedNearPlane, const float flComputedFarPlane, bool &fRenderRequiredOut) const`（208–242）：负资源近面成功且不绘制，不进入基类；否则将资源面及计算面交基类，传错。
- [x] F128:M006 `void EnsureMinIntervalRatio(float &flStart, float &flEnd, float ratioRoot)`（256–279，static）：非负有序及 ratioRoot>1 为断言前提；零区间把末值置一，否则必要时围绕几何均值扩至平方比例，未保护乘积溢出。
- [x] F129:M007 `CMilPerspectiveCameraDuce(CComposition* pComposition)`（30–33）：仅转交投影相机基类。
- [x] F129:M008 `override virtual bool IsOfType(MIL_RESOURCE_TYPE type) const`（39–42）：本类或基类。
- [x] F129:M009 `override virtual HRESULT SynchronizeAnimations()`（71 附近）：委派已审生成同步并透传 HRESULT。
- [x] F129:M001 `void* operator new(size_t cb)`（28）：同堆零填充。
- [x] F129:M002 `void* operator new[](size_t cb)`（28）：同堆零填充数组。
- [x] F129:M003 `void operator delete(void* pv)`（28）：同堆释放。
- [x] F129:M004 `void operator delete[](void* pv)`（28）：同堆数组释放。
- [x] F129:M005 `void* operator new(size_t cb, void* pv)`（28）：清区间并返原址。
- [x] F129:M006 `void operator delete(void* pv, void*)`（28）：匹配定位失败释放；完整限定见 Q40。

S01/F128：PCH、dxlayer 与计量；S02/F129：计量 extern、友元、声明与数据字段。回接 [Q51 M011–M014](q51-camera-members.md)，不重审重计。候选沿该片及 Q72 核水平 FOV、裁剪、非有限输入和实际矩阵消费者；不从包更新推定等价。15 本地定义、2 支持片，显式本体完成。正式门未勾，四格 NotRun，Stage3GlobalLocked。
