# M03/B/Q05 位图缓存模式签名与支持

[任务](checklist-001.md#q05-expansion) · [队列](../../plans/m03-resources/queue-001.md#L15) · [物理登记](../../inventory/m03-resources/files-001.md#L20) · [组账](../../reviews/m03-resources/q05-bitmap-cache-mode.md)。全读 F009 `BitmapCacheMode.cpp:1–106`、F010 `BitmapCacheMode.h:1–90`。按各文件定义顺序登记；无本地条件定义，F010:37 的 protected 六重载按 `MemUtils.h:229–235` 展开，计量仅影响实参。

- [x] <a id="q05-b01"></a>B01 · F010:M009 · `__override virtual bool CMilBitmapCacheDuce::IsOfType(MIL_RESOURCE_TYPE type) const` · F010:56–59。[证据](../../reviews/m03-resources/q05-bitmap-cache-mode.md#q05-b01)
- [x] B01 · F010:M010 · `bool CMilBitmapCacheDuce::IsStatic()` · F010:69–72。[证据](../../reviews/m03-resources/q05-bitmap-cache-mode.md#q05-b01)
- [x] B01 · F010:M011 · `bool CMilBitmapCacheDuce::SnapsToDevicePixels() const` · F010:74–77。[证据](../../reviews/m03-resources/q05-bitmap-cache-mode.md#q05-b01)
- [x] B01 · F010:M012 · `bool CMilBitmapCacheDuce::IsClearTypeEnabled() const` · F010:79–82。[证据](../../reviews/m03-resources/q05-bitmap-cache-mode.md#q05-b01)
- [x] <a id="q05-b02"></a>B02 · F009:M001 · `CMilBitmapCacheDuce::CMilBitmapCacheDuce(__in CComposition* pComposition, __in double renderAtScale, __in bool snapsToDevicePixels, __in bool enableClearType)` · F009:26–38，F010:28–33 private。[证据](../../reviews/m03-resources/q05-bitmap-cache-mode.md#q05-b02)
- [x] B02 · F010:M007 · `CMilBitmapCacheDuce::CMilBitmapCacheDuce(__in_ecount(1) CComposition* pComposition)` · F010:39–42，protected。[证据](../../reviews/m03-resources/q05-bitmap-cache-mode.md#q05-b02)
- [x] <a id="q05-b03"></a>B03 · F010:M008 · `CMilBitmapCacheDuce::~CMilBitmapCacheDuce()` · F010:44，protected，继承虚析构；生命周期独占。[证据](../../reviews/m03-resources/q05-bitmap-cache-mode.md#q05-b03)
- [x] <a id="q05-b04"></a>B04 · F009:M002 · `HRESULT CMilBitmapCacheDuce::Create(__in CComposition* pComposition, __in double renderAtScale, __in bool snapsToDevicePixels, __in bool enableClearType, __deref_out CMilBitmapCacheDuce** ppCacheMode)` · F009:49–81，F010:61–67 static；独占。[证据](../../reviews/m03-resources/q05-bitmap-cache-mode.md#q05-b04)
- [x] <a id="q05-b05"></a>B05 · F009:M003 · `double CMilBitmapCacheDuce::GetScale()` · F009:92–104，F010:84；动画及数值边界独占。[证据](../../reviews/m03-resources/q05-bitmap-cache-mode.md#q05-b05)
- [x] <a id="q05-b06"></a>B06 · F010:M001 · `__allocator inline __bcount(cb) void* __cdecl CMilBitmapCacheDuce::operator new(size_t cb)` · F010:37 → `MemUtils.h:230`。[证据](../../reviews/m03-resources/q05-bitmap-cache-mode.md#q05-b06)
- [x] B06 · F010:M002 · `__allocator inline __bcount(cb) void* __cdecl CMilBitmapCacheDuce::operator new[](size_t cb)` · F010:37 → `MemUtils.h:231`。[证据](../../reviews/m03-resources/q05-bitmap-cache-mode.md#q05-b06)
- [x] <a id="q05-b07"></a>B07 · F010:M003 · `inline void __cdecl CMilBitmapCacheDuce::operator delete(void* pv)` · F010:37 → `MemUtils.h:232`。[证据](../../reviews/m03-resources/q05-bitmap-cache-mode.md#q05-b07)
- [x] B07 · F010:M004 · `inline void __cdecl CMilBitmapCacheDuce::operator delete[](void* pv)` · F010:37 → `MemUtils.h:233`。[证据](../../reviews/m03-resources/q05-bitmap-cache-mode.md#q05-b07)
- [x] <a id="q05-b08"></a>B08 · F010:M005 · `inline __bcount(cb) void* __cdecl CMilBitmapCacheDuce::operator new(size_t cb, __bcount(cb) void* pv)` · F010:37 → `MemUtils.h:234`；独占。[证据](../../reviews/m03-resources/q05-bitmap-cache-mode.md#q05-b08)
- [x] <a id="q05-b09"></a>B09 · F010:M006 · `inline void __cdecl CMilBitmapCacheDuce::operator delete(void* pv, void*)` · F010:37 → `MemUtils.h:235`；独占。[证据](../../reviews/m03-resources/q05-bitmap-cache-mode.md#q05-b09)

- [x] <a id="q05-s01"></a>S01 · F009:1–25,39–48,82–91,105–106 · PCH、计量初始化、注释；无额外方法，独占。[证据](../../reviews/m03-resources/q05-bitmap-cache-mode.md#q05-s01)
- [x] <a id="q05-s02"></a>S02 · F010:1–36,38,43,45–55,60–68,73,78,83–90 · 声明、字段与包含；无额外定义。[证据](../../reviews/m03-resources/q05-bitmap-cache-mode.md#q05-s02)

F010:48–54 的 `ProcessUpdate`、`RegisterNotifiers`、`UnRegisterNotifiers` 外部定义回连 `marshal_generated.cpp:7783,7841,7852`（F097/Q51），不立重复键。Q14 仅交叉引用；无自由函数、额外模板、局部类或匿名体，隐式成员不计。候选 C10 `GeneratedBitmapCacheResource` 及各缓存消费者单列、不入原分母。

<a id="q05-open-evidence"></a>

## 验收待证（owner M03/B/Q05）

- [ ] B01 类型路由、失效与标志消费差异；[判据](../../reviews/m03-resources/q05-bitmap-cache-mode.md#q05-b01)。
- [ ] B02 默认/显式初始化和组合寿命；[判据](../../reviews/m03-resources/q05-bitmap-cache-mode.md#q05-b02)。
- [ ] B03 实际动画解绑、引用余额与 ABI；[判据](../../reviews/m03-resources/q05-bitmap-cache-mode.md#q05-b03)。
- [ ] B04 默认工厂、OOM 输出与引用交付；[判据](../../reviews/m03-resources/q05-bitmap-cache-mode.md#q05-b04)。
- [ ] B05 动画替换、比例边界及消费；[判据](../../reviews/m03-resources/q05-bitmap-cache-mode.md#q05-b05)。
- [ ] B06 清零、OOM 和数组 ABI；[判据](../../reviews/m03-resources/q05-bitmap-cache-mode.md#q05-b06)。
- [ ] B07 重载发射与归堆；[判据](../../reviews/m03-resources/q05-bitmap-cache-mode.md#q05-b07)。
- [ ] B08 定位调用及缓冲范围；[判据](../../reviews/m03-resources/q05-bitmap-cache-mode.md#q05-b08)。
- [ ] B09 匹配释放、异常配置及堆来源；[判据](../../reviews/m03-resources/q05-bitmap-cache-mode.md#q05-b09)。
- [ ] S01 PCH、计量配置及归账；[判据](../../reviews/m03-resources/q05-bitmap-cache-mode.md#q05-s01)。
- [ ] S02 有效包含、布局与消费；[判据](../../reviews/m03-resources/q05-bitmap-cache-mode.md#q05-s02)。
- [x] <a id="q05-reconciliation"></a>[组末局部双向对账](../../reviews/m03-resources/q05-bitmap-cache-mode.md#q05-reconciliation)（不替代正式门）。
