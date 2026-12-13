# M10／A／A03-P05 `CMILBrushSolid` placement 分配与释放

<a id="a03-p05-evidence"></a>

唯一 owner `M10-S2-A03`。[首片盘点](a03-solid-inventory.md#a03-solid-inventory) · [原签名账](checklist-001.md#a03-p05-placement) · [M10 权威账](index.md#a03-local) · [唯一动态续接](../../reviews/m01-av/index.md#m10-a03-solid-next)。只审 `core/api/api_brush.h`（A03b）`:59` 的两个既有键；`:59` 是类内私有 `DECLARE_METERHEAP_ALLOC(ProcessHeap, Mt(CMILBrushSolid))` 调用点。按原物理路径、限定签名、局部条件去重；两体均无局部显式条件。原生路径相对 `src/Microsoft.DotNet.Wpf/src/WpfGfx/`，候选路径相对 `WpfGfxShape/Code/WpfGfxShape/`。

## 逐签名证据

<a id="a03-p05-new"></a>

- **`A03b:59` `void * __cdecl CMILBrushSolid::operator new(size_t cb, void *pv)`**：`shared/util/UtilLib/MemUtils.h:226`，`inline`，返回和指针参数均带 `__bcount(cb)` 注记。体为 `return pv; cb;`，返回调用方给定的地址；后置 `cb;` 不执行。没有分配、清零、空值、大小或对齐检查，也不在运算符体内构造对象；可写、容量及对齐由调用方满足。不是 `MemUtils.h:215` 的全局 placement 声明，也不是 `:234` 的清零宏体。K3 的 `Abi/NativeImmediateSolidRealization.cs:136–149` 分配自己的固定大小 owner，不收调用方存储；`:230–236` 取 `&BrushTable` 是借用视图而非 placement 构造。

<a id="a03-p05-delete"></a>

- **`A03b:59` `void __cdecl CMILBrushSolid::operator delete(void *pv, void *)`**：`MemUtils.h:227`，`inline`，第二个参数无名且未用；体把第一个 `pv` 交给 `WPFFree(ProcessHeap, pv)`，不析构、不返回状态。它不是全局 placement delete 的空操作，也不是 P04 的单参 delete 键。作为匹配的 placement 释放重载，是否在构造失败时被选中取决于实际 new 表达式和有效编译语义；文本只表明一旦进入该体就走同堆释放路径，不能把任意借用地址当作该堆的分配块。K3 `NativeImmediateSolidRealization.cs:122–134` 的 `Destroy` 释放自己拥有的 `Instance`，不是这一失败回滚协议，也不释放内嵌借用视图。

## 共享支持、搜索与待证

- `MemUtils.h:221–227,241–244`：placement new 不使用堆和计量参数；placement delete 使用 `ProcessHeap`，不传计量标签。[P04 共享释放路径](a03-p04-ordinary-allocation.md#a03-p04-evidence)仅回链：有效堆下空指针不进入 `HeapFree`，计量／诊断选择不拆本包的两个定义。`A03a:53` 是普通 `new CMILBrushSolid(pFactory)`，只回链 [P01](a03-p01-create-lifetime.md#a03-p01-create)，不作为 placement 调用证据。
- 原生根限深搜索 `new\s*\([^;]*\)\s*CMILBrushSolid|operator\s+(new|delete)\s*\([^;]*CMILBrushSolid`；候选生产根搜索 `CMILBrushSolid|placement\s+(new|delete)`：均无命中。未排除别名、宏或生成调用；[K3](../../plans/m10-abi/mapping.md#L13) 仅核上述 owner 与借用边，不以同名缺失判 `NotImplemented`，不宣布等价或故障。

<a id="a03-p05-ne01"></a>

两键为 `SourceLocated / NeedsEvidence(mapping) / Reviewed / NeedsEvidence(finding)`（有限静态）。实际调用与存储来源、大小/对齐和失败释放配对、K3 生产绑定、有效宏／SDK 与 x86/x64 ABI 留原 [A03-NE01](a03-solid-inventory.md#a03-solid-support)，不关闭、不另派；另获授权后沿实际调用确认。

<a id="a03-solid-finite-reconciliation"></a>

## Solid 首片对账（仅文档）

以[启动盘点](a03-solid-inventory.md#a03-solid-inventory)为定位集合，对照[原签名账](checklist-001.md#a03-task) P01–P04 的既有勾选和本包两键。以下 CPP／头位置比较显式体；同一宏调用点按签名分别比较，不按行数计数。

| 批 | 显式体 | 宏体 | 小计 |
|---|---|---|---:|
| P01 | A03a:35,40,44；A03b:40 | — | 4 |
| P02 | A03a:95,103,111；A03b:67,72 | — | 5 |
| P03 | A03a:131 | A03b:63 `AddRef`、`Release`、`QueryInterface` | 4 |
| P04 | — | A03b:59 常规标量／数组 `new`、`delete` | 4 |
| P05 | — | A03b:59 placement `new(size_t, void *)`、`delete(void *, void *)` | 2 |

五批 **5／5**，合计 **19** 个互异键：**10 显式（7 CPP＋3 头）＋9 宏体（3 COM＋6 分配）**。定位集合与本次结转后的 Reviewed 集合双向差集均为 0，重复为 0；7 条配对声明、共享被调体及支持边净增 0。仅 P05 净增 **+0 已定位／+2 有限静态 Reviewed**，A03 **19／17 → 19／19**，首片未审 **2 → 0**；M10 **54／52 → 54／54**。

有限对账只覆盖 `A03a:1–150`、`A03b:1–88`。`A03a:151–1081` 与 `A03b:89–559` 未盘点；下一窗只在动态索引登记，不在本包启动。A03 仍 `PendingExpansion`，M10 物理分母仍 51 组／70 文件，完整方法分母仍 `Unknown / MethodInventoryIncomplete`；正式门不动。x86 Native、x64 Native、x86 Managed、x64 Managed 均 `NotRun`，`Stage3=GlobalLocked`。
