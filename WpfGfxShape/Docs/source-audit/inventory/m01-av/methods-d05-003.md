# D05 方法source与映射 3/3：inline与宏

[上一页](methods-d05-002.md) · [类型/支持](types-d05-001.md) · [方法框](../../checklists/m01-av/methods-d05.md)

F077=src/Microsoft.DotNet.Wpf/src/WpfGfx/core/av/WmpEventHandler.h；H=同WpfGfx根shared/util/UtilLib/MemUtils.h；Q=common/shared/milcom.h。
source=SourceLocated；前三个显式inline与后九个宏定义均已逐段静态Reviewed，见[R053–R055](../../reviews/m01-av/M01-D05-R053-055.md)及各行独立报告；仅已知实体静态交付，不代表等价或支持闭包完成。候选A=Core/Av/MediaEventProxy.cs、B=Core/Av/IndependentMediaIdentity.cs，相对WpfGfxShape/Code/WpfGfxShape/。A:24–39/83–108仅分配释放相关，B:9–20仅身份相关；不是逐项等价，均UnmappedNeedsEvidence，不判缺实现。

| methodId | 完整签名 | 定义source | 分类/映射 |
|---|---|---|---|
| M01-F077-M001 | HRESULT STDMETHODCALLTYPE CWmpEventHandler::GetIDsOfNames(__in REFIID riid, __in_ecount(cNames) OLECHAR FAR *FAR *rgszNames, __in unsigned int cNames, __in LCID lcid, __out_ecount(cNames) DISPID FAR *rgDispId) | F077:50–56 | 显式STDMETHOD inline，返回E_NOTIMPL；B相关/UnmappedNeedsEvidence；Reviewed / [R053](../../reviews/m01-av/M01-D05-R053-055.md#r053--m01-f077-m001-getidsofnames)，I005 NeedsEvidence |
| M01-F077-M002 | HRESULT STDMETHODCALLTYPE CWmpEventHandler::GetTypeInfo(__in unsigned int iTInfo, __in LCID lcid, __out_ecount(1) ITypeInfo FAR *FAR *ppTInfo) | F077:58–62 | 显式STDMETHOD inline，返回E_NOTIMPL；B相关/UnmappedNeedsEvidence；Reviewed / [R054](../../reviews/m01-av/M01-D05-R053-055.md#r054--m01-f077-m002-gettypeinfo)，I005 NeedsEvidence |
| M01-F077-M003 | HRESULT STDMETHODCALLTYPE CWmpEventHandler::GetTypeInfoCount(__out_ecount(1) unsigned int FAR *pctinfo) | F077:64–68 | 显式STDMETHOD inline，返回E_NOTIMPL；B相关/UnmappedNeedsEvidence；Reviewed / [R055](../../reviews/m01-av/M01-D05-R053-055.md#r055--m01-f077-m003-gettypeinfocount)，I005 NeedsEvidence |
| M01-F077-M004 | __allocator inline __bcount(cb) void * __cdecl CWmpEventHandler::operator new(size_t cb) | F077:35→H:230 | 分配宏，WPFAllocClear(ProcessHeap,Mt(CWmpEventHandler),cb)；A相关/UnmappedNeedsEvidence；Reviewed / [R056](../../reviews/m01-av/M01-D05-R056-058.md#r056--m01-f077-m004)，I005 NeedsEvidence |
| M01-F077-M005 | __allocator inline __bcount(cb) void * __cdecl CWmpEventHandler::operator new[](size_t cb) | F077:35→H:231 | 数组分配宏；A相关/UnmappedNeedsEvidence；Reviewed / [R057](../../reviews/m01-av/M01-D05-R056-058.md#r057--m01-f077-m005)，I005 NeedsEvidence |
| M01-F077-M006 | inline void __cdecl CWmpEventHandler::operator delete(void *pv) | F077:35→H:232 | 单对象释放宏WPFFree；A相关/UnmappedNeedsEvidence；Reviewed / [R058](../../reviews/m01-av/M01-D05-R056-058.md#r058--m01-f077-m006)，I005 NeedsEvidence |
| M01-F077-M007 | inline void __cdecl CWmpEventHandler::operator delete[](void *pv) | F077:35→H:233 | 数组释放宏；A相关/UnmappedNeedsEvidence；Reviewed / [R059](../../reviews/m01-av/M01-D05-R059-061.md#r059--m01-f077-m007)，I005 NeedsEvidence |
| M01-F077-M008 | inline __bcount(cb) void * __cdecl CWmpEventHandler::operator new(size_t cb, __bcount(cb) void *pv) | F077:35→H:234 | placement清零宏memset；A相关/UnmappedNeedsEvidence；Reviewed / [R060](../../reviews/m01-av/M01-D05-R059-061.md#r060--m01-f077-m008)，I005 NeedsEvidence |
| M01-F077-M009 | inline void __cdecl CWmpEventHandler::operator delete(void *pv, void *) | F077:35→H:235 | placement释放宏WPFFree，非空操作；A相关/UnmappedNeedsEvidence；Reviewed / [R061](../../reviews/m01-av/M01-D05-R059-061.md#r061--m01-f077-m009)，I005 NeedsEvidence |
| M01-F077-M010 | ULONG STDMETHODCALLTYPE CWmpEventHandler::AddRef(void) | F077:37→Q:54 | COM inline宏→InternalAddRef；B身份及EventProxy引用相关/UnmappedNeedsEvidence；Reviewed / [R062](../../reviews/m01-av/M01-D05-R062-064.md#r062--m01-f077-m010)，I005 NeedsEvidence |
| M01-F077-M011 | ULONG STDMETHODCALLTYPE CWmpEventHandler::Release(void) | F077:37→Q:55 | COM inline宏→InternalRelease；B身份及EventProxy释放相关/UnmappedNeedsEvidence；Reviewed / [R063](../../reviews/m01-av/M01-D05-R062-064.md#r063--m01-f077-m011)，I005 NeedsEvidence |
| M01-F077-M012 | HRESULT STDMETHODCALLTYPE CWmpEventHandler::QueryInterface(REFIID riid, void **ppvObject) | F077:37→Q:56–57 | COM inline宏→InternalQueryInterface；B身份及EventProxy消费桥相关/UnmappedNeedsEvidence；Reviewed / [R064](../../reviews/m01-av/M01-D05-R062-064.md#r064--m01-f077-m012)，I005 NeedsEvidence |

宏实际文本已核，SDK宏/调用约定按声明合同归一化，不声称完成任何配置预处理。仅声明独立方法0；前置类型、MtExtern/MtDefine、WPP、隐式编译器成员及继承的外部方法不伪造methodId，支持闭包仍Unknown。known64=52+3+6+3，非全模块分母。
