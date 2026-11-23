# R04/C07 / M01-F025-M007 / N07 静态补证

仅核瞬态分类、调用方返回责任及配置适用边界。支持调用不另计方法。

**原版（`src/Microsoft.DotNet.Wpf/src/WpfGfx`）**：`core/av/EvrPresenter.inl:107–116` 的纯分类只命中 `WGXERR_AV_NOREADYFRAMES`、`WGXERR_AV_NOMEDIATYPE`；`include/wgx_error.h:18–24,188–194` 定义二者为 facility `0x898` 的失败码，代码分别为 `0x504`、`0x501`。`core/av/samplequeue.cpp:823–865` 无可用样本返回前者，`samplescheduler.cpp:83–152,994–1013` 经队列取样向上返回；`samplequeue.cpp:1366–1384` 在分配样本且未设媒体类型时产生后者，不据此认定该分配点直达每个分类调用。

**原版返回责任**：`core/av/evrpresenter.cpp:2783–2881` 的 `BeginComposition` 在 cleanup 按最终 `hr` 分类，命中则置新帧标志为 false 并返回 `S_OK`；未命中保留该层结果。`core/resources/videoslave.cpp:113–158` 的外层使用 `IFC`，正常路径才写调用者新帧输出，cleanup 断言成功但对外无条件返回 `S_OK`；`core/uce/composition.cpp:525–564` 将新帧标志初始为 false，仅为 true 时通知。`evrpresenter.cpp:2894–2972` 的 `BeginRender` 无已渲染缓冲时给 dummy source；cleanup 先过软件回退，再分类内部结果，命中记日志并置内部 `hr=S_OK`，但对外无条件返回 `S_OK`，不由分类独自决定，也不保证命中时得到有效位图。

**候选（`WpfGfxShape/Code/WpfGfxShape`）**：`Core/Av/VideoSlave.cs:132–175` 已注册的系统合成分支消费 `_systemFramePending`、返回 0，不调用 renderer；另一分支直接返回 EndComposition、provider 获取或托管 renderer 的负结果，只有非负且 `ready` 才置新帧标志。`Core/Av/VideoComposition.cs:32–49` 负值停止遍历，只有新帧才通知；`Core/SameThreadChannel.cs:29–52` 负值会跳过渲染、记录分区失败并返回。不能把托管接口当成 COM 槽位。

**候选实际取帧边界**：`Core/GeneratedMediaPlayerResource.cs:72–110,155–203` 按媒体身份查找本地 source、独立帧或调用者提供的 COM；命令路径有合成 owner 才注册系统合成分支，外部 provider 查询不等于把 renderer 绑定到托管接口。`Core/Av/SystemMediaSource.cs:31–34`、`IndependentMediaIdentity.cs:98–128`、`IndependentVideoFrameOwner.cs:35–45` 显示本地生命周期无样本、音频无帧或空帧可返回 0/null，不是按这两个 HRESULT 分类。外部取帧 `Core/Av/SystemVideoSample.cs:22–64` 调用 provider 槽 3 及 renderer 槽 3/4，负结果原样返回；调用者仅在非负且报告新帧时通知。生产目录的瞬态常量名称检索未找到候选直配；以上仅限已读链路，不推全候选缺实现。

**配置与处置**：原版 `core/av/av.vcxproj:3–35,42–64` 列 Win32/x64 的 Debug/Release，presenter 编译项无独立条件；不据此绑定实际二进制或所有导入后的配置。候选 `WpfGfxShape.csproj:3–23` 声明默认 `net10.0` NativeAOT shared library 及非 AOT managed acceptance 命名条件；`WpfGfxShape/Directory.Build.props:1–11`、`Directory.Build.targets:1–12` 为输出与隔离配置，不选择媒体实现。`Core/GeneratedProtocol.cs:640–657` 在已有 `_videoComposition` 时注入合成 owner；目标命令生产者、媒体身份来源及所选分支仍未绑定到目标配置。需目标生效宿主/架构/构建模式和媒体命令或注入点的静态绑定；若确走外部 COM，再需 provider 及 renderer 槽 3/4 的实现或权威返回合同，尤其两个瞬态状态、样本/新帧输出及负值传播。无需运行结果作为静态前置。

**状态**：既有 SourceLocated / Reviewed（有限静态）不重计；CandidateOnly / NeedsEvidence，Confirmed0，无新增覆盖、方法或问题计数。缺口阻塞 N07 及依赖它的正式验收，不阻塞独立有限静态小批；不推等价、不等价或缺实现。窄门及父门保持未勾。x86 Managed / x64 Managed / x86 Native / x64 Native 四格 `NotRun`；`Stage3GlobalLocked`。

**下一可独立分派（未启动）**：R04/C07 M008-N08，仅核原版硬件媒体缓冲区错误转换及 `NOMEDIATYPE` 例外，对照候选一条从硬件失败到 AV 取帧调用方的返回链，记录谁保留或重写 HRESULT、适用配置，并落盘回读；不重开 N06/N07，不扩查全局设备策略。本次不执行该任务。
