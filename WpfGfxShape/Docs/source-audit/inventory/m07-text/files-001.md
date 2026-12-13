# M07 物理文件清单001

[计划索引](../../plans/m07-text/index.md) · [唯一队列](../../plans/m07-text/queue-001.md)

## 分母及统一字段

R=`src/Microsoft.DotNet.Wpf/src/WpfGfx/`；下表路径均相对R，保留实际大小写。
实际对`core/glyph`递归枚举maxResults=500，返回13文件、0子目录，无截断提示，无排除。
owner全部M07；枚举状态全部Enumerated；已落盘的局部签名账见 F003/F008/F009。全模块详细类型/方法仍 Unknown / MethodInventoryIncomplete。
NE=NeedsEvidence（来源/执行定义待核）；B=Build。NE12/B1，其他已确认分类均0，不表示无调试/生成等来源。
文件级正式验收仍为 GateClosed；mapping=NeedsEvidence、finding=NoneRecorded（非无缺陷）；x86=NotRun、x64=NotRun。规划 review 初始为 NotReviewed；局部签名审查以所链证据账为准。

| fileId | 实际物理路径 | owner | 分类 | 唯一组 | 纳入理由/后续动作 |
|---|---|---|---|---|---|
| F001 | core/glyph/baseglyphpainter.cpp | M07 | NE | T-painter | [类外定义签名账](../../checklists/m07-text/methods-t-painter.md#cbaseglyphrunpainter)；与头文件配对声明去重 |
| F002 | core/glyph/baseglyphpainter.h | M07 | NE | T-painter | [构造与内联签名账](../../checklists/m07-text/methods-t-painter.md#cbaseglyphrunpainter)；仅声明及配置合同待证 |
| F003 | core/glyph/baseglyphrun.h | M07 | NE | S-base | [基础 run 逐签名账](../../checklists/m07-text/methods-s-base.md#cbaseglyphrun)；局部定义已审，支持与兼容合同待证 |
| F004 | core/glyph/BitmapDbgIO.cpp | M07 | NE | D-bitmap | [组对账：14 个类外定义](../../checklists/m07-text/d-bitmap-group-reconciliation.md#d-bitmap-reconciliation)；有效配置与候选仍待证 |
| F005 | core/glyph/BitmapDbgIO.h | M07 | NE | D-bitmap | [组对账：22 个类内定义](../../checklists/m07-text/d-bitmap-group-reconciliation.md#d-bitmap-reconciliation)；十四条配对声明去重 |
| F006 | core/glyph/glyph.h | M07 | NE | A-export | [聚合声明、实际源码消费者及静态布局边界](../../checklists/m07-text/support-a-export.md#a-export-local)；本地零方法，实际配置及 ABI 待证 |
| F007 | core/glyph/glyph.vcxproj | M07 | B | A-build | [静态库配置、导入及编译项声明](../../checklists/m07-text/support-a-build-pch.md#a-build-local)；实际绑定待证 |
| F008 | core/glyph/glyphruncore.cpp | M07 | NE | S-storage | [构析/初始化签名账](../../checklists/m07-text/methods-s-storage.md#cglyphrunstorage)（析构、初始化归本文件）；与头文件配对声明去重 |
| F009 | core/glyph/GlyphRunCore.h | M07 | NE | S-storage | [构造与内联签名账](../../checklists/m07-text/methods-s-storage.md#cglyphrunstorage)；仅声明及跨层配置合同待证 |
| F010 | core/glyph/perf.cpp | M07 | NE | D-perf | [条件导出签名账](../../checklists/m07-text/methods-d-perf.md#f010-perf)；互斥定义体分别登记 |
| F011 | core/glyph/perf.h | M07 | NE | D-perf | [作用域计量签名账](../../checklists/m07-text/methods-d-perf.md#f011-perf)；未审签名与 P1–P3 待证同页保留 |
| F012 | core/glyph/precomp.cpp | M07 | NE | A-pch | [PCH 入口本体仅直接包含](../../checklists/m07-text/support-a-build-pch.md#a-pch-local)；实际解析与适用性待证 |
| F013 | core/glyph/precomp.h | M07 | NE | A-pch | [聚合头本体的直接包含边](../../checklists/m07-text/support-a-build-pch.md#a-pch-local)；传递宏待证，跨模块 include 不转移 owner |

## 唯一归属对账

- A配置/聚合：F006/F007/F012/F013，4文件3组。
- S存储/基础表示：F003/F008/F009，3文件2组。
- T基础绘制：F001/F002，2文件1组。
- D辅助与计量：F004/F005/F010/F011，4文件2组。
- 合计13文件/8组：5对h/cpp加3单文件；F001–F013连续且每行只归一组。
- 物理树只有core/glyph本身，无更深目录；全部文件含构建/PCH/辅助均保留。
- 项目中bitmapdbgio.cpp及glyph.h中glyphruncore.h大小写与物理路径不同，按目录结果唯一计数，不新造路径行。
- 头与cpp仅逻辑配对；声明定义共享methodId，头内实际可执行定义归头文件；条件变体另记架构。
- 本页仅文件规划覆盖13/13，不是方法覆盖率；不实例化空方法页或把目录存在当SourceLocated。
- 全仓物理/方法分母仍Unknown，必须待M13根对账，不外推全根完整。
