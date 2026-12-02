# M03/D/Q59 · Model3DGroup

[物理 F112/F113](../../inventory/m03-resources/files-002.md#L49) · [任务](../../checklists/m03-resources/checklist-003.md#q59-expansion)。核 `model3dgroup.cpp:12–50`、`.h:12–57`，方法属 `CMilModel3DGroupDuce`。

- [x] F112:M001 `~CMilModel3DGroupDuce()`（17–20）：委派生成解绑。
- [x] F112:M002 `__out_ecount_opt(1) CMilTransform3DDuce *GetTransform()`（22–25）：返回可空借用变换，不增引用。
- [x] F112:M003 `HRESULT Render(__in_ecount(1) CModelRenderWalker *pRenderer)`（27–41）：有变换才取局部矩阵并压栈；取矩阵失败不压，压栈失败透传；无变换成功空操作，不在本体遍历子项。
- [x] F112:M004 `void PostRender(__in_ecount(1) CModelRenderWalker *pRenderer)`（43–49）：依当前变换指针是否非空决定弹栈，不记录压栈结果；调用方须确保成功配对，失败展开、空子集和稳定状态沿 Q60/Q61 待证。
- [x] F113:M007 `CMilModel3DGroupDuce(__in_ecount(1) CComposition* pComposition)`（23–26）：仅转交基类。
- [x] F113:M008 `__override virtual bool IsOfType(MIL_RESOURCE_TYPE type) const`（38–41）：本类型或基类。
- [x] F113:M001 `void* operator new(size_t cb)`：同堆零填充。
- [x] F113:M002 `void* operator new[](size_t cb)`：同堆数组零填充。
- [x] F113:M003 `void operator delete(void* pv)`：同堆释放。
- [x] F113:M004 `void operator delete[](void* pv)`：同堆数组释放。
- [x] F113:M005 `void* operator new(size_t cb, void* pv)`：清给定区间返原址。
- [x] F113:M006 `void operator delete(void* pv, void*)`：定位失败匹配释放。六实例 F113:21 CLEAR，共享限定见 Q40。

S01/F112：PCH、计量；S02/F113：计量、友元、声明与生成数据字段。F113:43–51 回接 [Q51/F097:M022–M024](q51-model-group-lights.md)，未重审重计。候选沿该片的 M02/Q15 模型组更新入口核实际消费者；句柄解析不证明矩阵压弹、变换组合、子项顺序或失败路径。12 本地定义、2 支持片，整类显式本体完成。正式门未勾，四格 NotRun，Stage3GlobalLocked。
