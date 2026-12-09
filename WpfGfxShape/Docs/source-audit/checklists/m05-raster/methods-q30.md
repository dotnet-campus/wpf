# M05 Q30：扫描管线构建、连接及收尾

[组门](checklist-002.md#L37) · [类进度](class-progress.md)。F055=`common/scanop/scanpipelinebuilder.cpp`，F056=`common/scanop/scanpipelinebuilder.h`。正常兼容性静态核查；签名略 SAL。四格 NotRun，Stage3GlobalLocked。

<a id="q30-builder"></a>
## B01 · ScanPipelineBuilder：初始化及节点连接

| 定义 | 正常行为及失败边界 |
|---|---|
| `ScanPipelineBuilder(CScanPipeline *pSP, CSPIntermediateBuffers *pIntermediateBuffers, BuilderMode eBuilderMode)` · F055:31–90 | 借用管线及缓冲；以调用方已 Reset 为前置。格式转换：主路从原源开始，混合源无效；渲染：主路从最终目标开始，混合源占首个中间槽及一逻辑编号。 |
| `BOOL IsPipelineEmpty() const` · F056:71–74；`UINT GetOpCount() const` · F056:76–79 | 读真实节点数组，前者判零，后者供 NOP 对比；不检查链接完整性。 |
| `HRESULT AddOp_Unary(ScanOpFunc pScanOp, OpSpecificData *posd, Subpipe eSubpipe)` · F055:99–128 | 空核返回 unsupported；清 Src1/Src2，仅绑定当前 Dest。 |
| `HRESULT AddOp_Binary_Inplace(ScanOpFunc pScanOp, OpSpecificData *posd, Subpipe eSubpipe)` · F055:166–194 | 空核返回 unsupported；Src2 为空，Src1 和 Dest 绑定同一槽。 |
| `HRESULT AddOp_Binary(ScanOpFunc pScanOp, OpSpecificData *posd, Subpipe eSubpipe)` · F055:204–234 | 空核返回 unsupported；先绑定旧槽为 Src1，再换槽并写入新目标逻辑编号与地址。 |
| `HRESULT AddOp_PTernary(ScanOpFunc pScanOp, OpSpecificData *posd, bool *pfNeedWriteRMW)` · F055:246–313 | 空核返回 unsupported；Src1 为混合源，Src2 为主路 DestIn。主路已在中间槽则同槽重用但换逻辑编号，不需 WriteRMW；否则换槽，调用方需安排末尾 WriteRMW，以保留透明像素处跳写语义。成功绑定后才发布 bool。 |
| `HRESULT AddOperation(ScanOpFunc pScanOp, OpSpecificData *posd, UINT uiDestBuffer, PipelineItem **ppPI)` · F055:821–843 | 先扩数组再写函数、借用 OSD 和编号；源/目标由上层填。后续引用登记失败透传，局部方法没有自动撤销已追加节点的事务。 |

<a id="q30-closeout"></a>
## B02 · 转换、槽分配与组末

| `ScanPipelineBuilder` 定义（除另注外为 F055） | 正常合同 |
|---|---|
| `HRESULT Append_Convert_Interchange(MilPixelFormat::Enum fmtDest, MilPixelFormat::Enum fmtSrc, Subpipe eSubpipe)` · 325–413 | 同格式不插节点；BGRA32↔浮点选 Q27 Gamma，BGRA32↔RGBA64 选各自转换，RGBA64↔浮点保持线性色彩；异格式分支不识别的目的返回 internal-error。 |
| `HRESULT Append_Convert_BGRA32bpp_Grayscale(Subpipe eSubpipe)` · 425–431 | 插入 Q27 保留 alpha 的灰度核，不是压成 Gray8。 |
| `HRESULT Append_Convert_NonHalftoned(MilPixelFormat::Enum fmtDest, MilPixelFormat::Enum fmtSrc, BOOL fSrcOpaque, Subpipe eSubpipe)` · 450–538 | 非 indexed；按源→最近 interchange→目标 interchange→目标格式顺序。相同格式不插节点；已是不透明的等价预乘布局可省乘除，BGR32 源到无 alpha 目标及等价无 alpha 目标可省相应步骤。16bpp 抖动状态由调用方设置。 |
| `HRESULT Append_Convert_NonHalftoned_ReportNOP(MilPixelFormat::Enum fmtDest, MilPixelFormat::Enum fmtSrc, BOOL fSrcOpaque, Subpipe eSubpipe, bool *fIsNop)` · 549–570 | 成功时用前后节点数判 NOP，不比较实际像素；失败原样返回，不发布 bool。 |
| `BufferLocation GetFreeIntermediateBuffer()` · 580–594；`VOID ReleaseBuffer(BufferLocation bloc)` · 607–619 | 查首个空槽并标占用，空槽存在是断言前置而非失败 HRESULT；归还仅变中间槽标志，不释放 Q29 持有的存储。 |
| `VOID PingPongBuffer(Subpipe sp)` · 630–643；`VOID ReuseBuffer(Subpipe sp)` · 656–663 | 前者先取不同槽再释放旧槽，后者保持槽地址；两者均递增逻辑目标编号，以区分共享的物理槽。 |
| `VOID EnforcePipelineDone()` · 675–683 与 F056:134–141 | DBG 将两条路标无效，以断言阻止后加；非 DBG 为空内联体。同签名互斥不重计，不等同 `End`。 |
| `HRESULT ConvertDestBufferReferences()` · 694–727；`HRESULT End()` · 137–153 | 无中间编号时不转换；否则遍历节点，把最后逻辑编号的目标重新登记为最终目标。End 要求非空并在成功后断言有最终目标引用；登记失败传播。 |
| `HRESULT AddBufferReference(VOID **ppvPointer, BufferLocation bloc)` · 736–749；`HRESULT AddBufferReference(const VOID **ppvPointer, BufferLocation bloc)` · 760–811 | 可写重载断言不接原始只读源并转发；只读重载即时借用中间槽。端点先置空，记录数组内字节偏移供 Q29 运行重绑；非法位置 internal-error，数组登记可失败。 |

F056:30–33 的自由函数 `inline bool IsIntermediateBuffer(BufferLocation bloc)` 闭区间判槽（含两端），不计方法类；三个枚举只属常量/类型支持，不计布局类。F055 PCH/诊断及 F056 枚举/配对声明各一片。**局部合计 22 个独立签名（F055 主记 19，F056 主记 3；其中类成员 21、自由函数 1）、1 方法类、2 支持片、0 布局/标记。**

**托管比对（Q30-NE01）：** `Core/Direct3D9SoftwareScanPipeline.cs:114–144` 守护构建和激活世代，初始化失败调用释放回调，再将正常路径绑定为 `_callbacks.Run`；例如 `Core/Direct3D9SoftwareImageRenderer.cs:130–141` 注入 `BlendSpan`，渲染回调初始化成功而文字回调返回未实现，这只说明该调用点。没有证明同样的节点追加、Add 结果、透明像素写回、最后槽重绑或按格式逐段 NOP。C6/M06 实际构建和下游消费待证；局部文本审查完成不改变正式门。
