# R04/C06 S06：F023 M066–M083

[库存006](../../inventory/m01-av/methods-c06-006.md#L7) · [真实框006](../../checklists/m01-av/methods-c06-006.md#L5)。键前缀 `M01-F023-`，物理 owner F023 `evrpresenter.cpp`，各键唯一库存 SourceLocated / Reviewed（有限静态）及真实框 `[x]`。类限定：M066–M076 `EvrPresenter::AVSurfaceRenderer`，M077 `EvrPresenter::ProcessSamplesData`，M078–M083 `EvrPresenter`。实际配置 Unknown。候选相对 `Core/`：Av 下 M=MediaFoundationSample.cs，F=IndependentVideoFrameOwner.cs，S=SystemVideoSample.cs，V=VideoComposition.cs，N=CompositionNotifier.cs，L=VideoSlave.cs，P=IndependentVideoPlaybackOwner.cs；G=GeneratedMediaPlayerResource.cs，H=GeneratedHardwareVisualRenderer.cs，D=GeneratedVisualRenderer.cs，A=Direct3D9DeviceManager.cs。

| 键 / 报告 | 完整成员签名 | F023 定义（体）/ F024 声明 | 候选局部；原→候选待证 |
|---|---|---|---|
| [M066](M01-C06-M066.md) | `HRESULT ChangeMediaType(__in_opt IMFVideoMediaType *pIVideoMediaType)` | 3217–3261（3223–3261）/ 403–406 | M 455–505、508–546，F 1–89，G 62–133；换型、null 及 dummy 失败保持 |
| [M067](M01-C06-M067.md) | `void Shutdown(void)` | 3274–3298（3279–3298）/ 408–411 | G 62–133，F 1–89，S 1–85；状态引擎断环、锁寿命与回调 |
| [M068](M01-C06-M068.md) | `void SignalFallbackFailure(__in HRESULT hr)` | 3310–3325（3315–3325）/ 413–416 | G 87–133，S 1–85，F 1–89，H 187–233，D 866–897；分类、锁存和复位 |
| [M069](M01-C06-M069.md) | `HRESULT GetSWDevice(__deref_out CD3DDeviceLevel1 **ppD3DDevice)` | 3340–3364（3346–3364）/ 445–448 | F 1–89，S 1–85，G 87–133，H 187–233；设备输出、FPU 及所有权 |
| [M070](M01-C06-M070.md) | `HRESULT GetHWDevice(__in UINT adapter, __in bool forceMultithreaded, __deref_out CD3DDeviceLevel1 **ppD3DDevice)` | 3375–3443（3382–3443）/ 450–455 | A 209–300，H 187–233，G 87–111，S 1–85；显示配置、设备选择、输出和错误转换 |
| [M071](M01-C06-M071.md) | `HRESULT NewRenderDevice(__in CD3DDeviceLevel1 *pNewRenderDevice)` | 3455–3489（3461–3489）/ 457–460 | A 209–300，H 187–233，G 87–133，S 1–85；render/mixer 双设备切换及失败状态 |
| [M072](M01-C06-M072.md) | `HRESULT FallbackToSoftware(void)` | 3501–3540（3506–3540）/ 468–471 | A 209–300，F 1–89，G 87–111，S 1–85，H 187–233；回退触发、缓存、引用及重置 |
| [M073](M01-C06-M073.md) | `HRESULT SignalMixer(void)` | 3552–3578（3557–3578）/ 473–476 | G 34–85、87–133，V 1–58，S 1–85；连续性键与 mixer 唤醒 |
| [M074](M01-C06-M074.md) | `HRESULT AddCompositingResource(__in CMilSlaveVideo *pCMilSlaveVideo)` | 3580–3595（3585–3595）/ 484–487 | V 1–58，G 87–111、113–206；注册去重、所有权/失败清理 |
| [M075](M01-C06-M075.md) | `void RemoveCompositingResource(__in CMilSlaveVideo *pCMilSlaveVideo)` | 3597–3606（3602–3606）/ 489–492 | N 1–108，L 1–130、198–233，V 1–58，G 1–206；移除和快照后回调、最终释放 |
| [M076](M01-C06-M076.md) | `void DumpResourceList(void)` | 3608–3633（3613–3633）/ 494–497 | N 1–108，V 1–58，L 1–130、212–233，G 113–206；诊断配置、遍历串行约束 |
| [M077](M01-C06-M077.md) | `inline ProcessSamplesData(void)` | 3638–3646（3646；初始化3642–3645）/ 548–550 | P 1–88，N 1–108，V 1–58，G 72–85、113–206，L 114–143；四字段生产/消费与哨兵 |
| [M078](M01-C06-M078.md) | `HRESULT SetVideoWindow(__in HWND hwndVideo)` | 3648–3659（3653–3659）/ 194–196 | V 1–58，L 1–130、198–233，G 1–206，N 1–108；窗口属性、句柄借用与线程 |
| [M079](M01-C06-M079.md) | `HRESULT GetVideoWindow(__deref_out HWND *phwndVideo)` | 3661–3672（3666–3672）/ 198–200 | V 1–58，N 1–108，L 1–130、198–233，G 1–206；窗口读回、输出前提/ABI |
| [M080](M01-C06-M080.md) | `HRESULT SetVideoPosition(__inout_opt const MFVideoNormalizedRect *pnrcSource, __inout_opt const LPRECT prcDest)` | 3674–3702（3680–3702）/ 176–179 | 承接绘制矩形/格式数据；候选精确窗口 Pending；null 清零与归一化 |
| [M081](M01-C06-M081.md) | `HRESULT GetVideoPosition(__inout_opt MFVideoNormalizedRect *pnrcSource, __out LPRECT prcDest)` | 3704–3721（3710–3721）/ 181–184 | 同类承接；候选精确窗口 Pending；读回、可选及必需输出 |
| [M082](M01-C06-M082.md) | `HRESULT SetRenderingPrefs(__in DWORD dwRenderFlags)` | 3723–3731（3728–3731）/ 220–222 | 同类承接；候选精确窗口 Pending；适配和 E_NOTIMPL 处理 |
| [M083](M01-C06-M083.md) | `HRESULT GetRenderingPrefs(__out DWORD *pdwRenderFlags)` | 3733–3741（3738–3741）/ 224–226 | 同类承接；候选精确窗口 Pending；HRESULT 与失败时不写输出 |

D=R=C=F023 M066–M083，六向键差集只在所核文档内为空。M080–M083 报告未列候选文件及行号；不借别的报告填充，不把登记一致性说成候选证据已足。四项头声明范围由库存、真实框与头目录互证，不说成专属报告逐项给出。18 个 F024 声明仅配对；M077 是 cpp inline—not F025；与转引不重计。M076 诊断用途不等同构建配置键，实际日志、配置及生成均 Unknown。

候选→原缺设备/位图、通知列表、绘制矩形到 F023 调用 owner/源码槽的反向归属。最小补证（另授权）：定位直接属性调用和 M080–M083 所承接候选文件/行，再核生成 ABI 与原消费者。片内 +18，组内累计 83；组、组外片、known/Reviewed/Confirmed/NotImplemented 均 +0。四格 NotRun，Stage3GlobalLocked，正式父门不勾。下一片 F024 库存007 M001–M011 及头分类，只按 C06 证据核。
