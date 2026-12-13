# I14-P02 · 枚举、字段与布局投影

Owner `M10-S2-I14` · [物理键](../../inventory/m10-abi/files-002.md#L41) · [队列](../../plans/m10-abi/queue-001.md#L59) · [原账](checklist-003.md#i14-task) · [权威账](index.md#i14-local) · [动态](../../reviews/m01-av/index.md#m10-i14-p02-next)。原路径相对 `src/Microsoft.DotNet.Wpf/src`，候选相对 `WpfGfxShape/Code/WpfGfxShape`。本包覆盖 I14a `WpfGfx/include/wgx_render.cs:1–761`；尾段归 [P01](i14-p01-hresult-contract.md)，不重计五个 HRESULT 方法。I14b 接口单列，`MILRect` 在此只作数据别名。

<a id="i14-p02-projection"></a>
## 物理投影与枚举对账

`PresentationCore/PresentationCore.csproj:19,35` 指向 `Common/Graphics/wgx_render.cs`（下称 Common），不是 include 中的 I14a。前段逐族对账为 21 枚举、5 个顶层结构与 1 个嵌套 union；新增方法 0。两边类型、具名枚举值、字段顺序及布局注解无差集；可见性文本差别为 Common 对 `MILResourceType`、`MILAVInstructionType` 显式写 `internal`，对前三种顺序结构的字段显式写 `private`，没有由此产生有效可见性或封送差异。I14a 无局部选支，`#region` 不作条件计数。

| I14a / Common | 值域、消费与边界 |
|---|---|
| `27–40 / 10–23` `NtStatusErrors`、`MediaPlayerErrors` | 1 个 NT 内存码与 6 个 WMP 错误，按位模式比较；生产转换及资源见 P01、I12。 |
| `42–81 / 25–64` `LockFlags`、WIC alpha、创建/编码/元数据缓存、插值 | Read/Write=1/2；alpha、创建缓存、编码缓存各 0–2；元数据缓存 0/1；插值 0–3。`UnsafeNativeMethodsMilCoreApi.cs:610,747–775,897,970` 传相应枚举；`BitmapDecoder.cs:1125–1129` 转 uint 元数据标志；`InteropBitmapSource.cs:390` 传 Fant。候选 `Core/Direct3D9BitmapColorSource.cs:1426` 的锁位相同，底层 uint 而非 int；不把位相等当锁寿命证明。 |
| `86–222 / 69–205` `PixelFormatEnum` | `Default/Extended` 同为 0；其余为 `01–11,14–17,19–1C`（十六进制），不以枚举注释替代实际代码。下节单列双向差集与 GUID 接受域。 |
| `224–338 / 207–321` `DitherType`、`WICPaletteType` | 抖动 0–8，None/Solid 同 0；调色板 0–12，WebPalette/Halftone216 同 7。`BitmapSource.cs:833–836` 用 None/Custom；`FormatConvertedBitmap.cs:116–119` 用 ErrorDiffusion/Optimal；导入签名 `UnsafeNativeMethodsMilCoreApi.cs:645–665,907–910`。候选 WIC 转换是委托路线（`Abi/BitmapFormatConverter.cs:69–95`），不由委托证明固定调色板、抖动算法或其默认值。 |
| `339–368 / 322–351` `MILCompoundStyle`、`MILLineJoin`、`MILDashStyle` | 普通值分别 0–3、0–3、0–5，托管均另有 `0x7fffffff` 哨兵。`Generated/wgx_render_types_generated.h:61,350`、`Generated/wgx_misc.h:878` 是各自原生枚举；`core/geometry/cpen.cpp:196–227,295` 消费 dash。不要把 I10 的三值 `MIL_PEN_JOIN` 与带 MiterClipped 的此枚举合并。候选 `GeneratedDrawingResources.cs:5–6` 的描边 join 有第四值，只证这一语义边。 |
| `369–594 / 352–577` `MILPropTypes`、`MILPropIDs` | 类型值 0/1/2/3/4/5/7/9/10、Max=`ffff`；`MILPropIDs` 独用 uint。TIFF/基线、JPEG/YCbCr、ICC、Adobe/缩略图、动画/像素单位及 EXIF 逐成员同投影，保留非连续值和 Max，未查到独立同名生产消费；不将其他 WIC 属性路径判成缺实现。 |
| `596–628 / 579–611` `ChildType`、`MILResourceType`、`MILAVInstructionType` | 0–2、0–5、0–12；最后一族在本文件作为 `m_instType`，不是 [I07 AV 事件协议](i07-av-schema-static-closure.md)。`ChildType` 的文档树同名变量不是本类型。 |
| `636–672 / 619–655` `WICBitmapTransformOptions`、`WICComponentType` | 旋转 0/1/2/3，翻转 8/16；组件六位 1/2/4/8/16/32。`BitmapSizeOptions.cs:234–252`、`TransformedBitmap.cs:110–147,227–239` 组合并传变换；`UnsafeNativeMethodsMilCoreApi.cs:886` 是对应签名。组件枚举不据名称推断所有组件均生产可达。 |

<a id="i14-p02-format"></a>
## 已证像素格式差集与实际消费

`Generated/wincodec_private_generated.h:183–327` 和候选 `Core/Direct3D9TextureFormatSupport.cs:5–40` 的普通值集合均比 I14a/Common 多 `12` RGB48 fixed、`13` Gray16 fixed、`18` BGR96 fixed、`1D` RGBA64 fixed、`1E` RGBA128 fixed、`1F` CMYK64、`2C/2D` CMYKAlpha40/80。反向无普通数值缺口；零位 I14a 和原生各两个具名投影，候选只有 Undefined；原生 `END_MILENUM` 哨兵不是有效像素格式。三者没有因名字大小写、位数单位拼法或零位别名而多出定义键。

生产 `PresentationCore/System/Windows/Media/PixelFormat.cs:147–172` 和原生 `include/wincodec_private.h:105–124` 验 WIC GUID 前 15 字节及尾字节 `<= 0x1C`，不是枚举成员白名单，因此 `12/13/18` 在界内不等于托管具名枚举或渲染支持；托管保存原 GUID，未知 GUID 标成 Extended。候选 `Abi/SoftwareBitmap.cs:120–127` 同样用前缀与上界，失败折为 0；`:65–66` 再取位深，`Core/Direct3D9TextureFormatSupport.cs:57–76` 含额外类型分支。枚举可表示、GUID 路径可到达、以及实际像素接受是三个不同层次。

<a id="i14-p02-layout"></a>
## 字段顺序与大小边界

| I14a / Common | 文本布局合同（不是实测） |
|---|---|
| `674–681 / 657–664` `WICBitmapPattern` | Sequential：`Int64 Offset → UInt32 Length → IntPtr Pattern → IntPtr Mask`；两个指针随架构变宽。SDK 声明、对齐或实际封送未证。 |
| `683–692 / 666–675` `MILBitmapItem` | Sequential：`uint Size → ptr Desc → uint DescSize → ptr Data → uint DataSize → uint Cookie`；两个指针的长度不共用；不推定指针所有权。 |
| `694–733 / 677–715` `BitmapTransformCaps` | Sequential：3 个 int，随后 5 个 `UnmanagedType.Bool`（MultiFormat、AuxiliaryData、MultiOutput、Banding、MultiResolution）；按 4 字节封送宽度推算 32 字节，不等于 CLR `bool` 内存宽度。 |
| `735–739 / 717–721` `HWND` | Sequential，单个 `int hwnd`；名称不使其成为平台指针，不能据此替换 Win32 `HWND` 或 `IntPtr`，尤其 x64。 |
| `741–758 / 723–739` `MILAVInstruction` | Sequential `IntPtr m_pMedia → int 枚举 → nested_u`；Explicit union 的 bool（封送 Bool）、double、int、long、float 全在偏移 0；只证字段叠放和最大成员宽度 8，不猜外层 padding 或实际生存期。 |
| `I14b:35` `MILRect` | 直接 `typedef WICRect`，不是 `RECT` 或 `MilRectU`；公开接口用了这些不同类型。原 SDK 来源与实际尺寸仍待取证，接口用途归 P03。 |

`MILBitmapItem`、`BitmapTransformCaps`、`MILAVInstruction` 按精确类型名查原树，除两份托管文本及内部引用未定位独立同名生产接线；不能据此称无消费者或 ABI 缺失。未把 SDK 的同名数据声明或候选同领域视图当二进制替换。

## 结转判据

- [x] 数据／布局职责已按完整类型族对账，I14a 和 Common 双向投影及 native/候选像素域差集已处置；方法 +0／+0，不新增物理键。
- [ ] **I14-NE04（数据分支）**：有效编译项、SDK 类型与 x86/x64 实际尺寸/偏移、真实封送及选支仍 `NeedsEvidence`。
- [ ] **I14-NE05（数据分支）**：用同一 GUID 前缀/异前缀、界内未具名值与界外扩展值核对格式和实际像素；另验调色板、抖动、锁及变换。四格 `NotRun`，`Stage3=GlobalLocked`。本包不关闭 I14 父项。
