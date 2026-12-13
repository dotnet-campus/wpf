# M10 A09 — 渲染状态静态收口

[原账](checklist-001.md#a09-task) · [权威账](index.md#a09-closeout) · [差集](static-open-difference.md#closeout-delta) · [动态](../../reviews/m01-av/index.md#m10-a09-closeout-next)。[P08](a09-renderstate.md#p08) 两原键至 EOF，10 个显式定义的盘点与评审双向一致，全部复用。

## CMILRenderState 的 9 个宏定义

`api_renderstate.h:101–109`：分配为私有，COM 转发为公开。`@` 后是宏体物理行，共用 [A10 的分配／COM 本体证据](a10-shader-static-closure.md#allocation)及 [A09-P07 下游](a09-renderstate.md#p07)，不重复计共享实现。这里绑定各自的 ProcessHeap／`Mt(CMILRenderState)` 与 `CMILRenderState` 的转发槽；调用点无局部条件分支。

- [x] `A09b:104@222` `void* __cdecl operator new(size_t)` — 原字节数交计量堆，返回分配结果，不清零。
- [x] `A09b:104@223` `void* __cdecl operator new[](size_t)` — 同堆同 meter；不计算元素数。
- [x] `A09b:104@224` `void __cdecl operator delete(void*)` — 原指针交同堆，不额外判空。
- [x] `A09b:104@225` `void __cdecl operator delete[](void*)` — 同堆释放，不遍历元素。
- [x] `A09b:104@226` `void* __cdecl operator new(size_t, void*)` — 原址返回，不分配或校验。
- [x] `A09b:104@227` `void __cdecl operator delete(void*, void*)` — 配对错误退场仍走同堆释放，不推实际命中。
- [x] `A09b:109@54` `ULONG AddRef()` — 单次转发，返回内部引用计数。
- [x] `A09b:109@55` `ULONG Release()` — 单次转发，终引用退场属内部实现。
- [x] `A09b:109@56` `HRESULT QueryInterface(REFIID, void**)` — 原样转发 IID 和出参，底层处理身份及引用；宏内 `HrFindInterface` 仅声明，配既有 A09a:149。

**生产与候选边界。** `api.vcxproj:42–53,62` 列源并以 `precomp.hpp` 做 PCH Use/Create；`api_include.h:69` 汇入头。WpfGfx 搜精确 `CMILRenderState::Create` 仅现本源注释及定义，不据此排除其他调用形态。复用 [NE03](a09-renderstate.md#a09-ne03)／[NE04](a09-renderstate.md#a09-ne04) 的 Abi 有界搜索及 K1 对照：候选绘图读上下文快照，K1 的工厂／位图 QI 有各自实例，不是此渲染状态对象的 COM 槽或计量堆入口；不裁定全候选缺实现。

<a id="a09-disposition"></a>
静态父项可结转：2 原文件，原 9 源＋1 头显式键，补 6 分配＋3 COM，按调用点×宏体去重；+9 定位／+9 静态 Reviewed，A09 **19／19**。有效 PCH/SDK、作为实际调用的分配、计量堆错误、引用／缓存及双架构 ABI 仍归 A09-NE01–05。后续须冻结实际配置核预处理、布局与槽，再在获授权时取失败、末次释放与重复设置的观察；本轮仅静态处置，不勾正式验收。四格 `NotRun`，`Stage3=GlobalLocked`。
