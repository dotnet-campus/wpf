# M06 组任务002：J-C_s16x8–J-P_u32

[模块](index.md) · [规则](../rules.md) · [上一页](checklist-001.md) · [下一页](checklist-003.md)
22组/41文件；fileId为M06原键，路径见[files-001](../../inventory/m06-effects/files-001.md)、[files-002](../../inventory/m06-effects/files-002.md)。创建快照为 PendingExpansion / NotReviewed，现行有限进度见各组和模块账；mapping=NeedsEvidence，模块分母 Unknown / MethodInventoryIncomplete，四格 NotRun，Stage3=GlobalLocked。
值/指针组默认展开顺序：声明/布局及内联→构析/转换→运算/访存→失败/消费者。保留原methodId、完整签名、定义行和条件分支；纳入自由函数、构析、运算符、模板、宏、内联、嵌套/匿名体，声明/定义/包含者及CandidateOnly去重。按现行规则，普通同形类优先一次交付，复杂类按职责分片；逐签名勾选，不以类勾代替。原queue候选/风险/前置仅为线索。

<a id="j-s16x8-task"></a>

- [ ] M06-S2-J-C_s16x8 · F013/F043 · [原J-C_s16x8](../../plans/m06-effects/queue-001.md#L34) · [本地显式本体静态交付，验收待证](methods-j-s16x8.md#j-s16x8-closeout)
  - [ ] 本组物理文件的签名、分支、有限片和配对声明已按本地定义对账。
  - [ ] 独立签名证据及布局支持已登记；[J-S16X8-NE01](methods-j-s16x8.md#j-s16x8-ne01)与 C2 映射仍待验收。
  - [ ] 有限交付已同步[模块现行账](index.md#j-s16x8-local)与[唯一续接](../../reviews/m01-av/index.md#stage2-evidence-blocker)；正式组门与子门不动。

<a id="j-s32x4-task"></a>

- [ ] M06-S2-J-C_s32x4 · F014/F045 · [原J-C_s32x4](../../plans/m06-effects/queue-001.md#L35) · [同组本地有限对账](methods-j-s32x4.md#j-s32x4-next)；[`BinaryReference` 定义绑定及比较验收待证](methods-j-s32x4.md#j-s32x4-ne03)
  - [ ] 建完整方法签名/条件去重清单并拆有限批：按值组默认顺序，核有符号lane运算。
  - [ ] 先展开独立签名框再逐方法有限只读审查；支持项证据/处置、映射缺口取证按规则。
  - [ ] 同步文档证据、问题/待证、方法与父状态，实际回读。
<a id="j-u128x1-task"></a>

- [ ] M06-S2-J-C_u128x1 · F015/F046 · [原J-C_u128x1](../../plans/m06-effects/queue-001.md#L36) · [本地显式本体静态交付，验收待证](methods-j-u128x1.md#j-u128x1-closeout)
  - [ ] 本组物理文件的签名、分支与配对声明已按本地定义对账。
  - [ ] 位值、布局与返回合同已登记；[J-U128X1-NE01](methods-j-u128x1.md#j-u128x1-ne01)及 C2 映射仍待验收。
  - [ ] 有限交付同步[模块现行账](index.md#j-u128x1-local)与[唯一续接](../../reviews/m01-av/index.md#stage2-evidence-blocker)，正式组门与子门不动。

<a id="j-u16x4-task"></a>

- [ ] M06-S2-J-C_u16x4 · F016/F047 · [原J-C_u16x4](../../plans/m06-effects/queue-001.md#L37) · [引用右项及局部对账](methods-j-u16x4.md#j-u16x4-closeout)已有限静态交付，正式组未完
  - [ ] 本类本地定义已审齐；外置声明仅回连，`operator<<=` 定义绑定仍待证。
  - [ ] 另一限定类型的 2 条定义已由 [`C_u32x2` 类批](methods-j-u32x2.md#j-u32x2-pack)有限审查，留 F047；[NE01](methods-j-u16x4.md#j-u16x4-ne01)、[NE02](methods-j-u16x4.md#j-u16x4-ne02)、[NE03](methods-j-u16x4.md#j-u16x4-ne03)及 C2 映射待验收。
  - [ ] 有限交付同步[模块现行账](index.md#j-u16x4-local)与[唯一续接](../../reviews/m01-av/index.md#stage2-evidence-blocker)，正式组门与子门不动。
<a id="j-u16x8-task"></a>

- [ ] M06-S2-J-C_u16x8 · F017/F048 · [原J-C_u16x8](../../plans/m06-effects/queue-001.md#L38) · [首片](methods-j-u16x8.md#j-u16x8-first)、[同型值右项按位片](methods-j-u16x8.md#j-u16x8-bitwise)、[饱和与普通逐分量片](methods-j-u16x8.md#j-u16x8-saturating)、[双输入加宽结果片](methods-j-u16x8.md#j-u16x8-widening)、[引用右项内联](methods-j-u16x8.md#j-u16x8-reference)及[分量复制与 F017 直接边](methods-j-u16x8.md#j-u16x8-replicate)、[通用分量重排](methods-j-u16x8.md#j-u16x8-shuffle)已有限静态交付；[本类型本地本体收尾](methods-j-u16x8.md#j-u16x8-closeout)，正式组未完
  - [ ] 本地签名及跨头归属已登记；左移复合赋值定义绑定待证，声明不重计。
  - [ ] 组内物理定义 60/60 已有限 Reviewed，`C_u16x8` 本地仍为 58/58；F048 两条 `C_u32x4` 打包由 [B05](methods-j-u32x4.md#j-u32x4-pack) 审查，留原类型及物理归属；[NE01](methods-j-u16x8.md#j-u16x8-ne01) 与 C2 映射待验收。
  - [ ] 有限交付同步[模块现行账](index.md#j-u16x8-local)及[唯一续接](../../reviews/m01-av/index.md#stage2-evidence-blocker)，正式组门与子门不动。

<a id="j-u32-task"></a>

- [ ] M06-S2-J-C_u32 · F018/F049 · [原J-C_u32](../../plans/m06-effects/queue-001.md#L39) · [常量移位](methods-j-u32.md#j-u32-immediate-shift)、[值对象计数移位](methods-j-u32.md#j-u32-object-shift)、[构造和初始化](methods-j-u32.md#j-u32-init)、[值赋值与前置增减](methods-j-u32.md#j-u32-write-step)、[普通加减乘](methods-j-u32.md#j-u32-add-sub-mul)、[普通无符号商余](methods-j-u32.md#j-u32-div-rem)、[普通位逻辑](methods-j-u32.md#j-u32-bitwise)及[引用右项与 BinaryReference](methods-j-u32.md#j-u32-reference)已有限静态交付，累计见[模块现行账](index.md#j-u32-local)；[类末四键](methods-j-u32.md#j-u32-tail)已审，[本地对账](methods-j-u32.md#j-u32-closeout) 59/59、余 0。[NE01](methods-j-u32.md#j-u32-ne01)–[NE07](methods-j-u32.md#j-u32-ne07) 与 C2 待验收。调度见[唯一续接](../../reviews/m01-av/index.md#stage2-evidence-blocker)。
  - [ ] 建完整方法签名/条件去重清单并拆有限批：按值组默认顺序，核标量/移位。
  - [ ] 先展开独立签名框再逐方法有限只读审查；支持项证据/处置、映射缺口取证按规则。
  - [ ] 同步文档证据、问题/待证、方法与父状态，实际回读。

<a id="j-u32x2-task"></a>

- [ ] M06-S2-J-C_u32x2 · F019/F050 · [原J-C_u32x2](../../plans/m06-effects/queue-001.md#L40) · [布局与对象来源初始化／赋值](methods-j-u32x2.md#j-u32x2-object-init)、[内存来源初始化／赋值](methods-j-u32x2.md#j-u32x2-memory-init)、[普通二元运算与相邻比较、取反](methods-j-u32x2.md#j-u32x2-object-binary)、[普通复合赋值](methods-j-u32x2.md#j-u32x2-binary-assignment)、[普通交错](methods-j-u32x2.md#j-u32x2-interleave)已有限静态交付；累计见[现行账](index.md#j-u32x2-local)，验收见[NE01](methods-j-u32x2.md#j-u32x2-ne01)。[跨文件打包与类末差集](methods-j-u32x2.md#j-u32x2-pack)已静态交付，[类账 58/58](methods-j-u32x2.md#j-u32x2-closeout)，组级正式门仍未勾；下一类仅见[唯一续接](../../reviews/m01-av/index.md#stage2-evidence-blocker)。
  - [ ] 建完整方法签名/条件去重清单并拆有限批：按值组默认顺序，核短向量/架构。
  - [ ] 先展开独立签名框再逐方法有限只读审查；支持项证据/处置、映射缺口取证按规则。
  - [ ] 同步文档证据、问题/待证、方法与父状态，实际回读。
<a id="j-u32x4-task"></a>

- [ ] M06-S2-J-C_u32x4 · F020/F051 · [原J-C_u32x4](../../plans/m06-effects/queue-001.md#L41) · [B01–B02 初始化／赋值](methods-j-u32x4.md#j-u32x4-init)、[B03 同型右项按值运算](methods-j-u32x4.md#j-u32x4-object-binary)、[B04 扩宽乘法、交错与相邻四字值右项](methods-j-u32x4.md#j-u32x4-wide-interleave)、[B05 有符号分量饱和打包](methods-j-u32x4.md#j-u32x4-pack)、[B06 普通复合赋值与直接助手](methods-j-u32x4.md#j-u32x4-compound)、[B07 普通引用右项及直接助手](methods-j-u32x4.md#j-u32x4-reference)、[B08 普通移位、返回与回写](methods-j-u32x4.md#j-u32x4-shift)、[B09 普通取反、转换、分量及混合](methods-j-u32x4.md#j-u32x4-remaining)已有限静态交付；[类末对账 72/72](methods-j-u32x4.md#j-u32x4-closeout)，[现行账](index.md#j-u32x4-local)，[NE01](methods-j-u32x4.md#j-u32x4-ne01)／[NE02](methods-j-u32x4.md#j-u32x4-ne02)／[NE03](methods-j-u32x4.md#j-u32x4-ne03)／[NE04](methods-j-u32x4.md#j-u32x4-ne04)／[NE05](methods-j-u32x4.md#j-u32x4-ne05)／[NE06](methods-j-u32x4.md#j-u32x4-ne06)／[NE07](methods-j-u32x4.md#j-u32x4-ne07)／[NE08](methods-j-u32x4.md#j-u32x4-ne08)验收待证，组级正式门仍未勾；后继仅见[唯一续接](../../reviews/m01-av/index.md#stage2-evidence-blocker)。
  - [ ] 建完整方法签名/条件去重清单并拆有限批：按值组默认顺序，核lane/移位。
  - [ ] 先展开独立签名框再逐方法有限只读审查；支持项证据/处置、映射缺口取证按规则。
  - [ ] 同步文档证据、问题/待证、方法与父状态，实际回读。
<a id="j-u64-task"></a>

- [ ] M06-S2-J-C_u64 · F021/F052 · [原J-C_u64](../../plans/m06-effects/queue-001.md#L42) · [B01 布局、构造／赋值与位宽转换](methods-j-u64.md#j-u64-init)、[B02 按值二元运算及直接助手](methods-j-u64.md#j-u64-binary)、[B03 复合赋值入口](methods-j-u64.md#j-u64-compound)、[B04 按值逻辑移位](methods-j-u64.md#j-u64-shift)已有限静态交付；[局部结转 21/21](methods-j-u64.md#j-u64-inventory)，[五条声明归属定位](methods-j-u64.md#j-u64-binding)命中 0/5、均待证，[现行账及 NE01–04](index.md#j-u64-local)验收待证。组级正式门不动，后继仅见[唯一续接](../../reviews/m01-av/index.md#stage2-evidence-blocker)。
  - [ ] 建完整方法签名/条件去重清单并拆有限批：按值组默认顺序，核非x86分支/位宽。
  - [ ] 先展开独立签名框再逐方法有限只读审查；支持项证据/处置、映射缺口取证按规则。
  - [ ] 同步文档证据、问题/待证、方法与父状态，实际回读。
<a id="j-u64x1-task"></a>

- [ ] M06-S2-J-C_u64x1 · F022/F053 · [原J-C_u64x1](../../plans/m06-effects/queue-001.md#L43) · [B01 布局及构造／赋值](methods-j-u64x1.md#j-u64x1-init)、[B02 普通按值二元运算及直接助手](methods-j-u64x1.md#j-u64x1-binary)、[B03 复合赋值及直接助手](methods-j-u64x1.md#j-u64x1-compound)、[B04 引用右项及直接助手](methods-j-u64x1.md#j-u64x1-reference)已有限静态交付，正式组未完。
  - [ ] [类末本地定义及配对声明对账](methods-j-u64x1.md#j-u64x1-local-inventory)已完成，验收仍待证。
  - [ ] 平台、静态值、引用合同及 C2 映射仍待验收，见[模块现行账](index.md#j-u64x1-local)。
  - [ ] B01–B04 已同步；后继仅见[唯一续接](../../reviews/m01-av/index.md#stage2-evidence-blocker)，正式组门与子门不动。

<a id="j-u64x2-task"></a>

- [ ] M06-S2-J-C_u64x2 · F023/F054 · [原J-C_u64x2](../../plans/m06-effects/queue-001.md#L44) · [类末有限交付](methods-j-u64x2.md#j-u64x2-closeout)，正式组未完。
  - [x] 本地显式定义、条件与配对声明已对账；逐签名静态交付见[证据账](methods-j-u64x2.md)，本地计数见[模块现行账](index.md#j-u64x2-local)。
  - [ ] 支持与映射验收待证：[NE01](methods-j-u64x2.md#j-u64x2-ne01)、[NE02](methods-j-u64x2.md#j-u64x2-ne02)，不视为已补证。
  - [x] 有限证据、计数与[唯一续接](../../reviews/m01-av/index.md#stage2-evidence-blocker)已同步并回读；正式父门不动。

<a id="j-u8x16-task"></a>

- [ ] M06-S2-J-C_u8x16 · F024/F055 · [原J-C_u8x16](../../plans/m06-effects/queue-001.md#L45) · [整类有限静态交付](methods-j-u8x16.md#j-u8x16-closeout)，正式组未完。
  - [x] 本地显式定义、分支与配对声明已对账；逐签名见[证据账](methods-j-u8x16.md)，F055 末尾的饱和打包保留 [`C_u16x8` 限定类型](methods-j-u8x16.md#j-u16x8-pack-physical)。
  - [ ] [定义绑定 NE01](methods-j-u8x16.md#j-u8x16-ne01)、[布局与数值 NE02](methods-j-u8x16.md#j-u8x16-ne02)及 [C2 映射 NE03](methods-j-u8x16.md#j-u8x16-ne03)仍待验收。
  - [x] 有限证据与[模块现行账](index.md#j-u8x16-local)、[唯一续接](../../reviews/m01-av/index.md#stage2-evidence-blocker)已同步；正式父门不动。

<a id="j-u8x8-task"></a>

- [ ] M06-S2-J-C_u8x8 · F025/F056 · [原J-C_u8x8](../../plans/m06-effects/queue-001.md#L46) · [整类有限静态交付](methods-j-u8x8.md#j-u8x8-closeout)，正式组未完。
  - [x] 本地显式定义、条件、支持与配对声明已对账；[逐签名证据](methods-j-u8x8.md)含留在 F056 的 [`C_u16x4` 打包定义](methods-j-u8x8.md#j-u16x4-pack-physical)。
  - [ ] [定义绑定 NE01](methods-j-u8x8.md#j-u8x8-ne01)、[布局与数值 NE02](methods-j-u8x8.md#j-u8x8-ne02)及 [C2 映射 NE03](methods-j-u8x8.md#j-u8x8-ne03)仍待验收。
  - [x] 有限证据与[模块现行账](index.md#j-u8x8-local)、[唯一续接](../../reviews/m01-av/index.md#stage2-evidence-blocker)已同步；正式父门不动。

<a id="j-pvoid-task"></a>

- [ ] M06-S2-J-PVOID · F031/F064 · [原 J-PVOID](../../plans/m06-effects/queue-001.md#L47) · [类型视图职责有限交付](methods-j-pvoid.md#j-pvoid-view)，正式组未完。
  - [x] 本地显式签名、条件和配对声明已登记；本批仅勾类型视图签名。
  - [ ] [布局与寿命 NE01](methods-j-pvoid.md#j-pvoid-ne01)、[C2 映射 NE02](methods-j-pvoid.md#j-pvoid-ne02)、[范围外底层签名 NE03](methods-j-pvoid.md#j-pvoid-ne03)均待证，底层签名未勾。
  - [x] 本批证据与[模块现行账](index.md#j-pvoid-local)、[唯一续接](../../reviews/m01-av/index.md#stage2-evidence-blocker)同步；正式父门不动。
<a id="j-p-f32x1-task"></a>

- [ ] M06-S2-J-P_f32x1 · F032/F065 · [原 J-P_f32x1](../../plans/m06-effects/queue-001.md#L48) · [包装职责有限交付](methods-j-p-f32x1.md#j-p-f32x1-wrapper)，正式组未完。
  - [x] 两文件显式物理签名及本地条件已登记；本批仅勾 `P_f32x1` 内联构造。
  - [ ] [编译归属／布局 NE01](methods-j-p-f32x1.md#j-p-f32x1-ne01)、[C2 NE02](methods-j-p-f32x1.md#j-p-f32x1-ne02)及[未审签名](methods-j-p-f32x1.md#j-p-f32x1-unreviewed)保留未勾。
  - [x] 本批证据与[模块现行账](index.md#j-p-f32x1-local)、[唯一续接](../../reviews/m01-av/index.md#stage2-evidence-blocker)同步；正式父门不动。
<a id="j-p-f32x4-task"></a>

- [ ] M06-S2-J-P_f32x4 · F033/F066 · [原 J-P_f32x4](../../plans/m06-effects/queue-001.md#L49) · [普通接口合同有限交付](methods-j-p-f32x4.md#j-p-f32x4-contract)，正式组未完。
  - [x] 两文件物理定义及配对声明按签名去重；普通返回／写回合同逐键登记，不把接口勾选外推为底层已审。
  - [ ] [物理归属／布局 NE01](methods-j-p-f32x4.md#j-p-f32x4-ne01)、[C2 映射 NE02](methods-j-p-f32x4.md#j-p-f32x4-ne02)、[后续独立组 NE03](methods-j-p-f32x4.md#j-p-f32x4-ne03)仍待证；底层项未勾。
  - [x] 本批证据与[模块现行账](index.md#j-p-f32x4-local)、[唯一续接](../../reviews/m01-av/index.md#stage2-evidence-blocker)同步；正式父门不动。

<a id="j-p-s32x4-task"></a>

- [ ] M06-S2-J-P_s32x4 · F067 · [原 J-P_s32x4](../../plans/m06-effects/queue-001.md#L50) · [普通接口合同有限交付](methods-j-p-s32x4.md#j-p-s32x4-contract)，正式组未完。
  - [x] 11 个本地显式定义按物理位置和签名逐键登记；覆盖声明布局、正常读取／写回和有符号值接口。
  - [ ] [绑定与布局 NE01](methods-j-p-s32x4.md#j-p-s32x4-ne01)、[C2 映射 NE02](methods-j-p-s32x4.md#j-p-s32x4-ne02)、[底层独立范围 NE03](methods-j-p-s32x4.md#j-p-s32x4-ne03)保留待证／待审，未勾。
  - [x] 本批证据与[模块现行账](index.md#j-p-s32x4-local)、[唯一续接](../../reviews/m01-av/index.md#stage2-evidence-blocker)同步；正式父门不动。

<a id="j-p-u128x1-task"></a>

- [ ] M06-S2-J-P_u128x1 · F068 · [原 J-P_u128x1](../../plans/m06-effects/queue-001.md#L51) · [普通接口合同有限交付](methods-j-p-u128x1.md#j-p-u128x1-contract)，正式组未完。
  - [x] F068 的 11 个显式定义逐键登记；共享定义按原物理键回连，不提升原状态、不重计。
  - [ ] [编译绑定与布局 NE01](methods-j-p-u128x1.md#j-p-u128x1-ne01)、[C2 映射 NE02](methods-j-p-u128x1.md#j-p-u128x1-ne02)待证；[底层 NE03](methods-j-p-u128x1.md#j-p-u128x1-ne03)未审、未领取。
  - [x] 有限结论已同步至[模块现行账](index.md#j-p-u128x1-local)；正式父门不动。

<a id="j-p-u16-task"></a>

- [ ] M06-S2-J-P_u16 · F034/F069 · [原 J-P_u16](../../plans/m06-effects/queue-001.md#L52) · [普通图形接口有限交付](methods-j-p-u16.md#j-p-u16-contract)，正式组未完。
  - [x] 两文件的 11 个显式物理定义逐键登记；仅 F069 的 4 个普通接口勾审，跨组共享证据不重计。
  - [ ] [编译归属及布局 NE01](methods-j-p-u16.md#j-p-u16-ne01)、[C2 映射 NE02](methods-j-p-u16.md#j-p-u16-ne02)待证；[F034 七键](methods-j-p-u16.md#j-p-u16-unreviewed)和[底层 NE03](methods-j-p-u16.md#j-p-u16-ne03)未审、未勾。
  - [x] 证据与[模块现行账](index.md#j-p-u16-local)、[唯一续接](../../reviews/m01-av/index.md#stage2-evidence-blocker)同步；正式父门不动。

<a id="j-p-u16x4-task"></a>

- [ ] M06-S2-J-P_u16x4 · F070 · [原 J-P_u16x4](../../plans/m06-effects/queue-001.md#L53) · [普通图形接口有限交付](methods-j-p-u16x4.md#j-p-u16x4-contract)，正式组未完。
  - [x] 16 个本地显式定义按物理键勾选普通职责；值重载与引用重载分别回连，F047/F016/F064 共享证据不重计。
  - [ ] [三个声明及共享未审键](methods-j-p-u16x4.md#j-p-u16x4-unreviewed)保持未勾；[绑定与布局 NE01](methods-j-p-u16x4.md#j-p-u16x4-ne01)、[C2 NE02](methods-j-p-u16x4.md#j-p-u16x4-ne02)待证；[底层 NE03](methods-j-p-u16x4.md#j-p-u16x4-ne03)未审、未领取。
  - [x] 证据同步至[模块现行账](index.md#j-p-u16x4-local)与[唯一续接](../../reviews/m01-av/index.md#stage2-evidence-blocker)；正式父门不动。

<a id="j-p-u16x8-task"></a>

- [ ] M06-S2-J-P_u16x8 · F035/F071 · [原 J-P_u16x8](../../plans/m06-effects/queue-001.md#L54) · [普通图形接口有限交付](methods-j-p-u16x8.md#j-p-u16x8-contract)，正式组未完。
  - [x] 23 个显式物理定义文本逐键登记，只勾审 F071 的 16 个普通接口；F017/F048/F064 共享证据不重计。
  - [ ] [F035 七定义与 F071 三外置声明](methods-j-p-u16x8.md#j-p-u16x8-unreviewed)留账未审；[绑定与布局 NE01](methods-j-p-u16x8.md#j-p-u16x8-ne01)、[C2 NE02](methods-j-p-u16x8.md#j-p-u16x8-ne02)待证，[底层 NE03](methods-j-p-u16x8.md#j-p-u16x8-ne03)未领取。
  - [x] 有限证据与[模块现行账](index.md#j-p-u16x8-local)、[唯一续接](../../reviews/m01-av/index.md#stage2-evidence-blocker)同步；正式父门不动。

<a id="j-p-u32-task"></a>

- [ ] M06-S2-J-P_u32 · F036/F072 · [原队列](../../plans/m06-effects/queue-001.md#L55) · [R_u32 普通接口有限交付](methods-j-p-u32.md#j-p-u32-contract)，正式组未完。
  - [ ] 物理显式签名已在证据账逐键登记；活动编译归属及完整展开待证。
  - [x] F072 的 19 条 R_u32 普通接口与 [P_u32 两条普通构造](methods-j-p-u32.md#j-p-u32-ptr-constructors)均已有限审查。
  - [ ] [F036 十个定义](methods-j-p-u32.md#j-p-u32-unreviewed)仍只登记签名，行为未审；[NE01](methods-j-p-u32.md#j-p-u32-ne01)、[NE02](methods-j-p-u32.md#j-p-u32-ne02)、[NE03](methods-j-p-u32.md#j-p-u32-ne03)保留待证或范围外状态。
  - [x] 本批有限证据同步至[模块现行账](index.md#j-p-u32-local)及[唯一续接](../../reviews/m01-av/index.md#stage2-evidence-blocker)；仅为本批结转，不代表正式组验收。
