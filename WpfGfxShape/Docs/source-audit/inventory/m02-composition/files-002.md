# M02 物理文件清单 002

范围、分类与状态继承[001](files-001.md)；S=`src/Microsoft.DotNet.Wpf/src/WpfGfx/core/uce/`；owner全部M02。
本页F046–F091共46行，与前页45行合计91。所有文件review=NotReviewed，mapping=NeedsEvidence，GateClosed，x86/x64=NotRun。
方法枚举Pending、方法页待建、模块方法分母Unknown。B/D仅非手写方法项，不从文件分母删去。

| fileId | 原始物理路径（S+） | 分类 | 用途/纳入依据 | 唯一组 |
|---|---|---|---|---|
| M02-F046 | partition.cpp | NE | 分区待核 | Q26 |
| M02-F047 | partition.h | NE | 声明/内联待核 | Q26 |
| M02-F048 | partitionmanager.cpp | NE | 分区管理待核 | Q27 |
| M02-F049 | partitionmanager.h | NE | 声明/内联待核 | Q27 |
| M02-F050 | partitionthread.cpp | NE | 分区线程待核 | Q28 |
| M02-F051 | partitionthread.h | NE | 声明/内联待核 | Q28 |
| M02-F052 | precomp.cpp | NE | 预编译支持，仍核本地定义 | Q29 |
| M02-F053 | precomp.hpp | NE | 聚合依赖支持，宏/内联待核 | Q29 |
| M02-F054 | precompctx.cpp | NE | 预处理上下文待核 | Q30 |
| M02-F055 | precompctx.h | NE | 声明/内联待核 | Q30 |
| M02-F056 | Prerender3DContext.cpp | NE | 3D预渲染待核 | Q31 |
| M02-F057 | Prerender3DContext.h | NE | 声明/内联待核 | Q31 |
| M02-F058 | printtarget.cpp | NE | 打印目标待核 | Q32 |
| M02-F059 | printtarget.h | NE | 声明/内联待核 | Q32 |
| M02-F060 | render3dcontext.cpp | NE | 3D渲染待核 | Q33 |
| M02-F061 | Render3DContext.h | NE | 声明/内联待核 | Q33 |
| M02-F062 | RenderDataBounder.cpp | NE | 绘制边界待核 | Q34 |
| M02-F063 | RenderDataBounder.h | NE | 声明/内联待核 | Q34 |
| M02-F064 | rendertarget.cpp | NE | 目标基类待核 | Q35 |
| M02-F065 | RenderTarget.h | NE | 声明/内联待核 | Q35 |
| M02-F066 | rendertargetmanager.cpp | NE | 目标管理待核 | Q36 |
| M02-F067 | rendertargetmanager.h | NE | 声明/内联待核 | Q36 |
| M02-F068 | resslave.cpp | NE | 资源从端待核 | Q37 |
| M02-F069 | resslave.h | NE | 声明/内联待核 | Q37 |
| M02-F070 | rsapi.cpp | NE | 资源API待核 | Q38 |
| M02-F071 | rsapi.h | NE | 声明/内联待核 | Q38 |
| M02-F072 | samethreadcomposition.cpp | NE | 同线程合成待核 | Q39 |
| M02-F073 | samethreadcomposition.h | NE | 声明/内联待核 | Q39 |
| M02-F074 | schedule-manifest.xml | D | 已读1–30：旧ETW事件描述，数据支持 | Q40 |
| M02-F075 | schedulemanager.cpp | NE | 调度待核 | Q41 |
| M02-F076 | schedulemanager.h | NE | 声明/内联待核 | Q41 |
| M02-F077 | serverchannel.cpp | NE | 服务端通道待核 | Q42 |
| M02-F078 | serverchannel.h | NE | 声明/内联待核 | Q42 |
| M02-F079 | serverchanneltables.cpp | NE | 服务端表待核 | Q43 |
| M02-F080 | serverchanneltables.h | NE | 声明/内联待核 | Q43 |
| M02-F081 | uce.h | NE | 聚合支持，宏/内联待核 | Q44 |
| M02-F082 | uce.vcxproj | B | 已读1–99分段：静态库/编译项 | Q45 |
| M02-F083 | UceTypes.h | NE | 类型/布局支持，定义待核 | Q46 |
| M02-F084 | VisualCache.cpp | NE | 视觉缓存待核 | Q47 |
| M02-F085 | VisualCache.h | NE | 声明/内联待核 | Q47 |
| M02-F086 | VisualCacheManager.cpp | NE | 缓存管理待核 | Q48 |
| M02-F087 | VisualCacheManager.h | NE | 声明/内联待核 | Q48 |
| M02-F088 | VisualCacheSet.cpp | NE | 缓存集合待核 | Q49 |
| M02-F089 | VisualCacheSet.h | NE | 声明/内联待核 | Q49 |
| M02-F090 | vt_api.cpp | NE | 视觉目标API待核 | Q50 |
| M02-F091 | ZOrderedRect.h | NE | 排序矩形支持，模板/内联待核 | Q51 |

## 文件分母对账

- 本页NE=44、Build=1、Data=1；全模块NE=86、Generated=3、Build=1、Data=1，合计91。
- Handwritten/ThirdParty/Tool/Debug已确认数量各0，不意味着NE中不存在这些类别；第二阶段补内容分类。
- 物理FileInventoryComplete；方法MethodInventoryIncomplete。生成项3也保留在方法来源追踪中，不自动排除可执行定义。
- 递归与非递归枚举均完整；无子目录、无未登记排除项。不是从vcxproj编译列表反推文件分母。
- 91文件唯一归51组；[队列001](../../plans/m02-composition/queue-001.md)、[队列002](../../plans/m02-composition/queue-002.md)。
- 置信度：物理文件数/归属高；未读内容与方法数量Unknown。没有方法语义结论。
