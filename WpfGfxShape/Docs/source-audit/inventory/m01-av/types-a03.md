# M01 A03 类型与完整文件边界

来源：[真实queue-a A03](../../plans/m01-av/queue-a.md)，owner=M01；S=`src/Microsoft.DotNet.Wpf/src/WpfGfx/core/av/`。既有串行完整读取F039=S+MediaInstance.cpp:1–127、F040=S+MediaInstance.h:1–102，并带行号核对定义/声明。revision/hash Unknown。类型枚举不单独计Reviewed；六方法交付状态见[进度唯一真源](../../reviews/m01-av/index.md)。

[完整方法短页](methods-a03.md) · [每签名框](../../checklists/m01-av/methods-a03.md) · [累计真源](../../reviews/m01-av/index.md)。

| typeId/项目 | 来源 | 分类/边界 |
|---|---|---|
| M01-F040-T001 MediaInstance : public CMILCOMBase | h:24–99 | 唯一手写具名类型，定义在头；cpp有6个显式方法定义，声明去重 |
| 字段与静态数据 | h:94–98；cpp:25 | UINT、CompositionNotifier、CMediaEventProxy及static LONG ms_id；数据不是新方法，成员/基类隐式调用合同待证 |
| 其他本地类型 | 两文件全文 | 无手写嵌套类型、匿名类型、函数指针typedef或模板类型定义；不代表宏不产生类型 |

## 定义/声明/跨组inline

F039显式定义6：Create、Init、HrFindInterface、构造、析构、GetID；h中对应6声明不新增分母。F040本地显式函数体0。无显式自由函数、函数模板、lambda、纯虚声明或本地条件编译方法变体。

| 类别 | 完整签名/来源 | 处置 |
|---|---|---|
| 跨组inline声明 | inline CMediaEventProxy& MediaInstance::GetMediaEventProxy(void)，h:52–56 | 仅声明；h:101 include MediaInstance.inl；已读取inl:16–24，唯一定义归A04/F041-M002，不计入A03六定义；见[支持处置](../../reviews/m01-av/a03-support-disposition.md) |
| 跨组inline声明 | inline CompositionNotifier& MediaInstance::GetCompositionNotifier(void)，h:58–62 | 已读取inl:6–14，唯一定义归A04/F041-M001；h声明已去重，不称缺实现；见支持处置S02 |
| 私有仅声明 | MediaInstance::MediaInstance(__in const MediaInstance &)，h:85–87 | DeclarationOnly / NonCopyableSupport，h:82–84明确禁拷贝；无本组函数体，不计可执行定义 |
| 私有仅声明 | MediaInstance & MediaInstance::operator=(__in const MediaInstance &)，h:89–92 | 同上，两个声明分别保留，不能伪造实现或已审方法 |

## 宏、条件、生成与外部支持（独立待证）

- h:28 DECLARE_METERHEAP_CLEAR(ProcessHeap, Mt(MediaInstance))；h:33 DECLARE_COM_BASE：可能产生分配/COM可执行成员，宏定义与配置展开NeedsEvidence，不以显式6作为含宏完整分母。
- cpp:23 MtDefine、h:22 MtExtern；cpp:20–21 precomp.hpp/MediaInstance.tmh：计量/预编译/生成支持；来源与生成成员NeedsEvidence。
- STDMETHOD/STDMETHODIMP、SAL、TRACEFID/TRACEF、IFCOOM、IFC、RRETURN、LogAVDataM、ReleaseInterface及InterlockedIncrement：入口/ABI/错误和配置合同待证；无本地#if/#ifdef方法变体不认证DBG/SDK/架构闭包。
- CMILCOMBase、CompositionNotifier、CMediaEventProxy、CEventProxy、AddRef/Release与分配销毁：继承/成员及共享寿命支持，非本组额外已审定义。最小补证为宏定义位置、生成来源、配置适用性、引用生命周期调用链。
- queue候选入口仅`WpfGfxShape/Code/WpfGfxShape/Core/Av/MediaInstance.cs`及`IndependentMediaIdentity.cs`；六方法报告已有局部候选证据，仍为UnmappedNeedsEvidence，不声称完整逐方法双向映射。CandidateOnly全量及双向映射门未勾，不从文件名推NotImplemented；证据与状态以[进度唯一真源](../../reviews/m01-av/index.md)所链报告为准。

本组六个显式方法已Reviewed不等于支持闭包完成；A04、支持宏、声明及候选/CandidateOnly全量待证保持独立，父门不勾。累计及后续边界仅见[进度唯一真源](../../reviews/m01-av/index.md)，本页旧M001调度不再有效；完整分母Unknown / MethodInventoryIncomplete。Stage3 GlobalLocked至全部13模块第二阶段完成且另获修复授权。x86/x64/托管NotRun；无委派、终端、脚本、运行、构建、测试、源码修改或修复。
