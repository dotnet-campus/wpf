# M09／D／M02 — 桌面目标呈现节奏

<a id="m02-frame-pacing-evidence"></a>

[原组签名](checklist-001.md#m02-frame-pacing-reviewed) · [物理归属](../../inventory/m09-targets/files-001.md#L28-L29) · [权威账](index.md#m02-local)。只核 `src/Microsoft.DotNet.Wpf/src/WpfGfx/core/meta/` 中 M02a `desktoprt.cpp:1258–1320` 与 M02b `desktoprt.h:150–159`：三条普通定义，头内配对声明不重计。

- `M02a:1259` · `STDMETHODIMP CDesktopRenderTarget::WaitForVBlank()`（a:1258–1281；b:150–151）：初始 HRESULT 为 `WGXERR_NO_HARDWARE_DEVICE`。从索引 0 跳过禁用槽，空表或全禁用时不调用子目标，返回初始结果。有启用槽时，扫描只作门控；实际调用的是槽 **0** 的 `pInternalRTHWND->WaitForVBlank()`，不是扫描所得的槽 `i`。子调用结果经 `RRETURN` 交回，不另查其他槽。
- `M02a:1293` · `STDMETHODIMP_(VOID) CDesktopRenderTarget::AdvanceFrame(UINT uFrameNumber)`（a:1292–1301；b:153–155）：按索引顺序将同一个帧号传给 `[0, m_cRT)` 每槽的 `pInternalRTHWND`，不检查 `fEnable`；空表无调用。此层不改写帧号，不返回 HRESULT，不展开子目标的条件步进逻辑。
- `M02a:1313` · `HRESULT CDesktopRenderTarget::GetNumQueuedPresents(__out_ecount(1) UINT *puNumQueuedPresents)`（a:1312–1320；b:157–159）：原样转发输出指针给 `CMetaRenderTarget::GetNumQueuedPresents`，经 `RRETURN` 交回结果，本层不清零或聚合。[既审 M13a:1563](m13-enabled-slots.md#m13-enabled-slots-evidence)承担清零和聚合：只查启用槽，成功时写最大值；空表或全禁用为 `S_OK`／0；子查询失败即停，输出仍为 0。该边不新增 M13 定义。

<a id="m02-frame-pacing-ne"></a>

- [ ] **呈现节奏待证（M09／D／M02）**：三键为 `SourceLocated / Reviewed`（有限原生静态）；候选生产绑定、活动配置及兼容验收仍 `NeedsEvidence`。启用槽门控与槽 0 派发、全槽步进、排队计数转发分别保留为待验合同，不是运行结论。子目标、条件支持、配对声明及旧属性键均不重计；`Confirmed`／`NotImplemented` 净增 0，正式门不动，四格 `NotRun`，`Stage3=GlobalLocked`。
