# M08 H75 局部余项对账

<a id="h75-local-reconciliation-review"></a>

[组任务](checklist-004.md#h75-task) · [原物理键](../../inventory/m08-device/files-002.md#L74-L75) · [权威账](index.md#h75-local-reconciliation-local) · [动态索引](../../reviews/m01-av/index.md#m08-h75-local-reconciliation-next)。只按物理文件、限定签名和定义位置做有限差集，不重审旧方法体，不展开候选、宏实例或生产配置，不补造 methodId。

## 原 62 勾键的归属（只回链）

| 原包 | H75a | H75b |
| --- | ---: | ---: |
| [提交与重用](methods-h75-vertex-buffer-flush.md#h75-vertex-buffer-flush-review) | 1 | 2 |
| [普通图元提交](methods-h75-vertex-buffer-flush.md#h75-ordinary-draw-review) | 0 | 1 |
| [顶点预留](methods-h75-vertex-buffer-flush.md#h75-buffer-reservation-review) | 4 | 0 |
| [顶点写入](methods-h75-vertex-buffer-flush.md#h75-ordinary-vertex-write-review) | 6 | 0 |
| [格式扩展](methods-h75-format-expansion.md#h75-format-expansion-review) | 3 | 3 |
| [属性传输](methods-h75-vertex-attribute-transfer.md#h75-vertex-attribute-transfer-review) | 1 | 1 |
| [预计算索引提交](methods-h75-precomputed-indexed-submit.md#h75-precomputed-indexed-submit-review) | 3 | 0 |
| [普通映射与终结](methods-h75-mapping-finalization.md#h75-mapping-finalization-review) | 7 | 0 |
| [构建开端与重置](index.md#h75-build-start-reset-local) | 2 | 3 |
| [分格映射与打包](methods-h75-waffle-mapping-packing.md#h75-waffle-mapping-packing-review) | 6 | 3 |
| [外部扫描区收尾](methods-h75-outside-scan-closeout.md#h75-outside-scan-closeout-review) | 3 | 7 |
| [复合扫描](methods-h75-complex-scan.md#h75-complex-scan-review) | 2 | 1 |
| [梯形生成](methods-h75-trapezoid.md#h75-trapezoid-review) | 3 | 0 |
| 合计 | **41** | **21** |

## 同包完成：四组计数与可写借用（H75b 8 键）

以下均为 `CHwTVertexBuffer<TVertex>` 无外层条件的内联模板定义。计数读逻辑元素数（不读容量、不是图元数）；借用入口先写该数组的数据起点，再写同一数组的逻辑计数，无复制、分配、计数变更、所有权转移或 HRESULT。两个输出位置均须有效；空数组仍照写，`count == 0` 不保证地址为空，也不授权解引用。[DynArray 源指针][dynarray]、[重置](index.md#h75-build-start-reset-local)及[预留](methods-h75-vertex-buffer-flush.md#h75-buffer-reservation-review)解释寿命：扩容可使地址失效，重置后旧计数不再代表有效范围；不跨这些操作保留借用。既有 `ExpandVertices` 在非空分流中就地消费，只回链，不重计。

| 单独勾键 | 对应数组 |
| --- | --- |
| [x] `DWORD GetNumTriListVertices() const` — [431–434][tri-count] | 索引三角**顶点**，不是索引数组。 |
| [x] `void GetTriListVertices(TVertex **, UINT *)` — [444–451][tri-borrow] | 索引三角顶点地址和数量。 |
| [x] `DWORD GetNumNonIndexedTriListVertices() const` — [461–464][nonindexed-count] | 非索引三角顶点。 |
| [x] `void GetNonIndexedTriListVertices(TVertex **, UINT *)` — [474–481][nonindexed-borrow] | 非索引三角顶点地址和数量。 |
| [x] `DWORD GetNumTriStripVertices() const` — [491–494][strip-count] | 原三角条带顶点，含退化连接点。 |
| [x] `void GetTriStripVertices(TVertex **, UINT *)` — [504–511][strip-borrow] | 整段三角条带起点和数量，无首尾裁剪。 |
| [x] `DWORD GetNumLineListVertices() const` — [521–524][line-count] | 线列表顶点，不折算为线段数。 |
| [x] `void GetLineListVertices(TVertex **, UINT *)` — [534–541][line-borrow] | 线列表顶点地址和数量。 |

<a id="h75-factory-format-lifecycle-cluster"></a>

## 上轮结转后的 16 键差集（历史快照）

| 职责簇 | 定点位置与未勾键 |
| --- | --- |
| 构建器选择、格式及生命周期 | H75a **7**：[404–471][factory] 基类 `Builder::Create`；[768–798][formats] 四个 `GetOutVertexFormat()` **显式特化定义**（UV2、UV8、UV6、XYZNDSUV4，各一键）；[808–846][typed-factory] 模板 `Builder::Create`、[856–879][typed-init] 模板 `Builder( CHwTVertexBuffer<TVertex> * )`。H75b **5**：[64–67][buffer-init] `CHwVertexBuffer()`、[171–178][dbg-init] `CHwTVertexBuffer()`（整定义受 `DBG` 控制）、[315–320][send-format] `SendVertexFormat(CD3DDeviceLevel1 *) const`、[614–620][base-dtor] `Builder::~Builder()`、[772–788][base-init] `Builder::Builder()`（后两者仅部分语句受 `DBG` 控制）。按创建选择、借用、失败清理、实际关联系统及 FVF 交接合看；复用已审转换和 H57，不按特化、构析或包装拆访问。 |
| 顶点字段表示与辅助定位 | H75a **2**：[594–601][uv-bit] 自由函数 `GetMILVFAttributeOfTextureCoord(DWORD)`，此前仅为 UV 设置支持边；[692–705][point-to-uv] `PointToUV(const MilPoint2F &, UINT, TVertex *)`，此前仅为生成槽支持边。H75b **1**：[1239–1242][coverage-bits] `ReinterpretFloatAsDWORD(float)`，在 [H75a 1677][coverage-use] 将覆盖按位交给 `Diffuse`。留在字段表示职责中，保留自由函数和成员定义各自归属，不为支持边另开重复访问。 |
| 平行四边形入口和几何交付 | H75a **1**：[1791–1855][parallelogram] `AddParallelogram(const MilPoint2F *)`；同时保留普通六点条带与分格三角两个分支。H75b [1002–1004][parallelogram-decl] 仅声明；回链既有条带预留、分格接线及 H83，不以梯形证据代交付。 |

有限定位得到 H75a **10**、H75b **14** 个原未勾显式定义：H75b 其中 **8** 个本包完成，剩余 **10 + 6** 仅登记；不是用局部审核数反推正式分母。此前只作支持引用的显式方法仍放在差集；仅声明、模板实例、表项或条件不算这批新增定义。

**分开处理的支持和待证。** H75b 的配对声明、纯虚声明、前置声明，只回定义或接口；H75a [3039–3040][instances] 的 UV2／UV8 显式实例化与前述四个有函数体的特化不同。H75a [725–757][table] 是静态数据，`!_PREFIX_` 控制初始化项；[2806–3007][fields] 的 `__if_exists` 是已审共享模板中的字段分支。H75b [768][delete-macro]／[1064–1065][new-macro] 的分配宏调用点及 [1342–1350][size] 的大小表达式留构建器簇支持账，宏实际展开／去重、有效 `DBG`／`_PREFIX_`、模板字段与生产绑定均待证。H02／H57／H83 保留原归属；C5 候选逐键映射、生产等价及验收为独立 `NeedsEvidence`，无新证据不重搜。物理账、`Confirmed`、`NotImplemented` 均净增 0；正式分母仍 `Unknown / MethodInventoryIncomplete`，H75 `PendingExpansion`，各正式门不动，四格 `NotRun`，`Stage3=GlobalLocked`。

<a id="h75-factory-format-lifecycle-review"></a>

## 本轮交付：构建器选择、格式及生命周期

只核上表本簇的 12 个显式定义，按物理文件、限定签名及定义位置去重；无已知原 methodId，不另造。除点明的 `DBG` 外，这些定义无外层条件。转换器、重置及设备状态只回链。

### H75a：创建、格式能力及类型初始化（7 键）

- [x] `HRESULT CHwVertexBuffer::Builder::Create(MilVertexFormat, MilVertexFormat, MilVertexFormatAttribute, CHwPipeline *, CD3DDeviceLevel1 *, CBufferDispenser *, CHwVertexBuffer::Builder **)` — [404–471][factory]。先置空输出；按请求输出掩码是否为能力掩码的子集，先试 UV2，次试 UV8（两者均覆盖时取 UV2），均不覆盖则返回 `E_NOTIMPL`。选中分支从设备取现有缓冲，要求设备有效；不是设备为空时回退。选型不由输入掩码或抗锯齿缩放位置决定；两者和请求输出掩码原样传给类型工厂。子工厂失败保持外层输出为空且不尝试另一类型；成功才发布构建器并保存不增引用的管线、设备指针，管线可空。
- [x] `MilVertexFormat CHwTVertexBuffer<CD3DVertexXYZDUV2>::Builder::GetOutVertexFormat()` — [768–773][format-uv2]。按值返回 `MILVFAttrXYZ | MILVFAttrDiffuse | MILVFAttrUV2`，基类首选能力掩码。
- [x] `MilVertexFormat CHwTVertexBuffer<CD3DVertexXYZDUV8>::Builder::GetOutVertexFormat()` — [775–780][format-uv8]。按值返回 `MILVFAttrXYZ | MILVFAttrDiffuse | MILVFAttrUV8`，基类次选能力掩码；取缓冲的访问器名含 `RHW`，掩码本身仍是 `XYZ`。
- [x] `MilVertexFormat CHwTVertexBuffer<CD3DVertexXYZDUV6>::Builder::GetOutVertexFormat()` — [782–787][format-uv6]。按值返回 `MILVFAttrXYZ | MILVFAttrDiffuse | MILVFAttrUV6`；基类工厂没有独立 UV6 分支。
- [x] `MilVertexFormat CHwTVertexBuffer<CD3DVertexXYZNDSUV4>::Builder::GetOutVertexFormat()` — [789–798][format-normal]。按值返回 `XYZ | Normal | Diffuse | Specular | UV4` 对应的 `MILVFAttr*` 掩码；基类工厂没有独立分支。四个特化均无状态写入、分配或 HRESULT，也不直接提交 D3D FVF。
- [x] `HRESULT CHwTVertexBuffer<TVertex>::Builder::Create(CHwTVertexBuffer<TVertex> *, MilVertexFormat, MilVertexFormat, MilVertexFormatAttribute, CBufferDispenser *, CHwTVertexBuffer<TVertex>::Builder **)` — [808–846][typed-factory]。先清输出，使用传入分配器构造；空分配经 `IFCOOM` 返回 `E_OUTOFMEMORY`。仅在[已审 `SetupConverter`](methods-h75-format-expansion.md#h75-format-expansion-review)成功后交付并清局部指针；设置失败沿共同出口删除已构造对象并返回失败，输出仍空。被借用的顶点缓冲不随工厂失败一并删除。
- [x] `CHwTVertexBuffer<TVertex>::Builder::Builder(CHwTVertexBuffer<TVertex> *)` — [856–879][typed-init]。断言缓冲有效，存入 `m_pVB`，不复制、不接管，不在这里设置缓冲的反向关联。预计算顶点和索引两组指针置空、计数置零；扫描上下界分别为 `+FLT_MAX`／`-FLT_MAX`，外部关闭、内部开启，上次梯形右界为 `-FLT_MAX`。

### H75b：初态、销毁及设备交接（5 键）

- [x] `CHwVertexBuffer::CHwVertexBuffer()` — [64–67][buffer-init]。反向指针 `m_pBuilder` 初始为空；不在构造体内选择构建器。
- [x] `CHwTVertexBuffer<TVertex>::CHwTVertexBuffer()` — [171–178][dbg-init]。整段显式定义仅 `DBG`；条带诊断位 `m_fDbgNonLineSegmentTriangleStrip` 初始为假，不把非 `DBG` 隐式构造另计。
- [x] `HRESULT CHwTVertexBuffer<TVertex>::SendVertexFormat(CD3DDeviceLevel1 *) const` — [315–320][send-format]。从顶点类型取 `TVertex::Format`，经有效设备的 `SetFVF` 交给 [H57 状态管理](methods-vertex-input-state.md#vertex-input-state-review)，传播 HRESULT；不转换顶点，也不把 MIL 能力掩码当作 FVF。设备包装[直转 `SetFVFInline`][device-fvf]；[固定功能管线调用][pipeline-fvf]失败时沿原出口返回，不继续后续状态提交。
- [x] `virtual CHwVertexBuffer::Builder::~Builder()` — [614–620][base-dtor]。`DBG` 断言未销毁并标记已销毁；其余配置没有显式体内操作。此体不释放设备、管线或顶点缓冲，也不清缓冲反向指针；对象存储回收与析构体分账。
- [x] `CHwVertexBuffer::Builder::Builder()` — [772–788][base-init]。输入格式和抗锯齿缩放位置初为 `MILVFAttrNone`，两条不增引用的关联均为空；仅 `DBG` 设置调试输出掩码为 `MILVFAttrNone`、销毁位为假。不把这些初态当作转换器已设置。

**本地交接与支持（不新增勾键）。** [管线选型][pipeline-create]传入 `m_mvfIn | m_mvfGenerated`、其设备及暂存分配器；[设备访问器][device-borrow]返回自身成员地址。缓冲反向关联由已审 [`Reset`][buffer-reset] 赋值而非工厂建立；[管线][pipeline-delete]在成功取缓冲后删除并清空自身构建器指针，资源释放处也清理尚存构建器。这些是静态调用边，不保证借用可越过所有者寿命。头部 [new][new-macro]／[delete][delete-macro] 调用点按[宏定义][dispenser]分别接 `Allocate`（交入大小、类型对齐、分配标签）和 `Free`，不计生成运算符；[大小表达式][size]取 UV8 与 UV2 构建器所需空间的较大值，不是第三种选型。转换表、`__if_exists`、声明、模板实例均沿前账，不重计。

**只登记余簇。** 原 16 键扣去本簇 H75a 7／H75b 5，余 H75a 3／H75b 1：上表“顶点字段表示与辅助定位”三键及“平行四边形入口和几何交付”一键仍未勾，本轮未审，不启动并行入口。局部计数只见[本轮权威账](index.md#h75-factory-format-lifecycle-local)。有效 `DBG`／`_PREFIX_`、宏实际展开与去重、生产绑定、C5 映射／等价／验收仍 `NeedsEvidence`；无新增候选取证，不把源内 `E_NOTIMPL` 折算为 `NotImplemented`。正式门不动，四格 `NotRun`，`Stage3=GlobalLocked`。

<a id="h75-final-four-review"></a>

## 收尾包：顶点字段表示（3）与平行四边形交付（1）

[本次权威结转](index.md#h75-final-four-local)。只核上轮未勾的四个显式定义，按物理文件、限定签名和定义位置结转，不另造 methodId。既有方法仅回链；不展开实际模板实例或生产配置。

| 逐定义证据 | 可判的静态合同 |
| --- | --- |
| [x] H75a `MilVertexFormat GetMILVFAttributeOfTextureCoord(DWORD)` — [594–601][uv-bit] | 自由函数，把 `MILVFAttrUV1` 按零基槽索引左移，返回单槽掩码。自身不校验索引、不访问数组、不写状态；[纹理映射](methods-h75-mapping-finalization.md#h75-mapping-finalization-review)使用结果记录已映射位，槽范围仍是调用合同。 |
| [x] H75a `void CHwTVertexMappings<TVertex>::PointToUV(const MilPoint2F &, UINT, TVertex *)` — [692–705][point-to-uv] | 同一索引用于 `m_rgmatPointToUV` 和目标 `ptTx`；将输入 X/Y 交给该槽矩阵的 `TransformPoint`，只向目标对应槽写入，不改变输入、矩阵或其他槽。调用方需提供有效输出及两侧均有效的槽；此处无范围检查、分配或 HRESULT。[共享传输](methods-h75-vertex-attribute-transfer.md#h75-vertex-attribute-transfer-review)在目标字段存在且该槽需生成时调用。 |
| [x] H75b `static DWORD CHwTVertexBuffer<TVertex>::Builder::ReinterpretFloatAsDWORD(float)` — [1239–1242][coverage-bits] | 对按值参数通过 `reinterpret_cast<DWORD &>` 读表示并返回，不做数值转换、钳位或舍入，也不向外借出引用。[普通扫描分支][coverage-use]将覆盖的表示写入 `Diffuse`；不把这段静态描述当作跨编译器表示或生产 ABI 已验。 |
| [x] H75a `HRESULT CHwTVertexBuffer<TVertex>::Builder::AddParallelogram(const MilPoint2F *)` — [1791–1855][parallelogram] | 输入合同为四点，按 `AreWaffling()` 分流。普通路径先预留六个条带顶点，失败即返回，不执行后续字段写入；成功按 `0,0,1,3,2,2` 写 `ptPt`，六个 `Diffuse` 均写 `FLOAT_ONE`，首尾重复用于退化连接。分格路径按值构造四个 `PointXYA`（`a=1`），经栈上分格器链依序交付 `(0,1,3)`、`(3,1,2)`；首个失败跳过第二个，后续失败不回滚先前交付。两路经共同出口回传 HRESULT，本体不直接提交设备，也不保留入参。 |

**去重及有限差集。** [条带预留](methods-h75-vertex-buffer-flush.md#h75-buffer-reservation-review)、[分格接线与 H83 下游](methods-h75-waffle-mapping-packing.md#h75-waffle-mapping-packing-review)、普通扫描、共享传输、顶点字段及 [H75b 配对声明][parallelogram-decl]均不另计。上轮差集 **H75a 3 + H75b 1**，扣本包 **3 + 1**，已定位未勾显式定义余 **0 + 0**；不是正式方法分母已知。有效配置、宏展开／去重、布局与生产绑定、C5 映射／等价／验收仍 `NeedsEvidence`。H75 持续 `PendingExpansion`，正式门不动。

[format-uv2]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hwvertexbuffer.cpp#L768-L773
[format-uv8]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hwvertexbuffer.cpp#L775-L780
[format-uv6]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hwvertexbuffer.cpp#L782-L787
[format-normal]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hwvertexbuffer.cpp#L789-L798
[pipeline-create]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hwpipelinebuilder.cpp#L513-L541
[device-borrow]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/d3ddevice.h#L647-L655
[device-fvf]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/d3drenderstate.h#L466-L469
[pipeline-fvf]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hwpipeline.cpp#L427-L438
[buffer-reset]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/HwVertexBuffer.h#L191-L205
[pipeline-delete]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hwpipeline.cpp#L127-L165
[dispenser]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/common/BufferDispenser.h#L197-L218

[tri-count]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/HwVertexBuffer.h#L431-L434
[tri-borrow]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/HwVertexBuffer.h#L444-L451
[nonindexed-count]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/HwVertexBuffer.h#L461-L464
[nonindexed-borrow]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/HwVertexBuffer.h#L474-L481
[strip-count]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/HwVertexBuffer.h#L491-L494
[strip-borrow]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/HwVertexBuffer.h#L504-L511
[line-count]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/HwVertexBuffer.h#L521-L524
[line-borrow]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/HwVertexBuffer.h#L534-L541
[dynarray]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/common/shared/dynarray.h#L35-L50
[factory]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hwvertexbuffer.cpp#L404-L471
[formats]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hwvertexbuffer.cpp#L768-L798
[typed-factory]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hwvertexbuffer.cpp#L808-L846
[typed-init]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hwvertexbuffer.cpp#L856-L879
[buffer-init]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/HwVertexBuffer.h#L64-L67
[dbg-init]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/HwVertexBuffer.h#L171-L178
[send-format]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/HwVertexBuffer.h#L315-L320
[base-dtor]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/HwVertexBuffer.h#L614-L620
[base-init]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/HwVertexBuffer.h#L772-L788
[uv-bit]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hwvertexbuffer.cpp#L594-L601
[point-to-uv]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hwvertexbuffer.cpp#L692-L705
[coverage-bits]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/HwVertexBuffer.h#L1239-L1242
[coverage-use]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hwvertexbuffer.cpp#L1677
[parallelogram]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hwvertexbuffer.cpp#L1791-L1855
[parallelogram-decl]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/HwVertexBuffer.h#L1002-L1004
[instances]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hwvertexbuffer.cpp#L3039-L3040
[table]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hwvertexbuffer.cpp#L725-L757
[fields]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hwvertexbuffer.cpp#L2806-L3007
[delete-macro]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/HwVertexBuffer.h#L768
[new-macro]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/HwVertexBuffer.h#L1064-L1065
[size]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/HwVertexBuffer.h#L1342-L1350
