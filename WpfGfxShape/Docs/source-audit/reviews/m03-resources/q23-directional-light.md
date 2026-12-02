# M03/D/Q23 · DirectionalLight 类组账

[物理 F043/F044](../../inventory/m03-resources/files-001.md#L54) ↔ [队列](../../plans/m03-resources/queue-001.md#L33) ↔ [任务](../../checklists/m03-resources/checklist-002.md#q23-expansion)。`directionallight.cpp:1–88`、`.h:1–68` 全读，键前缀 M03。

## `CMilDirectionalLightDuce`（手写；整类部分）

**寿命、类型及借用**

- [x] F044:M007 `CMilDirectionalLightDuce(__in_ecount(1) CComposition* pComposition)`（30–33）：转发基类，空体不另初始化数据字段。
- [x] F044:M008 `override virtual bool IsOfType(MIL_RESOURCE_TYPE type) const`（45–48）：自身或基类类型。
- [x] F043:M001 `CMilDirectionalLightDuce::~CMilDirectionalLightDuce()`（26–29；F044:35 virtual）：调用生成解绑，释放/引用变化委托通知关系。
- [x] F043:M002 `__out_ecount_opt(1) CMilTransform3DDuce *CMilDirectionalLightDuce::GetTransform()`（31–34；F044:39 virtual）：返回可空的借用指针，不建引用。

**灯光实现**

- [x] F043:M003 `HRESULT CMilDirectionalLightDuce::PreRender(__in_ecount(1) CPrerenderWalker *pPrerenderer, __in_ecount(1) CMILMatrix *pTransform)`（36–56；F044:40–43 virtual）：取得成员灯光的借用，失败不变换、不提交；成功按 ViewSpace、比例 1.0 变换，再交 walker；没有本地引用转移、锁或设备操作。
- [x] F043:M004 `void CMilDirectionalLightDuce::ClearRealization()`（58–60；F044:58）：空体，不清灯光/引用。
- [x] F043:M005 `HRESULT CMilDirectionalLightDuce::GetRealization(__deref_out_ecount_opt(1) CMILLightDirectional **ppRealizationNoRef)`（62–86；F044:59–61）：**在同步动画前**捕获方向局部值；清输出槽后同步，失败返回 HRESULT 且输出空，颜色数据可能已更新；成功用同步后的颜色和先前捕获的方向设置成员，返回借用。不能把颜色/方向都描述成同次同步值；实际跨帧方向消费保留待证。

**分配**（F044:28；`MemUtils.h:230–235` 共享本体不重计）

- [x] F044:M001 `__allocator inline __bcount(cb) void* __cdecl operator new(size_t cb)`；F044:M002 `__allocator inline __bcount(cb) void* __cdecl operator new[](size_t cb)`：CLEAR 同堆零填充。
- [x] F044:M003 `inline void __cdecl operator delete(void* pv)`；F044:M004 `inline void __cdecl operator delete[](void* pv)`：同堆归还，不替代析构。
- [x] F044:M005 `inline __bcount(cb) void* __cdecl operator new(size_t cb, __bcount(cb) void* pv)`：清零调用者区间、返原址；F044:M006 `inline void __cdecl operator delete(void* pv, void*)`：匹配定位清理把首址交堆；重载实际发射/异常配置待证。

## 物理归属、支持与待证

- 生成成员四个，F044:50–56/63 → Q51/F097 `marshal_generated.cpp:1139–1270`：`HRESULT ProcessUpdate(__in_ecount(1) CMilSlaveHandleTable* pHandleTable, __in_ecount(1) const MILCMD_DIRECTIONALLIGHT* pCmd)`、`HRESULT RegisterNotifiers(__in_ecount(1) CMilSlaveHandleTable *pHandleTable)`、`void UnRegisterNotifiers()`、`HRESULT SynchronizeAnimatedFields()`。按序解绑、查 transform/color/direction typed 句柄并登记；失败再解绑，进本体则通知。同步先色后方向，失败中断。接缝已读、不分配 Q23 键。F044:65 `_Data` 布局归 Q20/F038。
- S01/F043：PCH:19、`dxlayer` 导入:20、计量:22/24，项目 `resources.vcxproj:75`；S02/F044：`resources.h:113` 包含，友元、配对声明及数据/灯光字段，无额外模板、自由函数或条件定义。
- C3 `Generated3DResources.cs:262` 只证 transform 与两动画依赖入口；真实方向变换/动画次序、walker 收集、零向量/失败及硬件消费待证。**局部闭环**：5 外置、2 内联、6 宏键、2 独立支持片；新增 known/Reviewed 各 13。正式门未勾，四格 NotRun，Stage3GlobalLocked。
