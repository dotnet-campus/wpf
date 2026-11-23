# F10 UniqueList.inl 类型及去重边界

唯一串行组F10=M01-F066，物理owner=M01；依据[queue-f](../../plans/m01-av/queue-f.md)、[owner规则](../ownership.md)。S=src/Microsoft.DotNet.Wpf/src/WpfGfx/；C=WpfGfxShape/Code/WpfGfxShape/Core/Av/。

实际全文读取S+core/av/UniqueList.inl1–141及UniqueList.h1–57；inl实际7个template <typename Type>定义，无本地显式条件编译分支。按定义签名计7，不按Type实参、包含点或架构复制。不将本地7体视为全部实例/配置闭包。

| 类型引用键（不新增类型） | 原始类型/位置 | F10定义归属 |
|---|---|---|
| M01-T-F065-UniqueList | `template <typename Type> class UniqueList`，h9–54 | F066-M001–M004、M006–M007 |
| M01-T-F065-UniqueList-Node | `UniqueList<Type>::Node : ListNodeT<Node>`，h31–40 | F066-M005；字段Type instance不造方法 |

[完整目录](methods-f10.md)、[七签名短页](methods-f10-001.md)、[真实框](../../checklists/m01-av/methods-f10.md)。F065七声明在[F09声明映射](methods-f09.md)已定位，F09增量0；h33六分配宏继续归F09，不迁移、不重审。MemUtils.h221–227、List/RawList及错误宏的物理owner=M11，仅支持引用，不另计。

| source定义证据 | 宏/配置支持证据与限制 |
|---|---|
| inl1–141全文：7体；h56包含；h13–50对应7声明 | h33 DECLARE_METERHEAP_ALLOC；MemUtils.h221–227实际new→WPFAlloc、delete→WPFFree，无清零承诺 |
| h53 List<Node> m_list；Node继承ListNodeT<Node> | List.inl108–111初始化头为NULL，180–202析构/取头支持；list.cxx68–80、141–164链表链接/脱链 |
| core/av搜索出现CompositionNotifier.h89、EvrPresenter.h533的UniqueList<CMilSlaveVideo*>使用点 | 搜索命中只是实例线索，不是全部实例或真实构建配置证明；SDK/架构/PERFMETER/分配异常模式/包含与实例闭包Unknown |
| AddHead内IFCOOM、RRETURN1 | instrumentationapi.h261–263、883–897已读；下层宏及实际预处理配置闭包未验收 |

candidate粗入口C+CompositionNotifier.cs、StateThread.cs，CandidateOnly / NeedsEvidence。既有有限审查报告已分别全文回读，链接见[M001](../../reviews/m01-av/M01-F10-M001.md)、[M002](../../reviews/m01-av/M01-F10-M002.md)、[M003](../../reviews/m01-av/M01-F10-M003.md)、[M004](../../reviews/m01-av/M01-F10-M004.md)、[M005](../../reviews/m01-av/M01-F10-M005.md)、[M006](../../reviews/m01-av/M01-F10-M006.md)、[M007](../../reviews/m01-av/M01-F10-M007.md)。末四报告的NotifyComposition64–85 / InvalidateLastCompositionSampleTime87–99行引用沿前序代码核读来源校正，逐份写后全文回读，本轮未新读源码；本页仅链接报告，Reviewed登记及计数以[唯一review index](../../reviews/m01-av/index.md)和真实框为准，不在types复制动态数或新增支持证据。

- [ ] 支持/宏/实际配置/实例/声明闭包验收：Unknown。
- [ ] candidate逐方法映射及问题验收：NeedsEvidence，Confirmed0。
- [ ] F10/M01/全部13模块第二阶段父验收：Unknown。
- [ ] Stage3GlobalLocked：全13模块第二阶段结束且另获授权前不解锁、不修复。

完整分母Unknown / MethodInventoryIncomplete；known仅M01已展开局部，不是覆盖率。仅静态文档，x86/x64/托管NotRun；不推等价、不等价或缺实现。无委派、终端脚本、运行、源码修改或artifacts整理。
