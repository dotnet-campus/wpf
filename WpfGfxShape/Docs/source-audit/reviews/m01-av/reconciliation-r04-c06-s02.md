# R04/C06 S02：F023 M012–M022

[库存002](../../inventory/m01-av/methods-c06-002.md#L7) · [真实框002](../../checklists/m01-av/methods-c06-002.md#L5) · [头目录](../../inventory/m01-av/c06-header-closure.md#L7)。键前缀 `M01-F023-`、共同类限定 `EvrPresenter`、定义物理 owner F023 `core/av/evrpresenter.cpp`。每键唯一库存 SourceLocated / Reviewed（有限静态），真实框 `[x]`；无额外文本配置键，实际 ABI/配置 Unknown。范围由报告转录。候选在 `Core/Av/`：P=IndependentVideoPlaybackOwner.cs，I=IndependentMediaIdentity.cs，V=VideoComposition.cs，S=MediaFoundationSample.cs。

| 键 / 专属报告 | 签名（省略共同类限定） | F023 定义（体） / F024 声明 | 候选局部；原→候选待证 |
|---|---|---|---|
| [M012](M01-C06-M012.md) | `STDMETHODIMP OnClockRestart(MFTIME SystemTime)` | 620–634（625–634）/ 124–126 | P 143–171、187–195，I 491–557；N12 委托启动、重复/关闭与返回时点 |
| [M013](M01-C06-M013.md) | `STDMETHODIMP OnClockSetRate(MFTIME systemTime, float flRate)` | 646–671（652–671）/ 128–131 | P 173–185、187–195，I 491–557；N13 零速语义与上游验证责任 |
| [M014](M01-C06-M014.md) | `STDMETHODIMP GetSlowestRate(MFRATE_DIRECTION direction, BOOL fAllowThinning, __out float *pflRate)` | 682–715（689–715）/ 136–140 | P 173–195，I 491–557；N14 零下界、方向与错误优先级 |
| [M015](M01-C06-M015.md) | `STDMETHODIMP GetFastestRate(MFRATE_DIRECTION direction, BOOL fAllowThinning, __out float *pflRate)` | 727–780（734–780）/ 142–146 | P 173–195，I 491–557；N15 上界、方向与 thinning |
| [M016](M01-C06-M016.md) | `HRESULT IsRateSupported(BOOL fAllowThinning, float flRate, __out_opt float *pflNearestRate)` | 792–835（799–835）/ 148–152 | I 491–557，P 173–195；N16 nearest 输出、浮点边界与 shutdown |
| [M017](M01-C06-M017.md) | `STDMETHODIMP GetService(__in REFGUID guidService, __in REFIID riid, __deref_out LPVOID *ppvObject)` | 847–921（854–921）/ 157–161 | I 14–18、898–918；N17 service/IID 矩阵、成功引用、重入 |
| [M018](M01-C06-M018.md) | `STDMETHODIMP GetNativeVideoSize(__inout_opt SIZE *pszVideo, __inout_opt SIZE *pszARVideo)` | 933–997（941–997）/ 166–169 | I 1179–1196，S 235–267；N18 原尺寸/AR 双输出 |
| [M019](M01-C06-M019.md) | `STDMETHODIMP SetAspectRatioMode(__in DWORD dwAspectRatioMode)` | 1009–1041（1014–1041）/ 186–188 | V 1–58，S 235–267；N19 mask、存储及可观察结果 |
| [M020](M01-C06-M020.md) | `STDMETHODIMP GetAspectRatioMode(__out DWORD *pdwAspectRatioMode)` | 1052–1077（1057–1077）/ 190–192 | V 1–58，S 235–267；N20 setter/getter 往返、失败输出 |
| [M021](M01-C06-M021.md) | `STDMETHODIMP SetFullscreen(__in BOOL fFullscreen)` | 1088–1104（1093–1104）/ 228–230 | V 1–58；N21 非零拒绝、零成功及无切换副作用 |
| [M022](M01-C06-M022.md) | `STDMETHODIMP GetFullscreen(__out BOOL *pfFullscreen)` | 1115–1134（1120–1134）/ 232–234 | V 1–58；N22 恒 FALSE、空指针及关闭态 |

D（库存）=R（专属报告）=C（真实 Reviewed）=F023 M012–M022，六向差集仅限已核文档为空。11 个 F024 声明仅配对，形参大小写及 M016 的 STDMETHODCALLTYPE 声明宏与实现返回标记不另计；已有方法转引及 F025 头声明支持不增键。不核实际 ABI、宏生成或 SDK/PCH；候选仍 CandidateOnly / NeedsEvidence。候选→原缺控制与能力查询、身份 QI 与服务分派、尺寸/裁剪与显示槽的反向归属。最小后续取证（另授权）：先取得实际时钟/能力查询/显示调用槽和直接消费者的合同表，区分控制、查询、输出与失败保持。

本片覆盖 11，组内累计 22；组、组外片、known/Reviewed/Confirmed/NotImplemented 均 +0。四格 NotRun，Stage3GlobalLocked，正式父门不勾。不做 C07；下片从 F023 库存003 的 M023 起。
