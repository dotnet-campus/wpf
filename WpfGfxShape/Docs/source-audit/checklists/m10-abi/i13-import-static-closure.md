# I13 DllImport、GUID 与静态收口

唯一 owner `M10-S2-I13` · [原队列](../../plans/m10-abi/queue-001.md#L58) · [原账](checklist-003.md#i13-task) · [权威账](index.md#i13-local) · [唯一动态](../../reviews/m01-av/index.md#m10-i13-next)。原文件 `src/Microsoft.DotNet.Wpf/src/WpfGfx/include/wgx_exports.cs:1–422`，下文 `Common` 指同树 `Common/Graphics/wgx_exports.cs`，`A16` 指原 `core/api/exports.cpp`。

<a id="i13-imports"></a>
## NE01／NE02：全文件与四族导入（静态闭合）

原文件 28 条 extern（2 RTB＋21 AV＋4 双缓冲＋1 系统策略）分列如下，均无本体，不重计 A16 既有方法。`PresentationCore.csproj:19,36` 禁默认纳入并编译 Common 副本；28 条名称、签名、BStr 和 PreserveSig 合同无差集；历史 CAS 注解不随 Common 副本进入生产。库名见 [I08](i08-dll-name-static-closure.md#i08-consumers)。原 `.def:21–55` 全含这 28 个名字；同窗另有 `MILCreateEventProxy`、两个 stream 入口，不属于 I13。无本地架构条件，候选见 `Abi/{BitmapRenderTargetExports,MediaExports,DoubleBufferedBitmapExports,SystemPolicyExports}.cs` 的同名 Stdcall 入口，不将声明当实际导出表。

表中共同前缀取所在族，`M` 为 `SafeMediaHandle THIS_PTR`，`H` 为 `SafeMILHandle THIS_PTR`；返回默认 `internal static extern int`（原生 HRESULT），表内标为 `void` 的例外使用 `PreserveSig=false`。原行是属性锚。

| 原行 | 托管签名（省共同限定；列出方向与类型） | A16 原定义键 |
|---|---|---|
| 34 / 40 | RTB `GetBitmap(H, out BitmapSourceSafeMILHandle ppIBitmap)`；`Clear(H)` | 140 / 166 |
| 56 / 62 / 67 | AV `Open(M, [In, MarshalAs(UnmanagedType.BStr)] string src)`；`Stop(M)`；`Close(M)` | 201 / 212 / 221 |
| 72 / 77 | `GetPosition(M, ref long pllTime)`；`SetPosition(M, long llTime)` | 230 / 241 |
| 82 / 88 / 124 | `SetVolume(M, double dblVolume)`；`SetBalance(M, double dblBalance)`；`SetRate(M, double dblRate)` | 263 / 274 / 252 |
| 94 / 100 / 106 | `SetIsScrubbingEnabled(M, bool isScrubbingEnabled)`；`IsBuffering(M, ref bool pIsBuffering)`；`CanPause(M, ref bool pCanPause)` | 284 / 295 / 306 |
| 112 / 118 | `GetDownloadProgress(M, ref double pProgress)`；`GetBufferingProgress(M, ref double pProgress)` | 317 / 328 |
| 130 / 136 | `HasVideo(M, ref bool pfHasVideo)`；`HasAudio(M, ref bool pfHasAudio)` | 339 / 350 |
| 142 / 148 / 154 | `GetNaturalHeight(M, ref uint puiHeight)`；`GetNaturalWidth(M, ref uint puiWidth)`；`GetMediaLength(M, ref long pllLength)` | 361 / 372 / 383 |
| 160 / 165 / 170 | `NeedUIFrameUpdate(M)`；`Shutdown(IntPtr THIS_PTR)`；`ProcessExitHandler(M)` | 393 / 403 / 412 |
| 182 | 双缓冲 `Create(uint width, uint height, double dpiX, double dpiY, ref Guid pixelFormatGuid, SafeMILHandle pPalette, out SafeMILHandle ppSwDoubleBufferedBitmap)` | 425 |
| 194 | `void GetBackBuffer(H, out BitmapSourceSafeMILHandle pBackBuffer, out uint pBackBufferSize)` | 458 |
| 203 / 211 | `void AddDirtyRect(H, ref Int32Rect dirtyRect)`；`ProtectBackBuffer(H)` | 477 / 510 |
| 229 | 策略 `Update()` | 932 |

- RTB `RenderTargetBitmap.cs:192,247` 走 `HRESULT.Check`；GetBitmap 的 IWICBitmap 输出引用及失败清理由 [A16 P19](a16-p19-get-bitmap.md) 回链，候选同名输出可定位，不把 SafeHandle 本身等同裸指针寿命。
- AV [A16 原定义](a16-exports.md#p03)／M01 既有运行待证只回链。`MediaPlayerState.cs:838,891,1137` 是 Open/位置/进程退出调用；`safemediahandle.cs:30` 在释放阶段传原始 handle 做 Shutdown，不是另一个托管 SafeHandle 入参。位置/长度为 64 位、尺寸 32 位；BStr 到 `LPOLESTR` / 候选 `char*` 的空值、尾零和嵌入零不凭名字证明。5 条 bool 相关导入未标 I1；原 `bool`、候选 `byte`/`byte*` 与托管默认 BOOL marshalling 的宽度差是明确待证点，`ref bool` 的字节写回与 x86 栈不能由同名证明。HRESULT 由原生/候选转发，`ProcessExitHandler` 调用处未套 Check。
- 双缓冲 `WriteableBitmap.cs:116,169,585,730,957` 消费创建、脏区、保护和拉取。A16 `:425–523` 只读 Guid 并取可选 palette，按 `HRESULT` 返回；BackBuffer 成功附位图和字节长度，候选 `:73–81` 显式 Retain；AddDirtyRect 为 XYWH 而非四边，原先查非负的整数转换。两个 PreserveSig=false 令负 HRESULT 走互操作异常路径，不按托管 void 推断原生 void；其他两条由调用者检查。失败 out 首写、资源引用释放和有效长度需真实 ABI 收据。
- 策略 `HwndTarget.cs:1518` 检查结果。A16 `:932–936` 调度 `g_DisplayManager` 再返 S_OK，候选 `SystemPolicyExports.cs:20–21` 调度 `ProcessRenderPolicy` 并返 0；触发调度不证明重算时机。

<a id="i13-support"></a>
## NE03：GUID 数据、显式构造器和差集（静态闭合）

- `:235–291` 的 26 个 WIC 格式 GUID，同根尾字节 `00–11,14–17,19–1C`（十六进制）；Common `:199–255` 同名同值，保留间隔、不按尾号补定义。`PixelFormat.cs:249` 用 PBGRA GUID 分类；I17 WIC 私有类型按原 owner，不把值数据当调用。
- `:293–418` 的 `MILGuidData` 为 18 IID、13 codec CLSID（7 decoder＋6 encoder）、7 容器 GUID、1 vendor 字节序列。Common `:257–342` 值无差；vendor 原 `static readonly byte[]`，Common 变为 `ReadOnlySpan<byte>` getter，16 字节相同、可变性和引用身份不同。`BitmapVisualManager.cs:111` 消费 RTB IID，`BitmapDecoder.cs:1124`、`BitmapEncoder.cs:555`、`BitmapMetadata.cs:136` 按字节构造 vendor Guid，不将 Common getter 算 I13 原方法。
- 唯一原可执行定义 `I13:297` `static MILGuidData()`：显式空体，字段初始化先提供只读 GUID 及数组；C# 显式类型初始化不等同懒加载任意字段。无导入、引用增减或业务 HRESULT；原 `SecurityCritical` 与 Common `:260–262` 无该注解的空构造器分开。候选同名检索未建立该构造器映射，入口配对不受此映射结论替代。

<a id="i13-disposition"></a>
## 父项与正式待证

- [x] I13 静态父项：28 导入声明、1 原构造器、1 支持包、1 原物理键；分族、生产边、签名和值差集 NE01–NE03 已处置。
- [ ] NE04／NE05 `NeedsEvidence`：获授权后取 x86/x64 实际导入、导出及绑定，核 bool 宽度、BStr、错误映射、out 初始化、引用/释放和策略实际消费。正式门不勾，四格 `NotRun`，`Stage3=GlobalLocked`。
