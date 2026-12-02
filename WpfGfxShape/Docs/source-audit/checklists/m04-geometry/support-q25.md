# M04/Q25：PCH 生产与包含边

[任务](checklist-002.md#L22) · [队列](../../plans/m04-geometry/queue-001.md#L35) · [清册](../../inventory/m04-geometry/files-001.md#L51)

<a id="q25-closeout"></a>

- F040 `precomp.cpp`:1–6 全文，唯一非注释项是 `#include <precomp.hpp>`。没有本地方法或独立宏体。
- F041 `precomp.hpp`:1–43 全文，本地只有 :28 优化 pragma 与 :30/33/37/39 四条 include，按 `wpfsdl.h` → `std.h` → `common\common.h` → `geometry.h` 的顺序；未见本地可执行定义、宏定义或配置分支。传递内容归各物理 owner，不复制方法数。
- [Q18](support-q18.md#q18-closeout) 的项目文本显示普通编译项 `Use`、F040 `Create`、PCH 名 `precomp.hpp`，声明组合为 Debug/Release × Win32/x64/arm64。[Q17](support-q17.md#q17-closeout) 下游聚合定义归原组，M11 基础类型和 Q33 源项不在这里交付。

**Q25-NE01**：上述只证明编译输入意图；尖括号头、基础 include 搜索路径、实际宏快照和优化设置需按具体配置确认。未产生或核验 PCH/对象/库，不认定候选或 ABI 等价。零本地定义，类与 Reviewed 不增。正式门不勾，四格 NotRun，Stage3GlobalLocked。
