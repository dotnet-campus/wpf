# I12 HRESULT：集合、传播与静态收口

唯一 owner `M10-S2-I12` · [物理键 I12a/I12b](../../inventory/m10-abi/files-002.md#L38) · [原队列](../../plans/m10-abi/queue-001.md#L57) · [原账](checklist-003.md#i12-task) · [权威账](index.md#i12-local) · [唯一动态](../../reviews/m01-av/index.md#m10-i12-next)。原路径相对 `src/Microsoft.DotNet.Wpf/src`，候选相对 `WpfGfxShape/Code/WpfGfxShape`。

<a id="i12-definitions"></a>
## NE01：全文件与生产输入（静态闭合）

- I12a `WpfGfx/include/wgx_error.cs:1–177` 仅有 `MS.Internal` 下两个 int 枚举：`WinCodecErrors`（45 名）与 `MILErrors`（100 名）。I12b `WpfGfx/include/wgx_error.h:1–218` 是 `#pragma once`、`FACILITY_WGX=0x898`、两条函数式宏及 102 个结果宏。函数式宏仅组成 HRESULT 表达式，没有可调用方法体；双方均无本地架构/配置分叉，无方法，按一支持包、两既有物理键记账。
- 原生 `wgx_render.h:1000`、`shared/util/UtilLib/Public.h:15` 与 D3DX9/XMath 两个 `shader_compiler_*.hpp` 直接取该头；`MAKE_WGXHR` 依赖 SDK `MAKE_HRESULT`，另有 SDK `E_*`、`INTSAFE_*` 和 WIC 别名。托管 `PresentationCore.csproj:19,34–35` 明列 `Common/Graphics/{wgx_error,wgx_render}.cs`，不纳入 include 两份 C# 文件。对比 `Common/Graphics/wgx_error.cs:1–171` 和 I12a：145 个枚举名及初始化值同集，无增删；因头部注释/空行不同而移行，不据此认定历史生成/复制机制。

<a id="i12-set"></a>
## NE02：双向名称和位值差集（静态闭合）

| 家族 | 共名、独有及位值处理 |
|---|---|
| 四个成功码 | `CLIPPEDTOEMPTY/EMPTYFILL/INTERNALTEMPORARYSUCCESS/RESETSHAREDHANDLEMANAGER` = `0x08980001–04`；severity 0，均非 S_OK，但 `SUCCEEDED`。不能把低位码相同的失败码当同一结果。 |
| 七个通用别名 | Generic、Aborted、AccessDenied、ValueOverflow 四名同值（`80004005/80004004/80070005/80070216`）。同名异值三项：InvalidParameter `80000003` vs SDK `E_INVALIDARG=80070057`；OutOfMemory `80000002` vs `E_OUTOFMEMORY=8007000E`；NotImplemented `80000001` vs `E_NOTIMPL=80004001`。托管 WinCodec 枚举也保留相同三枚历史字面量，不替换当前 SDK 定义。 |
| 六个 WIC 别名 | WrongState/UnsupportedVersion/NotInitialized/UnsupportedPixelFormat/UnsupportedOperation/PaletteUnavailable 对应 `0x88982F04/0B/0C/80/81/45`；I12b 仅引用 WIC SDK，不本地定义另一套 45 项全集。I12a 的 WIC 值为七个通用字面量，其余低字节 `04,05,07,0B–0D,40–46,48–49,50–52,60–63,70–73,80–81,8A–93`，不能因 `.h` 无这些宏体即判缺。 |
| MIL 特有值（非 UCE/AV/D3DI） | `0x88980000 + code`：共享代码 `001–00A,080,084–096,099–09A`（按十六进制）。原生独有 `00B UNSUPPORTEDTEXTURESIZE`、`083 NEED_REATTEMPT_PRESENT`、`09C INSUFFICIENT_GPU_CAPS`；097/098/09B 是保留注释，不计。 |
| UCE | 共享 `0x88980400–419`、`0x88980420–423`（整个范围按十六进制，中间 41A–41F 不定义）；托管独有 `0x88980424 UCE_USER_SHADEREFFECT_ERROR`。原树精确名称/字面量检索只命中两份 C# 声明，不判二进制无此结果。 |
| AV 与 D3DImage | AV `0x88980500–50E` 与 D3DI `0x88980800–804` 双向齐全且逐名同值；头部 60E–61B 注释不是定义。 |

总计 `MILErrors` 与结果宏 99 共名（96 共值、3 异值），C# 独名 1、头独名 3；生成宏和旁列 WIC 枚举不混入这两个分母。位值对账是静态表达式/标准 SDK 合同，不证明实际 SDK 预处理或已加载目标。

<a id="i12-flow"></a>
## NE03：传播、消费与候选差异（静态闭合）

- `Common/Graphics/wgx_render.cs:752–807,844–875,898–924,947–1006`：设施/组件掩码区分 WIC 与其他 WGX 值；`Check` 只在负值抛转换结果。WIC BadImage/BadHeader 映射 `FileFormatException`，版本别名进 `FileLoadException`，真实 `0x80070057` 有 `ArgumentException` 专支，不能以历史枚举另三个字面量推定该路径。非特判使用 `Marshal.GetExceptionForHR` 的结果；D3DI 值按各名称给不同资源消息。
- 成功码 `CLIPPEDTOEMPTY/EMPTYFILL` 的原生派发短路见 [M08 渲染消费](../m08-device/checklist-003.md#L141)，候选 `Core/Direct3D9Factory.cs:23–30` 同位，`Direct3D9PipelineExecution.cs:142,185` 特判空填充；不把成功状态抹成一般 0 或失败。`INTERNALTEMPORARYSUCCESS/RESETSHAREDHANDLEMANAGER` 的定义保留，未将候选无具名匹配判作缺实现。
- 原生独有项：`hwsurfrt.cpp:2138`、`hwtexturert.cpp:129` 等传播 `00B`，`d3ddevice.cpp:362–364` 设备能力不足用 `09C`；候选 `Direct3D9Factory.cs:23,42`、`Direct3D9TextureRenderTarget.cs:340`、`Direct3D9Objects.cs:434` 有对应位值和分支。`oscompat.cpp:230` 给 `083`，`hwndtarget.cpp:1097–1102` 原生重新触发绘制并对该分支归 `S_OK`；候选生产树按 `0x88980083` 未定位同一具名边，不外推无重试。
- UCE `clientchannel.cpp:467,498` 无 begin 时返 `0x88980412`，候选 `SameThreadChannel.cs:170,208,217` 同位同局部前置；AV `NOMEDIATYPE/NOREADYFRAMES` 的发布/替代与异常处置回链 [M01 报告](../../reviews/m01-av/reconciliation-r04-c07-m007-n07.md)，[I07](i07-av-schema-static-closure.md) 只回链通知边，不重数消费方法。
- D3DI 已定位静态分歧：`InteropDeviceBitmap.cpp:331–338` 对非 SharedSurface 的 MSAA/非零 quality 走 `0x88980804`；候选 `Abi/InteropDeviceBitmapExports.cs:234–237` 同形条件返回 `0x88980800`。生产托管转换分别给抗锯齿要求和 surface usage 的异常文本，相同异常类型不等于位值或用户可观察结果相同。候选其余 `00–03` 位值在 `:217–226` 可见；本包只记待证差异，不修源码、不记 Confirmed/NotImplemented。

<a id="i12-disposition"></a>
## 静态父项与正式待证

- [x] I12 静态父项：两原文件的结果范围、别名、生产边及双向差集 NE01–NE03 已处置；0 方法，不重计转引。
- [ ] NE04（`NeedsEvidence`）：获授权后核 x86/x64 有效 SDK 宏值、生产编译副本、入口返回及调用端异常转换。
- [ ] NE05（`NeedsEvidence`）：获授权后核成功短路、呈现重试、UCE/AV 代表性传播及 D3DImage 非 SharedSurface + MSAA 的原/候选原始 HRESULT、输出、异常消息与清理次序。

各正式门不勾，四格 `NotRun`，`Stage3=GlobalLocked`；待证留本 owner，不占串行后继。
