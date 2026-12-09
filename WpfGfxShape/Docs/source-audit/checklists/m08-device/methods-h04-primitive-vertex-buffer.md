# M08-S2-H04／P／C5：普通图元顶点缓冲（整组有限静态）

<a id="h04-primitive-vertex-buffer-review"></a>

[组框](checklist-001.md#h04-primitive-vertex-buffer) · [权威账](index.md#h04-primitive-vertex-buffer-local) · [原队列 H04](../../plans/m08-device/queue-001.md#L15) · [原文件键](../../inventory/m08-device/files-001.md#L20-L21)

**实读范围：** H04a [`d3dgeometry.cpp`](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/d3dgeometry.cpp) 1–144、H04b [`d3dgeometry.h`](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/d3dgeometry.h) 1–181，均至文件末。四个类共 15 个自有普通显式定义（基类 9、三个格式包装各 2），不另造 methodId，以原 fileId 加定义名所在行作回查键。SAL、`MIL_FORCEINLINE`、`OUT`、断言、包含与内存跟踪宏只记支持，不另计方法；有效展开留待验收。

## 共享存储、生命周期与四点追加（基类 9）

| 状态／完整签名 | 定义与配对 | 普通图形合同 |
|---|---|---|
| [x] `CD3DVertexBuffer::CD3DVertexBuffer(UINT uVertexStride)` | H04a:38–46；H04b:50 声明 | 存不可变字节步长，顶点地址为空、计数和容量为零；不分配。 |
| [x] `virtual CD3DVertexBuffer::~CD3DVertexBuffer()` | H04a:57–60；H04b:51 声明 | 用 `WPFFree(ProcessHeap, m_pVertices)` 归还唯一顶点存储；不按旧注释误计第二个数组。 |
| [x] `UINT CD3DVertexBuffer::GetVertexStride() const` | H04b:53 | 返回固定字节步长，不读写存储。 |
| [x] `void *CD3DVertexBuffer::GetVertices()` | H04b:55 | 借用当前顶点地址，不复制、不转移所有权；新建时为空，`Clear` 后不据此判断是否有顶点。 |
| [x] `DWORD CD3DVertexBuffer::GetNumVertices() const` | H04b:56 | 返回当前计数，不是容量，也不是字节数。 |
| [x] `void CD3DVertexBuffer::Clear()` | H04b:58 | 只把计数置零，保留地址、容量和已有字节；不释放、不重新清零。 |
| [x] `void CD3DVertexBuffer::ReserveMemoryForVertices(void **ppVertex, UINT uNum)` | H04b:79–89 | 调用方先保证容量；返回从旧计数乘步长处起的借用写区，再推进计数；不填顶点。 |
| [x] `HRESULT CD3DVertexBuffer::GetMultipleVertices(void **ppStartVertex, UINT uNumNewVertices)` | H04a:72–89；H04b:92–95 声明 | 四点契约；请求数**大于等于**余量便先扩容。失败经 `IFC` 跳过预留，不写出参、不加计数；成功交付可写区并加四，不提交绘制。 |
| [x] `HRESULT CD3DVertexBuffer::GrowVertexBufferSize(UINT uGrow)` | H04a:102–141；H04b:73 声明 | 从零以 4 起步再倍增，直到新容量**严格大于**旧容量加请求，首次四点请求得到容量 8。新容量 `>= 0xFFFF` 时在重分配前返回 `E_INVALIDARG`。重分配成功才清零新增字节范围并公布容量；失败不执行这两步。旧顶点由重分配合同承接，不把旧借用地址视为跨扩容稳定。 |

## 三种格式包装（6）

三个 `GetNewVertices` 均断言步长与目标类型大小一致，将类型化出参转交基类四点追加并直接返回其 HRESULT；无独立分配、提交或格式设置。

| 状态／完整签名 | 定义 | 格式差异 |
|---|---|---|
| [x] `CD3DVertexBufferDUV2::CD3DVertexBufferDUV2()` | H04b:111 | 步长取 `sizeof(CD3DVertexXYZDUV2)`；类还声明两个矩阵槽，本组方法不读取或写入。 |
| [x] `HRESULT CD3DVertexBufferDUV2::GetNewVertices(UINT uNumNewVertices, CD3DVertexXYZDUV2 **ppVertices)` | H04b:115–121 | 漫反射／两组纹理坐标类型的写区。 |
| [x] `CD3DVertexBufferDUV6::CD3DVertexBufferDUV6()` | H04b:140 | 步长取 `sizeof(CD3DVertexXYZDUV6)`。 |
| [x] `HRESULT CD3DVertexBufferDUV6::GetNewVertices(UINT uNumNewVertices, CD3DVertexXYZDUV6 **ppVertices)` | H04b:144–150 | 漫反射／六组纹理坐标类型的写区。 |
| [x] `CD3DVertexBufferXYZNDSUV4::CD3DVertexBufferXYZNDSUV4()` | H04b:167 | 步长取 `sizeof(CD3DVertexXYZNDSUV4)`。 |
| [x] `HRESULT CD3DVertexBufferXYZNDSUV4::GetNewVertices(UINT uNumNewVertices, CD3DVertexXYZNDSUV4 **ppVertices)` | H04b:171–177 | 法线／漫反射／镜面色／四组纹理坐标类型的写区。 |

## 支持、提交接缝与待证（不另计）

- **布局与边界：** H04b:29–34 保留 16 位索引／细分保留值 `0xFFFF` 的背景、上限宏 `0xFFFE` 及分配跟踪声明；H04a:24–27 是包含与标签定义。容量的实际拒绝条件和末尾断言分别记录，不把上限宏当作实际可用容量或 FVF／ABI 证明。顶点字段布局归 H19，不在本轮展开。
- **提交仅回链：** [H02-B39 的起始／扇形提交](checklist-001.md#h02-b39)已记录 DUV2 起始时清计数并设 FVF，提交读取地址、步长和计数；不重审或重计 H02。本组不持设备引用、不提交图元；成功获取的写区仍须由调用方填充。
- **候选静态接缝：** `Core/Direct3D9PrimitiveVertexBuffer.cs:3–40,42–99` 的三个包装使用同一个泛型数组实现，四点调度、`>=` 扩容分支与容量拒绝阈值可对应；成功返回 `Span`，扩容失败明确写默认跨度，原生此层不写失败出参。候选靠数组扩容的默认值而非显式清尾；内存不足经异常映射。`Core/Direct3D9Device.cs:3405–3427,3441–3460` 可见三个候选的清计数／FVF 与跨度提交入口。静态接缝不是端到端生产绑定或等价结论，不把数组／跨度等同于原生指针所有权。
- **E1/E2 待证，未运行：** 实际生产路由、三种顶点 `sizeof`／字段偏移与 FVF 的 x86/x64 对应、有效宏及分配失败映射、借用贯穿填充和提交的寿命仍待证。验收区分首批四点、余量恰为四时扩容、清空后复用、容量拒绝和分配失败；分别记录计数、旧数据／新增范围、返回码与出参状态。保留 G→L→A [前置](../../plans/m08-device/dependencies.md#每组通用风险前置键)，不推断 Equivalent、Confirmed 或 NotImplemented。

**去重与门：** H04a 4、H04b 11；声明、继承得到的成员、隐式成员、宏、H02/H19 及候选均不纳入。两文件的普通显式定义已核至文件末，正式分母仍 `Unknown / MethodInventoryIncomplete`；H04 `PendingExpansion`，组子门、P、M08 与全局正式门不动，四格 `NotRun`，`Stage3=GlobalLocked`。
