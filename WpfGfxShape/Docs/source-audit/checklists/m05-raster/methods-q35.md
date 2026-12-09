# M05 Q35：同格式扫描复制

[组门](checklist-002.md#L62) · [类进度](class-progress.md)。F061=`common/scanop/socopy.cpp`。四格 NotRun，Stage3GlobalLocked。

<a id="q35-closeout"></a>
## B01 · 长度、尾字节和非重叠约束

九个自由函数均为 `VOID FASTCALL Name(const PipelineParams *pPP, const ScanOpParams *pSOP)`。正常输入是长度为 `m_uiCount` 像素的非重叠同格式扫描，从 Src1 写 Dest；不读 Src2、坐标或调色板，不做颜色解释，不以这些核代替 Q27 位偏移搬运。

| F061 定义起行 | 实际复制 |
|---|---|
| 45 `Copy_1` | `GpMemcpy` `(count+7)>>3` 字节；非整字节仍覆盖整个尾字节，不保留目的填充位。 |
| 58 `Copy_4` | `GpMemcpy` `(4*count+4)>>3` 字节；奇数像素也覆盖末字节低半部分。 |
| 71 `Copy_8` | `GpMemcpy` `count` 字节。 |
| 84 `Copy_16` | `GpMemcpy` `2*count` 字节。 |
| 97 `Copy_24` | `GpMemcpy` `3*count` 字节；不交换颜色槽。 |
| 110 `Copy_32` | 顺序复制 `count` 个 ARGB 字，保留所有位，无额外 alpha 处理。 |
| 127 `Copy_48` | `GpMemcpy` `6*count` 字节。 |
| 140 `Copy_64` | 顺序复制 `count` 个 ARGB64 字。 |
| 157 `Copy_128` | `GpMemcpy` `sizeof(MilColorF)*count` 字节，不做浮点算术。 |

F051:563–628 只派发明确列出的格式，并要求 indexed 源/目的调色板相同；没有从位宽推断可选项（例如 Indexed2 未列）。F052:278–286 声明回连 F061；PCH/宏与复制依赖记一支持片。**局部合计 9 个独立自由函数定义、0 方法类、1 支持片、0 布局/标记。**

**托管比对（Q35-NE01）：** `Abi/SoftwareBitmap.cs:284–305` 的 CopyPixels 校验矩形、步幅和容量，取读锁后逐行清零并按有效位数复制。它可从位偏移开始，并将尾部未覆盖位留零，区别于原 1/4bpp 原字节覆盖；矩形锁及 HRESULT 也不是原逐扫描核合同。实际调用、各格式选择、末位和架构绑定待证；不改正式门。
