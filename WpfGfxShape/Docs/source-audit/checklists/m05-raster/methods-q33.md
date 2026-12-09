# M05 Q33：SSE2 混合入口及对齐

[组门](checklist-002.md#L52) · [类进度](class-progress.md)。F059=`common/scanop/soblend_sse2.cpp`。四格 NotRun，Stage3GlobalLocked；静态比较不等同实际 SIMD 绑定。

<a id="q33-closeout"></a>
## B01 · 架构门与标量回连

| F059 定义 | 正常合同与条件 |
|---|---|
| `VOID FASTCALL SrcOver_128bppPABGR_128bppPABGR_SSE2(const PipelineParams *pPP, const ScanOpParams *pSOP)` · 35–108 | `_X86_`：目标不对齐时用非对齐读写；目标对齐但任一输入不齐时用非对齐读和对齐写；三者均对齐时用对齐读写。逐像素广播源 alpha，算 `Src + (Dst−Dst*A)`；始终写，不做透明跳过。Q32 标量先计算 `1−A` 再乘，不推定舍入逐位相同。非 x86 同签名空体。 |
| `void SrcOverAL_32bppPARGB_32bppPARGB_SSE2_4Pixel(const ARGB *pSrc, const ARGB *pDestIn, ARGB *pDestOut, UINT ui4PixelGroups)` · 122–299 | 仅 `_X86_`；四个源字全零时整组跳写，全不透明整组直写；混合组展宽、用 `255−A` 乘与折返取整，压回并饱和加源。混合组内零源像素也写 DestIn 值，与逐像素标量跳写有可观察区别（分离目标时尤其要核）。对齐用 16 字节搬运，未对齐拆为四个字。 |
| `void FASTCALL SrcOverAL_32bppPARGB_32bppPARGB_SSE2(const PipelineParams *pPP, const ScanOpParams *pSOP)` · 311–404 | `_X86_`：不到 4 像素直走 Q32 标量；至少 12 像素且目标未对齐时，用标量处理到 16 字节边界；中段按四像素组，最后余 1–3 个再按正确偏移走标量。非 x86 同签名空体，并非 fallback。 |

F051:161–172,196–208 有 `HasSSE2()` 选择；F052:305,324 是配对声明。F059:16–22 的 PCH/架构包含与 `_X86_` 条件记 1 支持片；ARM64 NEON 头的存在不证明该文件有 NEON 体，也不由空体推断 x64 实际会选到。**局部合计 3 个独立自由函数定义、0 方法类、1 支持片、0 布局/标记。**

**托管比对（Q33-NE01）：** `Core/Direct3D9SoftwareImageRenderer.Float.cs:74–116` 的浮点候选先处理覆盖/采样/效果，再用 `Vector4` 对同一目标 Span 做 `Src + Dst*(1−A)`；零覆盖在混合前跳过，不等于原浮点核的写入逻辑。`Core/Direct3D9HardwareCapabilities.cs:135` 的 `Sse2.IsSupported` 是能力字段，不能当作这两路软件扫描核的派发证据。真实架构绑定、分组透明写回、对齐与尾部、浮点舍入仍待证；正式门不动。
