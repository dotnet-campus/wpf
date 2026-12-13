# M07 D-bitmap：CBitmapWriter 整类

<a id="cbitmapwriter"></a>

[原组](checklist-001.md#d-bitmap-task) · [签名与 D1–D3](methods-d-bitmap.md) · [映射底座](d-bitmap-file-writer.md#cfilewriter)。实读原 `core/glyph/BitmapDbgIO.cpp:202–315` 和 `BitmapDbgIO.h:182–214`；仅在 `BITMAP_IO` 定义时出现。F005:185–186,196–197 四条配对声明归 F004。正常使用前提是 `Init` 成功，坐标、尺寸及中间值可表示且有效，借用不跨重初始化或销毁。

| 键 / 完整签名 | 静态合同 |
| --- | --- |
| F004:M011 `CBitmapWriter::CBitmapWriter()` | 202–204：函数体为空，成员 `m_file` 正常构造；本体不初始化外层借用或图像元数据。 |
| F004:M012 `bool CBitmapWriter::Init(char const* path, BitmapFormat format, UINT width, UINT height)` | 206–269：先存格式；选 24 bpp 无表或 1 bpp 两色表，其他值返回 `false`（不触发本次文件初始化）。按 `4*((bpp*width+31)/32)` 算行距并合成文件大小；无宽高/溢出校验。底座初始化失败或视图为空返回 `false`，不回滚外层缓存，不保证旧借用或旧文件有效。成功后写入文件头、单平面未压缩信息头、像素偏移；1 bpp 写黑白 RGBQUAD，24 bpp 不写色表。未显式填充像素/行填充，非原子写入；结构打包及 `'MB'` 的目标表示留 D2。 |
| F004:M013 `COLORREF CBitmapWriter::GetPixel(UINT x, UINT y)` | 271–289：先求存储行，24 bpp 读 BGR 三字节，1 bpp 取字节中从最高位起的位并索引缓存两色表；默认返回零不充当坐标或初始化检查。 |
| F004:M014 `void CBitmapWriter::SetPixel(UINT x, UINT y, COLORREF c)` | 291–313：24 bpp 以 BGR 写三字节；1 bpp 以 `c == 0` 清目标位，否则置位，不按亮度阈值、不替换邻位。无裁剪、写入状态或同步。 |
| F005:M015 `CBitmapWriter::~CBitmapWriter()` | 187：先 `Clean`，之后仍有自动成员析构；不把底座字段清零当作成员对象寿命仍有效。 |
| F005:M016 `UINT CBitmapWriter::GetWidth() const` | 189：从映射信息头读宽度并以 `UINT` 返回；不校验初始化或范围。 |
| F005:M017 `UINT CBitmapWriter::GetHeight() const` | 190：同样直读高度，不规范化方向或符号。 |
| F005:M018 `BitmapFormat CBitmapWriter::GetFormat() const` | 191：读缓存；无效格式在失败前也可能写入，不能作为成功标志。 |
| F005:M019 `BYTE* CBitmapWriter::GetData()` | 193：借用像素基址，不拥有映射，不保证失败后可用。 |
| F005:M020 `UINT CBitmapWriter::GetPitch()` | 194：返回缓存的字节行距，不重算。 |
| F005:M021 `BYTE* CBitmapWriter::GetRow(UINT y)` | 195：`m_pData + y*m_pitch`，按物理行，不反转底向上 BMP，不检查索引。 |
| F005:M022 `void CBitmapWriter::Clean()` | 211：显式析构 `m_file`，不重置外层字段；不是调用 `CFileWriter::Clean`。D3 同时记录写侧显式/自动析构接缝。 |

候选根 `WpfGfxShape/Code/WpfGfxShape` 实查 `CBitmapWriter|CFileWriter|BitmapDbgIO|BITMAP_IO|BITMAPFILEHEADER|BitmapEncoder|BmpBitmapEncoder|ImageFormat\.Bmp` 无命中；原写入链 `CBitmapWriter → CFileWriter → Win32 映射` 可见，未定位候选生产边，不排除异名或外部消费。D1–D3 续由原组核实际宏和入口、尺寸与色表/位序、失败后文件副作用及借用/析构。净增 12 定义键和静态 Reviewed；无运行或正式验收结论。
