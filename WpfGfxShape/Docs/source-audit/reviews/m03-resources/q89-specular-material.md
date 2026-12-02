# M03/D/Q89 · SpecularMaterial

[物理 F168/F169](../../inventory/m03-resources/files-003.md#L36) · [组任务](../../checklists/m03-resources/checklist-005.md#q89-expansion)。核实现至 168、头至 76；均属 `CMilSpecularMaterialDuce`。

### 本体（B01–B03）

- [x] F168:M001 `~CMilSpecularMaterialDuce()`（25–28）：委派生成解绑。
- [x] F168:M002 `bool ShouldRender()`（39–42）：仅判 brush 指针非空，不等同于 brush 有可绘制结果。
- [x] F169:M007 `CMilSpecularMaterialDuce(CComposition* pComposition)`（30–33）：仅转发基类构造。
- [x] F169:M008 `bool IsOfType(MIL_RESOURCE_TYPE type) const`（61–64）：本类型或基类判定。
- [x] F168:M003 `HRESULT Realize(CMILMesh3D* pMesh3D, CDrawingContext* pDrawingContext, CContextState* pContextState, const BrushContext* pBrushContext, CMILShader** ppShader)`（57–129，B02 独占）：先清输出；颜色和窄化的高光幂都写入光照状态，其中任一使缓存失效则标记网格颜色重算。取 brush realizer 后创建高光着色器；成功转交引用，失败保留空输出并释放局部引用，不回滚此前光照状态。
- [x] F168:M004 `HRESULT Flatten(DynArray<CMilMaterialDuce*>* pMaterialList, bool* pfDiffuseMaterialFound, bool* pfSpecularMaterialFound, float* pflFirstSpecularPower, MilColorF* pFirstAmbientColor, MilColorF* pFirstDiffuseColor, MilColorF* pFirstSpecularColor)`（141–166，B03 独占）：先追加自身，失败不更新首值；只在尚无高光材质时记录高光幂、颜色与标志，不写漫反射或环境参数。

### 分配宏（B04–B05）

F169:28 按 [Q40 CLEAR 口径](q40-glyph-run-geometry-sink.md)计本地实例。

- [x] F169:M001 `void* operator new(size_t cb)`：计量进程堆单体零填充。
- [x] F169:M002 `void* operator new[](size_t cb)`：同堆数组零填充。
- [x] F169:M003 `void operator delete(void* pv)`：同堆释放单体。
- [x] F169:M004 `void operator delete[](void* pv)`：同堆释放数组。
- [x] F169:M005 `void* operator new(size_t cb, void* pv)`：清区间后返回原址。
- [x] F169:M006 `void operator delete(void* pv, void*)`：定位失败匹配释放，不接管该内存。

S01/F168：PCH 与计量；S02/F169：计量 extern、友元、声明和生成数据字段。更新、登记及撤销仅回连 [Q51/F097:M054–M056](q51-surface-materials.md)，不重审重计；布局归 Q20。12 手写定义、2 支持片，整类显式本体完成。候选的多材质首值、重算边界及失败所有权待证。正式门未勾，四格 NotRun，Stage3GlobalLocked。
