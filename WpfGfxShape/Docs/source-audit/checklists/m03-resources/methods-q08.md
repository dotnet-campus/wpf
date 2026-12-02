# M03/B/Q08 画刷基类完整签名与支持

[任务](checklist-001.md#q08-expansion) · [原队列](../../plans/m03-resources/queue-001.md#L18) · [物理登记](../../inventory/m03-resources/files-001.md#L26) · [组账](../../reviews/m03-resources/q08-brush.md)。F015 `brush.cpp:1–146`，F016 `brush.h:1–210`，分段全读。下列成员均归 `CMilBrushDuce`，每文件物理定义顺序登记；无本地条件定义。六个堆成员归 F016:28 的调用点，`MemUtils.h:229–235` 只引用；计量开关不改变签名。

- [x] <a id="q08-b01"></a>B01 · F016:M008 `__override virtual bool IsOfType(MIL_RESOURCE_TYPE type) const` · 37–40。[证据](../../reviews/m03-resources/q08-brush.md#q08-b01)
- [x] B01 · F016:M009 `virtual bool RealizationMayNeedNonPow2Tiling(__in_ecount(1) const BrushContext* pBrushContext) const` · 59–66。[证据](../../reviews/m03-resources/q08-brush.md#q08-b01)
- [x] B01 · F016:M010 `virtual bool RealizationWillHaveSourceClip() const` · 68–71。[证据](../../reviews/m03-resources/q08-brush.md#q08-b01)
- [x] B01 · F016:M011 `virtual bool RealizationSourceClipMayBeEntireSource(__in_ecount(1) const BrushContext* pBrushContext) const` · 73–80。[证据](../../reviews/m03-resources/q08-brush.md#q08-b01)
- [x] B01 · F016:M013 `virtual bool IsConstantOpaque()` · 94–97。[证据](../../reviews/m03-resources/q08-brush.md#q08-b01)
- [x] <a id="q08-b02"></a>B02 · F016:M007 `CMilBrushDuce(__in_ecount(1) CComposition*)` · 30–33。[证据](../../reviews/m03-resources/q08-brush.md#q08-b02)
- [x] B02 · F016:M012 `virtual BOOL HasRealizationContextChanged(IN const BrushContext* pBrushContext) const` · 82–87。[证据](../../reviews/m03-resources/q08-brush.md#q08-b02)
- [x] B02 · F016:M014 `virtual void FreeRealizationResources()` · 117–119。[证据](../../reviews/m03-resources/q08-brush.md#q08-b02)
- [x] B02 · F016:M015 `override BOOL OnChanged(CMilSlaveResource* pSender, NotificationEventArgs::Flags e)` · 123–130。[证据](../../reviews/m03-resources/q08-brush.md#q08-b02)
- [x] <a id="q08-b03"></a>B03 · F016:M016 `DOUBLE GetDouble(DOUBLE rBase, const CMilSlaveDouble* pResource)` · 137–145。[证据](../../reviews/m03-resources/q08-brush.md#q08-b03)
- [x] B03 · F016:M018 `MilColorF* GetColor(MilColorF* pclBase, CMilSlaveColor* pResource)` · 170–180。[证据](../../reviews/m03-resources/q08-brush.md#q08-b03)
- [x] B03 · F016:M019 `MilPoint2D* GetPoint(MilPoint2D* ppt, CMilSlavePoint* pResource)` · 182–192。[证据](../../reviews/m03-resources/q08-brush.md#q08-b03)
- [x] <a id="q08-b04"></a>B04 · F016:M017 `static HRESULT GetOpacity(DOUBLE rBase, __in_ecount(1) CMilSlaveDouble* pResource, __out_ecount(1) FLOAT* pOpacity)` · 147–168；独占。[证据](../../reviews/m03-resources/q08-brush.md#q08-b04)
- [x] <a id="q08-b05"></a>B05 · F015:M001 `CMilBrushDuce::~CMilBrushDuce()` · 25–28；F016:103 virtual；独占。[证据](../../reviews/m03-resources/q08-brush.md#q08-b05)
- [x] <a id="q08-b06"></a>B06 · F015:M002 `HRESULT CMilBrushDuce::GetRealizer(__in_ecount(1) const BrushContext* pBrushContext, __deref_out_ecount(1) CBrushRealizer** ppBrushRealizer)` · 40–63；F016:43–46 virtual，独占。[证据](../../reviews/m03-resources/q08-brush.md#q08-b06)
- [x] <a id="q08-b07"></a>B07 · F015:M003 `HRESULT CMilBrushDuce::GetBrushRealizationNoRef(__in_ecount(1) const BrushContext* pBrushContext, __deref_out_ecount_opt(1) CMILBrush** ppBrushRealizationNoRef)` · 79–144；F016:89–92，独占。[证据](../../reviews/m03-resources/q08-brush.md#q08-b07)
- [x] <a id="q08-b08"></a>B08 · F016:M001 `__allocator inline __bcount(cb) void* __cdecl operator new(size_t cb)` · 28 → 宏:230。[证据](../../reviews/m03-resources/q08-brush.md#q08-b08)
- [x] B08 · F016:M002 `__allocator inline __bcount(cb) void* __cdecl operator new[](size_t cb)` · 28 → 宏:231。[证据](../../reviews/m03-resources/q08-brush.md#q08-b08)
- [x] <a id="q08-b09"></a>B09 · F016:M003 `inline void __cdecl operator delete(void* pv)` · 28 → 宏:232。[证据](../../reviews/m03-resources/q08-brush.md#q08-b09)
- [x] B09 · F016:M004 `inline void __cdecl operator delete[](void* pv)` · 28 → 宏:233。[证据](../../reviews/m03-resources/q08-brush.md#q08-b09)
- [x] <a id="q08-b10"></a>B10 · F016:M005 `inline __bcount(cb) void* __cdecl operator new(size_t cb, __bcount(cb) void* pv)` · 28 → 宏:234；独占。[证据](../../reviews/m03-resources/q08-brush.md#q08-b10)
- [x] <a id="q08-b11"></a>B11 · F016:M006 `inline void __cdecl operator delete(void* pv, void*)` · 28 → 宏:235；独占。[证据](../../reviews/m03-resources/q08-brush.md#q08-b11)

- [x] <a id="q08-s01"></a>S01 · F015:1–24,29–39,64–78,145–146：PCH、计量、注释与空白；无额外方法，独占。[证据](../../reviews/m03-resources/q08-brush.md#q08-s01)
- [x] <a id="q08-s02"></a>[证据](../../reviews/m03-resources/q08-brush.md#q08-s02) · S02 · F016:1–27,29,34–36,41–58,67,72,81,88–93,98–116,120–122,131–136,146,169,181,193–210：声明、纯虚约束、拥有/借用成员与包含。无本地自由函数、模板或匿名体；纯虚声明不计，派生/候选/共享本体不迁入。

<a id="q08-open-evidence"></a>

- [ ] B01 类型及能力消费、ABI；[判据](../../reviews/m03-resources/q08-brush.md#q08-b01)。
- [ ] B02 置脏、派生释放及通知消费；[判据](../../reviews/m03-resources/q08-brush.md#q08-b02)。
- [ ] B03 动画取值、借用及 ABI；[判据](../../reviews/m03-resources/q08-brush.md#q08-b03)。
- [ ] B04 不透明度边界及真实消费者；[判据](../../reviews/m03-resources/q08-brush.md#q08-b04)。
- [ ] B05 析构引用及借用期限；[判据](../../reviews/m03-resources/q08-brush.md#q08-b05)。
- [ ] B06 缓存、引用及失败输出；[判据](../../reviews/m03-resources/q08-brush.md#q08-b06)。
- [ ] B07 脏位重试、借用及实际混合；[判据](../../reviews/m03-resources/q08-brush.md#q08-b07)。
- [ ] B08 继承分配、清零及实际发射；[判据](../../reviews/m03-resources/q08-brush.md#q08-b08)。
- [ ] B09 归堆、重载及 ABI；[判据](../../reviews/m03-resources/q08-brush.md#q08-b09)。
- [ ] B10 定位调用及缓冲；[判据](../../reviews/m03-resources/q08-brush.md#q08-b10)。
- [ ] B11 匹配释放与堆源；[判据](../../reviews/m03-resources/q08-brush.md#q08-b11)。
- [ ] S01 PCH、计量与归账；[判据](../../reviews/m03-resources/q08-brush.md#q08-s01)。
- [ ] S02 实际包含及所有权布局；[判据](../../reviews/m03-resources/q08-brush.md#q08-s02)。
- [x] <a id="q08-reconciliation"></a>[组末局部对账](../../reviews/m03-resources/q08-brush.md#q08-reconciliation)（不替代正式验收）。
