# M05 Q36：555/565 抖动与包含实例

[组门](checklist-002.md#L67) · [类进度](class-progress.md)。F062=`sodither.cpp`，F063=`sodither.inc`，均在 `common/scanop`。四格 NotRun，Stage3GlobalLocked。

<a id="q36-closeout"></a>
## B01 · 状态、输出与物理归属

以下均为 `VOID FASTCALL Name(const PipelineParams *pPP, const ScanOpParams *pSOP)`。三种输入角色勿混用：二元转换只读 Src1，标量混合读 Src2 作背景，MMX 混合则原地读写 Dest，不用 Src2。

| 独立定义 | 静态合同 |
|---|---|
| F062:100–140 `Dither_32bppARGB_565`；144–183 `Dither_32bppARGB_555` | 关闭开关走各自 Quantize 并返回；开启取 `(x&3,y&3)` 的 4×4 相位，逐像素推进，用 5/6 位饱和表打包（555 三色均 5 位；565 绿为 6 位）。 |
| F062:186–262 `SrcOverAL_32bppPARGB_565`；265–341 `SrcOverAL_32bppPARGB_555` | alpha 0 不写，255 不读背景，中间值按各格式扩展 DestIn 后缩放并加预乘源，再抖动饱和打包。即使跳写仍推进相位。两体始终选带偏置表，不读 `m_fDither16bpp`。 |
| F062:346 → F063:58–489 `SrcOverAL_32bppPARGB_555_MMX`；F062:353 → 同体 `SrcOverAL_32bppPARGB_565_MMX` | `_X86_`：目标前缀处理至 8 字节对齐，四不透明像素走成组路径，其他走双像素/单像素，最后清 MMX 状态。直接取每行重复的抖动表，不读开关；单像素/纯透明对有跳写，双像素混合分支可成对重写，不把逐像素写集合等同标量。`NO_PREMULTIPLIED_ALPHA` 有条件算术，实际配置未证。 |
| F062:346 → F063:493–644 `Dither_32bppARGB_555_MMX`；F062:353 → 同体 `Dither_32bppARGB_565_MMX` | `_X86_`：依开关选零表或各自重复矩阵，饱和字节加偏置再掩码打包；四像素主循环与 0–3 像素尾部，退出 `emms`。MMX 四个签名在非 x86 的源码体为空，不据此判实际选中。 |

F051:148–156,274–286 按格式与 MMX 能力选核；F052:271–274,316–321 为声明。F062:32–96 产出饱和/相位表；F063:24–53,646 管理警告和 555/565 名称/布局，消费 F062 数据。**两次包含各产 2 个有独立名称的定义，归 F062 实例点；F063 的两个模板体回链，不另加 2，不是无方法体的纯支持片。合计 8 自由函数定义、0 方法类、2 支持片（F062 表/PCH；F063 包含合同）。**

**Q36-NE01：** `Abi/BitmapFormatConverter.cs:69–95` 的 WIC 初始化 dither 参数为 0；`Core/Direct3D9RenderState.cs:34` 是硬件状态，不是软件抖动实现。位置相位、开关、逐位饱和及 MMX 的原地背景/写回、实际编译配置待证；正式门不动。
