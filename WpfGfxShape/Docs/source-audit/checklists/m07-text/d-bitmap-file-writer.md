# M07 D-bitmap：CFileWriter 整类

<a id="cfilewriter"></a>

[原组](checklist-001.md#d-bitmap-task) · [签名与 D1–D3](methods-d-bitmap.md)。实读原 `core/glyph/BitmapDbgIO.cpp:81–126`（F004）及 `BitmapDbgIO.h:89–107`（F005）。只在 `BITMAP_IO` 已定义时出现；F005:92–93,106 三条配对声明去重。下一类的消费不算本批。

| 键 / 完整签名 | 静态合同 |
| --- | --- |
| F004:M005 `CFileWriter::CFileWriter()` | 81–87：文件、映射、视图字段与缓存大小清零，不开文件。初始零与开文件失败哨兵不是同值。 |
| F004:M006 `bool CFileWriter::Init(char const* path, unsigned size)` | 89–113：先清旧状态，通过 ANSI 路径以 `CREATE_ALWAYS` 创建或覆盖、读写访问及共享写方式打开，失败哨兵时返回 `false`。再创建以低位 `size` 指定最大大小的读写映射及写视图；大小只在视图成功后写入。后两步失败不在本次回滚句柄；返回 `false` 不保证路径未创建/截断。未校验零大小，未恢复旧文件。 |
| F004:M007 `void CFileWriter::Clean()` | 115–126：先解视图、关映射，再在文件句柄不等于失败哨兵时关文件，最后清零。零也通过文件句柄判断，可对零调用 `CloseHandle`；忽略所有结果，不据此认定持久化、成功关停或所有错误均不可见。 |
| F005:M004 `CFileWriter::~CFileWriter()` | 94：委托 `Clean()`；没有独立的错误返回或显式 flush。 |
| F005:M005 `char* CFileWriter::GetData()` | 96：返回借用的写视图或空，视图不脱离对象独立拥有；借用须在重初始化或销毁前结束。 |
| F005:M006 `unsigned CFileWriter::GetSize()` | 97：返回缓存值，不查询实际文件或证明刷盘。 |

候选沿用 [D1 实查及写侧补充搜索](d-bitmap-file-reader.md#cfilereader)：无同名命中不排除异名写入。原边为 `Init → CreateFileA → CreateFileMapping → MapViewOfFile`，无已证托管写入边。D1–D3 原 owner 不变；未来按有效宏和实际入口区分打开失败、已截断后映射失败、首次清理零句柄及成功写视图的寿命/持久化。净增 6 个定义键和静态 Reviewed；不得把这些判据当运行结果，正式门不动。
