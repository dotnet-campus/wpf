# M08 device 第一阶段文件级计划

## 范围与状态

R=`src/Microsoft.DotNet.Wpf/src/WpfGfx/`；唯一owner=M08，范围`core/hw/**`及`common/DirectXLayer/**`。
FileInventoryComplete：197物理文件、10子目录、126唯一逻辑组、9互斥子域，无排除。
Stage1PlanReady / M08Ready只指文件规划；类型/方法Unknown / MethodInventoryIncomplete / InventoryIncomplete。
全部mapping=NeedsEvidence、review=NotReviewed、finding=NoneRecorded（非无缺陷）；第二阶段GateClosed。
x86=NotRun、x64=NotRun；ARM64范围NA非Passed；无语义审查或修复。

## 先落清单，再规划

先完整递归枚举两个根（各maxResults=500，无截断提示），再落盘三页清单，然后写候选、风险、有限队列及本索引。

| 清单页 | 物理分母/唯一组 | 范围 |
|---|---|---|
| [files-001](../../inventory/m08-device/files-001.md) | 55/31 | H01–H42，除H07–H14、H33–H35 |
| [files-002](../../inventory/m08-device/files-002.md) | 72/38 | H43–H80 |
| [files-003](../../inventory/m08-device/files-003.md) | 70/57 | H81–H84、S01–S17、X01–X36 |
| 合计 | 197/126 | 每个fileId及物理路径仅一次 |

core/hw直属133、ShaderAssemblies树12、shaders树16=161；DirectXLayer 36，总197。本轮删除21条悬空清单行及11个空组，其他ID保留，见[Part 02](../../inventory/reconciliation/part-02-m05-m08.md)。
两根各5子目录，共10；根目录本身不计子目录。精确各目录及分类对账在清单003。
NE176/B4/D6/T10/TPL1=197；这是来源/角色初分类，非语义纳入分母。
第三方/生成来源未知显式保留，DirectXLayer模板/特化与SDK依赖不得混作第三方整体排除；见dependencies。

## 互斥子域与组

| 域 | 文件/组 | 唯一组集合（H编号） |
|---|---|---|
| D 设备/资源/状态 | 26/13 | 01/02/03/17/18/20/39/40/47/57/67/76/77 |
| T 硬件文字 | 4/2 | 05/06 |
| B 画刷/色源/缓存 | 39/21 | 27/28/29/30/31/32/36/37/38/41/48/49/50/53/54/55/64/65/66/71/72 |
| P 几何/管线/顶点 | 18/10 | 04/19/21/26/51/52/56/74/75/83 |
| S 根shader实现 | 16/8 | 43/45/58/59/60/61/62/63 |
| R 硬件目标/回退 | 18/9 | 15/16/42/46/68/69/70/73/82 |
| A 配置/诊断/数据 | 12/10 | 22/23/24/25/44/78/79/80/81/84 |
| Q shader源/工具/模板 | 28/17 | S01–S17（非H组） |
| X DirectXLayer | 36/36 | X01–X36 |
| 合计 | 197/126 | H73组133文件+S17组28文件+X36组36文件 |

[queue-001](queue-001.md)逐行覆盖H73组133文件；[queue-002](queue-002.md)逐行覆盖S17/X36组64文件。
每组有候选键、风险/前置、有限拆分方向；一对h/cpp只是归组，不是方法去重结果。
[候选mapping](mapping.md)只证明实际文件名定位；[dependencies](dependencies.md)说明owner、模板/第三方/生成分类及风险证据门。
详细方法分母留第二阶段正式小批前；一类或1–5方法，复杂方法单独，大类续拆，不把文件队列当整文件无限授权。

## 实际证据与限制

- 先全文回读M07清单/index/mapping/dependencies/queue-001及总module-index，补README的M07Ready和M08唯一任务，再回读README与module-index完成M07收尾。
- 阅读workflow/review-rules、inventory/ownership、source-baseline全文；两原根完整枚举，没有读取大量实现。
- DirectXLayer仅结构文本搜索与factory.hpp全文1–20；shader仅ShaderAssemblies/readme.txt全文1–18；范围及分类证据见dependencies。
- 候选仅在C=`WpfGfxShape/Code/WpfGfxShape/`递归按Direct3D9文件名定位；未读候选完整方法体、未追调用链，不认定方法映射/等价/缺实现。
- 无原完整签名/类型分母，未把路径或模板声明当SourceLocated；来源/生成角色不足处保持NeedsEvidence。
- revision/hash、候选dirty、官方二进制对应仍Unknown；运行身份未冻结，不借用历史结果。

## 交付回读与唯一后继

交付8份新文档：清单3页、mapping、dependencies、队列2页、本index；修改README和module-index。
全部文档落盘后逐一最终回读；工具字符上限截断则续读直到文件末尾，最终统计以本轮路径对账修订后的197/126为准。
所有模块阶段一及M13根对账之前第二阶段GateClosed；无空方法页/审查页/问题单；第三阶段修复另派。
本轮禁止项全部未执行：子委派、终端、脚本、构建、测试、发布、运行、源码修改、artifacts整理。
唯一下一阶段一任务：M09 m09-targets，原始`core/targets/**`和`core/meta/**`；本轮不启动。
