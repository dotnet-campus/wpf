# M01 文件级队列 A：媒体入口/宿主

[总队列与统一前置门](queue.md)。本页10组、18文件；顺序A01→A10；每行文件只归该组。
S=原core/av/；C=候选WpfGfxShape/Code/WpfGfxShape/；下列候选均C相对路径。
目录存在仅证明候选入口可探索，不是方法映射；除既有方法页外统一NeedsEvidence。
所有组Stage2Queued / GateClosed；方法数Unknown，详细方法清单待第二阶段逐小批建立。

| 组 | 唯一fileId：S相对路径 | 文件级候选入口（NeedsEvidence） | 第二阶段拆分顺序/风险前置 |
|---|---|---|---|
| A01 | F001 activate.cpp；F002 activate.h | Core/Av/SystemMediaModule.cs、IndependentMediaIdentity.cs | 激活/构造→接口→失败清理；先查M10导出引用与COM身份 |
| A02 | F006 avloader.cpp；F007 avloader.h | Core/Av/SystemMediaModule.cs | 加载→取入口→卸载；模块驻留/错误码待证 |
| A03 | F039 MediaInstance.cpp；F040 MediaInstance.h | Core/Av/MediaInstance.cs、IndependentMediaIdentity.cs | 构造→代理关联→关闭；先界定共享寿命 |
| A04 | F041 MediaInstance.inl | 同A03候选入口 | 单独扫描inline后与A03声明去重；引用/访问边界 |
| A05 | F042 milav.cpp；F043 milav.h | Core/Av/IndependentMediaIdentity.cs、SystemMediaModule.cs | 公共入口→状态调用→释放；ABI/异常转换 |
| A06 | F044 milav.inl | 同A05候选入口 | inline定义→与A05去重；不预认无方法 |
| A07 | F074 WmpClientSite.cpp；F075 WmpClientSite.h | Core/Av/IndependentMediaIdentity.cs、SystemMediaSource.cs | 宿主接口→查询→关闭；WMP与MF架构差异 |
| A08 | F072 Wmp11ClientSite.cpp；F073 Wmp11ClientSite.h | Core/Av/IndependentMediaIdentity.cs、SystemMediaSource.cs | 专用接口→回调→失败；先区分A07共同合同 |
| A09 | F015 DummyPlayer.cpp；F016 DummyPlayer.h | Core/Av/IndependentMediaIdentity.cs | 建立原空播放器合同→定位候选替代切片；不可推NotImplemented |
| A10 | F078 WmpPlayer.cpp；F079 WmpPlayer.h | Core/Av/IndependentMediaIdentity.cs、IndependentAudioPlaybackOwner.cs、IndependentVideoPlaybackOwner.cs | 大类先列完整类边界；工厂/加载→控制→事件→关闭，每类再按1–5方法拆，复杂单独 |

各组正式审查前补原完整签名/定义/条件分支、候选调用链；未定位项保留NeedsEvidence并写最小补证动作。
上述顺序仅规划，不读取或评价方法行为；x86/x64=NotRun。
