# F11 util.cpp 九定义唯一库存 001

S=src/Microsoft.DotNet.Wpf/src/WpfGfx/core/av/。唯一物理owner=M01-F069 util.cpp；F070 util.h仅声明不重复计数。M001–M009已完成source完整本体/candidate必要局部有限静态Reviewed，各自独立报告写后全文回读，真实框已勾；本次仅末四新增Reviewed，前五不重计。candidate位置见报告，逐方法映射仍NeedsEvidence。

| 唯一methodId | 原完整限定签名 | 定义范围；声明 | 状态及报告 |
|---|---|---|---|
| M01-F069-M001 | `HRESULT GetLastErrorAsFailHR(void)` | cpp37–51；h32–35 | Reviewed；[报告](../../reviews/m01-av/M01-F11-M001.md) |
| M01-F069-M002 | `DWORD Win32StatusFromHR(__in HRESULT hr)` | cpp63–83；h37–40 | Reviewed；[报告](../../reviews/m01-av/M01-F11-M002.md) |
| M01-F069-M003 | `HRESULT CopyHeapString(__in_opt PCWSTR stringIn, __deref_out PWSTR *pStringOut)` | cpp96–135；h49–53 | Reviewed；[报告](../../reviews/m01-av/M01-F11-M003.md) |
| M01-F069-M004 | `MediaDeviceConsumer::MediaDeviceConsumer()` | cpp143–144；类内定义，初始化m_pIDirect3DDevice9(NULL) | Reviewed；[报告](../../reviews/m01-av/M01-F11-M004.md) |
| M01-F069-M005 | `MediaDeviceConsumer::~MediaDeviceConsumer()` | cpp146–149；类内定义 | Reviewed；[报告](../../reviews/m01-av/M01-F11-M005.md) |
| M01-F069-M006 | `STDMETHOD_(void, MediaDeviceConsumer::SetIDirect3DDevice9)(__in IDirect3DDevice9 *pIDirect3DDevice9)` | cpp151–156；类内宏式签名，void返回及调用约定由SDK宏支持 | Reviewed；[报告](../../reviews/m01-av/M01-F11-M006.md) |
| M01-F069-M007 | `void MediaDeviceConsumer::GetIDirect3DDevice9(__deref_out IDirect3DDevice9 **ppIDirect3DDevice9)` | cpp158–164；类内定义 | Reviewed；[报告](../../reviews/m01-av/M01-F11-M007.md) |
| M01-F069-M008 | `void GetUnderlyingDevice(__in CD3DDeviceLevel1 *pCD3DDeviceLevel1, __deref_out IDirect3DDevice9 **ppIDirect3DDevice9)` | cpp168–179；h55–59 | Reviewed；[报告](../../reviews/m01-av/M01-F11-M008.md) |
| M01-F069-M009 | `HRESULT ConvertSampleToMediaBuffer(__in IMFSample *pIMFSample, __out CMFMediaBuffer **ppCMFMediaBuffer)` | cpp181–201；h63–67 | Reviewed；[报告](../../reviews/m01-av/M01-F11-M009.md) |

M006保留原STDMETHOD_宏形式，不假定具体SDK展开或虚函数配置已验收。四个类内体含隐式inline属性；无新增显式inline关键字。构造/析构分别登记，不虚构隐式copy/assignment方法。五自由函数加四成员，共9个真实定义；指定首五ID实际为三自由函数加构造/析构，不重排、不按包含点、架构或调用次数复制。

[完整目录及声明/宏支持](methods-f11.md) · [types](types-f11.md) · [真实框](../../checklists/m01-av/methods-f11.md) · [唯一计数index](../../reviews/m01-av/index.md)。Reviewed仅有限静态阅读，支持/配置及父验收Unknown，mapping及F11-N01–N09均NeedsEvidence，Confirmed0；完整分母Unknown / MethodInventoryIncomplete，NotRun，Stage3GlobalLocked。不推等价、不等价或缺实现，不修复。下一F12仅名保留、未展开。
