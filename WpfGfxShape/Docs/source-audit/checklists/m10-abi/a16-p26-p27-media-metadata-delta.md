# A16-P26–P27 媒体能力与元数据直接读取合同

Owner `M10-S2-A16` · [原问题簇](module-issue-reconciliation-a16-d07.md#a16-issues) · [P26 原包装](a16-p26-media-tracks.md)／[P27 原包装](a16-p27-media-metadata.md) · [DEF](d05-p06-media-state.md) · [对象生产](a16-p17-factory-media-delta.md)。原 `CWmpPlayer`，候选本地槽 16–20；两侧空媒体均短路不写。`Common/Graphics/wgx_exports.cs:107–135` 与 `WpfGfx/include/wgx_exports.cs:130–158` 同名导入、`SafeMediaHandle` 加 `ref bool`（无显式 `MarshalAs`）、`ref UInt32` 或 `ref long`；不推有效封送或槽绑定。

<a id="p26"></a>

| 原键 | 静态处置 |
|---|---|
| `A16:339` HasVideo | [M01 M024](../../reviews/m01-av/M01-A10-M021-M025.md#L36) 原读共享轨道缓存，非总是真；本地 slot16 开启中/关闭态读保留缓存，其余按可用视频或 Failed 时双尺寸非零判定。 |
| `A16:350` HasAudio | [M01 M025](../../reviews/m01-av/M01-A10-M021-M025.md#L46) 原读独立共享缓存；本地 slot17 音频 owner 或开启中/关闭态用保留值，Failed 读 owner，其他分支可因视频不可用或可空音频元数据返回错误。 |

两键原空出参 `E_INVALIDARG`；本地有效媒体入口空槽 `E_POINTER`，非空槽先清零再验身份及终态。`MediaPlayerState.cs:184–211` 的初值分别为 HasAudio=true、HasVideo=false，只在 HRESULT 检查通过后回传，故不能把失败、初值或尺寸直接当轨道结论。

<a id="p27"></a>

| 原键 | 静态处置 |
|---|---|
| `A16:361` 高度 | [M01 M009](../../reviews/m01-av/M01-A10-M009.md) 原独立缓存、直接写槽；候选 slot18 走 `Dimension`，双尺寸可用或 Failed 且有 owner 才读高度，否则合法未就绪可为 0。 |
| `A16:372` 宽度 | [M01 M010](../../reviews/m01-av/M01-A10-M010.md) 原独立缓存、不要求高度就绪；候选 slot19 同门读宽度，两次独立调用不保证成对快照。两尺寸原无空槽防护，本地拒空槽并先清有效槽，未知身份/终态可失败。 |
| `A16:383` 时长 | [M01 M014](../../reviews/m01-av/M01-A10-M011-M015.md#L28) 原直接写 100ns 缓存，无空槽/媒体状态门；候选 slot20 拒空槽并预清，音频 owner 有存值可直返，否则按状态/owner：关闭态或打开中可成功 0，缺失或非法值可失败。`MediaPlayerState.cs:380–396` 检查 HRESULT 后将成功零映为 `Duration.Automatic`，非零用 `TimeSpan.FromTicks`。 |

直接布局消费：`MediaPlayerState.cs:152–178` 先以 `UInt32` 接收，HRESULT 成功后转 `Int32`；`MediaElement.cs:773–790` 分别读宽高后交给 `Viewbox.ComputeScaleFactor`，不提供同帧一致性证据。

**正式递延决定。** P26 待授权固定 x86/x64 有效布尔导入，观察音频独占、视频、Failed/关闭重开及空媒体的 HRESULT、哨兵写回和可见能力，避免误判轨道。P27 另核有效尺寸/时长 ABI，观察未就绪、元数据到达、失败、关闭重开及零/非零 tick 与同时读取尺寸，记录失败写槽、布局和时长分支；防止把未就绪值当真实零尺寸/零时长。五个既有键的直接静态余差已处置（2 段），两个正式簇保留，不新增签名、候选或问题，不含 P28；四格 `NotRun`，`Stage3=GlobalLocked`。
