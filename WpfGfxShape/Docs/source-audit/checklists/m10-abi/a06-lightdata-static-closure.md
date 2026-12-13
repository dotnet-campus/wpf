# M10 A06 — 光源数据静态收口

[原账](checklist-001.md#a06-task) · [权威账](index.md#a06-closeout) · [差集](static-open-difference.md#closeout-delta) · [动态](../../reviews/m01-av/index.md#m10-a06-closeout-next)。复用 [P20 支持](a06-p20-shared-support.md#evidence)、[P21 对账](a06-p21-reconciliation.md#evidence)：两原键，源 26＋头 9 个既有显式键，不重审。

`api_lightdata.h:26–35` 实见 `CMILLightData` public 单一分配宏调用点，无局部条件；以下六个定义按调用点×`MemUtils.h` 物理行登记。共用 [A10 分配合同](a10-shader-static-closure.md#allocation)；ProcessHeap 与 `Mt(CMILLightData)` 是该类绑定，不重计宏源和被调实现。

- [x] `A06b:33@222` `void* __cdecl operator new(size_t)` — 传字节数并回传分配结果，不清零。
- [x] `A06b:33@223` `void* __cdecl operator new[](size_t)` — 同计量堆，不计算元素数。
- [x] `A06b:33@224` `void __cdecl operator delete(void*)` — 原指针交同堆，未另判空。
- [x] `A06b:33@225` `void __cdecl operator delete[](void*)` — 同堆释放，不逐元素操作。
- [x] `A06b:33@226` `void* __cdecl operator new(size_t, void*)` — 只回传原址。
- [x] `A06b:33@227` `void __cdecl operator delete(void*, void*)` — 配对仍释放至同堆，不假定实际触发。

**消费及候选边界。** `api.vcxproj:66` 列源；P20 已读 `api_include.h:68–72` 的 A07 → A06 → A15 文本接线。`api_rendercontext.h:106` 按值内嵌 LightData，结合 P17 的 drawingcontext Reset 是实际成员消费线索，不是选择标量/placement 重载的证据。P20 的精确 `new CMILLightData` 未命中；候选沿 [P17](a06-p17-light-lifetime.md#evidence) 的生产根类型及寿命有界搜索，仅能确认未绑定到对等聚合对象，A07 已见的分类型托管光源不证明有此类的整对象借用、复制或配对分配合同。不判全候选缺实现。

<a id="a06-disposition"></a>
静态父项可结转：35＋6＝41，+6 定位／+6 Reviewed；支持、DBG 分支、共享宏源与 A07/A15 消费皆不重复计。A06-NE01–08 保留。实际预处理、计量堆/ABI、部署后的寿命和候选绑定待授权；须核两架构有效布局、真实调用路径、失败配对和复制后的借用责任，不能由源码文本判等价。四格 `NotRun`，`Stage3=GlobalLocked`。
