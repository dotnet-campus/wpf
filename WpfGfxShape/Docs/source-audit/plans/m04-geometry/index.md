# M04 core/geometry 第一阶段文件级计划

## 状态与范围

- Stage1PlanReady / FileInventoryComplete：60物理文件、0子目录、37唯一组、6互斥子域。
- 唯一原始范围：`src/Microsoft.DotNet.Wpf/src/WpfGfx/core/geometry/**`，owner=M04，遵守[归属规则](../../inventory/ownership.md)。
- 候选根：`WpfGfxShape/Code/WpfGfxShape`，文件级入口见[mapping](mapping.md)。
- 类型/方法分母Unknown，MethodInventoryIncomplete / InventoryIncomplete；不创建空方法页，不全枚举方法。
- 全组mapping=NeedsEvidence、review=NotReviewed、finding=NoneRecorded（非无缺陷）、第二阶段GateClosed，x86=NotRun、x64=NotRun。
- 原始/候选revision/hash、官方二进制与源码绑定Unknown；没有行为审查、等价或缺实现结论。

## 完整文件与唯一组对账

原始目录递归枚举上限500，实际60文件、0子目录、无截断；分母不来自项目Include或搜索命中。

| 物理清单 | 唯一fileId | 分类 | 完整队列 | 复算 |
|---|---|---|---|---|
| [files-001](../../inventory/m04-geometry/files-001.md) | M04-F001–M04-F060 | NE56/B2/D2 | [queue-001](queue-001.md)，M04-Q01–Q37 | 23对+14单=60文件 |

NE=NeedsEvidence内容/来源待核；Build两项F032/F052；Data两项F014/F043算法说明，正文未解析、适用性待核。
已确认Generated/ThirdParty/Handwritten/Tool/Debug分类行均0，不证明NE中不存在这些来源；全部物理项保留，无静默排除。
文件键为原始根相对实际路径，大小写以物理枚举为准；项目和include的大小写变体不产生额外文件。
清单的唯一组列与队列fileId集合相等，F001–F060恰一次；Q26配F042/F044，F043文档独立Q27。
单文件组Q04/Q08/Q17/Q18/Q19/Q20/Q22/Q23/Q24/Q27/Q30/Q31/Q32/Q33，其余23组各2文件。
文件规划覆盖60/60，不是方法覆盖率；全源物理总数仍Unknown，留待M13全根对账。

| 子域 | 组数/文件数 | 有限拆分顺序 |
|---|---|---|
| N 数值/基础工具 | 5/8 | 类型/工具→精确与区间算术→相交 |
| P 形状/figure/sink | 12/18 | 数据/接口→基类→实例/适配→任务 |
| C 曲线/路径 | 5/9 | 表示/分割→展平→形状适配→路径 |
| T 拓扑/裁剪/分解 | 7/14 | 扫描前置→布尔/面积→填充分解→裁剪 |
| W 笔/描边 | 2/4 | 笔参数→widener/sink→连接/端帽/虚线 |
| S 构建/说明支持 | 6/7 | 配置/包含/源项→文档来源与适用性 |
| 合计 | 37/60 | 每文件唯一域/组 |

每组候选入口、拆分顺序及风险/前置均见queue；[dependencies](dependencies.md)给风险最小证据与外模块owner。
第二阶段每组先建完整详细方法清单，再一次1类或1–5方法，复杂方法单独，大类续拆；文件组不授权整文件无限审查。
头/cpp声明定义、自由函数、构析、模板、宏、运算符、可执行内联及条件分支在正式小批前去重，不预判支持项零方法。

## 已读与证据界限

- 原始仅必要结构读取：geometry.h 1–71、precomp.hpp 1–43、Geometry.vcxproj 1–79、sources.inc 1–35全文，scanner.h 1–55局部。
- 候选项目完整文件枚举定位及Core/Abi类型入口文本搜索；未读方法体，不冒充完整方法映射，详情见mapping。
- 文档/构建项不遗漏；不重复M03源码深审，不读artifacts，不修改生产/测试源码。

## M03交付复核（先于本模块规划）

已回读M03新11文档：三页files、三页queue、index、mapping、dependencies及module-index、README。
同时仅重新递归列resources目录：201文件、0子目录，与三页逐行实际大小写路径一致；未重审M03源码。
fileId区间F001–F071/F072–F141/F142–F201分别71/70/60；队列Q01–Q37/Q38–Q73/Q74–Q105分别覆盖对应区间。
34对+3单、34对+2单、28对+4单，合计96对+9单=201文件/105组，未见重号、漏号或跨组重复。
NE196/G4/B1分类汇总一致；页间导航、计划/清单/队列、候选/风险键与已建外模块计划链接均有目标，无需修正M03清单。
[复核入口](../m03-resources/index.md)保留M03历史交付时的M04后继记录；当前唯一任务以[module-index](../../module-index.md)和[README](../../README.md)为准。

## 交付门与唯一下一任务

- 未决：NE56分类、两文档正文/来源、全部类型/方法/条件变体详细分母、全部候选直接调用链与数值/所有权合同。
- 全部模块阶段一Ready并完成M13根对账后才可开第二阶段；每小批先建方法分母，第三阶段另派修复。
- 交付回读范围：本index、mapping、dependencies、queue-001、files-001，以及更新后的module-index、README；所有新增/改动均须回读。
- 无子委派/终端/脚本/运行/构建/测试/发布/源码修改/artifacts整理；x86/x64=NotRun，ARM64范围NA非Passed。
- M03复核及本M04计划完成、交付回读后，唯一下一阶段一任务：M05 m05-raster，原始`core/sw/**`与`common/scanop/**`；不在本任务启动。
