# R04/C03 S02：F026 M016–M030

[库存002](../../inventory/m01-av/methods-c03-002.md#L7)与[真实框002](../../checklists/m01-av/methods-c03-002.md#L5)逐行对应下表。键前缀 `M01-F026-`，签名均为 `HRESULT STDMETHODCALLTYPE CFakePP::` 加表中成员，`O`=`__out_ecount(1)`。全为 `DBG!=0`，SourceLocated / Reviewed（有限静态），映射 CandidateOnly / NeedsEvidence。行号为既有 F026 定义 / F027 配对声明；候选 I=IndependentMediaIdentity.cs、B=IndependentVideoPlaybackOwner.cs，名称相对 Core/Av；各报告的 N01 独立待证。

| 键 / 独立报告 | 成员 | 定义 / 声明 | 候选局部与 N01 |
|---|---|---|---|
| [M016](M01-C03-M016.md) | `GetNaturalHeight(O UINT *puiHeight)` | 493–508 / 144–146 | I 1180–1196/1230–1247、B 37–38/105–125；高度输出及状态错误 |
| [M017](M01-C03-M017.md) | `GetNaturalWidth(O UINT *puiWidth)` | 517–532 / 148–150 | I 1180–1196/1230–1247、B 37–38/105–125；宽度来源及输出保留 |
| [M018](M01-C03-M018.md) | `SetVolume(double dblVolume)` | 541–553 / 110 | I 984–1008、IndependentAudioPlaybackOwner.cs 99–125、WasapiSharedOutput.cs 179–215；替身无动作与音量服务 |
| [M019](M01-C03-M019.md) | `SetBalance(double dblBalance)` | 562–574 / 112 | I 984–1007、IndependentAudioPlaybackOwner.cs 99–125、WasapiSharedOutput.cs 50–67/119–156/178–215；量化、声道及异步服务 |
| [M020](M01-C03-M020.md) | `SetIsScrubbingEnabled(bool isScrubbingEnabled)` | 583–587 / 114 | I 1008–1021/790–815、B 197–219；开关与延迟取帧 |
| [M021](M01-C03-M021.md) | `IsBuffering(O bool *pIsBuffering)` | 591–604 / 117–119 | I 1135–1143/1128–1133；固定 false 与状态准入 |
| [M022](M01-C03-M022.md) | `CanPause(O bool *pCanPause)` | 607–620 / 122–124 | I 1078–1093/1051–1053；固定 true 与条件能力 |
| [M023](M01-C03-M023.md) | `GetDownloadProgress(O double *pProgress)` | 623–636 / 127–129 | I 1111–1133；固定完成值与下载状态 |
| [M024](M01-C03-M024.md) | `GetBufferingProgress(O double *pProgress)` | 639–653 / 132–134 | I 1111–1133；共享 Progress 不合并两个源键 |
| [M025](M01-C03-M025.md) | `GetMediaLength(O LONGLONG *pllLength)` | 663–678 / 153–155 | I 1197–1217/1059–1077；帧乘积与元数据时长 |
| [M026](M01-C03-M026.md) | `GetPosition(O LONGLONG *pllProgress)` | 687–702 / 104（pllTime 同参） | I 1023–1044/1227–1228；帧位置与媒体时钟 |
| [M027](M01-C03-M027.md) | `SetPosition(LONGLONG llTime)` | 711–726 / 106 | I 965–970/761–815/1055–1057；DRT 忽略与 seek 意图 |
| [M028](M01-C03-M028.md) | `GetSurfaceRenderer(__deref_out_ecount(1) IAVSurfaceRenderer **ppSurfaceRenderer)` | 735–753 / 166–168 | VideoSlave.cs 197–208；自身份与当前 renderer/引用 |
| [M029](M01-C03-M029.md) | `HasVideo(O bool *pfHasVideo)` | 762–779 / 136–138 | I 1093–1110/1051–1053；存在位及终止输出 |
| [M030](M01-C03-M030.md) | `HasAudio(O bool *pfHasAudio)` | 788–805 / 140–142 | I 1145–1178；音频元数据及错误 |

D=R=C=F026 M016–M030；D−R、R−D、D−C、C−D、R−C、C−R 在已核文档内均为空。15 条 h 声明只配对；CHECKPTRARG、Shutdown、锁及候选共享槽只作支持；实际配置、宏/ABI 和消费者闭包仍 Unknown。M021/M030 报告分别列不同槽号却均锚到 I:1234/1235 邻近（M030 指槽17及 1235，M021 指槽12及 1234），槽位附近行号只保留为报告线索，不以邻近单行认证槽映射。原→候选缺输出、状态、错误与时钟合同；候选→原缺实际 I/音频服务/renderer 消费者归属。最小后续取证（须另授权）：先核实际 DBG 接口消费者及输出/引用合同，不开启 Balance/Rate。

片内覆盖 15（组内累计 30），组增量 0，新增 known/Reviewed 0；不计 B07 组外片。四格 NotRun，Stage3GlobalLocked，父门不勾。
