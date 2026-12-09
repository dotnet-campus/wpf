# M05 Q38：格式量化与输出推进

[组门](checklist-002.md#L77) · [类进度](class-progress.md)。F065=`common/scanop/soquantize.cpp`。四格 NotRun，Stage3GlobalLocked。

<a id="q38-closeout"></a>
## B01 · 截断、舍入及边界

11 个扫描核均为 `VOID FASTCALL Name(const PipelineParams *pPP, const ScanOpParams *pSOP)`，使用 Src1、Dest 与像素数；通常非预乘，已知不透明可复用。没有 HRESULT 或位置抖动。

| F065 定义 | 原文本输出 |
|---|---|
| 57 `Quantize_32bppARGB_555`；78 `Quantize_32bppARGB_565` | 逐色取高位而非四舍五入；丢 alpha，565 绿色保留 6 位，555 保留 5 位。Q36 无抖动时调用。 |
| 99 `Quantize_32bppARGB_1555` | RGB 各高 5 位，alpha≥128 设置最高位；Q28 1555 注释不视为活分派。 |
| 124 `Quantize_32bppARGB_24`；146 `Quantize_32bppARGB_24BGR` | 丢 alpha，分别按 B/G/R 与 R/G/B 写三个连续字节。 |
| 168 `Quantize_32bppARGB_32RGB` | 保留 RGB，OR 全 alpha 掩码，不是无写 NOP。F052:260 和 F051:298 均写作 `Quantize_32bppARGB_32RGB`。 |
| 185 `Quantize_64bppARGB_48` | 按 B/G/R 取 `GpCC64` 的 16 位分量写三个 `INT16` 槽，丢 alpha。 |
| 208 `Quantize_64bppARGB_16bppGray` | Q27 权重按 G/B/R 求和并直接转 `UINT16`；没有显式 GpRound、饱和或乘 alpha。 |
| 256 `Quantize_128bppABGR_128RGB` | 保留浮点 RGB，alpha 槽写 1。 |
| 301 `Quantize_128bppABGR_32bppRGB101010` | 乘 1023、`GpRound`、夹入 10 位再排 B/G/R；最高两位固定 3，不由源 alpha 决定。 |
| 339 `Quantize_64bppARGB_32bppCMYK` | 有近似实现；RGB 分别乘 alpha，再按 `SRGB_ONE²` 夹紧/缩放、取反，K=0。循环末尾实为 `*pDest += 4`，改的是首字节而非指针；多个像素仍写同一四字节目的槽。记录静态差异，不改源码。 |
| 237 `MIL_FORCEINLINE UINT16 Saturate16bpc(INT i)`；274 `inline INT Saturate10Bit(INT x)`；287 `inline INT Saturate3Bit(INT x)` | 分别夹到有符号 SRGB 范围后转无符号、[0,1023]、[0,3]。F065 只见 10 位 helper 被消费，仍计三个明确的函数体。 |

F051:288–338,344–370 回连目的选择；F052:255–265 的转发声明配对本组，不增定义。F065 PCH、Q27 权重、`CLAMP_SCALE` 表达式宏与 Q39 固定点常量合记一支持片；宏不是第四个 helper。**合计 14 独立自由函数定义、0 类、1 支持片。**

**Q38-NE01：** `Abi/BitmapFormatConverter.cs:69–95` 只证明 WIC 委托；未证明原截断/取整、CMYK 写推进或正常逐像素字节。保留问题为待证，不勾正式门。
