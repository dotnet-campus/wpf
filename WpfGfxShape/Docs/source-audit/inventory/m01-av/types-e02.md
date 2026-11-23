# M01 E02 类型、物理边界与去重

[queue E02](../../plans/m01-av/queue-e.md) · [显式方法](methods-e02-001.md) · [宏实例方法](methods-e02-002.md) · [签名框](../../checklists/m01-av/methods-e02.md)

原根 S=`src/Microsoft.DotNet.Wpf/src/WpfGfx/core/av/`。M01-F017=S+dxvamanagerwrapper.cpp，1–331已完整分窗读取（1–123截断尾已由120起补读）；M01-F018=S+dxvamanagerwrapper.h，1–94全文已读。revision/hash Unknown。
唯一类型 `CDXVAManagerWrapper : public CMILCOMBase, public IDirect3DDeviceManager9`，h29–93；无嵌套类型、模板、自由函数、本地显式inline体或文件内#if。h25 pragma once不新增方法。
字段h89–92：UINT m_uiID、IDirect3DDevice9 *m_pIDirect3DDevice9、IDirect3DDeviceManager9 *m_pDXVAManager、CCriticalSection m_csEntry。

## 已知可执行分母

cpp12显式定义，h声明均回连cpp不重复计数；h34分配宏实例6体；h43 COM宏实例3体。合计known21，不是完整配置/生成闭包分母。全部方法唯一owner M01；宏模板物理owner M11支持仅引用，不重复其模板方法分母。
MemUtils.h229–235实际读取，DECLARE_METERHEAP_CLEAR六体；milcom.h53–57实际读取，DECLARE_COM_BASE三体。无本地宏分支变体；底层DBG/RETAILDEBUGLIB/PERFMETER、SDK/x86/x64及PCH配置适用性仍Unknown，不能当作已跑或穷尽生成内容。

## 声明与外部owner单列（不计本组方法Reviewed）

- h36–40 Create、h49–85其余11显式声明均映射F017，见001完整签名。ResetDevice h51参数名Reason/cpp139 resetToken同一签名；HrFindInterface h80 ppv/cpp301 ppvObject同一签名，不造重载。
- h43不是仅声明：AddRef/Release/QueryInterface有宏体，计002三项；其InternalAddRef(void)、InternalRelease(void)、InternalQueryInterface(REFIID, void**)由CMILCOMBase提供，milcom.h35–38仅声明。本次实际读取common/shared/milcom.cpp20–65：基类引用初值0、InterlockedIncrement与减至0删除路径已定位（owner M11支持，不计本组Reviewed）；InternalQueryInterface完整定义及配置/ABI闭包仍待证。
- h27 MtExtern、cpp24 MtDefine：meter声明/定义支持，非本地手写函数；配置展开与producer/consumer待证，不凭名称填零闭包。
- cpp21 precomp.hpp、22 dxvamanagerwrapper.tmh为PCH/生成依赖；WPP/TRACEF/TRACEFID/LogAVDataM、IFC/IFCN/RRETURN等包含宏闭包Unknown。外部CAVLoader、CD3DLoader、CCriticalSection、CGuard、Set/Replace/ReleaseInterface及SDK接口实现另owner，不复制入21。
- 两文件未见其他仅声明成员；隐式编译器生成特殊成员不捏造为显式方法，ABI及生成配置待证。

## 支持与验收

- [ ] E02-S001 外部COM基类定义/引用初值及删除路径定位，owner M11支持；当前仅声明可追溯，未完成验收。
- [ ] E02-S002 分配/meter/WPP/PCH/SDK/配置生成闭包核实，不能以已知21冒充全分母。
- [ ] E02-S003 候选设备管理、COM引用、句柄锁及错误参数合同逐方法证据；文件候选只是NeedsEvidence入口。
- [ ] E02-S004 CandidateOnly及跨M08 owner去重与双向覆盖对账。
- [ ] E02全部方法审查、支持和映射验收；组/M01/13模块父门不勾。

InventoryComplete仅两文件显式及已核宏实例列表；MethodInventoryIncomplete / SupportClosureUnknown，完整分母Unknown。x86/x64/托管NotRun；Stage3GlobalLocked至全部13模块二阶段完成，之后仍需独立修复授权。
