# M05 Q21：扫描构建代理、缓冲关联与提交

[组门](checklist-001.md#L106) · [类进度](class-progress.md) · [Q08 文字消费者](methods-q08.md#q08-closeout)。F041=`core/sw/swlib/scanpipelinebuilder.hpp`。正常兼容性静态审查；四格 NotRun，Stage3GlobalLocked。

<a id="q21-proxy"></a>
## B01 · VBID、代理布局与构建登记

F041:67–74 的 `VBID` 枚举将 NULL、DEST、AUX 与 3…16 的内部编号分开，不计类。`PipelineItemProxy`（100–108）存操作函数、借用 OSD 与三个 VBID（Src1/Src2/Dest），无显式方法，独立计一个布局结构。外层前置声明归 Q08，不重计嵌套类型。

- [x] `bool IsNothing(VBID vbid)` · F041:76–79 · [B01](#q21-proxy)：仅 NULL 为真。
- [x] `bool IsExternal(VBID vbid)` · F041:81–84 · [B01](#q21-proxy)：仅 DEST/AUX 为真。
- [x] `bool IsInternal(VBID vbid)` · F041:86–89 · [B01](#q21-proxy)：按内部编号闭区间判定。
- [x] `CScanPipelineRendering::Builder2::Builder2(__in_ecount(1) CScanPipelineRendering *pSP, __in_ecount(1) CSPIntermediateBuffers *pIntermediateBuffers)` · F041:185–194 ↔ 123–126 · [B01](#q21-proxy)：借用管线及缓存，首个编号为 AUX+1，代理数为零。
- [x] `UINT CScanPipelineRendering::Builder2::GetCount() const` · F041:136–139 · [B01](#q21-proxy)：返回代理项数，不代表已提交操作数。
- [x] `VBID CScanPipelineRendering::Builder2::GetBuffer()` · F041:148–152 · [B01](#q21-proxy)：顺序领内部编号；上限是断言，不在此实际分配内存。
- [x] `void CScanPipelineRendering::Builder2::AddOperation(ScanOpFunc pScanOp, OpSpecificData *posd, VBID vbidSrc1, VBID vbidSrc2, VBID vbidDest)` · F041:205–224 ↔ 128–134 · [B01](#q21-proxy)：按序登记代理，不执行；操作非空和 16 项上限为断言，PREfast 抑制不是额外运行时检查。
- [x] `void CScanPipelineRendering::Builder2::Redirect(VBID vbidFrom, VBID vbidTo)` · F041:226–242 ↔ 141–144 · [B01](#q21-proxy)：将已登记项的三个槽中所有匹配编号替换，未直接修改已提交管线或复制像素。

**Q21-NE01**：已读候选 `Direct3D9SoftwareScanPipeline.cs:35–77` 为委托与代次，不证相同编号或代理表。按正常灰度/ClearType Copy 的颜色、独立 AUX 与重定向后的实际写入验收，不要求内部编号相同。此片 8 定义（3 自由函数）、1 布局结构、1 部分类；无局部锁/设备调用，提交及支持见 B02。

<a id="q21-closeout"></a>
## B02 · `Builder2` 缓冲复用、提交与局部组末

- [x] `HRESULT CScanPipelineRendering::Builder2::MakeupAssociationTable()` · F041:312–376 · [B02](#q21-closeout)：初始化末用和关联表，再遍历代理收集每号末次使用；第二遍每项先关联全部槽、再按末用腾出槽，避免同一操作过早共享临时存储。失败透传。
- [x] `HRESULT CScanPipelineRendering::Builder2::AllocIntermediateBuffer(VBID vbid)` · F041:391–436 · [B02](#q21-closeout)：仅未关联的内部编号取第一个空闲缓存槽，保存指针和槽号；池耗尽返回 INTERNALERROR，不另建无限缓冲。DBG_ANALYSIS 插入容量出参。
- [x] `VOID CScanPipelineRendering::Builder2::FreeIntermediateBuffer(VBID vbid)` · F041:450–457 · [B02](#q21-closeout)：仅内部号将槽标为空闲，保留关联指针供早期操作绑定；不是归还实际内存。
- [x] `HRESULT CScanPipelineRendering::Builder2::Finalize()` · F041:254–301 · [B02](#q21-closeout)：关联成功后扩实际管线，按代理顺序复制函数、借用状态和三个指针；外部槽另记重绑定偏移。失败透传，不把本体写成事务回滚；调用方 Q08 管清理。
- [x] `HRESULT CScanPipelineRendering::Builder2::AddBufferReference(VOID** ppvPointer, VBID vbid)` · F041:469–482 · [B02](#q21-closeout)：取管线内成员偏移；DEST 放目标列表，AUX 放源列表以便运行期绑定，非 DEST 约定为 AUX；传播列表追加结果。

Q21-NE01 候选仍以 B01 的委托读界为限。验收对照普通重定向、同一扫描项读写、跨项临时槽复用及文字 DEST/AUX 的实际像素，池耗尽与提交失败的结果/清理分开核；不要求候选物理池同形。无独立设备或锁。

支持：F041 由 `scanpipelinerender.cpp:25` 明确包含，文字构建消费者见 Q08 B03；不是独立编译单元。声明、定义、断言/analysis 假设及 PREfast 只按物理归属记一次。不重计 Q08 前置或 Q29 池实现。局部 **13 条定义（10 个成员、3 个自由函数）、1 方法类、1 布局结构、1 支持片**，正式验收待证，不阻塞 Q22。
