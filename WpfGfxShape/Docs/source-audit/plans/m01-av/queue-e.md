# M01 文件级队列 E：surface/采样

[总队列与统一前置门](queue.md)。8组、13文件；E01→E08；候选路径相对WpfGfxShape/Code/WpfGfxShape/。
候选均文件级探索入口NeedsEvidence，不证明原方法已有对应；方法数Unknown。
全部Stage2Queued / GateClosed；未展开方法待第二阶段正式小批前登记。

| 组 | 唯一fileId及core/av/相对路径 | 候选入口（NeedsEvidence） | 拆分顺序/风险前置 |
|---|---|---|---|
| E01 | F014 d3ddevicewrapper.h | Core/Av/VideoComposition.cs、IndependentVideoFrameOwner.cs | 查类/inline→设备绑定→释放；D3D对象实际候选需跨目录定位，链接M08 |
| E02 | F017 dxvamanagerwrapper.cpp；F018 dxvamanagerwrapper.h | Core/Av/SystemMediaSource.cs、VideoComposition.cs | 构造→设备管理→服务查询→关闭；DXVA与候选替代切片待证 |
| E03 | F034 mediabuffer.cpp；F035 mediabuffer.h | Core/Av/MediaFoundationSample.cs、SystemVideoSample.cs | 类边界→接口/锁→缓冲访问→释放；COM布局/长度/所有权 |
| E04 | F036 mediabuffer.inl | 同E03 | inline→E03声明定义去重；不可按扩展名排除可执行体 |
| E05 | F031 hwmediabuffer.cpp；F032 hwmediabuffer.h | Core/Av/IndependentVideoFrameOwner.cs、SystemVideoSample.cs | 设备/表面初始化→锁定/交接→丢失/释放；M08边界先定位 |
| E06 | F062 swmediabuffer.cpp；F063 swmediabuffer.h | Core/Av/MediaFoundationSample.cs、SystemVideoSample.cs | 构造→复制/锁定→释放；步长、尺寸、溢出与失败待审 |
| E07 | F053 samplequeue.cpp；F054 SampleQueue.h | Core/Av/IndependentVideoFrameOwner.cs、IndependentVideoPlaybackOwner.cs | 队列类→入队/取出→回收/排空；大类按1–5方法拆，复杂单独，先链接C排程 |
| E08 | F055 SampleQueue.inl | 同E07 | inline→E07去重；锁/引用交接条件 |

各h/cpp组只是可分派文件边界，不能作为无限方法审查批；正式审查前按类与方法数量再拆。
不能因候选采用MF sample而自动映射原buffer所有方法；未知留NeedsEvidence并记录所需调用链。
x86/x64=NotRun，无方法行为结论。
