# M05 Q10：位图来源 → 采样关联 → 回收

[组门](checklist-001.md#L51) · [类进度](class-progress.md) · [Q09 缓存消费者](methods-q09.md#q09-entry)。F019=`core/sw/swlib/SwBitmapColorSource.cpp`，F020=`core/sw/SwBitmapColorSource.h`。仅正常兼容性静态审查；四格 NotRun，Stage3GlobalLocked。

<a id="q10-lifetime"></a>
## B01 · `CSwBitmapColorSource` 参数布局与来源寿命

| F020 类型（均嵌套于 `CSwBitmapColorSource`） | 本地职责 |
|---|---|
| `CacheContextParameters`（53–57） | 预滤开关和只读 creator 指针；不把它当已证缓存键。 |
| `CacheFormatParameters`（59–62） | 纹理格式，与 Q09 格式分槽对应。 |
| `CacheSizeLayoutParameters`（64–70） | 宽高、子矩形标志及包含范围；Q09 当前实际匹配宽高。 |
| `CacheParameters`（76–80） | 组合格式与尺寸布局，无额外字段。 |
| `InternalRealizationParameters`（96–103） | 原始位图宽高，仅 realization 使用，不混入缓存键。 |
| `RealizationParameters`（118–122） | 组合缓存参数及原始位图尺寸。 |

六项均为有体结构、无显式方法；不计入方法完成类，不造隐式构析签名。

- [x] `HRESULT CSwBitmapColorSource::Create(__in_ecount_opt(1) IWGXBitmap *pBitmap, __deref_out_ecount(1) CSwBitmapColorSource ** const ppSwBitmapCS)` · F019:294–312 ↔ F020:148–151 · [B01](#q10-lifetime)：分配后增加交出引用；分配失败返回原 HRESULT，输出为空。
- [x] `CSwBitmapColorSource::CSwBitmapColorSource(__in_ecount_opt(1) IWGXBitmap *pBitmap)` · F019:324–341 ↔ F020:157–159 · [B01](#q10-lifetime)：借用位图，尺寸设未实现哨兵、realization 和源置空、token 为零；DBG 留不持引用的观察对象。
- [x] `CSwBitmapColorSource::~CSwBitmapColorSource()` · F019:353–356 ↔ F020:160 · [B01](#q10-lifetime)：归还持有的实现位图引用，不释放借用的原位图或当前来源。
- [x] `void CSwBitmapColorSource::CheckValidRealization()` · F019:369–381 ↔ F020:229 · [B01](#q10-lifetime)：仅已验证且有原位图时比较当前 uniqueness token，不一致就清有效标志，不立即释放位图。
- [x] `void CSwBitmapColorSource::SetBitmapAndContext(__in_ecount(1) IWGXBitmapSource *pBitmapSource, __in_ecount(1) const RealizationParameters &oRealizationParams)` · F019:392–441 ↔ F020:241–244 · [B01](#q10-lifetime)：先检查 token，再记不增引用的源及格式、预滤和真实范围；DBG 检查源变化前提，非 DBG 不执行该断言块。

无独立设备操作或锁。**Q10-NE01（owner M05/Q10）**：候选边界仍为 Q09 所核 `SoftwareBrushRealization.cs:20–37` 的捕获入口；此片不据此认定原 token 或所有权模型已迁移。按相同源反复实现、源 token 改变、格式/尺寸不同的实际选用结果与引用寿命验收，先追后续计算尺寸、创建与刷新。分配宏与其他成员另片。

<a id="q10-derive"></a>
## B02 · 实现参数与来源分派

- [x] `void CSwBitmapColorSource::ComputeRealizationSize(__inout_ecount(1) CMatrix<CoordinateSpace::RealizationSampling,CoordinateSpace::Device> *pmatBitmapToSampleSpace, bool fPrefilterEnabled, REAL rPrefilterThreshold, __inout_ecount(1) RealizationParameters &oRealizationParams)` · F019:172–209 ↔ F020:190–195 · [B02](#q10-derive)：启用预滤时由矩阵按原尺寸和阈值计算目标尺寸并调整映射；关闭则保留原尺寸；实现范围从零到目标宽高，不是子矩形。
- [x] `HRESULT CSwBitmapColorSource::ComputeRealizationParameters(__inout_ecount(1) IWGXBitmapSource *pIBitmapSource, __inout_ecount(1) CMatrix<CoordinateSpace::RealizationSampling,CoordinateSpace::Device> *pmatBitmapToSampleSpace, __in_ecount(1) CColorSourceCreator const *pCSCreator, bool fPrefilterEnabled, REAL rPrefilterThreshold, __out_ecount(1) RealizationParameters &oRealizationParams, __out_ecount(1) bool &fNeedsRealization)` · F019:220–282 ↔ F020:207–215 · [B02](#q10-derive)：先问源格式，再由 creator 以不强制 alpha 选兼容格式；取源尺寸并计算范围。格式或范围尺寸不同才设置需要实现；源查询 HRESULT 透传。
- [x] `HRESULT CSwBitmapColorSource::DeriveFromBitmapAndContext(__inout_ecount(1) IWGXBitmapSource *pIBitmap, __inout_ecount(1) CMatrix<CoordinateSpace::RealizationSampling,CoordinateSpace::Device> *pmatBitmapToSampleSpace, __in_ecount(1) CColorSourceCreator const *pCSCreator, bool fPrefilterEnabled, REAL rPrefilterThreshold, __inout_ecount_opt(1) IMILResourceCache *pICacheAlternate, __deref_out_ecount(1) IWGXBitmap **ppBitmap)` · F019:50–160 ↔ F020:137–145 · [B02](#q10-derive)：无 IWGXBitmap 接口则强制实现；需要实现时先取 Q09 缓存、失败改用栈上实现器，设置上下文并 Realize，成功后按包含范围左上修正矩阵；否则直接返回原位图。交出 AddRef 引用；临时 QI/缓存引用清理，不 Release 栈对象。失败不声称回滚已写矩阵。

无本地条件编译、设备操作或独立锁。候选实读 `SoftwareBrushRealization.cs:20–37` 仍只覆盖捕获入口。Q10-NE01 比较同/异格式、预滤开启/关闭、有无位图接口及缓存回退后的尺寸、矩阵和像素；缓存失败是否改走局部实现必须与匹配入口分别核对。实现体与格式转换见 B03。

<a id="q10-refresh"></a>
## B03 · 创建、转换、脏区刷新

- [x] `HRESULT CSwBitmapColorSource::CreateTexture()` · F019:452–477 ↔ F020:247 · [B03](#q10-refresh)：按实现尺寸和格式分配、持有并初始化系统内存位图；失败透传，本体不清已挂接的成员。
- [x] `HRESULT CSwBitmapColorSource::FillTexture()` · F019:488–596 ↔ F020:249 · [B03](#q10-refresh)：包装源，尺寸变时先用 Fant scaler，格式变时再转到目标格式且不抖动；包装后调用区域刷新。DBG 核前后尺寸，统一释放临时包装、工厂、scaler 和转换器。
- [x] `HRESULT CSwBitmapColorSource::FillTextureWithTransformedSource(__in_ecount(1) IWGXBitmapSource *pIBitmapSource)` · F019:632–720 ↔ F020:251–253 · [B03](#q10-refresh)：取脏区，按需要以跨文件 `ScaleIntervalToPrefiltered` 调整双轴，和实现范围取交，再以相对左上偏移更新；首个失败提前返回，已更新项不回滚。`NEVER` 仅包诊断调用。
- [x] `VOID CSwBitmapColorSource::GetDirtyRects(__deref_out_ecount(*pcDirtyRects) const MilRectU **const prgDirtyRects, __out_ecount(1) UINT *pcDirtyRects, __inout_ecount(1) CMilRectU *prcTempLocalStorage)` · F019:733–784 ↔ F020:255–259 · [B03](#q10-refresh)：有原位图时查询并传 token；无历史/空列表都以调用者临时矩形代表原尺寸整图，不用预滤尺寸。所返列表为借用。
- [x] `bool CSwBitmapColorSource::IsValid() const` · F019:796–800 ↔ F020:164 · [B03](#q10-refresh)：只判断实现位图是否存在，不等同内容有效位。
- [x] `bool CSwBitmapColorSource::IsOpaque() const` · F019:812–817 ↔ F020:170–171 · [B03](#q10-refresh)：按目标格式是否有 alpha 判断，不扫描通道值。
- [x] `HRESULT CSwBitmapColorSource::Realize()` · F019:830–890 ↔ F020:173–174 · [B03](#q10-refresh)：无目标则建，令内容无效并取当前 token 使首次刷新按全图；仅无效才刷新，成功才置有效。DBG 检查已有目标尺寸。

无独立设备或额外锁；下游更新体不扩审。Q10-NE01 比较首次全图、可靠历史下局部更新与无历史全图回退，核缩放先于格式转换、正常边缘与透明格式像素；B02 的候选捕获入口尚不能证明相同实现链。分配宏和物理归属见 B04。

<a id="q10-closeout"></a>
## B04 · 分配宏与局部组末

以下为 `CSwBitmapColorSource` 的成员，F020:155 调用点；宏来源沿用 [Q03 B02](methods-q03.md#q03-nearest-srgb)，[本批证据](#q10-closeout)。

- [x] `__allocator inline __bcount(cb) void * __cdecl operator new(size_t cb)` · 展开 222：本类 tag 在 ProcessHeap 分配并返回结果。
- [x] `__allocator inline __bcount(cb) void * __cdecl operator new[](size_t cb)` · 展开 223：同堆数组分配。
- [x] `inline void __cdecl operator delete(void *pv)` · 展开 224：同堆释放。
- [x] `inline void __cdecl operator delete[](void *pv)` · 展开 225：同堆数组释放。
- [x] `inline __bcount(cb) void * __cdecl operator new(size_t cb, __bcount(cb) void *pv)` · 展开 226：返回传入地址。
- [x] `inline void __cdecl operator delete(void *pv, void *)` · 展开 227：对应 placement 释放重载。

F019:34 附近的 PCH 与计量 tag 连接 `sw.vcxproj:67` 与 F020:155；`precomp.hpp:64` → `sw.h:71` → F020。F019 `ScaleIntervalToPrefiltered` 仅 extern，不计定义。F020 的基类引用计数不作为本地成员，DBG 字段归布局支持。共 **21 条定义（F019 手写 15、F020 展开 6）、1 个方法类、6 个布局结构、2 个支持片**。Q10-NE01 继续保留对应来源、刷新/像素、寿命及实际配置；局部对账不勾正式门，不阻塞 Q11。
