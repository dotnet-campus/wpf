# A16-P43 宏内联键盘点

Owner `M10-S2-A16` · [领取](a16-p42-support.md#next) · [签名账](checklist-001.md#a16-task) · [权威账](index.md#a16-local) · [动态](../../reviews/m01-av/index.md#m10-a16-p43-next)。仅 `core/api/exports.cpp:628–629` 的 `CManagedStreamWrapper`；键用调用点＋宏体物理行区分同址方法。

| 调用点 | 宏体锚点 | 方法签名（均为 `CManagedStreamWrapper` 成员） |
| --- | --- | --- |
| :628 | `common/shared/milcom.h:54` | `ULONG AddRef()` |
| :628 | `common/shared/milcom.h:55` | `ULONG Release()` |
| :628 | `common/shared/milcom.h:56–57` | `HRESULT QueryInterface(REFIID, void**)` |
| :629 | `shared/util/UtilLib/MemUtils.h:222` | `void* operator new(size_t)` |
| :629 | `shared/util/UtilLib/MemUtils.h:223` | `void* operator new[](size_t)` |
| :629 | `shared/util/UtilLib/MemUtils.h:224` | `void operator delete(void*)` |
| :629 | `shared/util/UtilLib/MemUtils.h:225` | `void operator delete[](void*)` |
| :629 | `shared/util/UtilLib/MemUtils.h:226` | `void* operator new(size_t, void*)` |
| :629 | `shared/util/UtilLib/MemUtils.h:227` | `void operator delete(void*, void*)` |

`api_base.h:45–48` 的 HrFindInterface 是声明，回连 :717；与显式构析、A16 自由导出及上游宏定义不重复。九键仅 `SourceLocated / NotReviewed`（源码宏体可定位），有效编译配置、候选映射与实际绑定仍待证。+9／+0，A16 **66／57**、M10 **362／353**；显式子集 **57／57** 不变，正式门及分母不动，四格 `NotRun`，`Stage3=GlobalLocked`。

<a id="next"></a>
唯一后继 A16-P44：只审 :628@54、:628@55、:628@56 三个 COM 内联转发与候选对应槽。
