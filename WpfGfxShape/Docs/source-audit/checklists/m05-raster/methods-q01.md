# M05 Q01 紧凑组账：覆盖表示 → 累积 → 输出

[组门](checklist-001.md#L7) · [原队列](../../plans/m05-raster/queue-001.md#L12) · [物理归属 F001/F002](../../inventory/m05-raster/files-001.md#L12-L13) · [类进度](class-progress.md) · [C1](../../plans/m05-raster/mapping.md#L13)。

`F001`=`core/sw/swlib/aacoverage.cpp`，`F002`=`core/sw/aacoverage.h`，均相对原 `src/Microsoft.DotNet.Wpf/src/WpfGfx/`，以下行号为源码行。原组无已登记 methodId；以原 fileId/定义行作证据键，同名头声明不重计。批号仅为本组局部职责锚。Checked 只表示本片正常兼容性的静态文档交付，非 Equivalent/Passed；不改变正式组、子域、模块或全局门。四格 NotRun，Stage3GlobalLocked。

<a id="q01-lifetime"></a>
## B01 · `CCoverageBuffer` 生命周期

核读 F001:25–84；F002:38–69、98–112、137–165。`CCoverageInterval`／`CCoverageIntervalBuffer` 在本片仅为嵌入块与哨兵布局依赖。三方法体无局部条件编译；F002:53–59 的 DBG/非 DBG 容量 8/32 分别使保留四槽阈值位于索引 4/28。均为内部 C++ `VOID` 合同，不返回 HRESULT；片内无锁、回调或设备寿命操作，不据此推断外部同步。

- [x] `VOID CCoverageBuffer::Initialize()` · F001:25–42 ↔ F002:105 · [B01](#q01-lifetime)。在内嵌块 0/1 建 `INT_MIN` 零覆盖头与 `INT_MAX` 尾（尾的覆盖是标记，后继为 NULL），空块链，当前块为内嵌块，分配游标从 2 起。是一个新生命周期的设置，不是清理仍存活的旧块链。
- [x] `VOID CCoverageBuffer::Destroy()` · F001:51–64 ↔ F002:106 · [B01](#q01-lifetime)。无扩展块时零次释放；否则从内嵌块的后继开始，先保存 next 再 `GpFree`，不释放内嵌块。函数不清空原链接或游标；不承诺重复 Destroy，不能推断销毁后借用节点仍可使用。
- [x] `VOID CCoverageBuffer::Reset()` · F001:73–84 ↔ F002:112 · [B01](#q01-lifetime)。将头直接接回尾，恢复当前块与两个分配游标；不重建哨兵值，不释放或断开扩展块链。正常下一扫描线重新从空覆盖开始，旧行的区间不能作为下一行结果继续消费。

**Q01-NE01 · 生命周期/表示映射待证（owner M05/Q01）。** 原 `core` 内查 `CCoverageBuffer|m_coverageBuffer` 得到 `swlib/aarasterizer.cpp:263,331,382,464,2773,2839` 与 `hw/hwrasterizer.cpp:612,654,803,807` 等边，仅作调用位置线索，不领取 Q02/M08。候选根 `WpfGfxShape/Code/WpfGfxShape` 查 `CCoverageBuffer|CCoverageIntervalBuffer|m_coverageBuffer` 无命中；实际核读 C1 的 `Core/SoftwarePathCoverage.cs:5–40` 和 `Core/SoftwareImageCoverage.cs:3–23`：前者以托管边/图形列表创建覆盖对象，后者可包装路径或组合覆盖，两片未展示同形哨兵/显式释放。不是缺实现结论。影响是空行及相邻扫描线的状态隔离、结果存活期尚不能据此验收；下一取证动作是核 C1 扫描行的状态作用域与消费位置，对比空行和连续行覆盖，不以托管/原生分配次数作为像素等价判据。

<a id="q01-grow"></a>
## B02 · `CCoverageBuffer` 扩容与块复用

- [x] `HRESULT CCoverageBuffer::Grow(__deref_out_ecount(1) CCoverageInterval **ppIntervalNew, __deref_out_ecount(1) CCoverageInterval **ppIntervalEndMinus4)` · F001:94–126 ↔ F002:132–135 · [B02](#q01-grow)。已有后继块直接复用；否则 `GpMalloc` 分配一个完整块，经 `IFCOOM` 后才写新块链。空分配直接到清理返回，未推进当前块或写出参。成功使当前块前移、将游标与阈值分别置于索引 2 和 `INTERVAL_BUFFER_NUMBER - 4`，并回写两个局部指针；旧块不搬迁，由 B01 的 Destroy 统一释放。无方法内 `#if`，布局继承 B01；F002:189–199 的调用点对 HRESULT 提前返回。无独立锁、回调、设备或导出 ABI。

候选延续 NE01：实际核 C1 `SoftwarePathCoverage.cs:438–464`，`GetSamples` 使用每次调用的采样掩码和清零的 8 列栈上计数，未出现块链或同形 HRESULT。从块切换不搬动既有节点，静态预期是它不改变该行覆盖表示；待证的是覆盖密集的正常行跨块前后与候选像素计数/结果是否一致，而非要求候选同样扩块。分配失败接口对应仍待证。

<a id="q01-add"></a>
## B03 · `CCoverageBuffer` 区间累积

- [x] `MIL_FORCEINLINE HRESULT CCoverageBuffer::AddInterval(INT nSubpixelXLeft, INT nSubpixelXRight)` · F002:179–342 ↔ F002:128 · [B03](#q01-add)。要求有序非空亚像素区间；从头定位/分裂已有节点，同一像素加 `right-left`，跨像素分为左段 `8-(left&7)`、中段 8、右段 `right&7`（整像素对齐右端不加覆盖）。拆点保留区间之外的原覆盖，右边界插入时扣回中段新增的 8；覆盖上限 64 由断言表达，不是饱和处理。入片先按四槽阈值调 B02，失败在链变更前跳到 Cleanup，返回原 HRESULT；成功提交分配游标。无体内 `#if`，DBG 容量见 B01；只改内部借用链，无外部 ABI/锁/回调/设备操作。

候选 C1 `SoftwarePathCoverage.cs:438–464` 按采样点构造 64 位掩码，不直接向区间链加计数；数据结构差异不等于像素差异。NE01 验收需对照同像素、对齐右端、跨多个像素、负 X 与已有断点下的每像素样本数，先核两端坐标量化和调用来源，不把断言或累计上限当作对照已通过。

<a id="q01-fill"></a>
## B04 · `CCoverageBuffer` 两种边填充

- [x] `MIL_FORCEINLINE HRESULT CCoverageBuffer::FillEdgesAlternating(__in_ecount(1) const CEdge *pEdgeActiveList, INT nSubpixelYCurrent)` · F002:354–395 ↔ F002:118–121 · [B04](#q01-fill)。从表头后遍历有序活动边，遇 `INT_MAX` 停止；按奇偶配对跳过同 X 的空区间，闭边与下一开边同 X 时合并相接区间，再传 B03。空表不累积；`AddInterval` 失败即返回其 HRESULT，不回滚本行先前区间。
- [x] `MIL_FORCEINLINE HRESULT CCoverageBuffer::FillEdgesWinding(__in_ecount(1) const CEdge *pEdgeActiveList, INT nSubpixelYCurrent)` · F002:406–464 ↔ F002:123–126 · [B04](#q01-fill)。实现按 `WindingDirection` 求和，待回到零才闭区间（不是注释所称 alternate）；跳过零宽区间，接触边处从下一开边重新累积到零，保留原左端。空表与错误传播同上。两者都只读借用边链，不取得所有权，也无锁、回调或设备操作。

F004 `aarasterizer.h:232–262` 的 `ASSERTACTIVELIST` 在 DBG 调 `AssertActiveList`、其他分支为空，Y 在这两体只用于该检查；引用不重计 F004。候选 `SoftwarePathCoverage.cs:438–464` 对半开 Y 激活范围逐采样累计方向，按 `Alternate` 取奇偶，否则取非零。NE01 延续：核同向/反向重叠轮廓、同 X 接触与空行的每像素覆盖，尤其验证交点舍入和坐标原点；找到同规则不证明输入边或输出相同。

<a id="q01-layout-output"></a>
## B05 · 相邻结构与借用输出

- `CCoverageInterval` · F002:38–44：三个字段，无显式方法体。X 到下一节点 X 表示半开像素段，末尾以 `INT_MAX` 识别；尾的覆盖标记不是有效覆盖。节点由缓冲所有，不是独立分配或导出的 ABI。
- `CCoverageIntervalBuffer` · F002:53–69：一个后继和内嵌节点数组，无显式方法体；DBG 8 槽、其他 32 槽。内嵌块由类自身持有，后继块由 B02/B01 分配和释放。两个结构按限定类型各计一次，不造隐式特殊成员的方法框；`CEdge`/`CInactiveEdge` 在本组仅前置声明。
- 借用输出 · F002:137–138 是公开头指针，不是第八个方法。实际核 F003:943–993：通常跳过头，把连续正覆盖区段送 `OutputSpan`，保留零覆盖缝（含 `SRCCOPY` 合同）；补集分支走补集宽度。M08 `hwrasterizer.cpp:795–811` 直接把头交给 `AddComplexScan`，成功后 Reset；这是调用点，不证明下游不会保留指针。这些只作 Q01 交接证据，不新增消费者方法框或更改它们的归属。
- 候选 `SoftwareImageCoverage.cs:113` 以 `PopCount(GetSamples(x,y))` 按值返回覆盖；未在此入口看到借用链。NE01 的输出判据：同剪裁范围比较正覆盖 run、内部零覆盖缝及补集，不把不同存储布局判为不兼容；还需追消费者和 `SRCCOPY` 分支。

<a id="q01-reconciliation"></a>
## B06 · F001/F002 支持与局部对账

| 支持片 | 实读来源、使用者及边界 |
|---|---|
| F001:14–16、105–108 · PCH 与计量 | `swlib/sw.vcxproj:45–61` 列 F001 编译与 `precomp.hpp`；`swlib/precomp.hpp:64` → `sw.h:47` → F002。`shared/inc/AvalonDebugP.h:192,214–235`：`PERFMETER` 分支登记 tag，供 B02 的 `GpMalloc` 消费；另一分支 `MtDefine` 为空。计量初始化是条件支持项，不计为本地方法，也不推断实际构建启用值。 |
| F002:14–33、53–59、163–164 · 声明、常量与 instrumentation | 两个边类型前置引用由 B04 消费；固定 8×8 常量和两档块容量服务 B01–B04 及借用输出。`shared/util/UtilLib/InstrumentationConfig.h:44–45` 的宏声明静态 flags，不新增方法或实例字段；活动边断言的 DBG 开关见 B04。 |

[物理清单](../../inventory/m05-raster/files-001.md#L12-L13) ↔ [Q01 原队列](../../plans/m05-raster/queue-001.md#L12) ↔ [正式组](checklist-001.md#L7) ↔ 本账 B01–B06 ↔ [类进度](class-progress.md) ↔ [动态索引](../../reviews/m01-av/index.md#stage2-evidence-blocker)。F001 的 4 个非内联定义与 F002 的 3 个内联定义相加为 7 个独立签名；F002 的对应声明不重计。F001/F002 都有可执行方法，不把支持片当成零方法文件；没有其他显式本地方法、自由函数或嵌套定义，条件计量单列。Q02/M08 的类型、引用、宏定义体及候选 C# 方法未纳入 Q01 分母。这里只闭合本组可见文本对账，未验收实际配置或映射。

<a id="q01-acceptance-evidence"></a>
**NE01 仍开（owner M05/Q01）。** 追加核读候选 `Direct3D9SoftwareImageRenderer.Affine.cs:108–138`：沿 clip 宽度提交每行，混合循环在组合 coverage 为 0 时跳过像素；这只证明此候选入口的一支，不是 Q01/Q02 原调用的全覆盖映射。可见写入链补证见 B07。实际 DBG/PERFMETER 配置绑定及硬件下游借用寿命未验收，保留原归属，不勾正式门。

<a id="q01-sourcecopy"></a>
## B07 · NE01 正常仿射 SourceCopy 输出补证

- 原 F003:450–465 在一像素行的最后一个子行输出再 Reset；F003:950–990 普通分支只交正覆盖 run，补集分支交整个补集宽度。此处仅检查 Q01 交接，不计 Q02 方法。
- 候选 `Direct3D9SoftwareImageRenderer.cs:131–141` 绑定 `BlendSpan`；`Direct3D9SoftwareRenderTargetSurface.cs:279–303,321–347` 设置请求并在边界检查后调用 scan pipeline，`Direct3D9SoftwareScanPipeline.cs:55–77` 运行有效代次的操作；`Direct3D9SoftwareImageRenderer.cs:344–349` 在 `_coverage` 非空且未先转到原生浮点分支时转入仿射混合。
- `Direct3D9SoftwareImageRenderer.Affine.cs:108–138,182–189` 的非浮点仿射片提交整行 clip 范围，但有效覆盖为零时不写入；有效覆盖大于零时，`SourceCopy` 写覆盖缩放后的源分量，不读取旧目标做合成。对同一剪裁范围、双方都判定零覆盖的普通内部缝，原路径不提交、此候选虽提交却不写，不能把 span 数差异判成零覆盖像素被覆盖。不外推到补集、其他像素格式、效果回调或不同边量化。
- 尚未闭合：原补集的 span 内有效覆盖和候选对应入口缺直接证据；候选这个仿射调用显式传 `complementAlpha=false`。补集有界核查及判据见 B08。边入参与量化证据仍留 NE01。

<a id="q01-complement"></a>
## B08 · NE01 补集覆盖有界核查

- 原 F003:340–377、950–955：非负因子启用补集，使用单独边界；宽度内提交 span。F003:654–725 的 8 位打包覆盖分支先取 `round(4 × 样本数 × 因子)`；无源 alpha 时直接用 256 减去该值，有源 alpha 时先按源码舍入乘入源 alpha 再求补，最后按尺度写色。这里查到的是覆盖操作写入，非对所有下游混合、格式或裁剪的结论。
- 候选 Core 搜索 `ComplementAlpha|complementAlpha|64 - .*overage|~.*GetSamples|MilCombineMode.Exclude`：请求携带标志不代表消费；B07 仿射传 false。`SoftwareImageCoverage.cs:162` 是 `first & ~second`，`GeneratedStrokeGeometry.cs:57–70` 用于矩形描边内外形差集，不证明实现原路径的因子、源 alpha 或补集边界。此边界内未定位直接映射，不判缺实现。
- **验收仍待证（owner M05/Q01）**：先静态追出使用同一补集调用场景的两个入口与最终合成者；对补集边界外、边界内原覆盖为 0、部分覆盖、完全覆盖，分别对照因子 0/0.5/1、无 alpha 与半透明源的有效尺度和目标通道是否写入。边界外须不提交该补集；覆盖为 0 的边界内像素须按原分支使用全尺度；其余须核上述舍入与最终合成，不能仅比较提交宽度。如能以调用绑定和分支公式证实即可静态验收；不假定只能动态证明。此待证不阻塞 Q02 独立边输入的本地文本审查。
