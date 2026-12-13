# M10 模块核验 — A13–D07 组合对账

[物理清单（37–48）](../../inventory/m10-abi/files-001.md#L37-L48) · [顺序队列（24–34）](../../plans/m10-abi/queue-001.md#L24-L34) · [权威账](index.md) · [模块账](module-static-verification.md) · [唯一动态](../../reviews/m01-av/index.md#m10-module-static-verification-next)。只聚合既有文档证据，不重搜、不重审、不求值。每行往返清单、队列、原组与处置；D04 有两物理键，其余各一。候选侧只核已登记回边，不推全量映射。

## 覆盖、证据和候选归属（按队列）

| 组与原账 | 覆盖证据与签名 | 生产／消费和候选归属 |
|---|---|---|
| [A13](checklist-001.md#a13-task) | [P01/P02](a13-project.md#p02)／[处置](a13-api-project-static-closure.md#a13-disposition)：一项目，六配置、四导入、13 编译项，**0** 方法。 | PCH 留 A12，GUID 消费留 D06/D07；K9 的 SDK/AOT 项目只是 [A12 对照](a12-pch-static-closure.md#L18)，不能配为同一静态库/PCH。 |
| [A14](checklist-001.md#a14-task) | [P01/P02](a14-include.md#p02)／[处置](a14-api-include-static-closure.md#a14-disposition)：一聚合头到 EOF，15 条直接包含、11 条直接消费，**0** 方法。 | 各被包含头及 A12/D04 保持 owner；K9 项目声明不证明存在等责聚合头，传递定义不计。 |
| [A15](checklist-001.md#a15-task) | [P07](a15-rendercontext.md#p07)／[处置](a15-rendercontext-static-closure.md#a15-disposition)：一头，P05 三键＋P06 四键，**7／7**。 | A14 是直接边；K1 [绘制上下文快照](a09-renderstate.md#a09-ne04)与 [A05 工厂显示集](a05-p17-display-set.md#evidence)是邻接，非 A15 构析、显示集引用或 DPI 弱借用合同。 |
| [A16](checklist-001.md#a16-task) | [P42](a16-p42-support.md) 57 显式键＋[P47](a16-p47-reconcile.md) 九个宏键（P44／P45／P46 为 3＋4＋2），**66／66**，不计 `MtDefine` 或重复声明。 | K0 的引用/QI、K1 位图、K2 双缓冲/流及 K5 系统更新分别回 [D05 P03](d05-p03-com-factory-exports.md)、[P04](d05-p04-factory-resource-target.md)、[P07](d05-p07-buffer-stream-version.md) 原定义列；A05 的工厂实现保留 A05，D05 只记文本映射。PCH／工程／链接留 A12/A13/D07。 |
| [D01](checklist-001.md#d01-task) | [P03](d01-p03-entry-support.md)／[处置](d01-wpfgfx-entry-static-closure.md#d01-disposition)：一文件、一个本地转发 **1／1**，不计下游。 | D04 PCH、D07 链接桩各归本组；[候选](d01-p02-entry-forward.md)只见 NativeAOT 共享库角色，非 K5 实际装载/生命周期；不并入 C01。 |
| [D02](checklist-002.md#d02-task) | [P01](d02-p01-dll-sources.md)／[处置](d02-wpfgfx-sources-static-closure.md#d02-disposition)：一 `.inc` 到 EOF，**0** 方法。 | `SOURCES_USED` 自记不是导入，`av.lib` 重叠及 D07 独立库表不证真实链接；K9 项目邻接不充当导入者。 |
| [D03](checklist-002.md#d03-task) | [P01](d03-p01-dll-resource.md)／[处置](d03-wpfgfx-resource-static-closure.md#d03-disposition)：一 RC、版本与 ETW 两类输入，**0** 方法。 | D07 只有资源编译项和搜索声明；ETW 生成/共享件不重复计，C05 不作本 DLL 版本证据；K9 不证明候选实际资源。 |
| [D04](checklist-002.md#d04-task) | [P01](d04-p01-dll-pch.md)／[处置](d04-pch-static-closure.md#d04-disposition)：两原键到 EOF，12 条 include、11 个文本目标，**0** 方法。 | D01 引号消费、D07 Create/Use，原归属不变；K9 复用 [A12 候选边界](a12-pch-static-closure.md#L18)，无直接配对 C++ PCH 文本证据。 |
| [D05](checklist-002.md#d05-task) | [P11](d05-p11-support-reconciliation.md)／[处置](d05-wpfgfx-def-static-closure.md#d05-disposition)：59＋47 原文本项对 P03–P10 的 106 个命名对照，**0** 本地方法。 | K0/K1/K2/K4/K5/K6/K7 原定义及候选声明沿 P11 分族回链，保留别名/条件及各 owner；106 不是候选全集或有效 PE 数，诊断配置不作生产映射。 |
| [D06](checklist-002.md#d06-task) | [P01](d06-p01-dll-solution.md)／[处置](d06-wpfgfx-solution-static-closure.md#d06-disposition)：一 solution、四格映射，**0** 方法。 | D07 GUID 一致，展示层不替代引用，C11 配置只回链；solution 的 x86→Win32 不补 arm64，也不是 K9 SDK 的等价解决方案。 |
| [D07](checklist-002.md#d07-task) | [P01](d07-p01-dll-project.md)／[处置](d07-wpfgfx-project-static-closure.md#d07-disposition)：一 VC 项目到 EOF，配置／架构／导入及输入输出，**0** 方法。 | `.def`→`.i`→Link 回 D05，PCH／入口／资源回 D04/D01/D03；静态库引用回 A13/C11；K9 SDK/AOT 与 VC 工具链不互证，`Architecture=x86` 不用 `Platform=Win32` 代替。 |

## 缺口与正式待证（沿原组回链，不销项）

| 原组 | 未核证据／后续边界 |
|---|---|
| A13 | [NE01](a13-project.md#a13-ne01)：按入口和六配置核属性优先级、实际 PCH 与链接；A12-NE01 不迁移。 |
| A14 | [NE01](a14-include.md#a14-ne01)：逐消费者核头解析、宏、声明可见性；不外推实际 ABI。 |
| A15 | [NE01](a15-rendercontext.md#a15-ne01)／[NE02](a15-rendercontext.md#a15-ne02)：2D/3D 实际读写和释放顺序、显示集非空/索引/引用与 DPI 弱指针寿命，需调用者与有效配置。 |
| A16 | [P47](a16-p47-reconcile.md) 的组级待证与逐包问题原样保留：实际导出/导入、ABI、回调、引用、堆和失败出参。P47 是归口，不是逐包问题总数；本批不宣称其逐包双向差集清零。 |
| D01 | [P03](d01-p03-entry-support.md)：实际入口桩到源码入口、候选生成入口、失败回滚和退出。 |
| D02 | [原处置](d02-wpfgfx-sources-static-closure.md#d02-disposition)：仍未定位实际导入者，须核外部变量及产物；不判 `.inc` 弃用。 |
| D03 | [P01](d03-p01-dll-resource.md)：版本输入生产边未定位，须核有效路径、宏及两侧实际版本/ETW；不判缺资源。 |
| D04 | [原处置](d04-pch-static-closure.md#d04-disposition)：实际宏集、引号/尖括号解析、同头创建/消费和传递可见性。 |
| D05 | [P11](d05-p11-support-reconciliation.md)：有效 `.i`／宏、原/候选 PE 和真实调用、ABI 与生命周期；候选额外出口未核。 |
| D06 | [原处置](d06-wpfgfx-solution-static-closure.md#d06-disposition)：实际解析、配置映射与产物身份。 |
| D07 | [原处置](d07-wpfgfx-project-static-closure.md#d07-disposition)：有效导入、实际入口与库、资源、DEF 预处理及最终 PE。 |

本批 **11 组／12 文件、74 个既有签名（7＋66＋1）**。按聚合证据与原组逐组对账，物理与已登记签名双向差集 **0／0**，新增定位／Reviewed **0／0**。A13–A15 的四个编号待证往返无差且仍开放；其余八组仅核组级待证归属，未将各簇问题或候选全集作清零。已核回边无新增本地 `CandidateOnly`；[K9](../../plans/m10-abi/mapping.md#L20) 的两条候选线索未结转。模块级候选和问题差集仍 `Unknown`。正式门不动，四格 `NotRun`，`Stage3=GlobalLocked`。
