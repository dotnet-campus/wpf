# M07 文件级候选定位与缺口

[索引](index.md) · [队列](queue-001.md) · [依赖](dependencies.md)
C=`WpfGfxShape/Code/WpfGfxShape/`；下表路径相对C，行号来自实际文本搜索。
全部组mapping=NeedsEvidence，NotReviewed / GateClosed；x86=NotRun、x64=NotRun。
这里只定位候选类型/文本，不建立方法映射，不判Equivalent、Passed或NotImplemented。

| 键 | 实际候选入口/未定位事实 | 对应组与仍缺证据 |
|---|---|---|
| C0 | 未定位独立原生glyph静态库/PCH/聚合对等入口 | A-build/A-pch/A-export；补配置、导入、宏、include与ABI可见性合同，不以托管默认机制代替 |
| C1 | Core/GeneratedGlyphRunResource.cs:6（MilGlyphRunCreateCommand）、:21（GeneratedGlyphRunResource）；Core/Direct3D9GlyphModel.cs:13（Direct3D9GlyphRun） | S-storage/S-base；待核包长、计数、偏移、紧凑布局/对齐、方向/测量模式、字体引用与寿命；资源类只是跨M03的邻近候选，不认定同名即对应 |
| C2 | Core/Direct3D9GlyphModel.cs:227（Direct3D9GlyphRunPainter）；Core/GeneratedGlyphAlpha.cs:7（GeneratedGlyphAlpha）、:111（Create文本）；Core/Direct3D9GlyphDrawPipeline.cs:3（Direct3D9ProductionGlyphRenderer） | T-painter；待补变换/滤波空间、subpixel/ClearType、realization及alpha数组所有权、失败与释放直接合同；硬件消费者仍由M08审 |
| C3 | 未定位BitmapDbgIO/CPerfAcc/ENABLE_SIMPLE_PERF专用同名候选 | D-bitmap/D-perf；待核条件定义、实际消费者及辅助副作用；当前搜索不足以断言缺实现或可排除 |

## 实际搜索边界

- 搜索根C，表达式`class .*Glyph|class .*Text|class .*Font|GlyphRunStorage|BaseGlyphRunPainter|BitmapDbgIO|CPerfAcc|EnableSimplePerf`，maxResults=60，返回27文件，无截断提示。
- 第二次表达式`GlyphRunStorage|BaseGlyphRunPainter|BitmapDbgIO|CPerfAcc|ENABLE_SIMPLE_PERF|GlyphRun|DWrite`，maxResults=40，返回22文件，无截断提示；行内容有省略号，仅用可见路径/类型定位。
- 上述两个搜索没有GlyphRunStorage、BaseGlyphRunPainter、BitmapDbgIO、CPerfAcc、ENABLE_SIMPLE_PERF专用文本命中；此事实只限指定根及表达式，不是全仓无实现证明。
- 邻近入口：Core/Direct3D9GlyphModel.cs:82（realization）、:121（bank）；Core/Direct3D9SurfaceRenderTarget.cs:3236（glyphRun参数）；Core/Direct3D9TextPixelShaderResources.cs:6。
- 资源/通道邻近入口：Core/GeneratedDrawingResources.cs:180、Core/GeneratedProtocol.cs:730、Core/SameThreadChannel.cs:491；不据搜索片段判断完整合同。
- ABI邻近入口Abi/GlyphOutlineExports.cs:7、:34；外部系统适配Core/DirectWriteFactory.cs:86–87由搜索定位，不是已核调用链。
- 上述分别链接M03/M02/M08/M09/M10及系统边界，不把消费者原方法转归M07，不复制方法分母。
- 未读取候选完整方法体，未追踪调用者；没有方法完整签名/条件变体证据，详细方法清单留第二阶段。
- 候选文件名Generated不构成生成来源证据，不能据此排除；共享候选方法后续主记录唯一，其余链接合同切片。
- NeedsEvidence影响：尚不能建立方法级映射或等价结论；下一动作是正式小批先补原完整签名、候选完整签名、定义及实际调用合同。
