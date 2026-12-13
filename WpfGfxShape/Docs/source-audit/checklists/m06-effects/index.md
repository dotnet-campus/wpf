# M06 effects 第二阶段检查清单

[总入口](../index.md) · [规则/父完成定义](../rules.md) · [原计划](../../plans/m06-effects/index.md)
范围common/effects/**及core/fxjit/**，owner=M06；86唯一组/136物理文件。仅清单创建，不代表方法展开、审查或验收完成。全部PendingExpansion / NotReviewed，mapping=NeedsEvidence；方法Unknown / MethodInventoryIncomplete，新增方法审查0。x86/x64/托管NotRun，Stage3=GlobalLocked；不预造空方法页/review。
fileId沿用原inventory的Fnnn（模块上下文M06），不另造编号；稳定任务ID=M06-S2-原组键。创建时组父框及子框均未勾；实际有限交付见各组，正式父门不动。

<a id="e-list-local"></a>
## E-list 有限账汇总

[B01 布局、构析与 QI](methods-e-list.md#e-list-life)、[B02 堆宏](methods-e-list.md#e-list-alloc)、[B03 添加委派](methods-e-list.md#e-list-add)、[B04 添加事务](methods-e-list.md#e-list-addtxn)、[B05 元数据读取](methods-e-list.md#e-list-metadata)、[B06 参数拷贝与借用](methods-e-list.md#e-list-paramdata)、[B07 逐效果资源读取](methods-e-list.md#e-list-effectresources)、[B08 平坦资源读取](methods-e-list.md#e-list-flat)及[B09 清理与替换](methods-e-list.md#e-list-mutation)：再加[B10 工厂及组尾](methods-e-list.md#e-list-closeout)，有限静态 Reviewed 27 条（类内 26：F001 显式 17、F002 COM/堆宏实例 9；F001 自由函数 1）；`ParamBlock` 无显式方法，不另计。E-LIST-NE01–09 验收待证，Confirmed / NotImplemented 无新增。下方正式子域与模块门不动；顶部 `PendingExpansion / NotReviewed` 为清单创建快照。模块分母 Unknown / MethodInventoryIncomplete；x86 Managed / x64 Managed / x86 Native / x64 Native 均 NotRun，Stage3GlobalLocked。

J 相邻支持：[J-build](support-j.md#j-build) 已核两配置文件、零本地源方法；J-BUILD-NE01 仍待证。[J-collector-build](support-j.md#j-collector-build) 已核项目和旧入口、零本地源方法；J-COLLECTOR-BUILD-NE01 仍待证。[J-collector-pch](support-j.md#j-collector-pch) 已核两个包含支持文件、零本地方法；J-COLLECTOR-PCH-NE01 仍待证。[J-typedefs](j-typedefs-group-reconciliation.md#j-typedefs-physical) F082 本地显式定义 4/4（净增 3），含通用系统直接支持；J-TYPEDEFS-NE01 正式待证。[J-types](support-j.md#j-types) 已登记类型及分支宏，J-TYPES-NE01 待证。[J-sal](support-j.md#j-sal) 已登记分析注解和空回退，J-SAL-NE01 待证。[J-warp](support-j.md#j-warp) 平台头支持及一类两条构析有限 Reviewed，J-WARP-NE01 待证。公共头支持：[J-support](support-j-public.md#j-support)，声明不计定义，验收待证；[J-operations](support-j-public.md#j-operations) 已登记条件分类及类型，未新增 Reviewed；[J-variable](support-j-public.md#j-variable) 一类三条本地定义有限 Reviewed，跨组声明不重计，验收待证；[J-simd](support-j-public.md#j-simd) 已登记条件包含，未新增 Reviewed；[J-access](j-access-group-reconciliation.md#j-access-physical) 15/15 个本地定义（净增 11），J-ACCESS-NE01 待证；[J-Branch](j-branch-group-reconciliation.md#j-branch-physical) 14/14 个本地定义（净增 12），四类显式本体完整，J-BRANCH-NE01 待证；[J-MmValue](j-mmvalue-group-reconciliation.md#j-mmvalue-physical) 本地 21/21（净增 18），一类显式本体完整，J-MMVALUE-NE01 待证；[J-XmmValue](j-xmmvalue-group-reconciliation.md#j-xmmvalue-physical) 本地 30/30（净增 27），一类显式本体完整，J-XMMVALUE-NE01 待证；[J-C_LazyVar](support-j-public.md#j-lazyvar) 五条有限 Reviewed，显式本体完整一类、局部零类；[J-C_s32](support-j-public.md#j-s32) 六条有限 Reviewed，显式本体完整一类、局部零类。[J-C_f32x1](support-j-public.md#j-f32x1) 有限 Reviewed 净增 43 条（F010 14、F040 29），另 1 声明待绑定；完整零类、局部一类，J-F32X1-NE01/02 待证，C2 仍为 NeedsEvidence。

<a id="j-f32x4-local"></a>
## J-C_f32x4 现行有限账

[前片](methods-j-f32x4.md)有限 Reviewed 94 条；[同组余片](methods-j-f32x4.md#j-f32x4-remainder)净增 **12 条**（F011 8 条定义、F041 4 条内联）。累计有限 Reviewed **106 条**（F011 31、F041 75），与本地签名窗中所有定义对账一致；F041 的配对声明不重计。另 2 条外置比较只登记 F066 / J-P_f32x4 的物理定义归属，不计 Reviewed 或本地分母。类账完整 0、局部 1（本地已审，外置未审），`f32x4` 为零显式方法布局支持。J-F32X4-NE01/02 验收待证，C2 仍为 NeedsEvidence；Confirmed / NotImplemented 无新增，M06 分母仍 Unknown / MethodInventoryIncomplete，正式门不动。

<a id="j-s16x8-local"></a>
## J-C_s16x8 现行有限账

[声明、布局及内联](methods-j-s16x8.md#j-s16x8-layout-inline)与[两个 BinaryOperation 重载](methods-j-s16x8.md#j-s16x8-binary-operation)共 6 条；[两条移位定义](methods-j-s16x8.md#j-s16x8-shift)净增 2 条（F013）。[同组对账](methods-j-s16x8.md#j-s16x8-closeout)累计有限 Reviewed **8 条**（F013 4、F043 4），F043 配对声明不重计。显式本体完整 1 类、局部 0 类；`s16x8` 是零显式方法的布局支持。[J-S16X8-NE01](methods-j-s16x8.md#j-s16x8-ne01)及 C2 映射仍为 NeedsEvidence，Confirmed / NotImplemented 无新增；模块分母仍 Unknown / MethodInventoryIncomplete，正式门不动，四格 NotRun，Stage3GlobalLocked。

<a id="j-s32x4-local"></a>
## J-C_s32x4 现行有限账

[首片](methods-j-s32x4.md#j-s32x4-first) 5 条，[普通数值续片](methods-j-s32x4.md#j-s32x4-numeric) 16 条，[引用比较末片](methods-j-s32x4.md#j-s32x4-reference)净增 **1 条**（F045）。[物理对账](j-s32x4-group-reconciliation.md#j-s32x4-physical)全文回读后一次结转：本地 **22/22**（F014 11、F045 11），未审定义及直接支持差集为零；11 条配对声明不重计，另 3 条仅见声明，不计定义。完整 0 类、局部 1 类，布局支持零方法。[NE01](methods-j-s32x4.md#j-s32x4-ne01)、[NE02](methods-j-s32x4.md#j-s32x4-ne02)、[NE03](methods-j-s32x4.md#j-s32x4-ne03)与 C2 映射仍待证；Confirmed / NotImplemented 无新增。模块完整分母 Unknown / MethodInventoryIncomplete；正式门不动，四格 NotRun，Stage3GlobalLocked。

<a id="j-u128x1-local"></a>

## J-C_u128x1 现行有限账

[本地显式本体](methods-j-u128x1.md#j-u128x1-closeout)累计有限 Reviewed **19 条**（F015 6、F046 13），配对声明不重计；本地显式本体完整 1 类，局部 0 类。[J-U128X1-NE01](methods-j-u128x1.md#j-u128x1-ne01)与 C2 映射仍为 NeedsEvidence，Confirmed / NotImplemented 无新增。模块完整分母仍为 Unknown / MethodInventoryIncomplete；正式门不动，四格 NotRun，Stage3GlobalLocked。

<a id="j-u16x4-local"></a>

## J-C_u16x4 现行有限账

[引用右项](methods-j-u16x4.md#j-u16x4-reference)净增 **6 条**（F016 1、F047 5）。[局部对账](methods-j-u16x4.md#j-u16x4-closeout)：F047 两条 `C_u32x2` 打包定义由[对应类批](methods-j-u32x2.md#j-u32x2-pack)审查后，有限 Reviewed **53/53 条物理定义**（F016 14/14、F047 39/39）。`C_u16x4` 本地定义已审齐；4 条外置及 `operator<<=` 待绑定均不计本地定义，类账仍为完整 0 类、局部 1 类。[NE01](methods-j-u16x4.md#j-u16x4-ne01)、[NE02](methods-j-u16x4.md#j-u16x4-ne02)、[NE03](methods-j-u16x4.md#j-u16x4-ne03)及 C2 映射均为 NeedsEvidence；Confirmed / NotImplemented 无新增。M06 分母仍为 Unknown / MethodInventoryIncomplete，正式门不动，x86 Managed / x64 Managed / x86 Native / x64 Native 均 NotRun，Stage3GlobalLocked。

<a id="j-u16x8-local"></a>

## J-C_u16x8 现行有限账

前五片累计 41 条有限 Reviewed（5＋3＋22＋6＋5），[分量复制及 F017 直接边](methods-j-u16x8.md#j-u16x8-replicate)增 15 条（F048 2、F017 13），本轮[通用分量重排](methods-j-u16x8.md#j-u16x8-shuffle)净增 **2 条 SourceLocated / Reviewed**（均属 F017）。[收尾对账](methods-j-u16x8.md#j-u16x8-closeout)在 [`C_u32x4` B05](methods-j-u32x4.md#j-u32x4-pack) 审查两条 F048 定义后累计 **60/60 条组内物理定义**（F017 **15/15**、F048 **45/45**）。`C_u16x8` 本地 **58/58**，本地显式本体完整 **1 类**；含外置及待绑定声明的类账仍为完整 **0 类**、局部 **1 类**。`u16x8` 为零显式方法布局支持。

组内物理未审定义余 **0 条**。F048:127–128 的 `C_u32x4::PackSignedSaturate` 保留原限定类型及 F048 物理归属；F051 的配对声明不重计，不算本组第二个局部类。15 条本地配对声明不重计；4 条外置声明回连 F055，1 条待绑定声明不进本地定义分母。

[NE01](methods-j-u16x8.md#j-u16x8-ne01) 与 C2 映射仍为 NeedsEvidence；Confirmed / NotImplemented 净增 0。M06 方法分母仍为 Unknown / MethodInventoryIncomplete，正式门不动，x86 Managed / x64 Managed / x86 Native / x64 Native 均 NotRun，Stage3GlobalLocked。

<a id="j-u32-local"></a>

## J-C_u32 现行有限账

[类末四键](methods-j-u32.md#j-u32-tail)净增 **4 条 SourceLocated / Reviewed**（F018 2、F049 2），由 55 到 **59/59**（F018 18、F049 41）。[本地对账](methods-j-u32.md#j-u32-closeout)：18 条配对声明不重计，剩余 0；`C_u32` 本地定义账完整 **1 类**、局部 **0 类**，不是正式组或模块验收。[NE01](methods-j-u32.md#j-u32-ne01)–[NE07](methods-j-u32.md#j-u32-ne07) 与 C2 仍为 NeedsEvidence；Confirmed / NotImplemented 无新增，M06 方法分母仍为 Unknown / MethodInventoryIncomplete，正式门不动，四格 NotRun，Stage3GlobalLocked。后继仅见[唯一续接](../../reviews/m01-av/index.md#stage2-evidence-blocker)。

<a id="j-u32x2-local"></a>

## J-C_u32x2 现行有限账

[普通交错](methods-j-u32x2.md#j-u32x2-interleave)后已有 44 条有限 Reviewed；[跨文件打包](methods-j-u32x2.md#j-u32x2-pack) 2 条、[引用右项](methods-j-u32x2.md#j-u32x2-reference) 7 条、[移位](methods-j-u32x2.md#j-u32x2-shift) 5 条，净增 **14 条 SourceLocated / Reviewed**。[类末对账](methods-j-u32x2.md#j-u32x2-closeout) **58/58**（F019 19、F050 37、F047 2），类未审定义和未绑定声明均为 0；显式本体完整 **1 类**、局部 **0 类**。组内物理定义 **56/56**，两条打包只计 F047；21 条配对声明、零显式方法布局 `u32x2` 及跨组佐证不加计。模块完整分母仍为 Unknown / MethodInventoryIncomplete；[NE01](methods-j-u32x2.md#j-u32x2-ne01) 与 C2 待证，Confirmed / NotImplemented 无新增。正式门不动，四格 NotRun，Stage3GlobalLocked。后继仅见[唯一续接](../../reviews/m01-av/index.md#stage2-evidence-blocker)。

<a id="j-u32x4-local"></a>

## J-C_u32x4 现行有限账

[B01–B02 布局与初始化／赋值](methods-j-u32x4.md#j-u32x4-init) 9 条，[B03 普通同型右项按值运算及直接助手](methods-j-u32x4.md#j-u32x4-object-binary) 10 条；[B04 扩宽乘法、交错与相邻四字值右项](methods-j-u32x4.md#j-u32x4-wide-interleave) 14 条；[B05 有符号分量饱和打包](methods-j-u32x4.md#j-u32x4-pack) 2 条（均属 F048）；[B06 普通复合赋值与直接助手](methods-j-u32x4.md#j-u32x4-compound) 14 条；[B07 普通引用右项及直接助手](methods-j-u32x4.md#j-u32x4-reference) 8 条；[B08 普通移位、返回与回写](methods-j-u32x4.md#j-u32x4-shift) 6 条；[B09 普通取反、转换、分量及混合](methods-j-u32x4.md#j-u32x4-remaining)净增 **9 条 SourceLocated / Reviewed**（F020 8、F051 1）。[类末对账](methods-j-u32x4.md#j-u32x4-closeout) **72/72**（F020 29、F051 41、F048 2），未审定义、未绑定声明均为 0。本组物理定义 **70/70**；F048 两条仅在[原物理账](methods-j-u16x8.md#j-u32x4-pack-physical)勾选，汇总不重计，F051 配对声明不计。显式本体完整 **1 类**、局部 **0 类**，M06 完整分母仍为 Unknown / MethodInventoryIncomplete。[NE01](methods-j-u32x4.md#j-u32x4-ne01)／[NE02](methods-j-u32x4.md#j-u32x4-ne02)／[NE03](methods-j-u32x4.md#j-u32x4-ne03)／[NE04](methods-j-u32x4.md#j-u32x4-ne04)／[NE05](methods-j-u32x4.md#j-u32x4-ne05)／[NE06](methods-j-u32x4.md#j-u32x4-ne06)／[NE07](methods-j-u32x4.md#j-u32x4-ne07)／[NE08](methods-j-u32x4.md#j-u32x4-ne08) 与 C2 待证，Confirmed / NotImplemented 净增 0。正式门不动，四格 NotRun，Stage3GlobalLocked。后继仅见[唯一续接](../../reviews/m01-av/index.md#stage2-evidence-blocker)。

<a id="j-u64-local"></a>

## J-C_u64 现行有限账

[B01 布局、构造／赋值与位宽转换](methods-j-u64.md#j-u64-init) 6 条，[B02 按值二元运算及直接助手](methods-j-u64.md#j-u64-binary) 7 条；[B03 复合赋值入口](methods-j-u64.md#j-u64-compound)及[B04 按值逻辑移位](methods-j-u64.md#j-u64-shift)净增 **8 条 SourceLocated / Reviewed**（F052 6、F021 2）。[局部结转](methods-j-u64.md#j-u64-inventory)累计 **21/21**（F021 9/9、F052 12/12），未审本地定义 **0**；9 条配对声明不重计；[五条声明归属定位](methods-j-u64.md#j-u64-binding)命中 **0/5**，均待证、不计分母，Reviewed 无新增。显式本体完整 0 类、局部 1 类。[NE01](methods-j-u64.md#j-u64-ne01)／[NE02](methods-j-u64.md#j-u64-ne02)／[NE03](methods-j-u64.md#j-u64-ne03)／[NE04](methods-j-u64.md#j-u64-ne04) 与 C2 仍为 NeedsEvidence，Confirmed / NotImplemented 净增 0。M06 完整分母 Unknown / MethodInventoryIncomplete；正式门不动，四格 NotRun，Stage3GlobalLocked。后继仅见[唯一续接](../../reviews/m01-av/index.md#stage2-evidence-blocker)。

<a id="j-u64x1-local"></a>

## J-C_u64x1 现行有限账

[B01 布局及构造／赋值](methods-j-u64x1.md#j-u64x1-init) 5 条；[B02 普通按值二元运算及直接助手](methods-j-u64x1.md#j-u64x1-binary) 12 条；[B03 复合赋值及直接助手](methods-j-u64x1.md#j-u64x1-compound) 12 条；[B04 引用右项及直接助手](methods-j-u64x1.md#j-u64x1-reference)净增 **6 条 SourceLocated / Reviewed**（F022 1、F053 5）。[类末对账](methods-j-u64x1.md#j-u64x1-local-inventory)累计 **35/35**（F022 9/9、F053 26/26），未审本地定义 0，配对声明 9 不重计，未绑定声明 0。显式本体完整 1 类、局部 0 类。[NE01](methods-j-u64x1.md#j-u64x1-ne01)／[NE02](methods-j-u64x1.md#j-u64x1-ne02) 与 C2 仍为 NeedsEvidence，Confirmed / NotImplemented 净增 0。M06 完整分母仍为 Unknown / MethodInventoryIncomplete；正式门不动，四格 NotRun，Stage3GlobalLocked。后继仅见[唯一续接](../../reviews/m01-av/index.md#stage2-evidence-blocker)。

<a id="j-u64x2-local"></a>

## J-C_u64x2 现行有限账

[整类证据账](methods-j-u64x2.md#j-u64x2-closeout)净增 **39 条 SourceLocated / Reviewed**，累计 **39/39**（F023 11/11、F054 28/28）。未审本地定义 0，配对声明 11 不重计，未绑定声明 0；显式本体完整 1 类、局部 0 类。布局/配置/值来源 [NE01](methods-j-u64x2.md#j-u64x2-ne01) 与 [C2 映射 NE02](methods-j-u64x2.md#j-u64x2-ne02) 均为 NeedsEvidence，Confirmed / NotImplemented 净增 0。M06 完整分母仍为 Unknown / MethodInventoryIncomplete；正式门不动，四格 NotRun，Stage3GlobalLocked。后继仅见[唯一续接](../../reviews/m01-av/index.md#stage2-evidence-blocker)。

<a id="j-u8x16-local"></a>

## J-C_u8x16 现行有限账

[整类证据账](methods-j-u8x16.md#j-u8x16-closeout)净增 **43 条 SourceLocated / Reviewed**，组内物理定义累计 **43/43**（F024 8/8、F055 35/35），未审本地定义 0。`C_u8x16` 本地显式本体 **39/39**，本体完整 1 类，计入两条未绑定声明后类型闭包完整 0、局部 1；F055 余 4 条是 [`C_u16x8` 跨类型定义](methods-j-u8x16.md#j-u16x8-pack-physical)，仅在 F055 加计，不计第二个类批或回加 F048。F055 的 8 条本地配对声明及 F048 的 4 条跨组声明均不重计。[NE01](methods-j-u8x16.md#j-u8x16-ne01)／[NE02](methods-j-u8x16.md#j-u8x16-ne02)／[C2 NE03](methods-j-u8x16.md#j-u8x16-ne03)均为 NeedsEvidence，Confirmed / NotImplemented 净增 0。M06 完整分母仍为 Unknown / MethodInventoryIncomplete；正式门不动，四格 NotRun，Stage3GlobalLocked。后继仅见[唯一续接](../../reviews/m01-av/index.md#stage2-evidence-blocker)。

<a id="j-u8x8-local"></a>

## J-C_u8x8 现行有限账

[整类证据账](methods-j-u8x8.md#j-u8x8-closeout)净增 **42 条 SourceLocated / Reviewed**，组内物理定义 **42/42**（F025 7/7、F056 35/35），未审本地定义 0。`C_u8x8` 显式本体 **38/38**，本体完整 1 类；含两条未绑定声明时类型闭包完整 0、局部 1。F056 的 4 条 [`C_u16x4` 饱和打包](methods-j-u8x8.md#j-u16x4-pack-physical)只计 F056，不回加 F047 或另计类批；F056 的 7 条本地配对声明及 F047 的 4 条跨组声明均不重计。[NE01](methods-j-u8x8.md#j-u8x8-ne01)／[NE02](methods-j-u8x8.md#j-u8x8-ne02)／[C2 NE03](methods-j-u8x8.md#j-u8x8-ne03)均为 NeedsEvidence，Confirmed / NotImplemented 净增 0。M06 完整分母仍为 Unknown / MethodInventoryIncomplete；正式门不动，四格 NotRun，Stage3GlobalLocked。后继仅见[唯一续接](../../reviews/m01-av/index.md#stage2-evidence-blocker)。

[紧凑交付](../rules.md#紧凑交付约定q08-试点推广)以 [J-C_u8x16](#j-u8x16-local) 和 [J-C_u8x8](#j-u8x8-local) 为既有实例：整类静态批共享同形合同、逐签名存证，一批一次同步状态与索引；未绑定声明和映射仍待证，不阻塞不依赖它们的静态批，也不放宽正式门。领取仍以[唯一续接](../../reviews/m01-av/index.md#stage2-evidence-blocker)为准。

<a id="j-pvoid-local"></a>

## J-PVOID 现行有限账

[类型视图职责](methods-j-pvoid.md#j-pvoid-view)既有 33 条与[共享指针整组余项](j-pvoid-group-reconciliation.md#j-pvoid-physical)净增 35 条合计 **68/68**（F031 15、F064 53）。F064 的 15 条配对声明不重计，`C_pVoid`、`R_void`、`TIndexer` 的本地定义皆已覆盖；活动模板实例与正式闭包未证。[NE01／NE02](methods-j-pvoid.md#j-pvoid-ne01) 与[范围外 NE03](methods-j-pvoid.md#j-pvoid-ne03)均待证；Confirmed / NotImplemented 净增 0。M06 完整分母仍为 Unknown / MethodInventoryIncomplete；正式门不动，四格 NotRun，Stage3GlobalLocked。[唯一续接](../../reviews/m01-av/index.md#stage2-evidence-blocker)。

<a id="j-p-f32x1-local"></a>

## J-P_f32x1 现行有限账

[普通指针包装职责](methods-j-p-f32x1.md#j-p-f32x1-wrapper)既有 2 条与[本地整组余项](j-p-f32x1-group-reconciliation.md#j-p-f32x1-physical)净增 20 条合计 **22/22**（F032 9、F065 13），正式闭包完整 **0 类**。该定位数不等于有效编译定义数，不将同名定义文本作两条活跃覆盖键，不重计继承模板。[编译归属／布局 NE01](methods-j-p-f32x1.md#j-p-f32x1-ne01)、[C2 NE02](methods-j-p-f32x1.md#j-p-f32x1-ne02)待证；Confirmed / NotImplemented 净增 0。M06 完整分母仍 Unknown / MethodInventoryIncomplete；正式门不动，四格 NotRun，Stage3GlobalLocked。[唯一续接](../../reviews/m01-av/index.md#stage2-evidence-blocker)。

<a id="j-p-f32x4-local"></a>

## J-P_f32x4 现行有限账

[普通接口合同](methods-j-p-f32x4.md#j-p-f32x4-contract)新增 **47 条 Reviewed**（F033 3、F066 44），仅覆盖声明布局、接口返回／写回和安全的跨组物理配对，不覆盖底层实现。[本地余项](j-p-f32x4-group-reconciliation.md#j-p-f32x4-physical)补齐 4 条接口，累计 **51/51**（F033 3、F066 48）；另有 **2 个私有声明未绑定**，不入定义分母。F041 的两条配对声明不重计。本地完整闭包 **0 类**。[配置／布局 NE01](methods-j-p-f32x4.md#j-p-f32x4-ne01) 与 [C2 NE02](methods-j-p-f32x4.md#j-p-f32x4-ne02)待证；[后续独立组 NE03](methods-j-p-f32x4.md#j-p-f32x4-ne03)单列，底层项未勾。Confirmed / NotImplemented 净增 0；模块分母仍 Unknown / MethodInventoryIncomplete，正式门不动，四格 NotRun，Stage3GlobalLocked。[唯一续接](../../reviews/m01-av/index.md#stage2-evidence-blocker)。

<a id="j-p-s32x4-local"></a>

## J-P_s32x4 现行有限账

[普通接口与声明布局](methods-j-p-s32x4.md#j-p-s32x4-contract)一次交付，F067 本地 **11/11** 显式定义有限 Reviewed（代理 9、指针构造 2）；本地未审定义与未绑定声明均为 0，正式闭包 0 类。跨组声明／继承不重计。[绑定与布局 NE01](methods-j-p-s32x4.md#j-p-s32x4-ne01)、[C2 NE02](methods-j-p-s32x4.md#j-p-s32x4-ne02)待证，[底层独立范围 NE03](methods-j-p-s32x4.md#j-p-s32x4-ne03)未领取、未勾。Confirmed / NotImplemented 净增 0；模块分母仍 Unknown / MethodInventoryIncomplete，正式门不动，四格 NotRun，Stage3GlobalLocked。[唯一续接](../../reviews/m01-av/index.md#stage2-evidence-blocker)。

<a id="j-p-u128x1-local"></a>

## J-P_u128x1 现行有限账

[普通图形接口、声明布局及正常状态](methods-j-p-u128x1.md#j-p-u128x1-contract)一次交付，F068 本地 **11/11** 显式定义有限 Reviewed（代理 9、指针构造 2）；本地未审显式定义与未绑定声明各 0，正式闭包 0 类。共享证据逐键回连 F064/F046 原归属，不重计、不提升原状态。[编译绑定与布局 NE01](methods-j-p-u128x1.md#j-p-u128x1-ne01)及 [C2 NE02](methods-j-p-u128x1.md#j-p-u128x1-ne02)待证；[底层 NE03](methods-j-p-u128x1.md#j-p-u128x1-ne03)未审、未领取。Confirmed / NotImplemented 净增 0；模块完整分母仍 Unknown / MethodInventoryIncomplete；正式门不动，四格 NotRun，Stage3GlobalLocked。[唯一续接](../../reviews/m01-av/index.md#stage2-evidence-blocker)。

<a id="j-p-u16-local"></a>

## J-P_u16 现行有限账

[普通图形数值、类型接口与状态职责](methods-j-p-u16.md#j-p-u16-contract)与[F034 余项整组对账](j-p-u16-group-reconciliation.md#j-p-u16-physical)合计 **11/11**（F069 4、F034 净增 7）。F064 和 F049 只回连原证据，不重计、不提升状态；不把文本数当作有效编译分母。正式闭包 0 类。[编译归属与布局 NE01](methods-j-p-u16.md#j-p-u16-ne01)及 [C2 NE02](methods-j-p-u16.md#j-p-u16-ne02)待证，[底层 NE03](methods-j-p-u16.md#j-p-u16-ne03)未审、未领取。Confirmed / NotImplemented 净增 0；模块完整分母仍 Unknown / MethodInventoryIncomplete；正式门不动，四格 NotRun，Stage3GlobalLocked。[唯一续接](../../reviews/m01-av/index.md#stage2-evidence-blocker)。

<a id="j-p-u16x4-local"></a>

## J-P_u16x4 现行有限账

[F070 普通图形类型、声明布局及状态职责](methods-j-p-u16x4.md#j-p-u16x4-contract)一次交付：**16/16** 本地显式定义有限 Reviewed（代理运算 14、指针构造 2）；无未审本地显式定义，另有 [3 条未审、待绑定声明](methods-j-p-u16x4.md#j-p-u16x4-unreviewed)不计入定义数。共享值键、引用键和模板键保留原状态，不重计。正式闭包 0 类；[绑定与布局 NE01](methods-j-p-u16x4.md#j-p-u16x4-ne01)、[C2 NE02](methods-j-p-u16x4.md#j-p-u16x4-ne02)待证，[底层 NE03](methods-j-p-u16x4.md#j-p-u16x4-ne03)未审、未领取。Confirmed / NotImplemented 净增 0；模块完整分母仍 Unknown / MethodInventoryIncomplete，正式门不动，四格 NotRun，Stage3GlobalLocked。[唯一续接](../../reviews/m01-av/index.md#stage2-evidence-blocker)。

<a id="j-p-u16x8-local"></a>

## J-P_u16x8 现行有限账

[普通图形接口、声明布局及正常状态](methods-j-p-u16x8.md#j-p-u16x8-contract)与[F035 余项整组对账](j-p-u16x8-group-reconciliation.md#j-p-u16x8-physical)合计 **23/23**（F071 16、F035 净增 7），另有 [F071 三条未审外置声明](methods-j-p-u16x8.md#j-p-u16x8-unreviewed)不计定义。共享键保留原状态、不重计；文本数不作活动编译分母。[绑定与布局 NE01](methods-j-p-u16x8.md#j-p-u16x8-ne01)、[C2 NE02](methods-j-p-u16x8.md#j-p-u16x8-ne02)待证，[底层 NE03](methods-j-p-u16x8.md#j-p-u16x8-ne03)未审、未领取。正式闭包 0 类；Confirmed / NotImplemented 净增 0，模块完整分母仍 Unknown / MethodInventoryIncomplete。正式门不动，四格 NotRun，Stage3GlobalLocked。[唯一续接](../../reviews/m01-av/index.md#stage2-evidence-blocker)。

<a id="j-p-u32-local"></a>

## J-P_u32 现行有限账

[R_u32 普通图形接口、声明布局及正常状态](methods-j-p-u32.md#j-p-u32-contract)与 [P_u32 两条普通构造](methods-j-p-u32.md#j-p-u32-ptr-constructors)与 [F036 整组余项](j-p-u32-group-reconciliation.md#j-p-u32-physical)对账为 **31/31**（F072 21、F036 净增 10）。同签名文本按物理位置保留，不作活动编译分母；共享键不重计。正式闭包 0 类，Confirmed / NotImplemented 净增 0。[编译绑定、布局与寿命 NE01](methods-j-p-u32.md#j-p-u32-ne01)及 [C2 NE02](methods-j-p-u32.md#j-p-u32-ne02)待证，[底层 NE03](methods-j-p-u32.md#j-p-u32-ne03)未审、未领取。模块完整分母仍 Unknown / MethodInventoryIncomplete，组、子域、模块及全局正式门不动，四格 NotRun，Stage3GlobalLocked。[唯一续接](../../reviews/m01-av/index.md#stage2-evidence-blocker)。

<a id="j-p-u32x2-local"></a>

## J-P_u32x2 现行有限账

[F073 普通图形接口、声明布局及正常状态](methods-j-p-u32x2.md#j-p-u32x2-contract)一个类批次交付：**12/12** 本地显式定义有限 Reviewed（10 个代理运算、2 个指针构造），未审本地定义 0；另有 [3 条未审、待绑定声明](methods-j-p-u32x2.md#j-p-u32x2-unreviewed)，不计定义。F050/F019 与 F064 逐键回连原证据，不重计、不改变原状态。[绑定、布局及寿命 NE01](methods-j-p-u32x2.md#j-p-u32x2-ne01)和 [C2 NE02](methods-j-p-u32x2.md#j-p-u32x2-ne02)待证；[底层 NE03](methods-j-p-u32x2.md#j-p-u32x2-ne03)未审、未领取。正式闭包 0 类，Confirmed / NotImplemented 净增 0，模块完整分母仍 Unknown / MethodInventoryIncomplete。正式门不动，四格 NotRun，Stage3GlobalLocked。[唯一续接](../../reviews/m01-av/index.md#stage2-evidence-blocker)。

<a id="j-p-u32x4-local"></a>

## J-P_u32x4 现行有限账

[普通图形接口、声明布局及正常状态](methods-j-p-u32x4.md#j-p-u32x4-contract)及[F037 整组余项](j-p-u32x4-group-reconciliation.md#j-p-u32x4-physical)合计 **28/28**（F074 21、F037 净增 7）。无待配对外置声明；同签名的两处定义各保留物理键，F064、F051/F020 共享键不重计、不改变原状态。28 不作活动编译分母。[编译绑定、对齐及寿命 NE01](methods-j-p-u32x4.md#j-p-u32x4-ne01)与 [C2 映射 NE02](methods-j-p-u32x4.md#j-p-u32x4-ne02)待证，[底层 NE03](methods-j-p-u32x4.md#j-p-u32x4-ne03)未审、未领取。正式闭包 0 类，Confirmed / NotImplemented 净增 0；模块完整分母仍 Unknown / MethodInventoryIncomplete，四格 NotRun，Stage3GlobalLocked，正式门不动。[唯一续接](../../reviews/m01-av/index.md#stage2-evidence-blocker)。

<a id="j-p-u64x1-local"></a>

## J-P_u64x1 现行有限账

[F075 普通图形接口、声明布局及正常状态](methods-j-p-u64x1.md#j-p-u64x1-contract)一次交付：**12/12 本地显式定义有限 Reviewed**（代理运算 10、指针构造 2），未审本地定义 0；另有 [3 条待绑定声明](methods-j-p-u64x1.md#j-p-u64x1-unreviewed)未审、不计定义。F053/F022、F064 逐键回连原证据，不重计、不改变原状态。[绑定、布局及寿命 NE01](methods-j-p-u64x1.md#j-p-u64x1-ne01)、[C2 映射 NE02](methods-j-p-u64x1.md#j-p-u64x1-ne02)待证，[底层 NE03](methods-j-p-u64x1.md#j-p-u64x1-ne03)未审、未领取。正式闭包 0 类，Confirmed / NotImplemented 净增 0；模块完整分母仍 Unknown / MethodInventoryIncomplete。正式门不动，四格 NotRun，Stage3GlobalLocked。[唯一续接](../../reviews/m01-av/index.md#stage2-evidence-blocker)。

<a id="j-p-u64x2-local"></a>

## J-P_u64x2 现行有限账

[F076 普通图形接口、声明布局及正常状态](methods-j-p-u64x2.md#j-p-u64x2-contract)一次交付：**12/12 本地显式定义有限 Reviewed**（代理运算 10、指针构造 2），未审本地显式定义 0；另有 [3 条待绑定声明](methods-j-p-u64x2.md#j-p-u64x2-unreviewed)未审、不计定义。F054/F023 与 F064 逐键回连原证据，不重计、不改变原状态。[绑定、布局及寿命 NE01](methods-j-p-u64x2.md#j-p-u64x2-ne01)、[C2 映射 NE02](methods-j-p-u64x2.md#j-p-u64x2-ne02)待证，[底层 NE03](methods-j-p-u64x2.md#j-p-u64x2-ne03)未审、未领取。正式闭包 0 类，Confirmed / NotImplemented 净增 0；完整分母仍 Unknown / MethodInventoryIncomplete。正式门不动，四格 NotRun，Stage3GlobalLocked。[唯一续接](../../reviews/m01-av/index.md#stage2-evidence-blocker)。

<a id="j-p-u8-local"></a>

## J-P_u8 现行有限账

[F077 普通图形接口、声明布局及正常状态](methods-j-p-u8.md#j-p-u8-contract)一次交付：**4/4 本地显式定义有限 Reviewed**（代理构造和转换各一、指针构造二）；未审本地定义 0，待配对外置声明 0。F064 共享键不重计、不改原状态。[配置、绑定、布局及寿命 NE01](methods-j-p-u8.md#j-p-u8-ne01)、[C2 映射 NE02](methods-j-p-u8.md#j-p-u8-ne02)待证，[底层 NE03](methods-j-p-u8.md#j-p-u8-ne03)未审、未领取。正式闭包 0 类，Confirmed / NotImplemented 净增 0；完整分母仍 Unknown / MethodInventoryIncomplete。正式门不动，x86 Managed / x64 Managed / x86 Native / x64 Native 四格 NotRun，Stage3GlobalLocked。[唯一续接](../../reviews/m01-av/index.md#stage2-evidence-blocker)。

<a id="j-p-u8x16-local"></a>

## J-P_u8x16 现行有限账

[F078 普通图形接口、声明布局及正常状态](methods-j-p-u8x16.md#j-p-u8x16-contract)一次交付：**12/12 本地显式定义有限 Reviewed**（主类运算 10、配套构造 2），未审本地显式定义 0；另有 [3 条待绑定声明](methods-j-p-u8x16.md#j-p-u8x16-unreviewed)未审、不计定义。F055/F024、F064 共享键不重计、不改原状态。[实际配置、绑定、布局及寿命 NE01](methods-j-p-u8x16.md#j-p-u8x16-ne01)、[正常图形 C2 映射 NE02](methods-j-p-u8x16.md#j-p-u8x16-ne02)待证，[底层 NE03](methods-j-p-u8x16.md#j-p-u8x16-ne03)未审、未领取。正式闭包 0 类，Confirmed / NotImplemented 净增 0；完整分母仍 Unknown / MethodInventoryIncomplete。正式门不动，四格 NotRun，Stage3GlobalLocked。[唯一后继](../../reviews/m01-av/index.md#stage2-evidence-blocker)只登记。

<a id="j-p-u8x8-local"></a>

## J-P_u8x8 现行有限账

[F079 普通图形接口、声明布局及正常状态](methods-j-p-u8x8.md#j-p-u8x8-contract)一次交付：**12/12 本地显式定义有限 Reviewed**（主类运算 10、配套构造 2）；另 [3 条待绑定声明](methods-j-p-u8x8.md#j-p-u8x8-unreviewed)未审、不计定义。F025/F056、F064 共享键不重计。[配置、绑定、布局及寿命 NE01](methods-j-p-u8x8.md#j-p-u8x8-ne01)及 [C2 映射 NE02](methods-j-p-u8x8.md#j-p-u8x8-ne02)待证，[底层 NE03](methods-j-p-u8x8.md#j-p-u8x8-ne03)未审、未领取。正式闭包 0 类，Confirmed / NotImplemented 净增 0；完整分母仍 Unknown / MethodInventoryIncomplete，正式门未勾，四格 NotRun，Stage3GlobalLocked。[唯一后继](../../reviews/m01-av/index.md#stage2-evidence-blocker)只登记。

<a id="p-params-local"></a>

## P-params 现行有限账

[F057 正常参数合同](methods-p-params.md#p-params-contract)：**1/1 本地显式定义有限 Reviewed**，另有 3 个结构的声明布局、2 个容量宏及 1 个函数类型支持项，不计方法；跨组只回链、不重计。实际配置、布局、调用绑定与正常路径映射 [NE01/NE02](methods-p-params.md#p-params-ne) 待证，mapping=NeedsEvidence；正式闭包及 Confirmed / NotImplemented 无净增，模块完整方法分母仍 Unknown / MethodInventoryIncomplete。正式门未勾，四格 NotRun，Stage3GlobalLocked。[唯一续接](../../reviews/m01-av/index.md#stage2-evidence-blocker)仅登记。

## P-public 现行有限账

<a id="p-public-local"></a>[F063 普通图形聚合支持](checklist-003.md#p-public-contract)：1 个支持头、0 个本地显式方法、0 类；F057/F062 只核接口归属，不重计。[P-PUBLIC-NE01](checklist-003.md#p-public-ne) 保留实际选入、布局／调用绑定及 C0 映射待证；正式门未勾，四格 NotRun，Stage3GlobalLocked。

## C-build / C-pch 现行有限账

<a id="c-build-local"></a>[项目与旧入口](checklist-003.md#c-build-contract) · [PCH 包含与条件](checklist-003.md#c-pch-contract)：F093/F101 与紧邻 F108/F109 共 4 个支持文件、0 个本地方法、0 类；15 个显式编译项只记项目声明，不改变源码归属。[配置及映射待证](checklist-003.md#c-support-ne)；正式门未勾，四格 NotRun，Stage3GlobalLocked。

<a id="c-bitarray-local"></a>

## C-BitArray 现行有限账

[F089 普通集合状态／布局](methods-c-bitarray.md#c-bitarray-contract)：**11/11 本地显式定义有限 Reviewed**（9 个公开定义、2 个私有 `Data` 重载）；私有构造仅 1 条声明、未审、不计定义。1 类本地定义覆盖，正式闭包 0 类；类型、PCH 与消费者证据只回链、不重计。[有效配置与视图合同 NE01](methods-c-bitarray.md#c-bitarray-ne01)及[C4 映射 NE02](methods-c-bitarray.md#c-bitarray-ne02)待证，mapping=NeedsEvidence，Confirmed / NotImplemented 净增 0。模块分母仍 Unknown / MethodInventoryIncomplete，正式门不动，四格 NotRun，Stage3GlobalLocked；[唯一续接](../../reviews/m01-av/index.md#stage2-evidence-blocker)仅登记。

<a id="c-register-local"></a>

## C-Register 现行有限账

[F112 符号／表示／正常状态](checklist-003.md#c-register-contract)：1 类，20 个本地显式定义（17 共用、3 仅真分支）；既有 17 有限 Reviewed，[三条枚举赋值](c-register-group-review.md#c-register-group)全文回读后一次结转 +3，现 20/20，本地差集为零，正式闭包 0 类。[配置／布局、绑定与 C4 待证](checklist-003.md#c-register-ne)，mapping=NeedsEvidence；Confirmed / NotImplemented 净增 0。模块分母仍 Unknown / MethodInventoryIncomplete，正式门未勾，四格 NotRun，Stage3GlobalLocked。

<a id="c-operator-local"></a>

## C-Operator 现行有限账

[F104/F105 有限证据](checklist-003.md#c-operator-contract)：只计 `COperator` 一类，42 个本地显式定义（38 共用、4 仅宏真分支）；既有 34 键不重计；[普通访问器与相邻图记录](c-operator-record-tail.md#c-operator-record-tail)结转 +5，`COperator` 37/42；[标准分派、本地搬运表](c-operator-standard-dispatch-review.md#c-operator-standard-dispatch-review)再结转 +3，继而[特殊分派](c-operator-irregular-dispatch-review.md#c-operator-irregular-dispatch-review)结转 +1，[通用分派](c-operator-generic-dispatch-review.md#c-operator-generic-dispatch-review)全文回读后结转 +1，现 `COperator` 42/42、相邻构造 2/2、原组 44/44，本地差集为零，正式闭包 0 类；共享证据不重计。[配置、布局、绑定与 C4 待证](checklist-003.md#c-operator-ne)，mapping=NeedsEvidence；Confirmed / NotImplemented 净增 0。模块分母仍 Unknown / MethodInventoryIncomplete，正式门未勾，四格 NotRun，Stage3GlobalLocked。

<a id="c-operator-flags-local"></a>

## C-OperatorFlags 现行有限账

[F106 有限证据](checklist-003.md#c-operator-flags-contract)：1 个支持文件、1 张静态属性表、0 个本地方法定义，正式闭包 0 类；[整文件属性与支持](c-operator-flags-metadata-review.md#c-operator-flags-metadata-review)已结转并移出原组差集；共享声明和读取键不重计。[配置、绑定与 C4 待证](checklist-003.md#c-operator-flags-ne)，mapping=NeedsEvidence；Confirmed / NotImplemented 净增 0。模块分母仍 Unknown / MethodInventoryIncomplete，正式门未勾，四格 NotRun，Stage3GlobalLocked。

<a id="c-operator-opcodes-local"></a>

## C-OperatorOpcodes 现行有限账

[F107 有限静态证据](checklist-003.md#c-operator-opcodes-contract)：1 个支持文件、1 张静态操作码表，不增加已审方法数或正式闭包数；共享声明与配置证据不重计。[同序、条件及直接读取](c-operator-opcodes-table-support.md#c-operator-opcodes-table-support)已结转；[整表合同](c-operator-opcodes-contract-review.md#c-operator-opcodes-contract-review)全文回读后结转并移出原组差集，标量最小/最大映射待核；实际配置、绑定及 C4 映射仍 NeedsEvidence，Confirmed / NotImplemented 净增 0。模块分母仍 Unknown / MethodInventoryIncomplete，正式门未勾，四格 NotRun，Stage3GlobalLocked。

<a id="c-program-local"></a>

## C-Program 现行有限账

[F110/F111 有限证据](checklist-003.md#c-program-contract)：**13 个显式定义键有限 Reviewed**（`CProgram` 9、表示类型等值 3、存储模板构造 1）；另有[句柄接口](dump-handle-review.md#dump-handle-review) F111 两定义，以及[阶段诊断证据](c-program-diagnostics-review.md#c-program-diagnostics)（方法净增 0）。[普通收集与快照](c-program-collection-review.md#c-program-collection)全文回读后结转 24 个（F110 9、F111 15），累计 39；[普通状态与暂存去重](c-program-state-storage-review.md#c-program-state-storage)全文回读后结转 F111 21 个，累计 60（F110 14＋F111 46）；[化简查询与工作队列](c-program-reduction-worklist-review.md#c-program-reduction-worklist)全文回读后结转 F110 六定义，累计 66；[区间查询](c-program-interval-review.md#c-program-interval)全文回读后结转 F110 两定义，累计 68；[普通赋值化简](c-program-assignment-review.md#c-program-assignment)全文回读后结转 F110 两定义，累计 70；[单字载入记录折叠](c-program-load-fold-review.md#c-program-load-fold)全文回读后结转 F110 一定义，累计 71；[普通常量暂存归并](c-program-constant-pool-review.md#c-program-constant-pool)全文回读后结转 F110 一定义，累计 72；[按位中间记录化简](c-program-andnot-review.md#c-program-andnot)全文回读后结转 F110 一定义，累计 73；[阶段调度与状态传播](c-program-stage-review.md#c-program-stage)全文回读后结转 F110 一定义，累计 74；[地址表达式中间记录](c-program-address-ir-review.md#c-program-address-ir)全文回读后结转 F110 三定义，现累计 77（F110 31＋F111 46）；[输出边界对账](c-program-output-boundary.md#c-program-output-boundary)为旧定位记录；[暂存输出记录](c-program-output-record-review.md#c-program-output-record-review)结转 +3，达到 80/81；[后端编排与发布](c-program-assemble-contract-review.md#c-program-assemble-contract-review)全文回读后结转 +1，现 81/81 个已知定义（F110 32、F111 49），本地差集清零。共用定义内的条件语句不重复计，正式闭包 0 类；模块分母仍 Unknown / MethodInventoryIncomplete，正式门未勾，四格 NotRun，Stage3GlobalLocked。Confirmed / NotImplemented 净增 0。

- [ ] **C-PROGRAM-NE01（M06 / C-Program）**：仅有 F110/F111 与 F093/F109 的源码配置、字段和本地生命周期证据；实际宏、ABI 布局、普通分配器所有权及失败绑定未证。后续只在另行授权的普通静态范围对照配置来源、类型及所有权定义；不以源码声明代替实际适用性。
- [ ] **C-PROGRAM-NE02（M06 / C-Program）**：mapping=NeedsEvidence；已有 J-public 上下文数据／状态接口边和本组局部合同，不构成 C4 候选等价证据。后续只做普通静态合同与候选入口的有界定位，不进入机器码、执行或消费者链。

<a id="c-dependency-graph-local"></a>

## C-DependencyGraph 现行有限账

[F094 静态表示](checklist-003.md#c-dependency-graph-contract)：2 个本地类型的声明表示（其中 1 个仅核公开继承）、2 个本地字段，[链接记录](c-dependency-graph-link-review.md#c-dependency-graph-link)全文回读后一次结转 +6，[集合记录](c-dependency-graph-worklists-review.md#c-dependency-graph-worklists)全文回读后一次结转 +6，加既有四个互斥诊断，[距离记录](c-dependency-graph-distance-review.md#c-dependency-graph-distance)全文回读后一次结转 +1，[指令节点与连接](c-dependency-graph-instruction-records-review.md#c-dependency-graph-instruction-records)全文回读后一次结转 +7，[span 分区与依赖入口](c-dependency-graph-span-entry-review.md#c-dependency-graph-span-entry)全文回读后一次结转 +2，[提供者与变量流](c-dependency-graph-variable-flow-review.md#c-dependency-graph-variable-flow)全文回读后一次结转 +6，[记录重接／移除及组对账](c-dependency-graph-group-reconciliation.md#c-dependency-graph-group)全文回读后一次结转 +4，累计 36/36 物理定义，显式定义及直接支持差集为零；0 个正式类型闭包。F111、项目及 PCH 只回链；实际纳入、ABI 布局、所有权与 C4 映射待证，mapping=NeedsEvidence。Confirmed / NotImplemented 净增 0；模块分母仍 Unknown / MethodInventoryIncomplete，正式门未勾，四格 NotRun，Stage3GlobalLocked。

<a id="c-bubbler-local"></a>

## C-Bubbler 现行有限账

[F090/F091 有限证据](checklist-003.md#c-bubbler-contract)：1 个本地类型声明、3 个私有状态字段、1 个构造定义键有限 Reviewed（仅取值与绑定），0 个正式类型闭包；PCH 和 F111 的访问器不重计。[整组证据](c-bubbler-group-review.md#c-bubbler-group)原批 16 个已有审查框，复用两个互斥诊断体；[方法键对账](module-method-key-reconciliation.md#m06-method-key-reconciliation)校正漏计，累计 19/19 物理正文、18 个签名键，不新增审查，本地定义和直接支持差集为零。实际纳入、宏选支、ABI 布局、指针所有权／有效期仍待证；本批未定位候选，C4 mapping=NeedsEvidence，不据此判缺实现。后续仅可另行授权对照配置及普通对象合同。Confirmed / NotImplemented 净增 0；模块分母仍 Unknown / MethodInventoryIncomplete，正式门未勾，四格 NotRun，Stage3GlobalLocked。

<a id="c-flow-control-local"></a>
## C-FlowControl 现行有限账

[F096 静态合同](checklist-003.md#c-flow-control-contract)：回链 F111 的 1 个嵌套类型、4 个记录字段及 2 个容器字段；均为共享声明，不计作 F096 本地定义。项目与 PCH 证据只回链，不重计。[状态整责](c-flow-control-state-review.md#c-flow-control-state)全文回读后结转 F096:M001、M004，[暂存整责](c-flow-control-staging-review.md#c-flow-control-staging)全文回读后结转 M002、M003、M006，[合并及组对账](c-flow-control-merge-review.md#c-flow-control-merge)全文回读后结转 M005、M007，累计 7/7 本地 Reviewed、0 个正式类型闭包；本地差集为零。实际配置、ABI 布局、指针所有权及有效期未证，C4 mapping=NeedsEvidence。Confirmed / NotImplemented 净增 0；模块分母仍 Unknown / MethodInventoryIncomplete，正式门未勾，四格 NotRun，Stage3GlobalLocked。

<a id="c-locator-local"></a>
## C-Locator 现行有限账

[F099/F100 有限证据](checklist-003.md#c-locator-contract)：既有 7 个定义不重计；[位置记录与初始化](c-locator-record-review.md#c-locator-record)全文回读后结转 +12，[元数据转换](c-locator-transition-review.md#c-locator-transition)全文回读后结转 +6，[作用域与组对账](c-locator-scope-review.md#c-locator-scope)全文回读后结转 +3，累计 28/28，本地定义与直接支持差集为零。实际配置、ABI、生命周期、消费者及 C4 映射待证。

<a id="c-mapper-local"></a>
## C-Mapper 现行有限账

[F102/F103 有限证据](checklist-003.md#c-mapper-contract)：[基础记录与访问](c-mapper-state-review.md#c-mapper-state)全文回读后结转 +5，[上下文历史记录](c-mapper-history-review.md#c-mapper-history)全文回读后结转 +7，[上下文末项](c-mapper-context-location-review.md#c-mapper-context-location)全文回读后结转 +1，`CMapContext` 8/8，[阶段入口](c-mapper-entry-review.md#c-mapper-entry)全文回读后结转 +1，[循环记录](c-mapper-loop-review.md#c-mapper-loop)全文回读后结转 +1，[分支记录](c-mapper-branch-review.md#c-mapper-branch)全文回读后结转 +1，[子例程三入口](c-mapper-subroutine-review.md#c-mapper-subroutine)全文回读后结转 +3，[剩余职责与整组对账](c-mapper-group-reconciliation.md#c-mapper-reconciliation)全文回读后一次结转 +15，累计 39/39（F102 33/33、F103 6/6）；本地定义及直接支持差集为零。实际配置、ABI、消费者及 C4 映射待证。

<a id="c-flush-memory-local"></a>
## C-FlushMemory 现行有限账

[F097/F098 有限证据及未审账](checklist-004.md#c-flush-memory-task)：既有四键不重计，[整组证据](c-flush-memory-group-review.md#c-flush-memory-reconciliation)全文回读后一次结转 +9，累计 13/13（F097 2/2、F098 11/11），本地定义及直接支持差集为零。实际配置、布局、生命周期、消费者及 C4 映射待证。

以上三组按各自有限证据结转，未重复计数；正式类型闭包均为 0，组门未勾，未审范围以各原组为准。模块分母仍 Unknown / MethodInventoryIncomplete，mapping=NeedsEvidence；Confirmed / NotImplemented 无新增，四格 NotRun，Stage3GlobalLocked。

## C-Shuffle / C-ShuffleRegs 有界支持账

[F113/F114/F115 证据及未审账](checklist-004.md#c-shuffle-support)：复用既有支持账。[F113 `CHookList`](c-shuffle-hook-list-review.md#c-shuffle-hook-list)全文回读后一次结转 +7，类内 7/7；[挂钩生命周期](c-shuffle-hook-lifecycle-review.md#c-shuffle-hook-lifecycle)全文回读后一次结转 +4，[依赖记录](c-shuffle-dependencies-review.md#c-shuffle-dependencies)全文回读后一次结转 +2，[末两定义及组对账](c-shuffle-group-review.md#c-shuffle-group)全文回读后一次结转 +2，F113 15/15，本地定义及直接支持差集为零；[C-ShuffleRegs 普通记录](c-shuffle-regs-record-review.md#c-shuffle-regs-record)全文回读后一次结转 +6，F115 6/6；[链交接和直接支持](c-shuffle-regs-support-tail.md#c-shuffle-regs-support-tail)已结转，净增 0；[F114 消费](c-shuffle-regs-consumer-review.md#c-shuffle-regs-consumer-review)全文回读后结转 +1，本地 7/7，原组移出差集。不改两组正式门与模块分母。

## C-Coder86 / C-Assemble 文档边界

[F092 与 F087/F088 文档账](checklist-004.md#c-coder86-build-boundary)：既有归属和项目支持回链。[F092 操作数记录与计数](c-coder86-record-review.md#c-coder86-record-review)结转 27 个定义；[F087/F088 上下文与查询](c-assemble-record-review.md#c-assemble-record-review)结转 7 个定义。[F092 支持及后端正文](c-coder86-backend-contract-review.md#c-coder86-backend-contract-review)再结转 +106 签名键（114 个物理正文），F092 133/133、141 个物理正文，移出原组差集；[F087/F088 两趟、帧与输出](c-assemble-backend-contract-review.md#c-assemble-backend-contract-review)再结转 +13，整组 20/20 签名键及 20 个物理正文，移出原组差集。正式门与模块方法分母不变。

## C-Dump 归属／配置文档账

[F095 有限证据](checklist-004.md#c-dump-next)：保留 M06/C-Dump、NE；项目文本声明 `ClCompile`，不等于实际纳入或 `DBG_DUMP` 选支。[本地诊断整组](c-dump-review.md#c-dump-review)全文回读后结转 5/5（已知 +5，Reviewed +5），本地差集为零；模块分母与正式门不动。P-build／P-pch 不属于 C-Dump 批。

<a id="p-build-local"></a>

## P-build / P-pch 配置文本账

[P-build（F120/F121，B）](checklist-004.md#p-build-task)只确认传统入口、项目声明和显式源码项归属；[P-pch（F122/F123，NE）](checklist-004.md#p-pch-task)只确认本地 PCH 声明与直接包含文本。合记一批共 4 个支持文件，原组及文件键不合并；0 个本地方法定义获审，不重计共享项目项或包含者。实际导入、纳入、PCH 生效与 C0 映射仍待证，不推实际产物。[原件及直接边对账](p-build-pch-physical-review.md#p-build-pch-physical)全文回读后一次结转，四原件本地支持差集为零；mapping=NeedsEvidence。模块方法分母仍 Unknown / MethodInventoryIncomplete，Reviewed、Confirmed / NotImplemented 净增 0，正式门未勾，四格 NotRun，Stage3GlobalLocked。

<a id="p-caps-local"></a>

## P-caps 能力声明／配置支持账

[P-caps（F116，NE）](checklist-004.md#p-caps-task)独立有限交付 1 个支持头：仅能力声明、数据模型与配置文本；共享项目、PCH 及 F117 类型依赖仅回链。F116 本地方法体与函数式宏为零，不改变模块方法分母 Unknown / MethodInventoryIncomplete；Reviewed、正式类型闭包、Confirmed / NotImplemented 净增 0。[能力声明整组对账](p-caps-group-reconciliation.md#p-caps-reconciliation)全文回读后一次结转，1/1，本地直接支持差集为零。来源、实际配置、布局、消费及 C0 映射待证，mapping=NeedsEvidence，正式门未勾，四格 NotRun，Stage3GlobalLocked。

<a id="p-d3dtypes-local"></a>

## P-d3dtypes 图形数据声明／项目边界账

[P-d3dtypes（F117，NE）](checklist-004.md#p-d3dtypes-task)独立有限交付 1 个支持头；[未审及待证](checklist-004.md#p-d3dtypes-unreviewed)留原组，项目／PCH／类型依赖不重计。[函数式宏及着色器字段](p-d3dtypes-macro-review.md#p-d3dtypes-macros)全文回读后结转 20/20 个宏；[渲染状态、顶点和操作码声明](p-d3dtypes-pipeline-review.md#p-d3dtypes-pipeline)全文回读后结转，[资源、查询与整组对账](p-d3dtypes-group-reconciliation.md#p-d3dtypes-reconciliation)全文回读后结转，F117 全头本地定义、声明及支持未展开差集为 0；已知、Reviewed、正式类型闭包、Confirmed / NotImplemented 净增 0。模块方法分母仍 Unknown / MethodInventoryIncomplete；组仍 PendingExpansion / NotReviewed，mapping=NeedsEvidence，正式门未勾，四格 NotRun，Stage3GlobalLocked。

<a id="p-d3dhal-local"></a>
<a id="p-shim-local"></a>

## P-d3dhal / P-shim 声明与配置支持账

[P-d3dhal（F118，NE）](checklist-004.md#p-d3dhal-task)仅核 13 个宏接口、2 个内联签名及图形类型／包含边界，[宏体和内联体后续结转](checklist-004.md#p-d3dhal-unreviewed)。[P-shim（F131，NE）](checklist-004.md#p-shim-task)仅核 2 个外部声明及适配条件，[实际头解析、平台／运行库绑定等仍待证](checklist-004.md#p-shim-unreviewed)。原声明批合记 2 个支持头，各保留原组及键，共享证据不重计。随后 [F131 整组](p-shim-group-review.md#p-shim-group)先全文回读再结转：3 个对象式宏、2 个外部声明及诊断/包含支持已核，本地差集为零。[F118 整组](p-d3dhal-group-review.md#p-d3dhal-group)随后全文回读再结转 2/2 定义（已知 +2、Reviewed +2）、13/13 宏。两组本地未展开差集均为零，正式类型闭包与 Confirmed / NotImplemented 净增 0。模块方法分母仍 Unknown / MethodInventoryIncomplete；两组仍 PendingExpansion / NotReviewed，C0 未闭合，mapping=NeedsEvidence，正式门未勾，四格 NotRun，Stage3GlobalLocked。

<a id="p-macros-local"></a>

## P-macros 普通数据／声明性合同账

[P-macros（F119，NE）](checklist-004.md#p-macros-task)独立有限交付 1 个支持头，仅普通数据、预处理条件与声明性合同；项目、PCH 与相邻声明仅回链，不重计。上述为原批回链；[F119 整组整责](p-macros-group-review.md#p-macros-group)全文回读后结转 19/19 宏，支持差集为零；方法已知、Reviewed、正式类型闭包、Confirmed / NotImplemented 净增 0；模块方法分母仍 Unknown / MethodInventoryIncomplete，组仍 PendingExpansion / NotReviewed，C3 mapping=NeedsEvidence，正式门未勾，四格 NotRun，Stage3GlobalLocked。

<a id="p-reg-local"></a>

## P-reg 普通数据／声明与所有权合同账

[P-reg（F129/F130，NE）](checklist-004.md#p-reg-task)有限交付 1 组／2 文件：4 个头内定义仅核普通状态／数据合同，2 对声明／定义仅核局部接口与所有权；项目和 PCH 仅回链。以上为既有证据回链。[P-reg 整组证据](p-reg-group-review.md#p-reg-group)全文回读后结转已知 +6／本地 Reviewed +6，6/6，定义及本地支持未展开差集为零；正式类型闭包和 Confirmed / NotImplemented 净增 0。方法分母仍 Unknown / MethodInventoryIncomplete，组仍 PendingExpansion / NotReviewed，C3 mapping=NeedsEvidence，正式门未勾，四格 NotRun，Stage3GlobalLocked。

<a id="p-rdtrans-local"></a>

## P-rdtrans 声明、图形元数据与项目归属账

[P-rdtrans（F127/F128，NE）](checklist-004.md#p-rdtrans-task)有限交付 1 组／2 文件，仅核声明、普通图形元数据和静态项目归属。共享项目／PCH 证据不重计；[未审与待证](checklist-004.md#p-rdtrans-unreviewed)留原组。上述是声明批的回链；[派生输出缓冲整责](p-rdtrans-buffer-review.md#p-rdtrans-buffer)全文回读后结转已知 +5、Reviewed +5；本地为 5/5，正式类型闭包及 Confirmed / NotImplemented 净增 0。模块分母仍 Unknown / MethodInventoryIncomplete，组正式门仍 PendingExpansion / NotReviewed，C3 mapping=NeedsEvidence，四格 NotRun，Stage3GlobalLocked。

<a id="p-trans-local"></a>

## P-trans 本地静态交付及总差集

[F125/F126 证据](p-trans-review.md#p-trans-review)全文回读后结转：已知显式定义 +72（34＋38），首批本地 Reviewed +71（33＋38）；当时仅 F125:M014 `Initialize` 尚未逐分支闭合；[第二遍解析记录](p-trans-initialize-pass2.md#initialize-pass2)已全文回读并独立结转，再结转全文回读的[第三遍插值和操作数准备](p-trans-initialize-operands.md#initialize-operands)，两段均不增定义或 Reviewed；[第三遍主分派](p-trans-initialize-dispatch.md#initialize-dispatch)全文回读后结转原 F125:M014（已知 +0、Reviewed +1）；现为 72/72（F125 34＋F126 38），本地定义未展开差集为零。三个派生虚接口只回链，组内仅声明的 `GetOppositeComparison` 不入定义分母。Confirmed / NotImplemented 净增 0；C3=NeedsEvidence，原组 PendingExpansion / NotReviewed，模块分母 Unknown / MethodInventoryIncomplete，正式门未勾，四格 NotRun，Stage3GlobalLocked。

<a id="p-shader-local"></a>

## P-shader 本地职责与整组支持账

[创建、发布、引用与释放](p-shader-lifetime-review.md#p-shader-lifetime)全文回读后结转：已知并本地 Reviewed +7（F062:M001、F124:M002–M007）；随后[纹理变量、坐标求值与常量装载](p-shader-data-review.md#p-shader-data)全文回读，独立结转 F124:M008–M010（+3）；[DBG 诊断](p-shader-dbg-review.md#p-shader-dbg)全文回读后结转 F124:M001（+1）。[采样与条件乘法](p-shader-helpers-review.md#p-shader-helpers)全文回读后结转 F124:M011–M012（+2）。[记录预取与会话](p-shader-orchestration-review.md#p-shader-orchestration)全文回读后结转 F124:M014、M016（Reviewed +2），另登记 M013、M015 两个签名。[两个记录消费者](p-shader-dispatch-review.md#p-shader-dispatch)全文回读后结转 F124:M013、M015（Reviewed +2，已知 +0），累计 17/17 本地 Reviewed。[全组支持与对账](p-shader-group-reconciliation.md#p-shader-reconciliation)全文回读后单独结转，本地定义与支持差集为零，不增加任何定义键。候选直接映射及执行/跨调用寿命仍待证，C3=NeedsEvidence；原组 PendingExpansion / NotReviewed，四格 NotRun，Stage3GlobalLocked。

<a id="l-build-local"></a>

## L-build／L-pch 配置与聚合文本账

[L-build（F132/F134，B）](checklist-004.md#l-build-task)与紧邻 [L-pch（F135/F136，NE）](checklist-004.md#l-pch-task)合记 1 个有限文本批，2 原组／4 个物理文件。仅核项目、传统入口、PCH 与本地包含；F133 仅凭项目项回链，不算第 5 个文件。0 个方法体获审，known／Reviewed、正式类型闭包、Confirmed / NotImplemented 净增 0；方法分母仍 Unknown / MethodInventoryIncomplete，C0 mapping=NeedsEvidence，两组仍 PendingExpansion / NotReviewed，正式门未勾，四格 NotRun，Stage3GlobalLocked。

[P-trans／P-shader](../../plans/m06-effects/queue-002.md#serial-l-build-disposition)在该批跳过，原队列记录保留未审；L-platform 不计入该配置／聚合批，单列下方文档对账。

<a id="l-platform-local"></a>

## L-platform：F133 有限静态对账

现行：[F133 平台适配整责](l-platform-review.md#l-platform-review)已交付，**16 / 16 本地定义静态 Reviewed**（登记及 Reviewed 各净增 16），本地未展开定义为零；NE01/02、C5 映射、有效配置和平台产物仍待证，不勾正式门。模块分母仍 Unknown / MethodInventoryIncomplete，四格 NotRun，Stage3GlobalLocked。下列仅是本次实读前的归属快照。

本次唯一处理 [L-platform（F133）](checklist-004.md#l-platform-task) 的归属与回链。[原队列末行](../../plans/m06-effects/queue-002.md#L42)与[原清单](../../inventory/m06-effects/files-003.md#L56)一致：F133 = `core/fxjit/Platform/Platform.cpp`，归 M06／L-platform，分类 NE、候选键 C5 不变。[L-build 既有 F134 项目声明记录](checklist-004.md#l-build-task)记载 `Platform.cpp` 是 `FXJITPlatform` 项目的 `ClCompile` 项，本地项无 `Condition` 或 `ExcludedFromBuild`。本次只回链，不重新读取项目文件或求值导入，不证明实际编译或链接。

原串行位置到尾，无 M06 队内后继；这不是 86 组／136 文件全面审查。P-trans（F125/F126）、P-shader（F062/F124）及 [E-build／E-pch](#e-build-pch-local) 等原未审项留原位置、原归属及未审状态，不补实现审查、不勾选。F133 未打开，接口、实现与漏洞均未审；新增核读源码／项目文件、方法 Reviewed、正式类型闭包、Confirmed / NotImplemented 均为 0。L-platform 仍为 PendingExpansion / NotReviewed，C5 mapping=NeedsEvidence，方法分母仍 Unknown / MethodInventoryIncomplete，正式门未勾，四格 NotRun，Stage3GlobalLocked。

<a id="e-build-pch-local"></a>

## E-build／E-pch 队尾有界文档对账

[E-build（F003，B）](checklist-001.md#e-build-task)与 [E-pch（F004/F005，NE）](checklist-001.md#e-pch-task)合记一个既有项目／PCH 支持文本批（2 原组／3 文件），不合并组或迁移 owner。仅以原清册、原队列与 [E-list 既有依赖截面](methods-e-list.md#L17)核声明和支持链；无新增物理文件核读、方法 Reviewed、正式类型闭包或 Confirmed / NotImplemented。上述是早期截面记录。[原件对账](e-build-pch-physical-review.md#e-build-pch-physical)全文回读后结转：3/3，本地支持差集为零、0 个本地定义；两组正式门仍 PendingExpansion / NotReviewed，模块方法分母仍 Unknown / MethodInventoryIncomplete。

**正式验收待证（M06，C0）。** [既有候选定位](../../plans/m06-effects/mapping.md#L10)没有建立原生构建／PCH 对等入口。项目导入求值、最终编译项与每配置 PCH 绑定、聚合分支及实际编译／链接结果均未证，不能据此确认 ABI 或产物归属。未来另派时先逐项核实际配置与导入、PCH 本地执行定义及条件，再对照同配置的生成证据和候选支持合同；本轮不执行。正式门未勾，四格 NotRun，Stage3GlobalLocked。

## 原组静态覆盖差集

[86 组静态差集对账](module-static-group-difference.md#m06-static-group-difference)已全文回读后一次结转：65 组有本地覆盖证据，21 组尚有本地未审或未证齐（J 13、C 8）。原对账后 F094 与 J-C_s32x4 移出差集，F082 整头对账再移出 J-typedefs，随后 J-access、J-Branch、J-MmValue、J-XmmValue、J-P_f32x4 整责对账移出差集，J-P_u16、J-P_u16x8、J-P_u32x4、J-P_u32、J-P_f32x1、J-PVOID 随后移出，随后 C-OperatorFlags、C-Operator、C-OperatorOpcodes、C-Program、C-ShuffleRegs、C-Coder86、C-Assemble 移出，[模块仓内组级对账](module-static-closure-review.md#m06-static-closure-review)全文回读并结转，现 86/86、组级差集 0；正式门、模块方法分母不变。调度仅见[唯一动态索引](../../reviews/m01-av/index.md#stage2-evidence-blocker)。

<a id="m06-method-key-local"></a>

## 仓内方法键对账现行账

[F020 五签名及子门原件](module-static-signature-review.md#f020-value-records)已全文回读并结转：本批 +5 Reviewed，F020/F051 组内 76 个物理正文；模块仓内 **1750 个物理正文／1738 个物理限定签名键**，86/86 组的已枚举原定义双向差集均空。条件例外及计数口径见[分母原件](module-static-signature-review.md#m06-static-denominator)。[三个有限静态子项](module-static-signature-review.md#m06-static-subgates)已闭；正式展开、逐独立签名框、支持/映射、待证与全链反查父条件均未勾。[待取得验收资料](module-static-signature-review.md#m06-acceptance-artifacts)留原 owner，不阻塞独立模块静态工作。四格 NotRun，Stage3GlobalLocked；以下为历史快照。

[第三批原件](module-method-key-reconciliation-003.md#m06-method-keys-003)全文回读结转后，**86/86 原组已对账，85/86 双向零差集**。仓内物理定义投影正向余 [F020 五条旁系定义](module-method-key-reconciliation-003.md#m06-u32x4-key-delta)，反向为空；`AssertSSE41` 两条件正文在原物理组保留，共一签名。无新增 Reviewed，规范签名分母仍 `Unknown / MethodInventoryIncomplete`。组级覆盖差集与正式门不变。以下为第一、二批截止快照。

[第一批](module-method-key-reconciliation.md#m06-method-key-reconciliation)及[第二批](module-method-key-reconciliation-002.md#m06-method-keys-002)均全文回读后结转：62/86 原组（E 3、J 24、C 19、P 13、L 3）在表列范围内两方向差集均空，**余 J 域 24 组未结转**；全模块签名分母及键差集仍 Unknown / MethodInventoryIncomplete。C-Bubbler 原账漏计一条已有签名，校正为 19 正文／18 键，非新增 Reviewed。组级仍 86/86、差集 0。配置、ABI、候选映射/跨组绑定及正式验收待证；正式父门未勾，四格 NotRun，Stage3GlobalLocked。下一项只见[唯一动态](../../reviews/m01-av/index.md#stage2-evidence-blocker)。

## 五个互斥子域

- [ ] E 效果列表及本地支持：E-build/E-pch/E-list，3组/5文件，见[001](checklist-001.md)。
- [ ] J 收集器/值/指针与JIT公共支持：48组/78文件，见[001](checklist-001.md)19组29文件、[002](checklist-002.md)22组41文件、[003](checklist-003.md)7组8文件。
- [ ] C IR/编译/调度/编码：19组/29文件，见[003](checklist-003.md)13组20文件、[004](checklist-004.md)6组9文件。
- [ ] P 参数/像素程序与翻译支持：13组/19文件，见[003](checklist-003.md)P-params/P-public共2组2文件、[004](checklist-004.md)11组17文件。
- [ ] L 平台支持：L-build/L-pch/L-platform，3组/5文件，见[004](checklist-004.md)。

## 分页与真实queue/inventory对账

- [checklist-001](checklist-001.md)：E-build至J-C_f32x4，22组/34文件，12对+10单；原queue-001前22组。
- [checklist-002](checklist-002.md)：J-C_s16x8至J-P_u32，22组/41文件，19对+3单；原queue-001随后22组。
- [checklist-003](checklist-003.md)：J-P_u32x2至C-Mapper，22组/30文件，8对+14单；原queue-001末9组10文件与queue-002前13组20文件。
- [checklist-004](checklist-004.md)：C-FlushMemory至L-platform，20组/31文件，11对+9单；原queue-002末20组。

[queue-001](../../plans/m06-effects/queue-001.md)53组85文件（F001–F086除F062）；[queue-002](../../plans/m06-effects/queue-002.md)33组51文件（F062及F087–F136）。物理路径回连[files-001](../../inventory/m06-effects/files-001.md)38文件、[files-002](../../inventory/m06-effects/files-002.md)48文件、[files-003](../../inventory/m06-effects/files-003.md)50文件。
逐行转录真实86组及确切fileId集合，F001–F136各一次，50对+36单=136文件；22+22+22+20=86组，34+41+30+31=136文件。五域3+48+19+13+3=86组，5+78+29+19+5=136文件，无遗漏/重复/孤立文件。
P-shader独占F062/F124；跨Collector/Public配对不合并物理文件，不重计方法。PVOID物理大小写沿inventory；PCH、构建、SDK样式头、宏、内联和Dump诊断不默认零方法或排除。来源分类NE125/B11保留待证，不凭文件名作来源或行为判断。
原queue候选、风险、前置及拆分方向保留为线索，不是当前调度或已证调用边；历史GateClosed/阶段一后继不覆盖当前总入口。四个清单分页均在约150行内。C14全局双向核对仍未执行。

## 执行约束与模块验收门

每组先完整方法展开，保留原methodId、完整签名、定义行、条件分支；纳入自由函数、构析、运算符、模板、宏、可执行内联、嵌套/匿名体，声明/定义/包含者及CandidateOnly去重。按现行规则普通同形类优先整类一次交付，复杂类按职责分片；独立签名框不得由整类/整文件总勾替代。审查覆盖正常/边界/失败、错误/ABI、布局/位宽、所有权、锁/回调/设备寿命与候选调用链；不因清单创建升级Reviewed。

- [ ] 全部86组完整展开，每文件有方法或支持处置路径，方法分母核实，PendingExpansion为零。
- [ ] 全部纳入原方法独立签名框静态Reviewed；条件分支、共享定义与CandidateOnly去重完整。
- [ ] 所有非方法/生成/配置/数据/调试/包含支持逐项核实可执行内容；记录读取位置/来源、零方法证据（若适用）、合同、producer/consumer、适用分支及处置；二进制或不可解析内容保持NeedsEvidence，不机械填零。
- [ ] Unmapped/疑似缺实现逐项记录实际搜索范围、原/候选调用边、反证边界及下一取证动作；问题/待证唯一owner、影响与证据完整，无同名命中不等于缺实现。
- [ ] NeedsEvidence逐项补证或按rules明确阶段二静态交付处置；未闭环且无明确决定继续验收待证，不冒充Equivalent/Passed或运行通过。
- [ ] inventory ↔ queue ↔ 86任务 ↔ 方法/支持 ↔ review/issues双向对账，无遗漏/重复/未分派审查路径；父状态依子项重算并实际回读。

全部子域及验收门达成才可勾M06模块父；C06仅为清单创建交付。唯一清单后继C07（M07），本轮不启动；M01-B004仍待串行另派，本轮不执行。未子委派、终端、脚本、运行、构建、测试、源码审查/修改、发布或artifacts整理；第三阶段始终GlobalLocked。
