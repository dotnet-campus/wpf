# M03/D/Q72 · ProjectionCamera

[物理](../../inventory/m03-resources/files-002.md#L75) · [组任务](../../checklists/m03-resources/checklist-004.md#q72-expansion)。核 F138 至 179、F139 至 86。

- [x] F138:M001 `void IntersectPlaneInterval(float flNear1, float flFar1, float flNear2, float flFar2, __out_ecount(1) float *flNearOut, __out_ecount(1) float *flFarOut)`（37–64，非成员）：有限有序输入取最大近和最小远；空交集保留倒序。否定比较在无序时选择第二组，不保证消除双方的 NaN。
- [x] F138:M002 `HRESULT CMilProjectionCameraDuce::ApplyToContextState(__inout_ecount(1) CContextState *pCtxState, const float flViewportWidth, const float flViewportHeight, float flNearPlane, float flFarPlane, const bool fUseComputedPlanes, float flComputedNearPlane, float flComputedFarPlane, __out_ecount(1) bool &fRenderRequiredOut) const`（79–178）：用户面不满足 near<=far（含 NaN）成功且不渲染，不写上下文；计算面仅有效时交集，空则跳过，非空放宽再与用户面相交。无效计算面仍用用户值。依序写 view、projection，错误传出不回滚已写上下文；render-required=true 不等同成功。
- [x] F139:M007 `CMilProjectionCameraDuce(__in_ecount(1) CComposition* pComposition)`（30–31）：仅转交 Camera 基类。
- [x] F139:M008 `override virtual bool IsOfType(MIL_RESOURCE_TYPE type) const`（34–37）：本类型或基类。
- [x] F139:M009 `override virtual bool ShouldComputeClipPlanes() const`（39–53）：固定 true，计算结果是否可用仍由入口判定。
- [x] F139:M010 `static double GetAspectRatio(double width, double height)`（80–83）：直接相除，无零高或有限值守卫。
- [x] F139:M001 `void* operator new(size_t cb)`（28）：CLEAR 同堆零填充。
- [x] F139:M002 `void* operator new[](size_t cb)`（28）：同堆零填充数组。
- [x] F139:M003 `void operator delete(void* pv)`（28）：同堆释放。
- [x] F139:M004 `void operator delete[](void* pv)`（28）：同堆数组释放。
- [x] F139:M005 `void* operator new(size_t cb, void* pv)`（28）：清区间返原址。
- [x] F139:M006 `void operator delete(void* pv, void*)`（28）：匹配定位失败释放，共享限定见 Q40。

S01/F138：PCH、计量；S02/F139：计量 extern、友元、声明、两项纯虚只记合同。Q63/Q67 派生、Q51 的相机更新不归本类。候选沿 Q51 相机路径对照近远面、部分写入与投影消费者，不以更新入口证明等价。12 手写定义（11 成员＋1 非成员）、2 支持片；类显式本体完成。正式门未勾，四格 NotRun，Stage3GlobalLocked。
