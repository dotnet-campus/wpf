# A16-P45 普通与数组分配释放

Owner `M10-S2-A16` · [领取](a16-p44-com-inline.md#next) · [签名账](checklist-001.md#a16-task) · [权威账](index.md#a16-local) · [动态](../../reviews/m01-av/index.md#m10-a16-p45-next)。仅 `:629@222–225`。

原 `core/api/exports.cpp:621–629` 与 `shared/util/UtilLib/MemUtils.h:221–225,244`：普通及数组 new 分别把请求字节数原样交 `WPFAlloc`，使用相同全局进程堆与类计量标签；两个 delete 均将指针交同堆 `WPFFree`。宏体不另初始化/销毁对象、不额外换算长度或筛选指针；不将语言层构析与数组开销归给内联体。

限深候选 `WpfGfxShape/Code/WpfGfxShape/Abi/ManagedStreamExports.cs:30,64–81,99–109`：单个 `StreamObject` 的创建/销毁是 `NativeMemory.Alloc/Free`，不是同一计量堆合同。仅此类和入口窗口未见数组分配/释放对应边；不判候选缺实现。

四键 `SourceLocated / NeedsEvidence(mapping) / Reviewed / NeedsEvidence(finding)`；实际数组使用、分配失败、堆配对、有效计量分支及候选归属留原组，另领沿真实分配消费与配置核取。+0／+4，A16 **66／64**、M10 **362／360**。正式门及分母不动，四格 `NotRun`，`Stage3=GlobalLocked`。

<a id="next"></a>
唯一后继 A16-P46：仅 :629@226、:629@227，核 placement 构造地址与匹配释放函数。
