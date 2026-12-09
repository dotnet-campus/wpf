# M05 Q37：高精度 Gamma 与灰度扫描

[组门](checklist-002.md#L72) · [类进度](class-progress.md)。F064=`common/scanop/sogammaconvert.cpp`。四格 NotRun，Stage3GlobalLocked。

<a id="q37-closeout"></a>
## B01 · 输入、输出和取整

六个自由核均为 `VOID FASTCALL Name(const PipelineParams *pPP, const ScanOpParams *pSOP)`，按像素计数从 Src1 写 Dest，无错误返回；非预乘是前置，乘除 alpha 在 Q31，不在这里补做。

| F064 定义起行 | 实际合同 |
|---|---|
| 53 `GammaConvert_64bppARGB_128bppABGR` | 四个 16 位槽读 R/G/B/A，全部使用 16 位→浮点 helper，连 alpha 也走 LUT，并非 Q27 的 32/128 位线性 alpha。 |
| 78 `GammaConvert_16bppGrayInt_128bppABGR` | 单灰度使用同一 helper，复制 RGB，alpha=1。 |
| 100 `GammaConvert_32bppGrayFloat_128bppABGR` | 灰度已经是浮点，直接复制到 RGB，alpha=1，不夹紧。 |
| 122 `GammaConvert_128bppABGR_16bppGrayInt` | 以 G/B/R 顺序求 Q27 权重和，忽略 alpha，结果走浮点→16 位 helper。 |
| 144 `GammaConvert_128bppABGR_32bppGrayFloat` | 同权重，浮点输出夹到 [0,1]，不走 LUT。 |
| 166 `GammaConvert_128bppABGR_64bppARGB` | 按 R/G/B/A 写连续四个 16 位槽，四分量均走浮点→16 位 helper。 |

`common/shared/pixelformatutils.cpp:699–724,746–796` 是外部 helper：16 位先映射 16.16 查相邻 Gamma 节点并插值后归一化；反向以字节转换给索引提示、找两端，再以 `GpRound` 量化插值，非正（含 NaN）到 0，高端饱和。`scanpipelinebuilder.cpp:366–397` 的线性色彩注释不抹掉实际 helper；F051:357–365,514–532 按整数/浮点 Gray 分派，F052:293–298 配对。Q27 权重 extern、PCH/宏依赖合记一支持片，不重领外部方法。**局部 6 定义、0 类、1 支持片。**

**Q37-NE01：** `Core/Direct3D9SoftwareRenderTargetSurface.cs:1069–1103` 的单色 8 位转换将 alpha 分开，不能覆盖本组高位 LUT/alpha 或灰度输出；`Abi/BitmapFormatConverter.cs:69–95` 的 WIC 委托不暴露底层取整。高位顺序、边界、调用和配置仍待证。
