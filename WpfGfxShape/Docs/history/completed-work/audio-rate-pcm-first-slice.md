# Audio Rate PCM 首切片：音调政策 decision-blocker

## 结论与实际交付

**DecisionBlocked / AudioNonZeroOneDspNotImplemented / DeviceBlocked / OverallOpen**。

本轮已调查实际 decoder → owner → WASAPI 输出、消费账本、上游 WMP Rate 调用及 Windows 公开 DSP 文档；没有足够依据在严格兼容合同下选择非1 PCM 的音调/输出政策。因此交付可决定的阻碍报告，不新增未使用 processor，不制造1倍包装层充当非1进展，不开放非0/1，不改生产或测试代码。不是声称所有离线工作都需要设备：PCM处理与生命周期测试可以离线运行，但其应验证的声学政策尚未确定。

本报告不是 DSP 实施完成报告。此前 consumption-clock 树的 Related222、COM45、Native preflight 绿仅按原报告历史归属引用，本轮没有重新运行、重新读 TRX 或认证这些结果。

## 已核生产事实及接入边界

路径以仓库根为基准：

- `WpfGfxShape/Code/WpfGfxShape/WpfGfxShape.csproj`：net10.0、Nullable、NativeAOT；现有包为 Silk.NET Direct3D11/Direct3D9/DXGI 2.23.0 与 CsWin32 0.3.298，没有现成音频 time-stretch 包。`global.json` SDK10.0.107；不改 SDK、包、项目或输出配置。
- `Core/Av/MediaFoundationAudioReader.cs:77–110,147–195,277–280`（相对上述生产项目目录）：当前 audio owner 的 `Create(... requireAudioOnlyPcm:true)` 只接受无视频且原生为受支持 PCM 的源；compressed 支路虽存在，但此 owner 明确拒绝。格式为1/2声道、8000–192000Hz、PCM16或Float32、严格块对齐。不得因 SourceReader 存在而声称本 owner 已支持压缩音频或改速。
- `Core/Av/IndependentAudioPlaybackOwner.cs:30–44,67–74,95–170`：命令只有 Pause/Resume/Volume/Balance/Seek；生产 `SubmitFrames(frames)` 固定登记 `Submit(frames,frames)`。Close 清账本、取消、等待 owner 线程清理，不授权从外线程释放 COM。
- `Core/Av/WasapiSharedOutput.cs:105–148,155–215,216–269,276–340`：以源格式 shared/event/autoconvert/quality 初始化；Seek Stop/Reset，清 offset/buffered，reader.Seek 后裁剪并重锚；Pause Stop 后取 clock，暂停等待命令；Render Buffer.MemoryCopy → ReleaseBuffer 成功 → owner.SubmitFrames。无 PCM rate processor，默认1倍未添加额外转换；engine 的设备格式 SRC 不等于媒体 Rate DSP。EOS 当前只有 reader.Ended、缓冲为空、设备 padding=0，接 MFT 后必须再加 DSP drain，不能提前结束。
- `Core/Av/AudioConsumptionTimeline.cs:1–81`：区段输入输出帧比、消费高水位及极值保护存在；未来需要登记真实 DSP 输出及所对应源帧，不能把读取/提交帧或最新rate乘累计clock替代消费进度。带滤波延迟的输出不能未经定义机械套固定比例，特别是首尾残留与换速边界。
- `Core/Av/IndependentMediaIdentity.cs:491–530`：audio owner 非0/1仍 E_NOTIMPL；0/1走既有控制和generation观察。不得只删除检查制造假成功。

以上是静态源码核对，不是本轮构建、运行或设备验证。

## 权威 WMP 依据与仍然缺失的 oracle

已读 `src/Microsoft.DotNet.Wpf/src/WpfGfx/core/av/WmpPlayer.cpp:269–294`、`UpdateState.cpp:89–110`、`wmpstateengine.cpp:3723–3765`：提交目标，零只Pause，非零目标进入Play；实际状态线程调用 `IWMPSettings.put_rate`。这些源码没有给出 WMP 所选音频 DSP、保音调算法、输出帧舍入或格式/Rate支持全集。

本轮直接取得 Microsoft Learn [Settings.rate](https://learn.microsoft.com/en-us/previous-versions/windows/desktop/wmp/settings-rate) 正文：WMP依文件类型/位置/OS/网络/服务等因素选择保音调、非保音调、无音频或关键帧无音频；部分媒体不可改速，应查询可用性。页面的示例0.5/2和其他视频/WMV说明不能推出本地 RIFF PCM 的通用0.5–2支持范围，也不能推出该 PCM 一定保音调。

当前没有目标 PCM 在原版/repeat 真实 Opened 后的非静音声学记录。已知历史环境 ActiveRenderEndpointCount=0、GetDefaultAudioEndpoint=0x80070490，按本任务不重试；这是此环境采集设备 oracle 的阻碍，不是宣称世界上无法获得原版证据。已有无Open Native preflight 的 opened=false/effectiveRate=Unknown/dspValidated=false 不能填补声学单元。

## 系统处理能力：已核公开 API，不冒称机器激活成功

1. [Audio Resampler DSP](https://learn.microsoft.com/en-us/windows/win32/medfound/audioresampler)：`CLSID_CResamplerMediaObject`，Resampledmo.dll，PCM/IEEE Float，支持采样率与声道转换；MFT输入输出媒体类型需完整声明。默认channel matrix可能混合通道，双声道独立需固定同声道布局并验证。默认filter quality30。 [IWMResamplerProps](https://learn.microsoft.com/en-us/windows/win32/api/wmcodecdsp/nn-wmcodecdsp-iwmresamplerprops) 公开方法为 SetHalfFilterLength、SetUserChannelMtx，未提供保音调切换合同。**同一信号从Fs转到Fo并按Fo播放，是保持时间的格式转换，不自动成为媒体Rate；若用虚拟输入采样率实现加速，会选择变调政策，不能冒称WMP兼容。** 本轮未激活COM，具体机器注册/格式协商能力为NotRun。
2. [IMFTransform.ProcessInput](https://learn.microsoft.com/en-us/windows/win32/api/mftransform/nf-mftransform-imftransform-processinput)：输入sample所有权/引用不得提前复用，MF_E_NOTACCEPTING应拉输出，不能把flush当正常背压处理。
3. [ProcessOutput](https://learn.microsoft.com/en-us/windows/win32/api/mftransform/nf-mftransform-imftransform-processoutput)：依据GetOutputStreamInfo决定sample分配、容量/对齐；允许仅事件成功，释放返回events，处理INCOMPLETE、NEED_MORE_INPUT与STREAM_CHANGE。不承诺一次输入对应一次输出或逐块相同帧数。
4. [DRAIN](https://learn.microsoft.com/en-us/windows/win32/medfound/mft-message-command-drain)：同步MFT循环取输出至NEED_MORE_INPUT；排空后首输入需要discontinuity。 [FLUSH](https://learn.microsoft.com/en-us/windows/win32/medfound/mft-message-command-flush)：丢弃持有sample，媒体类型保留。EOS应drain；取消/SeekReset必须丢旧数据而不是把旧尾音排进新源。该通用合同不决定具体Resampler的首尾帧数或延迟，仍须正式离线实测。
5. [MF rate control](https://learn.microsoft.com/en-us/windows/win32/medfound/about-rate-control)：是Media Session的服务，不是SourceReader接上一个属性即可产生变速PCM；时钟Rate也不证明PCM改速。 [SAR](https://learn.microsoft.com/en-us/windows/win32/medfound/streaming-audio-renderer) 接PCM/Float，文档称非1速率自动adjusts pitch，但它是绑定端点的完整sink，未提供可直接替代本链内部离线PCM输出的接口，也不证明WMP所选模式。贸然改用SAR会跨出最小processor切片并改变现有消费clock/设备生命周期。
6. [IAudioClockAdjustment.SetSampleRate](https://learn.microsoft.com/en-us/windows/win32/api/audioclient/nf-audioclient-iaudioclockadjustment-setsamplerate)：shared流、APO范围限制、当前frame处理后生效，不得在实时处理线程调用；没有WMP保音调保证，也不满足本任务优先的离线PCM processor闭环，未采用。

本轮没有找到可据公开文档直接断言“现有系统中已激活、可离线输出PCM、保音调且等同指定WMP行为”的组件。此为本次调查范围内的结论，不是断言Windows绝无其他能力。一次尝试的 IMFMediaEngineEx.SetPreservesPitch 文档地址返回404，不作为存在该API或保音调能力的证据；错误的audio-renderer地址亦404，后已取得上列正确SAR正文。

## 唯一具体待决策问题

优先方案仍是恢复真实端点后对原版/repeat同冻结fixture采证，不要求用户决定已知默认值、零暂停、缓存、Close或错误时点。

**若不等待目标环境的原版声学取证，是否批准一个明确的内部兼容例外：仅对本地 RIFF PCM16、8000Hz、单声道及双声道、探测rate0.5与2，允许以系统Resampler实现“变调改速”的内部PCM首切片，保持1倍逐字节旁路，非1公开门仍关闭；还是要求保音调依据齐备后再实施？**

这4个格式/速率单元全部缺少原版Opened后输出模式、实际率、失败/恢复与频谱证据；0.5/2只是固定探测点，不是连续支持区间。当前生产格式更广的其他rate/sample格式均不纳入该例外。建议优先等待oracle而不批准例外；本轮未替用户作选择。即使批准内部变调切片也不证明可公开开放或全格式兼容。

## 决定后的最小闭环（尚未实施）

批准变调内部例外后，只接一条实际生产调用链：reader → 内部MFT processor → WASAPI；默认1严格旁路且不创建MFT，公共unsupported不变。生产仅1倍运行加正式测试驱动非1内部行为，不用死代码、测试钩子或模拟成功sink。首先用现有正式测试项目写一个失败测试，再实现同一slice；核COM ABI和真实协商结果后决定精确帧/延迟断言，不预写虚构滤波尾长。

必要回归包括：整段/任意分块连续性、有限输入总帧与EOS drain、左右不同频标不串扰、1倍逐字节一致、换速只影响新段且旧padding不重解释、取消/SeekReset flush丢旧滤波状态、ReleaseBuffer成功后真实输出→源帧映射、Pause冻结、旧命令generation隔离。先单项通过，再双架构定向/related；最终COM/Native与设备声学分别验收。若选择保音调，则先补组件或原版证据，不把Resampler改名为time-stretch。

## 本轮精确执行账与门

|项|本轮x64|本轮x86|证据/原因|
|---|---|---|---|
|新增PCM定向测试|NotRun；0执行，exit不适用|NotRun；0执行，exit不适用|无生产/测试修改；政策待决，无TRX|
|Related222|NotRun；exit不适用|NotRun；exit不适用|历史各222/222 exit0见前序报告，不认证本轮新DSP|
|COM filtered45|NotRun；exit不适用|NotRun；exit不适用|历史各45/45，不声称本轮跑过|
|NativeRatePreflight|NotRun；exit不适用|NotRun；exit不适用|历史passed不替Opened/DSP|
|系统MFT激活/离线非1处理|NotRun|NotRun|公开API文档不是本机注册/执行收据|
|设备/Opened声学|历史Blocked，不重试|历史Blocked，不重试|端点0/0x80070490沿用交接，不冒称本轮重测|
|非0/1实际DSP / 整体|未实现 / OverallOpen|未实现 / OverallOpen|未选择输出政策，不开放公开门|

本轮生产/测试修改0；新增NuGet/项目/Tools/测试钩子/假sink均0；build/test/publish/sandbox/终端/脚本/子智能体调用均0。无新二进制、TRX、process-exit或Results路径，不能伪填exit0。文档使用现有专用读写并回读；没有盘点、清理、移动artifacts或改变输出配置。

历史证据只导航到 [消费时钟最终验证](audio-consumption-clock-final-native-validation.md) 与 [消费时钟首切片](audio-rate-consumption-clock-first-slice.md)，并非本轮重新核证。下一唯一任务：取得上面兼容例外决定，或在真实端点环境取得该固定矩阵的原版/repeat音调证据，然后实施一个PCM闭环；不再重复无Open preflight充当DSP进展。
