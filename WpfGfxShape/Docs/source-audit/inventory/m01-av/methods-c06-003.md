# C06 方法库存 003：public non-interface及protected段11定义

F023=`src/Microsoft.DotNet.Wpf/src/WpfGfx/core/av/evrpresenter.cpp`；F024=同目录`EvrPresenter.h`。承接[002](methods-c06-002.md)，本页M023–M033；M023–M029历史Reviewed不重计，本批M030–M033四份独立报告已逐份写后立即全文回读，现登记Reviewed。本批第五项M034在[004](methods-c06-004.md)。签名合并空白、去除参数间注释；声明与实现同键去重。

## 完整签名（与签名框同键）

- [x] M01-F023-M023 `HRESULT EvrPresenter::GetSurfaceRenderer(__deref_out IAVSurfaceRenderer **ppIAVSurfaceRenderer)`；Reviewed；[N23](../../reviews/m01-av/M01-C06-M023.md) NeedsEvidence。
- [x] M01-F023-M024 `DWORD EvrPresenter::DisplayWidth(void)`；Reviewed；[N24](../../reviews/m01-av/M01-C06-M024.md) NeedsEvidence。
- [x] M01-F023-M025 `DWORD EvrPresenter::DisplayHeight(void)`；Reviewed；[N25](../../reviews/m01-av/M01-C06-M025.md) NeedsEvidence。
- [x] M01-F023-M026 `void EvrPresenter::AvalonShutdown(void)`；Reviewed；[N26](../../reviews/m01-av/M01-C06-M026.md) NeedsEvidence。
- [x] M01-F023-M027 `HRESULT EvrPresenter::SignalMixer(__in DWORD continuityKey, __in LONGLONG timeToSignal)`；Reviewed；[N27](../../reviews/m01-av/M01-C06-M027.md) NeedsEvidence。
- [x] M01-F023-M028 `HRESULT EvrPresenter::CancelTimer(void)`；Reviewed；[N28](../../reviews/m01-av/M01-C06-M028.md) NeedsEvidence。
- [x] M01-F023-M029 `HRESULT EvrPresenter::NewMixerDevice(__in CD3DDeviceLevel1 *pRenderDevice, __in CD3DDeviceLevel1 *pMixerDevice, __in D3DDEVTYPE devType)`；Reviewed；[N29](../../reviews/m01-av/M01-C06-M029.md) NeedsEvidence。
- [x] M01-F023-M030 `HRESULT EvrPresenter::TimeCallback(__in IMFAsyncResult *pIAsyncResult)`；Reviewed；[N30](../../reviews/m01-av/M01-C06-M030.md) NeedsEvidence。
- [x] M01-F023-M031 `EvrPresenter::EvrPresenter(__in MediaInstance *pMediaInstance, __in UINT resetToken, __in CWmpStateEngine *pWmpStateEngine, __in CDXVAManagerWrapper *pDXVAManagerWrapper)`；Reviewed；[N31](../../reviews/m01-av/M01-C06-M031.md) NeedsEvidence。
- [x] M01-F023-M032 `EvrPresenter::~EvrPresenter()`；Reviewed；[N32](../../reviews/m01-av/M01-C06-M032.md) NeedsEvidence。
- [x] M01-F023-M033 `void * EvrPresenter::GetInterface(__in REFIID riid)`；Reviewed；[N33](../../reviews/m01-av/M01-C06-M033.md) NeedsEvidence。

## 定义边界及头声明去重（含端点）

| methodId尾号 | F023签名 | F023完整定义 | 花括号体 | F024同键声明 |
|---|---|---|---|---|
| M023 | 1150–1154 | 1150–1160 | 1155–1160 | 239–242 |
| M024 | 1172–1176 | 1172–1200 | 1177–1200 | 244–247 |
| M025 | 1211–1215 | 1211–1232 | 1216–1232 | 249–252 |
| M026 | 1246–1250 | 1246–1281 | 1251–1281 | 254–257 |
| M027 | 1293–1298 | 1293–1308 | 1299–1308 | 259–263 |
| M028 | 1319–1323 | 1319–1331 | 1324–1331 | 265–268 |
| M029 | 1344–1353 | 1344–1399 | 1354–1399 | 270–275 |
| M030 | 1413–1417 | 1413–1459 | 1418–1459 | 277–280 |
| M031 | 1470–1476至右括号 | 1470–1498 | 1492–1498 | 313–318 |
| M032 | 1505–1506 | 1505–1514 | 1507–1514 | 320–321，virtual声明 |
| M033 | 1521–1525 | 1521–1573 | 1526–1573 | 323–326 |

M031初始化列表1476–1491已完整审读；M024/M025以实际DisplayWidth/DisplayHeight签名为准，不照搬Member注释。限定类型名+参数类型去重，头声明不增known。

本批本页完整原定义cpp1413–1459、1470–1498、1505–1514、1521–1573及h277–280、313–326实读；直接支持cpp1246–1281、2106–2151、3639–3646及h546–556仅必要局部，不另计Reviewed。candidate IndependentVideoPlaybackOwner.cs1–110、305–431，SystemVideoSample.cs1–85，仅回调、调度、锁、引用和错误必要局部，见N30–N33；不证明全EVR。历史M023–M029原/candidate读取保留在对应独立报告，不重审。

本页known11 / Reviewed11 / NotReviewed0；全局动态计数仅见[唯一索引](../../reviews/m01-av/index.md)，本页不复制。本次已全文回读既有M030–M034五份报告，按报告真实签名核对本页M030–M033四行Reviewed及N30–N33链接；既有登记保留，不重复计数、不重审源码。[真实签名框003](../../checklists/m01-av/methods-c06-003.md)对应十一份独立报告；勾选仅静态交付，本批第五项M034登记于004。

本批止于M034；下一真实未勾M01-F023-M035 `HRESULT EvrPresenter::Flush(void)`，cpp签名1622–1626、完整定义1622–1652、体1627–1652、h575–578。仅清单，不启动审查；调度以[唯一索引](../../reviews/m01-av/index.md)为准。

## 独列支持及未决

- [ ] 4个禁拷贝仅声明：见[types-c06](types-c06.md)，不推缺实现、不计本页known。
- [ ] DECLARE_METERHEAP_CLEAR、5个NOTIMPL_METHOD、STDMETHOD实际展开与配置：Unknown。
- [ ] F025 EvrPresenter.inl归C07；8个inline头声明不重复计数；FlushSamples头h282–285与后页定义同键。
- [ ] precomp.hpp/EvrPresenter.tmh包含链、生成实体与配置变体：Unknown。
- [ ] N23–N33候选映射及问题验收：CandidateOnly / NeedsEvidence，Confirmed0；不推等价、不判缺实现、不修复。
- [x] 本页全部11方法有限静态审查交付；不代表支持、映射或父验收完成。
- [ ] C06及完整M01方法分母：Unknown / MethodInventoryIncomplete。
- [ ] 支持/配置/映射验收及C06/M01/全部13模块第二阶段父验收：Unknown。
- [ ] Stage3GlobalLocked：全13模块第二阶段结束且另获授权前不解锁、不修复。

[展开队列](../../plans/m01-av/c06-expansion-queue.md)不改。x86/x64/托管NotRun；仅串行静态文档，无源码/expected修改、运行、构建测试发布、委派、终端脚本或artifacts整理；写后立即全文回读。
