# M04 模块级局部对账

[模块验收](index.md) · [权威类进度](class-progress.md) · [唯一调度入口](../../reviews/m01-av/index.md#stage2-evidence-blocker)

## 队列与归属

[物理 inventory](../../inventory/m04-geometry/files-001.md) ↔ [原 queue](../../plans/m04-geometry/queue-001.md) ↔ [清单 001](checklist-001.md) / [清单 002](checklist-002.md) ↔ [既有清单覆盖对账](../coverage-004-m04.md)。沿用既有双向归属基线：Q01–Q20 为 20 组／34 文件，Q21–Q37 为 17 组／26 文件；合计 37 组／60 文件（23 对＋14 单），F001–F060 各归一组。Q26={F042,F044}，Q27={F043}，不把扫描文档并入源码。旧覆盖页中的 PendingExpansion／NotReviewed 是建表时快照，不作为现行静态进度。

<a id="m04-partition-reconciliation"></a>

## R01 · 有限分区账：路径、类、定义与紧凑 review

从动态索引的 Q37 停止点恢复。实际目录与 inventory 的 60 条路径一致；逐页对照 fileId、queue、两页任务及现存组末锚点。下表按 Q 顺序复算现存组末与类账，不逐体重审。`待` 表示支持有路径、正文分母未知，不是零；`0` 仅表示组末已核的本地文本定义为零。数字为既有定义／静态完成类。

| 有限分区 | 组／物理文件 | 按 Q 顺序的组末账（方法或支持） | 已登记定义／类 |
|---|---:|---|---:|
| Q01–Q10 | 10／18 | [42/3](methods-q01.md#q01-closeout) · [6/1](methods-q02.md#q02-closeout) · [3/1](methods-q03.md#q03-closeout) · [5/0](methods-q04.md#q04-closeout) · [26/5](methods-q05.md#q05-closeout) · [22/2](methods-q06.md#q06-closeout) · [16/2](methods-q07.md#q07-closeout) · [待](support-q08.md#q08-closeout) · [53/6](methods-q09.md#q09-closeout) · [138/8](methods-q10.md#q10-closeout) | 311／28 |
| Q11–Q20 | 10／16 | [83/2](methods-q11.md#q11-closeout) · [38/4](methods-q12.md#q12-closeout) · [101/2](methods-q13.md#q13-closeout) · [12/1](methods-q14.md#q14-closeout) · [34/5](methods-q15.md#q15-closeout) · [28/5](methods-q16.md#q16-closeout) · [0](support-q17.md#q17-closeout) · [0](support-q18.md#q18-closeout) · [0](support-q19.md#q19-closeout) · [16/1](methods-q20.md#q20-closeout) | 312／20 |
| Q21–Q30 | 10／15 | [77/1](methods-q21.md#q21-closeout) · [38/4](methods-q22.md#q22-closeout) · [2/1](methods-q23.md#q23-closeout) · [10/1](methods-q24.md#q24-closeout) · [0](support-q25.md#q25-closeout) · [258/18](methods-q26.md#q26-closeout) · [待](support-q27.md#q27-closeout) · [71/2](methods-q28.md#q28-closeout) · [33/1](methods-q29.md#q29-closeout) · [0](support-q30.md#q30-closeout) | 489／28 |
| Q31–Q37 | 7／11 | [2/1](methods-q31.md#q31-closeout) · [11/1](methods-q32.md#q32-closeout) · [0](support-q33.md#q33-closeout) · [15/1](methods-q34.md#q34-closeout) · [201/17](methods-q35.md#q35-closeout) · [39/3](methods-q36.md#q36-closeout) · [78/5](methods-q37.md#q37-closeout) | 346／28 |

四分区小计与[权威类账](class-progress.md)一致，未发现路径漏派、重复 fileId、重复限定类型或组间算术差。29 组有已登记定义，8 组走支持账（6 组零本地体，2 组未解析）；58 个自由定义计入 Reviewed、不计类（分区分别为 8、19、8、23），其余为 1400 个成员定义。此结论限于组末和已知账，不是逐个定义键的全库唯一性或完整覆盖证明。

### 跨组边界与实际差项

- **同一职责不等于同一定义。** Q03 派生轴向裁剪与 Q34 基类分开；Q04/Q12/Q20 的数值助手、Q21 相交谓词、Q26 扫描状态和 Q36 分解输出各留定义组。Q01 求根回引 Q37；Q13/Q28 引弧、Q35 引 bounds，同样不挪 F059/F060。Q26/F042+F044 与 Q27/F043 明确互斥。
- **重复输入不等于重复 owner。** Q18 与 Q33 的 22 个普通编译项按同序映射到同一批物理文件；Q18 另列 F040 PCH Create，Q33 未列，不据此推断最终配置。Q17、Q25 只记包含路径；`Scanner.cpp`/`scanner.cpp` 等字面大小写差异保留，实际解析待证。Q01/Q10/Q11/Q22 的 `MemUtils.h` 共享分配模板留原出处，组内只登记各调用点已有实例；配对声明、包含者、转发引用、候选定位不重复计。Q37 两个类内 friend 仍属自由定义。
- **类型规模不是缺项清单。** 约 106 是排程候选，不可减去 104 得出漏审数。Q05 已记 `_BEZIERCONTROLS` 布局和别名，无显式方法；Q19 两接口仅 12 个纯声明；Q30 六个纯虚声明和一别名无本地体。相比之下 Q23、Q31 有本地构析，各 2 条计入原组。Q19 前向声明 `CCoverageInterval` 不计作 M04 类型定义。
- **路径齐全不等于正式证据齐全。** 组任务均有真实紧凑方法/review/NE 或支持链接；未见独立 M04 review/issues 目录，不为补形式另造空页。现存回链不证明所有定义签名、映射缺口、支持处置和待证记录均达正式验收；未知范围不记为零。旧 inventory/queue 与 coverage 页中的 NotReviewed/PendingExpansion 只按建表快照解释。

## 尾批静态交付基线（历史）

| 范围 | 已登记定义 | 已登记静态完成类 | 对账依据 |
|---|---:|---:|---|
| 接手基线（含 Q36/B01–B03） | 1362 | 98 | Q36 顶点引用和池共 21 条／2 类，不重计 |
| Q36/B04–B15 净增 | 18 | 1 | [F057/F058 组末](methods-q36.md#q36-closeout)：全组 39 条／3 类 |
| Q37/B01–B16 净增 | 60 | 2 | [点与变换](methods-q37.md#q37-points)、[弧](methods-q37.md#q37-arc)；补做写后回读 |
| Q37/B17–B26 净增 | 18 | 3 | [边界](methods-q37.md#q37-bounds)、[求根](methods-q37.md#q37-roots)；[B27 支持](methods-q37.md#q37-closeout)不增定义 |
| **权威累计** | **1458** | **104** | Reviewed／已登记均 1458；Confirmed 0，NotImplemented 0 |

Q36 与 Q37 共 117 个独立物理定义，归 F057/F058/F059/F060；声明、非方法支持、包含者和候选不重复计。队列 37 组均有方法或支持账路径，尾项已登记；只对账文档与本轮新增文本范围，未重新逐体审计前 35 组。

<a id="m04-acceptance-blockers"></a>

## R02 · 正式验收阻碍分簇与恢复顺序

仅汇总既有组末及原 NE，不重审定义、不重新编号；下表的组和合同是取证入口，其他组内 NE 继续有效。同一 NE 涉及多个簇时只做交叉引用，不另立 owner 或计数。

| 阻碍簇 | 原归属与已知边界 | 后续取证与验收条件 |
|---|---|---|
| 资料与适用性 | [Q08-NE01 / F014](support-q08.md#q08-closeout) 仅定位 DOCX 与源码引用；[Q27-NE01 / F043](support-q27.md#q27-closeout) 仅有可辨认片段与源码图号引用，未完整解读 DOC。Q06/Q09/Q26/Q36 的实现不代替资料。 | 各按原文件取得可追溯的版本、完整正文、公式/图示和嵌入内容，再对照适用前提与对应的实现分支，逐项登记支持处置。在此之前仍为 NeedsEvidence，不认定零方法。 |
| 配置绑定与产物 | [Q17](support-q17.md#q17-closeout) 聚合头 → [Q25](support-q25.md#q25-closeout) PCH；[Q18](support-q18.md#q18-closeout) 项目和 [Q33](support-q33.md#q33-closeout) 源清单分别保留声明输入，22 个普通编译项重合，F040 PCH Create 只在项目文本显式列出。Q21 审计宏、Q22 标记配置、Q36 `SCAN_TESTING`/`DBG` 等仅有条件文本。 | 按目标配置核对实际导入、大小写和相对路径解析、PCH 选择和宏值，绑定生效编译项及相关 ABI/符号与产物消费；沿 M13/M11 取证时不迁本地 owner。仅文本一致不能关闭此簇，也不能由项目声明推导任何运行状态。 |
| 行为映射与消费合同 | 数值/曲线沿 [Q21](methods-q21.md#q21-closeout)、[Q07](methods-q07.md#q07-closeout)、[Q37](methods-q37.md#q37-closeout)；扫描与输出沿 [Q26](methods-q26.md#q26-closeout) → [Q19](support-q19.md#q19-closeout)/[Q36](methods-q36.md#q36-closeout)；形状/笔沿 [Q29](methods-q29.md#q29-closeout)/[Q35](methods-q35.md#q35-closeout)。候选入口、声明和同类职责不等于实际调用边或等价。 | 按原 NE 分批补实际生产者/消费者及原↔候选调用链，先核可达输入，再核精度/退化、填充拓扑、输出顺序、生命周期和 HRESULT/部分写入。例：Q36-NE01–02 核 ceiling、索引和失败提交；Q37-NE01–03 分开核变换上界的实际消费者、NaN/弧输出和求根失败回退。无同名命中不判 NotImplemented，静态差异未证实影响不升 Confirmed。 |

**恢复顺序：**资料和配置证据可独立回补；行为按具体调用链先限定静态范围，仅在依赖该资料或配置时等待对应证据。留待运行的合同必须按[验收规则](../rules.md#模块与全局完成门)另行记录已穷尽的静态证据、未证风险和未来任务；本对账不授予运行或静态交付处置。

**对账交付完成，正式验收仍开放。** 完整方法分母仍为 **Unknown / MethodInventoryIncomplete**；不将已有组账回链视为正式 review/issues、支持处置或全模块覆盖闭合。所有正式子门、父门和全局门不动；x86 Managed / x64 Managed / x86 Native / x64 Native 四格 NotRun，Stage3GlobalLocked。M04 待证留原归属，不作为独立 M05 有限静态批的全局前置；涉及具体 M04 合同时仍保留该依赖。唯一续接及领取状态仅见[动态索引](../../reviews/m01-av/index.md#stage2-evidence-blocker)。
