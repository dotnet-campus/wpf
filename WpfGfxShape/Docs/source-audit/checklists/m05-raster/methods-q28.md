# M05 Q28：扫描操作接口、参数与派发

[组门](checklist-002.md#L27) · [类进度](class-progress.md)。F051=`common/scanop/scanoperation.cpp`，F052=`common/scanop/scanoperation.h`。正常兼容性静态核查；四格 NotRun，Stage3GlobalLocked。

<a id="q28-params"></a>
## 参数与所有权

| 原类型（F052） | 完整本地文本与兼容性边界 |
|---|---|
| `PipelineParams` · 25–34 | 纯布局，共享左端坐标、正像素数和整条管线共享的 16 bpp 抖动开关，不是单操作配置。 |
| `OpSpecificData` · 45–59 | **1 定义**：`virtual VOID __dummy()`（57），仅 `DBG`，提供 RTTI 所需的多态；`DBG`＋`NO_RTTI` 为预处理错误；非 DBG 消失，不将该类型再计为标记。 |
| `COwnedOSD` · 71–75 | **1 定义**：`virtual ~COwnedOSD()`（74）始终存在，允许由拥有者多态销毁；不把所有借入的 `OpSpecificData*` 都当作拥有。`core/sw/scanpipelinerender.h:123` 有独立 owned 数组。 |
| `ScanOpParams` · 88–101 | 纯布局，目标可写、两源只读、操作数据可空；混合时 Src2 为 DestIn。 |
| `OSDPalette` · 196–204 | 纯布局，继承 `OpSpecificData` 并借用 `const ColorPalette*`；四条 friend 是外部声明，不是成员定义（实际消费例见 `soconvert.cpp:81,148,187,227`）。 |

`ScanOpFunc`（188–190）为双参数 `VOID FASTCALL` 函数指针；F052:118–153 的合同是通常禁止缓冲重叠，仅个别操作允许地址相等。Unary 就地读写 Dest；Binary 读 Src1 写 Dest；PTernary 读 Src1/Src2，透明像素可能跳写，Dest 与 DestIn 分离时需末尾 WriteRMW，不把跳写解释为输出零。

<a id="q28-closeout"></a>
## 派发与组末

| F051 独立定义 | 选择与返回合同 |
|---|---|
| `BOOL IsInterchangeFormat(MilPixelFormat::Enum fmt)` · 35–45 | 仅 BGRA32、RGBA64、RGBA128Float 为真（非预乘 interchange）。 |
| `MilPixelFormat::Enum GetNearestInterchangeFormat(MilPixelFormat::Enum fmt)` · 47–97 | RGB48、固定点灰、CMYK、64 位 alpha 族归 RGBA64；浮点/Gray16/101010 归 RGBA128Float；低位 indexed/gray、555/565 和常见 24/32 位归 BGRA32；未预期格式断言并返 BGRA32，不等同给其提供转换。 |
| `ScanOpFunc GetOp_SrcOver_or_SrcOverAL(MilPixelFormat::Enum fmtDest, MilPixelFormat::Enum fmtColorData)` · 127–234 | PBGRA32 源：555/565 在 MMX 与标量间选，24 位按 RGB/BGR 分序，BGR32/PBGRA32 优先 SSE2、再 MMX、再标量；BGR32 不透明源只在 BGR32/PBGRA32 取专用混合；浮点预乘源只给 RGB128Float/PRGBA128Float 选 SSE2 或标量。其余返回空，不预设通用 fallback；`#if NEVER` 的 64 位分支保留条件，不增定义。555/565 是否抖动由核读管线开关，不由此 API 传额外参数。 |
| `ScanOpFunc GetOp_ConvertFormat_InterchangeToNonHalftoned(MilPixelFormat::Enum fmt)` · 252–378 | 要求非 indexed 且不已是最近 interchange；Gray8 走 Q27，555/565 选 MMX/标量抖动核，24/32 位走量化或去 alpha 格式，三类预乘目标走各自 AlphaMultiply；高位固定点、CMYK、48 位 packed、Gray16/Gray32Float 和 101010 各走对应量化/Gamma/转换；其余空。 |
| `ScanOpFunc GetOp_ConvertFormat_ToInterchange(MilPixelFormat::Enum fmt)` · 396–545 | 要求非 interchange；BlackWhite/Indexed 与 Gray2/4/8 分选，indexed 由调用侧准备 palette；555/565、24/32 位、固定点、CMYK、RGB48、浮点及灰度按各最近族取核，三类预乘源走 AlphaDivide；其余空。两方向不假定彼此逐位可逆。 |
| `ScanOpFunc GetOp_Copy(MilPixelFormat::Enum fmt)` · 563–628 | 明列格式按 1/4/8/16/24/32/48/64/128 位选择；不按通用位宽推断支持，Indexed2/Gray2/Gray4 等未列格式走空；indexed 正常复制要求目的/来源调色板相同，由调用侧保证。 |

原调用回连：`scanpipelinebuilder.cpp:503,532` 将两方向转换挂入管线；`core/sw/swlib/scanpipelinerender.cpp:191,236` 调用直接混合选择。F052:209–219 三个宏只绑定类型化局部指针；228–339 的外部核声明不计定义（291–292 回连 Q27），345–356 六条声明只配对 F051。F051 PCH 与 F052 声明/指针宏分别记一支持片。

**托管比对与待证（Q28-NE01）：** `Core/Direct3D9SoftwareScanPipeline.cs:3–33,55–77` 传目标格式、请求及扫描坐标/像素数，通过已激活 `Run` 回调借写目标数组；其委托不直接携带原操作的 Src1/Src2/OSD，未证明相同的 alias、跳写和 owned 回收。它也不是 interchange 或按 CPU 选核的表；`Abi/BitmapFormatConverter.cs:69–95` 的 WIC 委托、或硬件 capability 字段，不证明软件派发。C6 仍 NeedsEvidence：待证真实调用、NULL 选择的处理、格式/抖动/CPU 分支、缓冲和架构绑定。

局部合计 **8 个独立定义（F051 6 个自由函数；F052 2 个成员）、2 方法类、3 布局、2 支持片、0 标记**。正式组及父门不勾；后继按动态索引。
