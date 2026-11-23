# M01 文件级队列 C：呈现/时钟

[总队列与统一前置门](queue.md)。7组、13文件；C01→C07；候选路径相对WpfGfxShape/Code/WpfGfxShape/。
仅规划文件级入口，均NeedsEvidence；方法数Unknown。全部Stage2Queued / GateClosed。

| 组 | 唯一fileId及core/av/相对路径 | 候选入口（NeedsEvidence） | 第二阶段拆分顺序/风险前置 |
|---|---|---|---|
| C01 | F010 ClockWrapper.cpp；F011 ClockWrapper.h | Core/Av/AudioConsumptionTimeline.cs、VideoComposition.cs | 补读未读尾部并定位TimerWrapper/RenderClock/PresenterInvoker线索；逐类构造→时基→通知→关闭，复杂单独；不得用旧音频绿替代 |
| C02 | F021 EvrFilterWrapper.cpp；F022 EvrFilterWrapper.h | Core/Av/SystemMediaSource.cs、VideoComposition.cs | 包装器建立→接口转接→释放；先证实EVR与系统reader的合同切片 |
| C03 | F026 fakepp.cpp；F027 fakepp.h | Core/Av/VideoComposition.cs、IndependentVideoPlaybackOwner.cs | 类型定位→协商→处理→释放；替代关系未知，不推缺实现 |
| C04 | F050 PresenterWrapper.cpp；F051 PresenterWrapper.h | Core/Av/VideoComposition.cs、VideoSlave.cs | 初始化→呈现交接→设备变化→关闭；链接E设备所有权 |
| C05 | F056 samplescheduler.cpp；F057 SampleScheduler.h | Core/Av/IndependentVideoPlaybackOwner.cs、IndependentVideoFrameOwner.cs | 排程建立→取样/时序→取消/排空；先链接E SampleQueue |
| C06 | F023 evrpresenter.cpp；F024 EvrPresenter.h | Core/Av/VideoComposition.cs、IndependentVideoPlaybackOwner.cs、SystemVideoSample.cs | 大文件先建完整类边界，再按接口/服务查询→媒体类型→时钟→呈现→设备/关闭逐类拆1–5方法，复杂单独 |
| C07 | F025 EvrPresenter.inl | 同C06 | inline→与C06声明定义去重；不得隐去模板/条件分支 |

原ClockWrapper只部分读取，不能从线索推完整类型数。其余原文件未展开方法均待第二阶段。
正式每小批先建完整方法分母及候选定位，保留时间单位、回调重入、设备丢失与失败证据需求。
x86/x64=NotRun；本页无行为审查结论。

## 当前有限文档对账续接（不开放行为审查）

[R04/C01–C07 有限批级汇总](../../reviews/m01-av/stage2-reconciliation-r04.md)已交付并全文回读；本轮只勾[阶段二计划的 R04 有限批级门](stage2-reconciliation.md#r04-limited-summary)，七组不再重领。正式门未动，四格 NotRun，Stage3GlobalLocked。[当前续接与卡点](../../reviews/m01-av/index.md#stage2-evidence-blocker)，未启动后续任务。
