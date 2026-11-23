# M06 effects 第一阶段文件级计划

## 状态与唯一范围

- Stage1PlanReady / FileInventoryComplete：136物理文件、5子目录、86唯一逻辑组、5互斥子域。
- R=`src/Microsoft.DotNet.Wpf/src/WpfGfx/`；唯一原始范围`common/effects/**`与`core/fxjit/**`，owner=M06。
- 类型/方法分母Unknown / MethodInventoryIncomplete / InventoryIncomplete；方法清单尚未建立，不以目录存在写SourceLocated。
- 全部mapping=NeedsEvidence、review=NotReviewed、finding=NoneRecorded（非无缺陷）；第二阶段GateClosed。
- x86=NotRun、x64=NotRun；ARM64范围NA非Passed；本轮仅规划，不作语义审查或修复。

## 清单与精确物理分母

两范围分别递归枚举maxResults=500，无截断；Collector/Public/Compiler/PixelShader另逐目录枚举maxResults=150，无截断。

| 物理子范围（相对R） | 文件数 | 更深子目录 | fileId/清单 |
|---|---|---|---|
| common/effects | 5 | 0 | F001–F005，[001](../../inventory/m06-effects/files-001.md) |
| core/fxjit直属 | 2 | 不含下列五子树 | F006–F007，001 |
| core/fxjit/Collector | 31 | 0 | F008–F038，001 |
| core/fxjit/Public | 48 | 0 | F039–F086，[002](../../inventory/m06-effects/files-002.md) |
| core/fxjit/Compiler | 29 | 0 | F087–F115，[003](../../inventory/m06-effects/files-003.md) |
| core/fxjit/PixelShader | 16 | 0 | F116–F131，003 |
| core/fxjit/Platform | 5 | 0 | F132–F136，003 |
| 合计 | 136 | fxjit五子目录，无更深子目录 | 38+48+50；无排除 |

fxjit131=2+31+48+29+16+5；effects5；136/136只是文件规划覆盖。
分类NE125/B11：NE=NeedsEvidence、B=Build，全部保留；已确认Handwritten/Generated/ThirdParty/Data/Tool/Debug各0，不代表NE没有这些来源。
文件键为R下规范相对物理路径，保留大小写；项目多次Include、包含大小写差异不增行。
NE均纳入后续来源/类型/方法盘点，构建文件纳入配置合同；PCH/SDK样式头/诊断/宏/内联不静默排除。
全仓物理与方法分母仍Unknown；M13根对账前不外推全根完整。

## 唯一归组与有限队列

| 逻辑子域 | 组数 | 文件数 | 有限队列与拆分方向 |
|---|---|---|---|
| E 效果列表及本地支持 | 3 | 5 | [001](queue-001.md)：布局/配置→列表构析→添加/读取/资源寿命 |
| J 收集器/值/指针与JIT公共支持 | 48 | 78 | 001：配置/类型→上下文→值/指针/分支 |
| C IR/编译/调度/编码 | 19 | 29 | [002](queue-002.md)：表示→阶段不变量→调度/分配→发射 |
| P 参数/像素程序与翻译支持 | 13 | 19 | 001参数/聚合2组2文件；002其余11组17文件 |
| L 平台支持 | 3 | 5 | 002：配置/包含→平台分配/保护/释放 |
| 合计 | 86 | 136 | 001页53组85文件+002页33组51文件 |

三页文件清单每行唯一组；队列每组唯一行；50对+36单=136文件/86组。
F001–F136连续；001队列覆盖F001–F086除F062，002队列唯一接收F062与F087–F136。
跨Collector/Public及PixelShader/Public配h/cpp仅逻辑聚合，不改物理owner或重计原方法。
每组都有候选键、拆分方向、风险与前置；候选实际入口/缺口在[mapping](mapping.md)，外模块与风险在[dependencies](dependencies.md)。
正式小批前完整枚举原签名/定义/条件分支，声明定义及内联去重，再一类或1–5方法；复杂方法单独、大类续拆。
文件组不是整文件无限审查授权；共享候选不复制原方法，问题主单唯一。

## 已读证据与边界

- 先回读M05最终mapping全文1–31、index全文1–60及总module-index/README；补M05Ready和最终mapping回读说明，完成上任务入口收尾。
- 已读[review-rules](../../workflow/review-rules.md)、[ownership](../../inventory/ownership.md)、[source-baseline](../../source-baseline.md)全文，遵守三阶段门与唯一owner。
- 原始只读结构/接口：effects/effectlist.h全文1–146；fxjit/Public/public.h全文1–16、SIMDJit.h全文1–64；fxjit/fxjit.props全文1–7、Directory.Build.Props全文1–4。
- 上述只用于接口/包含/架构与风险规划，不是方法体语义审查；其他原文件仅实际物理枚举。
- 已取得候选项目完整文件清单；实际类型/关键词搜索根、表达式、行号与无命中边界见mapping；未读取候选完整方法体或追踪调用者。
- SIMDJit.h架构分支及跨目录定义/声明、PVOID物理大小写保留；SDK样式头来源仍NeedsEvidence。
- revision/hash、官方二进制与源码绑定、完整方法和候选合同皆待证；不判缺实现、不产生等价/覆盖率结论。

## 交付门与唯一后继

本次新增8份：files三页、queue两页、mapping、dependencies、本index；更新总module-index与README两份。
全部新改文档落盘后逐一全文回读（包括本index）；再更新并回读总入口，完成后才报告M06Ready。
无空方法页/审查页/问题单，无子委派/终端/脚本/源码修改/构建/测试/发布/运行/artifacts整理。
所有模块第一阶段及M13根对账完成前第二阶段GateClosed，第三阶段问题修复另派。
本M06回读完成后唯一下一阶段一任务：M07 m07-text，原始`core/glyph/**`；本轮不启动。
