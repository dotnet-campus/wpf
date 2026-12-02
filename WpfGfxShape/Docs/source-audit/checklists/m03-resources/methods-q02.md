# M03/D/Q02 环境光完整签名及支持

[任务](checklist-001.md#q02-expansion) · [队列](../../plans/m03-resources/queue-001.md#L12) · [物理登记](../../inventory/m03-resources/files-001.md#L14) · [组账](../../reviews/m03-resources/q02-ambient-light.md)。F003 `ambientlight.cpp:1–79`，F004 `ambientlight.h:1–69`，均已全读。队列无方法/批 ID，按各文件定义顺序首次分配。所有本地定义无显式预处理条件；F004:28 的六个 protected 成员按共享 `MemUtils.h:229–235` 展开，计量开关改变参数，不改变定义集合。

- [x] <a id="q02-b01"></a>B01 · F004:M007 · `CMilAmbientLightDuce::CMilAmbientLightDuce(__in_ecount(1) CComposition* pComposition)` · F004:30–33，protected。[证据](../../reviews/m03-resources/q02-ambient-light.md#q02-b01)
- [x] B01 · F004:M008 · `override virtual bool CMilAmbientLightDuce::IsOfType(MIL_RESOURCE_TYPE type) const` · F004:45–48。[证据](../../reviews/m03-resources/q02-ambient-light.md#q02-b01)
- [x] <a id="q02-b02"></a>B02 · F003:M002 · `__out_ecount_opt(1) CMilTransform3DDuce* CMilAmbientLightDuce::GetTransform()` · F003:30–33，virtual 声明在 F004:39。[证据](../../reviews/m03-resources/q02-ambient-light.md#q02-b02)
- [x] B02 · F003:M004 · `void CMilAmbientLightDuce::ClearRealization()` · F003:54–57，声明 F004:58。[证据](../../reviews/m03-resources/q02-ambient-light.md#q02-b02)
- [x] <a id="q02-b03"></a>B03 · F003:M005 · `HRESULT CMilAmbientLightDuce::GetRealization(__deref_out_ecount_opt(1) CMILLightAmbient** ppRealizationNoRef)` · F003:59–77，声明 F004:59–61；复杂独占。[证据](../../reviews/m03-resources/q02-ambient-light.md#q02-b03)
- [x] <a id="q02-b04"></a>B04 · F003:M003 · `HRESULT CMilAmbientLightDuce::PreRender(__in_ecount(1) CPrerenderWalker* pPrerenderer, __in_ecount(1) CMILMatrix* pTransform)` · F003:35–52，virtual 声明 F004:40–43；复杂独占。[证据](../../reviews/m03-resources/q02-ambient-light.md#q02-b04)
- [x] <a id="q02-b05"></a>B05 · F003:M001 · `CMilAmbientLightDuce::~CMilAmbientLightDuce()` · F003:25–28，protected virtual 声明 F004:35；析构/通知独占。[证据](../../reviews/m03-resources/q02-ambient-light.md#q02-b05)
- [x] <a id="q02-b06"></a>B06 · F004:M001 · `__allocator inline __bcount(cb) void* __cdecl CMilAmbientLightDuce::operator new(size_t cb)` · F004:28 → `MemUtils.h:230`。[证据](../../reviews/m03-resources/q02-ambient-light.md#q02-b06)
- [x] B06 · F004:M002 · `__allocator inline __bcount(cb) void* __cdecl CMilAmbientLightDuce::operator new[](size_t cb)` · F004:28 → `MemUtils.h:231`。[证据](../../reviews/m03-resources/q02-ambient-light.md#q02-b06)
- [x] <a id="q02-b07"></a>B07 · F004:M003 · `inline void __cdecl CMilAmbientLightDuce::operator delete(void* pv)` · F004:28 → `MemUtils.h:232`。[证据](../../reviews/m03-resources/q02-ambient-light.md#q02-b07)
- [x] B07 · F004:M004 · `inline void __cdecl CMilAmbientLightDuce::operator delete[](void* pv)` · F004:28 → `MemUtils.h:233`。[证据](../../reviews/m03-resources/q02-ambient-light.md#q02-b07)
- [x] <a id="q02-b08"></a>B08 · F004:M005 · `inline __bcount(cb) void* __cdecl CMilAmbientLightDuce::operator new(size_t cb, __bcount(cb) void* pv)` · F004:28 → `MemUtils.h:234`；复杂独占。[证据](../../reviews/m03-resources/q02-ambient-light.md#q02-b08)
- [x] <a id="q02-b09"></a>B09 · F004:M006 · `inline void __cdecl CMilAmbientLightDuce::operator delete(void* pv, void*)` · F004:28 → `MemUtils.h:235`；复杂独占。[证据](../../reviews/m03-resources/q02-ambient-light.md#q02-b09)

- [x] <a id="q02-s01"></a>S01 · F003:1–24,29,34,53,58,78–79 · PCH、计量定义及分隔空白，无附加方法；独占。[证据](../../reviews/m03-resources/q02-ambient-light.md#q02-s01)
- [x] <a id="q02-s02"></a>S02 · F004:1–27,29,34–44,49–69 · 声明配对、数据与包含合同，无附加方法。[证据](../../reviews/m03-resources/q02-ambient-light.md#q02-s02)

声明 F004:50–56,63 的 `ProcessUpdate`、`RegisterNotifiers`、`UnRegisterNotifiers`、`SynchronizeAnimatedFields` 回连 `marshal_generated.cpp:1031–1105,1107–1117,1119–1123,1126–1137`，归 F097/Q51，不在本组建方法键。基类光源归 Q48；共享模板、聚合头、隐式特殊成员不计。不含自由函数、独立模板或嵌套/匿名定义。CandidateOnly：C3 `GeneratedAmbientLightResource`、具体工厂、依赖及渲染消费，不入原分母。

<a id="q02-open-evidence"></a>

## 验收待证（owner M03/D/Q02）

- [ ] B01 构造/类型映射、发射与 ABI；[验收判据](../../reviews/m03-resources/q02-ambient-light.md#q02-b01)。
- [ ] B02 变换借用/遍历及空清理调用边；[验收判据](../../reviews/m03-resources/q02-ambient-light.md#q02-b02)。
- [ ] B03 颜色采样/色域转换、借用及候选渲染消费；[验收判据](../../reviews/m03-resources/q02-ambient-light.md#q02-b03)。
- [ ] B04 遍历到环境光累加的映射与实际结果；[验收判据](../../reviews/m03-resources/q02-ambient-light.md#q02-b04)。
- [ ] B05 最终解绑、引用余额及 ABI；[验收判据](../../reviews/m03-resources/q02-ambient-light.md#q02-b05)。
- [ ] B06 分配映射、清零范围、OOM 与数组 ABI；[判据](../../reviews/m03-resources/q02-ambient-light.md#q02-b06)。
- [ ] B07 释放选中重载、数组地址和归堆；[判据](../../reviews/m03-resources/q02-ambient-light.md#q02-b07)。
- [ ] B08 定位调用、写范围与存储来源；[判据](../../reviews/m03-resources/q02-ambient-light.md#q02-b08)。
- [ ] B09 匹配释放、异常配置与堆归属；[判据](../../reviews/m03-resources/q02-ambient-light.md#q02-b09)。
- [ ] S01 有效 PCH、计量配置与注册绑定；[判据](../../reviews/m03-resources/q02-ambient-light.md#q02-s01)。
- [ ] S02 实际包含、数据发射与消费映射；[判据](../../reviews/m03-resources/q02-ambient-light.md#q02-s02)。
- [x] <a id="q02-reconciliation"></a>[组末局部双向对账及回读](../../reviews/m03-resources/q02-ambient-light.md#q02-reconciliation)（不替代正式门）。
