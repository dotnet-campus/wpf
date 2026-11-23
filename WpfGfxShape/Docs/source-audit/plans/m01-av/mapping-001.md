# M01 候选定位 001：通知逻辑组

范围仅M01-F012-M001–M008；保留阶段一定位并同步既有B001–B005静态审查状态，本次不新增审查。revision/hash=Unknown。
原根S=`src/Microsoft.DotNet.Wpf/src/WpfGfx/core/av/`；候选根C=`WpfGfxShape/Code/WpfGfxShape/`。

## 实际读取证据

- S+CompositionNotifier.h:1–91、cpp:1–217，均全文；声明/定义见[方法页](../../inventory/m01-av/methods-001.md)。
- C+Core/Av/CompositionNotifier.cs:1–108全文，定义ICompositionVideoNotification及CompositionNotifier。
- C+Core/Av/MediaInstance.cs:1–36全文，12行实例化Notifier，并注入Events.RaiseEvent(13)回调，17行暴露Notifier。
- 目录限定内容搜索CompositionNotifier命中上述两文件与IndependentMediaIdentity.cs:604注释；搜索不是全候选调用链完成。

## 映射事实与缺口

M004–M008的候选方法实际包含资源注册/移除、NewFrame回调、失效回调及UI帧标记这些操作落点，故不只按同名登记。
M006原cpp:143调用资源NewFrame、158调用媒体事件；候选cs:78调用NewFrame、83调用注入Action，MediaInstance.cs:12接事件。
只定位此合同切片，不推定锁/所有权/错误码/时序等价；M004/M005已有[B004](../../reviews/m01-av/M01-B004.md)/[B005](../../reviews/m01-av/M01-B005.md)静态Reviewed交付，均关联I001 NeedsEvidence；M006–M008仍NotReviewed。
M001构造已由B001定位为CandidateMapped / Reviewed / NoneRecorded；M003 Init已由B003定位构造连接切片为CandidateMapped / Reviewed / Issue（I001 NeedsEvidence），无同签名Init不代表缺实现或等价。
M002析构为Unmapped / Reviewed / Issue（同一I001 NeedsEvidence），不因托管GC或MediaInstance.Dispose存在而声称映射完成，也不判NotImplemented。
方法映射CandidateMapped7；NeedsEvidence0；Unmapped1；NotImplemented0。累计静态Reviewed5/局部8，余3未审，问题NeedsEvidence1、Confirmed0；全M01方法分母Unknown / MethodInventoryIncomplete。

## 候选新增与共享

ICompositionVideoNotification.cs接口实际位于CompositionNotifier.cs:3–7，不存在独立同名物理文件；其边界CandidateOnly。
MediaInstance.cs生命周期仅作为候选连接证据，不计成新增原方法；其自身原方法待A子域。
候选构造的Action注入属于M001/M003共享连接切片，不重复建立原方法行；完整失败清理、生命周期和实际业务接入仍待证。
AudioConsumptionTimeline.cs:1–81已全文定位独立音频消费时钟候选，但原ClockWrapper只部分读取，不能映射成等价或计入本页7个映射。

## 待查候选范围（仅结构线索，均未完成映射）

- A：Abi/MediaExports.cs、Core/Av/IndependentMediaIdentity.cs、SystemMediaModule.cs、SystemMediaSource.cs、MediaInstance.cs。
- B：IndependentMediaIdentity与IndependentAudioPlaybackOwner/IndependentVideoPlaybackOwner，状态映射待真实调用链。
- C/E：VideoComposition、VideoSlave、IndependentVideoFrameOwner、SystemVideoSample、MediaFoundationSample、CancellableVideoReaderOwner及Core/Direct3D9VideoDrawPipeline.cs。
- D：Abi/EventProxyExports.cs与Core/Av/EventProxy、MediaEventProxy、StateThread。
- F：不可凭缺同名cs判缺实现；须跨候选根搜索globals/util/trace/loader落点。
上述文件由项目枚举实际存在，但除已读证据外均Unmapped线索；CandidateOnly全清单Unknown。

## 后续证据

当前唯一下一批M01-B006 / M01-F012-M006 NotifyComposition复杂单方法，待串行分派；注册者/调用者/关闭链、锁内外callback、重入注销、失败与引用寿命仍待后续明确取证，不授权本次扩审。
动态证据后续另派：事件数量/顺序、资源替换、线程关闭与Native双架构同冻结对照；本轮x86/x64=NotRun。
