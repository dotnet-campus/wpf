# M01 A02 类型与完整文件边界

来源：[真实queue-a A02](../../plans/m01-av/queue-a.md)，不是猜测文件；owner=M01。
S=`src/Microsoft.DotNet.Wpf/src/WpfGfx/core/av/`；C=`WpfGfxShape/Code/WpfGfxShape/`；revision/hash=Unknown。
串行完整实读F006=S+avloader.cpp:1–900、F007=S+avloader.h:1–75；仅枚举，不计审查。
[完整方法表](methods-a02.md) · [逐签名框](../../checklists/m01-av/methods-a02.md)。

| typeId | 来源/范围 | 分类与去重 |
|---|---|---|
| M01-F006-T001 | CAVLoaderInternal，cpp:29–112 | 文件内定义类，无显式基类；14个显式跨段定义，类内声明不重复计数 |
| M01-F007-T001 | CAVLoader，h:28–69 | 无显式基类；13个static方法在cpp定义，头声明不另计 |
| M01-F007-T002 | class CEvrFilterWrapper，h:26 | 仅前向声明，无本组方法定义，不扩张类型/方法分母 |
| M01-F006-T002 | CAVLoaderInternal::FnDllGetClassObject，cpp:75–82 | HRESULT (WINAPI *)(REFCLSID rClsID, REFIID riid, __deref_out void **pv)，函数指针类型别名，不是函数定义 |
| M01-F006-T003 | CAVLoaderInternal::MFCreateDXSurfaceBufferFunction，cpp:84–92 | HRESULT (WINAPI *)(REFIID riid, IUnknown* punkSurface, BOOL fBottomUpWhenLinear, __deref_out IMFMediaBuffer** ppBuffer)，函数指针别名 |
| M01-F006-T004 | CAVLoaderInternal::MFCREATEMEDIAFUNCTION，cpp:94 | HRESULT (WINAPI *)(__in_opt IUnknown *pSurf, __deref_out_ecount(1) IMFSample **ppIMFSample)，函数指针别名 |
| M01-F006-T005 | CAVLoaderInternal::DXVA2CREATEVIDEOACCELERATIONMANAGER，cpp:96 | HRESULT (WINAPI *)(__out UINT* resetToken, __deref_out_ecount(1) IDirect3DDeviceManager9** ppDXVAManager)，函数指针别名 |

## 全文件方法分类

known27=F006显式定义27（CAVLoader13+CAVLoaderInternal14）；F007本地定义0、匹配声明13。F006类内14声明同样全部与定义去重。无本地inline/自由函数/函数模板/lambda/匿名嵌套函数体，无本地纯虚、私有禁拷贝或额外仅声明方法；没有显式条件编译方法变体。语言隐式特殊成员不虚构为手写定义；实例化/生成闭包仍Unknown。
cpp:116 g_AVLoader为全局对象，118 g_fGlobalEVRLoadRef为全局变量，不新增自由函数。CAVLoaderInternal的构造/析构已列定义；全局初始化/退出完整合同待证，不把变量额外计审。
cpp:185–198/487–534中的ppIMFBuffer与相应声明ppBuffer是参数改名，类型一致，不拆成重载；static只见头声明的属性仍保留。空参数列表按实际`()`记录。

## 宏/仅声明/映射分列边界

| 分类 | 来源 | 本轮处置 |
|---|---|---|
| 本地方法声明 | h:32–68及cpp:33–71 | 27声明与27定义逐一关联，不新增分母；无未匹配手写方法声明 |
| 宏/生成支持 | cpp:26–27 precomp.hpp/avloader.tmh，Assert、TRACEFID、RRETURN、IGNORE_HR、IFC、TW32、LogAVDataX、TEXT及SDK/SAL | 不当作本地自由函数；展开/DBG/SDK/架构覆盖Unknown，不声称宏可执行体为零 |
| 外部符号/模板支持 | CGuard<CCriticalSection>、LoadLibrary/GetProcAddress/FreeLibrary、COM/EVR/DXVA2入口与函数指针 | 仅依赖入口，不自动计入本组已审；模块驻留、锁与错误码合同待证 |
| 候选来源 | queue-a A02指定C+Core/Av/SystemMediaModule.cs | 仅文件级候选入口NeedsEvidence；未建立任一逐方法映射，不宣称CandidateMapped/Equivalent/NotImplemented |

当前27个方法SourceLocated / UnmappedNeedsEvidence / Reviewed / finding=NeedsEvidence，定义审查由methods-a02与独立报告承载，本类型枚举不重复计审。完整M01分母Unknown / MethodInventoryIncomplete，CandidateOnly全量和双向映射未闭合。A01遗留支持项独立保留；A01/A02父门均未勾。

[A02支持分类review](../../reviews/m01-av/a02-support-disposition.md)已写后完整回读，S01–S06分类子框同步；宏生成/配置、外部合同、候选全量与父门独立待证，不认证完整闭包。原文候选占位文件已完整读取2行，文件局部显式可调用方法/CandidateOnly为0，不推全域零方法或NotImplemented。
当前转真实queue A03，完整清单见[types-a03](types-a03.md)、[methods-a03](methods-a03.md)。M01 Reviewed193 / known199，新增6个仅枚举未审。下一唯一M01-F039-M001 `static HRESULT MediaInstance::Create(__in CEventProxy *pCEventProxy, __deref_out MediaInstance **ppMediaInstance)`，cpp:31–58 / h:35–40；以review index为真源。x86/x64/托管NotRun，Stage3 GlobalLocked直到全部13模块第二阶段完成且另获修复授权；无委派、终端、脚本、执行、构建、测试、源码修改或修复。
