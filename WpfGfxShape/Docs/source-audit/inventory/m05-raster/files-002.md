# M05 完整物理文件清单 002：common/scanop

[计划](../../plans/m05-raster/index.md) · [队列002](../../plans/m05-raster/queue-002.md) · [上一页](files-001.md)。
S=`src/Microsoft.DotNet.Wpf/src/WpfGfx/common/scanop/`；实际路径=S+表内路径，保留物理大小写。
每行owner=M05、枚举=FileLocated、mapping=NeedsEvidence、review=NotReviewed、finding=NoneRecorded（非无缺陷）。
GateClosed；x86=NotRun、x64=NotRun；无方法页，类型/方法分母Unknown / MethodInventoryIncomplete。
NE=NeedsEvidence：纳入、内容/来源待核；B=Build：配置合同保留；.inc不假定数据或零方法。
Fnnn=M05-Fnnn，Qnn=M05-Qnn。

| fileId | S+实际路径 | 分类/纳入理由 | 唯一组 |
|---|---|---|---|
| M05-F044 | bitmap.cpp | NE/bitmap实现 | Q24 |
| M05-F045 | bitmap.h | NE/声明与可能内联 | Q24 |
| M05-F046 | bitmapwrappers.cpp | NE/包装实现 | Q25 |
| M05-F047 | bitmapwrappers.h | NE/声明与可能内联 | Q25 |
| M05-F048 | colorutils.h | NE/颜色工具及可能内联 | Q26 |
| M05-F049 | halftone.cpp | NE/半色调实现 | Q27 |
| M05-F050 | halftone.h | NE/声明与可能内联 | Q27 |
| M05-F051 | scanoperation.cpp | NE/扫描操作实现 | Q28 |
| M05-F052 | scanoperation.h | NE/声明与可能内联 | Q28 |
| M05-F053 | scanpipeline.cpp | NE/扫描管线实现 | Q29 |
| M05-F054 | scanpipeline.h | NE/声明与可能内联 | Q29 |
| M05-F055 | scanpipelinebuilder.cpp | NE/管线构建实现 | Q30 |
| M05-F056 | scanpipelinebuilder.h | NE/声明与可能内联 | Q30 |
| M05-F057 | soalphamultiply.cpp | NE/alpha操作 | Q31 |
| M05-F058 | soblend.cpp | NE/混合操作 | Q32 |
| M05-F059 | soblend_sse2.cpp | NE/SSE2变体 | Q33 |
| M05-F060 | soconvert.cpp | NE/格式转换 | Q34 |
| M05-F061 | socopy.cpp | NE/复制操作 | Q35 |
| M05-F062 | sodither.cpp | NE/抖动操作 | Q36 |
| M05-F063 | sodither.inc | NE/包含片段定义/数据待核 | Q36 |
| M05-F064 | sogammaconvert.cpp | NE/gamma转换 | Q37 |
| M05-F065 | soquantize.cpp | NE/量化操作 | Q38 |
| M05-F066 | srgb.h | NE/颜色空间支持 | Q39 |
| M05-F067 | systembitmap.cpp | NE/系统bitmap实现 | Q40 |
| M05-F068 | systembitmap.h | NE/声明与可能内联 | Q40 |
| M05-F069 | writeprotectedbitmap.cpp | NE/写保护bitmap实现 | Q41 |
| M05-F070 | writeprotectedbitmap.h | NE/声明与可能内联 | Q41 |
| M05-F071 | precomp.cpp | NE/PCH编译支持 | Q42 |
| M05-F072 | precomp.hpp | NE/PCH包含及宏 | Q42 |
| M05-F073 | scanop.h | NE/聚合包含合同 | Q43 |
| M05-F074 | scanop.vcxproj | B/项目及配置 | Q44 |

递归上限500，实际31文件、0子目录、无截断；F044–F074恰一次，10对+11单=21组/31文件。
本页NE30/B1；两页总NE72/B2=74文件，30对+14单=44唯一组。
Generated/ThirdParty/Handwritten/Data/Tool/Debug已确认行均0，NE来源仍待核；无排除漏项。
.h/.cpp声明定义去重，sodither.inc按实际定义与包含实例核对，SSE2与标量按架构分支区分；不据文件数推方法数。
