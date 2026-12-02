# M02-S2-Q08：F013 `composition.cpp` 定义清单

[组入口与支持](methods-q08.md) · [F014 类内与宏签名](methods-q08-f014.md)

F013 定义定位按源顺序编号；下面按合同排批。同一行首方法名与紧邻的上一行返回类型组成定义签名。`h:` 是 F014 配对声明，不加分母；`static`、`virtual`、`override` 和默认参数按声明补记。45 项均已静态 Reviewed，0 项未审；不代表正式验收。条件位置见[支持账](methods-q08.md#pending-evidence)；除列出的函数体条件外，不为条件控制流另计定义。

<a id="construction-next"></a>

## B01 · 构造（静态已审）

- [x] **M02-F013-M001** `CComposition::CComposition(__in MilMarshalType::Enum marshalType)` · cpp:44–54，h:75 · [review](../../reviews/m02-composition/M02-F013-M001.md)。`source=SourceLocated / mapping=NeedsEvidence / review=Reviewed / finding=NeedsEvidence`。

仅该签名及其直接构造边；未审 `Initialize`、析构、宏成员或其他组。

<a id="initialization-next"></a>

## B02 · 初始化（独占，静态已审）
- [x] **M02-F013-M003** `HRESULT CComposition::Initialize()` · cpp:106–144，h:249 · [review](../../reviews/m02-composition/M02-F013-M003.md)。`source=SourceLocated / mapping=NeedsEvidence / review=Reviewed / finding=NeedsEvidence`。

<a id="destruction-next"></a>

## B03 · 析构（独占，静态已审）
- [x] **M02-F013-M002** `virtual CComposition::~CComposition()` · cpp:64–93，h:77 · [review](../../reviews/m02-composition/M02-F013-M002.md)。`source=SourceLocated / mapping=NeedsEvidence / review=Reviewed / finding=NeedsEvidence`。

<a id="shutdown-next"></a>

## B04 · 关闭（独占，静态已审）
- [x] **M02-F013-M041** `void CComposition::CleanupOnShutdown()` · cpp:2305–2340，h:472 · [review](../../reviews/m02-composition/M02-F013-M041.md)。`source=SourceLocated / mapping=NeedsEvidence / review=Reviewed / finding=NeedsEvidence`；四格 `NotRun`。

<a id="notification-release-next"></a>

## B05 · 通知表释放（独占，静态已审）
- [x] **M02-F013-M042** `void CComposition::ReleaseNotificationChannels()` · cpp:2353–2366，h:475 · [review](../../reviews/m02-composition/M02-F013-M042.md)。`source=SourceLocated / mapping=NeedsEvidence / review=Reviewed / finding=NeedsEvidence`；四格 `NotRun`。

<a id="channel-attach-next"></a>

## B06 · 通道接入（独占，静态已审）
- [x] **M02-F013-M034** `HRESULT CComposition::AttachChannel(__in HMIL_CHANNEL hChannel, __in CMilServerChannel *pChannel)` · cpp:1913–1948，h:252–255 · [review](../../reviews/m02-composition/M02-F013-M034.md)。`source=SourceLocated / mapping=NeedsEvidence / review=Reviewed / finding=NeedsEvidence`；四格 `NotRun`。

<a id="channel-detach-next"></a>

## B07 · 通道拆离（独占，静态已审）
- [x] **M02-F013-M035** `HRESULT CComposition::DetachChannel(__in HMIL_CHANNEL hChannel)` · cpp:1962–2017，h:258–260 · [review](../../reviews/m02-composition/M02-F013-M035.md)。`source=SourceLocated / mapping=NeedsEvidence / review=Reviewed / finding=NeedsEvidence`；四格 `NotRun`。

<a id="channel-query-next"></a>

## B08 · 通道查询（独占，静态已审）
- [x] **M02-F013-M036** `HRESULT CComposition::GetAttachedChannel(__in HMIL_CHANNEL hChannel, __out CMilServerChannel **ppChannel)` · cpp:2030–2055，h:263–266 · [review](../../reviews/m02-composition/M02-F013-M036.md)。`source=SourceLocated / mapping=NeedsEvidence / review=Reviewed / finding=NeedsEvidence`；四格 `NotRun`。

<a id="partition-command-next"></a>

## B09 · 分区命令入口（独占，静态已审）
- [x] **M02-F013-M004** `HRESULT CComposition::ProcessPartitionCommand(__in_ecount(1) CMilCommandBatch* pBatch, __in bool fProcessBatchCommands)` · cpp:156–157（本体 161–217），h:275–278 · [review](../../reviews/m02-composition/M02-F013-M004.md)。`source=SourceLocated / mapping=NeedsEvidence / review=Reviewed / finding=NeedsEvidence`；四格 `NotRun`。

<a id="command-batch-next"></a>

## B10 · 命令批入口（独占，静态已审）
- [x] **M02-F013-M005** `HRESULT CComposition::ProcessCommandBatch(__in_ecount(1) CMilCommandBatch* pBatch)` · cpp:230–233（真实方法体 234–510），h:281–283 · [review](../../reviews/m02-composition/M02-F013-M005.md)。`source=SourceLocated / mapping=NeedsEvidence / review=Reviewed / finding=NeedsEvidence`；四格 `NotRun`。条件与生成包含见支持账。

<a id="policy-command-next"></a>

## B11 · 策略命令（静态已审）
- [x] **M02-F013-M020** `HRESULT CComposition::Partition_NotifyPolicyChangeForNonInteractiveMode(__in CMilServerChannel *pChannel, __in CMilSlaveHandleTable *pHandleTable, __in const MILCMD_PARTITION_NOTIFYPOLICYCHANGEFORNONINTERACTIVEMODE* pCmd)` · cpp:1219–1231，h:389–393 · [review](../../reviews/m02-composition/M02-F013-M020.md)。`source=SourceLocated / mapping=NeedsEvidence / review=Reviewed / finding=NeedsEvidence`；四格 `NotRun`。

<a id="notification-registration-next"></a>

## B12 · 通知登记（独占，静态已审）
- [x] **M02-F013-M021** `HRESULT CComposition::Partition_RegisterForNotifications(__in CMilServerChannel *pChannel, __in CMilSlaveHandleTable *pHandleTable, __in const MILCMD_PARTITION_REGISTERFORNOTIFICATIONS *pCmd)` · cpp:1241–1245（真实方法体 1246–1285），h:395–399 · [review](../../reviews/m02-composition/M02-F013-M021.md)。`source=SourceLocated / mapping=NeedsEvidence / review=Reviewed / finding=NeedsEvidence`；四格 `NotRun`。

<a id="destroy-channel-resources-next"></a>

## B13 · 销毁通道资源（独占，静态已审）
- [x] **M02-F013-M022** `HRESULT CComposition::Transport_DestroyResourcesOnChannel(__in CMilServerChannel* pChannel, __in CMilSlaveHandleTable* pHandleTable, __in const MILCMD_TRANSPORT_DESTROYRESOURCESONCHANNEL* pCmd)` · cpp:1306–1310（真实方法体 1311–1320），h:401–405 · [review](../../reviews/m02-composition/M02-F013-M022.md)。`source=SourceLocated / mapping=NeedsEvidence / review=Reviewed / finding=NeedsEvidence`；四格 `NotRun`。

<a id="sync-flush-next"></a>

## B14 · 同步刷新命令（独占，静态已审）
- [x] **M02-F013-M023** `HRESULT CComposition::Transport_SyncFlush(__in CMilServerChannel* pChannel, __in CMilSlaveHandleTable* pHandleTable, __in const MILCMD_TRANSPORT_SYNCFLUSH* pCmd)` · cpp:1342–1346（真实方法体 1347–1360），h:407–411 · [review](../../reviews/m02-composition/M02-F013-M023.md)。`source=SourceLocated / mapping=NeedsEvidence / review=Reviewed / finding=NeedsEvidence`；四格 `NotRun`。

<a id="delete-resource-next"></a>

## B15 · 删除资源（独占，静态已审）
- [x] **M02-F013-M024** `HRESULT CComposition::Channel_DeleteResource(__in CMilServerChannel* pChannel, __in CMilSlaveHandleTable* pHandleTable, __in const MILCMD_CHANNEL_DELETERESOURCE* pCmd)` · cpp:1377（真实方法体 1382–1437），h:413–417 · [review](../../reviews/m02-composition/M02-F013-M024.md)。`source=SourceLocated / mapping=NeedsEvidence / review=Reviewed / finding=NeedsEvidence`；四格 `NotRun`。

<a id="create-resource-next"></a>

## B16 · 创建资源（独占，静态已审）
- [x] **M02-F013-M025** `HRESULT CComposition::Channel_CreateResource(__in CMilServerChannel* pChannel, __in CMilSlaveHandleTable* pHandleTable, __in const MILCMD_CHANNEL_CREATERESOURCE* pCmd)` · cpp:1453–1457（真实方法体 1458–1509），h:419–423 · [review](../../reviews/m02-composition/M02-F013-M025.md)。`source=SourceLocated / mapping=NeedsEvidence / review=Reviewed / finding=NeedsEvidence`；四格 `NotRun`。

<a id="duplicate-handle-next"></a>

## B17 · 复制句柄（独占，静态已审）
- [x] **M02-F013-M026** `HRESULT CComposition::Channel_DuplicateHandle(__in CMilServerChannel* pChannel, __in CMilSlaveHandleTable* pHandleTable, __in const MILCMD_CHANNEL_DUPLICATEHANDLE* pCmd)` · cpp:1521–1525（真实方法体 1526–1552），h:425–429 · [review](../../reviews/m02-composition/M02-F013-M026.md)。`source=SourceLocated / mapping=NeedsEvidence / review=Reviewed / finding=NeedsEvidence`；四格 `NotRun`。

<a id="request-tier-next"></a>

## B18 · 查询能力（独占，静态已审）
- [x] **M02-F013-M027** `HRESULT CComposition::Channel_RequestTier(__in CMilServerChannel* pChannel, __in CMilSlaveHandleTable* pHandleTable, __in const MILCMD_CHANNEL_REQUESTTIER* pCmd)` · cpp:1566–1571（真实方法体 1572–1634），h:432–436 · [review](../../reviews/m02-composition/M02-F013-M027.md)。`source=SourceLocated / mapping=NeedsEvidence / review=Reviewed / finding=NeedsEvidence`；四格 `NotRun`。

<a id="vblank-sync-mode-next"></a>

## B19 · 垂直同步命令（独占，静态已审）
- [x] **M02-F013-M028** `HRESULT CComposition::Partition_SetVBlankSyncMode(__in CMilServerChannel* pChannel, __in CMilSlaveHandleTable* pHandleTable, __in const MILCMD_PARTITION_SETVBLANKSYNCMODE* pCmd)` · cpp:1649–1653（真实方法体 1654–1668），h:438–442 · [review](../../reviews/m02-composition/M02-F013-M028.md)。`source=SourceLocated / mapping=NeedsEvidence / review=Reviewed / finding=NeedsEvidence`；四格 `NotRun`。

<a id="notify-present-next"></a>

## B20 · 呈现通知命令（独占，静态已审）
- [x] **M02-F013-M029** `HRESULT CComposition::Partition_NotifyPresent(__in CMilServerChannel* pChannel, __in CMilSlaveHandleTable* pHandleTable, __in const MILCMD_PARTITION_NOTIFYPRESENT* pCmd)` · cpp:1684–1688（真实方法体 1689–1695），h:444–448 · [review](../../reviews/m02-composition/M02-F013-M029.md)。`source=SourceLocated / mapping=NeedsEvidence / review=Reviewed / finding=NeedsEvidence`；四格 `NotRun`。

<a id="glyph-run-create-next"></a>

## B21 · 字形命令（独占，静态已审）
- [x] **M02-F013-M030** `HRESULT CComposition::GlyphRun_Create(__in CMilServerChannel* pChannel, __in CMilSlaveHandleTable* pHandleTable, __in const MILCMD_GLYPHRUN_CREATE* pCmd, __in_bcount(cbPayload) LPCVOID pcvPayload, UINT cbPayload)` · cpp:1712–1718（真实方法体 1719–1781），h:450–456 · [review](../../reviews/m02-composition/M02-F013-M030.md)。`source=SourceLocated / mapping=NeedsEvidence / review=Reviewed / finding=NeedsEvidence`；四格 `NotRun`。

<a id="hwnd-target-create-next"></a>

## B22 · HWND 目标命令（独占，静态已审）
- [x] **M02-F013-M031** `HRESULT CComposition::HwndTarget_Create(__in CMilServerChannel* pChannel, __in CMilSlaveHandleTable* pHandleTable, __in const MILCMD_HWNDTARGET_CREATE* pCmd)` · cpp:1799–1803（真实方法体 1804–1838），h:458–462 · [review](../../reviews/m02-composition/M02-F013-M031.md)。`source=SourceLocated / mapping=NeedsEvidence / review=Reviewed / finding=NeedsEvidence`；四格 `NotRun`。

<a id="generic-target-create-next"></a>

## B23 · 通用目标命令（独占，静态已审）
- [x] **M02-F013-M032** `HRESULT CComposition::GenericTarget_Create(__in CMilServerChannel* pChannel, __in CMilSlaveHandleTable* pHandleTable, __in const MILCMD_GENERICTARGET_CREATE* pCmd)` · cpp:1852–1853 入口（签名 1852–1857，真实方法体 1858–1881），h:464–468 · [review](../../reviews/m02-composition/M02-F013-M032.md)。`source=SourceLocated / mapping=NeedsEvidence / review=Reviewed / finding=NeedsEvidence`；四格 `NotRun`。

<a id="release-resource-next"></a>

## B24 · 资源释放（独占，静态已审）
- [x] **M02-F013-M044** `static HRESULT CComposition::ReleaseResource(__in_ecount(1) CMilSlaveHandleTable *pHandleTable, __in HMIL_RESOURCE hResource, __in_ecount(1) CMilSlaveResource *pResource, bool fShutdownCleanup)` · cpp:2433–2434 入口（签名 2433–2439，真实方法体 2440–2473），h:215–220 · [review](../../reviews/m02-composition/M02-F013-M044.md)。`source=SourceLocated / mapping=NeedsEvidence / review=Reviewed / finding=NeedsEvidence`；四格 `NotRun`。

<a id="compose-next"></a>

## B25 · 合成入口（独占，静态已审）
- [x] **M02-F013-M009** `HRESULT CComposition::Compose(__out_ecount(1) bool *pfPresentNeeded) override` · cpp:775 入口（签名 774–777，真实方法体 778–826），h:145–147 · [review](../../reviews/m02-composition/M02-F013-M009.md)。`source=SourceLocated / mapping=NeedsEvidence / review=Reviewed / finding=NeedsEvidence`；四格 `NotRun`。

<a id="process-composition-next"></a>

## B26 · 合成处理（独占，静态已审）
- [x] **M02-F013-M008** `HRESULT CComposition::ProcessComposition(__out_ecount(1) bool *pfPresentNeeded)` · cpp:599 入口（签名 599–601，真实方法体 602–762），h:287–289 · [review](../../reviews/m02-composition/M02-F013-M008.md)。`source=SourceLocated / mapping=NeedsEvidence / review=Reviewed / finding=NeedsEvidence`；四格 `NotRun`。

<a id="begin-process-video-next"></a>

## B27 · 视频开始（独占，静态已审）
- [x] **M02-F013-M006** `HRESULT CComposition::BeginProcessVideo(__in_ecount(1) bool displaySetChanged)` · cpp:525 入口（签名 524–527，真实方法体 528–565），h:268–270 · [review](../../reviews/m02-composition/M02-F013-M006.md)。`source=SourceLocated / mapping=NeedsEvidence / review=Reviewed / finding=NeedsEvidence`；四格 `NotRun`。

<a id="end-process-video-next"></a>

## B28 · 视频结束（独占，静态已审）
- [x] **M02-F013-M007** `void CComposition::EndProcessVideo()` · cpp:579–580 签名、581–586 方法体，h:272 · [review](../../reviews/m02-composition/M02-F013-M007.md)。`source=SourceLocated / mapping=NeedsEvidence / review=Reviewed / finding=NeedsEvidence`；四格 `NotRun`。

<a id="video-registration-next"></a>

## B29 · 视频登记与移除（静态已审）
- [x] **M02-F013-M014** `HRESULT CComposition::RegisterVideo(__in_ecount(1) CMilSlaveVideo *pVideo)` · cpp:1081–1084 签名、1085–1096 体，h:170；`DBG`:1090 · [review](../../reviews/m02-composition/M02-F013-M014-M015.md)。`source=SourceLocated / mapping=NeedsEvidence / review=Reviewed / finding=NeedsEvidence`；四格 `NotRun`。
- [x] **M02-F013-M015** `void CComposition::UnregisterVideo(__in_ecount(1) CMilSlaveVideo *pVideo)` · cpp:1109–1112 签名、1113–1123 体，h:172；`DBG`:1119 · [review](../../reviews/m02-composition/M02-F013-M014-M015.md)。`source=SourceLocated / mapping=NeedsEvidence / review=Reviewed / finding=NeedsEvidence`；四格 `NotRun`。

<a id="manager-access-next"></a>

## B30 · 管理器借用访问（静态已审）
- [x] **M02-F013-M016** `CVisualCacheManager* CComposition::GetVisualCacheManagerNoRef()` · cpp:1135–1136 签名、1137–1140 体，h:234 · [review](../../reviews/m02-composition/M02-F013-M016-M017.md)。`source=SourceLocated / mapping=NeedsEvidence / review=Reviewed / finding=NeedsEvidence`；四格 `NotRun`。
- [x] **M02-F013-M017** `CRenderTargetManager* CComposition::GetRenderTargetManagerNoRef()` · cpp:1152–1153 签名、1154–1157 体，h:236 · [review](../../reviews/m02-composition/M02-F013-M016-M017.md)。`source=SourceLocated / mapping=NeedsEvidence / review=Reviewed / finding=NeedsEvidence`；四格 `NotRun`。

<a id="render-next"></a>

## B31 · 渲染（独占，静态已审）
- [x] **M02-F013-M010** `HRESULT CComposition::Render(__out_ecount(1) bool *pfPresentNeeded)` · cpp:840–843 签名、844–871 体，h:292–294 · [review](../../reviews/m02-composition/M02-F013-M010.md)。`source=SourceLocated / mapping=NeedsEvidence / review=Reviewed / finding=NeedsEvidence`；四格 `NotRun`。

<a id="wait-vblank-next"></a>

## B32 · 垂直同步等待（静态已审）
- [x] **M02-F013-M033** `HRESULT CComposition::WaitForVBlank() override` · cpp:1893 签名、1894–1900 体，h:149 · [review](../../reviews/m02-composition/M02-F013-M033.md)。`source=SourceLocated / mapping=NeedsEvidence / review=Reviewed / finding=NeedsEvidence`；四格 `NotRun`。

<a id="present-next"></a>

## B33 · 呈现（独占，静态已审）
- [x] **M02-F013-M013** `HRESULT CComposition::Present(__in_ecount(1) CPartitionManager* pPartitionManager) override` · cpp:971–974 签名、975–1068 体，h:152–154；`DEBUG`:1053 · [review](../../reviews/m02-composition/q08-presentation-timing-contract.md#b33-present-static-evidence)。`source=SourceLocated / mapping=NeedsEvidence / review=Reviewed / finding=NeedsEvidence`；四格 `NotRun`。

<a id="rendering-status-next"></a>

## B34 · 渲染状态分类（静态已审）
- [x] **M02-F013-M011** `static CComposition::RENDERING_STATUS CComposition::RenderingStatusFromHr(HRESULT hr)` · cpp:884–885 签名、886–910 体，h:180–192 · [review](../../reviews/m02-composition/M02-F013-M011.md)。`source=SourceLocated / mapping=NeedsEvidence / review=Reviewed / finding=NeedsEvidence`；四格 `NotRun`。

<a id="process-rendering-status-next"></a>

## B35 · 渲染状态处理（独占，静态已审）
- [x] **M02-F013-M039** `void CComposition::ProcessRenderingStatus(RENDERING_STATUS status)` · cpp:2224–2225 签名、2226–2271 体，h:190；`DBG`:2257 · [review](../../reviews/m02-composition/M02-F013-M039.md)。`source=SourceLocated / mapping=NeedsEvidence / review=Reviewed / finding=NeedsEvidence`；四格 `NotRun`。

<a id="render-notification-next"></a>

## B36 · 通知装配与分发（静态已审）
- [x] **M02-F013-M012** `HRESULT CComposition::NotifyRenderStatus(__in HRESULT hrRender)` · cpp:942–945 签名、946–958 体，h:194 · [review](../../reviews/m02-composition/M02-F013-M012-M040.md)。`source=SourceLocated / mapping=NeedsEvidence / review=Reviewed / finding=NeedsEvidence`；四格 `NotRun`。
- [x] **M02-F013-M040** `HRESULT CComposition::NotifyHelper(__in_ecount(1) MIL_MESSAGE *pMessage)` · cpp:2281–2282 签名、2283–2293 体，h:296 · [review](../../reviews/m02-composition/M02-F013-M012-M040.md)。`source=SourceLocated / mapping=NeedsEvidence / review=Reviewed / finding=NeedsEvidence`；四格 `NotRun`。

<a id="notify-present-listeners-next"></a>

## B37 · 呈现回告（独占，静态已审）
- [x] **M02-F013-M043** `void CComposition::NotifyPresentListeners(MilPresentationResults::Enum ePresentationResults, UINT uiRefreshRate, QPC_TIME qpcPresentationTime)` · cpp:2379–2384 签名、2385–2421 体，h:478–482 · [review](../../reviews/m02-composition/q08-presentation-timing-contract.md#b37-notify-present-listeners-static-evidence)。`source=SourceLocated / mapping=NeedsEvidence / review=Reviewed / finding=NeedsEvidence`；四格 `NotRun`。

<a id="notify-tier-change-next"></a>

## B38 · 等级回告（静态已审）
- [x] **M02-F013-M045** `void CComposition::NotifyTierChange()` · cpp:2485–2486 签名、2487–2502 体，h:484 · [review](../../reviews/m02-composition/M02-F013-M045.md)。`source=SourceLocated / mapping=NeedsEvidence / review=Reviewed / finding=NeedsEvidence`；四格 `NotRun`。

<a id="etw-registration-next"></a>

## B39 · ETW 登记与移除（静态已审）
- [x] **M02-F013-M018** `HRESULT CComposition::AddEtwEvent(__in_ecount(1) CSlaveEtwEventResource *pEtwEvent)` · cpp:1169–1172 签名、1173–1175 体，h:205–207 · [review](../../reviews/m02-composition/M02-F013-M018-M019.md)。`source=SourceLocated / mapping=NeedsEvidence / review=Reviewed / finding=NeedsEvidence`；四格 `NotRun`。
- [x] **M02-F013-M019** `void CComposition::RemoveEtwEvent(__in_ecount(1) CSlaveEtwEventResource *pEtwEvent)` · cpp:1195–1198 签名、1199–1201 体，h:210–212 · [review](../../reviews/m02-composition/M02-F013-M018-M019.md)。`source=SourceLocated / mapping=NeedsEvidence / review=Reviewed / finding=NeedsEvidence`；四格 `NotRun`。

<a id="flush-channels-next"></a>

## B40 · 通道刷新（独占，静态已审）
- [x] **M02-F013-M037** `void CComposition::FlushChannels(bool fForceAllChannels = false) override` · cpp:2073–2076 签名、2077–2123 体，h:156–158（默认值仅声明） · [review](../../reviews/m02-composition/M02-F013-M037.md)。`source=SourceLocated / mapping=NeedsEvidence / review=Reviewed / finding=NeedsEvidence`；四格 `NotRun`。

<a id="notify-zombie-next"></a>

## B41 · 僵死分区通知（独占，静态已审）
- [x] **M02-F013-M038** `HRESULT CComposition::NotifyPartitionIsZombie() override` · cpp:2137–2138 签名、2139–2213 体，h:163 · [review](../../reviews/m02-composition/M02-F013-M038.md)。`source=SourceLocated / mapping=NeedsEvidence / review=Reviewed / finding=NeedsEvidence`；四格 `NotRun`。

F013 45/45 仅表示静态签名审查完成；支持与映射正式验收仍待证。Q08 后继见[权威续接](../../reviews/m01-av/index.md#stage2-evidence-blocker)。
