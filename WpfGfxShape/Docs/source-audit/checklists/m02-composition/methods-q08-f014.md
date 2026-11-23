# M02-S2-Q08：F014 `composition.h` 类内与宏定义清单

[组入口与支持](methods-q08.md) · [F013 类外签名](methods-q08-f013.md)

F014:1–524。11 个显式类内定义（隐式 inline）+ 8 个宏产生定义；静态 Reviewed 19/19，余 0（仅静态方法审查；正式验收待证）。排在 F013 B41 后，唯一领取见权威索引。宏生成的重载各以签名为去重键；基类实现、同一宏在其他类的实例化和语言隐式特殊成员不归本页。

<a id="regular-allocation-next"></a>

## B42 · 常规分配/释放（静态已审）
- [x] **M02-F014-M001** `__allocator inline __bcount(cb) void * __cdecl CComposition::operator new(size_t cb)` · h:73，`MemUtils.h:230` · [review](../../reviews/m02-composition/M02-F014-M001-M004.md)。
- [x] **M02-F014-M002** `__allocator inline __bcount(cb) void * __cdecl CComposition::operator new[](size_t cb)` · h:73，`MemUtils.h:231` · [review](../../reviews/m02-composition/M02-F014-M001-M004.md)。
- [x] **M02-F014-M003** `inline void __cdecl CComposition::operator delete(void *pv)` · h:73，`MemUtils.h:232` · [review](../../reviews/m02-composition/M02-F014-M001-M004.md)。
- [x] **M02-F014-M004** `inline void __cdecl CComposition::operator delete[](void *pv)` · h:73，`MemUtils.h:233` · [review](../../reviews/m02-composition/M02-F014-M001-M004.md)。

<a id="placement-allocation-next"></a>

## B43 · 定位分配/释放（静态已审）
- [x] **M02-F014-M005** `inline __bcount(cb) void * __cdecl CComposition::operator new(size_t cb, __bcount(cb) void *pv)` · h:73，`MemUtils.h:234` · [review](../../reviews/m02-composition/M02-F014-M005-M006.md)。
- [x] **M02-F014-M006** `inline void __cdecl CComposition::operator delete(void *pv, void*)` · h:73，`MemUtils.h:235` · [review](../../reviews/m02-composition/M02-F014-M005-M006.md)。

<a id="reference-forwarding-next"></a>

## B44 · 引用计数转发（静态已审）
- [x] **M02-F014-M007** `STDMETHOD_(ULONG, AddRef)(void) override` · `CComposition::AddRef`，h:80，`RefCountBase.h:75` · [review](../../reviews/m02-composition/M02-F014-M007-M008.md)。
- [x] **M02-F014-M008** `STDMETHOD_(ULONG, Release)(void) override` · `CComposition::Release`，h:80，`RefCountBase.h:76` · [review](../../reviews/m02-composition/M02-F014-M007-M008.md)。

<a id="marshal-time-next"></a>

## B45 · 封送与时间状态（静态已审）
- [x] **M02-F014-M009** `MilMarshalType::Enum CComposition::GetMarshalType() const` · h:114 · [review](../../reviews/m02-composition/M02-F014-M009-M011.md)。
- [x] **M02-F014-M010** `UTC_TIME CComposition::GetComposedTime() const` · h:117；含 `Assert` · [review](../../reviews/m02-composition/M02-F014-M009-M011.md)。
- [x] **M02-F014-M011** `static UTC_TIME CComposition::GetFrameLastComposed()` · h:120；静态数据定义 cpp:34 不计方法 · [review](../../reviews/m02-composition/M02-F014-M009-M011.md)。

<a id="factory-reference-next"></a>

## B46 · 工厂引用（独占，静态已审）
- [x] **M02-F014-M012** `__out_ecount(1) CMILFactory *CComposition::GetMILFactory()` · h:129–133 · [review](../../reviews/m02-composition/M02-F014-M012.md)。

<a id="component-state-next"></a>

## B47 · 组件及设备状态访问（静态已审）
- [x] **M02-F014-M013** `__out_ecount(1) CMilScheduleManager *CComposition::GetScheduleManager()` · h:135 · [review](../../reviews/m02-composition/M02-F014-M013-M014-M016.md)。
- [x] **M02-F014-M014** `virtual MilCompositionDeviceState::Enum CComposition::GetCompositionDeviceState() override` · h:165–168 · [review](../../reviews/m02-composition/M02-F014-M013-M014-M016.md)。
- [x] **M02-F014-M016** `__out CMilSlaveGlyphCache *CComposition::GetGlyphCache()` · h:228–231 · [review](../../reviews/m02-composition/M02-F014-M013-M014-M016.md)。

<a id="resource-state-next"></a>

## B48 · 通知标志与当前资源状态（静态已审）
- [x] **M02-F014-M015** `void CComposition::SetPendingBadShaderNotification()` · h:223–226 · [review](../../reviews/m02-composition/M02-F014-B48.md)。
- [x] **M02-F014-M017** `bool CComposition::GetLastForceSoftwareForProcessValue()` · h:238–241 · [review](../../reviews/m02-composition/M02-F014-B48.md)。
- [x] **M02-F014-M018** `CMilSlaveResource* CComposition::GetCurrentResourceNoRef()` · h:243 · [review](../../reviews/m02-composition/M02-F014-B48.md)。
- [x] **M02-F014-M019** `void CComposition::SetCurrentResource(CMilSlaveResource* pCurrentResourceNoRef)` · h:245 · [review](../../reviews/m02-composition/M02-F014-B48.md)。

纯虚声明 h:91/95/98/101/104 对应调度、开始、结束、关闭、zombie 钩子；子类定义仍归各自物理文件，`SubmitBatch` 也是继承接口边（F011），均不计 F014。其余非内联方法声明见 F013 配对定位。h:518–521 的 `DBG` 字段影响布局，不是定义批。
