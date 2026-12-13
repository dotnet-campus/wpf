# M10 模块层静态核验

[规则](../rules.md#模块与全局完成门) · [权威账](index.md) · [原队列](../../plans/m10-abi/queue-001.md) · [静态组差集](static-open-difference.md#closeout-delta) · [动态](../../reviews/m01-av/index.md#m10-module-static-verification-next)。本次核验不执行程序，也不把物理组收口当成全部方法与问题收口。

## 已核：原物理组的往返覆盖

| 物理清单 → 队列唯一组 | 队列 → 组页及静态交付逆查 | 组／文件 |
|---|---|---:|
| [001](../../inventory/m10-abi/files-001.md)：A01–A12 各 a/b、A13–A16 各单键 | [001](checklist-001.md)：A01–A16 的静态父项分别回 A 域原键 | 16／28 |
| [001](../../inventory/m10-abi/files-001.md)：D04 a/b、其余单键 | [001](checklist-001.md) 的 D01、[002](checklist-002.md) 的 D02–D07 | 7／8 |
| [002](../../inventory/m10-abi/files-002.md)：C09/C10 a/b、其余单键 | [002](checklist-002.md) 的 C01–C11 | 11／13 |
| [002](../../inventory/m10-abi/files-002.md)：I08/I12/I14/I16 a/b、其余单键 | [003](checklist-003.md) 的 I01–I17；I06–I12 的静态交付框不要求用同一种标题 | 17／21 |

按原键集合回看组页静态交付，51 组无多列或遗漏，70 物理键各归一组。同名 `precomp` 与 `exports` 按物理前缀区分；M12 Generated/processed 的 16 个排除键不是 M10 没有审查路径的文件。页反向合计 17／29＋17／20＋17／21＝51／70。

## 已核：已登记签名和支持的组级汇总

| 域 | 有限签名组数值（其余组走支持/零本地方法处置） | 已定位／已审 |
|---|---|---:|
| A | A01–A11 依次 12、23、115、3、24、41、45、38、19、58、1；A15 7，A16 66；A12–A14 核 PCH、项目和聚合头 | 452／452 |
| D | D01 1；D02–D07 走配置、资源、PCH、导出映射与链接/工程支持 | 1／1 |
| C | C01 1、C02 4、C03 47、C09 15；C04–C08、C10/C11 走 DEF、资源、工程、头及 PCH | 67／67 |
| I | I01 92、I02 6、I06 8、I09 5、I11 2、I13 1、I14 5、I16 2、I17 11；其余走生成、声明、注解、数据及布局 | 132／132 |

汇总 652／652，与 A01 结转后有限账相等。取签名逆查时，A03 显式/宏逐签名回 [P40](a03-p40-shader-placement-reconciliation.md#a03-finite-key-reconciliation)；A02 回[显式对账](index.md#a02-finite-reconciliation)；零方法支持以 D05 的 DEF 映射和 I07 的 schema 为例，符号/字段不是方法。这个核验是组级汇总加回链，不等于逐一复核全部签名、独立签名框和 CandidateOnly 键。

## 未闭：问题与待证的逐项双向核验

- A01 组页 → A01-NE01 → A01 身份/模板证据 → A01 owner；A04 组页 → A04-NE01 → 条件装载、FPU guard、缓存与 ABI；I06 组页可区分 NE01/02 静态处置与 NE03/04 正式递延。上述为已核往返样本，不能替代全模块逐条核对。
- `issues/` 搜 `M10|A04-NE01` 只见 M01-AV-I006 的跨模块支持引用，不能证明 M10 无问题。M10 待证分散在组证据；尚无本模块逐项反查表覆盖全部 owner、影响、下一动作、证据链接与“静态补证/正式递延”的裁决。不能把所有现存 NeedsEvidence 一律算作运行递延，也不能从 652／652 推导 CandidateOnly/未登记方法差集为零。

## 已结转与剩余核验范围

- **此前完整职责已结转：** [A01](module-verification-a01.md)、[A02](module-verification-a02.md)、[A03](module-verification-a03-a11.md#a03-verification)、[A04](module-verification-a03-a11.md#a04-verification)、[A05](module-verification-a03-a11.md#a05-verification)、[A06](module-verification-a03-a11.md#a06-verification)、[A07](module-verification-a03-a11.md#a07-verification)、[A08–A11](module-verification-a03-a11.md#a08-verification)及 [A12](module-verification-a03-a11.md#a12-verification)均已落盘并全文回读。共 **12 组／24 文件、379 个已登记签名**，签名双向差集 **0／0**；56 个既有待证有双向回链且均未关闭（30＋10＋5＋9＋1＋1）。已核候选回边不增本地 CandidateOnly。有限方法总账不变。
- **本批组合结转：** [A13–D07](module-verification-a13-d07.md)全文回读后结转 **11 组／12 文件、74 个既有签名**的覆盖与组级归属。A13–A15 四个编号待证双向回链已核且均开放；A16 与 D01–D07 仅核组级归属，逐包问题差集不作清零。累计已结转组级覆盖 **23 组／36 文件、453 个既有签名**。
- **末批组级结转：** [C01–I17](module-verification-c01-i17.md)全文回读后结转 **28 组／34 文件、199 个既有签名**，含逐组缺口回链，不清零逐包问题。合计 **51 组／70 文件、652 个已登记签名**；组级未结转 **0 组／0 文件、0 个已登记签名**（453＋199＝652，23＋28＝51，36＋34＝70）。
- **问题回链本批结转：** [A16／D01–D07 证据](module-issue-reconciliation-a16-d07.md)已全文回读，8 组／53 包归并为 42 个开放追踪簇；不重复结转组覆盖、签名或支持，也不并入 60 个既有编号待证。随后 [C 全域](module-issue-reconciliation-c01-c11.md)全文回读后结转 11 组／35 包／24 个开放追踪簇；随后 [I01–I05](module-issue-reconciliation-i01-i05.md)全文回读后结转 5 组／40 包／17 个开放追踪簇；末段 [I06–I17](module-issue-reconciliation-i06-i17.md)全文回读后结转 **35 静态处置、24 正式未证**；[整体已登记问题账](module-issue-reconciliation-i06-i17.md#module-issue-reconciliation)双向 **0／0 组**、待反查 **0 组**。
- **真实模块剩余差集：** [候选与问题差集](module-candidate-issue-difference.md)列最小静态工作和正式递延；K9 两条诊断仅核文本归属，不入原分母。候选全集及未登记问题的完整分母仍 `Unknown`。按[唯一续接](../../reviews/m01-av/index.md#m10-module-static-verification-next)鉴别候选静态范围，不执行正式递延。

<a id="disposition"></a>
**只勾模块物理组覆盖子项。** 原组静态差集 **0 组／0 文件**；[仓内原始定义分母](module-original-definition-denominator.md)已回读结转，以[权威实框](index.md#模块验收门)为准，不等于有效原配置、CandidateOnly 或正式分母闭合。正式方法分母仍 `Unknown / MethodInventoryIncomplete`。正式验收、四域正式父框、模块正式父框与全局门不动；四格 `NotRun`，`Stage3=GlobalLocked`。
