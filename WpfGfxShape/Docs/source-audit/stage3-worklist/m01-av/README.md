# M01 AV

选题提示：`playback-state`（播放、暂停和停止后的可见状态）、`media-notifications`（打开、结束或失败时的通知及其顺序）。

[阶段二入口](../../plans/m01-av/) · [编写规范](../AUTHORING.md) · [总入口](../README.md)

## 待办

- [ ] M01-0033 [核验] 单独清空视频源或目标矩形时，另一矩形保持原值且仍可读回
  原版分别保存归一化源与目标，空输入只清对应字段；查询可省略源输出但仍写目标。候选单一绘制 `Rect` 不是同职责入口。[F023 M080/N80](../../reviews/m01-av/reconciliation-r04-c06-m080-n80.md#L3-L5) · [F023 M081/N81](../../reviews/m01-av/reconciliation-r04-c06-m081-n81.md#L3-L5)
  候选：`GeneratedVideoDrawingResource.ProcessUpdate` 仅为目标矩形旁证。若替换宿主调用视频位置接口，先定位实际入口；用两组非零值分别测单空及双空，读回须只有传空的字段归零，省略源输出仍须返回正确目标及 `S_OK`。

- [ ] M01-0032 [核验] 视频合成遇到无就绪帧或无媒体类型时，成功跳过新帧而不中止渲染
  原版 `BeginComposition` 将两种瞬态失败化为 `S_OK` 且无新帧；候选已见合成失败可上抛并跳过渲染，目标分支能否收到这两码未证。[F025 M007/N07](../../reviews/m01-av/reconciliation-r04-c07-m007-n07.md#L5-L13)
  候选：`VideoSlave.BeginComposition` → `VideoComposition` → `SameThreadChannel`。在目标合成分支分别制造 `WGXERR_AV_NOREADYFRAMES` 和 `WGXERR_AV_NOMEDIATYPE`，两次均须成功、不发新帧通知、不中止本轮后续渲染。

- [ ] M01-0031 [核验] 硬件视频遇到强制回退错误时，改选软件设备并按回退结果结算
  原版命中 `DDERR_SURFACELOST` 即回退，helper 返回回退结果；候选可见路径传播负值或预选软件目标，目标 provider 是否承担错误触发回退未证。[F025 M006/N06](../../reviews/m01-av/reconciliation-r04-c07-m006-n06.md#L5-L13)
  候选：`SystemVideoSample` 的 renderer 槽 3/4 → 硬件视频绘制。固定实际绑定，硬件起步注入该码：成功须切到软件并更新 mixer；另令回退失败且产生不同 HRESULT，回退层须返回该值，替代初始化须传播它，替代 `BeginRender` 须仍返回 `S_OK`。

- [ ] M01-0030 [核验] 旧视图提交遇到版本变化时，拒绝陈旧写入并允许下一次取帧
  原版版本失配仍释放占用并推进连续性；候选锁内发布是否会接受失效工作待证。[E07 M016/M017-N01](../../issues/m01-av/M01-E07-I001.md#L54-L55) · [E08 M002-N01](../../issues/m01-av/M01-E08-I001.md#L8)
  候选：`IndependentVideoFrameOwner.Publish` 与 `IndependentVideoPlaybackOwner` 的 seek/发布路径。让待提交帧跨 seek 完成，旧帧不得覆盖新状态，随后提交的新代帧仍可取得。

- [ ] M01-0029 [核验] 等时帧可用或仅有未来帧时，按暂停选帧规则呈现
  原版优先选最近的过去或等时帧，仅在许可时选最近的未来帧，否则回退到合资格的保留帧；候选单 pending 的等效行为待证。[E07 M025-N01](../../issues/m01-av/M01-E07-I001.md#L10) · [E08 M004/M006-N01](../../issues/m01-av/M01-E08-I001.md#L13-L15)
  候选：`IndependentVideoPlaybackOwner` 的暂停/帧发布与 `IndependentVideoFrameOwner.Acquire`。用零时刻、等时帧和仅有未来帧的样本对照，禁止前看的路径不得提前显示未来帧，保留帧仍须可读。

- [ ] M01-0028 [核验] 持有软件视频帧后发布下一帧，旧帧在借用期内保持可读
  原版软件 buffer 将 bitmap 别名到 D3D 内存，候选构建独立快照；替换后能否满足同一借用期合同待证。[E06 M003-N01](../../issues/m01-av/M01-E06-I001.md#L14)
  候选：`IndependentVideoFrameOwner.Acquire` 与 `SystemVideoSample.Close`。持有首帧并发布不同像素的下一帧，分别比较两帧；首帧在归还前须可读且内容不被后帧覆盖。

- [ ] M01-0027 [核验] 硬件位图获取失败或用完时，保留调用方可见的输出与完成语义
  原版成功输出 AddRef、失败保留输出且 `DoneWithBitmap` 恒成功无操作；局部候选先清输出，关闭租约会释放引用且可能失败，同层对应待证。[E05 M003/M004-N01](../../issues/m01-av/M01-E05-I001.md#L13-L14)
  候选：`SystemVideoSample.Acquire` / `Close`。给输出预置值并使获取失败，再对成功获取的租约执行结束使用；替换边界须保持原输出与完成结果，并保证已交付引用在借用期内可用。

- [ ] M01-0026 [差异] 设备管理器公开 QueryInterface 收到空输出时，保留 E_INVALIDARG
  原版公开入口对空输出返回 `E_INVALIDARG`，局部候选媒体身份入口返回 `E_POINTER`；只确认入口差异，不假定 IID 或设备职责等价。[E02-H009-N01 / E02-M012-N01](../../issues/m01-av/M01-E02-I001.md#L7-L17)
  候选：`IndependentMediaIdentity.Query` 或实际承接设备管理器公开查询的入口。向替换边界传受支持 IID 和空输出，调用者须看到 `E_INVALIDARG`，且不得产生额外持有引用。

- [x] M01-0025 [核验] 取消或更换计时器时若有回调在途，不遗留旧唤醒
  原版用 timer/key 身份协调取消和正在设定的请求，不保证已入场回调排空；候选用读取消、唤醒和线程退出，旧回调的可见效果待证。[C01 M014/M015/M017-N01](../../issues/m01-av/M01-C01-I001.md#L104-L110) · [调度与关闭](../../issues/m01-av/M01-C01-I001.md#L140-L150)
  `IndependentVideoPlaybackOwner`：分别在旧 PTS 到期前后 seek，均观察到旧截止点之后的新帧，旧帧不重发；跨线程在 `FrameReady` 在途时关闭，关闭完成后无帧通知。Windows x64/x86 各 3/3 通过。

- [ ] M01-0024 [核验] 暂停或时钟服务关闭后，保留渲染与混合的不同取时回退
  原版将渲染回退为 `MAXLONGLONG`、混合回退为 `0`，已启动但无时钟时两者用无效时间；候选 PTS/Stopwatch 与音频消费位置的职责对应待证。[C01 M005–M007-N01](../../issues/m01-av/M01-C01-I001.md#L188-L202) · [混合回退](../../issues/m01-av/M01-C01-I001.md#L223-L229)
  候选：`IndependentVideoPlaybackOwner` 的 PTS 调度与 `AudioConsumptionTimeline`。对照未启动、已启动无时钟及服务关闭三态，渲染选帧和混合帧接纳须符合原回退；普通取时失败不得作为有效时间消费。

- [ ] M01-0023 [核验] 预卷完成后，核对元数据可见性及通知失败后的重发
  原版依次刷新七项状态，事件提交成功后才置已通知标志，失败不回滚已刷新项；候选异步提交 Opened 后派发通知，未证失败后的重发与去重对应。[I017（M028、M098）](../../issues/m01-av/M01-AV-I017.md)
  候选 `IndependentMediaIdentity.ObserveOpenAsync` / `TryCommitOpen` / `Notify`：记录首个回调内的元数据及事件顺序；使首次事件提交失败，再触发预卷处理，按原版结果核对重发次数和成功后的去重。
- M01-0022：已合并至 [M10 主清单](../m10-abi/README.md#待办)的 M10-0038。
- [x] M01-0021 [核验] 旧渲染宿主查询表面提供者时，确认能取得同一媒体的渲染器
  原 `CWmpPlayer` 的 provider IID 查询成功并增引用，媒体 IID 分支则因第二个 if 的 else 最终失败并清输出；候选公开 Query 仅接受 MediaId/IUnknown。不能把原媒体 IID 的失败转成兼容要求。[I013（M029）](../../issues/m01-av/M01-AV-I013.md)
  已核：`GeneratedMediaPlayerResource` 生产入口接替，不伪造 provider。内部测试验证调用方释引用后同媒体仍可渲染、帧租约及资源持有引用配对释放；原版/候选 x64、x86 独立运行均用同一纯视频素材，公开 `VideoDrawing` 回读红蓝帧一致，四份结果均 Green。
- M01-0020：已合并至 [M10 主清单](../m10-abi/README.md#待办)的 M10-0019。
- M01-0019：已合并至 [M10 主清单](../m10-abi/README.md#待办)的 M10-0033。
- M01-0018：已合并至 [M10 主清单](../m10-abi/README.md#待办)的 M10-0018。
- M01-0017：已合并至 [M10 主清单](../m10-abi/README.md#待办)的 M10-0017。
- M01-0016：已合并至 [M10 主清单](../m10-abi/README.md#待办)的 M10-0037。
- M01-0015：已合并至 [M10 主清单](../m10-abi/README.md#待办)的 M10-0036。
- [ ] M01-0014 [差异] 仅一维自然尺寸有效时，保留独立尺寸及视频存在性的查询语义
  原自然宽高分别读缓存，不要求另一维有效；原 render-config 路径以尺寸 OR 发布视频标志。候选尺寸和视频查询受双正尺寸及状态门控制，Failed 另有分支。[I013（M009–M010）](../../issues/m01-av/M01-AV-I013.md) · [I017（M025）](../../issues/m01-av/M01-AV-I017.md)
  候选 `IndependentMediaIdentity.Dimension` / `Video` / `PublishMetadata`：在受支持路径分别提交仅宽或仅高、再补齐另一维，核对各次宽、高、HasVideo 与 HRESULT，不能把尚无另一维当作两维均未知。
- [ ] M01-0013 [差异] 重开相同 URL 或更换 URL 遇到分配失败时，保留可观察的状态边界
  原同串直接成功；换串先清缓存和旧 URL，再复制、提交，失败不回滚。候选入口先构造托管字符串才判同串，换源先建新 owner 再替换，并异步打开。[I013（M005）](../../issues/m01-av/M01-AV-I013.md) · [I017（M017）](../../issues/m01-av/M01-AV-I017.md)
  候选 `IndependentMediaIdentity.Open` / `BeginOpen`：已有媒体时分别重传同串和换串，并注入入口复制或创建失败；核对同步 HRESULT、旧源和缓存的可见性及随后失败通知，区分提交失败与异步打开失败。
- [ ] M01-0012 [核验] 强制刷新黑帧分配失败后，核对旧帧保留、一次性 ready 和错误通知
  原 `ForceFrameUpdate` 先置 ready；分配失败保留旧源和尺寸、不撤销 ready，并提交 `AVMediaFailed/E_OUTOFMEMORY`。候选帧缓存、按次位图物化和 pending 消费尚未证明承担同一失败责任。[I012（M012–M013）](../../issues/m01-av/M01-AV-I012.md)
  候选 `VideoSlave.BeginComposition` / `IndependentVideoFrameOwner` 帧物化：在已有源的适用刷新路径注入分配失败，核对旧尺寸和像素保持、连续两次 composition 仅一次取到 ready、失败事件及其相对顺序。
- [ ] M01-0011 [差异] 无真实视频样本但原版会提供黑帧时，保持实际绘制结果
  原 dummy 可在不检查 ready 的情况下成功交付 BGR32 黑源并给出已有尺寸；候选在 Opening、Closed、Failed 或纯音频等分支可成功无样本，无样本时渲染器跳过绘制。[I012（M003、M006）](../../issues/m01-av/M01-AV-I012.md) · [I017（M033）](../../issues/m01-av/M01-AV-I017.md)
  候选 `IndependentMediaIdentity` 样本获取入口 / `GeneratedHardwareVisualRenderer`：在原版实际启用 dummy 的路径上用非黑背景对照相同渲染帧；验收黑色覆盖范围和尺寸，不要求内部新增 dummy。
- [ ] M01-0010 [核验] 禁止打开任意媒体时，核对来源与协议仍受同一策略限制
  原 `canOpenAnyMedia` 下传，关闭它时经 `IObjectSafety` 对 `IDispatch` 设置两个安全位；候选 `canOpen` 仅作创建输入校验，`requireVideoOnly` 为独立输入，MF reader 路径未证明具有等效的来源策略。[I009（M004-R）](../../issues/m01-av/M01-AV-I009.md) · [I013（M003）](../../issues/m01-av/M01-AV-I013.md) · [I017（M097）](../../issues/m01-av/M01-AV-I017.md)
  候选 `SystemMediaSource.Create` / `IndependentMediaIdentity.BeginOpen` / `IndependentVideoPlaybackOwner.OpenAsync`：用受支持的允许与拒绝样例在策略开启、关闭时对照是否打开，以及拒绝的 HRESULT 或失败事件；区分媒体类型限制与来源限制。
- [ ] M01-0009 [差异] 带字符串的事件提交遇到复制或封包分配失败时，保留同步与异步错误边界
  原版入队前复制两串，复制失败立即返回且不入队；候选保存字符串引用，封包分配发生在异步 Run，提交成功不表示派送成功。[I004](../../issues/m01-av/M01-AV-I004.md)
  候选 `MediaEventProxy.RaiseEvent` / `EventItem.Run`：分别注入原版复制失败、候选对应分配失败和提交后封包失败；记录提交返回、入队及回调，原同步失败场景须同步返回对应 HRESULT，后续派送失败不得冒充提交失败。
- [ ] M01-0008 [差异] 释放事件所有者时，核对已排队但尚未准入的通知是否仍交付
  原版 EventItem 独立持有代理，Run 不检查所有者是否析构；候选 Dispose 摘除代理后，未准入项跳过，已准入项仍可继续，Completion 等待项清理。[I004](../../issues/m01-av/M01-AV-I004.md)
  候选 `MediaEventProxy.Dispose` / `EventItem.Run`：在合法宿主关闭流程中分别阻塞至准入前及准入后，比较原版回调交付次数；候选 Completion 不得在最后一项清理前完成。
- [x] M01-0007 [核验] 唤醒信号在入队后失败时，事件引用只由一方归还
  候选先入队再 Set，Set 抛出时调用方尚未标记已转交，队列却可能已持项；合法生命周期中能否触发尚未证实。[I003](../../issues/m01-av/M01-AV-I003.md) · [I004](../../issues/m01-av/M01-AV-I004.md)
  第一分支通过：`FinalShutdown` 只还全局引用，末次 `Release` 与 `AddItem` 同锁置 `_stopping`；`ThreadMain` 正常或异常退出均在 `finally` 先同锁置 `_exited`，再排空并释放信号，故已入队的 Set 不会因关闭失败。`MediaEventProxy.Dispose` 同所有者锁摘除后各还代理、线程引用一次；`Enqueue` 未移交自还，移交后由出队或退出排空的 `EventItem.Dispose` 单次归还。
- [ ] M01-0006 [核验] 同一状态项重复提交或在 Run 中重排队时，保持去重与执行次数
  原版按排队标记去重，出队先清标记，允许 Run 内重排队；候选队列按一次性所有权入队并在 Run 后 Dispose，已知事件入口每次新建项。[I003](../../issues/m01-av/M01-AV-I003.md)
  候选 `StateThread.AddItem` / `MediaEventProxy.Enqueue`：若替换范围包含可复用项，验证出队前重复提交只执行一次、Run 内重排队恰再执行一次且不中途释放；否则证明所有纳入替换的入口都仅移交新项一次。
- [x] M01-0005 [差异] 另一线程在回调进行中关闭代理时，核对 Shutdown 的返回边界
  原版回调和 Shutdown 共用一把锁，跨线程关闭等待正在执行的回调；候选持临时引用后锁外回调，已取快照的回调可在 Shutdown 返回后开始或继续。[I002](../../issues/m01-av/M01-AV-I002.md) · [I004](../../issues/m01-av/M01-AV-I004.md)
  候选 `MediaEventProxy.Shutdown` / `EventProxy.RaiseEvent`：在另一线程的回调体内阻塞，记录回调退出与关闭返回先后，跨线程观察须与原版一致；关闭后新请求不得触发回调。同线程重入不按排空验收。
- [x] M01-0004 [差异] 创建代理或查询接口的输出指针为空时，保持 ABI 错误码
  原版创建导出和代理 QueryInterface 对空输出返回 E_INVALIDARG；候选对应入口返回 E_POINTER。原版创建导出对空描述符也返回 E_INVALIDARG，候选返回 E_POINTER。[I002](../../issues/m01-av/M01-AV-I002.md)
  候选 `EventProxyExports` 创建导出 / QueryInterface 槽 0：分别传空描述符、空创建输出、空查询输出，逐项比对原版 HRESULT；使用有效创建输出槽测空描述符时，哨兵值保持不变。
- [ ] M01-0003 [核验] 创建代理失败时，按接管阶段准确归还描述符所有权
  原版先复制描述符，锁初始化失败后析构调用 Dispose；候选接管前校验或分配失败不调用 Dispose，接管后发布失败经 Release 清理；两端失败阶段不能直接等同。[I002](../../issues/m01-av/M01-AV-I002.md)
  候选 `EventProxyExports` 创建导出 / `EventProxy.Create`：对合法描述符分别验证接管前后失败，记录发布结果和处置回调次数；ABI 输出槽保持原值，接管前由调用方、接管后由代理各在对应场景处置一次。
- [ ] M01-0002 [核验] 关闭期最终释放遇到原版筛选的异常时，避免改变进程终止行为
  原版析构仅筛掉指定 CLR 进程关闭异常；候选 Release 用 finally 清理，异常若传播至 ABI 则 FailFast。支持环境下合法关闭能否触发该路径尚未证实。[I002](../../issues/m01-av/M01-AV-I002.md)
  候选 `EventProxy.Release` / `EventProxyExports` 槽 2：在支持环境中验证合法关闭不会触及该异常，或对原版确实吞掉的同类异常确认候选也能正常返回且不终止进程；不以吞掉其他异常通过。
- [ ] M01-0001 [核验] 帧通知期间合法重入请求 UI 通知时，核对下一次消费结果
  原版持锁逐项回调并在回调后消费 UI 标记；候选锁内取强引用快照、先清标记再锁外回调。重入置位影响后续通知，实际允许的重入与调度尚待证。[I001](../../issues/m01-av/M01-AV-I001.md)
  候选 `CompositionNotifier` 帧通知 / UI 请求置位入口：若调用合同允许回调内重新请求，连续送两次帧，比较每次是否触发 UI 通知及次数；否则证明真实接入不会如此重入。
