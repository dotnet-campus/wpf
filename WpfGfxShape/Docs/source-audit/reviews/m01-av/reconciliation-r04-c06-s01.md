# R04/C06 S01：F023 M001–M011

[阶段二计划](../../plans/m01-av/stage2-reconciliation.md#L111) · [库存001](../../inventory/m01-av/methods-c06-001.md#L7) · [真实框001](../../checklists/m01-av/methods-c06-001.md#L5) · [头目录](../../inventory/m01-av/c06-header-closure.md#L7)。仅既有文档。下列键前缀 `M01-F023-`，限定类均为 `EvrPresenter`，物理定义 owner 为 F023 `core/av/evrpresenter.cpp`。每行唯一库存为 SourceLocated / Reviewed（有限静态），真实框 `[x]`；未列独立文本配置键，实际 ABI/配置及 revision/hash Unknown。窗口均转录自专属报告，并非本轮源码读取。候选路径在 `Core/Av/`：V=VideoComposition.cs，P=IndependentVideoPlaybackOwner.cs，S=SystemVideoSample.cs，I=IndependentMediaIdentity.cs。

| 键 / 专属报告 | 完整签名（省略共同类限定） | F023 定义（体） / F024 声明 | 报告候选窗口；原→候选待证 |
|---|---|---|---|
| [M001](M01-C06-M001.md) | `static HRESULT Create(__in MediaInstance *pMediaInstance, __in UINT resetToken, __in CWmpStateEngine *pWmpStateEngine, __in CDXVAManagerWrapper *pDXVAManagerWrapper, __deref_out EvrPresenterObj **ppEvrPresenter)` | 44–88（53–88）/ 63–71 | V 1–58，P 81–128、350–387，S 1–85；N01 工厂、四输入、输出转交、部分失败回滚 |
| [M002](M01-C06-M002.md) | `HRESULT Init()` | 101–121（103–121）/ 73–76 | V 1–58，P 9–77、81–139、327–380，S 1–85；N02 四步初始化及引用/设备/线程清理 |
| [M003](M01-C06-M003.md) | `STDMETHODIMP ProcessMessage(MFVP_MESSAGE_TYPE eMessage, ULONG_PTR ulParam)` | 133–190（141–190）/ 81–84 | V 1–58，P 81–139、173–238、327–380，S 1–85；N03 八种消息、STEP 参数与错误传播 |
| [M004](M01-C06-M004.md) | `STDMETHODIMP GetCurrentMediaType(__deref_out IMFVideoMediaType **ppIMediaType)` | 201–223（207–223）/ 86–88 | V 1–58，P 81–139，S 1–85；N04 COM 槽、失败输出、并发、AddRef/Release |
| [M005](M01-C06-M005.md) | `STDMETHODIMP GetDeviceID(__out_ecount(1) IID *pDeviceID)` | 234–251（239–251）/ 93–95 | V 1–58，P 90–128，S 1–85；N05 固定 IID 和空输出 HRESULT |
| [M006](M01-C06-M006.md) | `STDMETHODIMP InitServicePointers(__in IMFTopologyServiceLookup *pILookup)` | 263–395（269–395）/ 100–102 | P 81–128，S 1–85，V 1–58；N06 拓扑查询、部分失败与重试、锁及引用 |
| [M007](M01-C06-M007.md) | `STDMETHODIMP ReleaseServicePointers()` | 407–450（411–450）/ 104–106 | S 1–85；N07 服务脱离、锁外释放、timer 取消、固定 S_OK |
| [M008](M01-C06-M008.md) | `HRESULT ClockStarted(void)` | 461–505（466–505）/ 570–573 | P 143–171，V 1–58；N08 启动顺序、失败路径和锁外处理 |
| [M009](M01-C06-M009.md) | `STDMETHODIMP OnClockStart(MFTIME systemTime, MFTIME startOffset)` | 516–531（522–531）/ 111–114 | P 143–171，V 1–58；N09 MFTIME、委托 M008 及 HRESULT 时点 |
| [M010](M01-C06-M010.md) | `STDMETHODIMP OnClockStop(MFTIME systemTime)` | 542–567（547–567）/ 116–118 | P 18–31、47–77、187–195、197–219，I 491–557；N10 Stopped/Paused 区分、timer/异步通知 |
| [M011](M01-C06-M011.md) | `STDMETHODIMP OnClockPause(MFTIME SystemTime)` | 578–609（583–609）/ 120–122 | P 47–77、187–195，I 491–557；N11 render-time、样本冻结、失败和重复暂停 |

D（库存）=R（专属报告）=C（真实 Reviewed）=F023 M001–M011；D−R、R−D、D−C、C−D、R−C、C−R 均仅在已核文档内为空。11 个 F024 声明只配对，`void`/空参及形参名差异不另计；RealComObject、COM/WPP/PCH、ClockWrapper、调度器及邻项转引不作本片定义。库存、框和报告中的旧计数或当时的审查止点不调度。

实际生成/包含/配置及候选映射仍 Unknown / NeedsEvidence；候选→原缺工厂/租约、reader 命令、时钟及状态回调向对应 EVR 对象和槽的反向归属。最小后续取证（另授权）：先定位工厂及第一层拓扑/时钟消费者，记录身份、引用和失败边界；不作为当前续接任务。

本片覆盖 11 键，组增量 0，组外片 +0，known/Reviewed/Confirmed/NotImplemented 均 +0。四格 NotRun，Stage3GlobalLocked，正式父门不勾。按计划下片从库存002 的 F023 M012 起；不做 C07。
