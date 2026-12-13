# M07 D-perf：串行调度核查及 CDumper 静态证据

<a id="dispatch-audit"></a>

## 调度核查（不是 13 模块逐签名对账）

从[唯一动态索引](../../reviews/m01-av/index.md#stage2-evidence-blocker)及[13 模块原账入口](../index.md#13模块阶段二总表)核对。组页创建、局部交付和正式验收是三种状态；未勾父框不自动构成新批，旧「下一」不复领。

| 模块原账 | 核查所得，不另行领取 |
| --- | --- |
| [M01](../m01-av/index.md)、[M02](../m02-composition/index.md) | 沿用动态索引对 C07/N04、Q15 的排除；两处既有交付不重做，余项是其待证合同，不能概括其他模块。 |
| [M03](../m03-resources/index.md#阶段二权威汇总)、[M04](../m04-geometry/index.md)、[M05](../m05-raster/index.md) | M03 原组已有局部物理对账，模块核对与正式验收仍分开；M04 按类进度账；M05 有分区对账及验收阻碍簇。都不以旧清单快照或未勾父门判定新批。 |
| [M06](../m06-effects/index.md#l-platform-local) | L-platform/F133 明记只做归属回链、未开源码，P-trans/P-shader 亦留原账；不在本次领取。 |
| [M07](index.md#next-d-perf) | D-perf 有逐签名的「仅登记」项，F011:M003–M006 正好同一嵌套类；D-bitmap 的其他类仍未审，本次不领。 |
| [M08](../m08-device/index.md) | 有局部交付及待展开组；例如 [H57 复核](../m08-device/h57-remainder-clusters.md#h57-residual-scope)未发现值得再派的主要职责包，不用薄转发另造任务，也不外推到全模块。 |
| [M09](../m09-targets/index.md)、[M10](../m10-abi/index.md) | M09 有局部权威账，不以创建状态调度；M10 组级静态对账不等于验收，I14-NE04/05 及 [I03](../m10-abi/module-support-effective-input-gate.md)原缺件不重查。 |
| [M11](../m11-foundation/index.md)、[M12](../m12-generation/index.md)、[M13](../m13-support/index.md) | 入口各有创建与 PendingExpansion 记录，不充当当前领取或正式审查完成的依据；M12 的物理归属保持原界。 |

[现行规则](../rules.md#紧凑交付约定q08-试点推广)：“结转并回读本批后，可按唯一续接串行处理不依赖该未决项的静态批；依赖项与正式验收门不跳过。”本批用原组 `M07-S2-D-perf`，原 F011 和原方法键。`CDumper` 所需证据是本地诊断链、普通文件输出及直接调用边，不读取 M10 的槽、历史导入、生成/Copy/消费产物；实际启用与生产绑定仍待证。不是重新领取已审的导出、统计更新或作用域采样。

<a id="d-perf-dumper"></a>

## 有界职责：计量登记链与输出总控

[签名账](methods-d-perf.md#f011-perf) · [物理账](../../inventory/m07-text/files-001.md#L24-L25) · [组页](checklist-001.md#d-perf-task)。原根 `src/Microsoft.DotNet.Wpf/src/WpfGfx/`，实读 `core/glyph/perf.h:23–198`、`core/glyph/perf.cpp:23–38`、`core/sw/swlib/bilinearspan.cpp:43–52`。后者仅证文件作用域 `DeclarePerfAcc` 入口；不接管 M05 消费方法。F011 `#ifdef ENABLE_SIMPLE_PERF` 未定义时四个定义均不生效；不推定目标实际宏值或构建配置。四项均为 `SourceLocated / NeedsEvidence(mapping) / Reviewed / NeedsEvidence(finding)`，仅完成本地静态审查。

| 原方法键及完整签名 | 定义与合同 |
| --- | --- |
| F011:M003 `CPerfAcc::CDumper::CDumper()` | `perf.h:115–118`：将登记头置空，不分配节点、不开文件。空头是构造后初态，不证明跨翻译单元的构造先后。 |
| F011:M004 `void CPerfAcc::CDumper::Add(CPerfAcc* pAcc)` | `perf.h:119–123`：把旧头写进传入节点的 `m_pNext`，再替换头；正常串行登记按逆登记序遍历。只借用节点，不分配、不释放、不检查空指针或重复登记，无本地同步；有有效、未重复登记且寿命覆盖遍历的上游前提。`perf.h:90` 见构造转交 `this`，不是本批对外层构造的独立审查。 |
| F011:M005 `CPerfAcc::CDumper::~CDumper()` | `perf.h:124–126`：析构体直接调用 `Dump()`，不清链、不释放节点；与 F010:30–35 的静态对象和显式转发共用输出入口，无“一次输出”标记。注释说明显式入口的动机，不证明实际退出时序。 |
| F011:M006 `void CPerfAcc::CDumper::Dump()` | `perf.h:127–138`：以 `wt` 打开固定诊断文件，失败则不遍历且不向调用者返回状态；成功时按链委托 `CPerfAcc::Dump(FILE*)`，空链仍开关文件。正常返回前调用 `fclose`，不检查其结果、不清链；再次成功打开走覆盖模式而非追加。逐节点格式与统计口径留 F011:M007，本批仅引用调用边。 |

**候选与待证（原 owner：M07 D-perf）。** 在 `WpfGfxShape/Code/WpfGfxShape` 定向检索 `perfDump\.txt|DumpInstrumentationData|ENABLE_SIMPLE_PERF|ColorSource_Image_ScanOp|class\s+CDumper|CPerfAcc`，无匹配；未定位托管生产边，不排除异名诊断出口，不能判等价或缺实现。P1 留有效宏、平台和候选入口：取得实际配置，再按注册与输出语义回查候选。P2 留跨单元登记/销毁时序、显式输出触发与登记对象存活、串行化及打开/关闭结果：以空链、正常登记、打开失败、重复显式输出及退出顺序区分静态推论与实际合同。P3 的计时/消费口径不在本批。四个已登记键静态 Reviewed 净增四，定义键净增零；F011:M001、M007、M008 仍未审。`Confirmed`／`NotImplemented` 无新增；组子门、D、M07、全局正式门保持未勾，完整分母仍 `Unknown / MethodInventoryIncomplete`，四格 `NotRun`，`Stage3=GlobalLocked`。
