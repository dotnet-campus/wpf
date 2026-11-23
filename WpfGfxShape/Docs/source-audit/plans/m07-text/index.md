# M07 text 第一阶段文件级计划

## 状态与唯一范围

- Stage1PlanReady / FileInventoryComplete：13物理文件、0子目录、8唯一逻辑组、4互斥子域。
- R=`src/Microsoft.DotNet.Wpf/src/WpfGfx/`；唯一原始范围`core/glyph/**`，owner=M07。
- 类型/方法Unknown / MethodInventoryIncomplete / InventoryIncomplete；详细方法清单延至第二阶段正式小批前，不以目录或类型存在写SourceLocated。
- 全部mapping=NeedsEvidence、review=NotReviewed、finding=NoneRecorded（非无缺陷）；第二阶段GateClosed。
- x86=NotRun、x64=NotRun；ARM64范围NA非Passed；本轮不作语义审查或修复。

## 精确物理分母与唯一归组

实际对core/glyph递归枚举maxResults=500，无截断提示：13直属文件，无子目录、无排除。
[完整清单001](../../inventory/m07-text/files-001.md)记录F001–F013、实际大小写、owner、分类及唯一组。
NE12/B1；来源待核保留，未确认Handwritten/Generated/ThirdParty/Data/Tool/Debug各0，不等于不存在这些来源。

| 互斥子域 | 文件/组数 | fileId | 有限入口 |
|---|---|---|---|
| A 配置/PCH/公开聚合 | 4文件/3组 | F006/F007/F012/F013 | A-build、A-pch、A-export |
| S 存储/基础run表示 | 3文件/2组 | F003/F008/F009 | S-storage、S-base |
| T 基础glyph绘制 | 2文件/1组 | F001/F002 | T-painter |
| D 位图辅助/计量 | 4文件/2组 | F004/F005/F010/F011 | D-bitmap、D-perf |
| 合计 | 13文件/8组 | F001–F013各一次 | 5对+3单 |

只有一个物理根目录，无更深子树；保留构建、PCH、内联、BITMAP_IO及ENABLE_SIMPLE_PERF条件辅助。
项目和include中的大小写差异不增物理文件；头/cpp配对不改变实际路径或owner。
13/13是文件规划覆盖，不是方法覆盖；全仓文件/类型/方法分母仍Unknown，待M13根对账。

## 候选、依赖与第二阶段有限入口

- [mapping](mapping.md)：C0配置/聚合缺口，C1资源/存储邻近入口，C2基础绘制邻近入口，C3辅助定位缺口；均只有实际文本定位，无完整方法体核读。
- [dependencies](dependencies.md)：资源/通道、软硬件、目标/变换、ABI/基础及DirectWrite/字体合同边界，原方法owner不转移。
- [queue-001](queue-001.md)：8组13文件，每组唯一行、候选键、风险、前置及有限拆分方向。
- 正式小批前补完整签名/定义、条件分支及内联，声明定义共享methodId；一类或1–5方法，复杂方法单独、大类续拆。
- 文件组不是整文件无限审查授权；同一候选方法服务多合同只设一个主记录，共享问题主单唯一。
- Unknown/NeedsEvidence影响：不能建立方法映射/等价结论；下一动作是未来正式小批按合同补完整证据，不在本轮追查或修复。

## 本轮已读证据与边界

- 首先全文回读M06 queue-002、mapping、dependencies、index：136文件/86组（001为53组85文件，002为33组51文件）；已更新并全文回读module-index/README的M06Ready及M07唯一任务。
- 全文读取review-rules、ownership、source-baseline，保持三阶段门、唯一owner及基准Unknown。
- 原范围完整递归枚举；glyph.h全文1–30、glyph.vcxproj全文1–61；baseglyphpainter.h仅40–100。
- GlyphRunCore.h请求1–160，工具超长截断仅返回1–136；不声称全文已读或完整类型/方法盘点。
- 原范围类型/条件/include文本搜索返回12文件，无截断提示；用于配置/接口/风险线索，不是语义审查。
- 候选仅在C根实际文本搜索，两次表达式/边界见mapping；未核候选完整方法体或追踪调用链，不凭同名判实现等价或缺失。
- revision/hash、候选dirty及官方二进制与源码绑定仍Unknown；本轮未冻结运行身份、不继承历史绿。

## 交付与唯一后继

本次新建5份：files-001、mapping、dependencies、queue-001、本index；总module-index及README另更新。
所有新改文档落盘后逐一全文回读（包括修订后的最终mapping及本index），再更新并回读总入口，回读完成才报告M07Ready。
无空方法页/审查页/问题单；无子委派、终端、脚本、源码修改、构建、测试、发布、运行或artifacts整理。
全部模块阶段一及M13根对账完成前第二阶段GateClosed，第三阶段问题修复另行授权。
唯一下一阶段一任务：M08 m08-device，原始`core/hw/**`及`common/DirectXLayer/**`；本轮不启动。
