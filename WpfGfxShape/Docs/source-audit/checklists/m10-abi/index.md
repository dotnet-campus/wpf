# M10 ABI 第二阶段清单

[总入口](../index.md) · [规则](../rules.md) · [原计划](../../plans/m10-abi/index.md) · [原queue](../../plans/m10-abi/queue-001.md) · [物理清单001](../../inventory/m10-abi/files-001.md) / [002](../../inventory/m10-abi/files-002.md)

清单创建覆盖 51 组／70 物理文件；[原组静态展开差集为 0／0](static-open-difference.md#closeout-delta)，不等于模块静态总门或正式验收。完整方法分母 Unknown / MethodInventoryIncomplete；有限审查状态见下方权威账，其余维持原状态；x86/x64 原生及托管四格 NotRun，Stage3=GlobalLocked。
范围仅 core/api、core/dll、core/control、include直属；include/Generated及include/processed归M12，其16文件不在本模块重列或重计。include/gencode.pl和两份.w按物理路径仍归M10，只保留支持/生成合同，不执行生成器。跨语言cs/h配对不证明定义一致或方法去重。

**组级覆盖已结转至末组：** [C01–I17 组合证据](module-verification-c01-i17.md)全文回读后同步；累计 51 组／70 文件、652 个已登记签名。[A16／D01–D07 问题回链](module-issue-reconciliation-a16-d07.md)已在证据全文回读后一次结转：8 组／53 包／42 个开放追踪簇，方法 +0／+0；[C 全域](module-issue-reconciliation-c01-c11.md)同样已全文回读并结转 11 组／35 包／24 个开放追踪簇，方法 +0／+0；[I01–I05](module-issue-reconciliation-i01-i05.md)全文回读后结转 5 组／40 包／17 个开放追踪簇，方法 +0／+0；[I06–I17](module-issue-reconciliation-i06-i17.md)全文回读后结转 35 个静态处置键及 24 个正式未证键；[已登记问题组差集](module-issue-reconciliation-i06-i17.md#module-issue-reconciliation)为 0／0 组。候选及未证边界见[模块候选与问题差集](module-candidate-issue-difference.md)，不改正式方法分母及验收门。

<a id="m10-candidate-named-local"></a>

## 候选静态命名出口权威账

- [x] [限定生产树显式命名枚举／两份仓内 DEF 名称差集](module-candidate-named-exports.md)：证据全文回读。生产 **107**，诊断 **2**；主 DEF 交集 **106**，主 DLL 生产候选侧／原侧 **1／0**；独立 control 原侧 **4**；合两份 DEF、计诊断 **3／4**。只结转名称，不增方法或另造签名键。
- [x] [Core 参考版本与 milctrl 异名负证](module-candidate-residual-contracts.md)：全文回读后结转一条参考兼容边和四条原侧负证；名称和方法计数不动。
- [x] [主 DEF 同名候选签名索引](module-candidate-signature-delta.md)：复用 32，补 74，106 条声明均可定位；全文回读后结转，不证明等价，不增原方法。
- [ ] [模块静态总门](module-static-gate-current-diagnosis.md)：六项现态已复核；完整原方法、逐包支持/映射及待证处置仍未闭。实际配置与产物 `NeedsEvidence`，运行四格 `NotRun`。正式父门与阶段锁不动。

## 模块与互斥物理域父项

- [ ] M10 模块审查/验收完成：四域和全部验收门完成才可勾。
  - [ ] A core/api：16组28文件；A01–A16。
  - [ ] D core/dll：7组8文件；D01–D07。
  - [ ] C core/control：11组13文件；C01–C11。
  - [ ] I include直属：17组21文件；I01–I17。

## 分页与创建覆盖对账

| 页 | 原组集合 | 组/文件 | 物理清单 |
|---|---|---:|---|
| [001](checklist-001.md) | A01–A16、D01 | 17/29 | files-001 |
| [002](checklist-002.md) | D02–D07、C01–C11 | 17/20 | files-001/002 |
| [003](checklist-003.md) | I01–I17 | 17/21 | files-002 |

17+17+17=51组，29+20+21=70文件；四域组数16+7+11+17=51，文件数28+8+13+21=70；19双文件组+32单文件组=70。保留每个确切fileId及a/b后缀，各原文件仅出现一次；每组稳定任务ID、原queue链接和三个缩进未勾子门齐全。M12排除项不生成M10任务。
上述仅创建层对账，不从物理分母推导方法数，不预造空方法页或review。完整签名、定义行、条件分支、模板/宏/内联、共享定义及包含者去重待实际展开；零方法须证据，无法解析保持NeedsEvidence；Unmapped不跳审，不凭无同名命中判缺实现。

<a id="a01-local"></a>

## A01 有限静态权威账

[接口身份](a01-interface-identity.md#a01-identity-evidence)两键和[常规 COM 引用与生灭](a01-com-lifetime.md#a01-com-lifetime-evidence)四键保留，既有 **6／6** 不重计。[局部模板与同合同尾项证据](a01-com-lifetime.md#a01-local-template-evidence)先落原账并全文回读，按[六条独立模板签名](checklist-001.md#a01-local-template-reviewed)一次结转 **+6 已定位／+6 有限静态 Reviewed**。A01 与 M10 当前有限账均为 **12 已定位／12 有限静态 Reviewed**，不是完整覆盖。三条分配声明、配对声明、包装宏及共享支持均不增方法数；实例不重计，物理分母仍为 51 组／70 文件。

实例、实际调用／分配闭包、有效配置与 ABI 保留 [A01-NE01](a01-interface-identity.md#a01-ne01) 原归属。A01 三个子门、A 域、M10 模块与全局正式门均不勾；完整方法分母仍 `Unknown / MethodInventoryIncomplete`，四格 `NotRun`，`Stage3=GlobalLocked`。A01 交付当时仅登记 A02，当前进度转见[唯一动态续接](../../reviews/m01-av/index.md#m10-a02-basebrushes-next)。

<a id="a01-closeout"></a>
[A01 静态收口](a01-base-static-closure.md)结转两原键，A01 **12／12**，+0／+0；M10 有限账 **652／652**。[差集](static-open-difference.md#closeout-delta)仅结转物理组，正式待证保留。

<a id="a02-local"></a>

## A02 启动盘点与有限权威账

[A02 启动盘点](a02-basebrushes-inventory.md#a02-inventory)的 23 个显式定义已定位（13＋10，含 1 个 DBG 条件体）；13 条配对声明、2 条纯虚声明及共享/生成支持不增定义。[P01 证据](a02-basebrushes-inventory.md#a02-p01-evidence)先落盘、全文分段回读后，按[原组两条独立签名框](checklist-001.md#a02-p01-reviewed)一次结转 **+0 已定位／+2 有限静态 Reviewed**。[P02 证据](a02-basebrushes-inventory.md#a02-p02-evidence)先落盘并全文回读，再按[原组四条独立签名框](checklist-001.md#a02-p02-reviewed)一次结转 **+0 已定位／+4 有限静态 Reviewed**，不重计 P01 或共享支持。[P03 证据](a02-p03-set-colors.md#a02-p03-evidence)先落盘并全文回读，再按[原组独立签名框](checklist-001.md#a02-p03-reviewed)仅为 `A02a:33` 一次结转 **+0 已定位／+1 有限静态 Reviewed**，不重计盘点、配对声明或共享边。[P04 证据](a02-p04-add-color-with-position.md#a02-p04-evidence)先落盘并全文回读，再按[原组独立签名框](checklist-001.md#a02-p04-reviewed)仅为 `A02a:111` 一次结转 **+0 已定位／+1 有限静态 Reviewed**，不重计盘点、配对声明或共享边。[P05 证据](a02-p05-copy-from.md#a02-p05-evidence)先落盘并全文回读，再按[原组独立签名框](checklist-001.md#a02-p05-reviewed)仅为 `A02a:152` 一次结转 **+0 已定位／+1 有限静态 Reviewed**，不重计盘点、配对声明或共享边。[P06 证据](a02-p06-apply-opacity.md#a02-p06-evidence)先落盘并全文回读，再按[原组独立签名框](checklist-001.md#a02-p06-reviewed)仅为 `A02a:190` 一次结转 **+0 已定位／+1 有限静态 Reviewed**，不重计盘点、配对声明或共享边。[P07 证据](a02-p07-gradient-properties.md#a02-p07-evidence)先落盘并全文回读，再按[原组五条独立签名框](checklist-001.md#a02-p07-reviewed)仅为 `A02a:257,278,439`、`A02b:165,200` 一次结转 **+0 已定位／+5 有限静态 Reviewed**，不重计盘点、配对声明或共享边。

[P08 证据](a02-p08-gradient-endpoints-tiling.md#a02-p08-evidence)先落盘并全文分段回读，再按[原组三条独立签名框](checklist-001.md#a02-p08-reviewed)仅为 `A02a:340,360`、`A02b:147`（仅 `DBG`）一次结转 **+0 已定位／+3 有限静态 Reviewed**；P01 只回链，不重计盘点、配对声明或共享边。

[P09 证据](a02-p09-color-data-view.md#a02-p09-evidence)先落盘并全文分段回读，再按[原组独立签名框](checklist-001.md#a02-p09-reviewed)仅为 `A02b:203` 一次结转 **+0 已定位／+1 有限静态 Reviewed**；既有支持只回链。

[P10 证据](a02-p10-brush-set-colors.md#a02-p10-evidence)先落盘并全文回读，再按[原组独立签名框](checklist-001.md#a02-p10-reviewed)仅为 `A02a:379` 一次结转 **+0 已定位／+1 有限静态 Reviewed**；P03 只回链，不重审，不重计盘点、配对声明或共享边。

[P11 证据](a02-p11-brush-add-color-with-position.md#a02-p11-evidence)先落盘并全文回读，再按[原组独立签名框](checklist-001.md#a02-p11-reviewed)仅为 `A02a:411` 一次结转 **+0 已定位／+1 有限静态 Reviewed**；P04 只回链，不重审，不重计盘点、配对声明或共享边。P11 交付时 A02 **23／21**、M10 **35／33**。

[P12 证据](a02-p12-gradient-lifetime.md#a02-p12-evidence)先落盘并全文回读，再按[原组两条独立签名框](checklist-001.md#a02-p12-reviewed)仅为 `A02a:225,245` 一次结转 **+0 已定位／+2 有限静态 Reviewed**；基类、成员寿命及配对声明只作支持，不增定义。**A02 当前 23 已定位／23 有限静态 Reviewed**；A01 **12／12** 原归属和数字不动；**P12 交付时 M10 有限累计 35 已定位／35 有限静态 Reviewed**；当前累计见 [A03 权威账](#a03-local)。物理分母仍 51 组／70 文件，完整方法分母仍 `Unknown / MethodInventoryIncomplete`。

<a id="a02-finite-reconciliation"></a>

### A02 P01–P12 有限交付对账（仅文档）

以[原签名账](checklist-001.md#a02-task)的已勾定义键对照[显式定义盘点](a02-basebrushes-inventory.md#a02-inventory)和[原分批](a02-basebrushes-inventory.md#L68-L83)，不重审 P01–P11。原账分文件去重集如下：

| 物理键 | 去重后签名行 | 已勾／显式定义 |
|---|---|---:|
| `A02a` | `33,111,152,190,225,245,257,278,340,360,379,411,439` | 13／13 |
| `A02b` | `33,38,86,91,96,101,147,165,200,203`（`147` 仅 `DBG`） | 10／10 |

**12／12 有限批，23／23 显式定义；重复 0、盘点缺项 0、签名账多项 0。** A02 局部物理分母仍 2 文件、4 类和 1 枚举；13 条配对声明、2 条纯虚声明、隐式成员、继承／共享体及模板实例均不增定义。对账本身净增 **0 已定位／0 Reviewed**，不证明有效配置或正式覆盖。

[A02 直接支持](a02-basebrushes-inventory.md#a02-support-boundary)、[P01 绑定及 ABI 待证](a02-basebrushes-inventory.md#a02-p01-ne01)、[P02 读视图、清空的绑定及 ABI 待证](a02-basebrushes-inventory.md#a02-p02-ne01)、[P03 候选映射、绑定及 ABI 待证](a02-p03-set-colors.md#a02-p03-ne01)、[P04 候选映射、绑定及 ABI 待证](a02-p04-add-color-with-position.md#a02-p04-ne01)、[P05 候选映射、绑定及 ABI 待证](a02-p05-copy-from.md#a02-p05-ne01)、[P06 候选映射、绑定及 ABI 待证](a02-p06-apply-opacity.md#a02-p06-ne01)、[P07 候选映射、绑定及 ABI 待证](a02-p07-gradient-properties.md#a02-p07-ne01)、[P08 候选映射、绑定及 ABI 待证](a02-p08-gradient-endpoints-tiling.md#a02-p08-ne01)、[P09 候选映射、绑定及 ABI 待证](a02-p09-color-data-view.md#a02-p09-ne01)、[P10 候选映射、绑定及 ABI 待证](a02-p10-brush-set-colors.md#a02-p10-ne01)、[P11 候选映射、绑定及 ABI 待证](a02-p11-brush-add-color-with-position.md#a02-p11-ne01)与[P12 候选映射、寿命绑定及 ABI 待证](a02-p12-gradient-lifetime.md#a02-p12-ne01)均保留原归属，不证明有效宏／生成／模板配置、生产调用／所有权寿命闭包、候选映射或 ABI，不判候选缺实现。A02 有限批交付完成，正式组仍 `PendingExpansion`；正式组/子域/模块/全局门均不动。下一包只见[唯一动态续接](../../reviews/m01-av/index.md#m10-a02-basebrushes-next)；x86 Native、x64 Native、x86 Managed、x64 Managed 四格 `NotRun`，`Stage3=GlobalLocked`。

<a id="a02-closeout"></a>
[A02 静态收口](a02-basebrush-static-closure.md)结转两原键，A02 **23／23**，+0／+0；M10 有限账 **652／652**。[差集](static-open-difference.md#closeout-delta)扣减，正式待证原样保留。[A02 模块层核验](module-verification-a02.md)复用既有证据，范围汇总见[模块核验账](module-static-verification.md#已结转与剩余核验范围)。[P01–P05 直接静态余差](a02-p01-p05-direct-gradient-data-delta.md)按原定义反查原签名后结转，净增方法及 Reviewed 均为 0，不更动正式待证、父门或模块分母。[P06–P08 直接静态余差](a02-p06-p08-direct-gradient-render-delta.md)同样结转至原框，方法、Reviewed 和正式状态不变。[P09–P12 直接余差及独立定义总对账](a02-p09-p12-direct-lifetime-and-definition-reconciliation.md)完成有界原定义反查，双向差集为零；不更改原计数或正式门。

<a id="a03-local"></a>

## A03 首片启动盘点与 M10 当前有限权威账

[CMILBrushSolid 首片证据](a03-solid-inventory.md#a03-solid-inventory)在启动盘点时全文回读并结转 19 个定位键：10 个显式体（7 CPP＋3 头）及 9 个可查类内宏展开体（3 COM＋6 分配）；7 条配对声明与共享被调体不重计。宏调用行号仅定位，不单独作键；类内体按物理路径、限定签名及条件去重，不证明生效配置。

[A03-P01 创建与生灭](a03-p01-create-lifetime.md#a03-p01-evidence)先落盘并全文回读，再同[原签名账](checklist-001.md#a03-p01-create-lifetime)与[唯一动态续接](../../reviews/m01-av/index.md#m10-a03-solid-next)一次结转。仅 `A03a:35,40,44`、`A03b:40` 净增 **+0 已定位／+4 有限静态 Reviewed**，宏、基类及其他支持边不重计。P01 结转后为 A03 **19／4**、M10 **54／39**。

[A03-P02 颜色、alpha 与类型](a03-p02-color-alpha-type.md#a03-p02-evidence)先落盘并分段全文回读，再同[原签名账](checklist-001.md#a03-p02-color-alpha-type)与[唯一动态续接](../../reviews/m01-av/index.md#m10-a03-solid-next)一次结转。仅 `A03a:95,103,111`、`A03b:67,72` 净增 **+0 已定位／+5 有限静态 Reviewed**，P01、配对声明与支持边不重计。P02 结转后为 A03 **19／9**、M10 **54／44**。

[A03-P03 COM 身份与引用](a03-p03-com-identity-ref.md#a03-p03-evidence)先落盘并全文回读，再同[原签名账](checklist-001.md#a03-p03-com-identity-ref)与[唯一动态续接](../../reviews/m01-av/index.md#m10-a03-solid-next)一次结转。仅 `A03a:131` 与 `A03b:63` 的 `AddRef`、`Release`、`QueryInterface` 净增 **+0 已定位／+4 有限静态 Reviewed**，配对声明与共享支持不重计。P03 结转后为 A03 **19／13**、M10 **54／48**。

[A03-P04 常规分配与释放](a03-p04-ordinary-allocation.md#a03-p04-evidence)先落盘并分段全文回读，再同[原签名账](checklist-001.md#a03-p04-ordinary-allocation)与[唯一动态续接](../../reviews/m01-av/index.md#m10-a03-solid-next)一次结转。仅 `A03b:59` 的标量／数组 `operator new`、`operator new[]`、`operator delete`、`operator delete[]` 净增 **+0 已定位／+4 有限静态 Reviewed**，共享堆、计量与诊断只作支持。P04 结转后为 A03 **19／17**（首片未审 **2**）、M10 **54／52**。

[A03-P05 placement 分配与释放](a03-p05-placement.md#a03-p05-evidence)先落盘并分段全文回读，再同[原签名账](checklist-001.md#a03-p05-placement)与[唯一动态续接](../../reviews/m01-av/index.md#m10-a03-solid-next)一次结转。仅 `A03b:59` 的 `operator new(size_t cb, void *pv)` 与 `operator delete(void *pv, void *)` 净增 **+0 已定位／+2 有限静态 Reviewed**。

<a id="a03-solid-finite-reconciliation"></a>

[Solid 首片仅文档对账](a03-p05-placement.md#a03-solid-finite-reconciliation)：**5／5** 有限批、**19／19** 互异定义（10 显式：7 CPP＋3 头；9 宏体：3 COM＋6 分配），重复与双向差集均为 0，7 条配对声明及共享支持不重计。首片结转时 A03 **19 已定位／19 有限静态 Reviewed**，首片未审 **0**；M10 当时 **54 已定位／54 有限静态 Reviewed**。当前累计见[余片第一窗结转](#a03-remainder-local)，物理分母仍 51 组／70 文件。

以上 Solid 对账仅覆盖 `A03a:1–150`、`A03b:1–88` 的首片盘点。[A03-NE01](a03-solid-inventory.md#a03-solid-support)留原组，[P01](a03-p01-create-lifetime.md#a03-p01-ne01)、[P02](a03-p02-color-alpha-type.md#a03-p02-ne01)、[P03](a03-p03-com-identity-ref.md#a03-p03-ne01)、[P04](a03-p04-ordinary-allocation.md#a03-p04-ne01)与[P05](a03-p05-placement.md#a03-p05-ne01)的候选映射、生产绑定及 ABI 仍待证；完整方法分母仍 `Unknown / MethodInventoryIncomplete`，A03 仍 `PendingExpansion`，正式门未勾。四格 `NotRun`，`Stage3=GlobalLocked`。

<a id="a03-remainder-local"></a>

### A03 余片有限盘点结转

[第一窗与 P06 证据](a03-p06-bitmap-lifetime.md#a03-remainder-first-window)先落盘并分段全文回读，再与[原签名账](checklist-001.md#a03-p06-bitmap-lifetime)和[动态索引](../../reviews/m01-av/index.md#m10-a03-remainder-first-window)一次结转。只盘点 `A03a:151–250`、`A03b:89–160`：**+16 已定位**（7 显式＋9 宏体），其中仅 `A03a:155,171,176` **+3 有限静态 Reviewed**。其余 13 键仅定位；声明、支持边、切断体及既有 Solid 键不增计。

第一窗结转时 A03 **35 已定位／22 有限静态 Reviewed**（已定位未审 **13**），M10 **70 已定位／57 有限静态 Reviewed**。

[第二窗证据](a03-p06-bitmap-lifetime.md#a03-remainder-second-window)先落盘并分段全文回读，再同[原签名账](checklist-001.md#a03-remainder-second-window-located)与[动态索引](../../reviews/m01-av/index.md#m10-a03-remainder-next)一次结转。新读仅 `A03a:251–350`、`A03b:161–230`，回接 `A03a:234–250`、`A03b:149–160`；净增 **+17 已定位（8 显式＋9 宏体）／+0 有限静态 Reviewed**。第一窗的 13 个已定位未审键不重计、不标审；仅声明项、共享支持及未闭合结构体不计。

第二窗结转时 A03 **52 已定位／22 有限静态 Reviewed**（已定位未审 **30**），M10 **87 已定位／57 有限静态 Reviewed**。

[第三窗证据](a03-remainder-third-window.md#a03-remainder-third-window)先落盘并分段全文回读，再同[原签名账](checklist-001.md#a03-remainder-third-window-located)和[动态索引](../../reviews/m01-av/index.md#m10-a03-remainder-third-next)一次结转。新读仅 `A03a:351–450`、`A03b:231–300`，仅回接 `A03b:226–230`；净增 **+16 已定位（7 显式＋9 宏体）／+0 有限静态 Reviewed**。`BitmapToXSpaceTransform` 已闭合，`DbgSetXSpace` 计 1 个 `DBG` 条件键；窗末 CPP 的 DBG 方法未闭合，不计，位图类余部待接。既有 30 个已定位未审键不重计、不标审。

第三窗结转时 A03 **68 已定位／22 有限静态 Reviewed**（已定位未审 **46**），M10 **103 已定位／57 有限静态 Reviewed**。

[第四窗证据](a03-remainder-fourth-window.md#a03-remainder-fourth-window)先落盘并全文回读，再同[原签名账](checklist-001.md#a03-remainder-fourth-window-located)和[动态索引](../../reviews/m01-av/index.md#m10-a03-remainder-fourth-next)一次结转。新读仅 `A03a:451–550`、`A03b:301–370`，仅回接 `A03a:447–450`；净增 **+6 已定位（3 CPP＋3 头，含 1 个已闭合 `DBG` 条件键；0 宏体）／+0 有限静态 Reviewed**。仅声明、窗末注释线索不计；既有 46 个已定位未审键不重计、不标审。

第四窗结转时 A03 **74 已定位／22 有限静态 Reviewed**（已定位未审 **52**），M10 **109 已定位／57 有限静态 Reviewed**。

[第五窗证据](a03-remainder-fifth-window.md#a03-remainder-fifth-window)先落盘并全文回读，再同[原签名账](checklist-001.md#a03-remainder-fifth-window-located)和[动态索引](../../reviews/m01-av/index.md#m10-a03-remainder-fifth-next)一次结转。新读仅 `A03a:551–650`、`A03b:371–440`，仅回接 `A03a:549–550` 注释边界；净增 **+8 已定位（2 CPP＋6 头；0 个仅 `DBG` 条件键，0 宏体）／+0 有限静态 Reviewed**。已定位的声明配对不另计，未闭合的 `Initialize` 不计；既有 52 个已定位未审键不重计、不标审。

第五窗结转时 A03 **82 已定位／22 有限静态 Reviewed**（已定位未审 **60**），M10 **117 已定位／57 有限静态 Reviewed**。

[第六窗证据](a03-remainder-sixth-window.md#a03-remainder-sixth-window)先落盘并全文回读，再同[原签名账](checklist-001.md#a03-remainder-sixth-window-located)和[动态索引](../../reviews/m01-av/index.md#m10-a03-remainder-sixth-next)一次结转。新读仅 `A03a:651–750`、`A03b:441–510`，仅回接 `A03a:617–650`；净增 **+7 已定位（6 CPP＋1 头；0 个仅 `DBG` 条件键，0 宏体）／+0 有限静态 Reviewed**。`Initialize` 本窗闭合才计；截断的着色器 `Create` 声明不计；既有 60 个已定位未审键不重计、不标审。

第六窗结转时 A03 **89 已定位／22 有限静态 Reviewed**（已定位未审 **67**），M10 **124 已定位／57 有限静态 Reviewed**。

[第七窗证据](a03-remainder-seventh-window.md#a03-remainder-seventh-window)先落盘并全文回读，再同[原签名账](checklist-001.md#a03-remainder-seventh-window-located)和[动态索引](../../reviews/m01-av/index.md#m10-a03-remainder-seventh-next)一次结转。新读仅 `A03a:751–850`、`A03b:511–559`，仅回接 `A03b:510`；净增 **+15 已定位（4 CPP＋2 头显式体＋9 宏体）／+0 有限静态 Reviewed**。径向 factory `Create` 未闭合，着色器 `Create` 仅声明，均不计；既有 67 个已定位未审键不重计、不标审。

第七窗结转时 A03 **104 已定位／22 有限静态 Reviewed**（已定位未审 **82**），M10 **139 已定位／57 有限静态 Reviewed**。

[第八窗证据](a03-remainder-eighth-window.md#a03-remainder-eighth-window)先落盘并全文回读，再同[原签名账](checklist-001.md#a03-remainder-eighth-window-located)和[动态索引](../../reviews/m01-av/index.md#m10-a03-remainder-eighth-next)一次结转。新读仅 `A03a:851–950`，仅回接 `A03a:843–850`，`A03b` 无新读；净增 **+4 已定位（4 CPP 显式体，0 头／宏体／仅 `DBG` 条件键）／+0 有限静态 Reviewed**。径向 factory `Create` 本窗闭合才计，配对声明不另计；既有 82 个已定位未审键不重计、不标审。

第八窗结转时 A03 **108 已定位／22 有限静态 Reviewed**（已定位未审 **86**），M10 **143 已定位／57 有限静态 Reviewed**。

[第九窗证据](a03-remainder-ninth-window.md#a03-remainder-ninth-window)先落盘并全文回读，再同[原签名账](checklist-001.md#a03-remainder-ninth-window-located)和[动态索引](../../reviews/m01-av/index.md#m10-a03-remainder-ninth-next)一次结转。新读仅 `A03a:951–1050`，无回接，`A03b` 无新读；净增 **+5 已定位（5 CPP 显式体，0 头／宏体／仅 `DBG` 条件键）／+0 有限静态 Reviewed**。窗末 `HrFindInterface` 未闭合，不计；既有 86 个已定位未审键不重计、不标审。

第九窗结转时 A03 **113 已定位／22 有限静态 Reviewed**（已定位未审 **91**），M10 **148 已定位／57 有限静态 Reviewed**。

[第十窗证据](a03-remainder-tenth-window.md#a03-remainder-tenth-window)先落盘并全文回读，再同[原签名账](checklist-001.md#a03-remainder-tenth-window-located)和[动态索引](../../reviews/m01-av/index.md#m10-a03-remainder-tenth-next)一次结转。新读 `A03a:1051–1081`，仅回接 `A03a:1043–1050`，`A03b` 无新读；两文件既定盘点窗已读至末行。**+2 已定位（2 CPP 显式体，0 头／宏体／仅 `DBG` 条件键）／+0 有限静态 Reviewed**；配对声明、共享支持及既有 113 键不重计。

[已有定位去重对账](a03-remainder-tenth-window.md#a03-located-reconciliation)：A03 **115 已定位／22 有限静态 Reviewed**（已定位未审 **93**；43 CPP 显式＋27 头内显式＋45 类内宏体，重复与双向差集均为 **0**）；M10 **150 已定位／57 有限静态 Reviewed**。完整方法分母仍 `Unknown / MethodInventoryIncomplete`，物理分母仍 51 组／70 文件；[P06 待证](a03-p06-bitmap-lifetime.md#a03-p06-ne01)留原组 [A03-NE01](a03-solid-inventory.md#a03-solid-support)。A03 仍 `PendingExpansion`，正式门不动，四格 `NotRun`，`Stage3=GlobalLocked`。

<a id="a03-p07-local"></a>

### A03-P07 有限静态结转

[A03-P07 证据](a03-p07-bitmap-tiling-wrap.md#a03-p07-evidence)先落盘并全文回读，再与[原签名账](checklist-001.md#a03-p07-bitmap-tiling-wrap)和[动态账](../../reviews/m01-av/index.md#m10-a03-p07-next)一次结转。仅四个已定位键 `A03a:234,489,527`、`A03b:385`，**+0 已定位／+4 有限静态 Reviewed**（3 CPP＋1 头）；配对声明、支持边与 K3 候选不计。P07 结转时 A03 **115 已定位／26 有限静态 Reviewed**（未审 **89**），M10 **150 已定位／61 有限静态 Reviewed**（A01 **12／12**、A02 **23／23**）。上方第十窗数值为 P07 结转前快照。

[P07 待证](a03-p07-bitmap-tiling-wrap.md#a03-p07-ne01)留原组 A03-NE01。物理分母 51 组／70 文件，完整方法分母 `Unknown / MethodInventoryIncomplete`；A03 仍 `PendingExpansion`，正式门不动，四格 `NotRun`，`Stage3=GlobalLocked`。当时仅登记[后继 A03-P08 位图源引用读写](../../reviews/m01-av/index.md#m10-a03-p08-next)。

<a id="a03-p08-local"></a>

### A03-P08 有限静态结转

[A03-P08 证据](a03-p08-bitmap-source.md#a03-p08-evidence)先落盘并全文回读，再与[原签名账](checklist-001.md#a03-p08-bitmap-source)和[动态索引](../../reviews/m01-av/index.md#m10-a03-p08-next)一次结转。仅两个既有键 `A03a:260–272,274–302`，**+0 已定位／+2 有限静态 Reviewed**（2 CPP）；配对声明、支持边与 K3 候选不计。P08 结转时 A03 **115 已定位／28 有限静态 Reviewed**（未审 **87**），M10 **150 已定位／63 有限静态 Reviewed**（A01 **12／12**、A02 **23／23**）。上方 P07 数值为结转前快照。

[P08 待证](a03-p08-bitmap-source.md#a03-p08-ne01)留 A03-NE01。物理分母 51 组／70 文件，完整方法分母 `Unknown / MethodInventoryIncomplete`；A03 仍 `PendingExpansion`，正式门不动，四格 `NotRun`，`Stage3=GlobalLocked`。当时仅登记[后继 A03-P09 位图空间变换](../../reviews/m01-av/index.md#m10-a03-p09-next)。

<a id="a03-p09-local"></a>

### A03-P09 有限静态结转

[A03-P09 证据](a03-p09-bitmap-transform.md#a03-p09-evidence)先落盘并全文回读，再与[原签名账](checklist-001.md#a03-p09-bitmap-transform)和[动态索引](../../reviews/m01-av/index.md#m10-a03-p09-next)一次结转。仅三个既有键 `A03a:313–350,361–384,400–409`，**+0 已定位／+3 有限静态 Reviewed**（3 CPP）；配对声明、条件分支、支持边与 K3 候选不计。P09 结转时 A03 **115 已定位／31 有限静态 Reviewed**（未审 **84**），M10 **150 已定位／66 有限静态 Reviewed**（A01 **12／12**、A02 **23／23**）。上方 P08 数值为结转前快照。

[P09 待证](a03-p09-bitmap-transform.md#a03-p09-ne01)留 A03-NE01。物理分母 51 组／70 文件，完整方法分母 `Unknown / MethodInventoryIncomplete`；A03 仍 `PendingExpansion`，正式门不动，四格 `NotRun`，`Stage3=GlobalLocked`。当时仅登记[后继 A03-P10 位图源裁剪](../../reviews/m01-av/index.md#m10-a03-p10-next)。

<a id="a03-p10-local"></a>

### A03-P10 有限静态结转

[A03-P10 证据](a03-p10-bitmap-source-clip.md#a03-p10-evidence)先落盘并全文回读，再与[原签名账](checklist-001.md#a03-p10-bitmap-source-clip)和[动态索引](../../reviews/m01-av/index.md#m10-a03-p10-next)一次结转。仅 `A03a:421–445,557–602`、`A03b:345–350,352–356,358–364` 五个既有键，**+0 已定位／+5 有限静态 Reviewed**（2 CPP＋3 头）；配对声明、条件分支、支持与候选均不计。P10 结转时 A03 **115 已定位／36 有限静态 Reviewed**（未审 **79**），M10 **150 已定位／71 有限静态 Reviewed**（A01 **12／12**、A02 **23／23**）；P09 数值为结转前快照。

[P10 待证](a03-p10-bitmap-source-clip.md#a03-p10-ne01)留 A03-NE01。物理分母 51 组／70 文件，完整方法分母 `Unknown / MethodInventoryIncomplete`；A03 仍 `PendingExpansion`，正式门不动，四格 `NotRun`，`Stage3=GlobalLocked`。当时仅登记[后继 A03-P11 位图纹理直接访问与唯一性令牌](../../reviews/m01-av/index.md#m10-a03-p11-next)。

<a id="a03-p11-local"></a>

### A03-P11 有限静态结转

[A03-P11 证据](a03-p11-bitmap-texture-access.md#a03-p11-evidence)先落盘并全文回读，再与[原签名账](checklist-001.md#a03-p11-bitmap-texture-access)和[动态索引](../../reviews/m01-av/index.md#m10-a03-p11-next)一次结转。仅 `A03a:604–610`、`A03b:372–375,378–382` 三个既有键，**+0 已定位／+3 有限静态 Reviewed**（1 CPP＋2 头）；`A03b:282–284` 配对声明、共享支持与 K3 候选均不计。P11 结转时 A03 **115 已定位／39 有限静态 Reviewed**（未审 **76**），M10 **150 已定位／74 有限静态 Reviewed**（A01 **12／12**、A02 **23／23**）；P10 数值为结转前快照。

[P11 待证](a03-p11-bitmap-texture-access.md#a03-p11-ne01)留原 A03-NE01。物理分母 51 组／70 文件，完整方法分母 `Unknown / MethodInventoryIncomplete`；A03 仍 `PendingExpansion`，正式门不动，四格 `NotRun`，`Stage3=GlobalLocked`。当时仅登记[后继 A03-P12 位图边色与透明度](../../reviews/m01-av/index.md#m10-a03-p12-next)。

<a id="a03-p12-local"></a>

### A03-P12 有限静态结转

[A03-P12 证据](a03-p12-bitmap-border-opacity.md#a03-p12-evidence)先落盘并全文回读，再与[原签名账](checklist-001.md#a03-p12-bitmap-border-opacity)和[动态索引](../../reviews/m01-av/index.md#m10-a03-p12-next)一次结转。仅 `A03b:391–394,396–399,401–404` 三个既有键，**+0 已定位／+3 有限静态 Reviewed**（3 头）；成员、已审支持与 K3 候选均不计。P12 结转时 A03 **115 已定位／42 有限静态 Reviewed**（未审 **73**），M10 **150 已定位／77 有限静态 Reviewed**（A01 **12／12**、A02 **23／23**）；P11 数值为结转前快照。

[P12 待证](a03-p12-bitmap-border-opacity.md#a03-p12-ne01)留原 A03-NE01。物理分母 51 组／70 文件，完整方法分母 `Unknown / MethodInventoryIncomplete`；A03 仍 `PendingExpansion`，正式门不动，四格 `NotRun`，`Stage3=GlobalLocked`。当时仅登记[后继 A03-P13 位图局部 setter 包装](../../reviews/m01-av/index.md#m10-a03-p13-next)。

<a id="a03-p13-local"></a>

### A03-P13 有限静态结转

[A03-P13 证据](a03-p13-bitmap-local-setter.md#a03-p13-evidence)先落盘并全文回读，再与[原签名账](checklist-001.md#a03-p13-bitmap-local-setter)和[动态索引](../../reviews/m01-av/index.md#m10-a03-p13-next)一次结转。仅 `A03b:463–478`、`A03a:617–657,659–663` 三个既有键，**+0 已定位／+3 有限静态 Reviewed**（2 CPP＋1 头）；`A03b:480,484–491` 只配对，`DBG` 不拆键，支持和 K3 候选不计。P13 结转时 A03 **115 已定位／45 有限静态 Reviewed**（未审 **70**），M10 **150 已定位／80 有限静态 Reviewed**（A01 **12／12**、A02 **23／23**）；P12 数值为结转前快照。

[P13 待证](a03-p13-bitmap-local-setter.md#a03-p13-ne01)留原 A03-NE01。物理分母 51 组／70 文件，完整方法分母 `Unknown / MethodInventoryIncomplete`；A03 仍 `PendingExpansion`，正式门不动，四格 `NotRun`，`Stage3=GlobalLocked`。当时仅登记[后继 A03-P14 位图接口查找](../../reviews/m01-av/index.md#m10-a03-p14-next)。

<a id="a03-p14-local"></a>

### A03-P14 有限静态结转

[A03-P14 证据](a03-p14-bitmap-interface.md#a03-p14-evidence)先落盘并全文回读，再与[原签名账](checklist-001.md#a03-p14-bitmap-interface)和[动态索引](../../reviews/m01-av/index.md#m10-a03-p14-next)一次结转。仅 `A03a:669–681` 一个既有键，**+0 已定位／+1 有限静态 Reviewed**（1 CPP）；`A03b:279` 只配对，三个 COM 转发体、共享支持与候选不计。P14 结转时 A03 **115 已定位／46 有限静态 Reviewed**（未审 **69**），M10 **150 已定位／81 有限静态 Reviewed**（A01 **12／12**、A02 **23／23**）；P13 数值为结转前快照。

[P14 待证](a03-p14-bitmap-interface.md#a03-p14-ne01)留原 A03-NE01。物理分母 51 组／70 文件，完整方法分母 `Unknown / MethodInventoryIncomplete`；A03 仍 `PendingExpansion`，正式门不动，四格 `NotRun`，`Stage3=GlobalLocked`。当时仅登记[后继 A03-P15 线性渐变画刷生命周期](../../reviews/m01-av/index.md#m10-a03-p15-next)。

<a id="a03-p15-local"></a>

### A03-P15 有限静态结转

[A03-P15 证据](a03-p15-linear-lifetime.md#a03-p15-evidence)先落盘并全文回读，再与[原签名账](checklist-001.md#a03-p15-linear-lifetime)和[动态索引](../../reviews/m01-av/index.md#m10-a03-p15-next)一次结转。仅 `A03a:694–697,706–708,717–749` 三个既有键，**+0 已定位／+3 有限静态 Reviewed**（3 CPP）；`A03b:113–114,108–110` 只配对，无 factory 转发重载、共享支持与候选不计。当前 A03 **115 已定位／49 有限静态 Reviewed**（未审 **66**），M10 **150 已定位／84 有限静态 Reviewed**（A01 **12／12**、A02 **23／23**）；P14 数值为结转前快照。

[P15 待证](a03-p15-linear-lifetime.md#a03-p15-ne01)留原 A03-NE01。物理分母 51 组／70 文件，完整方法分母 `Unknown / MethodInventoryIncomplete`；A03 仍 `PendingExpansion`，正式门不动，四格 `NotRun`，`Stage3=GlobalLocked`。当时仅登记[后继 A03-P16 线性渐变端点写入](../../reviews/m01-av/index.md#m10-a03-p16-next)。

<a id="a03-p16-local"></a>

### A03-P16 有限静态结转

[A03-P16 证据](a03-p16-linear-line-points.md#a03-p16-evidence)先落盘并全文回读，再与[原签名账](checklist-001.md#a03-p16-linear-line-points)和[动态索引](../../reviews/m01-av/index.md#m10-a03-p16-next)一次结转。仅 `A03a:761–776` 一个既有键，**+0 已定位／+1 有限静态 Reviewed**（1 CPP）；`A03b:132–135` 只配对，A02 setter 只回链。当前 A03 **115 已定位／50 有限静态 Reviewed**（未审 **65**），M10 **150 已定位／85 有限静态 Reviewed**（A01 **12／12**、A02 **23／23**）；P15 数值为结转前快照。

[P16 待证](a03-p16-linear-line-points.md#a03-p16-ne01)留原 A03-NE01。物理分母 51 组／70 文件，完整方法分母 `Unknown / MethodInventoryIncomplete`；A03 仍 `PendingExpansion`，正式门不动，四格 `NotRun`，`Stage3=GlobalLocked`。当时仅登记[后继 A03-P17 线性渐变接口查找](../../reviews/m01-av/index.md#m10-a03-p17-next)。

<a id="a03-p17-local"></a>

### A03-P17 有限静态结转

[A03-P17 证据](a03-p17-linear-interface.md#a03-p17-evidence)先落盘并全文回读，再与[原签名账](checklist-001.md#a03-p17-linear-interface)和[动态索引](../../reviews/m01-av/index.md#m10-a03-p17-next)一次结转。仅 `A03a:786–806` 一个既有键，**+0 已定位／+1 有限静态 Reviewed**（1 CPP）；`A03b:122` 仅配对声明，转发体、基类和共享查询不计。当前 A03 **115 已定位／51 有限静态 Reviewed**（未审 **64**），M10 **150 已定位／86 有限静态 Reviewed**（A01 **12／12**、A02 **23／23**）；P16 数值为结转前快照。

[P17 待证](a03-p17-linear-interface.md#a03-p17-ne01)留原 A03-NE01。物理分母 51 组／70 文件，完整方法分母 `Unknown / MethodInventoryIncomplete`；A03 仍 `PendingExpansion`，正式门不动，四格 `NotRun`，`Stage3=GlobalLocked`。当时仅登记[后继 A03-P18 线性渐变分类查询](../../reviews/m01-av/index.md#m10-a03-p18-next)。

<a id="a03-p18-local"></a>

### A03-P18 有限静态结转

[A03-P18 证据](a03-p18-linear-type.md#a03-p18-evidence)先落盘并全文回读，再与[原签名账](checklist-001.md#a03-p18-linear-type)和[动态索引](../../reviews/m01-av/index.md#m10-a03-p18-next)一次结转。仅 `A03b:126–129,139` 两个既有键，**+0 已定位／+2 有限静态 Reviewed**（2 头）；基类声明、创建包装和宏体不计。当前 A03 **115 已定位／53 有限静态 Reviewed**（未审 **62**），M10 **150 已定位／88 有限静态 Reviewed**（A01 **12／12**、A02 **23／23**）；P17 数值为结转前快照。

[P18 待证](a03-p18-linear-type.md#a03-p18-ne01)留原 A03-NE01。物理分母 51 组／70 文件，完整方法分母 `Unknown / MethodInventoryIncomplete`；A03 仍 `PendingExpansion`，正式门不动，四格 `NotRun`，`Stage3=GlobalLocked`。当时仅登记[后继 A03-P19 线性渐变无 factory 创建包装](../../reviews/m01-av/index.md#m10-a03-p19-next)。

<a id="a03-p19-local"></a>

### A03-P19 有限静态结转

[A03-P19 证据](a03-p19-linear-create-wrapper.md#a03-p19-evidence)先落盘并全文回读，再与[原签名账](checklist-001.md#a03-p19-linear-create-wrapper)和[动态索引](../../reviews/m01-av/index.md#m10-a03-p19-next)一次结转。仅 `A03b:102–106` 一个既有键，**+0 已定位／+1 有限静态 Reviewed**（1 头）；双参重载只回链，宏不计。当前 A03 **115 已定位／54 有限静态 Reviewed**（未审 **61**），M10 **150 已定位／89 有限静态 Reviewed**（A01 **12／12**、A02 **23／23**）；P18 数值为结转前快照。

[P19 待证](a03-p19-linear-create-wrapper.md#a03-p19-ne01)留原 A03-NE01。物理分母 51 组／70 文件，完整方法分母 `Unknown / MethodInventoryIncomplete`；A03 仍 `PendingExpansion`，正式门不动，四格 `NotRun`，`Stage3=GlobalLocked`。[唯一后继 A03-P20 线性渐变 COM 转发](../../reviews/m01-av/index.md#m10-a03-p20-next)仅登记、未启动。

<a id="a03-p20-local"></a>

### A03-P20 有限静态结转

[P20 证据](a03-p20-linear-com-forwarders.md#a03-p20-evidence)已全文回读，与[原签名账](checklist-001.md#a03-p20-linear-com-forwarders)和[动态索引](../../reviews/m01-av/index.md#m10-a03-p20-next)一次结转。`A03b:122` 三键，**+0 已定位／+3 有限静态 Reviewed**；共享支持、查找声明、分配宏不计。A03 **115／57**（未审 **58**），M10 **150／92**（A01 **12／12**、A02 **23／23**）；P19 为前次快照。

[P20 待证](a03-p20-linear-com-forwarders.md#a03-p20-ne01)留原 A03-NE01；51 组／70 文件，完整方法分母 `Unknown / MethodInventoryIncomplete`；`PendingExpansion`、正式门、四格 `NotRun`、`Stage3=GlobalLocked` 不变。仅登记[后继 P21](../../reviews/m01-av/index.md#m10-a03-p21-next)。

<a id="a03-p21-local"></a>

### A03-P21 有限静态结转

[P21 证据](a03-p21-radial-lifetime.md#a03-p21-evidence)已全文回读，与[原签名账](checklist-001.md#a03-p21-radial-lifetime)和[动态索引](../../reviews/m01-av/index.md#m10-a03-p21-next)一次结转。`A03a:819–823,832–834,843–875`，**+0 已定位／+3 有限静态 Reviewed**；A03 **115／60**（未审 **55**），M10 **150／95**（A01 **12／12**、A02 **23／23**）；P20 为前次快照。

[P21 待证](a03-p21-radial-lifetime.md#a03-p21-ne01)留 A03-NE01；声明及共享支持不计；51 组／70 文件，完整方法分母 `Unknown / MethodInventoryIncomplete`；`PendingExpansion`、正式门、四格 `NotRun`、`Stage3=GlobalLocked` 不变。仅登记[后继 P22](../../reviews/m01-av/index.md#m10-a03-p22-next)。

<a id="a03-p22-local"></a>

### A03-P22 有限静态结转

[P22 证据](a03-p22-radial-origin.md#a03-p22-evidence)已全文回读，与[原签名账](checklist-001.md#a03-p22-radial-origin)和[动态索引](../../reviews/m01-av/index.md#m10-a03-p22-next)一次结转。`A03a:887–903,905–920`，**+0 已定位／+2 有限静态 Reviewed**；A03 **115／62**（未审 **53**），M10 **150／97**（A01 **12／12**、A02 **23／23**）；P21 为前次快照。

[P22 待证](a03-p22-radial-origin.md#a03-p22-ne01)留原 A03-NE01；声明、访问器见证与既有支持不计；51 组／70 文件，完整方法分母 `Unknown / MethodInventoryIncomplete`；`PendingExpansion`、正式门、四格 `NotRun`、`Stage3=GlobalLocked` 不变。仅登记[后继 P23](../../reviews/m01-av/index.md#m10-a03-p23-next)。

<a id="a03-p23-local"></a>

### A03-P23 有限静态结转

[P23 证据](a03-p23-radial-interface.md#a03-p23-evidence)已全文回读，与[原签名账](checklist-001.md#a03-p23-radial-interface)和[动态索引](../../reviews/m01-av/index.md#m10-a03-p23-next)一次结转。仅 `A03a:930–950`，**+0 已定位／+1 有限静态 Reviewed**；A03 **115／63**（未审 **52**），M10 **150／98**（A01 **12／12**、A02 **23／23**）；P22 为前次快照。

[P23 待证](a03-p23-radial-interface.md#a03-p23-ne01)留原 A03-NE01；声明、转发体与共享支持不计；51 组／70 文件，完整方法分母 `Unknown / MethodInventoryIncomplete`；`PendingExpansion`、正式门、四格 `NotRun`、`Stage3=GlobalLocked` 不变。仅登记[后继 P24](../../reviews/m01-av/index.md#m10-a03-p24-next)。

<a id="a03-p24-local"></a>

### A03-P24 有限静态结转

[P24 证据](a03-p24-radial-getters.md#a03-p24-evidence)已全文回读，与[原签名账](checklist-001.md#a03-p24-radial-getters)和[动态索引](../../reviews/m01-av/index.md#m10-a03-p24-next)一次结转。仅 `A03b:181–184,193,198,202`，**+0 已定位／+4 有限静态 Reviewed**；A03 **115／67**（未审 **48**），M10 **150／102**（A01 **12／12**、A02 **23／23**）；P23 为前次快照。

[P24 待证](a03-p24-radial-getters.md#a03-p24-ne01)留原 A03-NE01；读写边只回链；51 组／70 文件，完整方法分母 `Unknown / MethodInventoryIncomplete`；`PendingExpansion`、正式门、四格 `NotRun`、`Stage3=GlobalLocked` 不变。仅登记[后继 P25](../../reviews/m01-av/index.md#m10-a03-p25-next)。

<a id="a03-p25-local"></a>

### A03-P25 有限静态结转

[P25 证据](a03-p25-radial-create-wrapper.md#a03-p25-evidence)已全文回读，与[原签名账](checklist-001.md#a03-p25-radial-create-wrapper)和[动态索引](../../reviews/m01-av/index.md#m10-a03-p25-next)一次结转。仅 `A03b:156–160`，**+0 已定位／+1 有限静态 Reviewed**；A03 **115 已定位／68 有限静态 Reviewed**（未审 **47**），M10 **150 已定位／103 有限静态 Reviewed**（A01 **12／12**、A02 **23／23**）；P24 为前次快照。

[P25 待证](a03-p25-radial-create-wrapper.md#a03-p25-ne01)留原 A03-NE01；有 factory 重载只回链；51 组／70 文件，完整方法分母 `Unknown / MethodInventoryIncomplete`；`PendingExpansion`、正式门、四格 `NotRun`、`Stage3=GlobalLocked` 不变。仅登记[后继 P26](../../reviews/m01-av/index.md#m10-a03-p26-next)。

<a id="a03-p26-local"></a>

### A03-P26 有限静态结转

[P26 证据](a03-p26-radial-com-forwarders.md#a03-p26-evidence)全文回读后，与[原签名账](checklist-001.md#a03-p26-radial-com-forwarders)、[动态索引](../../reviews/m01-av/index.md#m10-a03-p26-next)一次结转。仅 `A03b:177` 三键，**+0 已定位／+3 有限静态 Reviewed**；A03 **115／71**（未审 **44**），M10 **150／106**（A01 **12／12**、A02 **23／23**）；P25 为前次快照。既有支持只回链，[待证](a03-p26-radial-com-forwarders.md#a03-p26-ne01)留原 A03-NE01；51 组／70 文件，完整方法分母 `Unknown / MethodInventoryIncomplete`；`PendingExpansion`、正式门、四格 `NotRun`、`Stage3=GlobalLocked` 不变。仅登记[后继 P27](../../reviews/m01-av/index.md#m10-a03-p27-next)。

<a id="a03-p27-local"></a>

### A03-P27 有限静态结转

[P27 证据](a03-p27-bitmap-create-classification.md#a03-p27-evidence)全文回读后，与[原签名账](checklist-001.md#a03-p27-bitmap-create-classification)、[动态索引](../../reviews/m01-av/index.md#m10-a03-p27-next)一次结转。仅 `A03b:254–258,288–291,295–298`，**+0 已定位／+3 有限静态 Reviewed**；A03 **115／74**（未审 **41**），M10 **150／109**（A01 **12／12**、A02 **23／23**）；P26 为前次快照。[待证](a03-p27-bitmap-create-classification.md#a03-p27-ne01)留原 A03-NE01；51 组／70 文件，完整方法分母 `Unknown / MethodInventoryIncomplete`；`PendingExpansion`、正式门、四格 `NotRun`、`Stage3=GlobalLocked` 不变。仅登记[后继 P28](../../reviews/m01-av/index.md#m10-a03-p28-next)。

<a id="a03-p28-local"></a>

### A03-P28 有限静态结转

[P28 证据](a03-p28-bitmap-com-forwarders.md#a03-p28-evidence)全文回读后，与[原签名账](checklist-001.md#a03-p28-bitmap-com-forwarders)、[动态索引](../../reviews/m01-av/index.md#m10-a03-p28-next)一次结转。仅 `A03b:279` 三键，**+0 已定位／+3 有限静态 Reviewed**；A03 **115／77**（未审 **38**），M10 **150／112**（A01 **12／12**、A02 **23／23**）；P27 为前次快照。[待证](a03-p28-bitmap-com-forwarders.md#a03-p28-ne01)留原 A03-NE01；51 组／70 文件，完整方法分母 `Unknown / MethodInventoryIncomplete`；`PendingExpansion`、正式门、四格 `NotRun`、`Stage3=GlobalLocked` 不变。仅登记[后继 P29](../../reviews/m01-av/index.md#m10-a03-p29-next)。

<a id="a03-p29-local"></a>

### A03-P29 有限静态结转

[P29 证据](a03-p29-shader-classification.md#a03-p29-evidence)全文回读后，与[原签名账](checklist-001.md#a03-p29-shader-classification)、[动态索引](../../reviews/m01-av/index.md#m10-a03-p29-next)一次结转。仅 `A03b:542–545,547–550`，**+0 已定位／+2 有限静态 Reviewed**；A03 **115／79**（未审 **36**），M10 **150／114**（A01 **12／12**、A02 **23／23**）；P28 为前次快照。[待证](a03-p29-shader-classification.md#a03-p29-ne01)留原 A03-NE01；51 组／70 文件，完整方法分母 `Unknown / MethodInventoryIncomplete`；`PendingExpansion`、正式门、四格 `NotRun`、`Stage3=GlobalLocked` 不变。仅登记[后继 P30](../../reviews/m01-av/index.md#m10-a03-p30-next)。

<a id="a03-p30-local"></a>

### A03-P30 有限静态结转

[P30 证据](a03-p30-shader-lifetime.md#a03-p30-evidence)全文回读后，与[原签名账](checklist-001.md#a03-p30-shader-lifetime)、[动态索引](../../reviews/m01-av/index.md#m10-a03-p30-next)一次结转。仅 `A03a:958–964,972–974,982–1002`，**+0 已定位／+3 有限静态 Reviewed**；A03 **115／82**（未审 **33**），M10 **150／117**（A01 **12／12**、A02 **23／23**）；P29 为前次快照。[待证](a03-p30-shader-lifetime.md#a03-p30-ne01)留原 A03-NE01；51 组／70 文件，完整方法分母 `Unknown / MethodInventoryIncomplete`；`PendingExpansion`、正式门、四格 `NotRun`、`Stage3=GlobalLocked` 不变。仅登记[后继 P31](../../reviews/m01-av/index.md#m10-a03-p31-next)。

<a id="a03-p31-local"></a>

### A03-P31 有限静态结转

[P31 证据](a03-p31-shader-transform.md#a03-p31-evidence)全文回读后，与[原签名账](checklist-001.md#a03-p31-shader-transform)、[动态索引](../../reviews/m01-av/index.md#m10-a03-p31-next)一次结转。仅 `A03a:1011–1019,1029–1035`，**+0 已定位／+2 有限静态 Reviewed**；A03 **115／84**（未审 **31**），M10 **150／119**（A01 **12／12**、A02 **23／23**）；P30 为前次快照。[待证](a03-p31-shader-transform.md#a03-p31-ne01)留原 A03-NE01；51 组／70 文件，完整方法分母 `Unknown / MethodInventoryIncomplete`；`PendingExpansion`、正式门、四格 `NotRun`、`Stage3=GlobalLocked` 不变。仅登记[后继 P32](../../reviews/m01-av/index.md#m10-a03-p32-next)。

<a id="a03-p32-local"></a>

### A03-P32 有限静态结转

[P32 证据](a03-p32-shader-interface-pass.md#a03-p32-evidence)全文回读后与[签名账](checklist-001.md#a03-p32-shader-interface-pass)、[动态](../../reviews/m01-av/index.md#m10-a03-p32-next)一次同步：**+0 定位／+2 有限静态 Reviewed**；A03 **115／86**（未审 **29**），M10 **150／121**（A01 12／12，A02 23／23）。A03-NE01、51 组／70 文件、完整方法分母 `Unknown / MethodInventoryIncomplete`、`PendingExpansion`、正式门、四格 `NotRun` 和 `Stage3=GlobalLocked` 均不变。仅登记 [P33](../../reviews/m01-av/index.md#m10-a03-p33-next)。

<a id="a03-p33-local"></a>

[P33 证据](a03-p33-shader-com-debug.md#a03-p33-evidence)全文回读后与[签名账](checklist-001.md#a03-p33-signatures)、[动态](../../reviews/m01-av/index.md#m10-a03-p33-next)一次同步。+0 定位／+5 有限静态 Reviewed；A03 **115／91**（余 **24**），M10 **150／126**。待证、分母、四格 `NotRun` 及正式门沿 P32 不变。

<a id="a03-p34-local"></a>

[P34 证据](a03-p34-linear-alloc.md#a03-p34-evidence)全文回读后与[签名账](checklist-001.md#a03-p34-signatures)、[动态](../../reviews/m01-av/index.md#m10-a03-p34-next)一次同步。+0 定位／+4 有限静态 Reviewed；A03 **115／95**（余 **20**），M10 **150／130**。待证、分母、四格 `NotRun` 及正式门沿 P32 不变。

<a id="a03-p35-local"></a>

[P35 证据](a03-p35-linear-placement.md#a03-p35-evidence)全文回读后与[签名账](checklist-001.md#a03-p35-signatures)、[动态](../../reviews/m01-av/index.md#m10-a03-p35-next)一次同步。+0 定位／+2 有限静态 Reviewed；A03 **115／97**（余 **18**），M10 **150／132**。待证、分母、四格 `NotRun` 及正式门沿 P32 不变。

<a id="a03-p36-local"></a>

[P36 证据](a03-p36-radial-alloc.md#a03-p36-evidence)全文回读后与[签名账](checklist-001.md#a03-p36-signatures)、[动态](../../reviews/m01-av/index.md#m10-a03-p36-next)一次同步。+0 定位／+4 有限静态 Reviewed；A03 **115／101**（余 **14**），M10 **150／136**。待证、分母、四格 `NotRun` 及正式门沿 P32 不变。

<a id="a03-p37-local"></a>

[P37 证据](a03-p37-radial-bitmap-placement.md#a03-p37-evidence)全文回读后与[签名账](checklist-001.md#a03-p37-signatures)、[动态](../../reviews/m01-av/index.md#m10-a03-p37-next)一次同步。+0 定位／+4 有限静态 Reviewed；A03 **115／105**（余 **10**），M10 **150／140**。待证、分母、四格 `NotRun` 及正式门沿 P32 不变。

<a id="a03-p38-local"></a>

[P38 证据](a03-p38-bitmap-alloc.md#a03-p38-evidence)全文回读后与[签名账](checklist-001.md#a03-p38-signatures)、[动态](../../reviews/m01-av/index.md#m10-a03-p38-next)一次同步。+0 定位／+4 有限静态 Reviewed；A03 **115／109**（余 **6**），M10 **150／144**。待证、分母、四格 `NotRun` 及正式门沿 P32 不变。

<a id="a03-p39-local"></a>

[P39 证据](a03-p39-shader-alloc.md#a03-p39-evidence)全文回读后与[签名账](checklist-001.md#a03-p39-signatures)、[动态](../../reviews/m01-av/index.md#m10-a03-p39-next)一次同步。+0 定位／+5 有限静态 Reviewed；A03 **115／114**（余 **1**），M10 **150／149**。待证、分母、四格 `NotRun` 及正式门沿 P32 不变。

<a id="a03-p40-local"></a>

[P40 证据与双向对账](a03-p40-shader-placement-reconciliation.md#a03-p40-evidence)全文回读后与[签名账](checklist-001.md#a03-p40-signatures)、[动态](../../reviews/m01-av/index.md#m10-a03-p40-next)一次同步。+0 定位／+1 有限静态 Reviewed；A03 **115／115**，既有键重复及双向差集均 **0**；M10 **150／150**（A01 12／12，A02 23／23）。这是既有键的有限累计；仍为 51 组／70 文件，完整方法分母 `Unknown / MethodInventoryIncomplete`。A03 保持 `PendingExpansion`，A03-NE01 未关闭，正式门不动，四格 `NotRun`，`Stage3=GlobalLocked`。仅登记 [A04 首窗](../../reviews/m01-av/index.md#m10-a04-first-location-next)。

<a id="a03-closeout"></a>

[A03-NE01 直接静态处置及定义反查](a03-ne01-definition-reconciliation.md)三页全文回读后一次结转；限定直边已处置，115 键双向差集 0／0、重复 0，+0／+0。候选全集、有效配置、ABI 与运行仍留原待证。
[A03 静态收口](a03-brush-static-closure.md)结转两原键，A03 **115／115**，+0／+0；M10 有限账 **652／652**。[差集](static-open-difference.md#closeout-delta)扣减，正式门不动。[A03 模块层核验](module-verification-a03-a11.md#a03-verification)单独结转，A04–A11 仅核汇总；[已结转与未核范围](module-static-verification.md#已结转与剩余核验范围)不改有限方法总账。

<a id="a04-local"></a>

## A04 有限静态权威账

[首窗仅定位](a04-codec-factory.md#a04-first-location)全文回读后与[原账](checklist-001.md#a04-task)、[动态](../../reviews/m01-av/index.md#m10-a04-first-location-next)一次同步。+1 定位／+0 Reviewed。[尾窗](a04-codec-factory.md#a04-tail-location)全文回读后与[原账](checklist-001.md#a04-task)、[动态](../../reviews/m01-av/index.md#m10-a04-tail-next)一次同步，+2 定位／+0 Reviewed。[CodecDll 两签名](a04-codec-factory.md#a04-codecdll-reviewed)全文回读后，与[原账](checklist-001.md#a04-task)、[动态](../../reviews/m01-av/index.md#m10-a04-codecdll-review-next)一次同步；+0 定位／+2 有限静态 Reviewed。[GetImagingFactory](a04-codec-factory.md#a04-cmil-reviewed)和[有限键双向对账](a04-codec-factory.md#a04-finite-reconciliation)全文回读后，与[原账](checklist-001.md#a04-task)、[动态](../../reviews/m01-av/index.md#m10-a04-cmil-review-next)一次同步；+0 定位／+1 有限静态 Reviewed。当前 A04 **3／3**，既有键重复及双向差集均 **0**；M10 **153／153**。[A04-NE01](a04-codec-factory.md#a04-ne01)保持验收待证。物理分母 51 组／70 文件，完整方法分母 `Unknown / MethodInventoryIncomplete`；A04 `PendingExpansion`、正式门、四格 `NotRun`、`Stage3=GlobalLocked` 不变。

<a id="a04-closeout"></a>

[A04-NE01 缓存与调用直边](a04-ne01-codec-cache-direct-delta.md)全文回读后一次结转；仓内限定负证与邻近 WIC 生产者分列，3 键双向差集 0／0，+0／+0。
[A04 静态收口](a04-codec-static-closure.md)结转两原键，A04 **3／3**，净增 +0／+0；M10 有限账 **652／652**。有效宏、装载及 ABI 正式待证；[差集](static-open-difference.md#closeout-delta)仅扣静态组。[A04 模块核验](module-verification-a03-a11.md#a04-verification)已单独结转，不改有限方法总账。

<a id="a05-local"></a>

## A05 有限静态权威账

[P01 首窗](a05-p01-first-location.md#evidence)全文回读后，与[签名账](checklist-001.md#a05-task)、[动态](../../reviews/m01-av/index.md#m10-a05-first-location-next)一次同步。+1 定位／+0 有限静态 Reviewed：A05 **1／0**，M10 **154／153**。[P02 第二窗](a05-p02-second-location.md#evidence)全文回读后，与[签名账](checklist-001.md#a05-task)、[动态](../../reviews/m01-av/index.md#m10-a05-p02-next)一次同步。+5 定位／+0 有限静态 Reviewed：A05 **6／0**，M10 **159／153**。

[P03 第三窗](a05-p03-third-location.md#evidence)全文回读后，与[签名账](checklist-001.md#a05-task)、[动态](../../reviews/m01-av/index.md#m10-a05-p03-next)一次同步。+1 定位／+0 有限静态 Reviewed：A05 **7／0**，M10 **160／153**。[P04 第四窗](a05-p04-fourth-location.md#evidence)全文回读后，与[签名账](checklist-001.md#a05-task)、[动态](../../reviews/m01-av/index.md#m10-a05-p04-next)一次同步。+2 定位／+0 有限静态 Reviewed：A05 **9／0**，M10 **162／153**。

[P05 第五窗](a05-p05-fifth-location.md#evidence)全文回读后，与[签名账](checklist-001.md#a05-task)、[动态](../../reviews/m01-av/index.md#m10-a05-p05-next)一次同步。+2 定位／+0 有限静态 Reviewed：A05 **11／0**，M10 **164／153**。[P06 切断边界](a05-p06-sixth-location.md#evidence)全文回读后，与[签名账](checklist-001.md#a05-p06-boundary)、[动态](../../reviews/m01-av/index.md#m10-a05-p06-next)一次同步；+0 定位／+0 有限静态 Reviewed，累计不变。

[P07 第七窗](a05-p07-seventh-location.md#evidence)全文回读后，与[签名账](checklist-001.md#a05-task)、[动态](../../reviews/m01-av/index.md#m10-a05-p07-next)一次同步；+1 定位／+0 有限静态 Reviewed：A05 **12／0**，M10 **165／153**。[P08 第八窗](a05-p08-eighth-location.md#evidence)全文回读后，与[签名账](checklist-001.md#a05-task)、[动态](../../reviews/m01-av/index.md#m10-a05-p08-next)一次同步；+1 定位／+0 有限静态 Reviewed：A05 **13／0**，M10 **166／153**。

[P09 第九窗](a05-p09-ninth-location.md#evidence)全文回读后，与[签名账](checklist-001.md#a05-task)、[动态](../../reviews/m01-av/index.md#m10-a05-p09-next)一次同步；+1 定位／+0 有限静态 Reviewed：A05 **14／0**，M10 **167／153**。[P10 源尾窗与显式键对照](a05-p10-tail-location.md#evidence)全文回读后，与[签名账](checklist-001.md#a05-task)、[动态](../../reviews/m01-av/index.md#m10-a05-p10-next)一次同步；+1 定位／+0 有限静态 Reviewed：A05 **15／0**，M10 **168／153**。

[P11 工厂入口](a05-p11-create-factory.md#evidence)全文回读后，与[签名账](checklist-001.md#a05-task)、[动态](../../reviews/m01-av/index.md#m10-a05-p11-next)一次同步；+0 定位／+1 有限静态 Reviewed：A05 **15／1**，M10 **168／154**。[P12 工厂寿命](a05-p12-factory-lifetime.md#evidence)全文回读后，与[签名账](checklist-001.md#a05-task)、[动态](../../reviews/m01-av/index.md#m10-a05-p12-next)一次同步；+0 定位／+4 有限静态 Reviewed：A05 **15／5**，M10 **168／158**。

[P13 接口查找](a05-p13-interface.md#evidence)全文回读后，与[签名账](checklist-001.md#a05-task)、[动态](../../reviews/m01-av/index.md#m10-a05-p13-next)一次同步；+0 定位／+1 有限静态 Reviewed：A05 **15／6**，M10 **168／159**。[P14 位图目标](a05-p14-bitmap-target.md#evidence)全文回读后，与[签名账](checklist-001.md#a05-task)、[动态](../../reviews/m01-av/index.md#m10-a05-p14-next)一次同步；+0 定位／+1 有限静态 Reviewed：A05 **15／7**，M10 **168／160**。

[P15 WIC 位图目标](a05-p15-wic-target.md#evidence)全文回读后，与[签名账](checklist-001.md#a05-task)、[动态](../../reviews/m01-av/index.md#m10-a05-p15-next)一次同步；+0 定位／+1 有限静态 Reviewed：A05 **15／8**，M10 **168／161**。[P16 媒体创建](a05-p16-media.md#evidence)全文回读后，与[签名账](checklist-001.md#a05-task)、[动态](../../reviews/m01-av/index.md#m10-a05-p16-next)一次同步；+0 定位／+1 有限静态 Reviewed：A05 **15／9**，M10 **168／162**。

[P17 显示集读取](a05-p17-display-set.md#evidence)全文回读后，与[签名账](checklist-001.md#a05-task)、[动态](../../reviews/m01-av/index.md#m10-a05-p17-next)一次同步；+0 定位／+2 有限静态 Reviewed：A05 **15／11**，M10 **168／164**。[P18 显示状态更新](a05-p18-update-display.md#evidence)全文回读后，与[签名账](checklist-001.md#a05-task)、[动态](../../reviews/m01-av/index.md#m10-a05-p18-next)一次同步；+0 定位／+1 有限静态 Reviewed：A05 **15／12**，M10 **168／165**。

[P19 图形能力查询](a05-p19-query-caps.md#evidence)全文回读后，与[签名账](checklist-001.md#a05-task)、[动态](../../reviews/m01-av/index.md#m10-a05-p19-next)一次同步；+0 定位／+1 有限静态 Reviewed：A05 **15／13**，M10 **168／166**。[P20 呈现方式选择](a05-p20-present-choice.md#evidence)全文回读后，与[签名账](checklist-001.md#a05-task)、[动态](../../reviews/m01-av/index.md#m10-a05-p20-next)一次同步；+0 定位／+1 有限静态 Reviewed：A05 **15／14**，M10 **168／167**。

[P21 桌面目标](a05-p21-desktop-target.md#evidence)全文回读后，与[签名账](checklist-001.md#a05-task)、[动态](../../reviews/m01-av/index.md#m10-a05-p21-next)一次同步；+0 定位／+1 有限静态 Reviewed：A05 **15／15**，M10 **168／168**。[P22 有限显式键双向对账](a05-p22-reconciliation.md#evidence)全文回读后，与[签名账](checklist-001.md#a05-p22-reconciled)、[动态](../../reviews/m01-av/index.md#m10-a05-p22-next)一次同步；+0／+0，重复及双向差集均为 0，累计不变。[A05-NE01](a05-p11-create-factory.md#a05-ne01)保留待证。仍为 51 组／70 文件，完整方法分母 `Unknown / MethodInventoryIncomplete`；A05 `PendingExpansion`，[A04-NE01](a04-codec-factory.md#a04-ne01)、正式门、四格 `NotRun`、`Stage3=GlobalLocked` 不变。

<a id="a05-closeout"></a>
[A05 静态收口](a05-factory-static-closure.md)结转 +9／+9，A05 **24／24**，本轮至 A05 的 M10 有限账 **652／652**（643＋9）。[差集](static-open-difference.md#closeout-delta)扣减两原键；正式待证保留。[A05 模块核验](module-verification-a03-a11.md#a05-verification)已单独结转，不改有限方法总账。

<a id="a06-local"></a>

## A06 有限静态权威账

[P01 头／源首窗](a06-p01-first-location.md#evidence)全文回读后，与[签名账](checklist-001.md#a06-task)、[动态](../../reviews/m01-av/index.md#m10-a06-first-location-next)一次同步：+5 定位／+0 有限静态 Reviewed。

[P02 头／源第二窗](a06-p02-second-location.md#evidence)全文回读后，与[签名账](checklist-001.md#a06-task)、[动态](../../reviews/m01-av/index.md#m10-a06-p02-next)一次同步：+9 定位／+0 有限静态 Reviewed。

[P03 头／源第三窗](a06-p03-third-location.md#evidence)全文回读后，与[签名账](checklist-001.md#a06-task)、[动态](../../reviews/m01-av/index.md#m10-a06-p03-next)一次同步：+2 定位／+0 有限静态 Reviewed。

[P04 源第四窗](a06-p04-fourth-location.md#evidence)全文回读后，与[签名账](checklist-001.md#a06-task)、[动态](../../reviews/m01-av/index.md#m10-a06-p04-next)一次同步：+4 定位／+0 有限静态 Reviewed。

[P05 源第五窗](a06-p05-fifth-location.md#evidence)全文回读后，与[签名账](checklist-001.md#a06-task)、[动态](../../reviews/m01-av/index.md#m10-a06-p05-next)一次同步：+2 定位／+0 有限静态 Reviewed。

[P06 源第六窗](a06-p06-sixth-location.md#evidence)全文回读后，与[签名账](checklist-001.md#a06-task)、[动态](../../reviews/m01-av/index.md#m10-a06-p06-next)一次同步：+3 定位／+0 有限静态 Reviewed。

[P07 源第七窗](a06-p07-seventh-location.md#evidence)全文回读后，与[签名账](checklist-001.md#a06-task)、[动态](../../reviews/m01-av/index.md#m10-a06-p07-next)一次同步：+3 定位／+0 有限静态 Reviewed。累计 A06 **28／0**，M10 **196／168**。仍为 51 组／70 文件，完整方法分母 `Unknown / MethodInventoryIncomplete`；A06 `PendingExpansion`，原待证、正式门、四格 `NotRun`、`Stage3=GlobalLocked` 不变。

[P08 源第八窗](a06-p08-eighth-location.md#evidence)全文回读后，与[签名账](checklist-001.md#a06-task)、[动态](../../reviews/m01-av/index.md#m10-a06-p08-next)一次同步：+0 定位／+0 有限静态 Reviewed。累计 A06 **28／0**，M10 **196／168**。原待证与正式门不动，四格 `NotRun`，`Stage3=GlobalLocked`。

[P09 源第九窗](a06-p09-ninth-location.md#evidence)全文回读后，与[签名账](checklist-001.md#a06-task)、[动态](../../reviews/m01-av/index.md#m10-a06-p09-next)一次同步：+0 定位／+0 有限静态 Reviewed。累计 A06 **28／0**，M10 **196／168**。原待证与正式门不动，四格 `NotRun`，`Stage3=GlobalLocked`。

[P10 源第十窗](a06-p10-tenth-location.md#evidence)全文回读后，与[签名账](checklist-001.md#a06-task)、[动态](../../reviews/m01-av/index.md#m10-a06-p10-next)一次同步：+1 定位／+0 有限静态 Reviewed。累计 A06 **29／0**，M10 **197／168**。原待证与正式门不动，四格 `NotRun`，`Stage3=GlobalLocked`。

[P11 源第十一窗](a06-p11-shader-location.md#evidence)全文回读后，与[签名账](checklist-001.md#a06-task)、[动态](../../reviews/m01-av/index.md#m10-a06-p11-next)一次同步：+1 定位／+0 有限静态 Reviewed。累计 A06 **30／0**，M10 **198／168**；原待证、正式门及执行状态不变。

[P12 源尾](a06-p12-source-tail.md#evidence)全文回读后，与[签名账](checklist-001.md#a06-task)、[动态](../../reviews/m01-av/index.md#m10-a06-p12-next)一次同步：+5 定位／+0 有限静态 Reviewed。累计 A06 **35／0**，M10 **203／168**；显式源定义已盘至 EOF，不结清支持/配置或正式方法分母。

[P13 shader pass](a06-p13-shader-pass.md#evidence)全文回读后，与[签名账](checklist-001.md#a06-task)、[动态](../../reviews/m01-av/index.md#m10-a06-p13-next)一次同步：+0 定位／+4 有限静态 Reviewed。累计 A06 **35／4**，M10 **203／172**；[A06-NE01](a06-p13-shader-pass.md#a06-ne01)及原待证保留，正式门不动。

[P14 CPU 光照贡献](a06-p14-cpu-light.md#evidence)全文回读后，与[签名账](checklist-001.md#a06-task)、[动态](../../reviews/m01-av/index.md#m10-a06-p14-next)一次同步：+0 定位／+2 有限静态 Reviewed。累计 A06 **35／6**，M10 **203／174**；[A06-NE02](a06-p14-cpu-light.md#a06-ne02)及原待证保留，正式门不动。

[P15 材质色与高光参数](a06-p15-material.md#evidence)全文回读后，与[签名账](checklist-001.md#a06-task)、[动态](../../reviews/m01-av/index.md#m10-a06-p15-next)一次同步：+0 定位／+6 有限静态 Reviewed。累计 A06 **35／12**，M10 **203／180**；[A06-NE03](a06-p15-material.md#a06-ne03)及原待证保留，正式门不动。

[P16 灯集合登记与计数](a06-p16-light-registration.md#evidence)全文回读后，与[签名账](checklist-001.md#a06-task)、[动态](../../reviews/m01-av/index.md#m10-a06-p16-next)一次同步：+0 定位／+9 有限静态 Reviewed。累计 A06 **35／21**，M10 **203／189**；[A06-NE04](a06-p16-light-registration.md#a06-ne04)及原待证保留，正式门不动。

[P17 对象/灯集合寿命与复制](a06-p17-light-lifetime.md#evidence)全文回读后，与[签名账](checklist-001.md#a06-task)、[动态](../../reviews/m01-av/index.md#m10-a06-p17-next)一次同步：+0 定位／+4 有限静态 Reviewed。累计 A06 **35／25**，M10 **203／193**；[A06-NE05](a06-p17-light-lifetime.md#a06-ne05)及原待证保留，正式门不动。

[P18 光照计算启停与空间状态](a06-p18-light-space.md#evidence)全文回读后，与[签名账](checklist-001.md#a06-task)、[动态](../../reviews/m01-av/index.md#m10-a06-p18-next)一次同步：+0 定位／+7 有限静态 Reviewed。累计 A06 **35／32**，M10 **203／200**；[A06-NE06](a06-p18-light-space.md#a06-ne06)及原待证保留，正式门不动。

[P19 RGB 自由函数](a06-p19-rgb-helpers.md#evidence)全文回读后，与[签名账](checklist-001.md#a06-task)、[动态](../../reviews/m01-av/index.md#m10-a06-p19-next)一次同步：+0 定位／+3 有限静态 Reviewed。累计 A06 **35／35**，M10 **203／203**；[A06-NE07](a06-p19-rgb-helpers.md#a06-ne07)及原待证保留，正式门不动。

[P20 两文件共享支持](a06-p20-shared-support.md#evidence)全文回读后，与[签名账](checklist-001.md#a06-task)、[动态](../../reviews/m01-av/index.md#m10-a06-p20-next)一次同步：+0／+0，A06 **35／35**，M10 **203／203**；[A06-NE08](a06-p20-shared-support.md#a06-ne08)及原待证保留，正式门不动。

[P21 有限显式键双向对账](a06-p21-reconciliation.md#evidence)全文回读后，与[签名账](checklist-001.md#a06-task)、[动态](../../reviews/m01-av/index.md#m10-a06-p21-next)一次同步：+0／+0，A06 **35／35**，M10 **203／203**。有限集合无遗漏或重复；A06 `PendingExpansion`、原待证及正式门不变。

<a id="a06-closeout"></a>
[A06 静态收口](a06-lightdata-static-closure.md)结转 +6／+6，A06 **41／41**，本轮至 A06 的 M10 有限账 **643／643**（637＋6）。[差集](static-open-difference.md#closeout-delta)扣减两原键；正式门不动。[A06 模块核验](module-verification-a03-a11.md#a06-verification)单独结转，不改有限总账。

<a id="a07-local"></a>

## A07 有限静态权威账

[P01 源／头首窗](a07-p01-first-location.md#evidence)全文回读后，与[签名账](checklist-001.md#a07-task)、[动态](../../reviews/m01-av/index.md#m10-a07-p01-next)一次同步：+2 定位／+0 有限静态 Reviewed，A07 **2／0**，M10 **205／203**。原待证、正式门及执行状态不变。

[P02 源／头第二窗](a07-p02-second-location.md#evidence)全文回读后，与[签名账](checklist-001.md#a07-task)、[动态](../../reviews/m01-av/index.md#m10-a07-p02-next)一次同步：+6 定位／+0 有限静态 Reviewed，A07 **8／0**，M10 **211／203**。原待证、正式门及执行状态不变。

[P03 源／头第三窗](a07-p03-third-location.md#evidence)全文回读后，与[签名账](checklist-001.md#a07-task)、[动态](../../reviews/m01-av/index.md#m10-a07-p03-next)一次同步：+4 定位／+0 有限静态 Reviewed，A07 **12／0**，M10 **215／203**。原待证、正式门及执行状态不变。

[P04 源第四窗／头尾](a07-p04-fourth-location.md#evidence)全文回读后，与[签名账](checklist-001.md#a07-task)、[动态](../../reviews/m01-av/index.md#m10-a07-p04-next)一次同步：+1 定位／+0 有限静态 Reviewed，A07 **13／0**，M10 **216／203**。头至 EOF，原待证、正式门及执行状态不变。

[P05 源第五窗](a07-p05-fifth-location.md#evidence)全文回读后，与[签名账](checklist-001.md#a07-task)、[动态](../../reviews/m01-av/index.md#m10-a07-p05-next)一次同步：+3 定位／+0 有限静态 Reviewed，A07 **16／0**，M10 **219／203**。原待证、正式门及执行状态不变。

[P06 源第六窗](a07-p06-sixth-location.md#evidence)全文回读后，与[签名账](checklist-001.md#a07-task)、[动态](../../reviews/m01-av/index.md#m10-a07-p06-next)一次同步：+2 定位／+0 有限静态 Reviewed，A07 **18／0**，M10 **221／203**。原待证、正式门及执行状态不变。

[P07 源尾](a07-p07-source-tail.md#evidence)全文回读后，与[签名账](checklist-001.md#a07-task)、[动态](../../reviews/m01-av/index.md#m10-a07-p07-next)一次同步：+3 定位／+0 有限静态 Reviewed，A07 **21／0**（源 15、头 6），M10 **224／203**。两文件盘至 EOF，原待证、正式门及执行状态不变。

[P08 五个显式构造](a07-p08-constructors.md#evidence)全文回读后，与[签名账](checklist-001.md#a07-task)、[动态](../../reviews/m01-av/index.md#m10-a07-p08-next)一次同步：+0 定位／+5 有限静态 Reviewed，A07 **21／5**，M10 **224／208**。[A07-NE01](a07-p08-constructors.md#a07-ne01)及原待证保留，正式门不变。

[P09 四个属性设置](a07-p09-setters.md#evidence)全文回读后，与[签名账](checklist-001.md#a07-task)、[动态](../../reviews/m01-av/index.md#m10-a07-p09-next)一次同步：+0 定位／+4 有限静态 Reviewed，A07 **21／9**，M10 **224／212**。[A07-NE02](a07-p09-setters.md#a07-ne02)及原待证保留，正式门不变。

[P10 四个空间变换](a07-p10-transforms.md#evidence)全文回读后，与[签名账](checklist-001.md#a07-task)、[动态](../../reviews/m01-av/index.md#m10-a07-p10-next)一次同步：+0 定位／+4 有限静态 Reviewed，A07 **21／13**，M10 **224／216**。[A07-NE03](a07-p10-transforms.md#a07-ne03)及原待证保留，正式门不变。

[P11 四个 shader 上传入口](a07-p11-shader-upload.md#evidence)全文回读后，与[签名账](checklist-001.md#a07-task)、[动态](../../reviews/m01-av/index.md#m10-a07-p11-next)一次同步：+0 定位／+4 有限静态 Reviewed，A07 **21／17**，M10 **224／220**。[A07-NE04](a07-p11-shader-upload.md#a07-ne04)及原待证保留，正式门不变。

[P12 灯因子与类型查询](a07-p12-light-queries.md#evidence)全文回读后，与[签名账](checklist-001.md#a07-task)、[动态](../../reviews/m01-av/index.md#m10-a07-p12-next)一次同步：+0 定位／+4 有限静态 Reviewed，A07 **21／21**，M10 **224／224**。[A07-NE05](a07-p12-light-queries.md#a07-ne05)及原待证保留，正式门不变。

[P13 两文件共享支持](a07-p13-shared-support.md#evidence)全文回读后，与[签名账](checklist-001.md#a07-task)、[动态](../../reviews/m01-av/index.md#m10-a07-p13-next)一次同步：+0／+0，A07 **21／21**，M10 **224／224**。[A07-NE06](a07-p13-shared-support.md#a07-ne06)及原待证保留，正式门不变。

[P14 有限显式键双向对账](a07-p14-reconciliation.md#evidence)全文回读后，与[签名账](checklist-001.md#a07-task)、[动态](../../reviews/m01-av/index.md#m10-a07-p14-next)一次同步：+0／+0，A07 **21／21**，M10 **224／224**。有限集合无遗漏或重复，`PendingExpansion`、原待证及正式门不变。

<a id="a07-closeout"></a>
[A07 静态收口](a07-lights-static-closure.md)结转 +24／+24，A07 **45／45**，本轮至 A07 的 M10 有限账 **637／637**（613＋24）。[差集](static-open-difference.md#closeout-delta)扣减两原键；正式门不动。[A07 模块核验](module-verification-a03-a11.md#a07-verification)单独结转，不改有限总账。

<a id="a08-local"></a>
## A08 网格对象：有限局部账

[P01 首窗](a08-mesh3d.md#p01)全文回读后，与[签名账](checklist-001.md#a08-task)、[动态](../../reviews/m01-av/index.md#m10-a08-p01-next)一次同步：+0 定位／+0 有限静态 Reviewed；基线 A08 **0／0**，M10 **224／224**（定位／有限静态 Reviewed）。A07 原待证不迁移。A08 `PendingExpansion`、正式分母 `Unknown / MethodInventoryIncomplete`、组／模块／全局门不动；原生 x86、原生 x64、托管 x86、托管 x64 均 `NotRun`；`Stage3=GlobalLocked`。

[P02 源／头续窗](a08-mesh3d.md#p02)全文回读后，与[签名账](checklist-001.md#a08-task)、[动态](../../reviews/m01-av/index.md#m10-a08-p02-next)一次同步：+14 定位／+0 有限静态 Reviewed；A08 **14／0**，M10 **238／224**，正式状态同上。

[P03 源中段](a08-mesh3d.md#p03)全文回读后，与[签名账](checklist-001.md#a08-task)、[动态](../../reviews/m01-av/index.md#m10-a08-p03-next)一次同步：+5 定位／+0 有限静态 Reviewed；A08 **19／0**，M10 **243／224**，含一个独立登记的嵌套体；正式状态同上。

[P04 源尾](a08-mesh3d.md#p04)全文回读后，与[签名账](checklist-001.md#a08-task)、[动态](../../reviews/m01-av/index.md#m10-a08-p04-next)一次同步：+10 定位／+0 有限静态 Reviewed；A08 **29／0**，M10 **253／224**。源和头到 EOF；不以显式盘点替代支持/配置完整性门，正式状态同上。

[P05 构析与创建](a08-mesh3d.md#p05)全文回读后，与[签名账](checklist-001.md#a08-task)、[动态](../../reviews/m01-av/index.md#m10-a08-p05-next)一次同步：+0／+3，A08 **29／3**，M10 **253／227**。[A08-NE01](a08-mesh3d.md#a08-ne01) 留 A08 待证，正式状态同上。

[P06 几何借用视图](a08-mesh3d.md#p06)全文回读后，与[签名账](checklist-001.md#a08-task)、[动态](../../reviews/m01-av/index.md#m10-a08-p06-next)一次同步：+0／+5，A08 **29／8**，M10 **253／232**。[A08-NE02](a08-mesh3d.md#a08-ne02) 留 A08，正式状态同上。

[P07 颜色、计数与失效](a08-mesh3d.md#p07)全文回读后一次同步[签名账](checklist-001.md#a08-task)、[动态](../../reviews/m01-av/index.md#m10-a08-p07-next)：+0／+4，A08 **29／12**，M10 **253／236**；[A08-NE03](a08-mesh3d.md#a08-ne03) 留 A08，正式状态同上。

[P08 位置、法线与索引写入](a08-mesh3d.md#p08)全文回读后一次同步[签名账](checklist-001.md#a08-task)、[动态](../../reviews/m01-av/index.md#m10-a08-p08-next)：+0／+4，A08 **29／16**，M10 **253／240**；[A08-NE04](a08-mesh3d.md#a08-ne04) 留 A08，正式状态同上。

[P09 UV 写入与克隆](a08-mesh3d.md#p09)全文回读后一次同步[签名账](checklist-001.md#a08-task)、[动态](../../reviews/m01-av/index.md#m10-a08-p09-next)：+0／+3，A08 **29／19**，M10 **253／243**；[A08-NE05](a08-mesh3d.md#a08-ne05) 留 A08，正式状态同上。

[P10 通知与边界](a08-mesh3d.md#p10)全文回读后一次同步[签名账](checklist-001.md#a08-task)、[动态](../../reviews/m01-av/index.md#m10-a08-p10-next)：+0／+5，A08 **29／24**，M10 **253／248**；[A08-NE06](a08-mesh3d.md#a08-ne06) 留 A08，正式状态同上。

[P11 法线批处理与光照](a08-mesh3d.md#p11)全文回读后一次同步[签名账](checklist-001.md#a08-task)、[动态](../../reviews/m01-av/index.md#m10-a08-p11-next)：+0／+3，A08 **29／27**，M10 **253／251**；[A08-NE07](a08-mesh3d.md#a08-ne07) 留 A08，正式状态同上。

[P12 面法线](a08-mesh3d.md#p12)全文回读后一次同步[签名账](checklist-001.md#a08-task)、[动态](../../reviews/m01-av/index.md#m10-a08-p12-next)：+0／+1，A08 **29／28**，M10 **253／252**；[A08-NE08](a08-mesh3d.md#a08-ne08) 留 A08，正式状态同上。

[P13 网格接口查询](a08-mesh3d.md#p13)全文回读后一次同步[签名账](checklist-001.md#a08-task)、[动态](../../reviews/m01-av/index.md#m10-a08-p13-next)：+0／+1，A08 **29／29**，M10 **253／253**；[A08-NE09](a08-mesh3d.md#a08-ne09) 留 A08，正式状态同上。

[P14 共享支持](a08-mesh3d.md#p14)全文回读后一次同步[签名账](checklist-001.md#a08-task)、[动态](../../reviews/m01-av/index.md#m10-a08-p14-next)：+0／+0，A08 **29／29**，M10 **253／253**；九个宏入口线索留 [A08-NE10](a08-mesh3d.md#a08-ne10)，正式状态同上。

[P15 有限双向对账](a08-mesh3d.md#p15)全文回读后一次同步[签名账](checklist-001.md#a08-task)、[动态](../../reviews/m01-av/index.md#m10-a08-p15-next)：+0／+0，A08 **29／29**，M10 **253／253**；两向差集、重复及缺审查链接均为零。原待证及正式状态不变。

<a id="a08-closeout"></a>
[A08 静态收口](a08-mesh3d-static-closure.md)结转 +9／+9，A08 **38／38**，本轮至 A08 的 M10 有限账 **613／613**（604＋9）。[差集](static-open-difference.md#closeout-delta)扣减两原键；正式门保持未勾。[A08 模块核验](module-verification-a03-a11.md#a08-verification)单独结转。

<a id="a09-local"></a>
## A09 渲染状态：有限局部账

[P01 源／头首窗](a09-renderstate.md#p01)全文回读后一次同步[签名账](checklist-001.md#a09-task)、[动态](../../reviews/m01-av/index.md#m10-a09-p01-next)：+5 定位／+0 有限静态 Reviewed，A09 **5／0**，M10 **258／253**。原待证不迁移，A09 `PendingExpansion`、正式分母 `Unknown / MethodInventoryIncomplete`、正式门未勾，四格 `NotRun`，`Stage3=GlobalLocked`。

[P02 源／头尾窗](a09-renderstate.md#p02)全文回读后一次同步[签名账](checklist-001.md#a09-task)、[动态](../../reviews/m01-av/index.md#m10-a09-p02-next)：+5／+0，A09 **10／0**，M10 **263／253**。两文件读到 EOF，宏、生产配置及正式门未结清。

[P03 内部状态默认值](a09-renderstate.md#p03)全文回读后一次同步[签名账](checklist-001.md#a09-task)、[动态](../../reviews/m01-av/index.md#m10-a09-p03-next)：+0／+1，A09 **10／1**，M10 **263／254**；[A09-NE01](a09-renderstate.md#a09-ne01) 留 A09 待证，正式状态同上。

[P04 外层构析与创建](a09-renderstate.md#p04)全文回读后一次同步[签名账](checklist-001.md#a09-task)、[动态](../../reviews/m01-av/index.md#m10-a09-p04-next)：+0／+3，A09 **10／4**，M10 **263／257**；[A09-NE02](a09-renderstate.md#a09-ne02) 待证，正式状态同上。

[P05 四个状态设置](a09-renderstate.md#p05)全文回读后一次同步[签名账](checklist-001.md#a09-task)、[动态](../../reviews/m01-av/index.md#m10-a09-p05-next)：+0／+4，A09 **10／8**，M10 **263／261**；[A09-NE03](a09-renderstate.md#a09-ne03) 待证，正式状态同上。

[P06 内部取值与接口查询](a09-renderstate.md#p06)全文回读后一次同步[签名账](checklist-001.md#a09-task)、[动态](../../reviews/m01-av/index.md#m10-a09-p06-next)：+0／+2，A09 **10／10**，M10 **263／263**；[A09-NE04](a09-renderstate.md#a09-ne04) 待证，正式状态同上。

[P07 共享支持](a09-renderstate.md#p07)全文回读后一次同步[签名账](checklist-001.md#a09-task)、[动态](../../reviews/m01-av/index.md#m10-a09-p07-next)：+0／+0，A09 **10／10**，M10 **263／263**；9 个宏体线索不入显式计数，[A09-NE05](a09-renderstate.md#a09-ne05) 待证，正式状态同上。

[P08 有限双向对账](a09-renderstate.md#p08)全文回读后一次同步[签名账](checklist-001.md#a09-task)、[动态](../../reviews/m01-av/index.md#m10-a09-p08-next)：+0／+0，A09 **10／10**，M10 **263／263**；双向差集、重复及缺审查回链均为零。A09-NE01–05 及正式状态不变。

<a id="a09-closeout"></a>
[A09 静态收口](a09-renderstate-static-closure.md)结转 +9／+9，A09 **19／19**，本轮至 A09 的 M10 有限账 **604／604**（595＋9）。两原键静态闭合；[差集](static-open-difference.md#closeout-delta)扣减；正式验收不变。[A09 模块核验](module-verification-a03-a11.md#a09-verification)单独结转。

<a id="a10-local"></a>
## A10 着色器：有限局部账

[P01 源／头首窗](a10-shader.md#p01)全文回读后一次同步[签名账](checklist-001.md#a10-task)、[动态](../../reviews/m01-av/index.md#m10-a10-p01-next)：+4 定位／+0 有限静态 Reviewed，A10 **4／0**，M10 **267／263**。A10 `PendingExpansion`，正式分母 `Unknown / MethodInventoryIncomplete`，正式门未勾，四格 `NotRun`，`Stage3=GlobalLocked`；A09 待证留原处。

[P02 源／头续窗](a10-shader.md#p02)全文回读后一次同步[签名账](checklist-001.md#a10-task)、[动态](../../reviews/m01-av/index.md#m10-a10-p02-next)：+6／+0，A10 **10／0**，M10 **273／263**；正式状态同上。

[P03 源第三窗／头尾窗](a10-shader.md#p03)全文回读后一次同步[签名账](checklist-001.md#a10-task)、[动态](../../reviews/m01-av/index.md#m10-a10-p03-next)：+7／+0，A10 **17／0**，M10 **280／263**；正式状态同上。

[P04 源第四窗](a10-shader.md#p04)全文回读后一次同步[签名账](checklist-001.md#a10-task)、[动态](../../reviews/m01-av/index.md#m10-a10-p04-next)：+2／+0，A10 **19／0**，M10 **282／263**；正式状态同上。

[P05 源第五窗](a10-shader.md#p05)全文回读后一次同步[签名账](checklist-001.md#a10-task)、[动态](../../reviews/m01-av/index.md#m10-a10-p05-next)：+3／+0，A10 **22／0**，M10 **285／263**；正式状态同上。

[P06 源尾窗](a10-shader.md#p06)全文回读后一次同步[签名账](checklist-001.md#a10-task)、[动态](../../reviews/m01-av/index.md#m10-a10-p06-next)：+3／+0，A10 **25／0**，M10 **288／263**；两物理文件已盘点至 EOF，正式状态同上。

[P07 基类与刷着色器构析](a10-shader.md#p07)全文回读后一次同步[签名账](checklist-001.md#a10-task)、[动态](../../reviews/m01-av/index.md#m10-a10-p07-next)：+0／+4，A10 **25／4**，M10 **288／267**；[A10-NE01](a10-shader.md#a10-ne01) 待证，正式状态同上。

[P08 表面源读取与设置](a10-shader.md#p08)全文回读后一次同步[签名账](checklist-001.md#a10-task)、[动态](../../reviews/m01-av/index.md#m10-a10-p08-next)：+0／+2，A10 **25／6**，M10 **288／269**；[A10-NE02](a10-shader.md#a10-ne02) 待证，正式状态同上。

[P09 刷实现转发](a10-shader.md#p09)全文回读后同步[签名账](checklist-001.md#a10-task)、[动态](../../reviews/m01-av/index.md#m10-a10-p09-next)：+0／+3，A10 **25／9**，M10 **288／272**；[A10-NE03](a10-shader.md#a10-ne03) 待证，正式状态不变。

[P10 派生构造与镜面幂设置](a10-shader.md#p10)全文回读后同步[签名账](checklist-001.md#a10-task)、[动态](../../reviews/m01-av/index.md#m10-a10-p10-next)：+0／+4，A10 **25／13**，M10 **288／276**；[A10-NE04](a10-shader.md#a10-ne04) 待证，正式状态不变。

[P11 三个创建入口](a10-shader.md#p11)全文回读后同步[签名账](checklist-001.md#a10-task)、[动态](../../reviews/m01-av/index.md#m10-a10-p11-next)：+0／+3，A10 **25／16**，M10 **288／279**；[A10-NE05](a10-shader.md#a10-ne05) 待证，正式状态不变。

[P12 三个接口查找](a10-shader.md#p12)全文回读后同步[签名账](checklist-001.md#a10-task)、[动态](../../reviews/m01-av/index.md#m10-a10-p12-next)：+0／+3，A10 **25／19**，M10 **288／282**；[A10-NE06](a10-shader.md#a10-ne06) 待证，正式状态不变。

[P13 三个类型判别](a10-shader.md#p13)全文回读后同步[签名账](checklist-001.md#a10-task)、[动态](../../reviews/m01-av/index.md#m10-a10-p13-next)：+0／+3，A10 **25／22**，M10 **288／285**；[A10-NE07](a10-shader.md#a10-ne07) 待证，正式状态不变。

[P14 三个 GetClass](a10-shader.md#p14)全文回读后同步[签名账](checklist-001.md#a10-task)、[动态](../../reviews/m01-av/index.md#m10-a10-p14-next)：+0／+3，A10 **25／25**，M10 **288／288**；[A10-NE08](a10-shader.md#a10-ne08) 待证，正式状态不变。

[P15 共享支持与有限双向对账](a10-shader.md#p15)全文回读后一次同步[签名账](checklist-001.md#a10-task)、[动态](../../reviews/m01-av/index.md#m10-a10-p15-next)：+0／+0，A10 **25／25**、M10 **288／288**。两物理键、25 个显式签名；双向差集、重复和缺审查回链均为零。宏体只作线索；A10-NE01–09 与正式状态保留。

<a id="a10-macro-closeout"></a>
[A10 静态职责](a10-shader-static-closure.md)全文回读后一次结转：+33 定位／+33 静态 Reviewed，A10 **58／58**，M10 当前有限账 **595／595**（562＋33）；完整分母仍未知。两原键静态闭合，[差集](static-open-difference.md#closeout-delta)扣减，A10-NE01–09 未关闭。[A10 模块核验](module-verification-a03-a11.md#a10-verification)单独结转。

<a id="a11-local"></a>
## A11 API 工具：有限局部账

[P01 工具源／头首窗](a11-utils.md#p01)全文回读后一次同步[签名账](checklist-001.md#a11-task)、[动态](../../reviews/m01-av/index.md#m10-a11-p01-next)：+0／+0，A11 **0／0**，M10 **288／288**；A11a:36 跨窗，A11b 声明不计。A11 `PendingExpansion`，正式分母 `Unknown / MethodInventoryIncomplete`，正式门未勾，四格 `NotRun`，`Stage3=GlobalLocked`。

[P02 工具源尾窗](a11-utils.md#p02)全文回读后一次同步[签名账](checklist-001.md#a11-task)、[动态](../../reviews/m01-av/index.md#m10-a11-p02-next)：+1／+0，A11 **1／0**，M10 **289／288**；两物理窗均到 EOF，正式状态不变。

[P03 初始化参数校验](a11-utils.md#p03)全文回读后一次同步[签名账](checklist-001.md#a11-task)、[动态](../../reviews/m01-av/index.md#m10-a11-p03-next)：+0／+1，A11 **1／1**，M10 **289／289**；[A11-NE01](a11-utils.md#a11-ne01) 待证，正式状态不变。

[P04 支持处置与有限双向对账](a11-utils.md#p04)全文回读后一次同步[签名账](checklist-001.md#a11-task)、[动态](../../reviews/m01-av/index.md#m10-a11-p04-next)：+0／+0，A11 **1／1**，M10 **289／289**；两个物理键，双向差集、重复与缺审查回链均为零。A11-NE01 与正式状态保留。

[A11 完整静态职责](a11-api-utils-static-closure.md)结转 [原账](checklist-001.md#a11-task)、[差集](static-open-difference.md#closeout-delta)与[动态](../../reviews/m01-av/index.md#m10-a11-closeout-next)：两原键闭合，方法 +0／+0；候选入口静态差异与 A11-NE01 正式递延分列。[A11 模块核验](module-verification-a03-a11.md#a11-verification)单独结转。

<a id="a12-local"></a>
## A12 API PCH：有限局部账

[P01 PCH 源／头首窗](a12-pch.md#p01)全文回读后一次同步[签名账](checklist-001.md#a12-task)、[动态](../../reviews/m01-av/index.md#m10-a12-p01-next)：+0／+0，A12 **0／0**，M10 **289／289**。A12 `PendingExpansion`，正式分母 `Unknown / MethodInventoryIncomplete`，正式门未勾，四格 `NotRun`，`Stage3=GlobalLocked`。

[P02 PCH 头尾窗](a12-pch.md#p02)全文回读后一次同步[签名账](checklist-001.md#a12-task)、[动态](../../reviews/m01-av/index.md#m10-a12-p02-next)：+0／+0，A12 **0／0**，M10 **289／289**，正式状态不变。

[P03 PCH 支持与有限双向对账](a12-pch.md#p03)全文回读后一次同步[签名账](checklist-001.md#a12-task)、[动态](../../reviews/m01-av/index.md#m10-a12-p03-next)：+0／+0，A12 **0／0**，M10 **289／289**。两个物理键均有支持处置；有限差集、重复和缺审查回链均为零。[A12-NE01](a12-pch.md#a12-ne01) 待证，正式状态不变。

[A12 完整静态收口](a12-pch-static-closure.md)全文回读并一次同步[原账](checklist-001.md#a12-task)与[动态](../../reviews/m01-av/index.md#m10-a12-closeout-next)。两既有物理键不重计，A12 **0／0**、M10 当前 **562／562**；静态父项勾选，[差集扣减](static-open-difference.md#closeout-delta)仅作用于静态覆盖。A12-NE01 正式 `NeedsEvidence`，正式父门未勾，四格 `NotRun`，`Stage3=GlobalLocked`。[A12 模块核验](module-verification-a03-a11.md#a12-verification)单独结转。

**组合模块核验：** [A13–A16、D01–D07](module-verification-a13-d07.md)全文回读后一并结转：11 组／12 文件、74 个既有签名；组级待证回链不等于逐包问题清零，不改各正式门或有限方法总账。

<a id="a13-local"></a>
## A13 API 项目：有限局部账

[P01 项目文本盘点](a13-project.md#p01)全文回读后一次同步[签名账](checklist-001.md#a13-task)、[动态](../../reviews/m01-av/index.md#m10-a13-p01-next)：+0／+0，A13 **0／0**，M10 **289／289**。1 个 B 类物理键到 EOF；有效配置未核，A13 `PendingExpansion`，正式分母 `Unknown / MethodInventoryIncomplete`，正式门未勾，四格 `NotRun`，`Stage3=GlobalLocked`。

[P02 项目支持与有限双向对账](a13-project.md#p02)全文回读后一次同步[签名账](checklist-001.md#a13-task)、[动态](../../reviews/m01-av/index.md#m10-a13-p02-next)：+0／+0，A13 **0／0**，M10 **289／289**。单一支持键双向差集和重复均为零；[A13-NE01](a13-project.md#a13-ne01) 待证，正式状态不变。

[A13 完整静态收口](a13-api-project-static-closure.md#a13-disposition)全文回读后一次结转：1 原键，A13 **0／0**，M10 **562／562**。静态父项已勾；A13-NE01 正式 `NeedsEvidence`；见[差集](static-open-difference.md#closeout-delta)和[动态](../../reviews/m01-av/index.md#m10-a13-closeout-next)。

<a id="a14-local"></a>
## A14 API 聚合头：有限局部账

[P01 直接包含与局部可见性盘点](a14-include.md#p01)全文回读后一次同步[签名账](checklist-001.md#a14-task)、[动态](../../reviews/m01-av/index.md#m10-a14-p01-next)：+0／+0，A14 **0／0**，M10 **289／289**。一个物理键已读完；A14 `PendingExpansion`，正式分母 `Unknown / MethodInventoryIncomplete`，正式门未勾，四格 `NotRun`，`Stage3=GlobalLocked`。

[P02 聚合头支持与有限双向对账](a14-include.md#p02)全文回读后一次同步[签名账](checklist-001.md#a14-task)、[动态](../../reviews/m01-av/index.md#m10-a14-p02-next)：+0／+0，A14 **0／0**，M10 **289／289**。单一支持键双向差集和重复均为零；[A14-NE01](a14-include.md#a14-ne01) 待证，正式状态不变。

[A14 完整静态收口](a14-api-include-static-closure.md#a14-disposition)全文回读后一次结转：1 原键，A14 **0／0**，M10 **562／562**。静态父项已勾；A14-NE01 正式 `NeedsEvidence`；见[差集](static-open-difference.md#closeout-delta)和[动态](../../reviews/m01-av/index.md#m10-a14-closeout-next)。

<a id="a15-local"></a>
## A15 API 渲染上下文：有限局部账

[P01 头首窗](a15-rendercontext.md#p01)全文回读后一次同步[签名账](checklist-001.md#a15-task)、[动态](../../reviews/m01-av/index.md#m10-a15-p01-next)：+0／+0，A15 **0／0**，M10 **289／289**。仅覆盖 :1–80；A15 `PendingExpansion`，正式分母 `Unknown / MethodInventoryIncomplete`，正式门未勾，四格 `NotRun`，`Stage3=GlobalLocked`。

[P02 头第二窗](a15-rendercontext.md#p02)全文回读后一次同步[签名账](checklist-001.md#a15-task)、[动态](../../reviews/m01-av/index.md#m10-a15-p02-next)：+2／+0，A15 **2／0**，M10 **291／289**。构析两键仅盘点，正式状态不变。

[P03 头第三窗](a15-rendercontext.md#p03)全文回读后一次同步[签名账](checklist-001.md#a15-task)、[动态](../../reviews/m01-av/index.md#m10-a15-p03-next)：+4／+0，A15 **6／0**，M10 **295／289**。`:236` 跨窗未入账，正式状态不变。

[P04 头尾窗](a15-rendercontext.md#p04)全文回读后一次同步[签名账](checklist-001.md#a15-task)、[动态](../../reviews/m01-av/index.md#m10-a15-p04-next)：+1／+0，A15 **7／0**，M10 **296／289**。`:236` 闭合且只计一次，A15 已读到 EOF，正式状态不变。

[P05 构析与采样坐标空间](a15-rendercontext.md#p05)全文回读后一次同步[签名账](checklist-001.md#a15-task)、[动态](../../reviews/m01-av/index.md#m10-a15-p05-next)：+0／+3，A15 **7／3**，M10 **296／292**。[A15-NE01](a15-rendercontext.md#a15-ne01) 待证，正式状态不变。

[P06 显示设置与 DPI 访问器](a15-rendercontext.md#p06)全文回读后一次同步[签名账](checklist-001.md#a15-task)、[动态](../../reviews/m01-av/index.md#m10-a15-p06-next)：+0／+4，A15 **7／7**，M10 **296／296**。[A15-NE02](a15-rendercontext.md#a15-ne02) 与 A15-NE01 待证，正式状态不变。

[P07 头支持与有限双向对账](a15-rendercontext.md#p07)全文回读后一次同步[签名账](checklist-001.md#a15-task)、[动态](../../reviews/m01-av/index.md#m10-a15-p07-next)：+0／+0，A15 **7／7**，M10 **296／296**。一物理键及七条签名回链对账无差集、重复或缺链；两项待证保留，正式状态不变。

[A15 完整静态收口](a15-rendercontext-static-closure.md#a15-disposition)全文回读后一次结转：1 原键，A15 **7／7**，M10 **562／562**。静态父项已勾；A15-NE01／02 正式 `NeedsEvidence`；见[差集](static-open-difference.md#closeout-delta)和[动态](../../reviews/m01-av/index.md#m10-a15-closeout-next)。

<a id="a16-local"></a>
## A16 API 导出源：有限局部账

[P01 API 导出源首窗](a16-exports.md#p01)全文回读后一次同步[签名账](checklist-001.md#a16-task)、[动态](../../reviews/m01-av/index.md#m10-a16-p01-next)：+4／+0，A16 **4／0**，M10 **300／296**。`:77` 跨窗未入账；A16 `PendingExpansion`，正式分母 `Unknown / MethodInventoryIncomplete`，正式门未勾，四格 `NotRun`，`Stage3=GlobalLocked`。

[P02 API 导出源第二窗](a16-exports.md#p02)全文回读后一次同步[签名账](checklist-001.md#a16-task)、[动态](../../reviews/m01-av/index.md#m10-a16-p02-next)：+4／+0，A16 **8／0**，M10 **304／296**。`:77` 跨窗闭合且只计一次；正式状态不变。

[P03 API 导出源第三窗](a16-exports.md#p03)全文回读后一次同步[签名账](checklist-001.md#a16-task)、[动态](../../reviews/m01-av/index.md#m10-a16-p03-next)：+5／+0，A16 **13／0**、M10 **309／296**。读范围误解造成的阻塞解除；`:240` 跨窗未计，真实待证与正式门不动。

[P04 API 导出源第四窗](a16-exports.md#p04)全文回读后一次同步[签名账](checklist-001.md#a16-task)、[动态](../../reviews/m01-av/index.md#m10-a16-p04-next)：+7／+0，A16 **20／0**、M10 **316／296**。`:241` 跨窗闭合只计一次，`:317` 待下一窗。

[P05 API 导出源第五窗](a16-exports.md#p05)全文回读后一次同步[签名账](checklist-001.md#a16-task)、[动态](../../reviews/m01-av/index.md#m10-a16-p05-next)：+8／+0，A16 **28／0**、M10 **324／296**。`:317` 跨窗闭合只计一次，无新跨窗起点。

[P06 API 导出源第六窗](a16-exports.md#p06)全文回读后一次同步[签名账](checklist-001.md#a16-task)、[动态](../../reviews/m01-av/index.md#m10-a16-p06-next)：+4／+0，A16 **32／0**、M10 **328／296**。`:477` 跨窗未计；正式状态不变。

[P07 API 导出源第七窗](a16-exports.md#p07)全文回读后一次同步[签名账](checklist-001.md#a16-task)、[动态](../../reviews/m01-av/index.md#m10-a16-p07-next)：+2／+0，A16 **34／0**、M10 **330／296**。`:477` 跨窗闭合只计一次，`:531` 类型跨窗，回调指针字段不计方法。

[P08 API 导出源第八窗](a16-exports.md#p08)全文回读后一次同步[签名账](checklist-001.md#a16-task)、[动态](../../reviews/m01-av/index.md#m10-a16-p08-next)：+0／+0，A16 **34／0**、M10 **330／296**。`CStreamDescriptor` 闭合，`CManagedStreamWrapper` 跨窗；宏和 ABI 仍待核。

[P09 第九窗](a16-exports.md#p09)全文回读后一次同步[签名账](checklist-001.md#a16-task)、[动态](../../reviews/m01-av/index.md#m10-a16-p09-next)：+2／+0，A16 **36／0**、M10 **332／296**。构析声明与定义去重；`:717` 跨窗未计。

[P10 第十窗](a16-exports.md#p10)全文回读后一次同步[签名账](checklist-001.md#a16-task)、[动态](../../reviews/m01-av/index.md#m10-a16-p10-next)：+5／+0，A16 **41／0**、M10 **337／296**。`:717` 跨窗只计一次，`:789` 尚未计。

[P11 第十一窗](a16-exports.md#p11)全文回读后一次同步[签名账](checklist-001.md#a16-task)、[动态](../../reviews/m01-av/index.md#m10-a16-p11-next)：+9／+0，A16 **50／0**、M10 **346／296**。`:789` 跨窗只计一次，`:873` 尚未计。

[P12 第十二窗](a16-exports-tail.md#p12)全文回读后一次同步[签名账](checklist-001.md#a16-task)、[动态](../../reviews/m01-av/index.md#m10-a16-p12-next)：+4／+0，A16 **54／0**、M10 **350／296**。`:873` 跨窗只计一次，`:948` 尚未计。

[P13 尾窗](a16-exports-tail.md#p13)全文回读后一次同步[签名账](checklist-001.md#a16-task)、[动态](../../reviews/m01-av/index.md#m10-a16-p13-next)：+3／+0，A16 **57／0**、M10 **353／296**。`:948` 跨窗只计一次，A16 显式源码盘点至 EOF；宏、支持及 ABI 待证，正式门不动。

[P14 引用计数转发](a16-p14-refcount.md)全文回读后一次同步[签名账](checklist-001.md#a16-task)、[动态](../../reviews/m01-av/index.md#m10-a16-p14-next)：+0／+2，A16 **57／2**、M10 **353／298**；对象寿命及出口绑定待证，正式门不动。

[P15 接口查询](a16-p15-query.md)全文回读后一次同步[签名账](checklist-001.md#a16-task)、[动态](../../reviews/m01-av/index.md#m10-a16-p15-next)：+0／+1，A16 **57／3**、M10 **353／299**；对象身份与绑定待证，正式门不动。

[P14/P15 对象生产—消费差集](a16-p14-p15-com-object-delta.md)全文回读后一次同步[原账](checklist-001.md#a16-task)、[待证](module-issue-reconciliation-a16-d07.md#a16-issues)与[模块门](module-static-gate-residual.md)：补对象来源、接口身份、引用与释放边；两开放簇保留，方法 +0／+0，不重开组静态父项、不变更模块或正式门。

[P16 工厂位图目标创建](a16-p16-factory-target.md)全文回读后一次同步[签名账](checklist-001.md#a16-task)、[动态](../../reviews/m01-av/index.md#m10-a16-p16-next)：+0／+2，A16 **57／5**、M10 **353／301**；实际工厂、出参与所有权待证，正式门不动。

[P16 位图目标合同余差](a16-p16-bitmap-target-delta.md)已全文回读：数值、分支、失败写槽及目标所有权静态处置完成；原正式簇保留，方法 +0／+0，组、模块及正式门不变。

[P17 工厂媒体播放器创建](a16-p17-factory-media.md)全文回读后一次同步[签名账](checklist-001.md#a16-task)、[动态](../../reviews/m01-av/index.md#m10-a16-p17-next)：+0／+1，A16 **57／6**、M10 **353／302**；记录可见出参差别，调用影响待证，正式门不动。

[P17 工厂媒体合同余差](a16-p17-factory-media-delta.md)已全文回读：分派、失败读槽和直接引用已静态处置，原正式簇保留，方法 +0／+0，父门不变。

[P18 模块资源借用](a16-p18-load-resource.md)全文回读后一次同步[签名账](checklist-001.md#a16-task)、[动态](../../reviews/m01-av/index.md#m10-a16-p18-next)：+0／+1，A16 **57／7**、M10 **353／303**；宿主资源与借用寿命待证，正式门不动。

[P18 模块资源借用余差](a16-p18-load-resource-delta.md)已全文回读：宿主归属、失败消费及成功借用边界已静态处置；原正式簇保留，方法 +0／+0，父门不变。

[P19 位图目标取位图](a16-p19-get-bitmap.md)全文回读后一次同步[签名账](checklist-001.md#a16-task)、[动态](../../reviews/m01-av/index.md#m10-a16-p19-next)：+0／+1，A16 **57／8**、M10 **353／304**；WIC 身份与引用寿命待证，正式门不动。

[P20 位图目标清屏](a16-p20-clear.md)全文回读后一次同步[签名账](checklist-001.md#a16-task)、[动态](../../reviews/m01-av/index.md#m10-a16-p20-next)：+0／+1，A16 **57／9**、M10 **353／305**；FPU、裁剪与实际绑定待证，正式门不动。

[P19–P20 位图目标直接消费余差](a16-p19-p20-target-consumer-delta.md)全文回读后逐键结转：WIC 输出/引用与空裁剪清屏/x86 条件均静态处置，两个正式簇保留，方法 +0／+0，父门不变。

[P21 媒体打开、停止、关闭](a16-p21-media-lifecycle.md)全文回读后一次同步[签名账](checklist-001.md#a16-task)、[动态](../../reviews/m01-av/index.md#m10-a16-p21-next)：+0／+3，A16 **57／12**、M10 **353／308**；会话状态与绑定待证，正式门不动。

[P21 媒体生命周期直接合同](a16-p21-media-lifecycle-delta.md)已全文回读并逐键结转：调用、字符串、停止及普通关闭/终结边界已静态处置；正式簇保留，方法 +0／+0，父门不变。

[P22 媒体位置读写](a16-p22-media-position.md)全文回读后一次同步[签名账](checklist-001.md#a16-task)、[动态](../../reviews/m01-av/index.md#m10-a16-p22-next)：+0／+2，A16 **57／14**、M10 **353／310**；定位语义与绑定待证，正式门不动。

[P23 媒体速率、音量与平衡](a16-p23-media-double.md)全文回读后一次同步[签名账](checklist-001.md#a16-task)、[动态](../../reviews/m01-av/index.md#m10-a16-p23-next)：+0／+3，A16 **57／17**、M10 **353／313**；数值边界与实际绑定待证，正式门不动。

[P22–P23 数值合同余差](a16-p22-p23-media-numeric-delta.md)全文回读后逐键结转：位置单位、写槽、倍率与增益边界已静态处置；两个正式簇保留，方法 +0／+0，父门不变。

[P24 媒体布尔控制与查询](a16-p24-media-bool.md)全文回读后一次同步[签名账](checklist-001.md#a16-task)、[动态](../../reviews/m01-av/index.md#m10-a16-p24-next)：+0／+3，A16 **57／20**、M10 **353／316**；布尔写回与实际绑定待证，正式门不动。

[P25 媒体进度查询](a16-p25-media-progress.md)全文回读后一次同步[签名账](checklist-001.md#a16-task)、[动态](../../reviews/m01-av/index.md#m10-a16-p25-next)：+0／+2，A16 **57／22**、M10 **353／318**；进度值写回与实际绑定待证，正式门不动。

[P24–P25 交互与加载状态余差](a16-p24-p25-media-loading-delta.md)全文回读后结转五个原键：布尔声明与缓存、两个进度的生产及写回已静态处置；正式簇分列保留，方法 +0／+0，父门不动。

[P26 音视频存在查询](a16-p26-media-tracks.md)全文回读后一次同步[签名账](checklist-001.md#a16-task)、[动态](../../reviews/m01-av/index.md#m10-a16-p26-next)：+0／+2，A16 **57／24**、M10 **353／320**；轨道语义与实际绑定待证，正式门不动。

[P27 自然尺寸与媒体时长](a16-p27-media-metadata.md)全文回读后一次同步[签名账](checklist-001.md#a16-task)、[动态](../../reviews/m01-av/index.md#m10-a16-p27-next)：+0／+3，A16 **57／27**、M10 **353／323**；元数据语义与实际绑定待证，正式门不动。

[P26–P27 媒体能力及元数据余差](a16-p26-p27-media-metadata-delta.md)全文回读后结转五原键：布尔、尺寸、时长的直接写槽和消费者已核，两个正式簇保留，方法 +0／+0，父门不动。

[P28 媒体帧更新、关闭与退出通知](a16-p28-media-notify.md)全文回读后一次同步[签名账](checklist-001.md#a16-task)、[动态](../../reviews/m01-av/index.md#m10-a16-p28-next)：+0／+3，A16 **57／30**、M10 **353／326**；通知、排空与绑定待证，正式门不动。

[P28 直接通知余差](a16-p28-media-notification-delta.md)全文回读后结转：三原键的直接通知消费、退出及释放责任已核，正式簇留原组，方法 +0／+0，父门不动。

[P29 软件双缓冲位图创建](a16-p29-double-create.md)全文回读后一次同步[签名账](checklist-001.md#a16-task)、[动态](../../reviews/m01-av/index.md#m10-a16-p29-next)：+0／+1，A16 **57／31**、M10 **353／327**；格式、出参与绑定待证，正式门不动。

[P30 软件双缓冲位图取背缓冲](a16-p30-double-back.md)全文回读后一次同步[签名账](checklist-001.md#a16-task)、[动态](../../reviews/m01-av/index.md#m10-a16-p30-next)：+0／+1，A16 **57／32**、M10 **353／328**；大小口径、引用与绑定待证，正式门不动。

[P31 软件双缓冲位图添加脏矩形](a16-p31-double-dirty.md)全文回读后一次同步[签名账](checklist-001.md#a16-task)、[动态](../../reviews/m01-av/index.md#m10-a16-p31-next)：+0／+1，A16 **57／33**、M10 **353／329**；脏区消费与绑定待证，正式门不动。

[P32 软件双缓冲位图保护背缓冲](a16-p32-double-protect.md)全文回读后一次同步[签名账](checklist-001.md#a16-task)、[动态](../../reviews/m01-av/index.md#m10-a16-p32-next)：+0／+1，A16 **57／34**、M10 **353／330**；实际写保护与绑定待证，正式门不动。

[P29–P32 软件双缓冲直接合同](a16-p29-p32-double-buffer-delta.md)先落盘全文回读后结转四原键：格式和所有权、背缓冲访问、脏区到复制/完成以及写保护。原四正式簇保留，方法 +0／+0，父门不动。

[P33 流包装器构造与析构](a16-p33-stream-lifetime.md)全文回读后一次同步[签名账](checklist-001.md#a16-task)、[动态](../../reviews/m01-av/index.md#m10-a16-p33-next)：+0／+2，A16 **57／36**、M10 **353／332**；回调保活、布局与最后释放待证，正式门不动。

[P34 流包装器接口查找](a16-p34-stream-query.md)全文回读后一次同步[签名账](checklist-001.md#a16-task)、[动态](../../reviews/m01-av/index.md#m10-a16-p34-next)：+0／+1，A16 **57／37**、M10 **353／333**；接口身份与实际绑定待证，正式门不动。

[P35 流读、定位、状态与写](a16-p35-stream-io.md)全文回读后一次同步[签名账](checklist-001.md#a16-task)、[动态](../../reviews/m01-av/index.md#m10-a16-p35-next)：+0／+4，A16 **57／41**、M10 **353／337**；回调、出参与绑定待证，正式门不动。

[P36 流复制、设长、提交与回滚](a16-p36-stream-mutate.md)全文回读后一次同步[签名账](checklist-001.md#a16-task)、[动态](../../reviews/m01-av/index.md#m10-a16-p36-next)：+0／+4，A16 **57／45**、M10 **353／341**；实际数据与回调绑定待证，正式门不动。

[P37 流锁区、克隆与能力查询](a16-p37-stream-capabilities.md)全文回读后一次同步[签名账](checklist-001.md#a16-task)、[动态](../../reviews/m01-av/index.md#m10-a16-p37-next)：+0／+5，A16 **57／50**、M10 **353／346**；锁定、克隆及绑定待证，正式门不动。

[P38 创建描述符流与公开写出口](a16-p38-stream-exports.md)全文回读后一次同步[签名账](checklist-001.md#a16-task)、[动态](../../reviews/m01-av/index.md#m10-a16-p38-next)：+0／+2，A16 **57／52**、M10 **353／348**；错误合同、布局和绑定待证，正式门不动。

[P33–P38、P44 托管流桥直接合同](a16-p33-p38-p44-managed-stream-delta.md)全文回读后结转 18 显式及 3 内联原键：描述符、引用、各槽和两个出入口的直接静态差异；七原正式簇保留，方法 +0／+0。

[P39 事件代理创建](a16-p39-event-create.md)全文回读后一次同步[签名账](checklist-001.md#a16-task)、[动态](../../reviews/m01-av/index.md#m10-a16-p39-next)：+0／+1，A16 **57／53**、M10 **353／349**；回调保活、所有权与绑定待证，正式门不动。

[P39 事件代理生产、保活和释放](a16-p39-event-proxy-delta.md)全文回读后结转一原键：失败接管、调用者、引用及弱目标边已核；原正式簇保留，方法 +0／+0。

[P40 系统参数更新调度](a16-p40-system-update.md)全文回读后一次同步[签名账](checklist-001.md#a16-task)、[动态](../../reviews/m01-av/index.md#m10-a16-p40-next)：+0／+1，A16 **57／54**、M10 **353／350**；消费者与绑定待证，正式门不动。

[P40 显示集与策略直接消费者](a16-p40-display-policy-delta.md)全文回读后结转一原键：原显示集与候选代际的发布/消费差异，原正式簇保留，方法 +0／+0。

[P41 WIC 颜色上下文代理](a16-p41-wic-context.md)全文回读后一次同步[签名账](checklist-001.md#a16-task)、[动态](../../reviews/m01-av/index.md#m10-a16-p41-next)：+0／+3，A16 **57／57**、M10 **353／353**；仅为已盘点显式键，实际绑定待证，正式门不动。

[P41 WIC 生产与三查询直接合同](a16-p41-wic-color-context-delta.md)全文回读后结转三原键：外部生产、容量/出参及托管解释已静态处置，正式簇保留，不重计。

[P42 显式键对账与支持](a16-p42-support.md)全文回读后一次同步[签名账](checklist-001.md#a16-task)、[动态](../../reviews/m01-av/index.md#m10-a16-p42-next)：+0／+0，A16 **57／57**、M10 **353／353**；显式键差集为空，九条宏内联与有效绑定另处置，正式门不动。

[P43 宏内联键盘点](a16-p43-macro-inventory.md)全文回读后一次同步[签名账](checklist-001.md#a16-task)、[动态](../../reviews/m01-av/index.md#m10-a16-p43-next)：+9／+0，A16 **66／57**、M10 **362／353**；三条 COM 与六条分配/释放内联仅登记，正式门不动。

[P44 COM 内联转发](a16-p44-com-inline.md)全文回读后一次同步[签名账](checklist-001.md#a16-task)、[动态](../../reviews/m01-av/index.md#m10-a16-p44-next)：+0／+3，A16 **66／60**、M10 **362／356**；槽身份及回调寿命待证，正式门不动。

[P45 普通与数组分配释放](a16-p45-heap-inline.md)全文回读后一次同步[签名账](checklist-001.md#a16-task)、[动态](../../reviews/m01-av/index.md#m10-a16-p45-next)：+0／+4，A16 **66／64**、M10 **362／360**；堆配对与配置待证，正式门不动。

[P46 placement 分配与释放](a16-p46-placement.md)全文回读后一次同步[签名账](checklist-001.md#a16-task)、[动态](../../reviews/m01-av/index.md#m10-a16-p46-next)：+0／+2，A16 **66／66**、M10 **362／362**；placement 用法与实际堆绑定待证，正式门不动。

[P47 局部复核与待证分流](a16-p47-reconcile.md)全文回读后一次同步[签名账](checklist-001.md#a16-task)、[动态](../../reviews/m01-av/index.md#m10-a16-p47-next)：+0／+0，A16 **66／66**、M10 **362／362**；正式门不动，A16 待证留原组。

[A16 完整静态收口](a16-api-exports-static-closure.md#a16-disposition)全文回读后一次结转：1 原键，A16 **66／66**，M10 **562／562**。静态父项已勾；有效配置、绑定和 ABI 正式 `NeedsEvidence`；见[差集](static-open-difference.md#closeout-delta)和[动态](../../reviews/m01-av/index.md#m10-a16-closeout-next)。

[A16 直接静态余差终账](a16-p45-p47-remaining-static-delta.md)全文回读后结转：P45/P46 六宏键及 P42/P43/P47 共享支持，已登记 66 键、34 包／32 簇范围内的直接静态余差清零；正式簇和父门保留，不重计。

<a id="d01-local"></a>
## D01 DLL 入口：有限局部账

[P01 DLL 入口首窗](d01-p01-entry-inventory.md)全文回读后一次同步[签名账](checklist-001.md#d01-task)、[动态](../../reviews/m01-av/index.md#m10-d01-p01-next)：+1／+0，D01 **1／0**、M10 **363／362**；显式盘点至 EOF，正式门不动。

[P02 DLL 入口转发](d01-p02-entry-forward.md)全文回读后一次同步[签名账](checklist-001.md#d01-task)、[动态](../../reviews/m01-av/index.md#m10-d01-p02-next)：+0／+1，D01 **1／1**、M10 **363／363**；生成入口和生命周期待证，正式门不动。

[P03 DLL 入口支持与对账](d01-p03-entry-support.md)全文回读后一次同步[原账](checklist-001.md#d01-task)、[动态](../../reviews/m01-av/index.md#m10-d01-p03-next)：+0／+0，D01 **1／1**、M10 **363／363**；保留实际入口与生命周期待证，正式门不动。

[全静态收口](d01-wpfgfx-entry-static-closure.md#d01-disposition)全文回读后结转：1 原键、1 个既有方法；方法 +0／+0，M10 **562／562**。正式 `NeedsEvidence`；见[差集](static-open-difference.md#closeout-delta)。

[D01 入口桩与直接生命周期](d01-entry-lifecycle-delta.md)全文回读后结转：DllUtil/CRT 到 DllMain 的仓内桥及候选生成声明边界；实际入口和回滚/退出留原簇。

<a id="d02-local"></a>
## D02 DLL sources：有限支持账

[P01 sources 导入与消费](d02-p01-dll-sources.md)全文回读后一次同步[原账](checklist-002.md#d02-task)、[动态](../../reviews/m01-av/index.md#m10-d02-p01-next)：1 个支持文件键，方法 +0／+0，M10 **363／363**；实际消费待证，正式门不动。

[全静态收口](d02-wpfgfx-sources-static-closure.md#d02-disposition)全文回读后结转：1 原键、零本地方法；方法 +0／+0，M10 **562／562**。正式 `NeedsEvidence`；见[差集](static-open-difference.md#closeout-delta)。

<a id="d03-local"></a>
## D03 DLL 资源：有限支持账

[P01 DLL 资源与版本](d03-p01-dll-resource.md)全文回读后一次同步[原账](checklist-002.md#d03-task)、[动态](../../reviews/m01-av/index.md#m10-d03-p01-next)：1 个支持文件键，方法 +0／+0，M10 **363／363**；版本生产链与实际资源待证，正式门不动。

[全静态收口](d03-wpfgfx-resource-static-closure.md#d03-disposition)全文回读后结转：1 原键、零本地方法；方法 +0／+0，M10 **562／562**。正式 `NeedsEvidence`；见[差集](static-open-difference.md#closeout-delta)。

[D03 版本生产调用与资源消费](d03-native-version-producer-delta.md)全文回读后结转：仓内 SDK 生成调用和 RC 路径已核，有效版本输入及 DLL 资源留原簇，不重计。

<a id="d04-local"></a>
## D04 DLL PCH：有限支持账

[P01 DLL PCH 生产与消费](d04-p01-dll-pch.md)全文回读后一次同步[原账](checklist-002.md#d04-task)、[动态](../../reviews/m01-av/index.md#m10-d04-p01-next)：2 个支持文件键，方法 +0／+0，M10 **363／363**；宏集与 PCH 有效配置待证，正式门不动。

[D04 完整静态收口](d04-pch-static-closure.md)全文回读并一次同步[原账](checklist-002.md#d04-task)与[动态](../../reviews/m01-av/index.md#m10-d04-closeout-next)。两既有物理键不重计、方法 +0／+0，M10 当前 **562／562**；静态父项已勾，正式 `NeedsEvidence`；四格 `NotRun`，`Stage3=GlobalLocked`。

<a id="d05-local"></a>
## D05 DLL 模块定义：有限支持账

[P01 导出定义首窗](d05-p01-def-first.md)全文回读后同步[原账](checklist-002.md#d05-task)、[动态](../../reviews/m01-av/index.md#m10-d05-p01-next)：59 条文本出口声明，方法 +0／+0，M10 **363／363**；未达 EOF，正式门不动。

[P02 余窗与生成边](d05-p02-def-tail.md)全文回读后同步[原账](checklist-002.md#d05-task)、[动态](../../reviews/m01-av/index.md#m10-d05-p02-next)：新增 47 条，D05 全文 106 条原文本声明；方法 +0／+0，M10 **363／363**；实际 `.i`、绑定与 PE 出口待证，正式门不动。

[P03 引用、查询与工厂](d05-p03-com-factory-exports.md)全文回读后同步[原账](checklist-002.md#d05-task)、[动态](../../reviews/m01-av/index.md#m10-d05-p03-next)：出口静态对照 **4／106**，候选命名声明 4；方法 +0／+0，M10 **363／363**，正式门不动。

[P04 工厂、资源与位图目标](d05-p04-factory-resource-target.md)全文回读后同步[原账](checklist-002.md#d05-task)、[动态](../../reviews/m01-av/index.md#m10-d05-p04-next)：出口静态对照 **10／106**，候选命名声明累计 10；方法 +0／+0，M10 **363／363**，正式门不动。

[P05 媒体生命周期、控制与位置](d05-p05-media-control.md)全文回读后同步[原账](checklist-002.md#d05-task)、[动态](../../reviews/m01-av/index.md#m10-d05-p05-next)：出口静态对照 **19／106**，候选命名声明累计 19；方法 +0／+0，M10 **363／363**，正式门不动。

[P06 媒体状态、进度、元数据与通知](d05-p06-media-state.md)全文回读后同步[原账](checklist-002.md#d05-task)、[动态](../../reviews/m01-av/index.md#m10-d05-p06-next)：出口静态对照 **32／106**，候选命名声明累计 32；方法 +0／+0，M10 **363／363**，正式门不动。

[P07 双缓冲、流、系统参数与版本](d05-p07-buffer-stream-version.md)全文回读后同步[原账](checklist-002.md#d05-task)、[动态](../../reviews/m01-av/index.md#m10-d05-p07-next)：出口静态对照 **40／106**，候选命名声明累计 40；方法 +0／+0，M10 **363／363**，正式门不动。

[P08 合成、连接与通道](d05-p08-composition-connection.md)全文回读后同步[原账](checklist-002.md#d05-task)、[动态](../../reviews/m01-av/index.md#m10-d05-p08-next)：出口静态对照 **54／106**，候选命名声明累计 54；方法 +0／+0，M10 **363／363**，正式门不动。

[P09 播放器、工具与消息／命令](d05-p09-player-messages-commands.md)全文回读后同步[原账](checklist-002.md#d05-task)、[动态](../../reviews/m01-av/index.md#m10-d05-p09-next)：出口静态对照 **75／106**，候选命名声明累计 75；方法 +0／+0，M10 **363／363**，正式门不动。

[P10 几何及剩余出口](d05-p10-geometry-tail.md)全文回读后同步[原账](checklist-002.md#d05-task)、[动态](../../reviews/m01-av/index.md#m10-d05-p10-next)：出口静态对照 **106／106**，候选命名声明累计 106；方法 +0／+0，M10 **363／363**，正式门不动。

[P11 有限支持对账](d05-p11-support-reconciliation.md)全文回读后同步[原账](checklist-002.md#d05-task)、[动态](../../reviews/m01-av/index.md#m10-d05-p11-next)：新增 1 个对账包，原文本及候选命名对照仍 **106／106**；方法 +0／+0，M10 **363／363**。有效 `.i`、x86/x64 PE、绑定与 ABI 待证；此为 P11 时点。

[全静态收口](d05-wpfgfx-def-static-closure.md#d05-disposition)全文回读后结转：1 原键、106 条既有文本映射、零本地方法；方法 +0／+0，M10 **562／562**。正式 `NeedsEvidence`；见[差集](static-open-difference.md#closeout-delta)。

<a id="d06-local"></a>
## D06 DLL solution：有限支持账

[P01 DLL solution 配置与项目关联](d06-p01-dll-solution.md)全文回读后同步[原账](checklist-002.md#d06-task)、[动态](../../reviews/m01-av/index.md#m10-d06-p01-next)：1 个支持包、1 个原文件键、4 组 DLL 配置映射；方法 +0／+0，M10 **363／363**。实际解析与产物待证；此为 P01 时点。

[全静态收口](d06-wpfgfx-solution-static-closure.md#d06-disposition)全文回读后结转：1 原键、零本地方法，四格映射及主 DLL 关联已对账；方法 +0／+0，M10 **562／562**。正式 `NeedsEvidence`；见[差集](static-open-difference.md#closeout-delta)。

<a id="d07-local"></a>
## D07 DLL 项目：有限支持账

[P01 DLL 项目配置与直接消费边](d07-p01-dll-project.md)全文回读后同步[原账](checklist-002.md#d07-task)、[动态](../../reviews/m01-av/index.md#m10-d07-p01-next)：1 个支持包、1 个原文件键；方法 +0／+0，M10 **363／363**。实际项目解析及入口/库/PE 绑定待证；此为 P01 时点。

[全静态收口](d07-wpfgfx-project-static-closure.md#d07-disposition)全文回读后结转：1 原键、零本地方法，配置、条件及输入输出已对账；方法 +0／+0，M10 **562／562**。正式 `NeedsEvidence`；见[差集](static-open-difference.md#closeout-delta)。

<a id="c01-local"></a>
## C01 control DLL 入口：有限方法账

[P01 入口签名与职责](c01-p01-control-entry.md)全文回读后同步[原账](checklist-002.md#c01-task)、[动态](../../reviews/m01-av/index.md#m10-c01-p01-next)：方法 +1／+1，C01 **1／1**，M10 **364／364**。入口绑定与候选职责待证；此为 P01 时点。

[全静态收口](c01-control-entry-static-closure.md#c01-disposition)全文回读后结转：1 原键、1 个既有定义；方法 +0／+0，M10 **562／562**。正式 `NeedsEvidence`；见[差集](static-open-difference.md#closeout-delta)。

<a id="c02-local"></a>
## C02 control DLL 平面出口：有限方法账

[P01 四个平面出口](c02-p01-control-exports.md)全文回读后同步[原账](checklist-002.md#c02-task)、[动态](../../reviews/m01-av/index.md#m10-c02-p01-next)：方法 +4／+4，C02 **4／4**，M10 **368／368**。实际 PE/调用绑定与 ABI 待证；此为 P01 时点。

[全静态收口](c02-control-exports-static-closure.md#c02-disposition)全文回读后结转：1 原键、4 个既有签名；方法 +0／+0，M10 **562／562**。正式 `NeedsEvidence`；见[差集](static-open-difference.md#closeout-delta)。

<a id="c03-local"></a>
## C03 control DLL 托管使用方：有限方法与支持账

[P01 托管导入、句柄与附着构造](c03-p01-managed-attach.md)全文回读后同步[原账](checklist-002.md#c03-task)、[动态](../../reviews/m01-av/index.md#m10-c03-p01-next)：方法 +5／+5，另有 4 条导入声明不计方法；C03 **5／5**，M10 **373／373**。C03 保持 `PendingExpansion`，封送、真实绑定与寿命待证，正式门不动。

[P02 托管工厂、错误转换与首个共享标志](c03-p02-managed-factories.md)全文回读后同步[原账](checklist-002.md#c03-task)、[动态](../../reviews/m01-av/index.md#m10-c03-p02-next)：方法 +5／+5，C03 **10／10**，M10 **378／378**。名称绑定、布局及借用期保持待证，C03 及正式门不动。

[P03 清理后备缓冲与脏区域支持](c03-p03-backbuffer-dirty-region.md)全文回读后同步[原账](checklist-002.md#c03-task)、[动态](../../reviews/m01-av/index.md#m10-c03-p03-next)：方法 +4／+4，C03 **14／14**，M10 **382／382**。原生布局、渲染消费及借用期待证；C03 与正式门不动。

[P04 半透明渲染与 Alpha 效果标志](c03-p04-translucency-alpha.md)全文回读后同步[原账](checklist-002.md#c03-task)、[动态](../../reviews/m01-av/index.md#m10-c03-p04-next)：方法 +4／+4，C03 **18／18**，M10 **386／386**。两字段消费、原生布局、借用期及绑定待证；C03 与正式门不动。

[P05 两个软件回退标志](c03-p05-software-fallback.md)全文回读后同步[原账](checklist-002.md#c03-task)、[动态](../../reviews/m01-av/index.md#m10-c03-p05-next)：方法 +4／+4，C03 **22／22**，M10 **390／390**。实际回退、标记消费、布局、借用及绑定待证；C03 与正式门不动。

[P06 Fant 缩放与 3D 绘制标志](c03-p06-fant-draw3d.md)全文回读后同步[原账](checklist-002.md#c03-task)、[动态](../../reviews/m01-av/index.md#m10-c03-p06-next)：方法 +4／+4，C03 **26／26**，M10 **394／394**。实际渲染分支、布局、借用及绑定待证；C03 与正式门不动。

[P07 帧率、脏矩形与合成时间读数](c03-p07-frame-composition-metrics.md)全文回读后同步[原账](checklist-002.md#c03-task)、[动态](../../reviews/m01-av/index.md#m10-c03-p07-next)：方法 +3／+3，C03 **29／29**，M10 **397／397**。统计口径与生产方、溢出配置、布局及借用期待证；C03 与正式门不动。

[P08 三角形读数](c03-p08-triangle-metrics.md)全文回读后同步[原账](checklist-002.md#c03-task)、[动态](../../reviews/m01-av/index.md#m10-c03-p08-next)：方法 +3／+3，C03 **32／32**，M10 **400／400**。写入与复位规则、溢出配置、布局、借用期待证；C03 与正式门不动。

[P09 填充像素读数](c03-p09-filled-pixel-metrics.md)全文回读后同步[原账](checklist-002.md#c03-task)、[动态](../../reviews/m01-av/index.md#m10-c03-p09-next)：方法 +3／+3，C03 **35／35**，M10 **403／403**。计数口径、更新与复位、溢出配置、布局及借用期待证；C03 与正式门不动。

[P10 纹理更新读数](c03-p10-texture-update-metrics.md)全文回读后同步[原账](checklist-002.md#c03-task)、[动态](../../reviews/m01-av/index.md#m10-c03-p10-next)：方法 +3／+3，C03 **38／38**，M10 **406／406**。写入、统计范围、复位及共享合同待证；C03 与正式门不动。

[P11 显存用量读数](c03-p11-video-memory-metrics.md)全文回读后同步[原账](checklist-002.md#c03-task)、[动态](../../reviews/m01-av/index.md#m10-c03-p11-next)：方法 +3／+3，C03 **41／41**，M10 **409／409**。单位、来源、极值周期、溢出配置及共享合同待证；C03 与正式门不动。

[P12 软件与硬件渲染目标数](c03-p12-render-target-counts.md)全文回读后同步[原账](checklist-002.md#c03-task)、[动态](../../reviews/m01-av/index.md#m10-c03-p12-next)：方法 +2／+2，C03 **43／43**，M10 **411／411**。计数范围与更新、溢出配置及共享合同待证；C03 与正式门不动。

[P13 中间渲染目标最大值](c03-p13-intermediate-target-max.md)全文回读后同步[原账](checklist-002.md#c03-task)、[动态](../../reviews/m01-av/index.md#m10-c03-p13-next)：方法 +4／+4，C03 **47／47**，M10 **415／415**。溢出、复位、布局和借用期待证；C03 与正式门不动。

[P14 托管与原生共享布局对照](c03-p14-shared-layout.md)全文回读后同步[原账](checklist-002.md#c03-task)、[动态](../../reviews/m01-av/index.md#m10-c03-p14-next)：支持 +1，方法 +0／+0，C03 **47／47**，M10 **415／415**。30 槽中 29 个同名同序、1 个仅同序；实际布局、异名槽语义和借用期待证，C03 与正式门不动。

[P15 数据指针桥接与映射借用边界](c03-p15-data-pointer-borrow.md)全文回读后同步[原账](checklist-002.md#c03-task)、[动态](../../reviews/m01-av/index.md#m10-c03-p15-next)：支持 +1，方法 +0／+0，C03 **47／47**，M10 **415／415**。静态桥接与解除映射边已定位；实际绑定、布局、封送及跨调用借用期待证，C03 与正式门不动。

[P16 异名标志槽原生读写与分支](c03-p16-recolor-flag.md)全文回读后同步[原账](checklist-002.md#c03-task)、[动态](../../reviews/m01-av/index.md#m10-c03-p16-next)：支持 +1，方法 +0／+0，C03 **47／47**，M10 **415／415**。整体清零及三个着色读边已定位，实际偏移、可达性、绑定及同步待证；C03 与正式门不动。

[P17 节名前缀与原生映射检查](c03-p17-section-name-version.md)全文回读后同步[原账](checklist-002.md#c03-task)、[动态](../../reviews/m01-av/index.md#m10-c03-p17-next)：支持 +1，方法 +0／+0，C03 **47／47**，M10 **415／415**。两种前缀及原生版本边已记录，实际节名来源、绑定、封送与映射兼容待证；C03 与正式门不动。

[P18 四个导入的出口与封送对照](c03-p18-import-export-marshalling.md)全文回读后同步[原账](checklist-002.md#c03-task)、[动态](../../reviews/m01-av/index.md#m10-c03-p18-next)：支持 +1，方法 +0／+0，C03 **47／47**，M10 **415／415**。四项静态同名；实际 PE、绑定、调用约定及封送待证，C03 与正式门不动。

[P19 原文件去重与项目纳入对账](c03-p19-source-reconciliation.md)全文回读后同步[原账](checklist-002.md#c03-task)、[动态](../../reviews/m01-av/index.md#m10-c03-p19-next)：支持 +1，方法 +0／+0，C03 **47／47**，M10 **415／415**。C03 源码键对齐；编译纳入、绑定、封送及共享合同仍待证；此为 P19 时点。

[全静态收口](c03-control-managed-static-closure.md#c03-disposition)全文回读后结转：1 原键、47 个既有方法和 4 个既有导入；方法 +0／+0，M10 **562／562**。正式 `NeedsEvidence`；见[差集](static-open-difference.md#closeout-delta)。

<a id="c04-local"></a>
## C04 control DLL 定义文件：有限支持账

[P01 定义文件四出口](c04-p01-control-def.md)全文回读后同步[原账](checklist-002.md#c04-task)、[动态](../../reviews/m01-av/index.md#m10-c04-p01-next)：支持 +1，方法 +0／+0，M10 **415／415**。4 个出口有静态定义及导入配对，实际 PE 及绑定待证；此为 P01 时点。

[全静态收口](c04-control-def-static-closure.md#c04-disposition)全文回读后结转：1 原键、零本地方法，四条配对和 DEF 声明已对账；方法 +0／+0，M10 **562／562**。正式 `NeedsEvidence`；见[差集](static-open-difference.md#closeout-delta)。

<a id="c05-local"></a>
## C05 control DLL 资源：有限支持账

[P01 资源与版本输入](c05-p01-control-resource.md)全文回读后同步[原账](checklist-002.md#c05-task)、[动态](../../reviews/m01-av/index.md#m10-c05-p01-next)：支持 +1，方法 +0／+0，M10 **415／415**。版本包含与资源编译消费边已定位，生产来源、生效配置及产物待证；此为 P01 时点。

[全静态收口](c05-control-dll-resource-static-closure.md#c05-disposition)全文回读后结转：1 原键、零本地方法，包含、来源边界与消费已对账；方法 +0／+0，M10 **562／562**。静态父项已勾，正式 `NeedsEvidence`；见[差集](static-open-difference.md#closeout-delta)。

<a id="c06-local"></a>
## C06 control DLL 项目：有限支持账

[P01 项目配置与依赖](c06-p01-control-project.md)全文回读后同步[原账](checklist-002.md#c06-task)、[动态](../../reviews/m01-av/index.md#m10-c06-p01-next)：支持 +1，方法 +0／+0，M10 **415／415**。项目声明与直接边已记录，生效配置、链接入口及引用解析待证；此为 P01 时点。

[全静态收口](c06-control-dll-project-static-closure.md#c06-disposition)全文回读后结转：1 原键、零本地方法，配置、导入与链接元数据已对账；方法 +0／+0，M10 **562／562**。静态父项已勾，正式 `NeedsEvidence`；见[差集](static-open-difference.md#closeout-delta)。

<a id="c07-local"></a>
## C07 control DLL 预编译头：有限支持账

[P01 预编译头直接包含](c07-p01-control-pch.md)全文回读后同步[原账](checklist-002.md#c07-task)、[动态](../../reviews/m01-av/index.md#m10-c07-p01-next)：支持 +1，方法 +0／+0，C03 **47／47**，M10 **415／415**。有效头文件解析、宏、PCH 及编译项待证；此为 P01 时点。

[全静态收口](c07-control-dll-pch-static-closure.md#c07-disposition)全文回读后结转：1 原键、零本地方法，字面消费与未见本地创建声明已对账；方法 +0／+0，M10 **562／562**。静态父项已勾，正式 `NeedsEvidence`；见[差集](static-open-difference.md#closeout-delta)。

<a id="c08-local"></a>
## C08 control util 公共头：有限支持账

[P01 公共头宏与消费边](c08-p01-control-common.md)全文回读后同步[原账](checklist-002.md#c08-task)、[动态](../../reviews/m01-av/index.md#m10-c08-p01-next)：支持 +1，方法 +0／+0，M10 **415／415**。宏的生效解析与覆盖顺序待证；此为 P01 时点。

[全静态收口](c08-control-common-static-closure.md#c08-disposition)全文回读后结转：1 原键、零本地方法，宏顺序和直接消费已对账；方法 +0／+0，M10 **562／562**。静态父项已勾，正式 `NeedsEvidence`；见[差集](static-open-difference.md#closeout-delta)。

<a id="c09-local"></a>
## C09 control util 对象与共享映射：有限方法及支持账

[P01 性能计数器](c09-p01-performance-counter.md)全文回读后同步[原账](checklist-002.md#c09-task)、[动态](../../reviews/m01-av/index.md#m10-c09-p01-next)：方法 +4／+4，C09 **4／4**，M10 **419／419**。调用顺序、QPC 实际行为与同步待证；C09 `PendingExpansion`，正式门不动。

[P02 控制对象构造与映射初始化](c09-p02-control-init.md)全文回读后同步[原账](checklist-002.md#c09-task)、[动态](../../reviews/m01-av/index.md#m10-c09-p02-next)：方法 +2／+2，C09 **6／6**，M10 **421／421**。实际布局、资源状态及运行时清理待证；C09 与正式门不动。

[P03 附着初始化与探查](c09-p03-attach-probe.md)全文回读后同步[原账](checklist-002.md#c09-task)、[动态](../../reviews/m01-av/index.md#m10-c09-p03-next)：方法 +2／+2，C09 **8／8**，M10 **423／423**。实际映射、平台宏及清理待证；C09 与正式门不动。

[P04 工厂、释放与数据视图](c09-p04-control-lifetime.md)全文回读后同步[原账](checklist-002.md#c09-task)、[动态](../../reviews/m01-av/index.md#m10-c09-p04-next)：方法 +4／+4，C09 **12／12**，M10 **427／427**。实际分配、借用及布局待证；C09 与正式门不动。

[P05 逐帧计数与峰值更新](c09-p05-per-frame-counters.md)全文回读后同步[原账](checklist-002.md#c09-task)、[动态](../../reviews/m01-av/index.md#m10-c09-p05-next)：方法 +2／+2，C09 **14／14**，M10 **429／429**。实际同步、对齐与复位协议待证；C09 与正式门不动。

[P06 ARGB 位图着色](c09-p06-argb-tint.md)全文回读后同步[原账](checklist-002.md#c09-task)、[动态](../../reviews/m01-av/index.md#m10-c09-p06-next)：方法 +1／+1，C09 **15／15**，M10 **430／430**。颜色布局及缓冲区合同待证；C09 与正式门不动。

[P07 共享布局与原文件对账](c09-p07-native-layout-reconciliation.md)全文回读后同步[原账](checklist-002.md#c09-task)、[动态](../../reviews/m01-av/index.md#m10-c09-p07-next)：支持 +1，方法 +0／+0，C09 **15／15**，M10 **430／430**。两文件静态键与布局声明已对齐，生效布局与运行时合同待证；C09 与正式门不动。

[全静态收口](c09-control-util-static-closure.md#c09-disposition)全文回读后结转：2 原键、15 个既有定义，消费与布局声明边界已对账；方法 +0／+0，M10 **562／562**。静态父项已勾，正式 `NeedsEvidence`；见[差集](static-open-difference.md#closeout-delta)。

<a id="c10-local"></a>
## C10 control util 预编译头：有限支持账

[P01 util 预编译头](c10-p01-util-pch.md)全文回读后同步[原账](checklist-002.md#c10-task)、[动态](../../reviews/m01-av/index.md#m10-c10-p01-next)：支持 +1，方法 +0／+0，M10 **430／430**。有效头解析、宏和产物待证；此为 P01 时点。

[全静态收口](c10-control-util-pch-static-closure.md#c10-disposition)全文回读后结转：2 原键、零本地方法，创建／消费与同名头边界已对账；方法 +0／+0，M10 **562／562**。静态父项已勾，正式 `NeedsEvidence`；见[差集](static-open-difference.md#closeout-delta)。

<a id="c11-local"></a>
## C11 control util 项目：有限支持账

[P01 项目与链接合同](c11-p01-util-project.md)全文回读后同步[原账](checklist-002.md#c11-task)、[动态](../../reviews/m01-av/index.md#m10-c11-p01-next)：支持 +1，方法 +0／+0，M10 **430／430**。六配置及项目引用已记录，生效配置和实际链接待证；此为 P01 时点。

[全静态收口](c11-control-util-project-static-closure.md#c11-disposition)全文回读后结转：1 原键、零本地方法，配置、项目项和两个 DLL 引用已对账；方法 +0／+0，M10 **562／562**。静态父项已勾，正式 `NeedsEvidence`；见[差集](static-open-difference.md#closeout-delta)。

<a id="i01-local"></a>
## I01 托管前端：有限方法与支持账

[P01 组合锁、复制与资源导入首窗](i01-p01-lock-copy-resource-imports.md)全文回读后同步[原账](checklist-003.md#i01-task)、[动态](../../reviews/m01-av/index.md#m10-i01-p01-next)：方法 +3／+3，2 条导入另记，I01 **3／3**，M10 **433／433**。实际调用、封送、锁和缓冲区合同待证；I01 `PendingExpansion`，正式门不动。

[P02 通道及呈现导入](i01-p02-channel-imports.md)全文回读后同步[原账](checklist-003.md#i01-task)、[动态](../../reviews/m01-av/index.md#m10-i01-p02-next)：支持 +1，导入 +6（累计 8），方法 +0／+0，I01 **3／3**，M10 **433／433**。实际绑定、句柄及封送待证；I01 与正式门不动。

[P03 命令发送导入](i01-p03-command-imports.md)全文回读后同步[原账](checklist-003.md#i01-task)、[动态](../../reviews/m01-av/index.md#m10-i01-p03-next)：支持 +1，导入 +6（累计 14），方法 +0／+0，I01 **3／3**，M10 **433／433**。实际绑定、缓冲区及封送待证；I01 与正式门不动。

[P04 释放、通知与通道消息导入](i01-p04-channel-message-imports.md)全文回读后同步[原账](checklist-003.md#i01-task)、[动态](../../reviews/m01-av/index.md#m10-i01-p04-next)：支持 +1，导入 +5（累计 19），方法 +0／+0，I01 **3／3**，M10 **433／433**。实际封送、错误传播与句柄行为待证；I01 与正式门不动。

[P05 通道消息声明与布局](i01-p05-message-layout.md)全文回读后同步[原账](checklist-003.md#i01-task)、[动态](../../reviews/m01-av/index.md#m10-i01-p05-next)：支持 +1（P02–P05 共 4），导入仍 19，方法 +0／+0，I01 **3／3**，M10 **433／433**。实际 ABI 与消息消费待证；I01 与正式门不动。

[P06 通道创建、句柄状态与关闭](i01-p06-channel-lifetime.md)全文回读后同步[原账](checklist-003.md#i01-task)、[动态](../../reviews/m01-av/index.md#m10-i01-p06-next)：方法 +5／+5，I01 **8／8**，M10 **438／438**；独立支持包仍 4，导入仍 19。绑定、线程和失败后所有权待证；I01 与正式门不动。

[P07 通道闭批、提交、同步刷新与呈现](i01-p07-channel-submit.md)全文回读后同步[原账](checklist-003.md#i01-task)、[动态](../../reviews/m01-av/index.md#m10-i01-p07-next)：方法 +4／+4，I01 **12／12**，M10 **442／442**；独立支持包仍 4，导入仍 19。绑定、同步完成点及呈现待证；I01 与正式门不动。

[P08 通道资源句柄包装](i01-p08-channel-resources.md)全文回读后同步[原账](checklist-003.md#i01-task)、[动态](../../reviews/m01-av/index.md#m10-i01-p08-next)：方法 +4／+4，I01 **16／16**，M10 **446／446**；独立支持包仍 4，导入仍 19。封送、引用归属与复制完成点待证；I01 与正式门不动。

[P09 普通与分段命令包装](i01-p09-channel-command.md)全文回读后同步[原账](checklist-003.md#i01-task)、[动态](../../reviews/m01-av/index.md#m10-i01-p09-next)：方法 +5／+5，I01 **21／21**，M10 **451／451**；独立支持包仍 4，导入仍 19。生产线程条件、缓冲寿命、分批及失败回滚待证；I01 与正式门不动。

[P10 位图源与媒体 SafeHandle 命令](i01-p10-channel-safehandles.md)全文回读后同步[原账](checklist-003.md#i01-task)、[动态](../../reviews/m01-av/index.md#m10-i01-p10-next)：方法 +2／+2，I01 **23／23**，M10 **453／453**；独立支持包仍 4，导入仍 19。实际封送与资源最后释放待证；I01 与正式门不动。

[P11 通道查询与消息](i01-p11-channel-notifications.md)全文回读后同步[原账](checklist-003.md#i01-task)、[动态](../../reviews/m01-av/index.md#m10-i01-p11-next)：方法 +4／+4，I01 **27／27**，M10 **457／457**；独立支持包仍 4，导入仍 19。通知时序、断开等待及消息 ABI 待证；I01 与正式门不动。

[P12 单通道资源结构](i01-p12-single-channel-resource.md)全文回读后同步[原账](checklist-003.md#i01-task)、[动态](../../reviews/m01-av/index.md#m10-i01-p12-next)：方法 +5／+5，I01 **32／32**，M10 **462／462**；独立支持包仍 4，导入仍 19。值复制、调用方锁及所有权待证；I01 与正式门不动。

[P13 资源句柄布局与值操作](i01-p13-resource-handle.md)全文回读后同步[原账](checklist-003.md#i01-task)、[动态](../../reviews/m01-av/index.md#m10-i01-p13-next)：方法 +3／+3，I01 **35／35**，M10 **465／465**；独立支持包仍 4，导入仍 19。实际封送及句柄失效行为待证；I01 与正式门不动。

[P14 泛型单项优化映射核心](i01-p14-generic-map-core.md)全文回读后同步[原账](checklist-003.md#i01-task)、[动态](../../reviews/m01-av/index.md#m10-i01-p14-next)：方法 +5／+5，I01 **40／40**，M10 **470／470**；独立支持包仍 4，导入仍 19。键域、映射与复制约束待证；I01 与正式门不动。

[P15 泛型映射读取与索引](i01-p15-generic-map-read.md)全文回读后同步[原账](checklist-003.md#i01-task)、[动态](../../reviews/m01-av/index.md#m10-i01-p15-next)：方法 +3／+3，I01 **43／43**，M10 **473／473**；独立支持包仍 4，导入仍 19。索引约束、快照与候选映射待证；I01 与正式门不动。

[P16 非泛型映射核心](i01-p16-map-core.md)全文回读后同步[原账](checklist-003.md#i01-task)、[动态](../../reviews/m01-av/index.md#m10-i01-p16-next)：方法 +5／+5，I01 **48／48**，M10 **478／478**；独立支持包仍 4，导入仍 19。零值、结构复制与候选映射待证；正式门不动。

[P17 非泛型映射读取与索引](i01-p17-map-read.md)全文回读后同步[原账](checklist-003.md#i01-task)、[动态](../../reviews/m01-av/index.md#m10-i01-p17-next)：方法 +3／+3，I01 **51／51**，M10 **481／481**；独立支持包仍 4，导入仍 19。头标记、读取一致性和索引域待证；正式门不动。

[P18 多通道资源创建、复制与释放](i01-p18-multichannel-lifetime.md)全文回读后同步[原账](checklist-003.md#i01-task)、[动态](../../reviews/m01-av/index.md#m10-i01-p18-next)：方法 +3／+3，I01 **54／54**，M10 **484／484**；独立支持包仍 4，导入仍 19。调用方持锁、失败所有权和复制提交点待证；正式门不动。

[P19 多通道资源查询](i01-p19-multichannel-query.md)全文回读后同步[原账](checklist-003.md#i01-task)、[动态](../../reviews/m01-av/index.md#m10-i01-p19-next)：方法 +6／+6，I01 **60／60**，M10 **490／490**；独立支持包仍 4，导入仍 19。持锁、队列外的计数／枚举一致性和候选映射待证；正式门不动。

[P20 视觉节点首窗属性命令](i01-p20-visual-properties.md)全文回读后同步[原账](checklist-003.md#i01-task)、[动态](../../reviews/m01-av/index.md#m10-i01-p20-next)：方法 +5／+5，I01 **65／65**，M10 **495／495**；独立支持包仍 4，导入仍 19。协议布局、缓冲寿命和 CacheMode 全链路由待证；正式门不动。

[P21 视觉节点透明度及相邻属性命令](i01-p21-visual-render-properties.md)全文回读后同步[原账](checklist-003.md#i01-task)、[动态](../../reviews/m01-av/index.md#m10-i01-p21-next)：方法 +5／+5，I01 **70／70**，M10 **500／500**；独立支持包仍 4，导入仍 19。布局、路由与渲染选项支持域待证；正式门不动。

[P22 视觉子节点变更命令](i01-p22-visual-children.md)全文回读后同步[原账](checklist-003.md#i01-task)、[动态](../../reviews/m01-av/index.md#m10-i01-p22-next)：方法 +3／+3，I01 **73／73**，M10 **503／503**；独立支持包仍 4，导入仍 19。索引、引用、提交及消费者行为待证；正式门不动。

[P23 视觉辅助线可变载荷命令](i01-p23-visual-guidelines.md)全文回读后同步[原账](checklist-003.md#i01-task)、[动态](../../reviews/m01-av/index.md#m10-i01-p23-next)：方法 +1／+1，I01 **74／74**，M10 **504／504**；独立支持包仍 4，导入仍 19。消费者、分段失败和路由待证；正式门不动。

[P24 三维视口节点命令](i01-p24-viewport3d.md)全文回读后同步[原账](checklist-003.md#i01-task)、[动态](../../reviews/m01-av/index.md#m10-i01-p24-next)：方法 +3／+3，I01 **77／77**，M10 **507／507**；独立支持包仍 4，导入仍 19。布局、父关系和监听寿命待证；正式门不动。

[P25 三维视觉节点命令](i01-p25-visual3d.md)全文回读后同步[原账](checklist-003.md#i01-task)、[动态](../../reviews/m01-av/index.md#m10-i01-p25-next)：方法 +5／+5，I01 **82／82**，M10 **512／512**；独立支持包仍 4，导入仍 19。原协议、批顺序、失败及所有权待证；正式门不动。

[P26 合成目标 HWND 初始化与 DPI 变更](i01-p26-hwnd-target.md)全文回读后同步[原账](checklist-003.md#i01-task)、[动态](../../reviews/m01-av/index.md#m10-i01-p26-next)：方法 +2／+2，I01 **84／84**，M10 **514／514**；独立支持包仍 4，导入仍 19。窗口 ABI、标志、DPI 路由及目标寿命待证；正式门不动。

[P27 打印目标初始化及通用设置](i01-p27-generic-target.md)全文回读后同步[原账](checklist-003.md#i01-task)、[动态](../../reviews/m01-av/index.md#m10-i01-p27-next)：方法 +4／+4，I01 **88／88**，M10 **518／518**；独立支持包仍 4，导入仍 19。指针排队寿命、报文及标志支持域待证；正式门不动。

[P28 窗口设置与失效提交](i01-p28-window-settings.md)全文回读后同步[原账](checklist-003.md#i01-task)、[动态](../../reviews/m01-av/index.md#m10-i01-p28-next)：方法 +2／+2，I01 **90／90**，M10 **520／520**；独立支持包仍 4，导入仍 19。窗口 ABI、状态排序及失败传播待证；正式门不动。

[P29 分区策略与 ETW 通知命令](i01-p29-tail-notifications.md)全文回读后同步[原账](checklist-003.md#i01-task)、[动态](../../reviews/m01-av/index.md#m10-i01-p29-next)：方法 +2／+2，I01 **92／92**，M10 **522／522**；独立支持包仍 4，导入仍 19。策略作用范围、ETW 消费及批顺序待证；正式门不动。

[P30 资源接口声明族](i01-p30-resource-interface.md)全文回读后同步[原账](checklist-003.md#i01-task)、[动态](../../reviews/m01-av/index.md#m10-i01-p30-next)：方法 +0／+0，I01 **92／92**，M10 **522／522**；独立支持包 +1（累计 5），七接口声明单列，导入仍 19。实现与调用方合同待证；正式门不动。

[P31 原文件差集与项目纳入对账](i01-p31-source-reconciliation.md)全文回读后同步[原账](checklist-003.md#i01-task)、[动态](../../reviews/m01-av/index.md#m10-i01-p31-next)：方法净增 +0／+0，I01 **92／92**，M10 **522／522**；I01 独立支持仍 5、导入仍 19。已区分物理同名文件，本文件有效纳入、生产绑定和正式分母待证；正式门不动。

[I01 完整静态收口](i01-managed-frontend-static-closure.md#i01-disposition)全文回读后一次结转：1 原键，既有方法 **92／92**、19 条导入、5 个独立支持包不重计，M10 **562／562**。静态父项已勾；有效纳入、绑定、ABI、映射和运行合同仍 `NeedsEvidence`；见[差集](static-open-difference.md#closeout-delta)和[动态](../../reviews/m01-av/index.md#m10-i01-closeout-next)。

[I01 原定义到 92 框双向反查](i01-original-definition-reverse-delta.md)全文回读后结转：单原键定义分母 92；定义减框／框减定义／重复均 0，定位／Reviewed +0／+0，I01 正式门不动。

<a id="i02-local"></a>
## I02 生成脚本：有限方法与支持账

[P01 参数与输入契约](i02-p01-generator-entry.md)复核对应源码和直接项目边、全文回读后同步[原账](checklist-003.md#i02-task)、[动态](../../reviews/m01-av/index.md#m10-i02-p01-next)：独立支持 +1，方法 +0／+0，I02 已结转方法暂为 0／0（不是零方法判定），M10 **522／522**。工具链、写出失败与有效消费者待证；正式门不动。

[P02 模板块与外部文件分发](i02-p02-generator-blocks.md)全文回读后同步[原账](checklist-003.md#i02-task)、[动态](../../reviews/m01-av/index.md#m10-i02-p02-next)：方法 +4／+4，I02 **4／4**，M10 **526／526**；独立支持仍 1。块终止、头文件形状和输出待证；正式门不动。

[P03 C# 行转换](i02-p03-generator-csharp.md)全文回读后同步[原账](checklist-003.md#i02-task)、[动态](../../reviews/m01-av/index.md#m10-i02-p03-next)：方法 +1／+1，I02 **5／5**，M10 **527／527**；独立支持仍 1。模板分支、跨行状态、输出及 ABI 待证；正式门不动。

[P04 C++ 行输出与脚本对账](i02-p04-generator-cpp-reconciliation.md)全文回读后同步[原账](checklist-003.md#i02-task)、[动态](../../reviews/m01-av/index.md#m10-i02-p04-next)：方法 +1／+1，I02 **6／6**，M10 **528／528**；独立支持仍 1。有效调用与生成闭包待证；正式门不动。

[全静态收口](i02-gencode-static-closure.md#i02-disposition)全文回读后结转：1 原键、6 个既有方法；方法 +0／+0，M10 **562／562**。正式 `NeedsEvidence`；见[差集](static-open-difference.md#closeout-delta)。

<a id="i03-local"></a>
## I03 图形 include 生成项目

[P01 项目与发布合同](i03-p01-graphics-include-project.md)全文回读后同步[原账](checklist-003.md#i03-task)、[动态](../../reviews/m01-av/index.md#m10-i03-p01-next)：支持 +1，方法 +0／+0，M10 **528／528**。有效导入、增量边和消费绑定待证；此为 P01 时点。

[全静态收口](i03-graphics-include-static-closure.md#i03-disposition)全文回读后结转：1 原键、零本地方法；方法 +0／+0，M10 **562／562**。正式 `NeedsEvidence`；见[差集](static-open-difference.md#closeout-delta)。

<a id="i04-local"></a>
## I04 内部 GUID 声明

[P01 声明与直接边](i04-p01-internal-guids.md)全文回读后同步[原账](checklist-003.md#i04-task)、[动态](../../reviews/m01-av/index.md#m10-i04-p01-next)：支持 +1，方法 +0／+0，M10 **528／528**。有效链接、身份与引用合同待证；正式门不动。

[全静态收口](i04-internal-guids-static-closure.md#i04-disposition)全文回读后结转：1 原键、8 条既有活动声明、零本地方法；方法 +0／+0，M10 **562／562**。正式 `NeedsEvidence`；见[差集](static-open-difference.md#closeout-delta)。

<a id="i05-local"></a>
## I05 字符串注解

[P01 条件与只读结果族](i05-p01-string-readonly-annotations.md)全文回读后同步[原账](checklist-003.md#i05-task)、[动态](../../reviews/m01-av/index.md#m10-i05-p01-next)：支持 +1，方法 +0／+0，M10 **528／528**。配置、基础宏与消费者待证；正式门不动。

[P02 指针计数与后续活动注解](i05-p02-pointer-count-annotations.md)全文回读后同步[原账](checklist-003.md#i05-task)、[动态](../../reviews/m01-av/index.md#m10-i05-p02-next)：支持 +1（I05 累计 2），方法 +0／+0，M10 **528／528**。计数单位与条件宏实际含义待证；正式门不动。

[P03 非分析分支注解差集](i05-p03-string-fallback.md)全文回读后同步[原账](checklist-003.md#i05-task)、[动态](../../reviews/m01-av/index.md#m10-i05-p03-next)：支持 +1（I05 累计 3），方法 +0／+0，M10 **528／528**。基础宏、有效配置和分析语义待证；正式门不动。

[全静态收口](i05-string-annotations-static-closure.md#i05-disposition)全文回读后结转：1 原键、零本地方法；方法 +0／+0，M10 **562／562**。正式 `NeedsEvidence`；见[差集](static-open-difference.md#closeout-delta)。

<a id="i06-local"></a>
## I06 标准头聚合

[P01 标准头聚合与条件宏](i06-p01-std-pch-types.md)为既有支持包，只回链。[P02 原生链表 API、分析宏与聚合支持对账](i06-p02-native-api-reconciliation.md)全文回读后一次同步[原账](checklist-003.md#i06-task)和[动态](../../reviews/m01-av/index.md#m10-i06-p02-next)：方法 **+8 已定位／+8 静态 Reviewed**，I06 **8／8**，M10 **536／536**；新增独立支持包 1，I06 累计 2。物理分母不变；M10 完整方法分母仍 `Unknown / MethodInventoryIncomplete`。

[I06 静态收口](i06-static-closure.md#i06-disposition)已全文回读并整包结转：NE01／NE02 静态差集关闭，方法、支持包、物理键均无新增，上述计数不变。I06 静态交付已勾；[NE03／NE04](i06-p02-native-api-reconciliation.md#i06-evidence) 仅作静态递延处置，正式验收仍 `NeedsEvidence`。I06 正式组门、I 域、M10 与全局正式门不勾；四格 `NotRun`，`Stage3=GlobalLocked`。

<a id="i07-local"></a>
## I07 AV schema

[I07 完整职责交付](i07-av-schema-static-closure.md)全文回读后一次同步[原账](checklist-003.md#i07-task)与[动态](../../reviews/m01-av/index.md#m10-i07-next)：原组 1／原物理键 1 完成静态展开；独立支持包 +1（I07 累计 1）；方法 +0／+0，I07 0／0，M10 **536／536**；Confirmed／NotImplemented 均 +0。原物理分母与 `Unknown / MethodInventoryIncomplete` 不变，M12 输出和 M01 方法只回链。

[I07 静态父项](i07-av-schema-static-closure.md#i07-disposition)已勾，NE01／NE02／NE03 静态差集处置闭合；原托管处理但候选专用发布未定位的 9／10／12 不判缺实现。NE04／NE05 仅静态递延处置，正式仍 `NeedsEvidence`；I07 正式组门、I 域、M10 与全局正式门均不勾。四格 `NotRun`，`Stage3=GlobalLocked`。

<a id="i08-local"></a>
## I08 DLL 名称

[I08 完整职责交付](i08-dll-name-static-closure.md)全文回读后一次同步[原账](checklist-003.md#i08-task)与[动态](../../reviews/m01-av/index.md#m10-i08-next)：原组 1／既有物理键 2 静态展开；支持包 +1（I08 累计 1），方法 +0／+0，I08 0／0，M10 **536／536**；Confirmed／NotImplemented 均 +0。原物理分母及 `Unknown / MethodInventoryIncomplete` 不变。

[I08 静态父项](i08-dll-name-static-closure.md#i08-disposition)已勾，NE01／NE02／NE03 闭合；NE04／NE05 正式仍 `NeedsEvidence`，I08、I 域、M10 与全局正式门均不勾。四格 `NotRun`，`Stage3=GlobalLocked`。

<a id="i09-local"></a>
## I09 core schema

[I09 完整职责交付](i09-core-schema-static-closure.md)全文回读后一次同步[原账](checklist-003.md#i09-task)与[动态](../../reviews/m01-av/index.md#m10-i09-next)：1 原组／1 既有物理键静态展开，支持包 +1；两构造器、三个 getter **+5 已定位／+5 有限静态 Reviewed**，I09 **5／5**，M10 **541／541**。Confirmed／NotImplemented 均 +0；不重计投影、M12 输入、引用及消费者；物理分母不变，M10 完整方法分母仍 `Unknown / MethodInventoryIncomplete`。

[I09 静态父项](i09-core-schema-static-closure.md#i09-disposition)已勾，NE01–NE03 闭合；NE04／NE05 正式仍 `NeedsEvidence`，各正式门不勾，四格 `NotRun`，`Stage3=GlobalLocked`。

<a id="i10-local"></a>
## I10 core types compat

[I10 完整职责交付](i10-core-compat-static-closure.md)全文回读后一次同步[原账](checklist-003.md#i10-task)与[动态](../../reviews/m01-av/index.md#m10-i10-next)：1 原组／1 既有物理键，支持包 +1；方法 +0／+0，I10 **0／0**，M10 **541／541**；不重计快照和消费者。Confirmed／NotImplemented 均 +0，物理分母与 `Unknown / MethodInventoryIncomplete` 不变。

[I10 静态父项](i10-core-compat-static-closure.md#i10-disposition)已勾，NE01–NE03 闭合；NE04／NE05 正式仍 `NeedsEvidence`，正式门不勾，四格 `NotRun`，`Stage3=GlobalLocked`。

<a id="i11-local"></a>
## I11 effect 类型

[I11 完整职责交付](i11-effect-types-static-closure.md)全文回读后一次同步[原账](checklist-003.md#i11-task)与[动态](../../reviews/m01-av/index.md#m10-i11-next)：1 原组／1 既有物理键，支持包 +1；两构造器 **+2 已定位／+2 有限静态 Reviewed**，I11 **2／2**，M10 **543／543**。Confirmed／NotImplemented 均 +0，M06 与其他消费者只回链；物理分母及 `Unknown / MethodInventoryIncomplete` 不变。

[I11 静态父项](i11-effect-types-static-closure.md#i11-disposition)已勾，NE01–NE03 闭合；NE04／NE05 正式仍 `NeedsEvidence`，正式门不勾，四格 `NotRun`，`Stage3=GlobalLocked`。

<a id="i12-local"></a>
## I12 HRESULT

[I12 完整职责交付](i12-hresult-static-closure.md)全文回读后一次同步[原账](checklist-003.md#i12-task)与[动态](../../reviews/m01-av/index.md#m10-i12-next)：1 原组／2 既有物理键，支持包 +1；方法 +0／+0，I12 **0／0**，M10 **543／543**。99 共名中 96 共值，3 同名异值；C# 独名 1、头独名 3。Confirmed／NotImplemented 均 +0，物理分母及 `Unknown / MethodInventoryIncomplete` 不变。

[I12 静态父项](i12-hresult-static-closure.md#i12-disposition)已勾，NE01–NE03 闭合；NE04／NE05 正式仍 `NeedsEvidence`，正式门不勾，四格 `NotRun`，`Stage3=GlobalLocked`。

<a id="i13-local"></a>
## I13 DllImport 合同

[I13 完整交付](i13-import-static-closure.md)全文回读并同步[原账](checklist-003.md#i13-task)与[动态](../../reviews/m01-av/index.md#m10-i13-next)：原组 1／既有物理键 1，支持包 +1，导入声明 28 单列；方法 +1／+1，I13 **1／1**，M10 **544／544**。A16、M01、生产副本只回链；完整方法分母 `Unknown / MethodInventoryIncomplete`，Confirmed／NotImplemented 不增。NE01–NE03 静态闭合，NE04／NE05 正式 `NeedsEvidence`，各正式门不勾，四格 `NotRun`，`Stage3=GlobalLocked`。

<a id="i14-local"></a>
## I14 render cs/h

[P01 HRESULT 完整职责](i14-p01-hresult-contract.md)全文回读并一次同步[原账](checklist-003.md#i14-task)与[动态](../../reviews/m01-av/index.md#m10-i14-p01-next)：方法 +5／+5，I14 局部 **5／5**，M10 **549／549**；不重计 I12 常量/支持及 I13 消费者。原物理分母、`Unknown / MethodInventoryIncomplete` 不变；P01 单包不关闭 I14。

[P02 数据／布局](i14-p02-data-layout.md)全文回读并一次同步[原账](checklist-003.md#i14-task)与[动态](../../reviews/m01-av/index.md#m10-i14-p02-next)：支持职责 +1，方法 +0／+0，I14 **5／5**、M10 **549／549** 不变。数据实际布局及消费仍 `NeedsEvidence`。

[P03 接口／消费](i14-p03-interface-consumption.md)全文回读后一次同步[原账](checklist-003.md#i14-task)与[动态](../../reviews/m01-av/index.md#m10-i14-p03-next)：支持职责 +1，方法 +0／+0；两原物理键静态全对账，原物理分母、I14 **5／5** 及 M10 **549／549** 不变，Confirmed／NotImplemented 均 +0。[I14 静态父项](i14-p03-interface-consumption.md#i14-p03-disposition)已勾，NE01–NE03 闭合；NE04／NE05 保持 `NeedsEvidence`，正式组门、I 域、M10 与全局门均不勾。四格 `NotRun`，`Stage3=GlobalLocked`。

<a id="i15-local"></a>
## I15 render types

[完整静态职责](i15-render-types-static-closure.md)全文回读并一次同步[原账](checklist-003.md#i15-task)与[动态](../../reviews/m01-av/index.md#m10-i15-next)：1 组／1 既有物理键，支持包 +1，I15 **0／0**，M10 **549／549**，Confirmed／NotImplemented 均 +0。NE01–NE03 静态父项已勾，NE04／NE05 `NeedsEvidence`；完整分母仍 `Unknown / MethodInventoryIncomplete`，正式门未勾，四格 `NotRun`，`Stage3=GlobalLocked`。

<a id="i16-local"></a>
## I16 SDK 版本

[完整静态职责](i16-sdk-version-static-closure.md)全文回读并一次同步[原账](checklist-003.md#i16-task)与[动态](../../reviews/m01-av/index.md#m10-i16-next)：1 组／2 既有物理键，支持包 +1，两托管 getter +2／+2，I16 **2／2**，M10 **551／551**。NE01–NE03 静态父项已勾，NE04／NE05 `NeedsEvidence`；Confirmed／NotImplemented 不增，完整分母 `Unknown / MethodInventoryIncomplete`，正式门未勾，四格 `NotRun`，`Stage3=GlobalLocked`。

<a id="i17-local"></a>
## I17 WIC private

[完整静态职责](i17-wic-private-static-closure.md)全文回读并一次同步[原账](checklist-003.md#i17-task)与[动态](../../reviews/m01-av/index.md#m10-i17-next)：1 组／1 既有物理键，支持包 +1，方法 +11／+11（7 个共享模板定义、4 个内联），I17 **11／11**，M10 **562／562**。NE01–NE03 静态父项已勾，NE04／NE05 `NeedsEvidence`；Confirmed／NotImplemented 不增，完整分母 `Unknown / MethodInventoryIncomplete`，正式门未勾，四格 `NotRun`，`Stage3=GlobalLocked`。

## 模块验收门

[原键、共享支持与映射补差](module-static-gate-key-and-support-delta.md)：仅第一项维持勾选；本批无新增门勾选。

- [x] [限定组文件路径](module-static-gate-residual.md)：51 组／70 文件均有方法或支持处置路径，组级静态展开差集 0／0；不代完整签名和正式门。
- [ ] 全部纳入原方法独立签名框静态Reviewed；条件分支、共享定义和CandidateOnly去重并说明边界。[仓内原始定义分母](module-original-definition-denominator.md)已全文回读并结转：A 452＋D 1＋C 67＋I 132＝652，定义减框／框减定义／重复为 0／0／0，定位／Reviewed 净增 0／0；有效配置及 CandidateOnly 边界仍静态待证。
- [ ] 非方法支持/生成/构建/资源/schema文件有读取证据、producer/consumer、适用分支和处置；不可核实内容逐项验收。[I03 生效生成／发布](module-support-effective-input-gate.md)缺历史导入及同基线生产→Copy→消费证据，静态待证。
- [ ] 映射缺口/疑似缺实现逐项有搜索范围、原/候选边、反证边界、唯一owner、影响及下一取证动作。
- [ ] NeedsEvidence逐项验收；未闭环保持待证，只有明确静态交付处置决定才可勾对应处置项，不伪造已证或运行通过。
- [ ] inventory↔queue↔checklist↔method/support↔review/issues双向核对无遗漏/重复，父项按子项重算并实际回读。

## 调度边界

C09–C10 为历史清单创建批，不代表方法审查。当前审查只按[唯一串行续接](../../reviews/m01-av/index.md#stage2-evidence-blocker)推进；全部模块阶段二达门前第三阶段全局锁定，达门后仍须独立授权。
不子委派，不终端/脚本/运行/构建/测试/发布，不修改源码、配置或 artifacts；仅写审计文档并实际回读。
