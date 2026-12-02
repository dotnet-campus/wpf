# M03/D/Q90 · SpotLight

[物理 F170/F171](../../inventory/m03-resources/files-003.md#L38) · [组任务](../../checklists/m03-resources/checklist-005.md#q90-expansion)。实现至 99、头至 69，均属 `CMilSpotLightDuce`。

### 寿命、类型及变换引用（B01）

- [x] F170:M001 `~CMilSpotLightDuce()`（25–28）：析构委派本类生成解绑，基类寿命另归 Q69。
- [x] F170:M002 `CMilTransform3DDuce* GetTransform()`（30–33）：返回可空变换借用，不 AddRef。
- [x] F170:M004 `static void ClearRealization()`（62–64）：空实现，不清缓存。
- [x] F171:M007 `CMilSpotLightDuce(CComposition* pComposition)`（30–33）：转发点光基类构造。
- [x] F171:M008 `bool IsOfType(MIL_RESOURCE_TYPE type) const`（45–48）：识别本类型或沿点光基类判断。

### 光锥、衰减及预渲染（独占 B02、B03）

- [x] F170:M005 `HRESULT GetRealization(CMILLightSpot** ppRealizationNoRef)`（66–97，B02）：先清输出，动画同步失败不写实现缓存；成功把颜色、方向、位置、范围、内外锥角（窄化后由度转弧度）和三项衰减交给缓存对象，返回借用指针。
- [x] F170:M003 `HRESULT PreRender(CPrerenderWalker* pPrerenderer, CMILMatrix* pTransform)`（35–60，B03）：获取实现失败直接传播；取上部 3×3 行列式绝对值的立方根为标量，窄化后仅非零才变到视空间并加入 walker。未本地拒绝非有限值，不将零标量的跳过当错误。

### 分配宏（B04–B05）

F171:28 按 [Q40 CLEAR 口径](q40-glyph-run-geometry-sink.md)计本地实例。

- [x] F171:M001 `void* operator new(size_t cb)`：计量进程堆单体零填充。
- [x] F171:M002 `void* operator new[](size_t cb)`：同堆数组零填充。
- [x] F171:M003 `void operator delete(void* pv)`：同堆释放单体。
- [x] F171:M004 `void operator delete[](void* pv)`：同堆数组释放。
- [x] F171:M005 `void* operator new(size_t cb, void* pv)`：清区间并返址。
- [x] F171:M006 `void operator delete(void* pv, void*)`：定位失败匹配释放，不接管内存。

S01/F170：PCH、dxlayer 与计量；S02/F171：extern、友元、头内声明、生成字段及缓存。更新、登记、撤销、同步仅回连 [Q51/F097:M037–M040](q51-point-spot-lights.md)，不重审重计；布局归 Q20。13 手写定义、2 支持片，整类显式本体完成。候选须核锥角单位、退化变换及缓存消费，不由同名确认等价。正式门未勾，四格 NotRun，Stage3GlobalLocked。
