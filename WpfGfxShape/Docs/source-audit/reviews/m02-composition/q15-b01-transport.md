# M02-S2-Q15：F027 支持证据账

[完整支持清单及 B02–B10 历史证据](../../checklists/m02-composition/methods-q15.md)。B11–B30 在本卷；[卷二（B31 起）](q15-dispatch-volume-2.md)沿用已核的生成、包含、分派与错误传播前提，不把样本推广到未读片。

<a id="q15-b01"></a>
## B01 · 首段传输分派

[支持清单](../../checklists/m02-composition/methods-q15.md#q15-b01)。唯一 owner M02/E/Q15；独立方法增量 0。原生根 `src/Microsoft.DotNet.Wpf/src/WpfGfx/`。

- 生产：`codegen/mcg/generators/commandprocessmessage.cs:63–121,134–212,215–414` 按填充后的命令生成 case；定长比较相等、变长比较最小头长，大小门在 `DEBUG`；变长余量传给专用处理器。模板排除 RenderData 指令等，样本不能代证所有参与生成的输入或实际宏配置。
- 消费：`core/uce/composition.cpp:375–415` 在 [Q08/F013:M005 `CComposition::ProcessCommandBatch`](M02-F013-M005.md) 中以解码后的类型、地址、长度及通道/表执行内联 switch，然后取下一包。F027 `15–55` 同步刷新和资源清理均是定长，`DEBUG` 长度不符走 malformed packet；两条都直接委托 CComposition 专用方法，失败经 IFC 走外层 Cleanup，而非正常 break。F027 本身不额外获得或释放通道引用。处理器分别沿用 [Q08/M023](M02-F013-M023.md) 和 [Q08/M022](M02-F013-M022.md)，不重审或重计；正常路由不等于刷新已完成或资源已释放。
- 候选 `WpfGfxShape/Code/WpfGfxShape/Core/GeneratedProtocol.cs:395–410,542–553,800–826` 按小端命令号分派，两条固定长度校验不受 DEBUG 包围，长度不符不执行委托；同步不传字段，清理委托接收包中的 Channel，返回委托结果。上下文未提供委托时默认返回成功，不能据路由推知生产绑定和实际清理。待证：追生产 writer/委托绑定、通道身份、完成信号及失败/所有权，并核实际原版生成产物、DEBUG 条件和 ABI。

本批仅覆盖两条分派和相关支持合同；无方法 Reviewed 净增，映射及支持验收不关闭。正式门未勾、四格 NotRun、Stage3GlobalLocked。

<a id="q15-b03-update-contract"></a>
## B03 · GuidelineSet：解码、更新与消费

[既有分派片](q15-b03-variable-resource.md) · [组待证](../../checklists/m02-composition/methods-q15.md#q15-b03-pending)。仅补直接边；Q08/F013:M005 与 Q14/F025:M047 沿用既有证据，不重审、不重计。下表的“解码”指批项/命令头读出并进入路由，不含资源内部的 X/Y 校验；同一个失败码不代表同一个停止点。

| 结果 | 原版静态证据 | 候选静态证据 |
| --- | --- | --- |
| 成功 | `GuidelineSet.cs:185–230` 按 X 后 Y 发送两轴 DOUBLE，动态位由布尔转换；F027:3612–3644 查 `TYPE_GUIDELINESET` 后交头后负载。`marshal_generated.cpp:7653–7750` 释放旧原始缓冲，写动态位，各轴在剩余范围内且整 DOUBLE 时复制；本地登记函数仅返回 `S_OK`，更新返回 `S_OK` 并调用 `NotifyOnChanged(this)`。空且无尾数据也是成功，不等于已完成消费。 | `GeneratedVisualTargetResources.cs:21–30,71–74,93–107`：20 字节命令头；路由从偏移 8 交 12 字节字段和后续负载，不等于原版的头后切片。动态位、对齐、精确总长均通过才复制两轴，随后提交数组和动态位，调用 `NotifyChanged()`，正常返回 `S_OK`；合法空集合替换旧数组。 |
| 解码拒绝：外层长度、命令头 | `memreader.cpp:126–188` 对非空项核外层最小长度、对齐和剩余边界，失败 `E_FAIL`，该项未分派。到 F027 后，命令头最小长度检查只在 `DEBUG`，拒绝为 `WGXERR_UCE_MALFORMEDPACKET`（`0x88980403`）。两处拒绝均不进入资源更新，不改变该资源或发起其变更通知；不能据此给非 DEBUG 的短命令头指定一个可观察结果。 | `GeneratedProtocol.cs:396–404,524–540`：路由直接入口先拒绝读不出命令号的包；已绑定 `ResourceUpdate` 时无条件核最小命令头，均返回 `0x88980403`，未调用资源。缺委托分支先返回 `0x88980401`，不是生产绑定的短头结果。`SameThreadChannel.cs:484–490,543–569` 在路由前读取命令号：若不足命令号的包已进该循环，读取异常走 `ArgumentException` 捕获并记录异常的 HRESULT，未进路由或资源；生产入口是否交付这类包仍待证。 |
| 解码成功，但未进入资源更新 | F027 的句柄缺失或错类型走 `0x88980403`；不调用更新、无该资源变更通知。 | `GeneratedProtocol.cs:759–771,859–863`：无当前通道表为 `0x88980405`；表内缺句柄、错类型或非可更新对象为 `0x88980403`。均未改目标、未通知；勿与更新体失败混记。 |
| 解码成功，资源更新失败 | `marshal_generated.cpp:7668–7780`：轴声明超出剩余或不整 DOUBLE 为 `0x88980403`；`HrAlloc` 分配失败为 `E_OUTOFMEMORY`（`MemUtils.cxx:565–595`）。进更新体已释放旧原始缓冲；失败清理释放已复制的轴、将两轴指针置空且长度归零，不回滚已写的动态位，并仍调用变更通知。旧惰性集合不在更新体里即时销毁。与候选不同，原版更新体不要求总长精确耗尽，也没有候选的 0/1 动态位拒绝。 | `GeneratedVisualTargetResources.cs:99–105` 的字段/动态位、轴对齐或总长不符返回 `0x88980403`，提交前退出，旧数组及动态位保留、不通知。两轴复制时的分配异常也在提交前，路由/资源体不将异常转换成 HRESULT；已定位的同线程边界捕获 OOM，记录并保留异常的 HRESULT（`SameThreadChannel.cs:551–569`、`PartitionScheduler.cs:59–67`）。这不是“所有失败都不改状态”：通知位于提交后，本地未见通知异常回滚。 |

- **可观察边界。** 原版批通过 IFC 回到 [Q08/F013:M005](M02-F013-M005.md) 的共同清理，常规路径保留上述失败码、不再读后续项；候选 `SameThreadChannel.cs:334–357,480–490,543–569` 与 `GeneratedProtocol.cs:817–826` 静态连通通道、表、委托，首次失败落 `Partition.Failure`、后续项不再分派。这不是外部提交或分区通知已实证。原版通知经 `resslave.cpp:104–120` 受资源进入及 `OnChanged` 结果约束；候选 `GeneratedProtocol.cs:599–619` 有重入保护，非重入时增加 `ChangeCount`、传播给已注册监听器。调用通知不等于具体监听器收到，也不等于渲染。
- **消费边界。** 原版 `GuidelineCollectionResource.h:89–116`、`guidelinecollectionresource.cpp:136–233` 在下一次获取时替换缓存集合；有效数据排序、转换后释放原始数组，空数据（含更新失败清空后的状态）下次获取时撤掉旧集合并返回空。超出消费计数范围、转换返回 `WGXERR_MALFORMED_GUIDELINE_DATA` 时可退化为 `S_OK` 且不做像素对齐；其他转换失败与更新 HRESULT 分属两个时点。[Q14/F025:M047](M02-F025-M047.md) 的压栈与必要时排程只回链。候选 `GeneratedRenderDataVisual3DResources.cs:189,195–217` 能解析并保留类型匹配的引用；未证数组进入等价的渲染、取整或动态排程。B18 的 Visual 内嵌集合是另一命令，不代证 B03。
- **最小后续验收（仅登记）。** 先确认实际双架构产物/ABI、原版 `DEBUG` 和入口、候选绑定及错误观察点。以可辨别的非空旧状态和监听者区分三组：① 合法非空替换与合法空清除，分别确认 HRESULT、通知及随后消费；② 外层长度/命令头拒绝，确认未进更新、状态与通知不变；③ 解码已成功且类型查找到，再区分资源校验失败与可确定的分配失败，确认 HRESULT、旧状态保留或清空、是否通知及下一次消费。长度验收区分轴对齐/不足与总长是否精确；句柄拒绝单独记为未进入更新。记录各层的观察点与后续命令是否分派，不把单个同码结果当等价证据。若无法从生产入口观测，不以内部调用冒充端到端；本项未运行或复现。

只完成 B03 静态文档补证；63 个既有支持片、定义/Reviewed/Confirmed/NotImplemented 净增均为 0，映射与正式验收仍待证。正式门不动，x86 Managed / x64 Managed / x86 Native / x64 Native 四格 NotRun，Stage3GlobalLocked。

<a id="q15-b11"></a>
## B11 · RenderData（独占）

[切片](../../checklists/m02-composition/methods-q15.md#q15-b11)。F027:610–640：DEBUG 最小头长门；完整头后取包尾地址及余长，按 `TYPE_RENDERDATA` 查句柄，查无或类型不符不交接；有效资源接收表、原头及借用负载，IFC 传播失败。只核 `core/resources/renderdata.cpp:79–131` 消费入口：先清旧数据，声明长度非零时不匹配即失败，失败清理；声明为零不进入负载消费并通知变更。不展开绘制指令。

候选 `GeneratedProtocol.cs:418,524–539,759–771,817–826,859–863` 无条件核最小头，由已定位的上下文绑定当前表、按 `GeneratedValueResources.cs:178` 匹配类型，再交从偏移 8 开始的声明长度与余量。`GeneratedRenderDataVisual3DResources.cs:6–14,153–163` 先逐值比较长度、解析成功才提交。验收判据（仅登记）：初始化同一有效旧状态，比较合法空更新的 HRESULT、旧内容清除与通知；在上游确实交付长度不符时，比较 HRESULT、旧内容是否保留及是否通知。静态入口显示原版在长度不符前已清旧数据，且零声明与有余量时跳过消费；候选先拒绝不等长，不提交更新。实际两侧生产可达性、上游校验和双架构绑定待证，不凭此判复刻或关闭待证。独立方法净增 0。

<a id="q15-b12"></a>
## B12 · EtwEventResource

[切片](../../checklists/m02-composition/methods-q15.md#q15-b12)。F027:642–669：DEBUG 精确头长，按 `TYPE_ETWEVENTRESOURCE` 查目标，空结果报 malformed；将表及原头交 `CSlaveEtwEventResource::ProcessUpdate`，IFC 传播，无独立负载或引用转移。`core/resources/etwresource.cpp:54–90` 总是写 ID，非零置待发标记，零不清已置标记；`core/uce/composition.cpp:2073–2089` 刷新时调用 `OutputEvent`，有标记则尝试发响应并清标记。

候选 `GeneratedProtocol.cs:41,210,403–477` 有枚举但该路由无对应 case，走 malformed；`GeneratedValueResources.cs:319` 仅建通用资源。搜索 `WpfGfxShape/Code` 的 `EtwEventResource`、`OutputEvent(` 未找到其他绑定，不据此判整个实现缺失。验收判据：同类型有效目标接收非零 ID 时，比较命令 HRESULT、刷新前后是否发出带该 ID 的响应、再次刷新是否重复；若非零后在刷新前收到零 ID，再确认是否保留待发标记及最终 ID。候选生产是否另有路径、实际跟踪配置和事件可达性待证，不关闭正式门。

<a id="q15-b13"></a>
## B13 · Visual 创建、偏移、变换和效果

[切片](../../checklists/m02-composition/methods-q15.md#q15-b13)。F027:671–698 Create、700–727 SetOffset、729–773 SetTransform、775–819 SetEffect：均 DEBUG 精确头长、必查 `TYPE_VISUAL`，查不到拒绝；后两条还在 DEBUG 预查非空依赖（`TYPE_TRANSFORM` / `TYPE_EFFECT`），四条分别交同名处理器并经 IFC 传播。`core/resources/node.cpp:415–535`：Create 对已有目标仍 `E_UNEXPECTED`；Offset 将 double 转 float，只有状态变化才传播；后两者非 DEBUG 也检查依赖，空允许清除，变化时先注册新通知再解除旧通知。

候选 `GeneratedProtocol.cs:411,495–504,728–755,866–870` 路由到当前表的 `GeneratedVisualResource`；`GeneratedVisualTargetResources.cs:152–165,183–191` 按命令核精确长度，Create 为正确长度时成功而不创建，Offset 保持 double 并通知；Transform/Effect 按候选类型集合接受依赖，零清除，同一引用不通知。验收判据：对已存在 Visual 的正确长度 Create 比较原 `E_UNEXPECTED` 与候选成功及两个表项是否不变；重复同一 Offset 或两个转 float 后相同的 double，比较读出坐标及失效通知；对依赖清除、换绑和重复绑定记录 HRESULT、旧/新通知订阅与渲染失效。不外推到实际提交可达性、完整类型兼容或后续渲染；这些仍待证，独立方法净增 0。

<a id="q15-b14"></a>
## B14 · Visual 缓存模式、裁剪与透明度

[切片](../../checklists/m02-composition/methods-q15.md#q15-b14)。F027:821–865、867–911、913–940 均 DEBUG 精确头长，查 `TYPE_VISUAL` 后交相应 `ProcessSet*`，IFC 传播；CacheMode 与 Clip 在 DEBUG 另查非零依赖（`TYPE_CACHEMODE` / `TYPE_GEOMETRY`），处理器也查。`node.cpp:538–587,639–696`：缓存按需建包装并注册，模式变化标记预计算，失败或空包装解除通知；裁剪空句柄可清除，只在替换时注册新通知并传播；透明度直接写值并传播。

候选 `GeneratedProtocol.cs:46,403–477` 仅枚举 CacheMode，无对应路由；对 `WpfGfxShape/Code` 的同名搜索仅命中枚举，不代表没有别的缓存路径。Clip 和 Alpha 沿 B13 的状态路由，`GeneratedVisualTargetResources.cs:159,184–191` 定长校验，Clip 查几何或按零清除，Alpha 写 double 并通知。验收判据：有效 Visual 分别设置、重复及清除缓存模式，比较 HRESULT、缓存状态和预计算失效；Clip 比较清除、换绑、错误类型三类结果与旧依赖是否保留；Alpha 比较重复写入的失效与实际输出。实际生产入口、替代缓存路径、ABI 及像素效果待证。独立方法净增 0。

<a id="q15-b15"></a>
## B15 · Visual 渲染选项（独占）

[切片](../../checklists/m02-composition/methods-q15.md#q15-b15)。F027:942–969 在 DEBUG 核精确头长，查 `TYPE_VISUAL`，空结果报 malformed；有效时借用表和原头交 `ProcessSetRenderOptions`，IFC 传播。`node.cpp:699–717` 直接保存 flags 和六类字段、传播渲染标志并返回成功；`include/Generated/wgx_misc.h:822–830` 定义支持对照的六个标志位。

候选沿 B13 状态路由；`GeneratedVisualTargetResources.cs:157,168–181` 总是要求 36 字节，拒绝位掩码 0x5 外的选项和大于 1 的启用合成值（NotImplemented），启用缩放且值大于 3 则返回 InvalidArgument，均在写状态前；成功时未启用字段清为 null，缩放值零也清为 null，并通知。验收判据：使用同一已有 Visual，先设受支持选项再分别提交有效 EdgeMode 或文本模式，比较 HRESULT、旧状态及失效通知；对支持选项从开启转为未设，比较有效继承值和输出，而非直接比较底层字段。生产发送可达性、预处理绑定、继承及像素效果仍待证，独立方法净增 0。

<a id="q15-b16"></a>
## B16 · Visual 内容与透明度蒙版

[切片](../../checklists/m02-composition/methods-q15.md#q15-b16)。F027:971–998、1000–1027：均 DEBUG 精确头长，查 `TYPE_VISUAL`，找不到即 malformed；无次句柄预查，分别交 `ProcessSetContent`、`ProcessSetAlphaMask`，IFC 传播。`node.cpp:238–261,720–803`：内容非零先按 RenderData 查、再查 Drawing；变化时先注册新通知再解旧订阅，标记内容变化。蒙版在处理器查 Brush，按需建包装，绑定变化标记渲染；清除或进入包装失败清理时丢弃包装。零可清除，非零错类型在交接前失败。

候选沿 B13 状态路由，`GeneratedVisualTargetResources.cs:160–161,185–191` 核精确长度，内容按 RenderData 或 Drawing 枚举区间，蒙版按 `GeneratedEffectResources.cs:45` 的 Brush 集合；换绑时增新监听并移除旧监听，同一引用不通知；这个入口没有原版蒙版包装分支。验收判据：已有内容或蒙版时，分别提交同一引用、有效替换、清除及类型错误，比较 HRESULT、旧/新通知来源和渲染失效；在可观测的原版包装创建或通知注册失败时单列状态和通知处置，不假定候选有相同故障点。完整类型族对应、生产可达性和实际失效、像素行为仍待证，独立方法净增 0。

<a id="q15-b17"></a>
## B17 · Visual 子项清空、移除、插入（独占）

[切片](../../checklists/m02-composition/methods-q15.md#q15-b17)。F027:1029–1056、1058–1102、1104–1148：DEBUG 精确头长，后两条在 DEBUG 预查非零子句柄，全部必查父 `TYPE_VISUAL`，然后分别交对应处理器，IFC 传播。`node.cpp:287–351,806–856,917–942`：后两条处理器也查子 Visual；插入先拒绝已有父项，成功取引用并设父；移除在父未标脏时先尝试登记子旧包围盒，再从列表移除并清父、释放；清空逐个清父并释放。各成功分支传播的标志不完全相同。

候选沿 B13 状态路由，`GeneratedVisualTargetResources.cs:163–165,192–205` 分别核 8/12/16 字节（清空/移除/插入）。单项移除先验父与列表；插入验证位置、父项、自引用及祖先；通过才修改列表、父链和通知订阅，再通知变化。验收判据：同一父子拓扑比较有效插入顺序、移除及清空后的父链和失效区域；对已有父项的子重复插入，或移除一个有效但不在列表的子，比较原 `E_INVALIDARG` 与候选 malformed、列表/父链是否不变及是否记录额外脏区。生产发送约束、两侧引用寿命与渲染脏区效果待证，独立方法净增 0。

<a id="q15-b18"></a>
## B18 · Visual 参考线集合（独占）

[切片](../../checklists/m02-composition/methods-q15.md#q15-b18)。F027:1150–1180：DEBUG 核最小头长，头后取借用负载与余长，查 `TYPE_VISUAL` 后交 `ProcessSetGuidelineCollection`，IFC 传播。`node.cpp:945–991` 先核负载等于两轴元素总数乘 `sizeof(float)`；不符时保留旧集合。通过后先清旧集合，非零才建静态集合；格式错误映射为 malformed，创建失败不走成功失效传播，合法零计数清空并传播。

候选 `GeneratedProtocol.cs:55,403–477` 仅枚举该命令，正常路由落到 malformed；在 `WpfGfxShape/Code` 同名搜索仅命中枚举。B03 `GuidelineSet` 是另一资源类型和命令，不当作 Visual 绑定证据。验收判据：已有参考线的 Visual 分别提交有效更新、合法空集合及计数不符的更新，比较 HRESULT、旧集合保留/清除与失效通知；若生产可达，再比较对齐效果与创建失败支路。生产入口、其他路径与取整输出仍待证，独立方法净增 0。

<a id="q15-b19"></a>
## B19 · Visual 可滚动区域裁剪（独占）

[切片](../../checklists/m02-composition/methods-q15.md#q15-b19)。F027:1182–1209：DEBUG 精确头长，必查 `TYPE_VISUAL`，空目标拒绝；借用原头和表交 `ProcessSetScrollableAreaClip`，IFC 传播。`node.cpp:590–636` 用双精度起点及起点加尺寸计算再转 float；禁用仅在已有滚动状态时释放并传播；启用只在矩形非无限且有序时分配或更新并传播，否则成功但不改旧状态，分配失败单独返回。

候选 `GeneratedProtocol.cs:56,403–477` 枚举存在，已读路由无对应分支，落到 malformed；`WpfGfxShape/Code` 同名只中枚举，B14 普通几何裁剪不是此命令。验收判据：同一非空 Visual 顺序比较有效启用、无序或无限矩形及禁用，记录 HRESULT、旧裁剪是否保留、失效通知及滚动输出；另区分首次分配失败和重复禁用。生产可达性、其他候选绑定与像素效果待证，独立方法净增 0。

<a id="q15-b20"></a>
## B20 · Viewport3DVisual 相机

[切片](../../checklists/m02-composition/methods-q15.md#q15-b20)。F027:1211–1255：DEBUG 精确头长且预查非零 `TYPE_CAMERA`；始终查 `TYPE_VIEWPORT3DVISUAL`，空目标拒绝。`viewport3dvisual.cpp:80–117` 处理器总是复查非零相机，零可清除；仅变化时注册新通知（失败不替换）、解除旧通知并传播包围盒及渲染失效。IFC 传播失败。

候选 `GeneratedProtocol.cs:411,495–504,752,866–870` 路由同职责目标；`GeneratedRenderDataVisual3DResources.cs:270–271` 无条件核 12 字节，接受 Perspective 至 Matrix 相机枚举区间，零清除、同引用不通知，变更时迁移监听器并通知。验收判据：相机切换、同引用、零和错类型分别比较 HRESULT、旧/新监听及包围盒与渲染失效；原版注册失败单看旧绑定保留，不假定有候选等价故障点。完整类型族及生产绑定和失效效果待证，独立方法净增 0。

<a id="q15-b21"></a>
## B21 · Viewport3DVisual 视口

[切片](../../checklists/m02-composition/methods-q15.md#q15-b21)。F027:1257–1284：DEBUG 精确头长，必查 `TYPE_VIEWPORT3DVISUAL`，无次句柄或独立负载，有效目标交 `ProcessSetViewport`，IFC 传播。`viewport3dvisual.cpp:120–137` 比较 X/Y/Width/Height，只有变化才保存并传播包围盒和渲染标志。候选沿 B20 状态路由，`GeneratedRenderDataVisual3DResources.cs:270,272` 无条件核 40 字节，读取 `MilRectD` 后总是保存并通知。

验收判据：同一目标连续写入相同有限矩形再仅改变一个坐标或尺寸，比较 HRESULT、读出值、通知次数和包围盒失效；不把通知次数等同于实际重绘次数。字段布局、生产绑定及最终可见影响待证；独立方法净增 0。

<a id="q15-b22"></a>
## B22 · Viewport3DVisual 3D 子项（独占）

[切片](../../checklists/m02-composition/methods-q15.md#q15-b22)。F027:1286–1330：DEBUG 精确头长、预查非零 `TYPE_VISUAL3D`，始终查 `TYPE_VIEWPORT3DVISUAL`，有效目标交 `ProcessSet3DChild`，IFC 传播。`viewport3dvisual.cpp:140–172` 与 `visual3d.cpp:99–111`：处理器再查并拒绝空或错类型，成功先解除旧父链及引用，再持有新子并设父，传播目标和子各自的失效标志。

候选沿 B20 状态路由，`GeneratedRenderDataVisual3DResources.cs:270,273–274` 总是核 12 字节，零句柄允许清除，非零验证类型并拒绝另有父项，同引用短路；换绑设置新父链及监听，再拆旧父链及监听并通知。验收判据：有旧子项时提交零句柄，比较原版 malformed 且保留旧子与候选成功清除；再比较合法换绑、重复提交和已有其他父项时的 HRESULT、父链、引用/监听及失效。原版发送约束、断言生效配置、所有权和实际渲染仍待证；独立方法净增 0。

<a id="q15-b23"></a>
## B23 · Visual3D 内容与变换

[切片](../../checklists/m02-composition/methods-q15.md#q15-b23)。共同合同：原版 DEBUG 核精确头长并预查非零依赖，始终查 `TYPE_VISUAL3D` 后交处理器，IFC 传播。两处理器总是查非零依赖，零清除、同引用不传播；先注册新通知，失败保留旧绑定，通过才解旧通知、替换并传播。候选 `GeneratedProtocol.cs:411,495–504,753,866–870` 路由当前表，`GeneratedRenderDataVisual3DResources.cs:226–227,240–241,253–254,261–262` 共用 12 字节依赖头和换绑逻辑，先校验、同引用不通知，换绑时更新监听。

- **Content（F027:1332–1376）**：原 `TYPE_MODEL3D` / `visual3d.cpp:358–395`；候选 `IsModel` 接受 `Model3DGroup` 至 `GeometryModel3D`，写 `_content`。判据：合法模型换绑、同模型、零和错类型分别比较状态、通知与内容失效。
- **Transform（F027:1378–1422）**：原 `TYPE_TRANSFORM3D` / `visual3d.cpp:319–355`；候选 `IsTransform3D` 接受 `Transform3DGroup` 至 `MatrixTransform3D`，写 `_transform`。判据：同样覆盖换绑、重复、清除和错类型，另核变换及包围盒变化不误改内容。

完整类型族、生产可达性、原版通知注册失败与候选可比性及实际渲染均待证；独立方法净增 0。

<a id="q15-b24"></a>
## B24 · Visual3D 子项（独占）

[切片](../../checklists/m02-composition/methods-q15.md#q15-b24)。原版共同条件：DEBUG 精确头长，始终查父 `TYPE_VISUAL3D`，单项命令另在 DEBUG 预查非零子句柄且处理器再查并 `ValidateNode`；IFC 传播。候选沿 B23 状态路由，`GeneratedRenderDataVisual3DResources.cs:253,255–258` 分别核独立包长。

- **清空（1424–1451）**：`visual3d.cpp:243–256,398–407` 清父、释放每个子项并传播；候选核 8 字节、清父并移除监听后清列表和通知。比较空/非空列表结果与失效。
- **移除（1453–1497）**：`visual3d.cpp:220–236,410–437` 有效但不在列表返回 `E_INVALIDARG`；成功清父、释放并传播。候选核 12 字节、要求匹配父和列表，否则 malformed；成功清父、解除监听并通知。比较两侧 HRESULT、列表和旧监听。
- **插入（1499–1543）**：`visual3d.cpp:199–212,440–464` 通过列表插入后取引用、设父并分别传播父子标志。候选核 16 字节，先拒绝越界、已有父、自引用或祖先，通过才注册监听、插入、设父。比较合法插入顺序和父链；对已有父项先核原版生产约束和 `SetParent` 的有效配置，不能由入口未显式拒绝推断端到端接纳。

引用/监听寿命及最终脏区效果待证；独立方法净增 0。

<a id="q15-b25"></a>
## B25 · HwndTarget 创建（独占）

[切片](../../checklists/m02-composition/methods-q15.md#q15-b25)。F027:1545–1581：DEBUG 精确头长并预查非零 `hBitmap` 的 `TYPE_BITMAPSOURCE`；分派不是普通目标查表，直接借用通道、表和原头交 `HwndTarget_Create`，IFC 失败退出。其查既有 HWND 槽、初始化、成功后登记及失败边复用 [Q08/F013:M031](M02-F013-M031.md)，不重审或重计。

同一既有证据定位候选 `GeneratedProtocol.cs:412,726–742` 和 `GeneratedVisualTargetResources.cs:237–270`：状态路由要求既有目标，处理器核 92 字节，但该路径未见位图次句柄门；登记只发生在处理成功后。验收判据：在有效目标槽、其他字段可完成初始化的前提下，比较有无有效位图时的 HRESULT、是否进入初始化及登记；分别检查原版 DEBUG 与非 DEBUG 的实际目标绑定，不把缺少预查等同于初始化成功。DPI、标志、失败后槽与引用及实际 ABI 仍沿 Q08 待证；独立方法净增 0。

<a id="q15-b26"></a>
## B26 · HwndTarget 分层抑制

[切片](../../checklists/m02-composition/methods-q15.md#q15-b26)。F027:1583–1610：DEBUG 精确头长，必查 `TYPE_HWNDRENDERTARGET`，查不到即 malformed；借用表和原头交 `ProcessSuppressLayered`，IFC 传播。`hwndtarget.cpp:421–428` 直接成功、不读取字段、不改变目标，不把命令名称解读成有效分层行为。

候选 `GeneratedProtocol.cs:66,403–477` 仅枚举，该路由落到 malformed；`WpfGfxShape/Code` 搜索命令名和处理器名只命中枚举。判据：已存在正确类型目标且包长正确时比较 HRESULT、提交后后续命令能否继续及目标状态是否保持；无目标或错类型另案，不凭两侧都拒绝推断同一校验边。实际生产发送、构建绑定和上层结果传播待证，独立方法净增 0。

<a id="q15-b27"></a>
## B27 · Target 窗口设置更新（独占）

[切片](../../checklists/m02-composition/methods-q15.md#q15-b27)。F027:1612–1639 DEBUG 核精确头长，始终按 `TYPE_RENDERTARGET` 查目标，无独立负载，虚调用 `ProcessUpdateWindowSettings`，IFC 传播。`hwndtarget.cpp:511–652` 的 HWND 覆写先查层与透明位；子窗口强制启用，非子窗口保存禁用 cookie，忽略过时启用。符合窗口/层条件时规范化透明模式、必要时释放渲染资源，保存透明参数和矩形；更新 RTL/GDI 属性后传播标志更新结果。

候选 `GeneratedProtocol.cs:412,754,866–870` 及 `GeneratedVisualTargetResources.cs:240,272–305` 核 HWND 类型、72 字节、层/透明位，保留子窗口和 cookie 门；从矩形算并钳制宽高，满足条件直接 Resize，失败前已写启用状态但未提交宽高。此入口未见对应透明状态、RTL/GDI 或按层切换释放。判据：先禁用再提交过时及匹配的启用，比较 HRESULT 与可呈现状态；同尺寸切层和透明位时另核资源更换及输出；尺寸变更失败时对比启用、旧几何和后续呈现。实际类型族绑定、ABI、失败效果均待证，方法净增 0。

<a id="q15-b28"></a>
## B28 · GenericTarget 创建（独占）

[切片](../../checklists/m02-composition/methods-q15.md#q15-b28)。F027:1641–1660：DEBUG 精确头长，无次句柄预查，借用通道、表、原头直接特派 `GenericTarget_Create`，IFC 传播。既有目标槽、接口换绑、登记及失败边复用 [Q08/F013:M032](M02-F013-M032.md)，不重审或重计。

依上述证据及 `GeneratedVisualTargetResources.cs:307–322`，候选按现有目标路由，处理器无条件检查类型和完整结构长度；按包更新宽高，非空接口先加引用，替换后释放旧接口，成功才进入可选登记。判据：错槽或错类型拒绝且不登记；替换、同接口和空接口分别对账宽高、接口引用与登记；登记失败时区分 HRESULT/异常及状态留存。原版 DEBUG/ABI、显示可用性回调与生产清理仍待证；方法净增 0。

<a id="q15-b29"></a>
## B29 · Target 根节点与清屏色

[切片](../../checklists/m02-composition/methods-q15.md#q15-b29)。共同分派：DEBUG 精确头长，必查 `TYPE_RENDERTARGET`，借用头及表，IFC 传播。候选沿 `GeneratedProtocol.cs:411,754,866–870` 状态路由，`GeneratedVisualTargetResources.cs:242–249` 分别按命令校验。

- **根节点（1662–1706）**：DEBUG 另查非零 `TYPE_VISUAL`；`rendertarget.cpp:138–168` 先解除旧通知，再查非零根并注册、赋值；候选核 12 字节、先验新根，错误不换绑，同引用短路。判据：重复设置、清除、错类型时比对 HRESULT、旧/新绑定与通知；错类型须区分 DEBUG 预查与处理器已进入的情况。
- **清屏色（1708–1735）**：`hwndtarget.cpp:660–681` 的 HWND 覆写复制颜色、请求完整渲染；原未要求目标 alpha 且新 alpha 小于 1 时尝试增加标志并传播失败。候选核 24 字节、存颜色并通知，当前入口无对应标志变更。判据：对同一 HWND 目标从不透明切到半透明，比较 HRESULT、alpha 能力、完全重绘与实际输出。

实际目标虚槽及原版旧通知解除效果、失败与 ABI 待证；方法净增 0。

<a id="q15-b30"></a>
## B30 · Target 变长失效（独占）

[切片](../../checklists/m02-composition/methods-q15.md#q15-b30)。F027:1737–1767 在 DEBUG 核最小头长，向 `TYPE_RENDERTARGET` 的 `ProcessInvalidate` 借出原头、表及包尾，IFC 传播。`hwndtarget.cpp:721–757` 的 HWND 覆写不消费尾部，先清无屏幕访问状态，只对正宽高矩形转 float 并调用 `InvalidateInternal`，其失败也返回。

候选沿 B29 路由，`GeneratedVisualTargetResources.cs:244,250` 只接受精确 24 字节，保存矩形、增加计数、通知，不筛正宽高。判据：同一 HWND 比较有效矩形、零面积及反向矩形的 HRESULT、失效计数或区域和屏幕访问恢复；在上游确认可交付额外尾部时核原版忽略与候选拒绝是否可观察。实际虚槽、上游尺寸门及呈现效果待证，方法净增 0。
