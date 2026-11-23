# F11 util.cpp/h 完整方法目录

真实[queue-f](../../plans/m01-av/queue-f.md)：F11=M01-F069 util.cpp、M01-F070 util.h；F12=M01-F071 util.inl。S=src/Microsoft.DotNet.Wpf/src/WpfGfx/core/av/。本轮完整读取cpp1–202（分段1–135、137–202，136为空行）、h1–95；为h94包含关系另完整读取inl1–81，仅目录交叉定位，不启动F12审查。

[九定义完整签名短页001](methods-f11-001.md)是F11唯一可执行库存：五自由函数、MediaDeviceConsumer四类内成员；[真实框](../../checklists/m01-av/methods-f11.md)M001–M009已在独立报告写后全文回读后勾选，本次仅新增末四，前五不重计。[类型/配置](types-f11.md)。本组很小，九定义一页完整逻辑区，不为满足分页数量复制定义。

## F070 九项仅声明：不新增known

| 原完整签名 | 声明位置 | 真实定义物理owner |
|---|---|---|
| `inline HRESULT IsSupportedWmpReturn(__in HRESULT hr)` | h26–30 | F071/F12 inl24–39，仅交叉引用 |
| `HRESULT GetLastErrorAsFailHR(void)` | h32–35 | F069-M001 cpp37–51 |
| `DWORD Win32StatusFromHR(__in HRESULT hr)` | h37–40 | F069-M002 cpp63–83 |
| `inline HRESULT SysAllocStringCheck(__in PCWSTR pszString, __out BSTR *pbstrString)` | h42–47 | F071/F12 inl41–58，仅交叉引用 |
| `HRESULT CopyHeapString(__in_opt PCWSTR stringIn, __deref_out PWSTR *pStringOut)` | h49–53 | F069-M003 cpp96–135 |
| `void GetUnderlyingDevice(__in CD3DDeviceLevel1 *pCD3DDeviceLevel1, __deref_out IDirect3DDevice9 **ppIDirect3DDevice9)` | h55–59 | F069-M008 cpp168–179 |
| `HRESULT ConvertSampleToMediaBuffer(__in IMFSample *pIMFSample, __out CMFMediaBuffer **ppCMFMediaBuffer)` | h63–67 | F069-M009 cpp181–201 |
| `inline D3DFORMAT FormatFromMediaType(__in IMFVideoMediaType *pIVideoMediaType)` | h69–73 | F071/F12 inl73–80，仅交叉引用 |
| `template<class T> void SmartRelease(T **ppInstance)` | h79–83 | F071/F12 inl60–71，仅交叉引用 |

F12四体不计入本轮known，不因h94包含变成F070定义；模板不按实参或包含点复制。h61 `class CMFMediaBuffer;`仅前置声明，不是本地类型定义或方法。

## 宏、inline与支持边界

- h75–77：`#ifndef COUNTOF`保护`#define COUNTOF(x) (sizeof(x)/(sizeof(*(x))))`；这是表达式宏，不是函数体；已有同名宏时本地不定义，实际配置Unknown。
- h85–91：`#define IFCN(expr)`为do/while语句宏，依赖调用点hr、Cleanup、FAILED及UNCONDITIONAL_EXPR；不是独立函数或本轮宏生成成员，调用次数不新增methodId。
- cpp151–156的STDMETHOD_只是M006宏式成员签名，成员体已计一次，不额外造宏函数。SDK展开、SAL、调用约定仍支持Unknown。
- cpp24 precomp.hpp、25 util.tmh；h24 pragma once、94 util.inl均为包含/构建边界。WPP生成、SDK/架构/真实包含树不据显式九体推为零或已验收。
- cpp中的IFC、IFCOOM、RRETURN、EXPECT_SUCCESSID、ReleaseInterface、ReplaceInterface、SetInterface及外部类型/API仅依赖引用；共享定义按物理owner归M11或其他模块，不在F11复制。未广查共享实现，不能据函数名认定全部归M11。
- cpp无本地显式条件编译；h的COUNTOF条件已列，外部宏/配置闭包仍Unknown。无本地lambda、额外具名类或显式独立inline函数体；类内四体单计。

candidate已有限读取queue入口及Win32错误/HRESULT、字符串、等待和接口引用必要局部；本次末四精确核读Direct3D9Factory.cs237–275、MediaFoundationSample.cs614–690及MediaFoundationReaderCallback.cs95–150必要局部，涉及引用helper、样本转换及回调。source util.cpp137–202及util.h55–67、必要调用core/hw/d3ddevice.cpp6520–6526已核读，外部调用仅支持引用不重计。逐项位置与证据边界见[唯一九定义短页](methods-f11-001.md)九份独立报告链接。映射仍CandidateOnly / NeedsEvidence，不以同名或相关操作推替代合同。

本轮仅M006–M009 source完整本体/candidate必要局部新增有限静态Reviewed，四份独立shortreport各自写后立即全文回读；前五既有Reviewed不重计，不重排库存。F11-N01–N09均NeedsEvidence，Confirmed0，不创建Confirmed issue。当前动态数只见[唯一index](../../reviews/m01-av/index.md)。完整分母Unknown / MethodInventoryIncomplete，known不是覆盖率或父验收依据。下一F12仅名保留、未展开，不指定新方法、不新增known。

- [ ] 支持/宏/实际配置/声明闭包验收：Unknown。
- [ ] candidate逐方法映射及问题验收：NeedsEvidence，Confirmed0。
- [ ] F11/M01/全部13模块第二阶段父验收：Unknown。
- [ ] Stage3GlobalLocked：全部13模块第二阶段结束且另获授权前不解锁、不修复。

仅串行静态文档，x86/x64/托管NotRun；无子委派、终端脚本、运行、源码修改或artifacts整理。不推等价、不等价或缺实现。
