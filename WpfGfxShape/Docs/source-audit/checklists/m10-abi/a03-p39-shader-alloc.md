# A03-P39 着色器分配宏五键

<a id="a03-p39-evidence"></a>

Owner `M10-S2-A03` · [范围](a03-p38-bitmap-alloc.md#a03-p39-scope) · [签名账](checklist-001.md#a03-p39-signatures) · [累计](index.md#a03-p39-local) · [动态](../../reviews/m01-av/index.md#m10-a03-p39-next)。按已核 `core/api/api_brush.h:519–521` 私有 `DECLARE_METERHEAP_ALLOC(ProcessHeap, Mt(CMILBrushShaderEffect))` 与 `shared/util/UtilLib/MemUtils.h:222–226` 配对。五体均无局部预处理条件；[P04](a03-p04-ordinary-allocation.md#a03-p04-evidence) 的 `PERFMETER`、`DBG` 和有效堆前提只作共享支持。

| `A03b:521` 的独立签名 | 合同 |
|---|---|
| `void * __cdecl CMILBrushShaderEffect::operator new(size_t cb)` | 宏 `:222` 将 `cb` 原样交给 `WPFAlloc(ProcessHeap, Mt(CMILBrushShaderEffect), cb)`，转出原始存储或空；不清零、不构造。构造及空分配失败转换仅回链 [P30](a03-p30-shader-lifetime.md#a03-p30-evidence)。 |
| `void * __cdecl CMILBrushShaderEffect::operator new[](size_t cb)` | 宏 `:223` 采用同一堆、标签与总字节数；不计算元素数、不初始化数组。 |
| `void __cdecl CMILBrushShaderEffect::operator delete(void *pv)` | 宏 `:224` 把首址交 `WPFFree(ProcessHeap, pv)`，不析构、不处理 effect 弱引用、不返回释放状态；有效堆下空值边沿 P04。 |
| `void __cdecl CMILBrushShaderEffect::operator delete[](void *pv)` | 宏 `:225` 同堆归还存储，不遍历元素、不解析数组 cookie。 |
| `void * __cdecl CMILBrushShaderEffect::operator new(size_t cb, void *pv)` | 宏 `:226` 原样返回 `pv`；后置 `cb;` 不执行，不分配、不验证容量、对齐或空值。 |

候选仅沿 [P04](a03-p04-ordinary-allocation.md#a03-p04-evidence)／[P05](a03-p05-placement.md#a03-p05-evidence) 已核的 K3 solid owner 分配／释放及内嵌借用片，不绑定着色器类的进程堆、数组消费或外部存储；不新增候选搜索，不判缺实现、等价或失败。实际调用、分配器／存储匹配、有效配置及双架构 ABI 留 [A03-NE01](a03-solid-inventory.md#a03-solid-support)。+0 定位／+5 有限静态 Reviewed；正式门不动。

<a id="a03-p40-scope"></a>

仅登记 [P40](../../reviews/m01-av/index.md#m10-a03-p40-next)：[第七窗](a03-remainder-seventh-window.md#a03-remainder-seventh-window) `A03b:521` 的 `void __cdecl CMILBrushShaderEffect::operator delete(void *pv, void *)`，核宏 `MemUtils.h:227`；另做 A03 既有定位与有限已审的差集对账。此处不审、不结转 P40。
