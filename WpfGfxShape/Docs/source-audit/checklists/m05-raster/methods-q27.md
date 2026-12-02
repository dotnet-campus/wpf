# M05 Q27：半色调组的灰度、位搬运及 Gamma 输出

[组门](checklist-002.md#L22) · [类进度](class-progress.md)。F049=`common/scanop/halftone.cpp`，F050=`common/scanop/halftone.h`。文件描述中的 `CHalftone` 不是本组实有类型。正常兼容性静态核查；四格 NotRun，Stage3GlobalLocked。

<a id="q27-closeout"></a>
## B01 · 参数、选择及输出

五个灰度及两个 Gamma 核均为 `void FASTCALL Name(const PipelineParams *pPP, const ScanOpParams *pSOP)`，从 `m_uiCount` 取得像素数，从 `m_pvSrc1/m_pvDest` 借用缓冲，不读取屏幕坐标、调色板或操作专用状态，无独立失败返回。F049 的系数初值以实际代码为准：R 0.299、G 0.587、B 0.114；不能将循环附近的 BT.709 注释当作实现。

| 定义（均在 F049） | 选择与正常输出合同 |
|---|---|
| `VOID ReadUnalignedScanline(BYTE* dst, const BYTE* src, UINT totalBits, UINT startBit)` · 41–97 | F044:1449–1470 的读锁按行对齐；`startBit` 为 1–7，整字节从相邻字节拼接；尾段仅跨界时取下一源字节，掩码保留目标未覆盖低位。 |
| `VOID WriteUnalignedScanline(BYTE* dst, const BYTE* src, UINT totalBits, UINT startBit)` · 119–184 | F044:1515–1538 的写回按两侧步幅逐行；单字节走独立掩码，跨字节分别处理首段、整字节和尾段，目标范围外位保留。两函数的 `DBG_ANALYSIS` 局部变量和断言不是另一定义。 |
| `Convert_32bppARGB_8Gray` · 199–226 | F051:269–272 目标 Gray8bpp 选用；对加权 RGB 作 `GpRound` 后存一字节，忽略 alpha。 |
| `Convert_32bppARGB_Grayscale` · 238–271 | `scanpipelinebuilder.cpp:425–431` 显式挂接；同一取整结果写 B/G/R，原样保留 alpha，无去预乘或重预乘。 |
| `Convert_4Gray_32bppARGB` · 284–324 | F051:432–435 源 Gray4bpp；高半字节先、乘 17；奇数像素不消费末字节的低半字节，输出 alpha 为 255。 |
| `Convert_2Gray_32bppARGB` · 338–373 | F051:427–430 源 Gray2bpp；每字节从最高两位起、乘 85，最多取四个且受剩余像素数限制，输出 alpha 为 255。 |
| `Convert_8Gray_32bppARGB` · 392–418 | F051:447–450 源 Gray8bpp；字节复制到 B/G/R，输出 alpha 为 255。上述 Gray 格式不与 Indexed 选择合并。 |
| `GammaConvert_128bppABGR_32bppARGB` · 433–463 | `scanpipelinebuilder.cpp:383–388` 浮点 interchange 转 BGRA32；RGB 逐通道调用 scRGB→sRGB 字节转换，alpha 单独线性乘 255、取整及饱和，无预乘。 |
| `GammaConvert_32bppARGB_128bppABGR` · 479–509 | `scanpipelinebuilder.cpp:341–350` BGRA32 转浮点 interchange；RGB 分别取 `GammaLUT_sRGB_to_scRGB` 后除以 255，alpha 只线性归一化。 |

支持两片：F049 PCH 与 17–19 的三项共享浮点系数合记一片（`sogammaconvert.cpp`、`soquantize.cpp` 有 extern 消费）；F050 七条声明一片，仅配对 F049，不增加定义；两条 Gamma 声明在 F052:291–292，只回连本组。相邻 MMX 抖动分支、调色板和其他转换不计入此组。

**托管比对与待证（Q27-NE01）：** `Abi/BitmapFormatConverter.cs:69–95` 委托 WIC，初始化的 dither 参数为 0；未见其选择表或位级/取整实现，不能据此等同原 Gray 和锁路径。`Core/Direct3D9SoftwareRenderTargetSurface.cs:1069–1103` 有单色 scRGB→sRGB 候选：RGB 和 alpha 分开处理；启用 `premultiply` 时额外乘 alpha，和本组核不同；即使不启用也未证明逐像素入口、反向 LUT、舍入和尾部一致。C12 仍 NeedsEvidence：待核双向调用、位序及边界、逐字节输出和配置绑定；不判缺实现。

局部合计 **9 个独立自由函数定义（F049 9、F050 0）、0 方法类、2 支持片、0 布局/标记**。本组有限审查结束，正式组及父门不勾；后继以动态索引为准。
