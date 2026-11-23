# M05 完整物理文件清单 001：core/sw

[计划](../../plans/m05-raster/index.md) · [队列001](../../plans/m05-raster/queue-001.md) · [下一页](files-002.md)。
S=`src/Microsoft.DotNet.Wpf/src/WpfGfx/core/sw/`；实际路径=S+表内路径，大小写取物理枚举。
每行owner=M05，枚举=FileLocated；方法页未建，类型/方法分母Unknown / MethodInventoryIncomplete。
每行mapping=NeedsEvidence，review=NotReviewed，finding=NoneRecorded（非无缺陷），GateClosed，x86=NotRun、x64=NotRun。
NE=NeedsEvidence：纳入、内容与来源待核；B=Build：保留配置/编译合同。支持头不推定零方法。
Fnnn=M05-Fnnn；Qnn=M05-Qnn；每行仅一组，不以项目Include重计。

| fileId | S+实际路径 | 分类/纳入理由 | 唯一组 |
|---|---|---|---|
| M05-F001 | swlib/aacoverage.cpp | NE/覆盖实现 | Q01 |
| M05-F002 | aacoverage.h | NE/声明与可能内联 | Q01 |
| M05-F003 | swlib/aarasterizer.cpp | NE/AA栅格实现 | Q02 |
| M05-F004 | aarasterizer.h | NE/声明与可能内联 | Q02 |
| M05-F005 | swlib/bilinearspan.cpp | NE/采样实现 | Q03 |
| M05-F006 | bilinearspan.h | NE/声明与可能内联 | Q03 |
| M05-F007 | swlib/boundsrt.cpp | NE/边界目标实现 | Q04 |
| M05-F008 | boundsrt.h | NE/声明与可能内联 | Q04 |
| M05-F009 | swlib/brushspan.cpp | NE/刷子span实现 | Q05 |
| M05-F010 | brushspan.h | NE/声明与可能内联 | Q05 |
| M05-F011 | swlib/doublebufferedbitmap.cpp | NE/双缓冲实现 | Q06 |
| M05-F012 | doublebufferedbitmap.h | NE/声明与可能内联 | Q06 |
| M05-F013 | swlib/renderingbuilder.cpp | NE/渲染构建实现 | Q07 |
| M05-F014 | renderingbuilder.h | NE/声明与可能内联 | Q07 |
| M05-F015 | swlib/scanpipelinerender.cpp | NE/扫描渲染实现 | Q08 |
| M05-F016 | scanpipelinerender.h | NE/声明与可能内联 | Q08 |
| M05-F017 | swlib/swbitmapcache.cpp | NE/缓存实现 | Q09 |
| M05-F018 | SwBitmapCache.h | NE/声明与可能内联 | Q09 |
| M05-F019 | swlib/swbitmapcolorsource.cpp | NE/颜色源实现 | Q10 |
| M05-F020 | SwBitmapColorSource.h | NE/声明与可能内联 | Q10 |
| M05-F021 | swlib/swclip.cpp | NE/裁剪实现 | Q11 |
| M05-F022 | swclip.h | NE/声明与可能内联 | Q11 |
| M05-F023 | swlib/swglyphpainter.cpp | NE/软件glyph绘制 | Q12 |
| M05-F024 | swglyphpainter.h | NE/声明与可能内联 | Q12 |
| M05-F025 | swlib/swglyphrun.cpp | NE/软件glyph run | Q13 |
| M05-F026 | swglyphrun.h | NE/声明与可能内联 | Q13 |
| M05-F027 | swlib/swhwndrt.cpp | NE/窗口目标实现 | Q14 |
| M05-F028 | swhwndrt.h | NE/声明与可能内联 | Q14 |
| M05-F029 | swlib/swinit.cpp | NE/初始化实现 | Q15 |
| M05-F030 | swinit.h | NE/声明与可能内联 | Q15 |
| M05-F031 | swlib/SwIntermediateRTCreator.cpp | NE/中间目标创建 | Q16 |
| M05-F032 | SwIntermediateRTCreator.h | NE/声明与可能内联 | Q16 |
| M05-F033 | swlib/swpresentgdi.cpp | NE/GDI呈现实现 | Q17 |
| M05-F034 | swpresentgdi.h | NE/声明与可能内联 | Q17 |
| M05-F035 | swlib/swrast.cpp | NE/栅格实现 | Q18 |
| M05-F036 | swrast.h | NE/声明与可能内联 | Q18 |
| M05-F037 | swlib/swsurfrt.cpp | NE/表面目标实现 | Q19 |
| M05-F038 | swsurfrt.h | NE/声明与可能内联 | Q19 |
| M05-F039 | swlib/precomp.cpp | NE/PCH编译支持 | Q20 |
| M05-F040 | swlib/precomp.hpp | NE/PCH包含及宏 | Q20 |
| M05-F041 | swlib/scanpipelinebuilder.hpp | NE/管线构建支持及可能定义 | Q21 |
| M05-F042 | sw.h | NE/聚合入口及包含合同 | Q22 |
| M05-F043 | swlib/sw.vcxproj | B/项目与配置 | Q23 |

递归上限500，实际43文件、1子目录swlib，无截断；直属20，swlib内23，无更深子目录。
F001–F043恰一次；20对+3单=23组/43文件；NE42/B1。
项目未列bilinearspan.cpp仍保留F005，不据编译项排除；大小写差异不生成新文件。
Generated/ThirdParty/Handwritten/Data/Tool/Debug已确认行均0，不说明NE中不存在相应来源。
无静默排除；方法、内联、模板、宏和条件分支去重留第二阶段正式小批前。
