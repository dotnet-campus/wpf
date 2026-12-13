# A16-P33 流包装器构造与析构

Owner `M10-S2-A16` · [领取](a16-p32-double-protect.md#next) · [签名账](checklist-001.md#a16-task) · [权威账](index.md#a16-local) · [动态](../../reviews/m01-av/index.md#m10-a16-p33-next)。仅 `A16:705`、`:711`。

- 原 `core/api/exports.cpp:701–714`：构造复制描述符到成员 `m_sd`，初始化 `CMILCOMBase`，函数体为空；不执行回调，也不是对外部描述符地址的借用。析构使用成员副本地址无条件调用 `pfnDispose` 一次，不判指针或检查返回值；仅记每次析构的动作，不证明何时触发析构。
- 限深候选 `WpfGfxShape/Code/WpfGfxShape/Abi/ManagedStreamExports.cs:64–81,96–109`：分配时设引用为 1 并复制描述符；Release 减至零时以成员地址调用 Dispose，`finally` 释放实例；没有在该处捕获 Dispose 异常。这里只作生命周期线索，不计创建出口原签名，也不由复制推定回调目标已被保活。

两键 `SourceLocated / NeedsEvidence(mapping) / Reviewed / NeedsEvidence(finding)`。描述符/回调实际生产、布局、保活、最后释放与反向 ABI 异常边界留原组；影响关闭语义与资源回收。另领沿实际描述符 producer 和 Release 路径核取。+0／+2，A16 **57／36**、M10 **353／332**；正式门与分母不动，四格 `NotRun`，`Stage3=GlobalLocked`。

<a id="next"></a>
唯一后继 A16-P34：仅 `:717` 流包装器接口查找，区分内部查找与公开 QueryInterface。
