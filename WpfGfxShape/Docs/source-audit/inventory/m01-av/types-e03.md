# M01 E03 类型与完整显式边界

[queue真实E03](../../plans/m01-av/queue-e.md) · [方法001](methods-e03-001.md) · [方法002](methods-e03-002.md) · [签名框](../../checklists/m01-av/methods-e03.md)

S=`src/Microsoft.DotNet.Wpf/src/WpfGfx/core/av/`。真实fileId：F034 mediabuffer.cpp 1–417、F035 mediabuffer.h 1–181，已分窗完整读取；截断尾已补读。F036 mediabuffer.inl 1–32实际全文读取，归queue E04；本次因h180包含而登记其唯一inline，后续E04不得重复增量。revision/hash Unknown。

唯一显式类型：`CMFMediaBuffer : public CMILCOMBase, public IMFMediaBuffer, public IMFGetService`（h29–178）；无嵌套类型、模板或自由函数。h内无本地显式函数体。cpp13体 + h52 DECLARE_COM_BASE实例3体 + inl22–30显式inline1体 = 本闭包known17（E03本体16、E04关联1）。声明/定义去重；全M01分母Unknown / MethodInventoryIncomplete。原known668加17=685，领取前Reviewed668；不是全模块覆盖率。

h154–160字段：UINT m_uiID/m_uiWidth/m_uiHeight，D3DFORMAT m_format，CD3DDeviceLevel1 *m_pRenderDevice，bool m_systemMemoryValid，LONG m_continuity；h176–177 IMFMediaBuffer *m_pIMFMediaBuffer、IMFGetService *m_pIMFGetService。未见本地#if；SDK/架构/DBG/WPP/PCH及生成闭包Unknown。

## 仅声明/外部支持，不计17可执行体
- h89–95 `virtual HRESULT CMFMediaBuffer::GetBitmapSource(bool syncChannel, CD3DDeviceLevel1 *pDisplayDevice, IWGXBitmapSource **ppIBitmapSource) = 0`。
- h103–107 `virtual HRESULT CMFMediaBuffer::DoneWithBitmap(void) = 0`。
- h127–131 `virtual HRESULT CMFMediaBuffer::Init(void) = 0`；与cpp87的Init(IDirect3DSurface9*)不是同一重载。
- h167–169 `CMFMediaBuffer::CMFMediaBuffer(const CMFMediaBuffer &)`，private禁止复制仅声明。
- h171–174 `CMFMediaBuffer &CMFMediaBuffer::operator=(const CMFMediaBuffer &)`，private禁止赋值仅声明。
- h114–118 GetContinuity声明回连F036，不按仅声明漏体；其余13声明回连F034。h149 ppv与cpp376 ppvObject仅参数名不同，不造重载。
- h52宏在common/shared/milcom.h53–57实际读取：AddRef、Release、QueryInterface各有函数体，见002。CMILCOMBase的InternalAddRef/Release/QueryInterface及基类构析为M11支持，不复制分母。
- h27 MtExtern为meter支持；cpp21 precomp.hpp、22 mediabuffer.tmh及TRACEF/IFC/IFCN/IFCOOM/EXPECT_SUCCESS/RRETURN、SetInterface/ReleaseInterface、CAVLoader/CD3DLoader和派生类为外部支持，不据此声称配置闭包完整。

## 支持验收（未证不勾）
- [ ] E03-S001 COM基类/设备/加载器引用、初始化失败清理、派生owner闭包验收。
- [ ] E03-S002 buffer锁、长度/容量与SDK内存所有权、并发及错误合同验收。
- [ ] E03-S003 两候选逐方法映射及CandidateOnly反向覆盖验收。
- [ ] E03-S004 配置/生成/架构闭包与E04去重验收。
- [ ] E03全部方法/支持/映射验收及M01父门。

完整分母与父支持Unknown；x86/x64/托管NotRun。Stage3GlobalLocked：全13模块第二阶段全审前不修，之后仍需授权。本次不修改源码/expected、不运行、不委派、不整理artifacts。
