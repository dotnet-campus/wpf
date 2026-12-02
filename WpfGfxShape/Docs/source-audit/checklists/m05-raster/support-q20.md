# M05 Q20：PCH 生产与消费

[组门](checklist-001.md#L101) · [类进度](class-progress.md)。仅静态文本，四格 NotRun，Stage3GlobalLocked。

<a id="q20-closeout"></a>
## B01 · 两个物理 PCH 支持片

- **F039 `core/sw/swlib/precomp.cpp`（1–6）**：唯一非注释条目包含 `<precomp.hpp>`；无本地定义。`sw.vcxproj:43–57` 把 `precomp.hpp` 设为一般 Use，将该 cpp 单独覆盖为 Create；记为项目文本生产路径，未检查实际 PCH 产物或构建。
- **F040 `core/sw/swlib/precomp.hpp`（1–80）**：全部是包含和说明，无本地宏定义、条件分支、类型或可执行体。:28–34 引系统头，:38–62 引 common、scanop、glyph、geometry、API、targets、meta；:64 交软件聚合入口，:68–77 引 AV/HW/resources/GDI/control。外部宏、定义与包含路径依赖不在本组重复计数；`sw.h` 的聚合职责留 Q22。实际消费者回连 Q17/F033、Q19/F037 的 PCH 包含位置，项目搜索路径亦见上述项目文本。

**Q20-NE01**：尚未证实际 x86/x64 PCH 绑定，以及候选构建是否承接等价声明/宏可见性；验收对照有效项目条件及编译入口的可见配置，不要求候选采用 C++ PCH。局部 **0 个定义、0 类、2 个支持片**，零仅指物理文件自身。正式门未勾，不阻塞 Q21。
