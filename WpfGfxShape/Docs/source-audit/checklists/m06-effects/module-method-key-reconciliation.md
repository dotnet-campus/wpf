# M06 仓内方法键双向对账（第一批）

<a id="m06-method-key-reconciliation"></a>

[原组差集](module-static-group-difference.md#m06-static-group-difference) · [仓内组覆盖收口](module-static-closure-review.md#m06-static-closure-review) · [模块权威账](index.md#m06-method-key-local)。只做仓内静态正确性审查；不重新领取组级实现审查。

取 `D` 为既有整文件／整组定义枚举，取 `R` 为原签名框或带签名／位置的已结转审查行。表中坐标表示成员集合，不是以小计相等推差集：`D→R` 每一实体必须命中同一 owner、限定签名和定义位置的审查；`R→D` 只回原枚举实体，声明、使用点、片内旧快照、重复回链和支持宏不进入 R。对同一原件兼作两账的，分别用全范围及排除条款界定 D、用具名审查行界定 R，不能从「全组已审」一句推出相等。仅用既有定义宏实例（如 E-list 的九项），不乘模板实例或包含次数。物理正文位置另存；只在证据表明条件互斥且签名相同时合并，不把跨文件同名／同签名未经绑定的正文合并。

## E、P、L：19 个原组

| 原组 | D 的定位 → R 的落点；反向按同定位归回 | D∖R / R∖D |
|---|---|---|
| E-build、E-pch | [F003/F004/F005 整件](e-build-pch-physical-review.md#e-build-pch-physical)各为配置／包含；两侧均无本地方法项，不吸收含入头。 | ∅ / ∅ |
| E-list | [F001/F002 EOF、F002:47–141 对应表](methods-e-list.md#e-list-life) → 同页 B01–B10：F001 构析、`HrFindInterface`、`Add`、`AddWithResources`、`GetCount/GetCLSID/GetParameterSize`、`GetParameters/GetParamRef`、`GetResourceCount/GetResources/GetResourcesNoAddRef`、`GetTotalResourceCount/GetResource`、`Clear/ReplaceResource`、自由工厂；F002:54 六堆重载、:61 三 COM 实例。反向以定义或宏调用点＋成员定位；声明、基类、`ParamBlock` 不计。 | ∅ / ∅ |
| P-build、P-pch | [F120–F123 逐文件区间](p-build-pch-physical-review.md#p-build-pch-physical) → 传统入口／项目与 PCH 创建／包含支持，皆空方法投影。 | ∅ / ∅ |
| P-public、P-caps、P-d3dtypes、P-shim、P-macros | [F063 仅聚合](checklist-003.md#p-public-contract)、[F116 能力声明](p-caps-group-reconciliation.md#p-caps-reconciliation)、[F117 1–1732](p-d3dtypes-group-reconciliation.md#p-d3dtypes-reconciliation)、[F131 外部声明](p-shim-group-review.md#p-shim-group)、[F119 宏账](p-macros-group-review.md#p-macros-group) → 各自支持；F117/119 的宏与 F131 两个声明皆不回挂方法；F063 引用的 F057/F062 不重计。 | ∅ / ∅ |
| P-params、P-d3dhal | [F057:49 唯一构造](methods-p-params.md#p-params-contract) → 同页勾选；[F118:22、48](p-d3dhal-group-review.md#p-d3dhal-group) → M001/M002 两条已审内联，13 个支持宏不入方法表。 | ∅ / ∅ |
| P-reg、P-rdtrans | [F129:24、52／F130:39、68、98、113](p-reg-group-review.md#p-reg-group) → F129:M001–002、F130:M001–004（后四条回原组签名）；[F127:26、44、57、70、105](p-rdtrans-buffer-review.md#p-rdtrans-buffer) → M001–005。F128 及配对的 F130 声明、F130 两支偏移宏不重计。 | ∅ / ∅ |
| P-trans | [F125:M001–034、F126:M001–038 的签名及定义枚举](p-trans-review.md#p-trans-review) → 同页逐职责合同；惟初账 M014 须再经[主分派收口](p-trans-initialize-dispatch.md#initialize-dispatch)回同一 F125 定义。三个分段不是三键；F126 三纯虚接口与 `GetOppositeComparison` 声明不入 D/R。 | ∅ / ∅ |
| P-shader | [定义枚举及职责路由](p-shader-group-reconciliation.md#p-shader-reconciliation)：F062:M001＋F124:M002–007 → 对象；F124:M008–010 → 图形数据，M001 → DBG（无替代体），M011–012 → 自由辅助，M014/M016 → 会话，M013/M015 → 分派。各原片回该 ID，F062 唯一 owner 不变。 | ∅ / ∅ |
| L-build、L-pch | [F132/F134 传统入口、项目](checklist-004.md#l-build-task)及[F135/F136 PCH 全文](checklist-004.md#l-pch-task) → 零本地方法；F133 的项目项及公共头都只回各自 owner。 | ∅ / ∅ |
| L-platform | [F133:1–288](l-platform-review.md#l-platform-review) → M001–004 会话、M005–010 分配释放、M011–016 诊断锁；`TraceMessage`/`AssertMessage` 体内 DBG 不产生额外定义。J-support/J-warp 声明不入 L 的 D/R。 | ∅ / ∅ |

## C：13 个原组

| 原组 | D 的定位 → R 的落点；反向按同定位归回 | D∖R / R∖D |
|---|---|---|
| C-build、C-pch、C-OperatorFlags、C-OperatorOpcodes | [F093/F101 和 F108/F109](checklist-003.md#c-build-contract) → 配置与 PCH；[F106:276–281](c-operator-flags-metadata-review.md#c-operator-flags-metadata-review)、[F107:277–282](c-operator-opcodes-contract-review.md#c-operator-opcodes-contract-review) → 各自静态表而非方法；F105:331–332 仅表声明。 | ∅ / ∅ |
| C-BitArray、C-Register | [F089](methods-c-bitarray.md#独立签名证据) :35、40、47、55、63、71、76、81、86、108、109 → 同名逐签名框，:107 私有构造仅声明；[F112 原定义列](checklist-003.md#c-register-contract) :153、155、156、158、159、165、167、168、170、171、173、174、179、181、182、185、186 → 本段 Reviewed；:176、177、187 → [三个赋值框](c-register-group-review.md#c-register-group)，:185、186、187 只在真支。 | ∅ / ∅ |
| C-Bubbler | [定义簇](c-bubbler-group-review.md#c-bubbler-group) F090:23、55、120、148、232、240、247、255、261、270、278、286、295、325、336、346 → 16 条已有勾选：链与位置 3、记录间判定 9、跨操作判定 4（含 :255 的 `CanExchange()`，独立于另八个重载）；另[构造 F090:16](checklist-003.md#c-bubbler-contract)及[诊断 F090:136／F091:55](c-bubbler-dbg-review.md#c-bubbler-dbg)。两互斥正文归同一 `AssertValid(COperator*)`；F091:53 只声明。只读限定名复核 F090 的 18 个实体，另加 F091 诊断空体：原账少计一键，校正为 19 个物理正文／18 个签名键；不是新增 Reviewed。 | ∅ / ∅ |
| C-Dump、C-FlowControl | [F095:26、42、61、97、221](c-dump-review.md#c-dump-review) → M001–005，均 `DBG_DUMP`、无回退；[F096 独立枚举 M001–007](c-flow-control-state-review.md#c-flow-control-state) → 状态 M001/M004、[暂存 M002/M003/M006](c-flow-control-staging-review.md#c-flow-control-staging)、[合并 M005/M007](c-flow-control-merge-review.md#c-flow-control-merge)。两组里的 F111 只回声明。 | ∅ / ∅ |
| C-FlushMemory | [F097:1–105／F098:1–134 定义枚举](c-flush-memory-group-review.md#c-flush-memory-reconciliation) → F097:27、90，F098:55、69、74、112、116、123、128 的九框，加[原四框](checklist-004.md#c-flush-memory-task) F098:33、42、61、78；排除仅声明的 :110–111。 | ∅ / ∅ |
| C-Shuffle、C-ShuffleRegs | [F113 组尾](c-shuffle-group-review.md#c-shuffle-group) → 本页 :25、247；依赖 :118、145；容器 :191、197、201、208、223、231、232；生命周期 :345、356、374、391；`ShuffleSpan` 内 DBG 不是新签名。[F114 全件唯一定义](c-shuffle-regs-consumer-review.md#c-shuffle-regs-consumer-review) :25 → 本组消费框，F115:34、44、54、65、66、67 → 该页反链的六框。F111/F115 配对声明不计，F113/F114 不合组。 | ∅ / ∅ |
| C-Assemble | [F087/F088 全体](c-assemble-backend-contract-review.md#c-assemble-backend-contract-review) → [旧七键](c-assemble-record-review.md#c-assemble-record-review)与后端表：F088:111、112、113、125、126、151、152、161、199 九内联和 F087:225 `Place`；F087:28/68 两套互斥 `AssemblePrologue(UINT32,UINT32)` 归一键；F087:145–201 一个共享主体分别回 `AssembleProgram(CProgram*,bool)` 与 `AssembleProgram(CProgram*)`，是两键。F088 纯虚 `Place` 不计。 | ∅ / ∅ |

## J：20 个原组

| 原组 | D 的定位 → R 的落点；反向按同定位归回 | D∖R / R∖D |
|---|---|---|
| J-build、J-collector-build、J-collector-pch、J-types、J-sal | [F006/F007、F009/F027、F029/F030 及 F083/F080 对应全文](support-j.md) → 配置、包含、类型和注解；F083 后备语句宏只记支持，未产生独立方法键。 | ∅ / ∅ |
| J-support、J-operations、J-simd | [F059、F061、F081 各自全文](support-j-public.md) → 声明、枚举列表和条件包含，均无本地定义；F059 的外置接口回 L-platform，不移归属。 | ∅ / ∅ |
| J-warp、J-variable | [F085:179、184](support-j.md#j-warp) → 两条 `WarpPlatformAutoLock` 构析框；[F084:58、59、68](support-j-public.md#j-variable) → `C_Variable` 构造、`GetID`、非 DBG `AssertSSE41` 空体。F084:66 的 DBG 声明回 F020，跨组条件合并留到 J-C_u32x4；`IsInitialized` 声明回 F026，不入本组。此行只闭物理组投影。 | ∅ / ∅ |
| J-typedefs | [F082 全头枚举](j-typedefs-group-reconciliation.md#j-typedefs-physical) :540、550、847、952 → `UlongToPtr`、`PtrToUlong`、`IsRectEmpty`、`HRESULT_FROM_WIN32` 具名审查。前两为 `_WIN64` 函数，反支同名宏及 :950 同名宏不是函数；[早期部分框](support-j.md#j-typedefs-width)只回同键，不当新余差。 | ∅ / ∅ |
| J-access | [F026/F058 整件](j-access-group-reconciliation.md#j-access-physical) → F026:32、66、96、114–151 三委托、195–276 四流接口、339；另 :287、304、358 回[原三框](support-j-public.md#j-access)，:321 回[DBG_DUMP 诊断](dump-handle-review.md#dump-handle-review)。F058、F084 的配对声明反向只归定义；不按调用者重复计。 | ∅ / ∅ |
| J-Branch | [F008 四类枚举](j-branch-group-reconciliation.md#j-branch-physical) → `C_Loop` 构造与两尾项、`C_Branch` 构造与三分支、`C_Control::Call`、`C_Subroutine` 构析与 `Call/Begin/Return/End`；两个原构造框只回同一键，F039 配对声明不入 D/R。 | ∅ / ∅ |
| J-MmValue、J-XmmValue | [F028/F060](j-mmvalue-group-reconciliation.md#j-mmvalue-physical) → :28、43、69 及三族视图（每族按六个类型和 const 区别定位）；[F038/F086](j-xmmvalue-group-reconciliation.md#j-xmmvalue-physical) → F038 构造、赋值、MM 转换、`GetLowDWord/Load64/Store64/SetZero/StoreNonTemporal/StoreNonTemporalMasked`，F086 三族七类型视图。两原账各三个旧框只回同签名；F060/F086 配对声明及 MM 转换的条件声明不计正文。 | ∅ / ∅ |
| J-C_LazyVar、J-C_s32 | [F012/F042](support-j-public.md#j-lazyvar) → F012:26、41、55 和 F042:38、39；[F044](support-j-public.md#j-s32) → :29、30、32、33、35、36。各落原签名框；不含继承成员。 | ∅ / ∅ |
| J-C_f32x1 | [F010/F040 签名表与配对](support-j-public.md#j-f32x1) → F010:27、44、63、79、101、120、137、156、175、196、214、234、259、294，F040:50–55、57–62、64–67、69–72、74–79、81–83 各框。F040:95 的 `UnaryOperation` 仅声明。 | ∅ / ∅ |
| J-C_s16x8、J-C_s32x4 | [F013/F043 EOF 归并](methods-j-s16x8.md#j-s16x8-closeout) → F043:45、46、48、49 四内联、F013:27、46 两助手及 :73、107 两移位；[F014/F045 独立位置表](j-s32x4-group-reconciliation.md#j-s32x4-physical) → [初片、数值片及引用片各框](methods-j-s32x4.md#j-s32x4-first)，以定义位置反查（尤其 F045:58 的引用比较不等于 :85 声明；:83–84 亦排除）。 | ∅ / ∅ |

## 余差与续接边界

本批实际双向通过 52/86 个原组（E 3、J 20、C 13、P 13、L 3），这些组的表内双向差集均为空。另有 **34 组的方法键对账未结转**，不把未知写成零，也不是重开仓内组级覆盖。C 余 **C-Operator、C-Program、C-DependencyGraph、C-Locator、C-Mapper、C-Coder86**；J 余 **J-C_f32x4、J-C_u128x1、J-C_u16x4、J-C_u16x8、J-C_u32、J-C_u32x2、J-C_u32x4、J-C_u64、J-C_u64x1、J-C_u64x2、J-C_u8x16、J-C_u8x8** 和全部 16 个 J 指针组（[原组表：J-PVOID 及 J-P_f32x1 至 J-P_u8x8](module-static-group-difference.md#m06-static-group-difference)）。全模块两方向差集的键数、完整方法分母仍 `Unknown / MethodInventoryIncomplete`。

上述为第一批截止快照；C 余六组及 J 连续四个值组已在[第二批](module-method-key-reconciliation-002.md#m06-method-keys-002)结转，[现行余差](module-method-key-reconciliation-002.md#m06-method-keys-002-remainder)以该页为准。J 指针跨文件同签名（F032/F065、F036/F072、F037/F074）且未证互斥者须保留各物理正文；不得把配对声明、F064 共享模板或跨 owner 引用重复计数。正式调度只见[唯一动态](../../reviews/m01-av/index.md#stage2-evidence-blocker)。

**正式静态余差：** 候选 C0–C5 双向映射、跨组绑定与支持、有效配置/预处理、ABI 与两趟一致性、已登记语义线索仍待证；未检查外部产物、未执行或生成机器码。无新增方法审查、正式类型闭包、`Confirmed` 或 `NotImplemented`；不勾正式父门，四格 `NotRun`，`Stage3=GlobalLocked`。
