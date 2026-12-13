# M09／T03：targets PCH 文本支持（有限静态）

<a id="t03-pch-support"></a>
[原组](checklist-001.md#t03-task) · [原队列 A／C6](../../plans/m09-targets/queue-001.md#L14) · [T03a／T03b](../../inventory/m09-targets/files-001.md#L18-L19)

- `core/targets/precomp.cpp:1–6` 全文只有许可证、空行与第 6 行的 `<precomp.hpp>` 包含；`core/targets/precomp.hpp:1–39` 全文为注释和包含指令，无本地条件、类、函数或宏定义。`geometry/geometry.h` 同一包含文本出现三次（26、29、31），不据此计定义或断言有效展开次数。两文件本地显式方法定义净增 0；不把传递包含里的声明或定义移入本组。
- `targets.vcxproj:42–58` 的未加局部条件文本声明默认 `Use`、头名 `precomp.hpp` 和目录，`precomp.cpp` 单项 `Create`；项目列出的消费者在 `BaseRT.cpp:23`、`BaseSurfRT.cpp:23`、`ShapeClipperForFEB.cpp:14` 有同名包含点。`precomp.hpp:35` 包含 `targets.h`；`Targets.h:29–33` 文本连接 `BaseRT.h`、`RTLayer.h`、`BaseSurfRT.h` 和 `ShapeClipperForFEB.h`。这些只作文本接缝，不审 T02 定义、生产绑定，也不领取 T06/T07/T05。
- `targets.vcxproj:3–35,59` 列 Debug／Release × Win32／x64／arm64 和导入；未求值导入、宏、有效命令行或包含，未检查或生成实际 PCH／编译产物。不证明配置生效或 C6 等价。

<a id="t03-ne01"></a>
- [ ] `T03-NE01`（owner=M09/T03）：同源版本、目标和配置／架构的可追溯宏、头解析、PCH 生产者和消费者证据仍缺；生产合同及 C6 映射 `NeedsEvidence`。本次只登记 1 个文本支持包／2 个原物理键，方法与 Reviewed 净增 0，T03 和三个子门仍未勾，不占唯一续接。
