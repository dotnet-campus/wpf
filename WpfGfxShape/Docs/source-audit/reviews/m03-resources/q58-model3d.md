# M03/D/Q58 · Model3D

[物理 F110/F111](../../inventory/m03-resources/files-002.md#L47) · [任务](../../checklists/m03-resources/checklist-003.md#q58-expansion)。核 `model3d.cpp:1–63`、`model3d.h:19–50`；方法属 `CMilModel3DDuce`。

- [x] F110:M001 `HRESULT PreRender(__in_ecount(1) CPrerenderWalker *pPrerenderer, __in_ecount(1) CMILMatrix *pTransform)`（17–28）：默认 S_OK，不读矩阵或访问 walker。
- [x] F110:M002 `HRESULT Render(__in_ecount(1) CModelRenderWalker *pRenderer)`（30–40）：默认 S_OK，不绘制或改 walker 状态。
- [x] F110:M003 `void PostRender(__in_ecount(1) CModelRenderWalker *pRenderer)`（42–48）：空本体，不负责恢复派生状态。
- [x] F110:M004 `HRESULT GetDepthSpan(__in_ecount(1) CMILMatrix *pTransform, __inout float &zmin, __inout float &zmax)`（50–62）：默认 S_OK，保留调用者范围，不生成空域标记。
- [x] F111:M007 `CMilModel3DDuce(__in_ecount(1) CComposition*)`（26–28）：空本体，不保存 composition。
- [x] F111:M008 `__override virtual bool IsOfType(MIL_RESOURCE_TYPE type) const`（32–35）：只匹配 TYPE_MODEL3D。
- [x] F111:M001 `void* operator new(size_t cb)`：同堆零填充。
- [x] F111:M002 `void* operator new[](size_t cb)`：同堆数组零填充。
- [x] F111:M003 `void operator delete(void* pv)`：同堆释放。
- [x] F111:M004 `void operator delete[](void* pv)`：同堆数组释放。
- [x] F111:M005 `void* operator new(size_t cb, void* pv)`：清给定区间返原址。
- [x] F111:M006 `void operator delete(void* pv, void*)`：定位失败匹配释放。六实例 F111:24 CLEAR，共享限定见 Q40。

S01/F110：PCH 与计量；S02/F111：计量、友元、声明及纯虚 GetTransform；派生实现不归本类。原 WpfGfx 限域限定名搜索仅上述外置及派生调用，无 Q51 生成本体。候选沿 Q38 的 `Generated3DResources.cs:265` 派生依赖入口及 Q59/Q61 遍历链，不以候选资源状态替代基类空行为或消费者证据。12 个本地定义、2 支持片，整类显式本体完成。正式门未勾，四格 NotRun，Stage3GlobalLocked。
