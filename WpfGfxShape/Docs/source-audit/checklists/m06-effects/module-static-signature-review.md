# M06 仓内签名收口与正式验收余证

<a id="f020-value-records"></a>

## F020 五个值记录定义：独立签名审查

[原差集](module-method-key-reconciliation-003.md#m06-u32x4-key-delta) · [原组](checklist-002.md#j-u32x4-task)。实读 `Collector/C_u32x4.cpp:592–673`、`Public/C_u32x4.h:217–255`，五个定义不受其后 :675 的 `DBG` 分支控制。依赖的 [C_u32x4 移位及分量入口](methods-j-u32x4.md#j-u32x4-shift)、[提取／插入](methods-j-u32x4.md#j-u32x4-remaining)、[交错](methods-j-u32x4.md#j-u32x4-wide-interleave)与 [J-access/L-platform](j-access-group-reconciliation.md#j-access-physical)仅回链。成员值包装依赖有效当前程序与同一登记上下文；不是物理值快照、锁或存储所有权协议。

- [x] `IntValueUnpacker::IntValueUnpacker(C_u32x4 const& src)` · F020:592–599 ↔ F051:224。以成员赋值接收源，置计数零，读取当前程序两个标志存为本对象选择；无空上下文恢复、无独立返回状态。成员赋值不能解释为借用外部原生地址。
- [x] `C_u32 IntValueUnpacker::GetValue()` · F020:601–617 ↔ F051:225。SSE4.1 支取当前下标并后增；否则若避用 MOVD 则走普通按下标读取、同样后增；第三支先保留低分量结果再右移自身向量，不改计数。只比较合法四次读取的分量顺序；前两支下游会掩下标，不能把第五次解释为越界拒绝或三支等价。返回值不借用成员。
- [x] `IntValuePacker::IntValuePacker()` · F020:620–626 ↔ F051:242。置计数零并保存当前程序 SSE4.1 标志，不登记四分量全零或成功状态。依赖同一上下文；字段有包装默认构造不代表值已初始化。
- [x] `void IntValuePacker::AddValue(const C_u32& src)` · F020:628–666（签名 :629）↔ F051:243。快路径首项建结果，后续按当前计数插入；另一支 0/2 暂存、1/3 形成两对，第 3 索引时合并，最后统一递增。超出四次没有独立错误返回：快路径下标由插入体掩码，回退落 `NO_DEFAULT`；不推断诊断实际生效或异常使用的结果。参数只供记录，不取得外部缓冲区所有权。
- [x] `C_u32x4 IntValuePacker::Result()` · F020:668–673（签名 :669）↔ F051:244。只断言计数恰为四，再按值返回现有结果；不复位、不完成未交齐输入、不返内部引用。部分填充不属于有效合同。

**M06 / J-C_u32x4 / VALUE-RECORD-NE01。** 在 `src/Microsoft.DotNet.Wpf` 用两个类全词查到本定义及头声明，未见其它命中；在候选根 `WpfGfxShape/Code/WpfGfxShape` 同词零命中。候选 `Core/SoftwarePixelShaderProgram.cs:130–154` 是浮点寄存器与颜色打包相邻边，不能代替整数四分量记录序列。影响：直接消费者、配置前置、布局 ABI 及候选等价未证；仅在取得绑定资料或直接消费者后验证四个互异整数分量依序打包／解包三种路径，并区分部分结果与对象复用；不执行、不判缺实现。

<a id="m06-static-denominator"></a>

## 双向重算与仓内静态分母

将 [第三批正向集合](module-method-key-reconciliation-003.md#m06-u32x4-key-delta)的五个物理位置逐一映射到上面的五框；五框反查各有本体且均属于原正向集合，F051 的五条声明不入 D 或 R。组内 F020/F051 为 70 个既审本类正文＋一处已核共享诊断正文＋本批五正文＝76；全部 86 组的**已枚举仓内定义投影 D∖R、R∖D 均为空**。本批 +5 静态 Reviewed（此前已定位），不重计 `AssertSSE41`。

按[原文件/队列 86 项反查](../coverage-006-m06.md)、[第一批](module-method-key-reconciliation.md#m06-method-key-reconciliation)、[第二批](module-method-key-reconciliation-002.md#m06-method-keys-002)、[第三批](module-method-key-reconciliation-003.md#m06-method-keys-003)的互斥原组集合汇总；计数是上述集合的投影，不用来反推覆盖。数列按原域的下列分组顺序，不含支持宏模板、重复包含及声明，E-list 的九个具签名宏实例已计。

| 域 | 非零正文成员组（其余原组为零，见原件支持账） | 正文 | 仓内签名键 |
|---|---|---:|---:|
| E | E-list 27 | 27 | 27 |
| J | 支持内定义：typedefs/types 分开，typedefs 4、warp 2、variable 3、access 15、Branch 14、MmValue 21、XmmValue 30；十七值组依原队列 5/6/43/106/8/22/19/53/60/59/56/76/21/35/39/43/42；十六指针组依队列 68/22/51/11/11/11/16/23/31/12/28/12/12/4/12/12 | 1118 | 1117 |
| C | Assemble 20、Coder86 141、ShuffleRegs 7、Program 81、Operator 44、BitArray 11、Register 20、DependencyGraph 36、Bubbler 19、FlowControl 7、Locator 28、Mapper 39、FlushMemory 13、Shuffle 15、Dump 5 | 486 | 475 |
| P | params 1、d3dhal 2、reg 6、rdtrans 5、trans 72、shader 17 | 103 | 103 |
| L | platform 16 | 16 | 16 |
| 合计 | 86 原组／136 物理文件 | 1750 | 1738 |

归并规则：J 的 F020/F084 `AssertSSE41` 两互斥正文合一键；C 的 Coder86 八对、DependencyGraph 两对、Bubbler 一对按各原件合并；Assemble 则一对互斥帧入口减一、共享 `AssembleProgram` 主体的两签名增一。J 三个指针同签名转换仍保留物理限定键，不归并为活动定义；F048、F047、F055、F056 打包和 F066 两条比较都只按物理 owner 计一次。**1738 是此证据口径的仓内静态分母**，不是有效配置实例、未枚举宏展开或产物级完整分母。候选独有入口不进入原分母；本批未单独完成 CandidateOnly 全量枚举。

<a id="m06-static-subgates"></a>

## 按阶段二子条件的处置

- [x] 仓内原始文件的清单、归属与定义／直接支持处置路由可双向追溯（有限静态子项）。
- [x] 已枚举仓内定义的签名与审查证据双向差集清零；分母按本页物理限定键口径确定（有限静态子项）。
- [x] 仓内条件去重和外置配对处置已分账；不把缺少有效绑定的同签名正文视作已合并的活动定义。

以上不替代下列正式子门。

| 子条件 | 实闭范围与未闭范围 |
|---|---|
| 原组展开路由 | [86/136 文件、队列、组及直接支持路由](module-static-closure-review.md#m06-static-closure-review)与本页正文投影实闭；正式 `PendingExpansion=0` 不勾，未形成逐组完整的支持/绑定处置决定。 |
| 原签名静态审查 | 已枚举定义的双向覆盖实闭，F020 五独立框已补；其余沿原框或具名聚合合同，尚未把所有聚合行转成经过反查的独立复选框，CandidateOnly 清单亦未完成，故正式逐签名子门不勾。 |
| 非方法支持 | 直接支持路由已核，配置/PCH、SDK 声明、模板与数据/诊断表按原 owner；见 [E](e-build-pch-physical-review.md#e-build-pch-physical)、[J](support-j.md)、[C](checklist-003.md#c-build-contract)、[P](p-build-pch-physical-review.md#p-build-pch-physical)、[L](checklist-004.md#l-build-task)。不把支持表值当方法，不以项目项推实际编译、生成、有效绑定或来源版本；正式支持门不勾。 |
| 映射与待证 | [C0–C5 原候选边界](../../plans/m06-effects/mapping.md)及原组 NE 留原 owner；本页只追加上述 F020 待证。未完成逐项候选双向、问题/待证反向闭包，也无证据认定缺实现或给出正式放行决定；此两正式门不勾。 |
| 整体反查 | inventory ↔ queue ↔ checklist ↔ 原定义/本地支持路由在仓内范围已对齐，候选/问题/宏展开与正式父条件的完整反查仍留；不勾整体正式门。 |

<a id="m06-acceptance-artifacts"></a>

**未取得的验收材料（不是磁盘不存在断言）：** C0/构建组缺有效工具链/SDK 版本、求值导入、最终编译项/PCH 与预处理清单；C1/C3/C5 缺同目标原／候选构建身份、链接或导出/ABI 与直接消费者绑定记录；C2/C4 缺有效模板/诊断选支与记录到消费的对应，以及既有两趟一致性可复核记录；四格无本轮运行证据。未检查外部产物，不生成产物。由各原 owner 在已有材料出现且另行授权时回接；不阻塞不依赖这些材料的其他模块静态任务。正式父门未勾，`Confirmed`/`NotImplemented` 无新增，四格 `NotRun`，`Stage3=GlobalLocked`，只改 Docs。