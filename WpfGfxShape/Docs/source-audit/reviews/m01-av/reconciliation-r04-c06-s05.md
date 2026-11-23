# R04/C06 S05：F023 M053–M065

[库存005](../../inventory/m01-av/methods-c06-005.md#L20) · [真实框005](../../checklists/m01-av/methods-c06-005.md#L5)。键 `M01-F023-`，类限定 `EvrPresenter::AVSurfaceRenderer`，唯一物理定义 F023，库存 SourceLocated / Reviewed（有限静态），各真实框 `[x]`。无独立配置键，实际配置 Unknown。候选相对 `Core/`：Av 下 P=IndependentVideoPlaybackOwner.cs，F=IndependentVideoFrameOwner.cs，S=SystemVideoSample.cs，I=IndependentMediaIdentity.cs，V=VideoComposition.cs，L=VideoSlave.cs；G=GeneratedMediaPlayerResource.cs，H=GeneratedHardwareVisualRenderer.cs，D=GeneratedVisualRenderer.cs。

| 键 / 报告 | 完整成员签名 | F023 定义（体）/ F024 声明 | 候选局部；原→候选待证 |
|---|---|---|---|
| [M053](M01-C06-M053.md) | `AVSurfaceRenderer(__in UINT uiID, __in CWmpStateEngine *pWmpStateEngine)` | 2610–2635（2631–2635；初始化2614–2630）/ 341–344 | P 1–132，F 1–89，S 1–85，V 1–58；N53 初值、外层引用、设备连续性 |
| [M054](M01-C06-M054.md) | `~AVSurfaceRenderer(void)` | 2637–2651（2641–2651）/ 346–348 | S 1–85，F 1–89，I 921–944；N54 设备/缓冲/状态引擎释放顺序 |
| [M055](M01-C06-M055.md) | `HRESULT Init(__in EvrPresenter *pEvrPresenter, __in RenderClock *pRenderClock)` | 2663–2708（2668–2708）/ 350–354 | P 1–74，F 1–89，S 1–85，Av/SystemMediaSource.cs 12–29；N55 借用、锁/dummy 初始化与回退 |
| [M056](M01-C06-M056.md) | `STDMETHODIMP QueryInterface(__in REFIID riid, __deref_out void **ppvObject)` | 2713–2750（2719–2750）/ 359–362 | S 1–85，I 898–918，L 1–27；N56 IID、失败输出与外层身份 |
| [M057](M01-C06-M057.md) | `STDMETHODIMP_(ULONG) AddRef(void)` | 2752–2759（2757–2759）/ 364–366 | I 898–918，L 1–27，S 1–85，F 35–82；N57 外层引用转发 |
| [M058](M01-C06-M058.md) | `STDMETHODIMP_(ULONG) Release(void)` | 2761–2768（2766–2768）/ 368–370 | S 1–85，I 914–944，F 76–89；N58 最后引用、销毁时点与配对 |
| [M059](M01-C06-M059.md) | `STDMETHODIMP BeginComposition(__in CMilSlaveVideo *pCaller, __in BOOL displaySetChanged, __in BOOL syncChannel, __inout LONGLONG *pLastCompositionSampleTime, __out BOOL *pIsNewFrameReady)` | 2783–2881（2792–2881）/ 375–381 | V 1–58，L 1–65、125–233，F 1–89，I 98–130，G 65–104，P 1–84（支持）；N59 caller/时间戳、样本复用与回退 |
| [M060](M01-C06-M060.md) | `STDMETHODIMP BeginRender(__in_ecount_opt(1) CD3DDeviceLevel1 *pDeviceLevel1, __deref_opt_out_ecount(1) IWGXBitmapSource **ppWGXBitmapSource)` | 2894–2972（2902–2972）/ 383–386 | S 1–85，G 87–116，F 1–89，H 187–233，D 866–890；N60 设备、dummy/空帧、引用与错误 |
| [M061](M01-C06-M061.md) | `STDMETHODIMP EndRender()` | 2985–2993（2989–2993）/ 388–389 | S 1–85，H 187–211，D 866–890；N61 槽与调用配对、lease 终点 |
| [M062](M01-C06-M062.md) | `STDMETHODIMP EndComposition(__in CMilSlaveVideo *pCaller)` | 3004–3040（3009–3040）/ 391–393 | L 1–65、177–233，S 1–85，G 87–116；N62 多 caller 登记和最后资源清理 |
| [M063](M01-C06-M063.md) | `HRESULT PostCompositionPassCleanup(void)` | 3042–3115（3047–3115）/ 499–502 | S 1–85，F 1–89，L 177–233，H 187–211；N63 队列归还、冻结、错误与设备 |
| [M064](M01-C06-M064.md) | `STDMETHODIMP GetContentRect(__out_ecount(1) MilPointAndSizeL *prcContent)` | 3126–3162（3132–3162）/ 395–397 | F 1–89，S 1–85，D 866–890，H 187–233，L 1–65；N64 内容/裁剪尺寸、无帧、错误 |
| [M065](M01-C06-M065.md) | `STDMETHODIMP GetContentRectF(__out_ecount(1) MilPointAndSizeF *prcContent)` | 3173–3201（3179–3201）/ 399–401 | F 1–89，S 1–85，G 62–133，D 866–897，H 187–233；N65 浮点转换、读取条件及尺寸传递 |

D=R=C=F023 M053–M065（库存、专属报告、真实 Reviewed）；六向差集仅限本片文档为空。13 个 F024 声明仅配对，M059 参数名差异不另计；报告扩读的注释、队列/调度及 F025 支持均不重计。候选→原缺生成绘制入口、独立帧/样本 lease 和媒体身份向 renderer 槽、设备/缓冲 owner 的反向归属。实际 ABI/包含/生成配置仍 Unknown，候选 CandidateOnly / NeedsEvidence。另授权时最小证据为实际消费槽、成功/失败所有权及最后资源回调表。

本片 +13，组内累计 65；组/组外片/known/Reviewed/Confirmed/NotImplemented 均 +0。四格 NotRun，Stage3GlobalLocked，正式父门不勾；下一片从库存006 的 F023 M066 开始，不做 C07。
