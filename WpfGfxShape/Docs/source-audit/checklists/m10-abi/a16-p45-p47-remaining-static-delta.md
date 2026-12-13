# A16 剩余直接静态余差：堆、placement、支持与对账

Owner `M10-S2-A16` · [原组](checklist-001.md#a16-task) · [静态父项](a16-api-exports-static-closure.md#a16-disposition) · [逐包正反账](module-issue-reconciliation-a16-d07.md#a16-issues)。只补余差，不重审或重计已验文本。

<a id="p45"></a>

**[P45](a16-p45-heap-inline.md) `:629@222–225`。** `exports.cpp:872–890` 是实命中的单体调用：普通 new，`IFCOOM` 后才 AddRef/发布，分配失败不预清。`milcom.cpp:43–60` 末次引用执行 `delete this`，流析构与普通 delete/进程堆配对；参见[托管流桥](a16-p33-p38-p44-managed-stream-delta.md)。`MemUtils.h:45–50,140–145,221–244` 指向同一个 `ProcessHeap`；`MemUtils.cxx:100–110,154–194,295–305` 源自 `GetProcessHeap`，可因 PERFMETER 模拟或底层分配失败返回空，计量在分配前后包裹，释放空指针短路，否则同堆 `HeapFree`。在原 WpfGfx 根按此类查 new 和数组调用，仅发现该单体生产；数组 new/delete 是已登记宏定义，没有已定位生产者，不删除键。候选 `ManagedStreamExports.cs:65–109` 仅单体 `NativeMemory.Alloc/Free` 及 OOM 转换，不宣称计量或数组对应。

<a id="p46"></a>

**[P46](a16-p46-placement.md) `:629@226–227`。** 用该类和 placement 表达式在原 WpfGfx 根反查，未定位该类外部存储生产；普通 `new CManagedStreamWrapper(*pSD)` 不匹配 placement。`MemUtils.cxx:110` 的 placement 实例是 `ProcessHeapImpl`，不是该流类。类宏仍保留“取传入地址”及“匹配 delete 把首地址交同堆”的精确文本，不能为未命中的调用补造存储来源、不认为任何存储都可移交。候选单体分配路径不接收外部地址，限于已定位流桥，不判缺实现。

<a id="support"></a>

**[P42](a16-p42-support.md)／[P43](a16-p43-macro-inventory.md)／[P47](a16-p47-reconcile.md) 共享支持。** 复用 `[57 显式]+[3 COM+6 分配宏]`：宏按调用点加体锚，`MtDefine` 数据/空替换不入方法、`:717` 不因 HrFindInterface 声明重计。PCH 生产、消费及条件回 [A12](a12-pch.md#p03)、[D04](d04-p01-dll-pch.md)；A16 的静态 api 项及主 DLL 项引用回 [D07](d07-p01-dll-project.md)。`wpfgfx.vcxproj:155–161` 把 `wpfgfx.def/wpfgfx.i` 交 `eng/WpfArcadeSdk/tools/GenerateModuleDefinitionFile.targets:1–72`；文本默认两步，`.def` 作为仅预处理 ClCompile 条目，不用 PCH、不加入链接/库，带 `DLL_NAME=$(TargetName)`，Link 前移动 `.i`。链接输入和候选声明复用 [D05 支持](d05-p11-support-reconciliation.md) 与 [主 DEF 候选索引](module-candidate-signature-delta.md)，不把内部六宏当公开出口、不把已定位声明算有效 PE。已登记直接问题逐包回链覆盖 P14–P41、P44–P46 与合并支持行；限定账为 **1 文件、66/66 已登记签名、34 包归 32 簇**，差集为 0（限这些已登记键和上述直接静态任务）。未登记问题、外部生成及模块候选全集仍 `Unknown`。

**正式递延与范围。** P45 另获授权确认实际编译/计量配置、OOM 哨兵与末次析构/释放堆配对；P46 只在有效配置或补到真实调用时定位外部存储、匹配释放选择，必要时观察构造失败，不为测试捏造生产调用。共享支持待冻结有效 PCH/宏、生成 `.i`、链接和 x86/x64 PE、有效导入/候选安装绑定；这是产物证据，和调用、寿命及并发观察分列。三原簇保持，先前各行为簇不销项；本组不重计，不能代替模块级静态门或正式验收。四格 `NotRun`，`Stage3=GlobalLocked`。
