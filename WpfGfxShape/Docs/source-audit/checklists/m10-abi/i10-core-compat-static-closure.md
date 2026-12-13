# I10 core types compat：定义、投影差集与静态收口

唯一 owner `M10-S2-I10` · [物理键](../../inventory/m10-abi/files-002.md#L36) · [队列 K9/G/L](../../plans/m10-abi/queue-001.md#L55) · [原账](checklist-003.md#i10-task) · [权威账](index.md#i10-local) · [唯一动态](../../reviews/m01-av/index.md#m10-i10-next)。原路径相对 `src/Microsoft.DotNet.Wpf/src`，候选相对 `WpfGfxShape/Code/WpfGfxShape`。

<a id="i10-definitions"></a>
## NE01：全文件盘点与投影（静态闭合）

`WpfGfx/include/wgx_core_types_compat.cs:1–284` 为八个 int 底层枚举和一个八字段顺序结构；其余是注释与空白，无自身命名空间、条件编译、方法或访问器。只在 `wgx_core_types.w:27` 的 `CSHARP_ONLY` 内经 `include_header` 引入，采用外层命名空间，不作为独立编译项。历史生成/复制、M12 快照和 PresentationCore 显式编译 `Common/Graphics/wgx_core_types.cs:8–268` 的链路沿用 [I09](i09-core-schema-static-closure.md#i09-projection)；原生对应来自 misc 投影，不从此 C# 文件直接生成。与两份托管投影逐族对账：生产 Common 九个类型与原定义同值同布局；`processed/wgx_core_types.cs:13–269` 唯一语义差集是少 `MIL_RT_DISABLE_DIRTY_RECTANGLES` 这个名字，但同位 `MIL_UCE_RT_ENABLE_OCCLUSION` 仍有。不能认为名称或语义已由该别名补齐。

<a id="i10-pairs"></a>
## NE02：类型配对与消费（静态闭合）

下表原生行号引用 `WpfGfx/include/processed/wgx_core_types.h`（F122），枚举省略共同的 `0xffffffff` 哨兵列。通常的 `wincodec_private.h:34–60` enum 结束宏补哨兵，而 F122 `:80–100` 的 kernel 后备宏不补；不把二者假定为同一配置。C# 以有符号 int 表示哨兵及高位掩码，比较位模式，不把哨兵当有效模式。

| 原文件族／行 | 逐族值与原生配对 | 生产消费与候选边界 |
|---|---|---|
| `MIL_SEGMENT_TYPE` `:18–29` | None、Line、Bezier、QuadraticBezier、Arc、PolyLine、PolyBezier、PolyQuadraticBezier = 0–7；F122 `:679–720` 相同 | [I09 几何布局](i09-core-schema-static-closure.md#i09-layout)；候选 `GeneratedGeometryResources.cs:19–29,371–450` 的 uint 值相同，按段类型核长度。 |
| `MILCoreSegFlags` `:31–54` | TypeLine/Bezier/Mask = 1/2/3，Gap/SmoothJoin/Closed/Curved = 4/8/16/32；F122 `:725–751` 同值 | 托管路径段字段来自 I09，原生 `PathGeometryWrapper.cpp:335` 解 Gap，`figure.cpp:592,655` 置 Gap；不以候选段类型 enum 数值推导其所有 flags 行为。 |
| `MIL_PEN_CAP`、`MIL_PEN_JOIN` `:56–71` | Flat/Square/Round/Triangle = 0–3，Miter/Bevel/Round = 0–2；F122 `:339–379` 同值 | `Media/Pen.cs:104` 填结构，候选 `GeneratedDrawingResources.cs:5–6` 保留原值并多 `MiterClipped=3`，`SoftwareStrokeWidening.cs:199` 有该分支；这是候选扩展，不是原 I10 支持输入。 |
| `MILRTInitializationFlags` `:73–238` | 与 F122 `:758–901` 的双向差集见下 | HWND 设置、原生裁剪/脏矩形、候选命令允许域见 NE03。 |
| `MIL_PRESENTATION_RESULTS` `:241–247` | VSync、NoPresent、VSyncUnsupported、Dwm = 0–3，F122 `:903–908` 同序 | F122 `:1607` 为通知消息字段，`MediaContext.cs:725–804` 按值分派；在候选生产树按 VSyncUnsupported、PresentationVSync 未定位同名结果域，不判缺实现。 |
| `MIL_PEN_DATA` `:249–259` | Pack 1 源码偏移 0/8/16/24/28/32/36/40，托管计算 44 字节；F122 `:1477–1487` 字段同序，但未在后段协议 pack 1 块，不推断原生尾部大小 | `DashStyle.cs:59–80` 以字节数写 DashArraySize 并返回独立数组，`Composition.cs:211,226,240` 传结构指针；候选 `Abi/GeometryUtility.cs:18–25` 使用 Pack 1 和同序 `DashBytes`。独立数组不算结构内尾数组。 |
| `MILTransparencyFlags` `:261–271` | Opaque/ConstantAlpha/PerPixelAlpha/ColorKey = 0/1/2/4；F122 `:197–217` 同值 | 与下行的窗口分层类型分开；候选 `Direct3D9SurfaceRenderTarget.cs:44–50` 同四值，无显式哨兵。 |
| `MILWindowLayerType` `:273–281` | NotLayered/SystemManagedLayer/ApplicationManagedLayer = 0/1/2，F122 `:222–236` 同值 | `HwndTarget.cs:2242` 发窗口分层类型，`core/meta/desktophwndrt.cpp:1038–1066` 分流；候选按三个名称检索未定位同名完整 enum，不能以透明位替代分层协定。 |

<a id="i10-rt"></a>
## NE03：RT 标志差集、版本条件与处置（静态闭合）

- 对照 I10、Common 与 F122：共同的 21 个名称（按语义配名，排除哨兵）为 Default/SoftwareOnly/HardwareOnly/Null/TypeMask `0/1/2/3/3`，Immediately/Retain `0x4/0x8`，NeedDestinationAlpha/SingleThreadedUsage/RenderNonClient `0x40/0x100/0x200`，DisplayClipping/Multimon/Valid/DirtyRects `0x1000/0x4000/0x8000/0x10000`，Ref/Rgb `0x01000000/0x02000000`，以及五个 PresentUsing 名称（Mask/HAL/BitBlt/AlphaBlend/ULW = `0xC0000000/0/0x40000000/0x80000000/0xC0000000`）。共 21 个共同名称；零值和掩码重合不去掉具名成员。
- 托管独有七名：Fullscreen `0x10`、LinearGamma `0x20`、AllowLowPrecision `0x80`、PresentFlip `0x400`、FullscreenNoAutorotate `0x800`、UCE occlusion `0x10000`、FullscreenTransposeXY `0x10000000`。原生独有 ForceCompatible `0x2000`，`ShaderEffect.cpp:696,842` 传给中间目标，`hwsurfrt.cpp:2211` 有消费。ForceCompatible 不是窗口多屏标志；同位 UCE occlusion 不证明 `DisableDirtyRectangles` 在其命令域的语义。
- `HwndTarget.cs:609–619` 区分兼容属性是否显式设置及值，并独立传播脏矩形开关。`desktophwndrt.cpp:511–555` 的 Win8+ 默认是普通裁剪禁用位与系统版本的合取；仅在 Valid 位成立时按设置值与版本是否相等决定保留或取反。`hwdisplayrt.cpp:167,383`、`swhwndrt.cpp:339,375` 消费脏矩形位；运行条件不是 I10 源的编译条件。
- 候选 `Core/GeneratedVisualTargetResources.cs:5–16,251` 的命令允许域仅 TypeMask、Ref/Rgb、DirtyRects；传入 `0x4000` 或 `0x8000` 在该路径有显式拒绝。`Core/Direct3D9DeviceManager.cs:7–20,864–865` 的 D3D9 设备域另有 `ForceCompatible`、显示裁剪与 PresentUsing 掩码，后者只接受 HAL 值；不把这两条边并成全局位表。候选其他路径的实际表现仍待证。

<a id="i10-disposition"></a>
## 静态父项与正式待证

- [x] I10 静态父项：NE01–NE03 已处置，覆盖一原物理键、一个支持包、零方法；两份 C# 投影、原生值域与候选局部边只回链。差异不作 Confirmed／NotImplemented。
- [ ] NE04（`NeedsEvidence`）：获授权后核有效历史/当前生成输入和编译副本、枚举展开、x86/x64 `MilPenData` 有效布局、跨边界读写和真实绑定。
- [ ] NE05（`NeedsEvidence`）：获授权后核原/候选实际多屏裁剪三态、脏矩形、呈现结果、分层与画笔组合；保留同位异义和候选有效域差异，不以静态对账替代正式验收。

四格 `NotRun`，`Stage3=GlobalLocked`；正式门不勾，待证保留原 owner，不占串行后继。
