# D05 类型及支持清单

[方法1](methods-d05-001.md) · [方法2](methods-d05-002.md) · [inline/宏](methods-d05-003.md) · [独立框](../../checklists/m01-av/methods-d05.md)

## 文件及类型

S=src/Microsoft.DotNet.Wpf/src/WpfGfx/；C=WpfGfxShape/Code/WpfGfxShape/。
fileId取自inventory/m01-av/files-002.md:40–41：M01-F076=core/av/WmpEventHandler.cpp（1–1154）；M01-F077=core/av/WmpEventHandler.h（1–163）。两文件已分段核读；此页仅清单，不是事件行为review。

| 类型 | source | 分类/候选 |
|---|---|---|
| CWmpEventHandler | F077:29–161 | CMILCOMBase、IWMPEvents、_WMPOCXEvents多继承；显式类，不是IConnectionPoint整体穷尽证明；候选无同名类，NeedsEvidence |
| CWmpStateEngine | F077:26 | 前置声明，非本组类型定义，候选状态身份不能自动等价 |
| CMediaEventProxy | F077:27 | 前置声明，非新增类型定义；候选Core/Av/MediaEventProxy.cs |
| MediaInstance | F077:42/142/158 | 外部参数/成员类型，包含闭包待证 |

## 定义分类及计数

52个cpp显式定义：构造/析构/Create/HrFindInterface/Invoke共5，事件回调45，DisconnectStateEngine/RaiseEvent共2。
3个h内STDMETHOD inline定义；6个DECLARE_METERHEAP_CLEAR分配宏定义；3个DECLARE_COM_BASE定义。合计known64定义，不把头文件匹配声明重复计入。
仅声明且本组未见定义的独立方法项为0；匹配声明52处已映射到cpp；不虚构复制/赋值声明或隐式编译器方法。外部SDK继承合同不是本组方法穷尽证明。

## 候选入口搜索证据

在整个C根文本正则搜索 `WmpEventHandler|IWMPEvents|_WMPOCXEvents|IConnectionPoint|PlayerReachedOpenState|GetLoadRef` 无匹配。仅证明这些文本无命中，不证明替代实现不存在。
实际入口：Core/Av/MediaEventProxy.cs:5–44（代理构造/Create/RaiseEvent），:73–108（关闭/Dispose）；Core/Av/IndependentMediaIdentity.cs:9–75（身份、事件注册）、:77起Notify。类型及所有权不同，均RelatedCandidate / NeedsEvidence，不能据此判NotImplemented。
事件方法后续逐项搜索状态变化、错误、脚本、位置及桥接路径；本次只登记相关入口，不宣称45回调、Invoke/COM或IConnectionPoint事件大类已穷尽行为。

## 未知支持（均未交付）

| ID | source/范围 | 状态 |
|---|---|---|
| D05-S001 | F076:6–10 precomp.hpp/WmpEventHandler.tmh、MtDefine；F077:21–24 pragma/MtExtern，WPP生成包含闭包 | Unknown |
| D05-S002 | F077:29–38 SDK多继承、STDMETHOD/STDMETHODIMP/STDMETHODCALLTYPE、SAL、x86/x64 ABI及宏配置；MemUtils.h:229–235、milcom.h:53–57已读实际文本 | NeedsEvidence；预处理/DBG/PERFMETER/new配置Unknown |
| D05-S003 | MediaInstance/StateEngine、CMILCOMBase及D3D loader生命周期/线程/断连调用闭包 | NeedsEvidence |
| D05-S004 | 候选双向映射、CandidateOnly、独立媒体路径及事件顺序/HRESULT合同 | NeedsEvidence |
| D05-S005 | 问题验收、全部方法/配置对账、D05及M01父门 | Unknown，未勾 |

known64仅此文件对可见定义；M01全局分母Unknown / MethodInventoryIncomplete。x86/x64/托管NotRun；第三阶段GlobalLocked直到全部13模块阶段二审完。不运行、不修源码/expected、不整理artifacts。
