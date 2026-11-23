# R04/C06 S03：F023 M023–M033

[库存003](../../inventory/m01-av/methods-c06-003.md#L7) · [真实框003](../../checklists/m01-av/methods-c06-003.md#L8) · [头目录](../../inventory/m01-av/c06-header-closure.md#L7)。键前缀 `M01-F023-`，类限定 `EvrPresenter`，物理定义 owner F023 `core/av/evrpresenter.cpp`；唯一库存 SourceLocated / Reviewed（有限静态）、真实框 `[x]`。无独立配置键，M029 的 DBG_CODE 仅为体内条件；实际配置 Unknown。候选在 `Core/Av/`：P=IndependentVideoPlaybackOwner.cs，S=SystemVideoSample.cs，M=MediaFoundationSample.cs，V=VideoComposition.cs，L=VideoSlave.cs。

| 键 / 专属报告 | 签名（省略共同类限定） | F023 定义（体） / F024 声明 | 候选局部；原→候选待证 |
|---|---|---|---|
| [M023](M01-C06-M023.md) | `HRESULT GetSurfaceRenderer(__deref_out IAVSurfaceRenderer **ppIAVSurfaceRenderer)` | 1150–1160（1155–1160）/ 239–242 | L 1–70、155–233，V 1–58；N23 嵌入 renderer 身份与引用交接 |
| [M024](M01-C06-M024.md) | `DWORD DisplayWidth(void)` | 1172–1200（1177–1200）/ 244–247 | M 200–267；N24 像素比例、裁剪与零回退 |
| [M025](M01-C06-M025.md) | `DWORD DisplayHeight(void)` | 1211–1232（1216–1232）/ 249–252 | M 200–267；N25 格式高度、裁剪与无类型/关闭返回 |
| [M026](M01-C06-M026.md) | `void AvalonShutdown(void)` | 1246–1281（1251–1281）/ 254–257 | P 305–355，S 1–85；N26 分层关闭、继续处理样本、锁外释放 |
| [M027](M01-C06-M027.md) | `HRESULT SignalMixer(__in DWORD continuityKey, __in LONGLONG timeToSignal)` | 1293–1308（1299–1308）/ 259–263 | P 1–84、170–200、305–355；N27 时间域、连续性与失败 |
| [M028](M01-C06-M028.md) | `HRESULT CancelTimer(void)` | 1319–1331（1324–1331）/ 265–268 | P 1–84、170–200、305–355；N28 哨兵、在途回调、取消竞争 |
| [M029](M01-C06-M029.md) | `HRESULT NewMixerDevice(__in CD3DDeviceLevel1 *pRenderDevice, __in CD3DDeviceLevel1 *pMixerDevice, __in D3DDEVTYPE devType)` | 1344–1399（1354–1399）/ 270–275 | S 1–85；N29 设备失效/reset 顺序、回退分类 |
| [M030](M01-C06-M030.md) | `HRESULT TimeCallback(__in IMFAsyncResult *pIAsyncResult)` | 1413–1459（1418–1459）/ 277–280 | P 1–110、305–431；N30 timer 注册、时间连续性及锁外通知 |
| [M031](M01-C06-M031.md) | `EvrPresenter(__in MediaInstance *pMediaInstance, __in UINT resetToken, __in CWmpStateEngine *pWmpStateEngine, __in CDXVAManagerWrapper *pDXVAManagerWrapper)` | 1470–1498（1492–1498；初始化列表1476–1491）/ 313–318 | P 1–110；N31 创建/Init、构造失败和引用 |
| [M032](M01-C06-M032.md) | `~EvrPresenter()` | 1505–1514（1507–1514）/ 320–321 | P 305–387，S 1–85；N32 最终引用、析构释放及回调寿命 |
| [M033](M01-C06-M033.md) | `void * GetInterface(__in REFIID riid)` | 1521–1573（1526–1573）/ 323–326 | S 1–85；N33 外层 QI、IID 矩阵、生产者身份 |

D（库存）=R（专属报告）=C（真实 Reviewed）=F023 M023–M033；六向差集仅限这些文档为空。11 个 F024 声明仅配对，析构声明的 virtual 不另计；M030 转引的 ProcessSamplesData 体归 F023 M077，不重计，F025 仅声明支持不开展 C07。实际包含链、宏生成与 ABI/配置 Unknown，候选仍 CandidateOnly / NeedsEvidence。候选→原缺裁剪与格式尺寸、播放调度/关闭与原 mixer/timer、renderer 租约与 EVR 接口身份的反向归属。最小后续取证（另授权）：先补直接 renderer/计时消费者的调用和引用合同，再核设备 reset 与关闭边。

本片覆盖 11，组内累计 33；组、组外片、known/Reviewed/Confirmed/NotImplemented 均 +0。四格 NotRun，Stage3GlobalLocked，正式父门不勾；下一片从 F023 库存004 的 M034 起。
