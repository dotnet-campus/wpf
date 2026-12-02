# M03/D/Q55 · MatrixCamera

[物理](../../inventory/m03-resources/files-002.md#L41) · [任务](../../checklists/m03-resources/checklist-003.md#q55-expansion)。核 `matrixcamera.cpp:15–88`、`.h:19–79`，方法属 `CMilMatrixCameraDuce`。

- [x] F104:M001 `~CMilMatrixCameraDuce()`（25–28）：调用已审生成解绑。
- [x] F104:M002 `HRESULT ApplyToContextState(__inout_ecount(1) CContextState *pCtxState, const float flViewportWidth, const float flViewportHeight, const bool fUseComputedPlanes, const float flComputedNearPlane, const float flComputedFarPlane, bool &fRenderRequiredOut) const`（30–55）：断言不使用计算裁剪面；先复制投影，再求视图，成功才写 render-required=true；失败可留下新投影，不写 render-required。尺寸与计算面不参与结果。
- [x] F104:M003 `HRESULT GetViewTransform(__out_ecount(1) CMILMatrix *pViewMatrixOut) const`（77–87）：先复制 view 基值，再委派前置逆变换；透传 HRESULT，失败不保留调用者原输出。
- [x] F105:M007 `CMilMatrixCameraDuce(__in_ecount(1) CComposition* pComposition)`（30–33）：仅构造 Camera 基类。
- [x] F105:M008 `__override virtual bool IsOfType(MIL_RESOURCE_TYPE type) const`（39–42）：本类或基类。
- [x] F105:M009 `override virtual bool ShouldComputeClipPlanes() const`（52–57）：固定 false，不自动调整裁剪面。
- [x] F105:M010 `override virtual HRESULT SynchronizeAnimations()`（72–75）：固定 S_OK，不更新状态，与其他相机的生成动画同步不同。
- [x] F105:M001 `void* operator new(size_t cb)`：同堆零填充。
- [x] F105:M002 `void* operator new[](size_t cb)`：同堆数组零填充。
- [x] F105:M003 `void operator delete(void* pv)`：同堆释放。
- [x] F105:M004 `void operator delete[](void* pv)`：同堆数组释放。
- [x] F105:M005 `void* operator new(size_t cb, void* pv)`：清调用方区间返原址。
- [x] F105:M006 `void operator delete(void* pv, void*)`：定位失败匹配释放。六实例 F105:28 CLEAR，共享限定见 Q40。

S01/F104：PCH/计量；S02/F105：计量 extern、友元、声明和数据字段。F105:44–50 复用 [Q51/F097:M019–M021](q51-camera-members.md)，不重计。候选沿该片 `Generated3DResources.cs:260`，仅更新入口不足以证明逆变换顺序、奇异变换、部分上下文和投影消费；实际绑定待证。13 本地定义、2 支持片，整类显式本体完成。正式门未勾，四格 NotRun，Stage3GlobalLocked。
