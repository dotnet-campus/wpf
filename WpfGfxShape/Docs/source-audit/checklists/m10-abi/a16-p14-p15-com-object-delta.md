# M10 A16-P14/P15：COM 对象生产—消费差集

Owner `M10-S2-A16` · [原问题账](module-issue-reconciliation-a16-d07.md#a16-issues) · [P14 引用转发](a16-p14-refcount.md) · [P15 查询转发](a16-p15-query.md) · [D05 签名](d05-p03-com-factory-exports.md) · [六项门](module-static-gate-residual.md)。只补从生产到接收、查询、释放的边；`A16:16/:24/:32`、K0 槽 0/1/2 和 A01 共享基类不重审、不重计。路径根：托管 `src/Microsoft.DotNet.Wpf/src/PresentationCore/System/Windows/`，原生 `src/Microsoft.DotNet.Wpf/src/WpfGfx/`，候选 `WpfGfxShape/Code/WpfGfxShape/`。

## 取证范围

在 `src` 反查三个出口名及 `MILUnknown.AddRef/QueryInterface/ReleaseInterface/Release` 直接调用，回读托管对象来源、所有权移交和仓内对端；在 `WpfGfxShape/Code` 反查三个出口名、句柄名和各命令/生产者，回读实际对象槽、提交或清理点。没有候选 `MILUnknown`/两个句柄类型的文本命中；接线是原托管导入与候选公开声明加对象槽的**源码配对**，不是候选直接调用，也不是有效绑定。`Media/UnsafeNativeMethodsMilCoreApi.cs:502–535` 的句柄／裸指针重载及返回声明差异沿用 [A01 引用](a01-com-lifetime.md)与[身份](a01-interface-identity.md)，不把 SafeHandle 保活当作 COM 加引用；`SafeMILHandle.cs:17–32,61–67` 接管已有引用，释放经 `ReleaseInterface` 清本地指针。

<a id="p14-lifetime"></a>
## P14：引用从哪里来、由谁还

| 对象 | 原生产 → 消费／释放 | 候选同边及边界 |
|---|---|---|
| MIL 工厂／WIC 工厂 | `Media/FactoryMaker.cs:22–33,57–79,104–116` 分别接 `MILCreateFactory` 和 WIC 工厂；托管计数归零各释放一次，托管计数不是 COM 计数。`core/api/api_factory.cpp:55–63,78–96,122` 原生首引用从创建临时变量移交，失败释放临时量。 | `Abi/BitmapRenderTargetExports.cs:32–43,62–75,148–162` 产生初值 1 的 MIL 工厂，归零释放实例；WIC 工厂是外部输入，不是该生产器。原/候选各自释放资源不等于两者内部工厂寿命相同。 |
| 位图包装／通道交接 | `Media/Imaging/BitmapSource.cs:872–877` 在创建返回的句柄上加一次引用，再交另一个拥有型句柄。`core/uce/apifunc.cpp:687–714` 输出 WIC 视图；`common/scanop/bitmapwrappers.cpp:724–750` 包装对象保有底层位图。另有通道传输引用：`apifunc.cpp:718–752` 加引用、发送失败回收，`core/resources/bitmapres.cpp:58–80` 更新资源引用并释放传输引用，不能与托管句柄加引用混计。 | `Abi/BitmapSourceExports.cs:27–42` 取或创建底层位图，输出适配器的 WIC QI 引用，释放两个临时量；`Abi/UceChannelExports.cs:392–414` 加传输引用，未入队回收；`Core/GeneratedBitmapSourceResource.cs:97–145` 用 QI（非 C++ 转型）取得 MIL 位图引用供资源接管，释放传输和未移交的引用，旧资源退休。 |
| D3DImage 互操作位图／软件副本 | `InterOp/D3DImage.cs:155,773–807` 创建互操作对象，并为通道分别保有该对象、同步软件副本的 WIC 句柄；`core/hw/InteropDeviceBitmap.cpp:43–74,435–445` 移交创建引用，析构移除监听并释放软件位图与用户表面；`core/resources/d3dimage.cpp:185–235` 接管互操作引用、失败释放；软件包引用在清理段另放。 | `Abi/InteropDeviceBitmapExports.cs:153–193,235–261` 创建初值 1 的身份及表面状态，归零 Dispose、释放 GCHandle 与实例；`Core/GeneratedD3DImageResource.cs:95–129` 验证本地互操作对象并接管，软件输入经适配器另取引用，`finally` 放未移交的输入；原 `CInteropDeviceBitmap` 继承 `CDeviceBitmap`（头 `:16–19`），候选该外露槽只接受 `IUnknown`，不能泛化为原全部位图接口。 |
| 双缓冲位图 | `Media/Imaging/WriteableBitmap.cs:116,730,1210–1232` 创建并在发包前加引用；`core/sw/swlib/doublebufferedbitmap.cpp:48–60,222–253` 移交一个创建引用，析构释放缓冲/转换器等；`core/resources/doublebufferedbitmapres.cpp:29,201–218` 接管包引用，替换／析构释放。 | `Abi/DoubleBufferedBitmapExports.cs:24–76,155–179` 初值 1；归零释放前后缓冲、转换器和实例。`Core/GeneratedDoubleBufferedBitmapResource.cs:26–40,54–65,86–91` 接管传输引用，替换／终止退休；缓冲借用由 lease 保护，独立 Acquire 才加底层引用。 |
| 媒体对象 | `Media/MediaPlayerState.cs:772–791,991–1013` 创建并发包前加引用；`core/api/api_factory.cpp:321–339` 对事件代理的临时 QI 在清理时释放，`core/av/milav.cpp:144–173` 可见实际播放器分支交付 `IMILMedia`（不排除条件分支）。`core/resources/videoslave.cpp:245–295` 收包后 QI 取得 provider，保留适用的 provider 引用，清理传输和未移交引用；托管源码明确警示发送失败时该引用可能失配。 | `Abi/MediaExports.cs:11–23` → `Core/Av/SystemMediaSource.cs:12–29` → `IndependentMediaIdentity.cs:129–150,899–948`；成功交付本地身份，引入代理失败则释放。归零从注册表移除，发起关闭，等完成才释放身份内存，不是同步析构。`Core/GeneratedMediaPlayerResource.cs:130–203` 本地查表、不向本地对象请求 provider；外部对象分支另取 provider 短期引用；已接收的媒体引用用于替换并释放先前引用，未移交的在 finally 释放。 |
| 回调包装、编解码流及外部释放 | `Media/GlyphCache.cs:80–101` 给回调包装在通道传输前加引用；`Media/SafeReversePInvokeHandle.cs:32–49` 托管自有引用先阻塞撤回回调，再经 MIL 释放。`Media/StreamAsIStream.cs:585–660` 区分外部 WIC 流及 `GCHandle` 支持的托管流描述符；`BitmapEncoder.cs:346,450–453` 和 `BitmapDecoder.cs:1515–1538` 有局部流释放。WIC metadata 的 AddRef/Release 往返见 P15。 | 回调两个符号 `MilCreateReversePInvokeWrapper`／`MilCmdGlyphCacheSetCallback` 在候选根未定位；原侧仅定位托管创建/发送，未在 `src` 定位同名生产实现或 callback 包接收端，不用 GlyphRun 替代。流只回用 [P33](a16-p33-stream-lifetime.md)／[P34](a16-p34-stream-query.md)：`Abi/ManagedStreamExports.cs:65–109` 复制描述符、首引用 1，末次 Release 调 Dispose 后释放实例；外部 WIC 流不走该对象实现。 |

`Core/FrozenBitmapLease.cs:3–54` 的退休与末个 pin 释放是候选仓内可见区别；`Core/SameThreadChannel.cs:555–560,583–629` 另有未移交媒体、双缓冲、D3DImage 和位图包的回收分支。这些是条件源码边，不证明所有拒绝／关闭路径、队列交错或外部回调下平衡。回调线索留 P14 原簇：先核有效链接输入及命令接收实现，取得实际指针对端后才能核通道清退与阻塞撤回顺序；文本未定位不判缺实现。

<a id="p15-identity"></a>
## P15：接口来源、身份和输出引用

- **渲染目标。** `Media/Imaging/RenderTargetBitmap.cs:96–125,228–253` 原创建路径包括普通目标和 WIC 克隆目标；`BitmapVisualManager.cs:91–144` 从持有句柄查询 `IID_IMILRenderTargetBitmap`，使用结果并在 finally 释放独立的 QI 引用。原目标 `core/sw/swlib/swsurfrt.cpp:1869–1928,2011–2032` 通过 QI 交出目标视图，归还创建临时引用；成功加引用/失败清槽归 [A01 共享层](a01-interface-identity.md#a01-query-interface)。候选 `Abi/BitmapRenderTargetExports.cs:11–15,46–59,105–162` 对同值目标 IID（原 `include/wgx_render.h:66`）返回主地址；内部 IID 返回子视图，其槽在 `.Internal.cs:77–87` 回主对象，`IUnknown` 回主地址。候选工厂 IID 与目标 IID 分开，不把创建输出、渲染 QI 或 `GetBitmap` 的 WIC 输出视为同一引用；另有 [P16](a16-p16-factory-target.md)、[P19](a16-p19-get-bitmap.md) 原 owner 待证，不结转。
- **位图与 WIC。** `Media/Imaging/BitmapSource.cs:562–590` 的原入口可来自托管 COM 包装，也可接生产者传入的句柄；setter 查询 `IWICBitmapSource` 并将结果交给拥有型句柄；`BitmapSourceSafeMILHandle.cs:66–101` 成功查询也将结果交临时拥有型句柄，不证明即时释放。原 `CWICWrapperBitmap` 从 WIC 基址导出视图，`common/scanop/bitmapwrappers.h:282–301` 及 `bitmap.cpp:41–73` 说明 MIL 查询由基类承接；不能由 WIC 静态转型推出原 wrapper 的 WIC QI 集。候选 `Abi/WicBitmapAdapter.cs:9–26,34–62,77–100` 从 WIC/MIL 两视图解析同一所有者，`IUnknown`/MIL 返回主地址，WIC 返回内部视图；成功增共享引用，合法出参上的未知 IID 清零，末次释放底层 WIC 引用。外部 WindowsCodecs 对象的 QI、指针身份、计数和销毁不是该适配器的既有证据。
- **像素格式与 metadata。** `Media/PixelFormat.cs:387–424,449` 对 WIC 工厂产出的 ComponentInfo 查询 `IWICPixelFormatInfo`，分别放工厂对象返回的 component 与查询结果。`Media/Imaging/BitmapMetadata.cs:200–219,327–401,492–533` 从块列表查询 Reader/Writer，输出交给 WIC 调用方；外部传入的 writer 另取得引用后入列表；`PropVariant.cs:400–416,436–477,687–734` 对 `VT_UNKNOWN` 查询 Reader 或先 Writer 后 Reader，结果交给句柄并清局部移交槽，未移交者在 finally 放，variant 自己的引用另在 Clear 放。候选转发不生产这些 metadata/像素格式对象；仓内只证明调用/释放责任，不能证明 WindowsCodecs/COM 封送对象的末次释放或失败是否写回非空。
- **双缓冲和媒体的对照边界。** 双缓冲原 `HrFindInterface` 只拒绝额外 IID（`doublebufferedbitmap.cpp:512–528`），共享层先处理 `IUnknown`；候选也只接受 `IUnknown`，未发现当前托管发布点查询其他接口。媒体原 `WmpPlayer.cpp:929–963` 中两个 `if` 独立、`else` 属于 provider 分支，不能把写入 `IMILMedia` 地址当原该 QI 成功；共享层失败清槽。候选本地身份明确接受 `IMILMedia`/`IUnknown`、成功返回自身并加一次引用，不公开 provider，而候选消费该本地身份走注册表。静态差异不是实际激活分支或回归结论。

## 裁决与后续取证

- **静态处置：** 本批两个既有簇已补可定位的生产、调用、身份和释放边；外部和限深负证单列，不从同名入口推定对象可用。引用模板、流及工厂／目标等其他包只回链。新增签名、CandidateOnly、问题 ID、Confirmed、NotImplemented 均为 0，两个开放簇不销、不重计。
- **P14 保留：** 分别核对两架构 PE 及托管实际绑定；以真实对象首引用、通道成功/拒绝/清退、句柄释放、末次引用及异步回收观测对账，特别是 callback 阻塞撤回和媒体结束，外部设备/WIC 对象不得由本地路径代证。
- **P15 保留：** 在两架构实际对象验证各来源的 IID、调整后接口指针及往返 `IUnknown`；按实际实现区分空对象、空输出、未知 IID、成功 QI 的出参/HRESULT 和单次释放。仓内生产与槽配对不证明有效绑定、任意外部对象或非法指针行为。
- **静态总门仍未闭。** 下一个未完成的可读文本职责是原问题账 [A16-P16](module-issue-reconciliation-a16-d07.md#a16-issues)：只核两条工厂位图目标入口在已回链生产/引用边之外的枚举与分支、失败写槽及所有权余差；复用 A05 与本页，不重审槽、不并入 P17。调度以动态索引为准；正式门、分母及四格 `NotRun` 不变，`Stage3=GlobalLocked`。
