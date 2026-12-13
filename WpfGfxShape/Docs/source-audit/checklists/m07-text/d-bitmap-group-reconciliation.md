# M07 D-bitmap：组范围静态对账

<a id="d-bitmap-reconciliation"></a>

[物理路径 F004/F005](../../inventory/m07-text/files-001.md#L18) ↔ [原队列 D-bitmap](../../plans/m07-text/queue-001.md#L17) ↔ [组页](checklist-001.md#d-bitmap-task) ↔ [签名及待证账](methods-d-bitmap.md) ↔ [模块账](index.md#next-d-bitmap)。按两文件的条件体复核，不重审已交付方法。

| 已交付职责 | F004 `BitmapDbgIO.cpp` | F005 `BitmapDbgIO.h` |
|---|---|---|
| [`CFileReader`](d-bitmap-file-reader.md#cfilereader) | M001–M004，29–79 | M001–M003，52–70 类体 |
| [`CFileWriter`](d-bitmap-file-writer.md#cfilewriter) | M005–M007，81–126 | M004–M006，89–107 类体 |
| [`CBitmapReader`](methods-d-bitmap.md#cbitmapreader) | M008–M010，128–200 | M007–M014，134–163 类体 |
| [`CBitmapWriter`](d-bitmap-bitmap-writer.md#cbitmapwriter) | M011–M014，202–313 | M015–M022，182–212 类体 |

F004:27–315 和 F005:31–214 各只有 `BITMAP_IO` 有定义分支；未定义无替代体。F005 十四条配对声明不另计，`BitmapFormat`（109–113）、字段及隐式成员无独立显式定义键。F004:58 的 `__forceinline` 是成员定义，不是额外自由函数。四类显式定义 14＋22，独立自由定义、实际未展开类/定义及重复键差集均为零；不称有效编译分母已证。

**支持。** F004:25 消费 `precomp.h`；F013:20 声明包含 F005，F007:57 声明 `bitmapdbgio.cpp`；大小写差异没有第二物理文件。[A-build/A-pch 支持账](support-a-build-pch.md)保留原 owner。可见条件体内读/写映射由 Win32 API 提供，头与色表使用 SDK 布局；枚举由两个图片包装类消费。宏在 F005:30 仅为注释；[已有配置排查](methods-d-bitmap.md#共同前提)不排除继承/外部宏，不推有效 PCH、ABI 或目标产物。

**候选及验收差集。** 原 `src/Microsoft.DotNet.Wpf/src/WpfGfx` 实查 `\b(BITMAP_IO|CFileReader|CFileWriter|CBitmapReader|CBitmapWriter|BitmapDbgIO)\b`：返回两定义文件、项目和 PCH；头文件单文件命中显示截断，配合头正文核对，未定位组外同名消费，不排除异名/外部路径。候选 [C3](../../plans/m07-text/mapping.md#L13)沿用[读侧](d-bitmap-file-reader.md#cfilereader)及[含 BMP 编码器的写侧搜索](d-bitmap-bitmap-writer.md#cbitmapwriter)，无候选生产边；不判缺实现、等价或 CandidateOnly。D1 仍取有效宏、生产入口/候选边；D2 仍取布局、尺寸范围和格式合同（读侧仅拒绝声明大小大于映射文件，不要求相等，也不验证完整像素域）；D3 仍取读写借用、失败、副作用及显式和自动析构合同。均保留原组 owner。

可结转本地定义覆盖、支持/候选边界和物理对账；定义和 Reviewed 净增 0。本批不勾正式组门，不作静态交付处置决定或运行验收。四格 NotRun，Stage3GlobalLocked。
