# A16-P46 placement 分配与释放

Owner `M10-S2-A16` · [领取](a16-p45-heap-inline.md#next) · [签名账](checklist-001.md#a16-task) · [权威账](index.md#a16-local) · [动态](../../reviews/m01-av/index.md#m10-a16-p46-next)。仅 `:629@226`、`:629@227`。

原 `core/api/exports.cpp:629` 采用 `shared/util/UtilLib/MemUtils.h:226–227`：placement new 直接回传传入的 `pv`，不分配、不清内存、自身不构造对象；`return pv` 后的 `cb` 不会执行。匹配 placement delete 忽略第二参数，将首指针交 `WPFFree` 与宏选定的进程堆；并非空操作，不能把常规释放或构造失败的实际调用假定为已证。

限深候选 `WpfGfxShape/Code/WpfGfxShape/Abi/ManagedStreamExports.cs:64–81,99–109` 只有单个流对象的直接分配与释放边，未见接收外部存储地址的对应入口；不判缺实现。实际 placement 使用、构造失败的匹配调用、底层堆来源与候选归属留原组，另领从调用点和有效配置核取。

两键 `SourceLocated / NeedsEvidence(mapping) / Reviewed / NeedsEvidence(finding)`。+0／+2，A16 **66／66**、M10 **362／362**，仅有限局部计数；正式门与分母不动，四格 `NotRun`，`Stage3=GlobalLocked`。

<a id="next"></a>
唯一后继 A16-P47：只做 A16 显式＋宏键局部复核和剩余待证分流，后继才转 D01，保持 A16 未验收。
