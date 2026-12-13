# D05-P04 工厂、资源与位图目标出口

Owner `M10-S2-D05` · [领取](d05-p03-com-factory-exports.md#next) · [原账](checklist-002.md#d05-task) · [权威账](index.md#d05-local) · [动态](../../reviews/m01-av/index.md#m10-d05-p04-next)。仅 `wpfgfx.def:16–22`。

| 原文本出口 | 原定义键与证据 | 候选 `WpfGfxShape/Code/WpfGfxShape/Abi` |
|---|---|---|
| :16 `MILFactoryCreateMediaPlayer` | `A16:77`，[P17](a16-p17-factory-media.md) | `MediaExports.cs:11–12`，`int(nint, nint, byte, nint*)` |
| :17 `MILFactoryCreateSWRenderTargetForBitmap` | `A16:94`，[P16](a16-p16-factory-target.md) | `BitmapRenderTargetExports.cs:391–392`，`int(nint, nint, nint*)` |
| :18 `MILFactoryCreateBitmapRenderTarget` | `A16:54`，[P16](a16-p16-factory-target.md) | `BitmapRenderTargetExports.cs:78–79`，`int(nint, uint, uint, uint, float, float, uint, nint*)` |
| :19 `MILLoadResource` | `A16:112`，[P18](a16-p18-load-resource.md) | `SystemPolicyExports.cs:34–35`，`int(char*, byte**, int*)` |
| :21 `MILRenderTargetBitmapGetBitmap` | `A16:140`，[P19](a16-p19-get-bitmap.md) | `BitmapRenderTargetExports.cs:163–164`，`int(Instance*, nint*)` |
| :22 `MILRenderTargetBitmapClear` | `A16:166`，[P20](a16-p20-clear.md) | `BitmapRenderTargetExports.cs:202–203`，`int(Instance*)` |

在 `WpfGfxShape/Code` 搜六名并回读所列入口：六者的 `EntryPoint` 精确同名且声明 `CallConvStdcall`；不验证实参契约、资源句柄/位图对象所有权或实际 PE 绑定。媒体原 `bool` 与候选 `byte`、位图公开接口与候选 `Instance*` 的调用边界仍回原 owner 证据；D05 保留两架构有效 `.i`、装饰名和实际二进制出口取证。

新增 6 条静态对照，方法 +0／+0；D05 `PendingExpansion`，正式门与分母不动，四格 `NotRun`，`Stage3=GlobalLocked`。

<a id="next"></a>
唯一后继 D05-P05：只核 `wpfgfx.def:24–32` 媒体生命周期、控制与位置出口的原 owner、候选命名声明和未定位范围，不重审行为。
