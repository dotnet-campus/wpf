# A01 D001–D004 仅声明支持处置

本页只处置声明性质，不审新可执行方法，不增加Reviewed或known方法数。
S=`src/Microsoft.DotNet.Wpf/src/WpfGfx/core/av/`。

## 逐项证据

| 支持项 | 精确声明与位置 | 可见性/性质 | 跨文件核查与处置 |
|---|---|---|---|
| M01-F002-D001 | `MFLockWrapper::MFLockWrapper(__in const MFLockWrapper &)`，activate.h:58–60 | private始于53；55–57明确Cannot copy or assign；构造函数不是虚函数，无`=0` | activate.cpp:28–39是void默认构造，不是此重载；源码树参数正则仅h:59命中本项。DeclarationOnly / NonCopyableSupport，不是缺实现 |
| M01-F002-D002 | `MFLockWrapper & MFLockWrapper::operator=(__in const MFLockWrapper &)`，h:62–65 | 同一private禁复制区；非virtual，无`=0`，不是纯虚 | 源码树仅h:64命中本项参数，无限定operator定义命中；DeclarationOnly / NonCopyableSupport，不是缺实现 |
| M01-F002-D003 | `MFActivate::MFActivate(__in const MFActivate &)`，h:120–122 | private始于115；117–119明确Cannot copy or assign；构造函数非虚，无`=0` | cpp的UINT/状态引擎构造是另一重载；源码树仅h:121命中本项参数。DeclarationOnly / NonCopyableSupport，不是缺实现 |
| M01-F002-D004 | `MFActivate & MFActivate::operator=(__in const MFActivate &)`，h:124–127 | 同一private禁复制区；非virtual，无`=0`，不是纯虚 | 源码树仅h:126命中本项参数，无限定operator定义命中；DeclarationOnly / NonCopyableSupport，不是缺实现 |

## 搜索范围与证据限制

串行只读：完整activate.h:1–138；activate.cpp:24–85；工作区全树文本搜索`MFLockWrapper|MFActivate`，源文件命中仅activate.cpp、activate.h、wmpstateengine.cpp（另有审查文档及SDK二进制命中，不能当源码定义）。后在整个src树正则搜索`(const\s+(MFLockWrapper|MFActivate)\s*&)|((MFLockWrapper|MFActivate)::\s*operator)`，仅四个头文件参数命中，无跨文件对应定义。全树结果按文件枚举未截断；单文件同名命中展示有行数截断，因此不把该展示当逐行完整定义证明，参数搜索用于独立交叉核查。
未使用Roslyn结果推断C++缺失；未预处理/编译/运行，也没有证明所有外部生成输入和配置中不存在定义。上述支持框只认证已定位的私有禁拷贝声明分类和当前可见源码搜索处置；不认证配置闭包。四项不纳入方法分母，不赋予定义Reviewed，不登记NotImplemented。

## 独立保留待证项（不阻塞下一文件组枚举）

- 宏/生成：MtDefine/MtExtern、TRACE/IFC/RRETURN及activate.tmh/precomp支持展开、PERFMETER/DBG/SDK配置覆盖未闭合；六分配宏已审不等于整个预处理闭包。
- 继承/实例化：CMFAttributesImpl、MFLockWrapper/CCriticalSection、RealComObject与NoDllRefCount完整支持合同及配置覆盖待证；COM身份和M10导出引用待证。
- CandidateOnly：原与候选全量实体集合及逐方法双向映射未闭合；I006仍NeedsEvidence，不用无同名命中证明缺实现。
- 完整分母Unknown / MethodInventoryIncomplete；A01支持父门继续未勾，Stage3 GlobalLocked直到13模块阶段二全完成。x86/x64/托管NotRun。

后续按真实queue-a A02枚举F006 avloader.cpp与F007 avloader.h，不继续无限驻留本组配置调查。
