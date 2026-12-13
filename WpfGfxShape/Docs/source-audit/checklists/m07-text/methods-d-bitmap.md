# M07 / D-bitmap · 字形调试 BMP 共享证据账

<a id="cbitmapreader"></a>

[组任务](checklist-001.md#d-bitmap-task) · [模块权威账](index.md#next-d-bitmap) · [物理文件](../../inventory/m07-text/files-001.md#L18) · [原队列](../../plans/m07-text/queue-001.md#L17) · [候选 C3](../../plans/m07-text/mapping.md#L13)。本批仅交付 `CBitmapReader`；本页兼方法清单、review 与待证账。勾选仅表示原本体静态 Reviewed。

## 共同前提

- **分支。** 原根 `src/Microsoft.DotNet.Wpf/src/WpfGfx/core/glyph/`。F004 `BitmapDbgIO.cpp:25–27,315` 先包含 `precomp.h`，再以 `#ifdef BITMAP_IO` 包裹实现；F005 `BitmapDbgIO.h:30–31,214` 只有注释中的定义示意和同名条件，未定义时两处均没有本类定义。`precomp.h:20` 包含 F005；`glyph.vcxproj:3–31,33–35,42–60` 声明 Win32/x64/arm64 Debug/Release、静态库、PCH 和小写拼写的 F004 编译项，不是第二个物理文件。`eng/WpfArcadeSdk/Sdk/Sdk.props:55` 指向 `Wpf.Cpp.props`；后者 202–215 的通用和架构定义保留继承值，未直接加入 `BITMAP_IO`。仓库文本搜索 `\bBITMAP_IO\b` 未见生效的本地定义；只在宏已定义的假设下说明源码语义，不推定实际配置或产物（D1）。
- **布局与数值。** 对正常、完整、尺寸为正且中间值可表示的 BMP：文件头后接信息头；像素以 `bfOffBits` 为基址，行距以 `UINT` 计算为 `4 * ((bitsPerRow + 31) / 32)` 字节。例：宽 3 的 24 bpp 行距为 12 字节，宽 9 的 1 bpp 行距为 4 字节。`GetRow` 按存储行寻址，不将正高度 BMP 的自底向上顺序转换为逻辑自顶向下。布局依赖 Windows `BITMAPFILEHEADER`、`BITMAPINFOHEADER`、`RGBQUAD` 和 MSVC 对 `'MB'` 的解释；不把源码推导当作目标 ABI 或外部消费已验证（D2）。
- **借用与失败。** 只在 `Init` 成功后使用大小、格式和像素接口；行/像素坐标由调用者限定在正常尺寸内。`m_file` 持有映射，F004:38,60–78 使用 `PAGE_READONLY`/`FILE_MAP_READ`，重初始化先清旧映射；仅据这几行核实调用边，不审 `CFileReader` 本体。`BYTE*` 不授予写权限，也不复制或延长映射寿命；失败后不保证仍有有效图像，旧借用不得跨重初始化或销毁。F005:48–49 的可写描述与该可见映射访问模式不一致（D3）。

## 逐签名记录

以下各签名共同适用 `BITMAP_IO` 已定义分支。未检出本组既有方法键；按各物理文件中显式定义出现顺序编号，保留前序类位置但不为未审类建审查项。F005:137–138,148 仅配对声明，归 F004；不重复计数。

**F004 · 类外定义**

- [x] F004:M008 `CBitmapReader::CBitmapReader()`（128–130）：空函数体；按成员规则构造 `m_file`，不初始化本类的头指针、像素地址、格式、行距或调色板。构造不等于可读（D3）。
- [x] F004:M009 `bool CBitmapReader::Init(char const* path)`（132–180）：文件映射失败、空地址、文件头不足、标记错误/声明大小大于文件、像素起点早于固定信息头末端、格式不符时返回 `false`。接受单平面、未压缩的 24 bpp 或 1 bpp；按位数计算行距，按 `biSize` 得到调色板起点，默认黑白两色，再用可见表项覆盖至多两色。固定头顺序和格式检查不等同于验证完整像素区间或全部算术边界；只为普通尺寸记下合同（D2/D3）。
- [x] F004:M010 `COLORREF CBitmapReader::GetPixel(UINT x, UINT y)`（182–200）：先借用存储行；24 bpp 从三个 BGR 字节构造 `RGB`，1 bpp 以最高位为首像素取位，再查缓存两色表。分支末尾的 `0` 不构成初始化或坐标检查；无出参所有权转移（D2/D3）。

**F005 · 类内定义**

- [x] F005:M007 `CBitmapReader::~CBitmapReader()`（139）：先调用 `Clean()`；退出析构体时还有普通成员析构序列，需与显式成员析构区别记录，不能视为空析构或认定已证一次释放（D3）。
- [x] F005:M008 `UINT CBitmapReader::GetWidth() const`（141）：直接读取信息头的有符号宽度并按 `UINT` 返回；不校验或归一化（D2/D3）。
- [x] F005:M009 `UINT CBitmapReader::GetHeight() const`（142）：直接读取有符号高度并转为 `UINT`，不取绝对值，不转换行方向；不为负高度建立正常消费合同（D2/D3）。
- [x] F005:M010 `BitmapFormat CBitmapReader::GetFormat() const`（143）：返回 `Init` 缓存的枚举，不重新读头或检查初始化状态（D2/D3）。
- [x] F005:M011 `BYTE* CBitmapReader::GetData()`（145）：返回像素区基址的非拥有借用，签名的可变类型不改变映射权限（D3）。
- [x] F005:M012 `UINT CBitmapReader::GetPitch()`（146）：直接返回缓存的四字节对齐行距，不重算或检查（D2）。
- [x] F005:M013 `BYTE* CBitmapReader::GetRow(UINT y)`（147）：返回 `m_pData + y*m_pitch`，不裁剪坐标或反转行号；与像素基址同寿命（D2/D3）。
- [x] F005:M014 `void CBitmapReader::Clean()`（162，private）：显式调用 `m_file.~CFileReader()`，不是调用成员的 `Clean`；自身未重置外层借用字段。与 F005:M007 共享析构待证，不把映射字段清零等同于成员对象依然存活（D3）。

## 待证及未审范围

| 键（唯一 owner：M07 D-bitmap） | 静态边界、影响及下一取证动作 |
|---|---|
| D1 · 配置、原消费与候选映射 / NeedsEvidence | `src` 内检索 `BITMAP_IO`、`CBitmapReader`、`CBitmapWriter`、`BitmapDbgIO`，命中两文件及项目/PCH，未定位类调用者。候选根 `WpfGfxShape/Code/WpfGfxShape` 检索 `BitmapDbgIO\|CBitmapReader\|CBitmapWriter\|BITMAP_IO\|BITMAPFILEHEADER\|BMPSignature` 无命中；未证明不存在异名或外部调试入口。原边仅落到 `Init → CFileReader` 和 `GetPixel → GetRow` 等本地边，候选无已证调用边。后续由本组回连实际 PCH/编译定义和调试消费入口，再按调用及输出语义确认候选或排除依据；不判 NotImplemented 或 Equivalent。 |
| D2 · BMP 布局与数值 / NeedsEvidence | 正常 1/24 bpp 的源码布局已核；SDK 结构打包、`'MB'` 目标解释、尺寸与行范围的上游约束、行顺序及候选格式未闭合。后续按有效目标资料和消费边对照头大小/偏移、行距、方向、BGR 与 1 bpp 位序；例值只作静态判据。 |
| D3 · 映射借用与销毁 / NeedsEvidence | 只读映射、失效点和显式成员析构已记。后续静态核实调用者是否在成功后才访问、借用是否在重初始化/销毁前结束，以及显式成员析构与自动析构的完整所有权合同；不认定失败后保留图像、可写或单次清理已经验收。 |

<a id="file-reader-methods"></a>

## CFileReader 已交付签名

- [x] F004:M001 `CFileReader::CFileReader()` · 29–34，[初态](d-bitmap-file-reader.md#cfilereader)。
- [x] F004:M002 `bool CFileReader::Init(char const* path)` · 36–56，[打开及临时句柄](d-bitmap-file-reader.md#cfilereader)。
- [x] F004:M003 `__forceinline bool CFileReader::InitByHandle(void* hFile)` · 58–69，[只读视图及失败](d-bitmap-file-reader.md#cfilereader)。
- [x] F004:M004 `void CFileReader::Clean()` · 71–79，[清理](d-bitmap-file-reader.md#cfilereader)。
- [x] F005:M001 `CFileReader::~CFileReader()` · 57，[析构](d-bitmap-file-reader.md#cfilereader)。
- [x] F005:M002 `void* CFileReader::GetData()` · 59，[借用](d-bitmap-file-reader.md#cfilereader)。
- [x] F005:M003 `unsigned CFileReader::GetSize()` · 60，[缓存大小](d-bitmap-file-reader.md#cfilereader)。

<a id="file-writer-methods"></a>

## CFileWriter 已交付签名

- [x] F004:M005 `CFileWriter::CFileWriter()` · 81–87，[初态](d-bitmap-file-writer.md#cfilewriter)。
- [x] F004:M006 `bool CFileWriter::Init(char const* path, unsigned size)` · 89–113，[覆盖与映射](d-bitmap-file-writer.md#cfilewriter)。
- [x] F004:M007 `void CFileWriter::Clean()` · 115–126，[句柄及清理](d-bitmap-file-writer.md#cfilewriter)。
- [x] F005:M004 `CFileWriter::~CFileWriter()` · 94，[析构](d-bitmap-file-writer.md#cfilewriter)。
- [x] F005:M005 `char* CFileWriter::GetData()` · 96，[借用](d-bitmap-file-writer.md#cfilewriter)。
- [x] F005:M006 `unsigned CFileWriter::GetSize()` · 97，[缓存大小](d-bitmap-file-writer.md#cfilewriter)。

<a id="bitmap-writer-methods"></a>

## CBitmapWriter 已交付签名

以下定义均回连[逐签名证据](d-bitmap-bitmap-writer.md#cbitmapwriter)；仅适用 `BITMAP_IO` 已定义分支。

- [x] F004:M011 `CBitmapWriter::CBitmapWriter()` · 202–204。
- [x] F004:M012 `bool CBitmapWriter::Init(char const* path, BitmapFormat format, UINT width, UINT height)` · 206–269。
- [x] F004:M013 `COLORREF CBitmapWriter::GetPixel(UINT x, UINT y)` · 271–289。
- [x] F004:M014 `void CBitmapWriter::SetPixel(UINT x, UINT y, COLORREF c)` · 291–313。
- [x] F005:M015 `CBitmapWriter::~CBitmapWriter()` · 187。
- [x] F005:M016 `UINT CBitmapWriter::GetWidth() const` · 189。
- [x] F005:M017 `UINT CBitmapWriter::GetHeight() const` · 190。
- [x] F005:M018 `BitmapFormat CBitmapWriter::GetFormat() const` · 191。
- [x] F005:M019 `BYTE* CBitmapWriter::GetData()` · 193。
- [x] F005:M020 `UINT CBitmapWriter::GetPitch()` · 194。
- [x] F005:M021 `BYTE* CBitmapWriter::GetRow(UINT y)` · 195。
- [x] F005:M022 `void CBitmapWriter::Clean()` · 211。

四类均已展开；F005:109–113 的 `BitmapFormat` 为非方法类型。[组范围静态对账](d-bitmap-group-reconciliation.md#d-bitmap-reconciliation)已交付；有效配置、映射和 D1–D3 验收仍待证，不将条件文件计为零方法。正式门不动，四格 NotRun，Stage3GlobalLocked。
