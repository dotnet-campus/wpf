# M07 物理文件清单001

[计划索引](../../plans/m07-text/index.md) · [唯一队列](../../plans/m07-text/queue-001.md)

## 分母及统一字段

R=`src/Microsoft.DotNet.Wpf/src/WpfGfx/`；下表路径均相对R，保留实际大小写。
实际对`core/glyph`递归枚举maxResults=500，返回13文件、0子目录，无截断提示，无排除。
owner全部M07；枚举状态全部Enumerated；方法页全部未建，详细类型/方法Unknown / MethodInventoryIncomplete。
NE=NeedsEvidence（来源/执行定义待核）；B=Build。NE12/B1，其他已确认分类均0，不表示无调试/生成等来源。
全部mapping=NeedsEvidence、review=NotReviewed、finding=NoneRecorded（非无缺陷）；GateClosed；x86=NotRun、x64=NotRun。

| fileId | 实际物理路径 | owner | 分类 | 唯一组 | 纳入理由/后续动作 |
|---|---|---|---|---|---|
| F001 | core/glyph/baseglyphpainter.cpp | M07 | NE | T-painter | 基础绘制实现；与头文件按完整签名去重 |
| F002 | core/glyph/baseglyphpainter.h | M07 | NE | T-painter | 接口与内联保留；不能作为纯声明排除 |
| F003 | core/glyph/baseglyphrun.h | M07 | NE | S-base | 基础run表示及可能内联；逐定义盘点 |
| F004 | core/glyph/BitmapDbgIO.cpp | M07 | NE | D-bitmap | 条件辅助实现；来源及适用配置待核 |
| F005 | core/glyph/BitmapDbgIO.h | M07 | NE | D-bitmap | 文件/位图读写类型；内联及BITMAP_IO待核 |
| F006 | core/glyph/glyph.h | M07 | NE | A-export | 导出聚合及前置声明；需include消费者合同 |
| F007 | core/glyph/glyph.vcxproj | M07 | B | A-build | 静态库配置/导入/编译项，保留非方法合同 |
| F008 | core/glyph/glyphruncore.cpp | M07 | NE | S-storage | 存储实现；与GlyphRunCore.h声明去重 |
| F009 | core/glyph/GlyphRunCore.h | M07 | NE | S-storage | CGlyphRunStorage与可执行内联；布局/条件待盘点 |
| F010 | core/glyph/perf.cpp | M07 | NE | D-perf | 条件性能支持；不可凭文件名排除 |
| F011 | core/glyph/perf.h | M07 | NE | D-perf | CPerfAcc/CPerfMeasure与条件定义待盘点 |
| F012 | core/glyph/precomp.cpp | M07 | NE | A-pch | PCH入口；实际可执行定义及适用性待核 |
| F013 | core/glyph/precomp.h | M07 | NE | A-pch | 聚合依赖/宏；跨模块include不转移owner |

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
