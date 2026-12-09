# M05 Q32：标量与 MMX 扫描混合

[组门](checklist-002.md#L47) · [类进度](class-progress.md)。F058=`common/scanop/soblend.cpp`。四格 NotRun，Stage3GlobalLocked；这里只比较正常预乘输入及写回合同。

<a id="q32-closeout"></a>
## B01 · 混合、位序及实际写回

十个自由核均为 `VOID FASTCALL Name(const PipelineParams *pPP, const ScanOpParams *pSOP)`；预期正像素数，以 `Src1` 为混合源、通常以 `Src2` 为 DestIn；Dest 与 DestIn 可同址或不重叠，不推广到任意重叠。SrcOverAL 直接在 sRGB 分量算，不等于线性空间混合。“透明跳写”必须按每个核核对。

| F058 定义 | 正常合同 |
|---|---|
| `SrcOverAL_32bppPARGB_32bppPARGB` · 94–179 | 整个源字为 0 跳写，alpha 255 直写；否则按 `255−A` 缩放目的四分量，用整数折返取整再加源，异常颜色造成的 RGB 进位有单独饱和修正。 |
| `SrcOverAL_32bppPARGB_32bppPARGB_MMX` · 181–250 | `_X86_` 用字通道乘/偏置/折返及饱和字节加法，并执行 `emms`；零字跳写、255 直写。非 x86 为同一签名的空体，不是标量 fallback。 |
| `SrcOver_64bppPARGB_64bppPARGB` · 254–303 | A=0 不写，A=`SRGB_ONE` 直写；否则以 `SRGB_ONE−A` 缩放，加 `SRGB_HALF` 后右移 `SRGB_FRACTIONBITS`，加源后转换为 16 位，不套用 Q31 的 65535 规则。 |
| `SrcOver_64bppPARGB_64bppPARGB_MMX` · 307–368 | `_X86_` 用高/低字积及半单位处理后拼接再加源，符号扩展读 alpha，零/全量特判，结尾 `emms`；非 x86 空体。与标量逐位一致性待证；F051:215–228 的派发被 `NEVER` 条件限制。 |
| `SrcOverAL_32bppPARGB_24` · 376–455 | B/G/R 顺序；目标 4 字节对齐且连续四源像素全不透明时成组写 12 字节；尾部走逐像素，alpha 0 跳写。 |
| `SrcOverAL_32bppPARGB_24BGR` · 459–510 | 逐像素 R/G/B 反序读写，无前者成组写；同样 alpha 0 不写，255 直接取源通道。F051:158–175 按目标格式分别选。 |
| `SrcOver_128bppPABGR_128bppPABGR` · 514–546 | 四浮点分量均算 `DestIn*(1−A)+Src` 并写回；没有透明跳写，也没有不透明直拷分支。 |
| `SrcOverAL_VA_32bppPARGB_32bppPARGB` · 552–603 | `Src2` 为每色通道覆盖率而非背景；实际背景从 Dest 读。覆盖字 0 跳写、`0xFFFFFF` 直取颜色，否则 RGB 分别缩放背景后加颜色。 |
| `SrcOver_32bppRGB_32bppPARGB` · 608–624 | 不透明输入，忽略 Src2；逐像素取源并设置高 alpha 位为全 1。 |
| `SrcOver_32bppRGB_32bppRGB` · 628–640 | 不透明同格式，忽略 Src2，直接 `GpMemcpy`；不推定 memmove 合同。 |

F058 的 PCH/类型化指针宏和本地条件依赖合记一支持片。MMX 局部分支及静态常数不另计；555/565 定义留 Q36，SSE2 留 Q33。**局部合计 10 个自由函数定义、0 方法类、1 支持片、0 布局/标记。**

**托管比对（Q32-NE01）：** `Core/Direct3D9SoftwareImageRenderer.cs:344–366` 的非仿射 32 位 span 在采样/效果后，SourceOver 也做每分量 `Src + round(Dst*(255−A)/255)` 并饱和；但直接从输出数组取背景并逐分量写，即使源为零也写回原值。不能据此替代原 API 的分离 DestIn/Out 与跳写、24/64/浮点及矢量覆盖路径或 MMX/SSE2 派发。映射和各配置仍待证；不改正式门。
