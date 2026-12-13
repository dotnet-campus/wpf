# M06 仓内方法键双向对账（第二批）

<a id="m06-method-keys-002"></a>

依[上一批](module-method-key-reconciliation.md#m06-method-key-reconciliation)和[唯一动态](../../reviews/m01-av/index.md#stage2-evidence-blocker)，先 C 余六组，再按原队列处理 J 的连续四个未结转值组。`D` 为独立物理定义枚举及条件关系，`R` 为原已审签名或具名、具位置的合同行。以下用文件、定义起点（原件某些定位含注解或注释）、限定类型与签名关联两侧；每个坐标只回其原证据实体。区间只取该行所列定义或签名族，不把注释／数据／声明当成员。未复领旧审查；只为已有歧义核对个别签名行。所有差集均以成员对应为依据，小计只是结果。

## C 余六组

### C-Operator：F104/F105

- D 入口枚举取[原组](checklist-003.md#c-operator-contract)：F104:16 构造回原构造框；F104:68、243、382、479、522 对应 F105:167、164、165、166、163，逐个落在[特殊](c-operator-irregular-dispatch-review.md#c-operator-irregular-dispatch-review)、[三个标准](c-operator-standard-dispatch-review.md#c-operator-standard-dispatch-review)、[通用](c-operator-generic-dispatch-review.md#c-operator-generic-dispatch-review)合同，反向只归 F104。三个标准入口不与通用入口合并。
- F105:174、179、184、189、194、199、204、209、214、219、224、229、234、239、245、250、265、270、275、280、286 回原组 21 条具名元数据审查；291–294、297–300、303–306 分别为 XMM、条件 MMX、GPR 的结果／三操作数访问器。F105:169、255、260 ↔ [末三访问器](c-operator-record-tail.md#c-operator-record-tail)；:362、379 ↔ 同页 `CInstruction`、`CConnector` 构造。反向排除 F105 的配对声明、仅字段记录及三表声明；F104 本地静态表亦不入方法键，F106/F107 不重计。
- `D∖R=∅；R∖D=∅`，44 个签名键。正文内条件和表不产出新键。

### C-Program：F110/F111

- F110 D 按物理分区投影：:31、60、69、130、164 ↔ [原五个定义框](checklist-003.md#c-program-keys)；:199、205、250–293 内三种 `SnapData`、:295、325、348、391 ↔ [收集定义表](c-program-collection-review.md#c-program-collection)；:412 ↔ [阶段入口](c-program-stage-review.md#c-program-stage)；:472、521、577、837、870、894 ↔ [工作列](c-program-reduction-worklist-review.md#c-program-reduction-worklist)；:618、679 ↔ [赋值](c-program-assignment-review.md#c-program-assignment)；:777 ↔ [载入折叠](c-program-load-fold-review.md#c-program-load-fold)；:920、1051、1149 ↔ [地址记录](c-program-address-ir-review.md#c-program-address-ir)；:1213 ↔ [按位](c-program-andnot-review.md#c-program-andnot)；:1297、1337 ↔ [区间](c-program-interval-review.md#c-program-interval)；:1371 ↔ [常量归并](c-program-constant-pool-review.md#c-program-constant-pool)；:1432 ↔ [编排合同](c-program-assemble-contract-review.md#c-program-assemble-contract-review)，诊断截面仅回同一键。
- F111 D 的原物理范围由[原组](checklist-003.md#c-program-contract)和[输出余项登记](c-program-output-boundary.md#c-program-output-boundary)限定：三个 `uu32x*::operator==` (:35、44、54)、模板构造 (:67)、初始化标记与客户端数据 (:291、297、320、321) ↔ 原框；七个普通模板成员 (:76、80、84、88、92、138、142) 和 14 个读取者 ↔ [状态读取表](c-program-state-storage-review.md#c-program-state-storage)，读取者按该表三行的限定名定位，`GetArgument1ID` 只有宏假支，`GetRegType` 条件在体内。`GetFinalCount` 与 `GetFinalLocation` 实为 :138/:142（原摘录区间不精确）；不与 :134 的 `GetAddressDelta` 合并。
- F111:113、123、134 ↔ [三个末项](c-program-output-record-review.md#c-program-output-record-review)，模板按物理正文计一次。F111:220–226、228–231、233–234 按每行的右项类型与 F111:310–318 的 `AllocMem/WasOverflow` ↔ [收集表的头内转接](c-program-collection-review.md#c-program-collection)；四个条件快照重载独立。:324、325 ↔ [两个 DBG_DUMP 句柄](dump-handle-review.md#dump-handle-review)，不吸收 F026 交接和 F095 诊断。反向排除 F111 所含其它组的声明（F094/F095/F096/F113），原声明、模板实例、数据成员和阶段诊断片不另立键。
- `D∖R=∅；R∖D=∅`，F110 32、F111 49；后端配置与两趟一致性不由此确认。

### C-DependencyGraph：F094

[整件枚举](c-dependency-graph-group-reconciliation.md#c-dependency-graph-group)投影至以下不重叠位置；每个位置反查原片具名签名，而非恢复为 F111 的同名声明：

| D 中物理实体 | R 落点 |
|---|---|
| :35、221 | [分区及建图入口](c-dependency-graph-span-entry-review.md#c-dependency-graph-span-entry) |
| :281、287、303、313、318、1429 | [集合类](c-dependency-graph-worklists-review.md#c-dependency-graph-worklists)，两个 `AddTodo` 分属不同限定类／参数 |
| :348、413、642、738、832、883 | [提供者及变量流](c-dependency-graph-variable-flow-review.md#c-dependency-graph-variable-flow) |
| :499、516、523、546、574、581 | [链接](c-dependency-graph-link-review.md#c-dependency-graph-link) |
| :471/:496；:605/:630 | [两对互斥诊断](c-dependency-graph-dbg-review.md#c-dependency-graph-dbg)：`AssertValidLink(Link*)`、`AssertValidSpanLink(SpanLink*)` 各一签名、两正文 |
| :930、975、1029、1108 | [记录重接及移除](c-dependency-graph-group-reconciliation.md#c-dependency-graph-group) |
| :1146、1187、1239、1268、1290、1307、1353 | [指令节点及连接](c-dependency-graph-instruction-records-review.md#c-dependency-graph-instruction-records) |
| :1487 | [距离查询](c-dependency-graph-distance-review.md#c-dependency-graph-distance) |

`D∖R=∅；R∖D=∅`，36 正文／34 签名键。内嵌 `DBG` 检查、体内 `_AMD64_` 条件、F105 构造及 F113 挂钩不计。

### C-Locator、C-Mapper

| 原组与独立枚举 | D→R 的分配与逆向边界 |
|---|---|
| C-Locator：[F099/F100 整件](c-locator-record-review.md#c-locator-record) | F099:40、41、45、50、55、59、63、68–71（`CVarState`）及 :108（`CLocator::Init`）回同页签名；:151、204、235、256、285、316 回[六个状态更新](c-locator-transition-review.md#c-locator-transition)；:365、393、418 回[作用域](c-locator-scope-review.md#c-locator-scope)；:444、461、477、495、515、534 与 F100:59 构造回[原七框](checklist-003.md#c-locator-contract)。F099 的 :68–71 旧时也作访问器旁证，只回 `CVarState` 各定义，不与 `CLocator` 的同名访问器重数；F100 的其余配对、`CLocatorState` 及 F112 访问器不计。 |
| C-Mapper：[F102/F103 整件](c-mapper-group-reconciliation.md#c-mapper-reconciliation) | F102:25、908、919、936 ↔ [状态](c-mapper-state-review.md#c-mapper-state)；:147、162、193、207、229、262、270 ↔ [上下文七键](c-mapper-history-review.md#c-mapper-history)，:235 ↔ [第八键](c-mapper-context-location-review.md#c-mapper-context-location)；:302、380、466、540、564、582 分别回[阶段](c-mapper-entry-review.md#c-mapper-entry)、[循环](c-mapper-loop-review.md#c-mapper-loop)、[分支](c-mapper-branch-review.md#c-mapper-branch)、[子例程三键](c-mapper-subroutine-review.md#c-mapper-subroutine)。F102:616、715、962、1022、1564、1595、1073、1112、1650、1664、1678、1691、1487、1150、814 各回整件页对应的具名合同；F103:65、66、76、77、110 回[原五框](checklist-003.md#c-mapper-contract)，:85 回状态页 `GetRegisterGroup`。逆查 F103:67 的 `GetVarOffset` 声明回 F102:908，不另立键；体内条件及 `offsetof` 宏不计。 |

两组分别 `D∖R=∅；R∖D=∅`，28 和 39 个键，无配置或运行推断。

### C-Coder86：F092

- [原记录与计数](c-coder86-record-review.md#c-coder86-record-review)的 D → R：:52、60、68、75、83、91 六个 `memptr` 参数签名，按原矩阵的六行分别回 `dword/mmxword/xmmword` 三列各自构造（不同限定类型不合并）；:536、542、543 回构造和两个计数框。:538–541 四条纯虚接口及 F088 派生实现不计。
- [后端定义簇](c-coder86-backend-contract-review.md#c-coder86-backend-contract-review)原列以位置落回该页具体合同，反向只回以下集合：:549、571、630、751、756；:787、792、797、802、806、810、815–817、819、820、840；:842–847、850–855、857–862、865–866、869–872；:875–876、880–881、884–885、887、889、901、912–915、919–922；:926、934、942、950、958、965、975、983、988；:1006–1009、1011–1012、1014–1016、1018–1020、1022–1023；:1029、1033、1037、1042–1044、1046–1047、1049–1050、1052–1053、1055–1056、1058；:1063–1064、1067、1069–1070、1072–1074、1076–1078、1080、1082–1083、1087、1091、1096、1103。向量簇 :1048/:1054 是空行，不是审查成员，原连续区间应读为上述离散位置；:867 是注释而非 `test` 定义。
- 条件映射（每对均保存两个正文）：:850↔857 `addImmWhole`，:851↔858 `orImmWhole`，:852↔859 `andImmWhole`，:853↔860 `subImmWhole`，:854↔861 `xorImmWhole`，:855↔862 `cmpImmWhole`，以上六对均 `(RegGPR, UINT32)`；:875↔880 `inc(RegGPR)`、:876↔881 `dec(RegGPR)`。`:820 movImmWhole` 是同签名同主体内分支，仅一正文；只出现于一侧的定义仍保留该条件，不虚构替代体。
- `D∖R=∅；R∖D=∅`：141 正文／133 签名键。定位校正不增 Reviewed；原静态差异线索及两趟／实际选支未验收。

## J 连续四组：按原队列先值类

| 原组与 D | R 落点及反向排除 |
|---|---|
| J-C_f32x4：[原签名窗](checklist-001.md#j-f32x4-task)，F011/F041 | F011:26、43、62、81、103、118、545、562、589、677、702 ↔ [布局与访存](methods-j-f32x4.md#j-f32x4-layout-memory)；:137、146、165、186、204、224、235、269、303、349、600、647 ↔ [普通运算及助手](methods-j-f32x4.md#j-f32x4-ordinary)；:367、378、424、467、522、712、749、768 ↔ [转换余片](methods-j-f32x4.md#j-f32x4-remainder)。F041 内联限定 `C_f32x4`：:55–64、70–71、74–79、81–84、86–96、98–101、107–108、110–116、118–124、126–136、138–141、149–154、172 各回其签名框；:70/71、107/108 分别区分两重载，前置注释不占键。F041:142/143 只回 F066:99/100，不能倒灌本组；其余配对声明回 F011。31＋75 个本地键。 |
| J-C_u128x1：[F015/F046 整件与收尾](methods-j-u128x1.md#j-u128x1-closeout) | F015:28、45、63、72、91、109 ↔ 六个源内构造、赋值、二元／混型／复合／引用助手签名，F046:32–33、52–55 仅配对；F046:30 为空构造、:35–37 整数值、:39–41 浮点值、:43–45 复合、:47–49 引用，反查相同操作名不同参数，F068 下游不计。6＋13 个本地键。 |
| J-C_u16x4：[F016/F047 物理收口](methods-j-u16x4.md#j-u16x4-closeout) | F016:30、47、67、87、107、126、147、165、185、221、249、270、301、331 逐项回本页构造、助手、乘法及移位签名；F047:45、53–58、60–61、63–65、69–73、75–76、78–80、84–88、90–94、96–100 回本页内联（值/静态/引用和赋值分别落框），:119–120 回 [C_u32x2 的两个限定重载](methods-j-u32x2.md#j-u32x2-pack)；F050:69/80 只是配对。逆向 F047:66、67、81、82 的四个外置声明回 F056；:106 仍待绑定；两类声明均不占本组定义。14＋39 个本地键；F016 的条件与 F047 的包含条件各按原账。 |
| J-C_u16x8：[F017/F048 物理收口](methods-j-u16x8.md#j-u16x8-closeout) | F017:28、46、65、86、106、125、146、164、184、213、247、280、327、372、391 → [分量复制及源助手](methods-j-u16x8.md#j-u16x8-replicate)与[重排两框](methods-j-u16x8.md#j-u16x8-shuffle)。F048:45、53–59、61–62、64–66、70–75、77–78、80–82、86–91、93–98、100–104、114–115 对应布局、不同右项及复制原片（:64–66/:80–82 是[具名加宽表](methods-j-u16x8.md#j-u16x8-widening)）；:127/:128 ↔ [两个已审 `C_u32x4` 打包](methods-j-u16x8.md#j-u32x4-pack-physical)而非 F051。反查 :67、68、83、84 的配对到 F055；:107 不入定义分母。15＋45 个本地键。 |

四组各自 `D∖R=∅；R∖D=∅`，上述跨组签名仅建立原物理归属，不能消除未领取组的余项。

<a id="m06-method-keys-002-remainder"></a>

## 第二批截止快照

[第三批现行余差](module-method-key-reconciliation-003.md#m06-method-keys-003-remainder)取代下述续接快照。

两批共 **62/86 原组**（E 3、J 24、C 19、P 13、L 3）的方法键仓内双向核验在各自范围通过。组级覆盖仍 86/86、组级差集 0。余 **24 组**均在 J：八个值组 `J-C_u32`、`J-C_u32x2`、`J-C_u32x4`、`J-C_u64`、`J-C_u64x1`、`J-C_u64x2`、`J-C_u8x16`、`J-C_u8x8`，以及 [J-PVOID 至 J-P_u8x8 的全部 16 指针组](../../plans/m06-effects/queue-001.md#L47)。正式调度仅见[唯一动态](../../reviews/m01-av/index.md#stage2-evidence-blocker)；后续值组先核跨组 `C_Variable::AssertSSE41()` 的两个条件正文，再依各组原归属结转，不复领已通过的物理组投影。

全模块方法分母与双向键差集仍 `Unknown / MethodInventoryIncomplete`；候选 C0–C5、跨组支持及绑定、有效配置／预处理、ABI、两趟一致性、已登记语义线索仍待证。新增 Reviewed、正式类型闭包、Confirmed、NotImplemented 均为 0。正式门不勾，四格 `NotRun`，`Stage3=GlobalLocked`。只写 Docs，未执行或检查外部产物，未生成机器码。
