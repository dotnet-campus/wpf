# M05 raster 第一阶段文件级计划

## 状态与唯一范围

- Stage1PlanReady / FileInventoryComplete：74物理文件、1子目录、44唯一文件组、8互斥子域。
- 原始根`src/Microsoft.DotNet.Wpf/src/WpfGfx/`，唯一范围`core/sw/**`及`common/scanop/**`，owner=M05；[归属](../../inventory/ownership.md)、[工作流](../../workflow/review-rules.md)已读。
- 候选根`WpfGfxShape/Code/WpfGfxShape/`；实际入口搜索见[mapping](mapping.md)，不由同名或Direct3D9前缀推等价。
- 类型/方法分母Unknown / MethodInventoryIncomplete / InventoryIncomplete；全部mapping=NeedsEvidence、review=NotReviewed、finding=NoneRecorded（非无缺陷）。
- 第二阶段GateClosed；x86=NotRun、x64=NotRun，ARM64范围NA非Passed；不穷尽方法、不行为审查、不修复。

## 完整枚举与唯一归组

两原始目录分别递归枚举，maxResults=500；实际74文件/1子目录，无截断、无排除。

| 子范围 | 文件数 | 子目录 | fileId | 唯一组/页 |
|---|---|---|---|---|
| core/sw直属 | 20 | 不递归子树 | 与swlib合并F001–F043，实际路径逐行保留 | [files-001](../../inventory/m05-raster/files-001.md) |
| core/sw/swlib | 23 | 0更深目录 | 同上，与直属配h/cpp但不合并物理文件 | [queue-001](queue-001.md)，Q01–Q23共23组 |
| common/scanop | 31 | 0 | F044–F074 | [files-002](../../inventory/m05-raster/files-002.md) / [queue-002](queue-002.md)，Q24–Q44共21组 |
| 合计 | 74 | 仅swlib一个 | F001–F074 | Q01–Q44 |

文件键=原始根相对物理路径，保留大小写；项目Include重复/大小写变体不增行。
001页20对+3单=43文件；002页10对+11单=31文件；总30对+14单=74文件/44组。
单文件组Q21/Q22/Q23/Q26/Q31/Q32/Q33/Q34/Q35/Q37/Q38/Q39/Q43/Q44，其余30组各2文件。
两页fileId连续且队列恰各一次，域随组唯一；不以搜索命中或项目编译项作为物理分母。
分类NE72/B2；B为F043/F074两个项目；其余内容/来源待核，PCH/聚合头/.inc全部保留。
已确认Handwritten/Generated/ThirdParty/Data/Tool/Debug行均0，不证明NE中无此来源；不将sodither.inc擅判数据。
文件规划覆盖74/74不是方法覆盖率；全仓物理分母仍Unknown，留待M13根对账。

| 子域 | 唯一组数/文件数 | 有限拆分方向 |
|---|---|---|
| A 栅格/覆盖/裁剪 | 4/8 | 输入与表示→扫描/AA→span消费 |
| B 采样/刷子/缓存 | 4/8 | 采样/来源→实现寿命→缓存失效 |
| T 目标/双缓冲/呈现 | 6/12 | 状态/布局→绘制/更新→呈现与释放 |
| G 软件文字 | 2/4 | run数据→painter→覆盖/写入 |
| P 扫描管线/构建 | 6/11 | 操作接口→构建→执行/失败 |
| O 像素/颜色操作 | 11/13 | 格式/算术→标量/条件变体→输出 |
| I 位图基础/包装 | 4/8 | 身份/布局→锁/保护→所有权 |
| S 初始化/构建/包含支持 | 7/10 | 来源/配置→定义/宏→使用方 |
| 合计 | 44/74 | 每文件唯一组/域 |

队列逐组含候选键、拆分顺序、风险与前置；[dependencies](dependencies.md)列最小证据和外模块owner。
第二阶段每组先完整详细方法清单、签名/分支与声明定义去重，再1类或1–5方法；复杂方法单独、大类续拆。
构析、自由函数、运算符、模板、宏、内联及.inc实际定义均待核，文件组不授权整文件无限审查。

## 已读证据与界限

- M04先回读index全文1–62，files全文1–76、queue全文1–53；核60文件、37组、6域与23对+14单。无重复M04全源码读取。
- 随即补总module-index/README的M04Ready，再进行本M05；M04历史index的M05后继记录保留，当前任务以总入口为准。
- 原始只读结构入口sw.h全文1–84、scanop.h全文1–17、sw.vcxproj全文1–80、scanop.vcxproj全文1–74。
- sw项目未Include的bilinearspan.cpp仍保留；不做行为或构建有效性结论，不因编译项大小写重计文件。
- 候选项目文件列表及类型/关键词实际文本搜索已完成，具体路径/行号、无命中及缺口在mapping；未读方法体，不冒充方法映射。
- revision/hash与官方二进制源码绑定Unknown；候选直接调用链、全部类型/方法/架构分支、NE来源及所有权/像素合同仍待证。

## 交付门与唯一下一任务

本次实际文档：两页files、两页queue、mapping、dependencies、本index及更新的总module-index、README；全部落盘后逐一回读。
不创建空方法清单或审查页，不整理artifacts，无子委派/终端/脚本/运行/构建/测试/发布/源码修改。
所有模块阶段一完成且M13全根对账后才开第二阶段；第三阶段独立问题修复另派。
M05交付回读完成后唯一下一阶段一任务：M06 m06-effects，原始`common/effects/**`及`core/fxjit/**`；本轮不启动。
