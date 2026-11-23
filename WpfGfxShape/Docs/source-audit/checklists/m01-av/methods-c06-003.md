# C06 签名框 003：M023–M033（全部有限静态Reviewed）

[执行规则](../rules.md)；[库存003及逐项边界](../../inventory/m01-av/methods-c06-003.md)；[类型/支持](../../inventory/m01-av/types-c06.md)；[唯一展开队列](../../plans/m01-av/c06-expansion-queue.md)；[唯一索引](../../reviews/m01-av/index.md)。
F023=`src/Microsoft.DotNet.Wpf/src/WpfGfx/core/av/evrpresenter.cpp`；F024=同目录`EvrPresenter.h`。历史M023–M029保持Reviewed、不重计；本次全文读取既有M030–M034五报告并核对真实签名，仅登记本页M030–M033四项Reviewed，第五项M034见004。不读取新源码、不新增行为结论。头声明和实现共用methodId，不重复计known；勾选不代表等价或验收。

## 完整签名与源码边界

- [x] M01-F023-M023 `HRESULT EvrPresenter::GetSurfaceRenderer(__deref_out IAVSurfaceRenderer **ppIAVSurfaceRenderer)`；Reviewed；[独立报告/N23](../../reviews/m01-av/M01-C06-M023.md) NeedsEvidence。
  - cpp签名1150–1154；完整定义1150–1160；体1155–1160；h239–242。
- [x] M01-F023-M024 `DWORD EvrPresenter::DisplayWidth(void)`；Reviewed；[独立报告/N24](../../reviews/m01-av/M01-C06-M024.md) NeedsEvidence。
  - cpp签名1172–1176；完整定义1172–1200；体1177–1200；h244–247。
- [x] M01-F023-M025 `DWORD EvrPresenter::DisplayHeight(void)`；Reviewed；[独立报告/N25](../../reviews/m01-av/M01-C06-M025.md) NeedsEvidence。
  - cpp签名1211–1215；完整定义1211–1232；体1216–1232；h249–252。
- [x] M01-F023-M026 `void EvrPresenter::AvalonShutdown(void)`；Reviewed；[独立报告/N26](../../reviews/m01-av/M01-C06-M026.md) NeedsEvidence。
  - cpp签名1246–1250；完整定义1246–1281；体1251–1281；h254–257。
- [x] M01-F023-M027 `HRESULT EvrPresenter::SignalMixer(__in DWORD continuityKey, __in LONGLONG timeToSignal)`；Reviewed；[独立报告/N27](../../reviews/m01-av/M01-C06-M027.md) NeedsEvidence。
  - cpp签名1293–1298；完整定义1293–1308；体1299–1308；h259–263。
- [x] M01-F023-M028 `HRESULT EvrPresenter::CancelTimer(void)`；Reviewed；[独立报告/N28](../../reviews/m01-av/M01-C06-M028.md) NeedsEvidence。
  - cpp签名1319–1323；完整定义1319–1331；体1324–1331；h265–268。
- [x] M01-F023-M029 `HRESULT EvrPresenter::NewMixerDevice(__in CD3DDeviceLevel1 *pRenderDevice, __in CD3DDeviceLevel1 *pMixerDevice, __in D3DDEVTYPE devType)`；Reviewed；[独立报告/N29](../../reviews/m01-av/M01-C06-M029.md) NeedsEvidence。
  - cpp签名1344–1353；完整定义1344–1399；体1354–1399；h270–275；参数间注释不属于签名。
- [x] M01-F023-M030 `HRESULT EvrPresenter::TimeCallback(__in IMFAsyncResult *pIAsyncResult)`；Reviewed；[独立报告/N30](../../reviews/m01-av/M01-C06-M030.md) NeedsEvidence。
  - cpp签名1413–1417；完整定义1413–1459；体1418–1459；h277–280。
- [x] M01-F023-M031 `EvrPresenter::EvrPresenter(__in MediaInstance *pMediaInstance, __in UINT resetToken, __in CWmpStateEngine *pWmpStateEngine, __in CDXVAManagerWrapper *pDXVAManagerWrapper)`；Reviewed；[独立报告/N31](../../reviews/m01-av/M01-C06-M031.md) NeedsEvidence。
  - cpp签名1470–1476至参数右括号；初始化列表1476–1491；完整定义1470–1498；体1492–1498；h313–318。
- [x] M01-F023-M032 `EvrPresenter::~EvrPresenter()`；Reviewed；[独立报告/N32](../../reviews/m01-av/M01-C06-M032.md) NeedsEvidence。
  - cpp签名1505–1506；完整定义1505–1514；体1507–1514；h320–321含virtual，不另造定义。
- [x] M01-F023-M033 `void * EvrPresenter::GetInterface(__in REFIID riid)`；Reviewed；[独立报告/N33](../../reviews/m01-av/M01-C06-M033.md) NeedsEvidence。
  - cpp签名1521–1525；完整定义1521–1573；体1526–1573；h323–326。

原件与candidate历史读取范围、合同及未决证据保留在各独立报告，本次只全文核对报告与库存，不重读源码、不证明全EVR。M031完整签名含四个参数，初始化列表范围保留；M033保留真实返回类型void *。

本页known11 / Reviewed11 / NotReviewed0，十一真实方法框均附独立报告；全局动态计数仅见[唯一索引](../../reviews/m01-av/index.md)，不复制。仅静态交付登记，known不增加。

## 支持及父门（不计本页known）

- [ ] 4个禁拷贝仅声明：types独列，不据此推缺实现。
- [ ] F025 inline及8个头声明：归C07，不读取、不重复计C06；FlushSamples头h282–285留后续定义配对。
- [ ] 宏支持：DECLARE_METERHEAP_CLEAR、5个NOTIMPL_METHOD、STDMETHOD实际配置Unknown。
- [ ] 包含链、生成实体、配置变体：Unknown。
- [ ] N23–N33映射及问题验收：CandidateOnly / NeedsEvidence，Confirmed0，未证等价、未判缺实现、不修复。
- [x] 本页全部11方法有限静态审查交付；不代表支持、映射或父验收完成。
- [ ] C06完整目录及支持闭包：Unknown / MethodInventoryIncomplete。
- [ ] 完整M01方法分母：Unknown。
- [ ] 支持/候选问题验收、C06/M01及全13模块第二阶段父验收：Unknown，未完成。
- [ ] 第三阶段GlobalStage3Locked（台账Stage3GlobalLocked），全13模块第二阶段全部结束且另获授权前不解锁、不修复。

本批止于M034；下一真实未勾在[签名框004](methods-c06-004.md)：M01-F023-M035 `HRESULT EvrPresenter::Flush(void)`；签名1622–1626、定义1622–1652、体1627–1652、h575–578。仅清单，不启动审查；调度以唯一索引为准。

x86/x64/托管NotRun；仅串行静态文档，无源码/expected修改、委派、终端脚本、运行、构建测试发布、修复或artifacts整理；queue不改。写后立即全文回读。
