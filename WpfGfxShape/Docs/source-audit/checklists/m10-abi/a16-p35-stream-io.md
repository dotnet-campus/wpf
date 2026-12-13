# A16-P35 流读、定位、状态与写

Owner `M10-S2-A16` · [领取](a16-p34-stream-query.md#next) · [签名账](checklist-001.md#a16-task) · [权威账](index.md#a16-local) · [动态](../../reviews/m01-av/index.md#m10-a16-p35-next)。仅 `:746`、`:756`、`:768`、`:777`。

原 `core/api/exports.cpp:745–786`：四键均以成员描述符地址转发并返回回调 HRESULT。Read 原样传缓冲、计数和读量指针；Stat 原样传结构地址与标志；Seek 与 Write 分别在新位置与写量出参为空时用局部槽，不对外回填；包装器不预清调用方出参、不校验其它指针或标志。

限深候选 `WpfGfxShape/Code/WpfGfxShape/Abi/ManagedStreamExports.cs:119–138,176–181` 保留上述两处局部槽和另两处直传，并额外捕获异常返回 `Unexpected`；不据此推断所有反向 ABI 异常可被捕获。

四键 `SourceLocated / NeedsEvidence(mapping) / Reviewed / NeedsEvidence(finding)`。实际描述符、回调短读/短写、失败写槽、结构布局与两架构绑定归原组，影响流消费；另领从实际描述符生产及回调实现核取。+0／+4，A16 **57／41**、M10 **353／337**。正式门与分母不动，四格 `NotRun`，`Stage3=GlobalLocked`。

<a id="next"></a>
唯一后继 A16-P36：` :789`、`:804`、`:812`、`:820` 的流复制、设长、提交、回滚回调。
