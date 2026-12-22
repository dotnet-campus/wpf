# M10 ABI

选题提示：`export-resolution`（按名称或序号解析 DLL 导出）、`interop-marshalling`（跨边界传递结构体或缓冲区时的布局及回写）、`api-error-codes`（无效参数时调用方收到的返回码）。

[阶段二入口](../../checklists/m10-abi/index.md) · [编写规范](../AUTHORING.md) · [总入口](../README.md)

## 待办

- [x] M10-0059 [差异] 高质量位图超限返回 E_NOTIMPL 后以软件分块填充并合成回原硬件目标
  普通 DrawImage 按整目标网格分块，以 PBGRA/SourceCopy 栅格化；仿射跨块共用采样源和绝对设备坐标。解锁后以预乘 SourceOver 合成回原目标。[阶段二归口：NE05 位图历史与上传](../../checklists/m10-abi/i14-ne04-ne05-revised-stage3-handoff.md#L18)
  入口：`Core/Direct3D9SurfaceRenderTarget.BitmapSoftwareTiles.cs`。普通回退按源码验收，未作原版端到端对照；取得分块资源后读取 M10-0023 的共享开关，非零时成功跳过绘制。

- [ ] M10-0058 [差异] 初始化 WIC 调色板时保持原激活路径的可观察结果
  原通过 `WICCreateImagingFactory_Proxy` 传 SDK 版本创建临时工厂；候选用同一 CLSID 调 `CoCreateInstance`，不传该版本。两条路径均释放工厂，但同 CLSID 不保证激活结果相同。[I17 工厂证据](../../checklists/m10-abi/i17-wic-private-static-closure.md#L42)
  入口：`Abi/BitmapFormatConverter.cs:8–28`。在相同 COM 初始化条件下触发调色板创建，比较成功时的颜色表；分别触发工厂激活和调色板初始化失败，核 HRESULT、无调色板交付及临时引用释放。

- M10-0057 已并入 [M12 主清单](../m12-generation/README.md) 的 M12-0003。

- M10-0056 已并入 [M12 主清单](../m12-generation/README.md) 的 M12-0005。

- [ ] M10-0055 [核验] 媒体缓冲起止及脚本命令沿生产路径发布到原托管订阅方
  原有事件 9、10、12 的发布点和托管分派；候选未定位这三项的专用发布调用，缓冲状态查询及通用双字符串打包不是发布证据。[I07 事件差集](../../checklists/m10-abi/i07-av-schema-static-closure.md#i07-events)
  入口：`Core/Av/IndependentMediaIdentity.cs` → `Core/Av/MediaEventProxy.cs`。选原版确能触发的后端和媒体，逐项对比回调编号、缓冲起止顺序，以及脚本命令的两段字符串；只查状态或手工投包不算通过。

- [ ] M10-0054 [核验] 使用历史 schema 发布链时单改外嵌片或缺发布头仍得到正确产物
  该链显式 `Inputs` 未列外嵌片，`Outputs` 未列实际复制的发布头；外部 targets 是否补足未证。现代项目复制快照且已有目标时跳过，不代表重新生成。[I02/I03 增量证据](../../checklists/m10-abi/i02-i03-schema-generation-support-delta.md#L7-L8)
  入口：依赖此链的替换产物所采用的 `GraphicsInclude.nativeproj` 生成及 Copy 目标。分别只改一个实际外嵌的头片、只移除发布 `.h`，确认增量后发布件与同输入干净生成一致，且实际消费者取得该版本。

- M10-0053 已并入 [M02 主清单](../m02-composition/README.md) 的 M02-0008。

- [ ] M10-0052 [差异] 打印目标重设原接口时保持原 Release 与 AddRef 顺序
  原打印创建消费经 `ReplaceInterface` 先释放旧引用、再给新引用 AddRef；候选先持有新引用再释放旧引用。同指针更新时，接口仍能观察到引用调用顺序不同。[I01 P27 原消费](../../checklists/m10-abi/i01-p26-p29-window-policy-direct-delta.md#L6) · [候选](../../checklists/m10-abi/i01-p27-generic-target.md#L10)
  入口：`Core/GeneratedVisualTargetResources.cs:307–322`。调用方全程保活可记录引用的打印目标，分同指针和不同指针重设，比较消费时引用调用顺序及最终净引用数。

- M10-0051 已并入 [M02 主清单](../m02-composition/README.md) 的 M02-0015。

- M10-0050 已并入 [M02 主清单](../m02-composition/README.md) 的 M02-0012。

- [ ] M10-0049 [差异] 复制资源键不因目标通道已有开放命令而提前拒绝
  同连接时原复制检查源通道开放状态，不因目标已有开放命令而预拒；候选拒绝任一端开放命令，且另验同分区。[I01 P18 原交接](../../checklists/m10-abi/i01-resource-map-dispatch-delta.md#L7) · [候选对照](../../reviews/m02-composition/M02-F004-M005.md#L14-L18)
  入口：`Abi/UceChannelExports.cs:272–288`。使用同线程、同连接且同分区的两个通道，只在目标开命令；复制应按原版写出新键，先提交源批，再结束并提交目标批，比较新键能否引用同一资源。

- [ ] M10-0048 [差异] 等待已经返回正常等待码时不追加原版没有的失败判定
  原空队列路径写完 Win32 等待码后仅将 `WAIT_FAILED` 转成失败 HRESULT；候选其余结果还复查销毁和分区失败，可能写码后返回失败。[I01 P11 等待链](../../checklists/m10-abi/i01-p06-p11-channel-direct-delta.md#L7) · [原候选对照](../../reviews/m02-composition/M02-F004-M025.md#L17)
  入口：`Abi/UceChannelExports.Notifications.cs:52–79`、`Core/SameThreadChannel.cs:269–320`。让已进入 Win32 等待的调用正常唤醒，并控制分区失败与唤醒交错；对照原版返回码及结果槽，不能只核是否唤醒。

- [ ] M10-0047 [差异] 分段命令首段超过有符号上限时保留原错误优先级
  原导出以无符号长度转交，记录器先查开放命令；候选在转交前把超过 `int.MaxValue` 的首段报 OOM，改变开放态下先报告缺失 End 的顺序。[I01 P09 记录器证据](../../reviews/m02-composition/M02-F004-M009.md#L10-L16)
  入口：`Abi/UceChannelExports.cs:308–319`。先建一个有效开放命令，再经导出提交超出该界的首段长度；只比较提前拒绝分支的 HRESULT 和原命令是否仍可结束，不把实际复制当作验收条件。

- M10-0046 已并入 [M02 主清单](../m02-composition/README.md) 的 M02-0004。

- [ ] M10-0045 [差异] 取消息时拒绝零长度配空消息指针且不消费队列
  原导出即使 `cbSize=0` 也要求非空消息地址；候选允许 `null + 0` 进入 FIFO 路径，可能在不返回载荷时摘掉消息。[I01 P05/P11 取消息对照](../../reviews/m02-composition/M02-F004-M024.md#L9-L16)
  入口：`Abi/UceChannelExports.cs:121–131`。预置一条消息和非零 retrieved 哨兵，先以 `null + 0` 调用，应原样保留哨兵并返回 `E_INVALIDARG`；再用足长缓冲仍应取到同一条消息。

- [ ] M10-0044 [核验] 共享统计空帧与失败呈现保持原发布及复位边界
  原三角形为零时不覆盖共享的当前三角形计数；桌面 Present 的清理路径即使失败也更新中间目标最大值并清当前值。统计槽声明不能证明替换后仍有这些生产边。[C03/C09 统计证据](../../checklists/m10-abi/c03-c09-control-statistics-delta.md#L9-L11)
  入口：替换包的共享统计生产者及原控制客户端的当前／最大值读取。先跑有三角形帧再跑零三角帧，比较当前值；另令有中间目标的 Present 失败，比较最大值和下一帧是否残留旧当前计数。

- [ ] M10-0043 [核验] 控制客户端开启紫色标记时只改变软件着色而不切换回退
  原 `PurpleSoftwareFallback` 与 `RecolorSoftwareRendering` 同槽，着色已选用的软件路径，不触发软件回退；候选已查范围未见对等共享生产边，不能用进程内软件开关代替。[C03/C09 标志与着色](../../checklists/m10-abi/c03-c09-control-layout-render-flags-delta.md#L7-L8) · [候选范围](../../checklists/m10-abi/module-candidate-residual-contracts.md#milctrl-handoff)
  入口：替换包承接共享字段的渲染路径。仅切换紫色标志，分别比较会与不会进入软件回退的绘制；回退选择应不变，着色位置及颜色与原版一致。

- [ ] M10-0042 [差异] 系统文字设置变更后刷新显示状态并保留失败前的可用状态
  原递增显示集计数，重取成功才换工厂的旧集；候选只增策略代际，在目标消费点先处置旧后端再初始化，不能由增代推知文字设置已刷新。[A16 P40](../../checklists/m10-abi/a16-p40-display-policy-delta.md#L6-L7)
  入口：`Abi/SystemPolicyExports.cs`、`Abi/HardwareRenderTargetExports.cs`。改变字体平滑或 gamma 后触发目标访问，对照下一次绘制的设置与像素；注入重建失败，比较 HRESULT 及旧状态是否仍可用。

- [ ] M10-0041 [差异] 创建事件代理失败时保留原错误码、输出槽与描述符回收边界
  原空参报 `E_INVALIDARG`，候选报 `E_POINTER`，均不写有效槽。原复制描述符后锁初始化失败可触发 Dispose；候选接管前分配失败不回调，托管调用体未见补 Free。[A16 P39](../../checklists/m10-abi/a16-p39-event-proxy-delta.md#L6)
  入口：`Abi/EventProxyExports.cs:37–72`。分别传空参并注入接管前、后失败；核对 HRESULT 与输出哨兵，跟踪描述符句柄和身份句柄，确认无遗留根、无重复回收。

- [ ] M10-0040 [核验] 背缓冲已保护后经写锁退出仍保持原版页保护
  两边同址保护；原 DBG 写锁可临时解除并在 Unlock 有条件恢复，候选可解除，但所查失败退出及末次解锁未见恢复。[A16 P32](../../checklists/m10-abi/a16-p29-p32-double-buffer-delta.md#p32)
  入口：`Abi/DoubleBufferedBitmapExports.cs` 的保护出口与 `Abi/SoftwareBitmap.cs` 的锁。按原实际 DBG 配置，在保护后覆盖加锁失败、成功和末次解锁；对照旧地址所在页的写权限、HRESULT 和独立 WIC 引用释放。

- [ ] M10-0039 [差异] 查询可暂停能力不把视频可用性当作必要条件
  原读独立暂停能力缓存；候选先清有效槽，再依视频可用性和 owner 能力位计算，关闭可返回错误。[A16 P24](../../checklists/m10-abi/a16-p24-p25-media-loading-delta.md#p24)
  入口：`IndependentMediaIdentity.cs` 槽 13。对可暂停的纯音频、可暂停和不可暂停的视频及关闭态逐次比较 HRESULT、布尔值和失败哨兵；不能以 HasVideo 结果代验。

- [ ] M10-0038 [差异] 普通、定位中或失败后切换拖动开关时，保持原提交结果和生效时点
  原播放器先写目标再排队，排队失败不回滚；状态引擎开关只写值，不自行排队。候选在 closing、Failed 或 Seeking 时拒绝且不改值；后续按开关及播放、停止、时长条件决定是否拖动。[A16 P24](../../checklists/m10-abi/a16-p24-p25-media-loading-delta.md#p24) · [I013（M013）](../../issues/m01-av/M01-AV-I013.md) · [I017（M023）](../../issues/m01-av/M01-AV-I017.md)
  入口：`IndependentMediaIdentity.cs` 槽 11（`Scrub`）/ `BeginSeek`。普通、定位中和失败后仍可调用时分别切换，并注入提交失败；比对 HRESULT。若同一媒体可继续定位，首次暂停态定位须匹配原开关值，另比对拖动帧交付，不以提交成功代替出帧。

- [ ] M10-0037 [差异] 设置左右声道平衡时保留原量化和单声道行为
  原提交前按 `value*100+0.5` 向零截断；候选提交时保留 double、应用时量化，并有拒绝单声道非零值的路径。[A16 P23](../../checklists/m10-abi/a16-p22-p23-media-numeric-delta.md#L11) · [I013（M012）](../../issues/m01-av/M01-AV-I013.md) · [I017（M020、M076）](../../issues/m01-av/M01-AV-I017.md)
  入口：`IndependentMediaIdentity.cs` 槽 10（`Balance`）/ `SetAudioTarget`。单、双声道均测负端、零、正端及小负值；双声道加测量化边界两侧，单声道加测小非零值。分别比对同步 HRESULT、异步错误、实际声道增益和应用失败后有效值。

- [ ] M10-0036 [差异] 设置音量时保留原百分比边界、失败后目标值和应用结果
  原先量化为整数百分比再校验，先写目标后排队；候选先拒非有限或越界值，接纳时保留 double，已知同步失败不更新目标。[A16 P23](../../checklists/m10-abi/a16-p22-p23-media-numeric-delta.md#L10) · [I013（M011）](../../issues/m01-av/M01-AV-I013.md) · [I017（M019、M075）](../../issues/m01-av/M01-AV-I017.md)
  入口：`IndependentMediaIdentity.cs` 槽 9（`Volume`）/ `SetAudioTarget`。直接测 0.004/0.005、端点及刚越界值；在已有音频和随后才接入音频时测同一量化刻度两侧的有效值。分别比对 HRESULT、提交失败后有效目标和最终增益；托管钳位不代替出口验证。

- [ ] M10-0035 [差异] 纯音频设置非标准速率时保留原提交与拒绝边界
  原局部对零值排 Pause、非零排 Play，不在此层筛负值或无穷；候选按有源与否验证，有源音频限 0/1。[A16 P23](../../checklists/m10-abi/a16-p22-p23-media-numeric-delta.md#L9)
  入口：`IndependentMediaIdentity.cs` 槽 8。直接调用对照有源音频与无源的 0、1、0.5、负值及无穷，分别记录 HRESULT、排队结果与实际播放状态。

- [ ] M10-0034 [差异] 定位请求在负值和超过时长时保持原版接纳边界
  原将 100ns tick 转为秒后提交；候选用整数 tick 并先拒负值或超过已知时长的值。[A16 P22](../../checklists/m10-abi/a16-p22-p23-media-numeric-delta.md#L8)
  入口：`IndependentMediaIdentity.cs` 槽 7。固定为已知时长，逐测负 tick、零、末端及末端后一 tick；比较提交 HRESULT、是否排队及完成后的读值，不把提交成功当定位完成。

- [ ] M10-0033 [差异] 位置刷新失败、超时或定位在途时，保留原出参与缓存边界
  原 `GetPosition` 按票号限等 10ms 后读共享位置，刷新失败不写槽，超时可读覆盖值；候选先清槽，不等待刷新，即时读定位目标、owner 位置或 Ended 时长。[A16 P22](../../checklists/m10-abi/a16-p22-p23-media-numeric-delta.md#L7) · [I013（M016、B03）](../../issues/m01-av/M01-AV-I013.md) · [I015（M011）](../../issues/m01-av/M01-AV-I015.md)
  入口：`IndependentMediaIdentity.cs` 槽 6（`Position`）/ `BeginSeek`。预置非零哨兵，测及时刷新、失败、超时及定位在途；逐次比对 HRESULT、100ns 出参和最终到达位置，不用完成位置提前替代原旧值或超时覆盖值。

- [ ] M10-0032 [差异] 直接调用媒体 Stop 时保留原停止和位置更新顺序
  原将 Stop 目标排队且本体不写位置；候选接纳零位置并标记停止意图。托管 Stop 是 Pause 加定位到零，不经过这个出口。[A16 P21](../../checklists/m10-abi/a16-p21-media-lifecycle-delta.md#L8)
  入口：`Abi/MediaExports.cs` 的 Stop 及 `IndependentMediaIdentity.cs` 槽 4。非零位置播放中及关闭中直接调出口，对照 HRESULT、返回前后位置、停止和事件时序。

- [ ] M10-0031 [核验] 发布替换预发布原版时保持记录包播放器的条件导出行为
  原 `PRERELEASE` 分支转入播放器实现，普通分支是不实现桩；候选所列端点为 retail stub。同名导出不能证明预发布行为。[D05 P09](../../checklists/m10-abi/d05-p09-player-messages-commands.md#L29) · [原创建分支](../../reviews/m02-composition/q02-flat-api.md#q02-m032-prerelease)
  入口：`Abi/RetailPlayerExports.cs` 的 Create/Process。按替换目标的有效配置分开验收：普通版核返回码及失败哨兵；若目标确为预发布版，用有效记录包对照创建句柄、处理结果和原失败边界。

- [ ] M10-0030 [核验] 替换主 DLL 后仍能读取承诺的版本与 ETW 资源
  原 RC 消费生成版本和 ETW 的消息表、`WEVT_TEMPLATE`，文档尚无候选 DLL 资源证据；有项目版本声明不等于含这些资源。[D03 资源生成](../../checklists/m10-abi/d03-native-version-producer-delta.md#L6) · [ETW](../../checklists/m10-abi/d03-p01-dll-resource.md#L7)
  入口：发布包的 `wpfgfx_cor3.dll` PE 资源表。对照对应架构原版，读出版本资源和 ETW 类型、语言、消息表及模板，核发布版本策略和清单匹配；所需资源不能仅有声明。

- [ ] M10-0029 [核验] 首次加载、部分初始化失败及卸载时保持主 DLL 生命周期
  原入口在 attach 建堆后走 CRT，后续初始化渲染等子系统并注册 ETW；候选 NativeAOT 生成入口未核，不能由未见同形桥推断缺失。[D01 生命周期](../../checklists/m10-abi/d01-entry-lifecycle-delta.md#L5)
  入口：生产 `wpfgfx_cor3.dll` 的加载入口与首个绘图调用。对照加载及首次渲染结果，在可对应的初始化点注入失败，核回滚、重载与正常卸载后的资源状态；进程退出和显式卸载分开判定。

- [ ] M10-0028 [核验] 桌面目标初始化按原优先级拒绝非法窗口和互斥标志
  原非空无效 HWND 先报无效窗口，空 HWND 跳过该层检查；互斥光栅标志报 `E_INVALIDARG`。候选所列入口先拒空 HWND 或坏尺寸，无该组标志形参，未证实际替代路径。[A11 校验](../../checklists/m10-abi/a11-utils.md#p03) · [候选](../../checklists/m10-abi/a11-api-utils-static-closure.md#L9)
  入口：`Abi/HardwareRenderTargetExports.cs:173–179` 及实际创建路由。用已销毁 HWND 加冲突标志、有效 HWND 加冲突标志及原 Null 目标分别对照 HRESULT、出参及是否进入目标创建。

- [ ] M10-0027 [核验] 网格含越界索引时仅绘制原版接受的完整三角前缀
  原在首个越界索引处截断，再取三的倍数，不足一组三角形成功但不发布网格；候选已见四组数组解包，未证明绘制端裁定一致。[A08 网格消费](../../checklists/m10-abi/a08-ne01-ne10-mesh-production-consumer-delta.md#L7) · [候选入口](../../checklists/m10-abi/a08-mesh3d-static-closure.md#L19)
  入口：`Core/Generated3DResources.cs:291–300` 到网格绘制端。用越界落在第一组三角形和落在有效三角形之后的两例，比较空输出或保留的三角形、绘制像素及 HRESULT。

- [x] M10-0026 [核验] 工厂创建失败时不交付对象且不改调用方哨兵
  原 `Init` 只初始化临界区，在受支持系统上不失败；原版成功才写回工厂。[A05 P11](../../checklists/m10-abi/a05-p11-create-factory.md#L7) · [初始化直边](../../checklists/m10-abi/a05-ne01-factory-consumer-lifetime-delta.md#L12)
  入口：`Abi/BitmapRenderTargetExports.cs` 的 `MILCreateFactory`。候选工厂虚表按需发布，建表失败可重试；OOM 保留出参，成功只交付一个首引用。仅按源码逻辑验收。

- [x] M10-0025 [核验] 径向渐变改用非默认环绕和插值后按新属性绘制
  原版在实现化时设置两属性；候选从当前帧快照生成预乘色阶，软件采样与 D3D9 采样均使用更新后的环绕设置。[A02 P07](../../checklists/m10-abi/a02-p07-gradient-properties.md#a02-p07-ne01)
  入口：`GeneratedBrushResources.cs` → `GradientTexture.cs` → 软件及 D3D9 径向颜色源。普通 `DrawGeometry` 和图元填充、描边按源码逻辑验收；未做原版像素对照。

- [x] M10-0024 [核验] 多停点渐变改变透明度后按原版逐停点 alpha 绘制
  原版实现化时逐停点乘 opacity；候选用当前帧值逐停点调整 alpha，再插值、预乘，软件与 D3D9 不重复乘画刷 opacity。[A02 P06](../../checklists/m10-abi/a02-p06-p08-direct-gradient-render-delta.md#L25)
  入口：`GeneratedBrushResources.cs` → `GradientTexture.cs` → 普通软硬件线性／径向 `DrawGeometry` 和图元填充、描边；未提交的 `E_NOTIMPL` 可走软件瓦片。按源码逻辑验收，未做原版像素对照。

- [x] M10-0023 [核验] 显式初始化按注册表启用共享控制节，旧代排空后关闭
  原工程、DEF、导入及实现将四个 `MediaControl_*` 导出界定在独立 `milctrl.dll`；探查用 `MilCore-`，附着用 `wpfgfx_v0400-`。主库仅生产后者，不新增客户端或迁移导出。[控制出口反查](../../checklists/m10-abi/module-candidate-residual-contracts.md#milctrl-handoff)
  入口：`Abi/PartitionManagerExports.cs`、`Core/PartitionDebugControl.cs`。本代末次释放后排空并关节；需建节的常规初始化在锁外等本库旧节关闭，重入或外部同名占用按原规则拒绝。源码验收，未做客户端加载或运行对照。

- [x] M10-0022 [核验] 媒体 bool 导入按原宽度与写回规则传递
  生产导入默认 `BOOL`，原生和候选取低字节；四个查询成功时只写一字节，支持双向切换且不改邻接字节。核对 x86 `StdCall` 与 x64 参数布局。[I13 导入](../../checklists/m10-abi/i13-import-static-closure.md#L29)
  入口：`Abi/MediaExports.cs`、工厂槽 7 与媒体槽 11–13、16–17。空工厂优先返回 `E_INVALIDARG` 并保留有效出参；`CanPause` 空出参返回同码。按源码验收；未做双库或跨架构 ABI 实测。

- [x] M10-0021 [核验] 经软件工厂槽 7 创建媒体时不以同名导出绕行代验
  候选已恢复公开导出向实际工厂槽 7 转发；事件代理 QI 失败不改出参。[原版路径（阶段二）](../../checklists/m10-abi/i14-p03-interface-consumption.md#L49)
  `MediaExportsTests.FactorySlot.cs` 直接对照双库槽 7 的 HRESULT、哨兵和首引用归还；另验公开导出。仅证本机 Windows Release x64/x86，两架构各 5 项通过；身份与公开导出记录见 `artifacts/test-results/native/media-factory-contract/`（x64）、`artifacts/m10-0021/recheck-x86/Results/`（x86）。

- [x] M10-0020 [差异] 位图 token 改变后仍提供原版可用的局部脏矩形历史
  按源码验收：两类位图按缓存安装启用历史；槽 11 标脏，槽 12 借用最多五项，槽 14 读 token；溢出合并，消费先复制，失败不提交。[I14 脏历史](../../checklists/m10-abi/i14-ne04-ne05-revised-stage3-handoff.md#L18)
  范围：普通硬件 DrawImage 的 SDR/float 自然纹理、超限采样子区及允许压缩轴，按所需区域上传；历史无效则整量更新所需区。HQ 超限后的软件填充独列 M10-0059；不据此宣称端到端测试通过。

- [x] M10-0019 [差异] Media Shutdown 返回时保持原版同步关闭边界
  [原版源码（A16 P28）](../../checklists/m10-abi/a16-p28-media-notification-delta.md#L8)：等待状态线程脱离宿主并取消 owner 队列，不等待引擎销毁。候选槽 22 等待音视频关闭确认，不排空事件；不可等待的重入返回 `E_PENDING`。
  本机 x64/x86 各 5 项通过：候选屏障验证退役队列及清理失败（含 PCM）；真实双库仅验证未打开媒体的 Shutdown、Close 后 Shutdown 及随后 Release。原版活跃阻塞顺序据源码，未动态对照。

- [x] M10-0018 [差异] 渐进下载或再缓冲时分别返回两路进度及中间值
  [A16 P25](../../checklists/m10-abi/a16-p24-p25-media-loading-delta.md#p25)：槽 14/15 共用后台刷新，分别发布和撤销超时覆盖。同步提交失败不写出参；后台失败投递媒体事件，getter 按超时视图读回。换源或关闭置零覆盖，旧刷新不能发布；旧 getter 恢复时按当前通道重读覆盖或普通值，不固定返回零。[双槽可控回归](../../../../Tests/WpfGfxShape.Tests/MediaProgressCacheTests.cs)，相关托管 49/49，x64 NativeAOT 发布成功。按槽 14/15 的源码逻辑验收，不推定 MF 与 WMP 对所有源提供相同统计。

- [x] M10-0017 [差异] 播放中再缓冲时返回原版缓冲状态，而非本地控制可用性
  [A16 P24](../../checklists/m10-abi/a16-p24-p25-media-loading-delta.md#L12)：槽 12 对有效对象独立读布尔并返回 `S_OK`。视频与 PCM 播放均使用异步 MF 源读取器事件，先更新再投递 9/10；源提交清除旧值，Close 不强制清零。已确认缓冲不计入无进展超时；退出后重新计时，取消及实际错误照常处理。
  按源码逻辑验收：[PCM 可控回归](../../../../Tests/WpfGfxShape.Tests/IndependentAudioAsyncReaderTests.cs)／[MF 事件测试](../../../../Tests/WpfGfxShape.Tests/MediaFoundationBufferingEventTests.cs)，相关托管 37/37，x64/x86 NativeAOT 发布成功。未做真实断流，不保证所有媒体源均投递 MF 缓冲事件。

- [x] M10-0016 [差异] 媒体音视频能力保留独立状态与出参错误码
  [A16 P26](../../checklists/m10-abi/a16-p26-p27-media-metadata-delta.md#L12)：原版 `CWmpPlayer::HasAudio/HasVideo` 对有效对象和有效槽只读各自的共享布尔缓存并返回 `S_OK`，没有 getter 失败写回分支。媒体打开失败事件不等于 getter 失败。候选槽 16/17 的空出参已从 `E_POINTER` 改为原版的 `E_INVALIDARG`。
  [x64 TRX](../../../../artifacts/m10-0016-review/final-x64/Results/Review/review-x64.trx)／[x86 TRX](../../../../artifacts/m10-0016-review/final-x86/Results/Review/review-x86.trx) 各 18/18：纯音频、纯视频、打开失败、关闭、重开及进程退出通知后仍持有引用时，原版与候选的轨道查询一致。候选不再把视频可用性或进程退出通知当成轨道查询错误；显式 `Shutdown` 后不属原版 getter 的有效调用范围。公开 `MILMediaHasAudio/HasVideo` 对空媒体返回 `E_INVALIDARG` 并保留有效槽哨兵 `0xCC`。[x64 双库身份](../../../../artifacts/m10-0016-review/final-x64/Results/dl-oracle-identity/dual-modules.json)／[x86 双库身份](../../../../artifacts/m10-0016-review/final-x86/Results/dl-oracle-identity/dual-modules.json)。

- [x] M10-0015 [差异] 媒体尺寸与时长查询保留独立缓存的返回语义
  [A16 P27](../../checklists/m10-abi/a16-p26-p27-media-metadata-delta.md#p27)：双库实测 H.264 无音轨 MP4 合法单轴 `0×48`，同对象换源后 `42×48`，各槽为 `S_OK`；此为有效单轴读数和换源补齐，不推断同源异步发布先后。元数据到达、失败、关闭及重开均对照 HRESULT 和哨兵写回。公开时长槽只对实际媒体类型识别的无音轨 H.264 MP4 和 RGB24 AVI 截断到整秒，不改播放时间线；PCM WAV 仍保留非整秒时长。
  [x64 TRX](../../../../artifacts/m10-0015-avi/final-x64/Results/Avi/final-x64.trx)／[x86 TRX](../../../../artifacts/m10-0015-avi/final-x86/Results/Avi/final-x86.trx) 各 28/28；WPF `Duration.Automatic` 包括已打开并含视频轨的短 AVI：[x64 原版](../../../../artifacts/m10-0015-avi/wpf-original-x64/Results/Results/original/result.json)／[候选](../../../../artifacts/m10-0015-avi/wpf-candidate-x64/Results/Results/candidate/result.json)，[x86 原版](../../../../artifacts/m10-0015-avi/wpf-original-x86/Results/Results/original/result.json)／[候选](../../../../artifacts/m10-0015-avi/wpf-candidate-x86/Results/Results/candidate/result.json)。M01-0014 的反向单轴另验。

- [x] M10-0014 [核验] 查询媒体对象的 IMILMedia/provider 时匹配实际原版身份与引用
  实测 `MILFactoryCreateMediaPlayer` 返回的对象：旧候选对 `IID_IMILMedia` 返回 `S_OK` 并增加一次引用，原版返回 `E_NOINTERFACE`、清空出参且不增引用。[修复前 x64](../../../../artifacts/m10-0014/baseline-x64/Results/M10-0014/qi-baseline-x64.trx)／[x86](../../../../artifacts/m10-0014/baseline-x86/Results/M10-0014/qi-baseline-x86.trx)。候选只移除该 QI 成功分支，工厂仍直接返回媒体接口，内部桥仍按媒体指针查注册表。
  最新 NativeAOT 候选与原版复验 [x64](../../../../artifacts/m10-0014/final-x64/Results/M10-0014/qi-final-x64.trx)／[x86](../../../../artifacts/m10-0014/final-x86/Results/M10-0014/qi-final-x86.trx) 各 25/25 通过：`IMILMedia` 失败清槽且引用为 1→1→1；provider 和 `IUnknown` 均返回 `S_OK` 及非空接口，释放一次后引用为 1→2→1，且媒体与 provider 共享同一 `IUnknown`。provider 取样、保留引用和媒体回调重绑回归通过。[x64 模块身份](../../../../artifacts/m10-0014/final-x64/Results/dl-oracle-identity/dual-modules.json)／[x86 模块身份](../../../../artifacts/m10-0014/final-x86/Results/dl-oracle-identity/dual-modules.json)。

- [x] M10-0013 [差异] 创建托管描述符流或公开写入的空参数返回原版错误码
  原创建的空描述符/出参及公开写的空流返回 `E_INVALIDARG`；候选返回 `E_POINTER`；创建拒绝不应预清有效槽。[A16 P38](../../checklists/m10-abi/a16-p33-p38-p44-managed-stream-delta.md#p38)
  入口：`Abi/ManagedStreamExports.cs:64–81,111–117`。分别传各空参数，确认两个出口返回 `0x80070057`，并检查仍有效的创建或写量哨兵未被改写。

- [x] M10-0012 [差异] 双缓冲位图拒绝无效格式 GUID 时保留调用方出参
  原先校验 GUID 再进对象，失败不改槽；候选过指针检查就预清，随后的格式拒绝留下零。[A16 P29](../../checklists/m10-abi/a16-p29-p32-double-buffer-delta.md#p29)
  入口：`Abi/DoubleBufferedBitmapExports.cs:33–71`。对非空输出预置哨兵，传异前缀或同族超上界 GUID，比较原始 HRESULT 及哨兵；有效格式只在成功时交付对象。

- [ ] M10-0011 [差异] GetBitmap 包装失败时保持原版输出槽与临时引用规则
  原临时位图统一释放，WIC 包装分配失败不改出参；候选提前清槽，外部目标槽 9 若失败却写入持有引用，返回早于候选的清理块。[A16 P19](../../checklists/m10-abi/a16-p19-p20-target-consumer-delta.md#p19)
  入口：`Abi/BitmapRenderTargetExports.cs:163–190`。在对应包装失败条件比较 HRESULT 和预置槽；另用受控槽 9 记录失败写出引用是否仅释放一次，不将该模拟当成生产已发生。

- [x] M10-0010 [差异] 已有 WIC 24bpp BGR 位图可创建软件目标、绘制并读回
  原版放行该格式，候选原只支持 16/26；槽 6 现仅新增 BGR24，查询尺寸、格式和 DPI 后、交付前分配实际使用的扫描行。[A16 P16 格式](../../checklists/m10-abi/a16-p16-bitmap-target-delta.md#L10)
  入口：`Abi/BitmapRenderTargetExports.cs`、`Core/SoftwareImageRenderSession.cs`。按源码验收：保持包装与清槽边界，Clear 先量化再整数预乘，SourceCopy 去预乘、SourceOver 混合，按真实步长和裁剪回写；候选回归通过，未作原 DLL 端到端对照。

- [x] M10-0009 [差异] 已有 WIC 位图在包装分配失败时保留输出哨兵
  原版与候选均先包装传入的 `IWICBitmap` 并持有一个引用，不先 QI 或绕过包装；包装 OOM 不写调用槽。[A16 P16 写槽](../../checklists/m10-abi/a16-p16-bitmap-target-delta.md#L9)
  入口：`Abi/BitmapRenderTargetExports.cs` 的 `CreateForBitmap`。包装成功才清槽；目标失败保持零并释放本地包装，成功转交包装引用。仅按源码验收，未注入 OOM。

- [ ] M10-0008 [核验] 呈现要求重试时重触发绘制并向外返回成功
  原 `0x88980083` 分支触发重绘并归 `S_OK`；候选没有定位到具名对应边，不等于没有重试。[I12 呈现消费](../../checklists/m10-abi/i12-hresult-static-closure.md#L30)
  入口：候选 HWND 呈现结果处理。从实际呈现后端触发同一可重试条件，对照外层 HRESULT、重绘是否排队和下一次呈现是否发生。

- [ ] M10-0007 [差异] 显示策略跨分区生效时保持原版作用域
  原策略命令更新全局 partition manager 设置，由显示状态无效分支读取；候选保存为分区局部状态。[I01 P29](../../checklists/m10-abi/i01-p26-p29-window-policy-direct-delta.md#L8)
  入口：[`Core/SameThreadChannel.cs` 的策略分支](../../checklists/m10-abi/i01-p29-tail-notifications.md#L8)。仅向两个分区中的一个发命令，再使显示状态失效；对照两分区的策略和设备选择。

- [ ] M10-0006 [差异] 需要显式多屏裁剪的视觉目标不被候选标志门提前拒绝
  原窗口链消费 `Valid`/`Multimon`，区分默认与显式启停；候选命令路径拒绝 `0x4000`、`0x8000`。[I10 标志域](../../checklists/m10-abi/i10-core-compat-static-closure.md#i10-rt)
  入口：`Core/GeneratedVisualTargetResources.cs` 命令分支。固定实际窗口命令路由，逐一对照未显式设置、显式关闭、显式开启的返回及跨屏裁剪；不把 D3D9 设备层的另一套标志门当同一路径。

- [ ] M10-0005 [差异] AlphaScale 越界或非有限时保持原消费路径的拒绝规则
  原硬件消费拒绝 `<0`/`>1`，该比较不单独拒 NaN；候选软件效果入口钳制有限越界并拒非有限。不能用任一后端代表所有路径。[I11 消费差异](../../checklists/m10-abi/i11-effect-types-static-closure.md#i11-consumption)
  入口：`SoftwareBitmapEffects.cs` 与 `Direct3D9Pipeline.cs` 的尺度消费。固定原/候选实际替代路径，比较 −0.1、1.1、NaN、无穷及 0/1 的 HRESULT、是否提交绘制和像素。

- M10-0004 已并入 [M02 主清单](../m02-composition/README.md) 的 M02-0021。

- [ ] M10-0003 [核验] 参考版要求 BoundsCheckProtection 导出时保持 BOOL ABI 和尺寸边界
  历史 10.0.1 原版无该入口，10.0.9 有参考边；候选 `SetDisabled(int)` 接收非零布尔，开关仅影响严格大于 1 MiB 的拒绝，不跳过基础检查。[版本与消费](../../checklists/m10-abi/module-candidate-residual-contracts.md#core-reference)
  入口：`Core/BoundsCheckProtection.cs`、`Core/SoftwarePixelShaderProgram.cs`。按实际参考版本及架构核导出和 BOOL，比较阈值前/等于/超过及非法结构在开关两态下的结果。

- [ ] M10-0002 [差异] 进程退出关闭事件闸门时保持原版与在途回调的顺序
  原事件闸门关闭与锁内执行的回调互斥；候选已快照的锁外回调可越过关闭返回，不等于两边都排空队列。[A16 P28](../../checklists/m10-abi/a16-p28-media-notification-delta.md#L9)
  入口：`IndependentMediaIdentity.cs` 槽 23 及事件代理。阻塞已经开始交付的回调，再调用退出通知；对照关闭返回、该回调结束和随后回调被拒的顺序。

- [ ] M10-0001 [差异] 非 SharedSurface 的 D3DImage 使用 MSAA 时返回抗锯齿要求错误
  原 I12：非共享路径遇 MSAA 类型非零或 quality 非零返回 `0x88980804`；候选同形分支返回 `0x88980800`，托管消息误成 surface usage。[I12 HRESULT 分歧](../../checklists/m10-abi/i12-hresult-static-closure.md#L32)
  入口：`Abi/InteropDeviceBitmapExports.cs:234–237`。分别只置 MSAA 类型或只置 quality，均须返回 `0x88980804`，并与原版的输出槽、抗锯齿异常消息和清理次序一致。
