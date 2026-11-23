# M01 文件级队列 B：状态机/代理

[总队列与统一前置门](queue.md)。8组、13文件；B01→B08；每文件唯一归组。
原路径均core/av/相对路径；候选均WpfGfxShape/Code/WpfGfxShape/相对路径。
候选仅目录定位后的文件级入口，方法映射NeedsEvidence；方法数Unknown，阶段二逐小批补清单。
全部Stage2Queued / GateClosed。

| 组 | 唯一fileId及原路径 | 候选入口（NeedsEvidence） | 拆分顺序/风险与前置 |
|---|---|---|---|
| B01 | F045 playerstate.cpp；F046 playerstate.h | Core/Av/IndependentMediaIdentity.cs | 状态定义→初值→转换；先记录原状态集合，不按候选字段名等同 |
| B02 | F047 playerstate.inl | 同B01 | inline→声明定义去重；枚举/常量与可执行体分类 |
| B03 | F058 SharedState.cpp；F059 SharedState.h | Core/Av/IndependentMediaIdentity.cs、StateThread.cs | 构造→读取→更新→释放；共享锁/可见性 |
| B04 | F067 UpdateState.cpp；F068 UpdateState.h | Core/Av/IndependentMediaIdentity.cs、StateThread.cs | 更新对象→提交→取消/清理；异步所有权 |
| B05 | F083 WmpStateEngineProxy.cpp；F084 WmpStateEngineProxy.h | Core/Av/IndependentMediaIdentity.cs、StateThread.cs | 代理建立→命令入队→关闭；先链接D线程组 |
| B06 | F085 WmpStateEngineProxy.inl | 同B05 | inline→与B05去重；线程交接/返回值 |
| B07 | F080 wmpstateengine.cpp；F081 WmpStateEngine.h | Core/Av/IndependentMediaIdentity.cs、IndependentAudioPlaybackOwner.cs、IndependentVideoPlaybackOwner.cs | 极大文件先按类建立完整边界，再构造/状态转换/命令/回调/关闭逐类拆为1–5方法；复杂方法单独，禁止整文件一批 |
| B08 | F082 WmpStateEngine.inl | 同B07 | inline定义→B07交叉引用去重；状态读写前置 |

先完成A入口与D线程的必要定位证据，不必把跨域引用重复登记为owner。
所有未展开方法待第二阶段；候选新增适配另列CandidateOnly，不补入原分母；双架构NotRun。
