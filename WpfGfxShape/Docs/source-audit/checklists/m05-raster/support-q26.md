# M05 Q26：颜色与位图布局

[组门](checklist-002.md#L17) · [类进度](class-progress.md)。F048=`common/scanop/colorutils.h`，四格 NotRun，Stage3GlobalLocked。

<a id="q26-closeout"></a>
## B01 · 两个布局类型与物理支持

- `ColorPalette`（F048:6–11）为标志、有效条目数和 ARGB 尾部数组描述；`Entries[1]` 是物理声明，不推定可读范围为一项或无限。`scanoperation.h:15,203` 前置并由 OSDPalette 借用，`soconvert.cpp:81,148,187,227` 经该数据入口读取，转换实现归原组。
- `BitmapData`（F048:13–22）包含宽、高、带符号 stride、MIL 格式、首行地址和指针宽 `Reserved`，布局本身不取得像素所有权。WpfGfx 根按 `\bBitmapData\b` 搜索仅见该定义；消费者/ABI 未证，不判死代码。

F048 实读 :1–24 全文，仅布局无显式方法、别的颜色工具、宏或预处理条件。`scanop.h:6` 引 F048；外部类型及消费者不重计。**Q26-NE01**：候选沿既读 `Abi/SoftwareBitmap.cs` 及格式转换链继续核索引色、行方向和缓冲寿命；不要求同形结构或臆测打包。局部 **0 定义、0 方法类、2 布局、1 支持片**。正式门未勾，不阻塞 Q27。
