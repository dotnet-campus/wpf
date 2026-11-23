# M02 文件级候选入口与证据

候选前缀P=`WpfGfxShape/Code/WpfGfxShape/`，以下路径拼接P。原始前缀S=`src/Microsoft.DotNet.Wpf/src/WpfGfx/core/uce/`。
只定位候选入口，不建立方法映射：所有C键及引用组mapping=NeedsEvidence、review=NotReviewed、GateClosed。
存在同名/相似类型不意味着SourceLocated方法、CandidateMapped、Reviewed、Equivalent或NotImplemented。

## 实际候选入口

| 键 | 已定位实际路径（P+）与读取/搜索证据 | 缺证据及下一动作 |
|---|---|---|
| C0 | `WpfGfxShape.csproj`已在源基准定位；`Core/`、`Abi/`目录实际存在 | 支持项无直接对应；读配置/消费关系定位宏、ETW、初始化替代合同，不推缺实现 |
| C1 | `Abi/UceChannelExports.cs`1–45：Connection/Channel、字典、连接导出入口；`Abi/UceChannelExports.Notifications.cs`搜索命中类型7行 | 全partial声明、API签名、连接/资源调用链待补；影响ABI/生命周期映射 |
| C2 | `Core/SameThreadChannel.cs`1–42：SameThreadPartition、Compose入口；搜索命中SameThreadChannel在156行 | 合成状态、命令批/flush、同线程与跨线程路径的完整签名和调用链待补 |
| C3 | `Core/PartitionScheduler.cs`1–42：Work/队列/线程；`Abi/PartitionManagerExports.cs`1–40：Acquire、共享门/引用 | 调度/停机/错误/时间合同和两架构分支待补；不能只按类名映射原类 |
| C4 | `Core/GeneratedProtocol.cs`627–648：GeneratedProtocolHandleTable/Create；搜索命中GeneratedProtocolChannelRegistry在774行 | 原主从表/资源工厂/协议派发到候选资源映射、布局、所有权待补 |
| C5 | `Core/GeneratedTargetRegistry.cs`搜索命中类3行；`Core/GeneratedVisualTargetResources.cs`搜索命中GeneratedTargetResource在222行 | HWND/打印/DPI/目标类型和present错误合同未逐项定位；文件存在但直接对应仍待证 |
| C6 | `Core/GeneratedVisualRenderer.cs`搜索命中类5行；`Core/GeneratedDrawingInstructions.cs`搜索命中类5行；`Core/GeneratedRenderDataVisual3DResources.cs`目录/搜索定位 | 绘制/栈/图遍历/缓存是否由这些入口承担需调用链证明；未读方法体，不推缓存已实现 |
| C7 | `Core/GeneratedGeometryBounds.cs`、`Core/GeneratedGeometryResources.cs`目录定位 | 几何API/矩形/bounds完整入口及浮点/布局合同待补，可能跨M04共享 |
| C8 | `Core/GeneratedGlyphRunResource.cs`、`Core/GeneratedGlyphAlpha.cs`目录定位 | 原缓存slave与候选glyph消费/缓存生命周期对应待补，跨M07/M08 |
| C9 | `Core/Generated3DResources.cs`搜索命中222/241等类；`Core/GeneratedRenderDataVisual3DResources.cs`搜索命中248/265类 | 3D资源并非自动对应3D上下文；需定位预渲染/渲染状态、设备桥及原方法对应 |

## 定位过程与边界

- 对候选生产根按名称搜索Composition，只命中实际`Core/Av/CompositionNotifier.cs`与`Core/Av/VideoComposition.cs`，不据此杜撰`Core/Composition`路径。
- 在实际候选根按class关键字搜索Composition/Channel/Partition/Schedule/HandleTable/RenderTarget，得到上述Core与Abi入口。
- `Core/`目录首次限额100结果截断，只用于发现入口，绝不宣称候选目录完整清单；本任务文件分母仅来自原始UCE两次完整枚举。
- Generated命名搜索用于确认候选文件实际路径，不认定候选文件自动生成，不做候选文件分母。
- 后续候选搜索命中可能截断方法/类型列表，只用于入口线索，不用其统计方法分母。
- 所有51组均在两页queue逐行引用C键；C0明确未定位直接映射，不用假路径填表。

## 原始已读范围与事实

| S+文件 | 已读范围 | 仅文件级事实 |
|---|---|---|
| `composition.h` | 1–50 | 合成设备说明与目标/缓存/绘制/视频/glyph前置声明 |
| `generated_process_message.inl` | 1–35 | 自动生成标记；命令switch片段，Transport_SyncFlush调用线索 |
| `generated_resource_factory.cpp` | 1–42 | 自动生成标记；CResourceFactory::Create、资源类型分派线索 |
| `generated_resource_factory.h` | 1–35 | 自动生成标记；工厂声明与本地析构定义，未全面枚举 |
| `precomp.hpp` | 1–65 | common/scanop/glyph/geometry/api/meta依赖include线索 |
| `schedule-manifest.xml` | 1–30 | 旧ETW事件描述数据，不是完整应用manifest |
| `uce.vcxproj` | 1–99分段；初次输出截断，90–99补读 | 静态库、预编译头、架构配置、编译文件项；不是完整源码内容审查 |

项目中`dpiprovider.cpp`等Include大小写与物理目录不同，清单只按物理`DpiProvider.cpp`计一次，不创建别名fileId。
生成inl实际包含位置、宏/条件分支展开、声明与定义去重留第二阶段；当前未确认包含位置，不伪造原方法ID。

## 推断、影响与后续

路径/短段事实置信度高；组→候选入口属于低至中置信度的合同切片假设。
原生对象图与托管共享实现可多对一/一对多；须围绕状态、输出、错误、线程和所有权建立证据，不能机械同名比较。
NeedsEvidence阻止方法映射结论，不阻止阶段一文件规划Ready。没有已证实NotImplemented项，没有已审方法。
后续先逐批补完整原签名/实现位置/分支，再追候选partial/调用链；新增CandidateOnly单列不计原方法分母。
本轮未构建、未运行测试/Native验证，x86/x64=NotRun；第二阶段GateClosed。
