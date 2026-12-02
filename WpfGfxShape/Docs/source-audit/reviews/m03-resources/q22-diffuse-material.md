# M03/D/Q22 · DiffuseMaterial 类组账

[物理 F041/F042](../../inventory/m03-resources/files-001.md#L52) ↔ [队列](../../plans/m03-resources/queue-001.md#L32) ↔ [任务](../../checklists/m03-resources/checklist-002.md#q22-expansion)。`core/resources/diffusematerial.cpp:1–158` 和 `.h:1–76` 已读；键均属 M03。

## `CMilDiffuseMaterialDuce`（手写；整类部分）

**寿命与查询**（F042 头内与 F041 外置）

- [x] F042:M007 `CMilDiffuseMaterialDuce(__in_ecount(1) CComposition* pComposition)`（30–33）：转发基类，本体不另初始化；普通对象的数据初值关联 CLEAR。
- [x] F042:M008 `override virtual bool IsOfType(MIL_RESOURCE_TYPE type) const`（61–64）：自身类型或基类，通过时不建立引用。
- [x] F041:M001 `CMilDiffuseMaterialDuce::~CMilDiffuseMaterialDuce()`（25–28，F042:35 virtual）：调用生成解绑；无本地设备、锁或失败出口。
- [x] F041:M002 `override bool CMilDiffuseMaterialDuce::ShouldRender()`（39–42，F042:39）：只查 brush 引用是否存在，不证明有可绘像素。

**渲染与材质列表**

- [x] F041:M003 `override HRESULT CMilDiffuseMaterialDuce::Realize(__inout_ecount(1) CMILMesh3D *pMesh3D, __in_ecount(1) CDrawingContext *pDrawingContext, __in_ecount(1) CContextState *pContextState, __in_ecount(1) const BrushContext *pBrushContext, __deref_out_ecount_opt(1) CMILShader **ppShader)`（57–119，F042:41–47）：前置 `ShouldRender` 仅断言；先置空输出槽（槽本身必需），两项颜色都写；任一使缓存失效便使 mesh 颜色缓存失效。取 brush realizer，再建 diffuse shader；成功转移 shader 引用，cleanup 归还尚未转移的 shader 及临时 brush 引用；失败返回原 HRESULT，不回滚灯光状态或颜色缓存。
- [x] F041:M004 `override HRESULT CMilDiffuseMaterialDuce::Flatten(__inout_ecount(1) DynArray<CMilMaterialDuce *> *pMaterialList, __inout_ecount(1) bool *pfDiffuseMaterialFound, __inout_ecount(1) bool *pfSpecularMaterialFound, __out_ecount(1) float *pflFirstSpecularPower, __out_ecount(1) MilColorF *pFirstAmbientColor, __out_ecount(1) MilColorF *pFirstDiffuseColor, __out_ecount(1) MilColorF *pFirstSpecularColor)`（131–156，F042:49–57）：先追加 this（本体无 AddRef），失败不写首项；仅首个 diffuse 写两色和标志，specular 参数不消费。无本地锁或设备调用。

**分配**（F042:28；共享 `MemUtils.h:230–235` 不重计）

- [x] F042:M001 `__allocator inline __bcount(cb) void* __cdecl operator new(size_t cb)`；F042:M002 `__allocator inline __bcount(cb) void* __cdecl operator new[](size_t cb)`：调用 CLEAR，同堆零填充。
- [x] F042:M003 `inline void __cdecl operator delete(void* pv)`；F042:M004 `inline void __cdecl operator delete[](void* pv)`：归同堆，不代替析构。
- [x] F042:M005 `inline __bcount(cb) void* __cdecl operator new(size_t cb, __bcount(cb) void* pv)`：清调用者给的区间，返原址；F042:M006 `inline void __cdecl operator delete(void* pv, void*)`：匹配清理把首址交堆，实际重载/配置待证。

## 物理归属与待证

- F042:66–72 的生成成员只回链 Q51/F097 `marshal_generated.cpp:2253–2325`：`HRESULT ProcessUpdate(__in_ecount(1) CMilSlaveHandleTable* pHandleTable, __in_ecount(1) const MILCMD_DIFFUSEMATERIAL* pCmd)`、`HRESULT RegisterNotifiers(__in_ecount(1) CMilSlaveHandleTable *pHandleTable)`、`void UnRegisterNotifiers()`；先解绑、设两色、查可空的 typed brush、登记，失败再次解绑，进入本体的返回路通知。未分配键、不计 Q22，故整类部分。F042:74 的生成 `_Data` 布局另归 Q20/F038。
- S01/F041：PCH:19、计量:21/23、分隔及注释；项目登记 `resources.vcxproj:74`。S02/F042：`resources.h:121` 包含、友元、配对声明及布局消费；无自由函数、模板或额外本地条件定义。
- C3 `Generated3DResources.cs:266` 只定位候选协议资源；实际 brush→shader 派发、首项聚合、缓存失效、成功/失败引用及软硬件设备实现待证，不推等价/缺实现。**局部闭环**：4 外置、2 内联、6 宏键各唯一，2 支持片独立；新增 known/Reviewed 各 12。正式门未勾，四格 NotRun，Stage3GlobalLocked。
