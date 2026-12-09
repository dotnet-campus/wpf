# M08 H74 普通矩形传输与纹理交接

<a id="h74-texture-transfer-review"></a>

承接[唯一串行入口](../../reviews/m01-av/index.md#m08-serial-after-h73-content)。[H74／P／C5](../../plans/m08-device/queue-001.md#L74) 的 [H74a／H74b](../../inventory/m08-device/files-002.md#L72-L73) 实为跨 `hw` 边界的 D3D 实用入口；主要普通职责是给现成硬件纹理建立位图缓存，以及用源矩形把渲染目标读到系统内存。此处的几何是全幅有效域、源区域与目标布局，不是图元生成、顶点提交或通用数值算法。保留原归属和队列槽，不据此重分组。

## 两个物理定义

- [x] H74a:39 · [`HRESULT CacheHwTextureOnBitmap(IDirect3DTexture9 *, IWGXBitmap *, CD3DDeviceLevel1 *)`](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/HwUtils.cpp#L38-L124)；[H74b:23–27](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/HwUtils.h#L23-L27) 仅声明。调用前约定纹理已有全幅有效内容、大小与位图相同；尺寸比对是 `DBG` 断言。先建立不可淘汰的显存包装，从包装取尺寸，在对应设备上取得必需的位图缓存（`fSetResourceRequired=true`）；按纹理格式及 `(0,0,width,height)` 创建缓存色源，然后标记同一矩形有效，不复制像素。`IFC` 失败跳共同出口，局部包装、缓存及色源引用均归还；本体没有撤销先前缓存操作的步骤，也不把临时引用返回给调用者。
- [x] H74a:150 · [`HRESULT ReadRenderTargetIntoSysMemBuffer(IDirect3DSurface9 *, const CMilRectU &, MilPixelFormat::Enum, UINT, DBG_ANALYSIS_PARAM_COMMA(UINT) BYTE *)`](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/HwUtils.cpp#L149-L335)；[H74b:29–36](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/HwUtils.h#L29-L36) 仅声明；诊断宏对应参数为 `UINT cbBufferOut`。源矩形给出复制宽高，临时目标矩形以 `(0,0)` 为原点。入口检查坐标的表面范围上限和顺序、像素格式能否整字节表示，以及源表面须为 `D3DPOOL_DEFAULT` 且与输出同格式；不做裁剪或格式转换。复制行宽由扫描线步幅助手取得。输出步幅及容量的断言属于 `DBG_ANALYSIS`，不作生产运行验证结论。

## 普通读回路径与寿命

- [设备与中间表面](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/HwUtils.cpp#L209-L280)：从源表面取得设备；可选 `IDirect3DDevice9Ex` 查询不作为首错。设备支持该接口且复制步幅等于输出步幅时，将调用者内存作为系统内存纹理的共享内存；否则使用临时系统内存纹理。取第 0 层；源区域尺寸不同于整面或源有多重采样时，先经 `StretchRect` 放到同格式、非多采样的临时目标；否则保留源表面引用。随后 `GetRenderTargetData` 传到系统内存表面。
- [手动复制与共同出口](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/HwUtils.cpp#L282-L335)：手动路径锁定临时表面读取；复制步幅等于锁定 pitch 且矩形覆盖完整行宽时走整块复制，否则在输出图像中按矩形左、上定位，逐行分别以输出 stride 和源 pitch 推进。正常手动分支解锁，解锁结果不覆盖返回值；共同出口归还临时纹理、表面和设备引用，返回 `hr`。调用者拥有输出内存，不能把本出口表述成对输出的事务性提交或运行时寿命验证。

## 直接消费边（只回链）

- [媒体位图缓存](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/av/hwmediabuffer.cpp#L316-L354)：在渲染设备守卫内交接混合器纹理，成功才设已缓存标志。H73 的位图导出使用相近的必需缓存合同，但不是此函数的直接调用者。
- [设备位图脏区软件更新](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hwdevicebitmapcolorsource.cpp#L774-L821)：给出整面锁定基址与 pitch，逐脏矩形调用，成功后登记脏区；正常完成再解锁并传回显存。 [互操作全幅软件快照](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/InteropDeviceBitmap.cpp#L1073-L1129) 则交全幅矩形和位图写锁数据，成功才交接新分配位图的引用，共同出口归还锁和未移交位图。

<a id="h74-d3d-failure-review"></a>
## 续批：普通 D3D 错误分类与文件末差集

- [x] H74a:345 · [`bool IsD3DFailure(HRESULT hr)`](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/HwUtils.cpp#L345-L349)；[H74b:38](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/HwUtils.h#L38) 仅声明。用 `MAKE_D3DHRESULT(0)` 作掩码，当且仅当 `(hr & mask) == mask` 时为真。它要求掩码的置位全部出现，不比较低位错误编号，也不拒绝掩码未置位处的额外位；不是通用 `FAILED(hr)`、精确 facility 等值、错误枚举白名单或设备丢失检测。按标准 D3D9 编码，`D3DERR_INVALIDCALL` 命中，`S_PRESENT_MODE_CHANGED` 缺失败位而不命中，`E_FAIL` 虽失败却不命中。本体无本地条件编译，不调用 D3D，不改写错误，也不执行回退。
- **直接消费边（不计 H74 或 H77 定义）**：工作区符号文本仅见 [H77a `CInteropDeviceBitmap::Present`](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/InteropDeviceBitmap.cpp#L633-L694) 一处直接调用。前缓冲创建／更新的 `IFC` 首错到共同出口；掩码命中时先交 `MilUnexpectedError`，诊断调用返回后才置 `S_OK`。未命中不在此改写。软件快照由用户表面存在、硬件渲染已禁用、软件回退已启用三个条件另行决定，与分类结果不互为条件；快照 HRESULT 被忽略，不覆盖该出口的 `hr`。不把这条调用边计作 H77 审查，也不据此认定诊断配置或回退实际生效。

**局部对账。** 读至 H74a:353／H74b:41 文件末；实际普通显式定义为 H74a `{39, 150, 345}`、H74b `∅`，与累计复选框差集为空；H74b 的三条配对声明不计。余下本地支持仅为包含与已有定义内的条件／标注：H74a:22 入口 `precomp.hpp`，由 [PCH](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/precomp.hpp#L18-L63) 经 [`std.h` → `d3d9.h`](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/include/std.h#L355)、[`hw.h` → `HwUtils.h`](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hw.h#L105) 接入；[项目列出 `HwUtils.cpp`](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hw.vcxproj#L124) 只证明静态列项。H74a:70–79 的 `DBG` 尺寸断言及 :204–207、:289–291 的 `DBG_ANALYSIS` 块都在既有定义内；H74a:155／H74b:34 的 [`DBG_ANALYSIS_PARAM_COMMA`](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/shared/inc/AvalonDebugP.h#L30-L41) 仅在 `ANALYSIS || DBG` 分支带入容量参数，其余分支将参数宏展开为空，相邻 SAL 为标注；均无独立定义净增。SDK 宏与有效选头、诊断行为、跨组调用不作为本地漏键，也未作正式支持闭包。

## 边界

首批只计 H74a `39, 150`，续批仅增 `345`，H74b 零净增。C5 生产绑定、有效工具链／诊断配置、托管候选、D3D9／9Ex 下读回、引用寿命与错误处置等价及验收仍 `NeedsEvidence`，不据静态证据判等价或缺实现。正式分母与父门不变，四格 `NotRun`，`Stage3=GlobalLocked`。[H74 权威局部账](index.md#h74-d3d-failure-local)。
