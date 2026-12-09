# M05 Q42：scanop 预编译头支持

[组门](checklist-002.md#L97) · [类进度](class-progress.md)。`common/scanop` 下 F071=`precomp.cpp:1–6`、F072=`precomp.hpp:1–17` 全读。四格 NotRun，Stage3GlobalLocked。

<a id="q42-closeout"></a>
F071:6 只包含 `precomp.hpp`，是创建入口而无本地类型/方法体；F072:7–15 为 once 与包含次序：SDL、标准头与 OLE、内部 GUID、共享头，再到 F073 `scanop.h`。无本地方法、额外宏体和架构条件，不领传递包含定义。F074:44–56 在项目文本默认 Use，`precomp.cpp` 覆盖 Create，同用 `precomp.hpp`；已读消费者如 F062/F067/F069 的 PCH 包含。六个原配置共享这些本地条目，实际查找、导入、物化和逐配置效果仍待证；C0 没有按同名认定托管 PCH 对等。**0 定义、0 类、2 支持片（源创建/头合同各一）。** 正式门未勾。
