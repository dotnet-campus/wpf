# D05-P07 双缓冲、流、系统参数与版本出口

Owner `M10-S2-D05` · [领取](d05-p06-media-state.md#next) · [原账](checklist-002.md#d05-task) · [权威账](index.md#d05-local) · [动态](../../reviews/m01-av/index.md#m10-d05-p07-next)。仅 `wpfgfx.def:47–57`；本片只定位出口声明，不审其方法体。

| 原文本出口 | 原定义键／定位 | 候选命名声明（`WpfGfxShape/Code/WpfGfxShape/Abi`） |
|---|---|---|
| :47 `MILSwDoubleBufferedBitmapCreate` | `A16:425` [P29](a16-p29-double-create.md) | `DoubleBufferedBitmapExports.cs:33` |
| :48 `MILSwDoubleBufferedBitmapGetBackBuffer` | `A16:458` [P30](a16-p30-double-back.md) | 同文件 :73 |
| :49 `MILSwDoubleBufferedBitmapAddDirtyRect` | `A16:477` [P31](a16-p31-double-dirty.md) | 同文件 :86 |
| :50 `MILSwDoubleBufferedBitmapProtectBackBuffer` | `A16:510` [P32](a16-p32-double-protect.md) | 同文件 :83 |
| :52 `MILCreateStreamFromStreamDescriptor` | `A16:873` [P38](a16-p38-stream-exports.md) | `ManagedStreamExports.cs:64` |
| :53 `MILIStreamWrite` | `A16:917` [P38](a16-p38-stream-exports.md) | 同文件 :111 |
| :55 `MILUpdateSystemParametersInfo` | `A16:932` [P40](a16-p40-system-update.md) | `SystemPolicyExports.cs:20` |
| :57 `MilVersionCheck` | `core/uce/apifunc.cpp:38`（名称定位，非方法审查） | `ComIdentityExports.cs:8` |

在 `WpfGfxShape/Code` 按双缓冲前缀及其余四名查得上述八个精确 `EntryPoint`；在原 `WpfGfx` 按 `MilVersionCheck` 定位 UCE 定义入口，不为其另造方法键或认作已审。仅完成源码命名对照，不证明有效版本常量、流/位图所有权、失败语义或 ABI 对等；后续仍须有效 `.i`、原/候选 x86/x64 实际出口及绑定证据。

新增 8 条静态命名对照，方法 +0／+0；D05 `PendingExpansion`，正式门与分母不动，四格 `NotRun`，`Stage3=GlobalLocked`。

<a id="next"></a>
唯一后继 D05-P08：只核 `wpfgfx.def:59–72` 的合成、连接与通道出口的原定义位置及候选命名声明，未定位者留待证，不复审方法。
