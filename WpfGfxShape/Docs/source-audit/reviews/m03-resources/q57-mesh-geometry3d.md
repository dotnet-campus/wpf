# M03/D/Q57 · MeshGeometry3D

[物理 F108/F109](../../inventory/m03-resources/files-002.md#L45) · [任务](../../checklists/m03-resources/checklist-003.md#q57-expansion)。核 `meshgeometry3d.cpp:19–188`、`.h:19–88`，方法属 `CMilMeshGeometry3DDuce`。

- [x] F108:M001 `~CMilMeshGeometry3DDuce()`（26–30）：先生成解绑、再释放实现。
- [x] F108:M002 `void ClearRealization()`（32–39）：非空才释放缓存引用并复位；不释放调用者已持引用。
- [x] F108:M003 `HRESULT GetRealization(__deref_out_ecount_opt(1) CMILMesh3D **ppRealization)`（41–65）：先清输出，缓存未命中才 Realize；成功非空向调用者另加引用，成功空不填缓存，失败透传。
- [x] F108:M004 `HRESULT Realize(__deref_out_ecount_opt(1) CMILMesh3D **ppMesh)`（67–187）：输出先清；无顶点或索引有效前缀不足一三角时 S_OK/NULL。有索引时以首个越界（含负值转无符号）为界，再截为三的倍数；无索引则截顶点数。创建后按 UV（double）、位置、索引、法线复制；法线在资源输入缓冲原地归一化。仅末尾发布对象；创建成功后的复制失败经 IFC 进入仅返回 hr 的清理，本体未释放局部接口，引用余额及失败可达性待证。零法线、短 UV、无索引且不足三顶点的下游结果亦待证。
- [x] F109:M007 `CMilMeshGeometry3DDuce(__in_ecount(1) CComposition* pComposition)`（31–34）：仅构造几何基类。
- [x] F109:M008 `__override virtual bool IsOfType(MIL_RESOURCE_TYPE type) const`（40–43）：本类或基类。
- [x] F109:M009 `UINT32 GetPositionsCount() const`（61–64）：位置字节数除元素尺寸。
- [x] F109:M010 `UINT32 GetNormalsCount() const`（66–69）：法线字节数除元素尺寸。
- [x] F109:M011 `UINT32 GetTextureCoordinatesCount() const`（71–74）：UV 字节数除元素尺寸，不转 float。
- [x] F109:M012 `UINT32 GetTriangleIndicesCount() const`（76–79）：索引字节数除元素尺寸，不判三件组。
- [x] F109:M001 `void* operator new(size_t cb)`：同堆零填充。
- [x] F109:M002 `void* operator new[](size_t cb)`：同堆零填充数组。
- [x] F109:M003 `void operator delete(void* pv)`：同堆释放。
- [x] F109:M004 `void operator delete[](void* pv)`：同堆数组释放。
- [x] F109:M005 `void* operator new(size_t cb, void* pv)`：清给定区间返原址。
- [x] F109:M006 `void operator delete(void* pv, void*)`：定位失败匹配释放。六实例 F109:29 CLEAR，共享限定见 Q40。

S01/F108：PCH、命名空间、计量及布局静态断言；S02/F109：计量 extern、声明和缓存/数据字段。F109:45–53 回接 [Q51/F097:M044–M046](q51-model-mesh-material-group.md)，不重审重计。候选沿同片 `Generated3DResources.cs:291–301`；受管数组解包不证明实现缓存、三角前缀、法线或失败清理等价。16 个本地定义、2 支持片，显式本体完成。正式门未勾，四格 NotRun，Stage3GlobalLocked。
