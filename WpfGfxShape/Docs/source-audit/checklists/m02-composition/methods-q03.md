# M02-S2-Q03：客户端通道签名（F004）

[组复选框](checklist-001.md#q03) · [原队列](../../plans/m02-composition/queue-001.md#L14) · [物理清单](../../inventory/m02-composition/files-001.md#L16) · [F005 签名及支持/候选](methods-q03-f005.md) · [规则](../rules.md) · [动态索引](../../reviews/m01-av/index.md#stage2-evidence-blocker)

唯一 owner：M02 / A / Q03。原路径前缀 `src/Microsoft.DotNet.Wpf/src/WpfGfx/core/uce/`；F004 `clientchannel.cpp`:1–1071，F005 `clientchannel.h`:1–253。原队列无预置 methodId；本次按物理文件和定义顺序编号。43 个独立定义（F004 25、F005 18），Q03 静态 Reviewed 43/43、未审 0（方法账完结，非正式组验收）；本页 F004 静态 Reviewed 25/25、未审 0。F005 与下列 25 项配对的声明不另计；括号后闭合行是定义/声明范围。无本地函数体预处理变体；配置间接影响和非方法支持另见续页。各方法状态见签名与独立报告；x86 Managed / x64 Managed / x86 Native / x64 Native 四格 NotRun；Stage3GlobalLocked。

## F004 独立定义（M02-F004- 前缀）

<a id="m001"></a>

- [x] **M02-F004-M001** `CMilChannel::CMilChannel(__in_ecount(1) CMilConnection *pConnection, HMIL_CHANNEL hChannel)` — F004:52–73；F005:54–57（私有声明）。[静态审查](../../reviews/m02-composition/M02-F004-M001.md)：`source=SourceLocated / mapping=NeedsEvidence / review=Reviewed / finding=NeedsEvidence`。
<a id="m002"></a>

- [x] **M02-F004-M002** `HRESULT CMilChannel::Initialize()` — F004:85–95；F005:59（私有声明）。[静态审查](../../reviews/m02-composition/M02-F004-M002.md)：`source=SourceLocated / mapping=NeedsEvidence / review=Reviewed / finding=NeedsEvidence`。
<a id="m003"></a>

- [x] **M02-F004-M003** `CMilChannel::~CMilChannel()` — F004:107–127；F005:61（私有声明）。[静态审查](../../reviews/m02-composition/M02-F004-M003.md)：`source=SourceLocated / mapping=NeedsEvidence / review=Reviewed / finding=NeedsEvidence`。
<a id="m004"></a>

- [x] **M02-F004-M004** `HRESULT CMilChannel::CreateOrAddRefOnChannel(MIL_RESOURCE_TYPE type, IN OUT HMIL_RESOURCE *ph)` — F004:142–169；F005:73–76。[静态审查](../../reviews/m02-composition/M02-F004-M004.md)：`source=SourceLocated / mapping=NeedsEvidence / review=Reviewed / finding=NeedsEvidence`。
<a id="m005"></a>

- [x] **M02-F004-M005** `HRESULT CMilChannel::DuplicateHandle(HMIL_RESOURCE hOriginal, __in_ecount(1) CMilChannel *pTargetChannel, __out_ecount(1) HMIL_RESOURCE *phDuplicate)` — F004:198–241；F005:78–82。[静态审查](../../reviews/m02-composition/M02-F004-M005.md)：`source=SourceLocated / mapping=NeedsEvidence / review=Reviewed / finding=NeedsEvidence`。
<a id="m006"></a>

- [x] **M02-F004-M006** `HRESULT CMilChannel::ReleaseOnChannel(HMIL_RESOURCE h, __out_ecount_opt(1) BOOL *pfDeleted)` — F004:255–276；F005:84–87。[静态审查](../../reviews/m02-composition/M02-F004-M006.md)：`source=SourceLocated / mapping=NeedsEvidence / review=Reviewed / finding=NeedsEvidence`。
<a id="m007"></a>

- [x] **M02-F004-M007** `HRESULT CMilChannel::GetRefCount(HMIL_RESOURCE h, __out_ecount_opt(1) UINT *pcRefs)` — F004:289–310；F005:89–92。[静态审查](../../reviews/m02-composition/M02-F004-M007.md)：`source=SourceLocated / mapping=NeedsEvidence / review=Reviewed / finding=NeedsEvidence`。

<a id="m008"></a>

- [x] **M02-F004-M008** `HRESULT CMilChannel::SendCommand(__in_bcount(cbSize) PVOID pvCommand, UINT cbSize, bool sendInSeparateBatch)` — F004:328–363；F005:94–98（声明为 `bool sendInNewBatch = false`，同一参数位）。[静态审查](../../reviews/m02-composition/M02-F004-M008.md)：`source=SourceLocated / mapping=NeedsEvidence / review=Reviewed / finding=NeedsEvidence`。
<a id="m009"></a>

- [x] **M02-F004-M009** `HRESULT CMilChannel::BeginCommand(__in_bcount(cbSize) PVOID pvCommand, UINT cbSize, UINT cbExtra)` — F004:378–440；F005:100–104。[静态审查](../../reviews/m02-composition/M02-F004-M009.md)：`source=SourceLocated / mapping=NeedsEvidence / review=Reviewed / finding=NeedsEvidence`。
<a id="m010"></a>

- [x] **M02-F004-M010** `HRESULT CMilChannel::AppendCommandData(__in_bcount(cbSize) VOID *pvData, UINT cbSize)` — F004:453–474；F005:106–109（`void`/`VOID` 同型）。[静态审查](../../reviews/m02-composition/M02-F004-M010.md)：`source=SourceLocated / mapping=NeedsEvidence / review=Reviewed / finding=NeedsEvidence`。

<a id="m011"></a>

- [x] **M02-F004-M011** `HRESULT CMilChannel::EndCommand()` — F004:487–507；F005:111。[静态审查](../../reviews/m02-composition/M02-F004-M011.md)：`source=SourceLocated / mapping=NeedsEvidence / review=Reviewed / finding=NeedsEvidence`。
<a id="m012"></a>

- [x] **M02-F004-M012** `HRESULT CMilChannel::CloseBatch()` — F004:519–544；F005:113。[静态审查](../../reviews/m02-composition/M02-F004-M012.md)：`source=SourceLocated / mapping=NeedsEvidence / review=Reviewed / finding=NeedsEvidence`。
<a id="m013"></a>

- [x] **M02-F004-M013** `HRESULT CMilChannel::Commit()` — F004:557–575；F005:118。[静态审查](../../reviews/m02-composition/M02-F004-M013.md)：`source=SourceLocated / mapping=NeedsEvidence / review=Reviewed / finding=NeedsEvidence`。
<a id="m014"></a>

- [x] **M02-F004-M014** `HRESULT CMilChannel::EnsureSize(UINT cbSize)` — F004:588–609；F005:192（私有声明）。[静态审查](../../reviews/m02-composition/M02-F004-M014.md)：`source=SourceLocated / mapping=NeedsEvidence / review=Reviewed / finding=NeedsEvidence`。
<a id="m015"></a>

- [x] **M02-F004-M015** `HRESULT CMilChannel::EnsureRecorder()` — F004:621–635；F005:199（私有声明）。[静态审查](../../reviews/m02-composition/M02-F004-M015.md)：`source=SourceLocated / mapping=NeedsEvidence / review=Reviewed / finding=NeedsEvidence`。
<a id="m016-m018"></a>

- [x] **M02-F004-M016** `HRESULT CMilChannel::BeginItem()` — F004:647–652；F005:187。[静态审查](../../reviews/m02-composition/M02-F004-M016-M018.md)：`source=SourceLocated / mapping=NeedsEvidence / review=Reviewed / finding=NeedsEvidence`。
- [x] **M02-F004-M017** `HRESULT CMilChannel::AddItemData(__in_bcount(cbSize) VOID *pData, UINT cbSize)` — F004:664–672；F005:188（`void`/`VOID` 同型）。[静态审查](../../reviews/m02-composition/M02-F004-M016-M018.md)：`source=SourceLocated / mapping=NeedsEvidence / review=Reviewed / finding=NeedsEvidence`。
- [x] **M02-F004-M018** `HRESULT CMilChannel::EndItem()` — F004:684–689；F005:189。[静态审查](../../reviews/m02-composition/M02-F004-M016-M018.md)：`source=SourceLocated / mapping=NeedsEvidence / review=Reviewed / finding=NeedsEvidence`。
<a id="m019"></a>

- [x] **M02-F004-M019** `HRESULT CMilChannel::SetNotificationWindow(HWND hwnd, UINT message)` — F004:706–715；F005:147。[静态审查](../../reviews/m02-composition/M02-F004-M019.md)：`source=SourceLocated / mapping=NeedsEvidence / review=Reviewed / finding=NeedsEvidence`。
<a id="m020"></a>

- [x] **M02-F004-M020** `HRESULT CMilChannel::Create(__in_ecount(1) CMilConnection *pConnection, HMIL_CHANNEL hChannel, __out_ecount(1) CMilChannel **ppChannel)` — F004:728–759；F005:67–71（`static` 声明）。[静态审查](../../reviews/m02-composition/M02-F004-M020.md)：`source=SourceLocated / mapping=NeedsEvidence / review=Reviewed / finding=NeedsEvidence`。
<a id="m021"></a>

- [x] **M02-F004-M021** `HRESULT CMilChannel::Destroy()` — F004:772–796；F005:167。[静态审查](../../reviews/m02-composition/M02-F004-M021.md)：`source=SourceLocated / mapping=NeedsEvidence / review=Reviewed / finding=NeedsEvidence`。
<a id="m022"></a>

- [x] **M02-F004-M022** `HRESULT CMilChannel::SyncFlush()` — F004:811–842；F005:169。[静态审查](../../reviews/m02-composition/M02-F004-M022.md)：`source=SourceLocated / mapping=NeedsEvidence / review=Reviewed / finding=NeedsEvidence`；四格 NotRun。
<a id="m023"></a>

- [x] **M02-F004-M023** `HRESULT CMilChannel::PostMessageToChannel(__in_ecount(1) const MIL_MESSAGE *pmsg)` — F004:855–906；F005:149–151。[静态审查](../../reviews/m02-composition/M02-F004-M023.md)：`source=SourceLocated / mapping=NeedsEvidence / review=Reviewed / finding=NeedsEvidence`；四格 NotRun。
<a id="m024"></a>

- [x] **M02-F004-M024** `HRESULT CMilChannel::PeekNextMessage(__out_bcount_part(cbSize, sizeof(MIL_MESSAGE)) MIL_MESSAGE *pmsg, size_t cbSize, __out_ecount(1) BOOL *pfMessageRetrieved)` — F004:920–974；F005:153–157。[静态审查](../../reviews/m02-composition/M02-F004-M024.md)：`source=SourceLocated / mapping=NeedsEvidence / review=Reviewed / finding=NeedsEvidence`；四格 NotRun。

<a id="m025"></a>

- [x] **M02-F004-M025** `HRESULT CMilChannel::WaitForNextMessage(__range(0, MAXIMUM_WAIT_OBJECTS - 1) DWORD nCount, __in_ecount(nCount) const HANDLE *pHandles, BOOL bWaitAll, DWORD waitTimeout, __out_ecount(1) DWORD *pWaitReturn)` — F004:989–1069；F005:159–165。[静态审查](../../reviews/m02-composition/M02-F004-M025.md)：`source=SourceLocated / mapping=NeedsEvidence / review=Reviewed / finding=NeedsEvidence`；四格 NotRun。

## 有限批顺序（未审项均未领取）

每个 `→` 分隔一个批次；括号为同一小批，F004/F005 简写不改变 methodId。复杂方法独占。辅助项随生命周期/记录/提交阶段排入，不扩大原队列范围。

1. 创建销毁：F004:M020（独占，已交付） → F004:M001（单方法，已交付） → F004:M002（独占，已交付） → F004:M003（独占，已交付） → F004:M021（独占，已交付） → (F005:M001–M002，已交付) → F005:M005（独占，已交付） → (F005:M003–M004，已交付) → F005:M006（独占，已交付） → F005:M007（独占，已交付） → F005:M008（独占，已交付） → (F005:M009–M010,M015–M016，已交付) → (F005:M017–M018，已交付)。
2. 资源与写命令：F004:M004（独占，已交付） → F004:M005（独占，已交付） → F004:M006（独占，已交付） → F004:M007（单方法，已交付） → F004:M008（独占，已交付） → F004:M009（独占，已交付） → F004:M010（独占，已交付） → F004:M011（独占，已交付） → F004:M014（独占，已交付） → F004:M015（独占，已交付） → (F004:M016–M018，已交付)。
3. 提交/flush 与通知：F004:M012（独占，已交付） → F004:M013（独占，已交付） → F004:M022（独占，已交付） → (F005:M011–M012，已交付) → F004:M019（单方法，已交付） → F004:M023（单方法，已交付） → F004:M024（单方法，已交付） → F004:M025（独占，已交付） → [F005:M013–M014（已交付）](methods-q03-f005.md#zombie-disconnect-next)。

F004 二十五项、[F005:M001–M002](methods-q03-f005.md#allocation-next)、[F005:M005](methods-q03-f005.md#placement-next)、[F005:M003–M004](methods-q03-f005.md#delete-next)、[F005:M006](methods-q03-f005.md#placement-delete-next) 、[F005:M007](methods-q03-f005.md#addref-next)、[F005:M008](methods-q03-f005.md#release-next) 、[F005:M009–M010、M015–M016](methods-q03-f005.md#channel-accessors-next) 、[F005:M017–M018](methods-q03-f005.md#channel-handle-conversion-next) 和 [F005:M011–M012](methods-q03-f005.md#free-index-next) 已交付。末批 [F005:M013–M014 `Zombie` / `Disconnect`](methods-q03-f005.md#zombie-disconnect-next) 已交付；Q03 无剩余方法批，[正式验收待证](methods-q03-f005.md#pending-evidence)仍开放。唯一后继以[权威动态索引](../../reviews/m01-av/index.md#stage2-evidence-blocker)为准。
