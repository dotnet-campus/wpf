# M10 组页003

[模块索引](index.md) · [规则](../rules.md) · [原queue](../../plans/m10-abi/queue-001.md) · [物理路径002](../../inventory/m10-abi/files-002.md) · [上一页](checklist-002.md)

17组/21文件；全部 PendingExpansion，方法 Unknown / MethodInventoryIncomplete，NotReviewed。三个子门依规则包括完整签名/定义行/条件/原methodId及共享去重、逐签名有限审查和支持/映射处置、证据状态同步回读。零方法须证据，无法解析保持NeedsEvidence；Unmapped不跳审，不凭同名缺失判缺实现。不预造空review。Generated/processed归M12，不在本页重列；生成器与schema仅待合同取证，不执行。

**I01–I17 模块组合核验：** [逐组覆盖、局部候选回链与独立缺口](module-verification-c01-i17.md)。[I01–I05 逐包待证双向对账](module-issue-reconciliation-i01-i05.md)已全文回读并结转 40 包／17 个开放追踪簇。[I06–I17 双向对账](module-issue-reconciliation-i06-i17.md#i06-i17-issues)全文回读后结转 35 个静态处置键、24 个正式未证键。既有静态处置不升级为正式验收。

<a id="i01-task"></a>

- [ ] M10-S2-I01 — I01；[queue I01](../../plans/m10-abi/queue-001.md#L46)；[权威账](index.md#i01-local)；静态闭合，正式 `NeedsEvidence`。
  - [x] `I01:93` `static CompositionEngineLock Acquire()` — [P01](i01-p01-lock-copy-resource-imports.md)。
  - [x] `I01:108` `void CompositionEngineLock.Dispose()` — [P01](i01-p01-lock-copy-resource-imports.md)。
  - [x] `I01:132` `static unsafe void DUCE.CopyBytes(byte*, byte*, int)` — [P01](i01-p01-lock-copy-resource-imports.md)；锁、缓冲区与导入合同待证，另 2 声明不计方法。
  - [P02 通道及呈现导入](i01-p02-channel-imports.md)：6 条声明，累计 8；绑定、句柄和封送待证，不计方法。
  - [P03 命令发送导入](i01-p03-command-imports.md)：6 条声明，累计 14；缓冲区、分段事务和句柄合同待证，不计方法。
  - [P04 释放、通知与通道消息导入](i01-p04-channel-message-imports.md)：5 条声明，累计 19；实际封送及错误传播待证，不计方法。
  - [P05 通道消息声明与布局](i01-p05-message-layout.md)：1 个支持包；实际 ABI 与未表示消息消费待证，不计方法。
  - [x] `I01:401` `public DUCE.Channel.Channel(DUCE.Channel, bool, IntPtr, bool)` — [P06](i01-p06-channel-lifetime.md)。
  - [x] `I01:515` `internal void DUCE.Channel.Close()` — [P06](i01-p06-channel-lifetime.md)，失败后所有权待证。
  - [x] `I01:698` `internal bool DUCE.Channel.IsConnected.get` — [P06](i01-p06-channel-lifetime.md)。
  - [x] `I01:733` `internal bool DUCE.Channel.IsSynchronous.get` — [P06](i01-p06-channel-lifetime.md)。
  - [x] `I01:744` `internal bool DUCE.Channel.IsOutOfBandChannel.get` — [P06](i01-p06-channel-lifetime.md)。
  - [x] `I01:431` `internal void DUCE.Channel.Commit()` — [P07](i01-p07-channel-submit.md)。
  - [x] `I01:460` `internal void DUCE.Channel.CloseBatch()` — [P07](i01-p07-channel-submit.md)。
  - [x] `I01:487` `internal void DUCE.Channel.SyncFlush()` — [P07](i01-p07-channel-submit.md)，同步完成点待证。
  - [x] `I01:543` `internal void DUCE.Channel.Present()` — [P07](i01-p07-channel-submit.md)，呈现绑定与异步行为待证。
  - [x] `I01:562` `internal bool DUCE.Channel.CreateOrAddRefOnChannel(object, ref DUCE.ResourceHandle, DUCE.ResourceType)` — [P08](i01-p08-channel-resources.md)。
  - [x] `I01:602` `internal DUCE.ResourceHandle DUCE.Channel.DuplicateHandle(DUCE.ResourceHandle, DUCE.Channel)` — [P08](i01-p08-channel-resources.md)。
  - [x] `I01:635` `internal bool DUCE.Channel.ReleaseOnChannel(DUCE.ResourceHandle)` — [P08](i01-p08-channel-resources.md)。
  - [x] `I01:671` `internal uint DUCE.Channel.GetRefCount(DUCE.ResourceHandle)` — [P08](i01-p08-channel-resources.md)；引用、复制与计数待证留本包。
  - [x] `I01:757` `internal unsafe void DUCE.Channel.SendCommand(byte*, int)` — [P09](i01-p09-channel-command.md)。
  - [x] `I01:774` `internal unsafe void DUCE.Channel.SendCommand(byte*, int, bool)` — [P09](i01-p09-channel-command.md)。
  - [x] `I01:818` `internal unsafe void DUCE.Channel.BeginCommand(byte*, int, int)` — [P09](i01-p09-channel-command.md)。
  - [x] `I01:863` `internal unsafe void DUCE.Channel.AppendCommandData(byte*, int)` — [P09](i01-p09-channel-command.md)。
  - [x] `I01:903` `internal void DUCE.Channel.EndCommand()` — [P09](i01-p09-channel-command.md)，分批、缓冲寿命与回滚待证。
  - [x] `I01:927` `internal void DUCE.Channel.SendCommandBitmapSource(DUCE.ResourceHandle, BitmapSourceSafeMILHandle)` — [P10](i01-p10-channel-safehandles.md)。
  - [x] `I01:948` `internal void DUCE.Channel.SendCommandMedia(DUCE.ResourceHandle, SafeMediaHandle, bool)` — [P10](i01-p10-channel-safehandles.md)，封送与最后释放待证。
  - [x] `I01:714` `internal ChannelMarshalType DUCE.Channel.MarshalType.get` — [P11](i01-p11-channel-notifications.md)。
  - [x] `I01:986` `internal void DUCE.Channel.SetNotificationWindow(IntPtr, WindowMessage)` — [P11](i01-p11-channel-notifications.md)。
  - [x] `I01:1016` `internal void DUCE.Channel.WaitForNextMessage()` — [P11](i01-p11-channel-notifications.md)。
  - [x] `I01:1051` `internal bool DUCE.Channel.PeekNextMessage(out MilMessage.Message)` — [P11](i01-p11-channel-notifications.md)，消息缓冲和消耗待证。
  - [x] `I01:1096` `public DUCE.Resource.Resource(DUCE.ResourceHandle)` — [P12](i01-p12-single-channel-resource.md)。
  - [x] `I01:1107` `public bool DUCE.Resource.CreateOrAddRefOnChannel(object, DUCE.Channel, DUCE.ResourceType)` — [P12](i01-p12-single-channel-resource.md)。
  - [x] `I01:1127` `public bool DUCE.Resource.ReleaseOnChannel(DUCE.Channel)` — [P12](i01-p12-single-channel-resource.md)。
  - [x] `I01:1144` `public bool DUCE.Resource.IsOnChannel(DUCE.Channel)` — [P12](i01-p12-single-channel-resource.md)。
  - [x] `I01:1156` `public DUCE.ResourceHandle DUCE.Resource.Handle.get` — [P12](i01-p12-single-channel-resource.md)，值复制和调用者所有权待证。
  - [x] `I01:1167` `public static explicit operator uint(DUCE.ResourceHandle)` — [P13](i01-p13-resource-handle.md)。
  - [x] `I01:1174` `public DUCE.ResourceHandle.ResourceHandle(UInt32)` — [P13](i01-p13-resource-handle.md)。
  - [x] `I01:1179` `public bool DUCE.ResourceHandle.IsNull.get` — [P13](i01-p13-resource-handle.md)，布局与值语义不替代实际封送证据。
  - [x] `I01:1198` `public DUCE.Map<ValueType>.Entry.Entry(object, ValueType)` — [P14](i01-p14-generic-map-core.md)。
  - [x] `I01:1217` `public bool DUCE.Map<ValueType>.IsEmpty()` — [P14](i01-p14-generic-map-core.md)。
  - [x] `I01:1237` `private int DUCE.Map<ValueType>.Find(object)` — [P14](i01-p14-generic-map-core.md)。
  - [x] `I01:1275` `public void DUCE.Map<ValueType>.Set(object, ValueType)` — [P14](i01-p14-generic-map-core.md)。
  - [x] `I01:1312` `public bool DUCE.Map<ValueType>.Remove(object)` — [P14](i01-p14-generic-map-core.md)，键域及复制后的状态待证。
  - [x] `I01:1364` `public bool DUCE.Map<ValueType>.Get(object, out ValueType)` — [P15](i01-p15-generic-map-read.md)。
  - [x] `I01:1392` `public int DUCE.Map<ValueType>.Count()` — [P15](i01-p15-generic-map-read.md)。
  - [x] `I01:1411` `public object DUCE.Map<ValueType>.Get(int)` — [P15](i01-p15-generic-map-read.md)，索引约束和调用方快照待证。
  - [x] `I01:1444` `public DUCE.Map.Entry.Entry(object, DUCE.ResourceHandle)` — [P16](i01-p16-map-core.md)。
  - [x] `I01:1462` `public bool DUCE.Map.IsEmpty()` — [P16](i01-p16-map-core.md)。
  - [x] `I01:1472` `private int DUCE.Map.Find(object)` — [P16](i01-p16-map-core.md)。
  - [x] `I01:1506` `public void DUCE.Map.Set(object, DUCE.ResourceHandle)` — [P16](i01-p16-map-core.md)。
  - [x] `I01:1560` `public bool DUCE.Map.Remove(object)` — [P16](i01-p16-map-core.md)，零值与共享列表的调用约束待证。
  - [x] `I01:1604` `public bool DUCE.Map.Get(object, out DUCE.ResourceHandle)` — [P17](i01-p17-map-read.md)。
  - [x] `I01:1632` `public int DUCE.Map.Count()` — [P17](i01-p17-map-read.md)。
  - [x] `I01:1651` `public object DUCE.Map.Get(int)` — [P17](i01-p17-map-read.md)，索引调用约束待证。
  - [x] `I01:1697` `public bool DUCE.MultiChannelResource.CreateOrAddRefOnChannel(object, DUCE.Channel, DUCE.ResourceType)` — [P18](i01-p18-multichannel-lifetime.md)。
  - [x] `I01:1722` `public DUCE.ResourceHandle DUCE.MultiChannelResource.DuplicateHandle(DUCE.Channel, DUCE.Channel)` — [P18](i01-p18-multichannel-lifetime.md)。
  - [x] `I01:1760` `public bool DUCE.MultiChannelResource.ReleaseOnChannel(DUCE.Channel)` — [P18](i01-p18-multichannel-lifetime.md)，持锁与所有权待证。
  - [x] `I01:1783` `public DUCE.ResourceHandle DUCE.MultiChannelResource.GetHandle(DUCE.Channel)` — [P19](i01-p19-multichannel-query.md)。
  - [x] `I01:1801` `public bool DUCE.MultiChannelResource.IsOnChannel(DUCE.Channel)` — [P19](i01-p19-multichannel-query.md)。
  - [x] `I01:1811` `public bool DUCE.MultiChannelResource.IsOnAnyChannel.get` — [P19](i01-p19-multichannel-query.md)。
  - [x] `I01:1817` `public int DUCE.MultiChannelResource.GetChannelCount()` — [P19](i01-p19-multichannel-query.md)。
  - [x] `I01:1822` `public DUCE.Channel DUCE.MultiChannelResource.GetChannel(int)` — [P19](i01-p19-multichannel-query.md)。
  - [x] `I01:1828` `public uint DUCE.MultiChannelResource.GetRefCountOnChannel(DUCE.Channel)` — [P19](i01-p19-multichannel-query.md)，调用者同步及枚举一致性待证。
  - [x] `I01:1851` `internal static void DUCE.CompositionNode.SetTransform(DUCE.ResourceHandle, DUCE.ResourceHandle, DUCE.Channel)` — [P20](i01-p20-visual-properties.md)。
  - [x] `I01:1877` `internal static void DUCE.CompositionNode.SetEffect(DUCE.ResourceHandle, DUCE.ResourceHandle, DUCE.Channel)` — [P20](i01-p20-visual-properties.md)。
  - [x] `I01:1903` `internal static void DUCE.CompositionNode.SetCacheMode(DUCE.ResourceHandle, DUCE.ResourceHandle, DUCE.Channel)` — [P20](i01-p20-visual-properties.md)，端到端派发待证。
  - [x] `I01:1928` `internal static void DUCE.CompositionNode.SetOffset(DUCE.ResourceHandle, double, double, DUCE.Channel)` — [P20](i01-p20-visual-properties.md)。
  - [x] `I01:1954` `internal static void DUCE.CompositionNode.SetContent(DUCE.ResourceHandle, DUCE.ResourceHandle, DUCE.Channel)` — [P20](i01-p20-visual-properties.md)。
  - [x] `I01:1979` `internal static void DUCE.CompositionNode.SetAlpha(DUCE.ResourceHandle, double, DUCE.Channel)` — [P21](i01-p21-visual-render-properties.md)。
  - [x] `I01:2004` `internal static void DUCE.CompositionNode.SetAlphaMask(DUCE.ResourceHandle, DUCE.ResourceHandle, DUCE.Channel)` — [P21](i01-p21-visual-render-properties.md)。
  - [x] `I01:2029` `internal static void DUCE.CompositionNode.SetScrollableAreaClip(DUCE.ResourceHandle, Rect?, DUCE.Channel)` — [P21](i01-p21-visual-render-properties.md)，路由待证。
  - [x] `I01:2063` `internal static void DUCE.CompositionNode.SetClip(DUCE.ResourceHandle, DUCE.ResourceHandle, DUCE.Channel)` — [P21](i01-p21-visual-render-properties.md)。
  - [x] `I01:2088` `internal static void DUCE.CompositionNode.SetRenderOptions(DUCE.ResourceHandle, MilRenderOptions, DUCE.Channel)` — [P21](i01-p21-visual-render-properties.md)，支持域待证。
  - [x] `I01:2114` `internal static void DUCE.CompositionNode.RemoveChild(DUCE.ResourceHandle, DUCE.ResourceHandle, DUCE.Channel)` — [P22](i01-p22-visual-children.md)。
  - [x] `I01:2139` `internal static void DUCE.CompositionNode.RemoveAllChildren(DUCE.ResourceHandle, DUCE.Channel)` — [P22](i01-p22-visual-children.md)。
  - [x] `I01:2162` `internal static void DUCE.CompositionNode.InsertChildAt(DUCE.ResourceHandle, DUCE.ResourceHandle, UInt32, DUCE.Channel)` — [P22](i01-p22-visual-children.md)，消费者边界及生命周期待证。
  - [x] `I01:2190` `internal static void DUCE.CompositionNode.SetGuidelineCollection(DUCE.ResourceHandle, DoubleCollection, DoubleCollection, DUCE.Channel)` — [P23](i01-p23-visual-guidelines.md)，分段失败及路由待证。
  - [x] `I01:2273` `internal static void DUCE.Viewport3DVisualNode.SetCamera(DUCE.ResourceHandle, DUCE.ResourceHandle, DUCE.Channel)` — [P24](i01-p24-viewport3d.md)。
  - [x] `I01:2298` `internal static void DUCE.Viewport3DVisualNode.SetViewport(DUCE.ResourceHandle, Rect, DUCE.Channel)` — [P24](i01-p24-viewport3d.md)。
  - [x] `I01:2323` `internal static void DUCE.Viewport3DVisualNode.Set3DChild(DUCE.ResourceHandle, DUCE.ResourceHandle, DUCE.Channel)` — [P24](i01-p24-viewport3d.md)，父关系和监听寿命待证。
  - [x] `I01:2351` `internal static void DUCE.Visual3DNode.RemoveChild(DUCE.ResourceHandle, DUCE.ResourceHandle, DUCE.Channel)` — [P25](i01-p25-visual3d.md)。
  - [x] `I01:2376` `internal static void DUCE.Visual3DNode.RemoveAllChildren(DUCE.ResourceHandle, DUCE.Channel)` — [P25](i01-p25-visual3d.md)。
  - [x] `I01:2399` `internal static void DUCE.Visual3DNode.InsertChildAt(DUCE.ResourceHandle, DUCE.ResourceHandle, UInt32, DUCE.Channel)` — [P25](i01-p25-visual3d.md)。
  - [x] `I01:2427` `internal static void DUCE.Visual3DNode.SetContent(DUCE.ResourceHandle, DUCE.ResourceHandle, DUCE.Channel)` — [P25](i01-p25-visual3d.md)。
  - [x] `I01:2452` `internal static void DUCE.Visual3DNode.SetTransform(DUCE.ResourceHandle, DUCE.ResourceHandle, DUCE.Channel)` — [P25](i01-p25-visual3d.md)，布局、批顺序和失败状态待证。
  - [x] `I01:2482` `internal static void DUCE.CompositionTarget.HwndInitialize(DUCE.ResourceHandle, IntPtr, int, int, bool, int, DpiScale, DUCE.Channel)` — [P26](i01-p26-hwnd-target.md)。
  - [x] `I01:2576` `internal static void DUCE.CompositionTarget.ProcessDpiChanged(DUCE.ResourceHandle, DpiScale, bool, DUCE.Channel)` — [P26](i01-p26-hwnd-target.md)，DPI 路由待证。
  - [x] `I01:2605` `internal static void DUCE.CompositionTarget.PrintInitialize(DUCE.ResourceHandle, IntPtr, int, int, DUCE.Channel)` — [P27](i01-p27-generic-target.md)，打印指针寿命待证。
  - [x] `I01:2638` `internal static void DUCE.CompositionTarget.SetClearColor(DUCE.ResourceHandle, Color, DUCE.Channel)` — [P27](i01-p27-generic-target.md)。
  - [x] `I01:2667` `internal static void DUCE.CompositionTarget.SetRenderingMode(DUCE.ResourceHandle, MILRTInitializationFlags, DUCE.Channel)` — [P27](i01-p27-generic-target.md)。
  - [x] `I01:2694` `internal static void DUCE.CompositionTarget.SetRoot(DUCE.ResourceHandle, DUCE.ResourceHandle, DUCE.Channel)` — [P27](i01-p27-generic-target.md)。
  - [x] `I01:2721` `internal static void DUCE.CompositionTarget.UpdateWindowSettings(DUCE.ResourceHandle, NativeMethods.RECT, Color, float, MILWindowLayerType, MILTransparencyFlags, bool, bool, bool, int, DUCE.Channel)` — [P28](i01-p28-window-settings.md)。
  - [x] `I01:2771` `internal static void DUCE.CompositionTarget.Invalidate(DUCE.ResourceHandle, ref NativeMethods.RECT, DUCE.Channel)` — [P28](i01-p28-window-settings.md)，窗口状态和提交失败待证。
  - [x] `I01:2807` `internal static void DUCE.NotifyPolicyChangeForNonInteractiveMode(bool, DUCE.Channel)` — [P29](i01-p29-tail-notifications.md)。
  - [x] `I01:2837` `internal static void DUCE.ETWEvent.RaiseEvent(DUCE.ResourceHandle, UInt32, DUCE.Channel)` — [P29](i01-p29-tail-notifications.md)，事件消费者和观察待证。
  - [P30 资源接口声明族](i01-p30-resource-interface.md)：七接口声明、一个支持包，不计有体方法或导入；实现契约待证。
  - [P31 原文件差集与项目纳入对账](i01-p31-source-reconciliation.md)：既有键去重与同名项目项区分；有效纳入、配置及正式分母仍待证。
  - [原定义到 92 框双向反查](i01-original-definition-reverse-delta.md)：原定义减框／框减原定义／重复均 0；不重计，不判有效纳入。
  - [x] [静态父项](i01-managed-frontend-static-closure.md#i01-disposition)：单原键，92 个既有定义、19 条导入和 5 个独立支持包分账；不重计。
  - [ ] 正式验收：有效纳入、生产绑定、实际 ABI、映射和运行合同待证。
  - [x] 整包结转；[动态](../../reviews/m01-av/index.md#m10-i01-closeout-next)。
<a id="i02-task"></a>

- [ ] M10-S2-I02 — I02；[queue I02](../../plans/m10-abi/queue-001.md#L47)；[权威账](index.md#i02-local)；静态闭合，正式 `NeedsEvidence`。
  - [P01 生成脚本参数与输入契约](i02-p01-generator-entry.md)：1 个入口支持包；工具链、写出失败与消费者待证，不计方法。
  - [x] `I02:382` `sub WriteOnlySection($infile, $outfile)` — [P02](i02-p02-generator-blocks.md)。
  - [x] `I02:428` `sub WriteCommonSection($infile, $cppfile, $csfile)` — [P02](i02-p02-generator-blocks.md)。
  - [x] `I02:464` `sub IncludeExternalFile($fileName, $outfile)` — [P02](i02-p02-generator-blocks.md)。
  - [x] `I02:490` `sub IncludeHeaderFile($fileName, $cppfile, $csfile)` — [P02](i02-p02-generator-blocks.md)，输入和部分输出待证。
  - [x] `I02:36` `sub TranslateCSLine($csfile, $line)` — [P03](i02-p03-generator-csharp.md)，生产模板分支及输出 ABI 待证。
  - [x] `I02:368` `sub ProcessCPPLine($cppfile, $line)` — [P04](i02-p04-generator-cpp-reconciliation.md)，写出失败与有效产物待证；另回连六个本地显式定义对账。
  - [x] [静态父项](i02-gencode-static-closure.md#i02-disposition)：单原键、六个既有显式方法及入口、写出和调用边界已处置。
  - [ ] 正式验收：工具链、有效生成闭包、失败及产物消费待证。
  - [x] 整包结转；[动态](../../reviews/m01-av/index.md#m10-i02-closeout-next)。
<a id="i03-task"></a>

- [ ] M10-S2-I03 — I03；[queue I03](../../plans/m10-abi/queue-001.md#L48)；[权威账](index.md#i03-local)；静态闭合，正式 `NeedsEvidence`。
  - [x] [静态父项](i03-graphics-include-static-closure.md#i03-disposition)：单原键、零本地方法，导入、输入输出、Copy 和消费边界已处置；[P01](i03-p01-graphics-include-project.md) 不重计。
  - [ ] 正式验收：生效导入、增量行为和实际消费待证。
  - [x] 整包结转；[动态](../../reviews/m01-av/index.md#m10-i03-closeout-next)。
<a id="i04-task"></a>

- [ ] M10-S2-I04 — I04；[queue I04](../../plans/m10-abi/queue-001.md#L49)；[权威账](index.md#i04-local)；静态闭合，正式 `NeedsEvidence`。
  - [x] [静态父项](i04-internal-guids-static-closure.md#i04-disposition)：单原键、零本地方法，8 条既有活动声明及消费边；[P01](i04-p01-internal-guids.md) 不重计。
  - [ ] 正式验收：宏展开、有效链接及身份／引用合同待证。
  - [x] 整包结转；[动态](../../reviews/m01-av/index.md#m10-i04-closeout-next)。
<a id="i05-task"></a>

- [ ] M10-S2-I05 — I05；[queue I05](../../plans/m10-abi/queue-001.md#L50)；[权威账](index.md#i05-local)；静态闭合，正式 `NeedsEvidence`。
  - [P01 条件与只读结果族](i05-p01-string-readonly-annotations.md)：独立支持 +1，当前窗无显式方法；有效配置和消费者待证。
  - [P02 指针计数与后续活动注解](i05-p02-pointer-count-annotations.md)：独立支持 +1，计数单位、有效宏展开及消费者待证。
  - [P03 非分析分支注解差集](i05-p03-string-fallback.md)：独立支持 +1，替代注解无显式方法，实际配置及分析效果待证。
  - [x] [静态父项](i05-string-annotations-static-closure.md#i05-disposition)：单原键、零本地方法，活动／替代分支与消费者边界已处置。
  - [ ] 正式验收：有效宏展开、配置和消费者分析效果待证。
  - [x] 整包结转；[动态](../../reviews/m01-av/index.md#m10-i05-closeout-next)。
<a id="i06-task"></a>

- [ ] M10-S2-I06 — I06；[queue I06](../../plans/m10-abi/queue-001.md#L51)；[权威账](index.md#i06-local)；静态已展开并闭合，正式验收 `NeedsEvidence`。
  - [x] [I06 静态交付完成](i06-static-closure.md#i06-disposition)；此项不代表正式验收。
  - [x] [完整物理文件/方法/支持盘点](i06-p02-native-api-reconciliation.md#i06-reconciliation)：P01 只回链，P02 按链表职责及聚合支持结转，保留原键和去重。
  - [x] `I06:175` `FORCEINLINE VOID InitializeListHead(__out PLIST_ENTRY ListHead)` — [签名证据](i06-p02-native-api-reconciliation.md#i06-p02-signatures)。
  - [x] `I06:184` `FORCEINLINE VOID InsertHeadList(__inout PLIST_ENTRY ListHead, __inout __drv_aliasesMem PLIST_ENTRY Entry)` — [签名证据](i06-p02-native-api-reconciliation.md#i06-p02-signatures)。
  - [x] `I06:200` `FORCEINLINE VOID InsertTailList(__inout PLIST_ENTRY ListHead, __inout __drv_aliasesMem PLIST_ENTRY Entry)` — [签名证据](i06-p02-native-api-reconciliation.md#i06-p02-signatures)。
  - [x] `I06:216` `FORCEINLINE VOID AppendTailList(__inout PLIST_ENTRY ListHead, __inout PLIST_ENTRY ListToAppend)` — [签名证据](i06-p02-native-api-reconciliation.md#i06-p02-signatures)。
  - [x] `I06:231` `PLIST_ENTRY FORCEINLINE RemoveHeadList(IN PLIST_ENTRY ListHead)` — [签名证据](i06-p02-native-api-reconciliation.md#i06-p02-signatures)。
  - [x] `I06:247` `FORCEINLINE PLIST_ENTRY RemoveTailList(__inout PLIST_ENTRY ListHead)` — [签名证据](i06-p02-native-api-reconciliation.md#i06-p02-signatures)。
  - [x] `I06:263` `FORCEINLINE BOOLEAN RemoveEntryList(__in PLIST_ENTRY Entry)` — [签名证据](i06-p02-native-api-reconciliation.md#i06-p02-signatures)。
  - [x] `I06:280` `__checkReturn BOOLEAN FORCEINLINE IsListEmpty(__in const LIST_ENTRY * ListHead)` — [签名证据](i06-p02-native-api-reconciliation.md#i06-p02-signatures)。
  - [x] 支持/生成合同与映射的静态处置；[P01](i06-p01-std-pch-types.md)／[P02](i06-p02-native-api-reconciliation.md#i06-p02-support) 只回链，[NE01／NE02](i06-static-closure.md) 静态差集已闭。
  - [ ] [NeedsEvidence 正式验收](i06-static-closure.md#i06-disposition)；NE03／NE04 仅静态递延处置，未获有效构建、ABI、链接及分析结果。
  - [x] 方法、review、待证和父状态整包同步；[唯一续接](../../reviews/m01-av/index.md#m10-i06-p02-next)。
<a id="i07-task"></a>

- [ ] M10-S2-I07 — I07；[queue I07](../../plans/m10-abi/queue-001.md#L52)；[权威账](index.md#i07-local)；静态已展开并闭合，正式验收 `NeedsEvidence`。
  - [x] [I07 静态交付完成](i07-av-schema-static-closure.md#i07-disposition)；不代表正式验收。
  - [x] [完整唯一物理文件与定义盘点](i07-av-schema-static-closure.md#i07-definitions)：14 枚举项、5 字段、0 方法；不建签名批，不重计转引。
  - [x] [生成/生产输入](i07-av-schema-static-closure.md#i07-support)、[枚举生产与消费](i07-av-schema-static-closure.md#i07-events)、[包字段与转发](i07-av-schema-static-closure.md#i07-packet)；NE01／NE02／NE03 静态差集已处置闭合。
  - [ ] [正式验收](i07-av-schema-static-closure.md#i07-disposition)：NE04 有效配置/产物/ABI 和 NE05 真实消费/行为，仅登记后续授权取证。
  - [x] 支持、差集、待证与父项整包同步；[唯一续接](../../reviews/m01-av/index.md#m10-i07-next)。
<a id="i08-task"></a>

- [ ] M10-S2-I08 — I08a/I08b；[queue I08](../../plans/m10-abi/queue-001.md#L53)；[权威账](index.md#i08-local)；静态已展开并闭合，正式验收 `NeedsEvidence`。
  - [x] [I08 静态交付完成](i08-dll-name-static-closure.md#i08-disposition)；不代表正式验收。
  - [x] [两物理文件完整盘点](i08-dll-name-static-closure.md#i08-definitions)：1 常量、4 对象式宏，0 方法，不建签名批。
  - [x] [配置、生产消费者及名称差集](i08-dll-name-static-closure.md#i08-consumers)：NE01／NE02／NE03 静态闭合。
  - [ ] [正式验收](i08-dll-name-static-closure.md#i08-disposition)：NE04 有效编译、链接和产物；NE05 真实加载与入口绑定。
  - [x] 支持、差集、待证与父项整包同步；[唯一续接](../../reviews/m01-av/index.md#m10-i08-next)。
<a id="i09-task"></a>

- [ ] M10-S2-I09 — I09；[queue I09](../../plans/m10-abi/queue-001.md#L54)；[权威账](index.md#i09-local)；静态已展开并闭合，正式验收 `NeedsEvidence`。
  - [x] [I09 静态交付完成](i09-core-schema-static-closure.md#i09-disposition)；不代表正式验收。
  - [x] [全文件盘点、生成与消费](i09-core-schema-static-closure.md#i09-projection)，[布局及原/候选差集](i09-core-schema-static-closure.md#i09-layout)；NE01–NE03 静态闭合。
  - [x] `I09:45` `internal MilRectD(double left, double top, double right, double bottom)` — [签名证据](i09-core-schema-static-closure.md#i09-methods)。
  - [x] `I09:55` `static internal MilRectD Empty { get; }` — [签名证据](i09-core-schema-static-closure.md#i09-methods)。
  - [x] `I09:63` `static internal MilRectD NaN { get; }` — [签名证据](i09-core-schema-static-closure.md#i09-methods)。
  - [x] `I09:72` `internal Rect AsRect { get; }` — [签名证据](i09-core-schema-static-closure.md#i09-methods)。
  - [x] `I09:105` `internal D3DMATRIX(float m11, float m12, float m13, float m14, float m21, float m22, float m23, float m24, float m31, float m32, float m33, float m34, float m41, float m42, float m43, float m44)` — [签名证据](i09-core-schema-static-closure.md#i09-methods)。
  - [ ] [正式验收](i09-core-schema-static-closure.md#i09-disposition)：NE04 有效生成/布局，NE05 原/候选绑定与实际消费。
  - [x] 方法、支持、差集、待证与父项整包同步；[唯一续接](../../reviews/m01-av/index.md#m10-i09-next)。
<a id="i10-task"></a>

- [ ] M10-S2-I10 — I10；[queue I10](../../plans/m10-abi/queue-001.md#L55)；[权威账](index.md#i10-local)；静态已展开并闭合，正式验收 `NeedsEvidence`。
  - [x] [I10 静态交付完成](i10-core-compat-static-closure.md#i10-disposition)；不代表正式验收。
  - [x] [全文件与投影盘点](i10-core-compat-static-closure.md#i10-definitions)：八枚举、一结构、零方法。
  - [x] [类型配对与消费](i10-core-compat-static-closure.md#i10-pairs)、[标志差集及版本条件](i10-core-compat-static-closure.md#i10-rt)；NE01–NE03 静态闭合。
  - [ ] [正式验收](i10-core-compat-static-closure.md#i10-disposition)：NE04 有效产物、布局与绑定，NE05 实际消费。
  - [x] 支持、差集、待证与父项整包同步；[唯一续接](../../reviews/m01-av/index.md#m10-i10-next)。
<a id="i11-task"></a>

- [ ] M10-S2-I11 — I11；[queue I11](../../plans/m10-abi/queue-001.md#L56)；[权威账](index.md#i11-local)；静态已展开并闭合，正式验收 `NeedsEvidence`。
  - [x] [I11 静态交付完成](i11-effect-types-static-closure.md#i11-disposition)；不代表正式验收。
  - [x] [全文件、GUID 与 M06 依赖](i11-effect-types-static-closure.md#i11-definitions)及[生产消费差集](i11-effect-types-static-closure.md#i11-consumption)；NE01–NE03 静态闭合。
  - [x] `I11:34` `AlphaScaleParams()` — [签名证据](i11-effect-types-static-closure.md#i11-methods)。
  - [x] `I11:35` `AlphaScaleParams(FLOAT s)` — [签名证据](i11-effect-types-static-closure.md#i11-methods)。
  - [ ] [正式验收](i11-effect-types-static-closure.md#i11-disposition)：NE04 有效 GUID、布局及绑定，NE05 实际参数和资源行为。
  - [x] 方法、支持、差集、待证与父项整包同步；[唯一续接](../../reviews/m01-av/index.md#m10-i11-next)。
<a id="i12-task"></a>

- [ ] M10-S2-I12 — I12a/I12b；[queue I12](../../plans/m10-abi/queue-001.md#L57)；[权威账](index.md#i12-local)；静态已展开并闭合，正式验收 `NeedsEvidence`。
  - [x] [I12 静态交付完成](i12-hresult-static-closure.md#i12-disposition)；不代表正式验收。
  - [x] [两文件全盘点](i12-hresult-static-closure.md#i12-definitions)、[双向集合](i12-hresult-static-closure.md#i12-set)及[传播和差异](i12-hresult-static-closure.md#i12-flow)，NE01–NE03 静态闭合；0 方法。
  - [ ] [正式验收](i12-hresult-static-closure.md#i12-disposition)：NE04 有效输入及绑定，NE05 实际传播、异常映射与 D3DImage 差异。
  - [x] 支持、差集、待证与父项整包同步；[唯一续接](../../reviews/m01-av/index.md#m10-i12-next)。
<a id="i13-task"></a>

- [ ] M10-S2-I13 — I13；[queue I13](../../plans/m10-abi/queue-001.md#L58)；[权威账](index.md#i13-local)；静态闭合，正式 `NeedsEvidence`。
  - [x] [静态父项](i13-import-static-closure.md#i13-disposition)：NE01–NE03 已处置，[28 导入](i13-import-static-closure.md#i13-imports)与[支持差集](i13-import-static-closure.md#i13-support)闭合。
  - [x] `I13:297` `static MILGuidData()` — [签名证据](i13-import-static-closure.md#i13-support)。
  - [ ] [正式验收](i13-import-static-closure.md#i13-disposition)：保留有效 ABI、绑定及行为待证。
  - [x] 三账同步；[唯一续接](../../reviews/m01-av/index.md#m10-i13-next)。
<a id="i14-task"></a>

- [ ] M10-S2-I14 — I14a/I14b；[queue I14](../../plans/m10-abi/queue-001.md#L59)；[权威账](index.md#i14-local)；静态闭合，正式 `NeedsEvidence`。
  - [x] [P01 HRESULT 完整职责](i14-p01-hresult-contract.md#i14-p01-signatures)。
  - [x] `I14a:782` `internal static bool IsWindowsCodecError(int hr)` — [证据](i14-p01-hresult-contract.md#i14-p01-signatures)。
  - [x] `I14a:799` `internal static Exception ConvertHRToException(int hr)` — [证据](i14-p01-hresult-contract.md#i14-p01-signatures)。
  - [x] `I14a:992` `public static void Check(int hr)` — [证据](i14-p01-hresult-contract.md#i14-p01-signatures)。
  - [x] `I14a:1009` `public static bool Succeeded(int hr)` — [证据](i14-p01-hresult-contract.md#i14-p01-signatures)。
  - [x] `I14a:1025` `public static bool Failed(int hr)` — [证据](i14-p01-hresult-contract.md#i14-p01-signatures)。
  - [x] [P02 数据／布局完整职责](i14-p02-data-layout.md#i14-p02-projection)：21 枚举、5 个顶层结构、1 个嵌套 union 及像素差集，方法 +0／+0。
  - [x] [P03 接口／消费完整职责](i14-p03-interface-consumption.md)：21 IID、17 接口、92 自有声明槽、2 配对原型；0 本地方法。
  - [x] [I14 静态父项](i14-p03-interface-consumption.md#i14-p03-disposition)：P01–P03 及两物理键对账完成，NE01–NE03 闭合。
  - [ ] [正式验收](i14-p03-interface-consumption.md#i14-p03-disposition)：NE04／NE05（含[数据分支](i14-p02-data-layout.md#结转判据)）仍 `NeedsEvidence`。
  - [x] P02、P03 分别整包结转三账；[唯一续接](../../reviews/m01-av/index.md#m10-i14-p03-next)。
<a id="i15-task"></a>

- [ ] M10-S2-I15 — I15；[queue I15](../../plans/m10-abi/queue-001.md#L60)；[权威账](index.md#i15-local)；静态闭合，正式 `NeedsEvidence`。
  - [x] [静态父项](i15-render-types-static-closure.md#i15-disposition)：定义、生成子集、消费与映射差集 NE01–NE03，原方法 0。
  - [ ] [正式验收](i15-render-types-static-closure.md#i15-disposition)：NE04 有效生成与布局，NE05 真实消费待证。
  - [x] 整包同步三账；[唯一续接](../../reviews/m01-av/index.md#m10-i15-next)。
<a id="i16-task"></a>

- [ ] M10-S2-I16 — I16a/I16b；[queue I16](../../plans/m10-abi/queue-001.md#L61)；[权威账](index.md#i16-local)；静态闭合，正式 `NeedsEvidence`。
  - [x] `I16a:30` `internal static uint MS.Internal.Composition.Version.MilSdkVersion.get()` — [证据](i16-sdk-version-static-closure.md)。
  - [x] `I16a:44` `internal static uint MS.Internal.Composition.Version.DwmSdkVersion.get()` — [证据](i16-sdk-version-static-closure.md)。
  - [x] [静态父项](i16-sdk-version-static-closure.md#i16-disposition)：双值、生成链及兼容消费，NE01–NE03。
  - [ ] [正式验收](i16-sdk-version-static-closure.md#i16-disposition)：NE04／NE05。
  - [x] 整包同步三账；[唯一续接](../../reviews/m01-av/index.md#m10-i16-next)。
<a id="i17-task"></a>

- [ ] M10-S2-I17 — I17；[queue I17](../../plans/m10-abi/queue-001.md#L62)；[权威账](index.md#i17-local)；静态闭合，正式 `NeedsEvidence`。
  - [x] `I17:73` `TMILFlagsEnum<E>::TMILFlagsEnum()` — [B01 证据](i17-wic-private-static-closure.md#b01-flags-构造与观察4-个定义)。
  - [x] `I17:74` `TMILFlagsEnum<E>::TMILFlagsEnum(const E &)` — B01。
  - [x] `I17:75` `TMILFlagsEnum<E>::TMILFlagsEnum(const int &)` — B01。
  - [x] `I17:77` `TMILFlagsEnum<E>::operator const E &() const` — B01。
  - [x] `I17:79` `TMILFlagsEnum<E> &TMILFlagsEnum<E>::operator|=(const int &)` — B02。
  - [x] `I17:85` `TMILFlagsEnum<E> &TMILFlagsEnum<E>::operator&=(const int &)` — B02。
  - [x] `I17:91` `TMILFlagsEnum<E> &TMILFlagsEnum<E>::operator^=(const int &)` — B02。
  - [x] `I17:106` `inline bool WicPfIsMil(REFWICPixelFormatGUID)` — B03。
  - [x] `I17:126` `inline HRESULT WicPfToMil(REFWICPixelFormatGUID, MilPixelFormat::Enum *)` — B03。
  - [x] `I17:143` `inline WICPixelFormatGUID MilPfToWic(MilPixelFormat::Enum)` — B03。
  - [x] `I17:151` `inline bool WicPfEqualsMil(REFWICPixelFormatGUID, MilPixelFormat::Enum)` — B03。
  - [x] [静态父项](i17-wic-private-static-closure.md#i17-disposition)：NE01–NE03；生成、像素、工厂及 stream。
  - [ ] [正式验收](i17-wic-private-static-closure.md#i17-disposition)：NE04／NE05。
  - [x] 整包同步三账；[唯一续接](../../reviews/m01-av/index.md#m10-i17-next)。
