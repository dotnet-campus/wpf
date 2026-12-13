# D05-P06 媒体状态、进度、元数据与通知出口

Owner `M10-S2-D05` · [领取](d05-p05-media-control.md#next) · [原账](checklist-002.md#d05-task) · [权威账](index.md#d05-local) · [动态](../../reviews/m01-av/index.md#m10-d05-p06-next)。仅 `wpfgfx.def:33–45`。除事件代理外，名称前缀 `MILMedia`，候选文件为 `Abi/MediaExports.cs`。

| 原行与名 | 原键及证据 | 候选声明和签名 |
|---|---|---|
| :33 HasVideo | `A16:339` [P26](a16-p26-media-tracks.md) | :64–65 `int(nint, byte*)` |
| :34 HasAudio | `A16:350` [P26](a16-p26-media-tracks.md) | :67–68 `int(nint, byte*)` |
| :35 CanPause | `A16:306` [P24](a16-p24-media-bool.md) | :55–56 `int(nint, byte*)` |
| :36 IsBuffering | `A16:295` [P24](a16-p24-media-bool.md) | :52–53 `int(nint, byte*)` |
| :37 GetBufferingProgress | `A16:328` [P25](a16-p25-media-progress.md) | :61–62 `int(nint, double*)` |
| :38 GetDownloadProgress | `A16:317` [P25](a16-p25-media-progress.md) | :58–59 `int(nint, double*)` |
| :39 GetNaturalHeight | `A16:361` [P27](a16-p27-media-metadata.md) | :70–71 `int(nint, uint*)` |
| :40 GetNaturalWidth | `A16:372` [P27](a16-p27-media-metadata.md) | :73–74 `int(nint, uint*)` |
| :41 GetMediaLength | `A16:383` [P27](a16-p27-media-metadata.md) | :76–77 `int(nint, long*)` |
| :42 NeedUIFrameUpdate | `A16:393` [P28](a16-p28-media-notify.md) | :79–80 `int(nint)` |
| :43 Shutdown | `A16:403` [P28](a16-p28-media-notify.md) | :82–83 `int(nint)` |
| :44 MILCreateEventProxy | `A16:895` [P39](a16-p39-event-create.md) | `Abi/EventProxyExports.cs:37–38` `int(EventProxyDescriptor*, nint*)` |
| :45 ProcessExitHandler | `A16:412` [P28](a16-p28-media-notify.md) | :85–86 `int(nint)` |

限深搜 `WpfGfxShape/Code` 并回读表列声明，13 个精确同名 `EntryPoint` 均为 `CallConvStdcall`。此证据不证明 `bool*` 与 `byte*` 的实参契约、进度和单位、描述符布局、回调/关闭生命周期或实际 PE 绑定；行为留原 owner，D05 保留有效 `.i` 和两架构实际出口/调用 ABI 待证。

新增 13 条静态对照，方法 +0／+0；D05 `PendingExpansion`，正式门及分母不动，四格 `NotRun`，`Stage3=GlobalLocked`。

<a id="next"></a>
唯一后继 D05-P07：核 `wpfgfx.def:47–57` 的双缓冲、流、系统参数及版本出口，只回链原 owner 和候选命名声明，不复审方法或认证绑定。
