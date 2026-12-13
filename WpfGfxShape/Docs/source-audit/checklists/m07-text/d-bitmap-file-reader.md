# M07 D-bitmap：CFileReader 整类

<a id="cfilereader"></a>

[原组](checklist-001.md#d-bitmap-task) · [定义索引与 D1–D3](methods-d-bitmap.md) · [物理账](../../inventory/m07-text/files-001.md#L18)。实读原 `core/glyph/BitmapDbgIO.cpp:25–79`（F004）、`BitmapDbgIO.h:30–70`（F005），并沿[已审 CBitmapReader](methods-d-bitmap.md#cbitmapreader)回连 `Init`、`Clean` 与析构。所有定义仅在 `BITMAP_IO` 已定义时存在；F005:55–56,68–69 四条配对声明去重。定义续用物理顺序保留的编号。

| 键 / 完整签名 | 合同 |
| --- | --- |
| F004:M001 `CFileReader::CFileReader()` | 29–34：空视图、空映射、零大小；不获取文件。 |
| F004:M002 `bool CFileReader::Init(char const* path)` | 36–56：先清旧状态，再按 ANSI 路径只读共享打开现有文件；开失败立即 `false`，旧视图不保留。临时文件句柄在辅助调用正常返回后关闭，即使映射失败；不检查关闭结果。 |
| F004:M003 `__forceinline bool CFileReader::InitByHandle(void* hFile)` | 58–69：借用句柄，记 `GetFileSize` 的低位返回，不检查错误或高位；创建只读映射并映射全视图。建映射失败时大小已写入；建视图失败时映射留给后续清理。不把 `false` 等同于零大小/零资源。 |
| F004:M004 `void CFileReader::Clean()` | 71–79：有视图则解映射，有映射则关句柄，顺序如此并将三字段清零；不检查 API 返回。是存活对象上的资源清理，不等于结束/重启对象寿命。 |
| F005:M001 `CFileReader::~CFileReader()` | 57：委托 `Clean`；读者包装类显式调用该析构，再初始化或自动成员析构涉及对象寿命，不能以字段清零视作安全（D3）。 |
| F005:M002 `void* CFileReader::GetData()` | 59：返回借用的视图地址或空；可变指针并不授予写权限，实际为 `PAGE_READONLY`/`FILE_MAP_READ`，与头部可写注释不一致。 |
| F005:M003 `unsigned CFileReader::GetSize()` | 60：返回缓存低位值，不重查文件；失败后值不充当成功标志。 |

候选根 `WpfGfxShape/Code/WpfGfxShape` 实查 `CFileReader|CFileWriter|CBitmapWriter|BitmapDbgIO` 无匹配；原侧 `CBitmapReader → CFileReader` 已定位，异名调试消费仍未排除。D1–D3 不升格：按实际配置和消费补查同生命周期、大小及失败合同；未来判据区分打开失败、映射失败、视图失败、成功后借用失效与外层显式析构。不执行，不判候选缺失或等价。净增 7 个定义键与静态 Reviewed；未动正式门。
