# M05 Q29：扫描管线数据、执行次序及缓冲寿命

[组门](checklist-002.md#L32) · [类进度](class-progress.md)。F053=`common/scanop/scanpipeline.cpp`，F054=`common/scanop/scanpipeline.h`。正常兼容性静态核查；四格 NotRun，Stage3GlobalLocked。下列签名省略 SAL；`DBG_ANALYSIS` 附加形参在对应行回读，不分裂统计。

<a id="q29-buffers"></a>
## B01 · PipelineItem 与 CSPIntermediateBuffers

F054:31–38 的 `PipelineItem` 仅有回调、操作参数和构建期目标 buffer 编号，无显式方法。常量（F054:27）规定三个中间缓冲，对应颜色、目标与交替工作区；可用形状不能从单个 `PipelineItem` 推断。

| `CSPIntermediateBuffers` 定义（F054） | 正常合同 |
|---|---|
| `CSPIntermediateBuffers()` · 50–53 | 仅首槽置空作为整块所有权哨兵。 |
| `~CSPIntermediateBuffers()` · 55–58 | 通过 `FreeBuffers` 归还所有权。 |
| `HRESULT AllocateBuffers(PERFMETERTAG mt, UINT uiMaxWidth)` · 60–96 | 要求首槽为空；`HrMalloc` 按三个 `MilColorF` 行与最大宽度申请一块，失败直接转 Cleanup；成功按宽度从前一槽推进，不单独分配后两槽。分析分支记录允许宽度字段，不单独计。 |
| `VOID FreeBuffers()` · 98–102 | 只释放首槽并置空，不把后两槽当作所有者或有效借用。 |
| `VOID GetBuffer(UINT uBufferIndex, void **ppIntermediateBuffer [, UINT *pcbDbgAnalysisBufferSize])` · 104–115 | 可写重载转发给只读重载，按索引交借用指针。 |
| `VOID GetBuffer(UINT uBufferIndex, const void **ppIntermediateBuffer [, UINT *pcbDbgAnalysisBufferSize])` · 117–127 | 返回槽地址；分析模式还返回 `m_cbDbgAnalysisIndividualBufferSize`，与分配中写入的 `m_uDbgAnalysisMaxAllowableWidth` 不是同一字段；本地文件未见前者写入，不把它当作已证长度。 |
| `UINT DbgAanalysisGetMaxAllowableWidth() const` · 129–134 | 仅 `DBG_ANALYSIS`，返回允许宽度字段；不是正式构建运行时边界。 |

**托管切片：** `Core/Direct3D9SoftwareIntermediateBuffers.cs:26–87,89–137` 同为一块存储三段 `MilColorF`，但经由托管数组和 `Span` 切片借用；重复 Allocate 在托管端返回 invalid-call，原端是断言前置。托管 Free 通过世代使旧 view 再取 Span 失败，不代表已拿出的 Span 立即失效，也不等同原裸指针/`GpFree`；不能由分段相似推断 ABI、错误或实际调用相同。

<a id="q29-closeout"></a>
## B02 · CScanPipeline 与组末

| `CScanPipeline` 定义 | 正常合同 |
|---|---|
| `CScanPipeline()` · F053:23–25 | 空显式体；不凭构造推定管线就绪。 |
| `~CScanPipeline()` · F053:27–30（F054:164 为 virtual 声明） | 调用本类 `ReleaseExpensiveResources`；不推定基析构会分派到派生清理。 |
| `VOID UpdatePipelinePointers(VOID *pvDest, const VOID *pvSrcIn [, UINT cbDbgAnalysisDestBufferSize, UINT cbDbgAnalysisSrcBufferSize])` · F053:49–96 | 用记录的偏移重绑最终目标及非空原始源；源为空要求无源引用；不重绑中间槽。目标引用列表正常应非空；ClearType 可将源槽用作矢量 alpha 辅助目标。 |
| `VOID Run(VOID *pvDest, const VOID *pvSrc, UINT uiCount, INT iX, INT iY [, UINT cbDbgAnalysisDestBufferSize, UINT cbDbgAnalysisSrcBufferSize])` · F053:120–159 | 零像素直接回返；否则更新坐标与计数并重绑端点，按管线数组顺序依次调用非空操作，共享同一组管线参数；不清零缓冲或重置抖动开关。 |
| `virtual VOID AssertNoExpensiveResources()` · F053:161–175 (`DBG`)、F054:183–187（非 `DBG`） | 两个互斥的空基类体，合计一个独立签名；供 reset/release 校验、允许派生覆写，不推定实际资源释放。 |
| `virtual VOID ReleaseExpensiveResources()` · F053:188–193 | 基类只调用资源断言；再次初始化前的释放合同见 F054:176–178。 |
| `INT_PTR ConvertPipelinePointerToOffset(const VOID **ppvPointer)` · F053:205–220 | 从当前数组首地址减出字节偏移，供注册引用在数组地址变动后继续定位；断言起始包含/末尾排除。 |
| `VOID **ConvertOffsetToPipelinePointer(INT_PTR ofsPointer)` · F053:231–250 | 从当前首地址加回偏移；文本断言上界允许等于尾后，不能当作合法可写槽，真实有效槽仍由构建侧决定。 |
| `virtual VOID ResetPipeline()` · F054:189–196 | 重置操作、源偏移、目标偏移三个数组，然后资源断言；不是释放中间缓冲或重初始化参数。 |

**托管切片与待证（Q29-NE01）：** `Core/Direct3D9SoftwareScanPipeline.cs:67–77,88–144` 校验已激活世代后调用单个回调，封装本身不会为零像素跳过该回调；Release 清除托管操作/世代，并通知 callback。`Core/Direct3D9SoftwareRenderTargetSurface.cs:181,201` 构造相关对象只是调用锚；尚未证明回调内部节点顺序、端点重绑、ClearType 辅助目标或正常缓冲寿命，以及配置与各格绑定；C6 保持 NeedsEvidence。

**物理对账：** F053 主记 8 个签名，F054 主记 8 个（缓冲类 7、ResetPipeline 1）；`AssertNoExpensiveResources` 的 F054 互斥体回连 F053，不计为额外签名；其余头声明也不重计。F053 PCH/计量标签、F054 支持常量/声明与条件边界各记一支持片。合计 **16 个独立签名、2 方法类、1 布局、2 支持片、0 标记**。正式组及父门不勾；后继按动态索引。
