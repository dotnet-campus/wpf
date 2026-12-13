# M10／A／A03-P04 `CMILBrushSolid` 常规分配与释放

<a id="a03-p04-evidence"></a>

唯一 owner `M10-S2-A03`。[首片盘点](a03-solid-inventory.md#a03-solid-inventory) · [原签名账](checklist-001.md#a03-p04-ordinary-allocation) · [M10 权威账](index.md#a03-local) · [唯一动态续接](../../reviews/m01-av/index.md#m10-a03-solid-next)。仅 `core/api/api_brush.h`（A03b）`:59` 的四个既有键；按物理路径、限定签名和局部条件去重，`:59` 是调用点，不是单一方法键。排除两个 placement 键、P01–P03、A03 余窗及其他组。原生路径相对 `src/Microsoft.DotNet.Wpf/src/WpfGfx/`，候选路径相对 `WpfGfxShape/Code/WpfGfxShape/`。

## 逐签名证据

<a id="a03-p04-new"></a>

- **`A03b:59` `void * __cdecl CMILBrushSolid::operator new(size_t cb)`**：`shared/util/UtilLib/MemUtils.h:222`，类内私有 `DECLARE_METERHEAP_ALLOC`，无局部条件；`PERFMETER` 决定标签是否传入堆，诊断分支见下。将 `cb` 原样交给 `WPFAlloc(ProcessHeap, Mt(CMILBrushSolid), cb)`，返回原始存储或空，不清零、不造对象、不返回 HRESULT。`A03a:53–62` 的 `new` 表达式和空返回转 `E_OUTOFMEMORY` 属 [P01](a03-p01-create-lifetime.md#a03-p01-create)，此处只回链。K3 `Abi/NativeImmediateSolidRealization.cs:136–149` 按固定 `sizeof(Instance)` 零分配 realizer owner，并取得首引用；没有本键的调用方字节数、显式进程堆／计量参数、空返回分支或本地 OOM 转换，不是直接对应。

<a id="a03-p04-new-array"></a>

- **`A03b:59` `void * __cdecl CMILBrushSolid::operator new[](size_t cb)`**：`MemUtils.h:223`，同一私有宏调用，无局部条件，走同一 `PERFMETER`／诊断分支。仍把 `cb` 当总字节数交给同一 `WPFAlloc`，不乘元素数、不清零、不初始化数组元素，失败同样转出空；编译器如何计算字节数或布置数组 cookie 不由此体给出。K3 `NativeImmediateSolidRealization.cs:10–19,136–149` 只见一个固定大小 owner，内嵌 solid 视图不是数组证据，未绑定数组分配入口。

<a id="a03-p04-delete"></a>

- **`A03b:59` `void __cdecl CMILBrushSolid::operator delete(void *pv)`**：`MemUtils.h:224`，同一私有宏调用，无局部条件；不传计量标签，释放钩子仍受 `PERFMETER`／诊断选择影响。`WPFFree(ProcessHeap, pv)` 归还同一分配路径所得存储；有效堆的 `Free` 对空指针早返；本运算符不调用析构、不做引用计数、不返回释放状态。[P03](a03-p03-com-identity-ref.md#a03-p03-release) 的末次引用经 `delete this` 是对象级寿命支持边，不重审。K3 `NativeImmediateSolidRealization.cs:122–134,152–156,205–219` 在 owner 引用归零或带最低位标志的 `Delete` 路径调用 `Destroy`，后者 `NativeMemory.Free(self)`；释放的是 owner，不是内嵌视图，也没有本键的裸存储／同堆合同。

<a id="a03-p04-delete-array"></a>

- **`A03b:59` `void __cdecl CMILBrushSolid::operator delete[](void *pv)`**：`MemUtils.h:225`，同一私有宏调用，无局部条件；无计量标签，走同一释放钩子选择。只把分配块指针交给 `WPFFree(ProcessHeap, pv)`，空指针路径及无返回状态与标量相同，不计算元素地址、遍历析构或解释 cookie。K3 `NativeImmediateSolidRealization.cs:122–134,230–236,254–256` 的单 owner 释放与内嵌视图借用不构成数组释放证据，未绑定配对数组释放入口。

## 共享宏条件与契约边界（不计键）

- `MemUtils.h:45–50,221–225,241–244`：`WPFAlloc` 注记后调用 `WPF::Alloc`，不是 `AllocClear`；`WPFFree` 转发 `WPF::Free`；`ProcessHeap` 取全局 `g_pProcessHeap` 的 `Heap*` 视图。`MemUtils.cxx:66–80,99–112` 给出进程堆包装和初始化文本，四键要求有效包装；不证明生产初始化顺序或可混用其他分配器。
- `A03b:30` 与 `A03a:22` 配对；`shared/inc/AvalonDebugP.h:192,214–218,223,229–235`：`PERFMETER` 有定义时声明/注册 `g_mtCMILBrushSolid`，否则声明/定义为空、`Mt` 为零值占位。`MemUtils.inl:22–46,72–98`：有定义时 `Alloc(mt, cb)`，否则 `Alloc(cb)`；两分支 `Free(pv)` 相同。`MemUtils.h:247–276`：`DBG != 1 && RETAILDEBUGLIB != 1` 下有 `PERFMETER` 选 `DbgExMt*`，无则透传／无操作；否则选 `DbgEx*`。这些只改变共享支持路径，不新增或删除四个类内体。
- `MemUtils.cxx:154–220`：`DBG == 1` 有零尺寸诊断；`PERFMETER` 可模拟 OOM 返回空；零字节在进入前置钩子前提升为 1，若钩子返回零则拒绝请求，否则以 flags 0 调用 `HeapAlloc` 并经过后置钩子。`:295–306` 在有效堆下对空值不调用 `HeapFree`，非空先经前置钩子再送 `HeapFree`、随后走后置钩子，不向调用方报告 Win32 结果。未把钩子、诊断或堆调用文本视为有效配置下的运行证明；未假定 C++ 异常、空返回检查选项或数组 ABI。

## 限深搜索与原待证

- 原生根只做 `new\s+(\([^\r\n]*\)\s*)?CMILBrushSolid\s*\[|delete\s*\[\s*\].*SolidBrush` 文本查找，无命中，不能排除别名、间接或生成调用。候选生产根检索 `CMILBrushSolid|DECLARE_METERHEAP_ALLOC|WPFFree|WPFAlloc` 无命中；分配线索仅用于定位 [K3](../../plans/m10-abi/mapping.md#L13) 的上述 owner/视图和 `Core/SoftwareBrushRealization.cs:11–31,164–169`、`Abi/NativeResourceBrushRealization.cs:106–113` 的创建、释放和借用边。没有核完间接入口、生成绑定或 K3 其他对象；不以同名缺失判 `NotImplemented`，也不判等价或故障。

<a id="a03-p04-ne01"></a>

四键均为 `SourceLocated / NeedsEvidence(mapping) / Reviewed / NeedsEvidence(finding)`，仅表示有限静态审查。有效宏／SDK、生产分配器配对与调用链、失败语义、数组消费和 x86/x64 ABI 留 [A03-NE01](a03-solid-inventory.md#a03-solid-support) 原归属，不关闭、不另派；待另行授权后沿实际调用核证。`PendingExpansion`、完整分母 `Unknown / MethodInventoryIncomplete` 和正式门不变；x86 Native、x64 Native、x86 Managed、x64 Managed 均 `NotRun`，`Stage3=GlobalLocked`。两个 placement 键仍为 `NotReviewed`，A03 余窗仍未盘点。
