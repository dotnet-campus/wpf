# M03/D/Q32 · EmissiveMaterial 类组账

[物理 F060/F061](../../inventory/m03-resources/files-001.md#L71) · [原队列](../../plans/m03-resources/queue-001.md#L42) · [组任务](../../checklists/m03-resources/checklist-002.md#q32-expansion)。全读 `emissivematerial.cpp:1–127`、`emissivematerial.h:1–76`。键前缀 M03。

## 生存期与渲染桥

- [x] F060:M001 `CMilEmissiveMaterialDuce::~CMilEmissiveMaterialDuce()`（25–28）：调用生成解绑；不重计基类、解绑。
- [x] F060:M002 `override bool CMilEmissiveMaterialDuce::ShouldRender()`（39–42）：仅判画刷指针，不证明 brush 可实现或像素非空。
- [x] F060:M003 `HRESULT CMilEmissiveMaterialDuce::Realize(__inout_ecount(1) CMILMesh3D *pMesh3D, __in_ecount(1) CDrawingContext *pDrawingContext, __in_ecount(1) CContextState *pContextState, __in_ecount(1) const BrushContext *pBrushContext, __deref_out_ecount_opt(1) CMILShader **ppShader)`（57–100）：断言 ShouldRender，先清输出并写 LightData 发光颜色，随后取 brush realizer、建 emissive shader。成功转交 shader 引用，统一释放局部 realizer 及未转交 shader；失败可保留已写颜色，不在本体回滚。mesh 未使用，颜色重解释依赖布局；draw context 和输出槽须有效。
- [x] F060:M004 `HRESULT CMilEmissiveMaterialDuce::Flatten(__inout_ecount(1) DynArray<CMilMaterialDuce *> *pMaterialList, __inout_ecount(1) bool *pfDiffuseMaterialFound, __inout_ecount(1) bool *pfSpecularMaterialFound, __out_ecount(1) float *pflFirstSpecularPower, __out_ecount(1) MilColorF *pFirstAmbientColor, __out_ecount(1) MilColorF *pFirstDiffuseColor, __out_ecount(1) MilColorF *pFirstSpecularColor)`（112–125）：断言 ShouldRender，仅向列表追加 this，转发 Add 错误；不更新 diffuse/specular 标记或颜色，无显式 AddRef。
- [x] F061:M007 `CMilEmissiveMaterialDuce(__in_ecount(1) CComposition* pComposition)`（30–33）：转发 Material 基类，无额外显式初始化。
- [x] F061:M008 `override virtual bool IsOfType(MIL_RESOURCE_TYPE type) const`（61–64）：本类型或基类。

F061:28 CLEAR 实例；`MemUtils.h:230–235` 共享本体不重计，实际配置待证：

- [x] F061:M001 `__allocator inline __bcount(cb) void* __cdecl operator new(size_t cb)`：本类计量堆零填充。
- [x] F061:M002 `__allocator inline __bcount(cb) void* __cdecl operator new[](size_t cb)`：本类计量堆零填充数组。
- [x] F061:M003 `inline void __cdecl operator delete(void* pv)`：同堆归还。
- [x] F061:M004 `inline void __cdecl operator delete[](void* pv)`：同堆归还数组。
- [x] F061:M005 `inline __bcount(cb) void* __cdecl operator new(size_t cb, __bcount(cb) void* pv)`：清零给定区间，返原址。
- [x] F061:M006 `inline void __cdecl operator delete(void* pv, void*)`：匹配定位构造失败释放。

## 支持、归属与待证

- S01/F060：PCH、两项计量、注释；S02/F061：计量 extern、友元、声明、数据占位，布局归 Q20/F038。未见其他独立执行定义；实际颜色布局和配置待证。
- 原 WpfGfx 限域搜索 `CMilEmissiveMaterialDuce::`，生成 `ProcessUpdate`、`RegisterNotifiers`、`UnRegisterNotifiers` 在 Q51/F097 `marshal_generated.cpp:2401,2458,2469`，对应 F061:66–72，不计；整类部分。
- 候选限 `WpfGfxShape/Code` 搜 `GeneratedEmissiveMaterialResource|MilResourceType.EmissiveMaterial`，`Generated3DResources.cs:268` 为 20 字节资源和 offset 16 brush 类型依赖；工厂及命令映射见 `GeneratedValueResources.cs:194,267`。命中不证明光照/发光 shader 已消费；沿 Q52 风险链补证空画刷、混合材料顺序、颜色布局、失败时 LightData 和引用余额，不判缺实现。
- 4 外置＋2 内联＋6 宏＝12 定义、2 支持片。正式门未勾，四格 NotRun，Stage3GlobalLocked。
