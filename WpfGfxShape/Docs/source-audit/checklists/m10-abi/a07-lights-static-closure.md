# M10 A07 — 光源对象静态收口

[原账](checklist-001.md#a07-task) · [权威账](index.md#a07-closeout) · [差集](static-open-difference.md#closeout-delta) · [动态](../../reviews/m01-av/index.md#m10-a07-closeout-next)。复用 [P14](a07-p14-reconciliation.md#evidence) 两原键及既有 15 源＋6 头签名；[P13](a07-p13-shared-support.md#evidence) 的四组计量及 DBG 状态不计方法。

`api_lights.h:79–85,120–126,160–166,217–223` 四个派生类各有公开调用点，无局部预处理条件，分别使用自身 meter 与同一 ProcessHeap，没有类内 COM 转发宏。共同合同见 [A10](a10-shader-static-closure.md#allocation)：@222/@223 传原字节数、返回结果、不清零；@224/@225 直传原指针给同堆、无元素遍历；@226 仅回传原址；@227 配对仍释放至同堆，不推断实际命中或外部地址可用。以下逐键归所属类，`@` 后为 `MemUtils.h` 物理行，不重复计共享实现。

### CMILLightAmbient
- [x] `A07b:85@222` `void* __cdecl operator new(size_t)`
- [x] `A07b:85@223` `void* __cdecl operator new[](size_t)`
- [x] `A07b:85@224` `void __cdecl operator delete(void*)`
- [x] `A07b:85@225` `void __cdecl operator delete[](void*)`
- [x] `A07b:85@226` `void* __cdecl operator new(size_t, void*)`
- [x] `A07b:85@227` `void __cdecl operator delete(void*, void*)`

### CMILLightDirectional
- [x] `A07b:126@222` `void* __cdecl operator new(size_t)`
- [x] `A07b:126@223` `void* __cdecl operator new[](size_t)`
- [x] `A07b:126@224` `void __cdecl operator delete(void*)`
- [x] `A07b:126@225` `void __cdecl operator delete[](void*)`
- [x] `A07b:126@226` `void* __cdecl operator new(size_t, void*)`
- [x] `A07b:126@227` `void __cdecl operator delete(void*, void*)`

### CMILLightPoint
- [x] `A07b:166@222` `void* __cdecl operator new(size_t)`
- [x] `A07b:166@223` `void* __cdecl operator new[](size_t)`
- [x] `A07b:166@224` `void __cdecl operator delete(void*)`
- [x] `A07b:166@225` `void __cdecl operator delete[](void*)`
- [x] `A07b:166@226` `void* __cdecl operator new(size_t, void*)`
- [x] `A07b:166@227` `void __cdecl operator delete(void*, void*)`

### CMILLightSpot
- [x] `A07b:223@222` `void* __cdecl operator new(size_t)`
- [x] `A07b:223@223` `void* __cdecl operator new[](size_t)`
- [x] `A07b:223@224` `void __cdecl operator delete(void*)`
- [x] `A07b:223@225` `void __cdecl operator delete[](void*)`
- [x] `A07b:223@226` `void* __cdecl operator new(size_t, void*)`
- [x] `A07b:223@227` `void __cdecl operator delete(void*, void*)`

**消费与候选。** `api.vcxproj:65` 列源，`api_include.h:70` 汇头。WpfGfx 搜索四个 `new CMILLight…` 的直接拼写未见匹配；`core/resources/{ambientlight,directionallight,pointlight,spotlight}.h:67/66/67/67` 所见是按值内嵌实现，不证明动态重载调用。候选 Core 查四种 `Generated*LightResource`，`Generated3DResources.cs:261–264` 定位按资源类型区分的托管类，不是原实现内嵌或类内计量堆入口；无同名或路径不同不推全候选缺实现。

<a id="a07-disposition"></a>
两原键静态收口：既有 21 键不重审，补 4×6 个互异键，+24 定位／+24 Reviewed，A07 **45／45**。A07-NE01–06 不关闭；实际分配选择、计量堆/失败释放、DBG 布局、候选绑定及双架构 ABI 待授权后用有效预处理、符号与消费路径核实，必要时观察失败和配对退场。四格 `NotRun`，`Stage3=GlobalLocked`。
