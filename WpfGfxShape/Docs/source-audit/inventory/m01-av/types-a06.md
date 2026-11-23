# M01 A06 类型与支持 inventory

唯一 owner=M01；queue-a A06/F044=`src/Microsoft.DotNet.Wpf/src/WpfGfx/core/av/milav.inl`。关联声明 F043=同目录milav.h，仍归A05文件队列，不新增文件ID。revision/hash Unknown。
已直接完整读取 inl:1–206（截断后续读162–206）、h:1–160。inl有14显式定义：NoDllRefCount两个静态inline、RealComObject七个构造重载、一个析构、三个COM方法、一个Construct。无本地类型定义、匿名可执行体、运算符定义、#define、#if或额外仅声明。default只指本文件无条件分支，不证明构建/模板实例适用性。A05跨组声明未计这14定义，新增known14而非重复计审。

| 稳定ID | 类型/支持范围 | 处置 |
|---|---|---|
| M01-A06-T001 | NoDllRefCount，h:47–62；inl:18–34 | AddRef/Release均void且空体，不是对象COM引用计数；M001–002 |
| M01-A06-T002 | template<class Base,class DllCount> RealComObject : public Base，h:64–157 | 定义参数名DllRefCount按位置对应DllCount；LONG m_cRef h:156；M003–014，声明不另计 |
| M01-A06-D001 | template<class Base,class DllCount> RealComObject<Base,DllCount>::RealComObject(__in const RealComObject &)；h:141–143 | private仅声明，h:138–140明确禁复制；本地无定义，全树闭包Unknown，不计可执行分母 |
| M01-A06-D002 | template<class Base,class DllCount> RealComObject & RealComObject<Base,DllCount>::operator=(__in const RealComObject &)；h:145–148 | private仅声明，处理同D001；与A05 D001/D002为同一物理声明，不新增计数 |
| M01-A06-S001 | h:23 pragma once、159 include ../av/milav.inl；h:25–27三个前向声明；CMILAV h:29–45 | 头文件支持/跨组定义，不新增A06方法；包含者完整闭包Unknown |
| M01-A06-S002 | STDMETHODIMP inl:133；STDMETHODIMP_(ULONG):167、177；h:123–134 STDMETHOD/STDMETHOD_ | COM返回/调用约定宏使用，无本地宏定义；SDK实际展开及x86/x64 ABI待证 |
| M01-A06-S003 | __in/__deref_out；IFCN:148、155；RRETURN:164；InterlockedIncrement:173、InterlockedDecrement:183 | SAL/失败/返回/原子操作外部支持；宏定义与构建闭包Unknown；不是额外本地方法 |
| M01-A06-S004 | 模板实例与配置 | core/av限定文本检索定位activate.h:72 MFActivateObj、EvrPresenter.h:45 EvrPresenterObj，均NoDllRefCount；已读相应typedef上下文，未声称全树实例穷尽；无本地#if不等于所有架构均生效 |
| M01-A06-S005 | 候选入口与CandidateOnly | SystemMediaModule.cs:1–2完整读，为无可调用占位；IndependentMediaIdentity.cs:1–74、132–150身份构造/注册切片，第二批补读805–956、1219–1230的COM引用及关闭/延迟释放桥。非通用模板映射，全候选域CandidateOnly Unknown，不记零 |
| M01-A06-S006 | 完整性/验收 | 本地14定义枚举完毕；包含/模板实例、宏、配置、仅声明、候选双向闭包未完成，完整模块分母Unknown / MethodInventoryIncomplete，父支持与验收不勾 |

[全部精确签名及声明定位](methods-a06.md) · [真实方法框](../../checklists/m01-av/methods-a06.md)。首批M001–005及本批M006–010分别完成静态交付，A06 Reviewed10/known14，累计216/known220；[第二批报告](../../reviews/m01-av/M01-A06-M006-010.md)已完整写后回读。其余M011–014四项NotReviewed；下一唯一M011，不自动扩审。模板实例闭包Unknown，不以两个typedef推穷尽或将其他arity实例填零。Stage3 GlobalLocked直到13模块第二阶段全完成且另获修复授权；x86/x64/托管NotRun。无委派、终端、脚本、运行、源码修改、artifacts整理。
