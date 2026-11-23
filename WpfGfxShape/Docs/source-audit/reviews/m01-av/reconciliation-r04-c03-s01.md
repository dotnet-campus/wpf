# R04/C03 S01：F026 M001–M015

[库存001](../../inventory/m01-av/methods-c03-001.md#L7)与[真实框001](../../checklists/m01-av/methods-c03-001.md#L5)逐行对应下表。键前缀 `M01-F026-`，限定类型 `CFakePP`，SC=`STDMETHODCALLTYPE`；全为 `DBG!=0` 文本键，唯一状态 SourceLocated / Reviewed（有限静态），映射 CandidateOnly / NeedsEvidence。行号为既有文档所记 F026 定义 / F027 配对声明。候选 A=VideoComposition.cs、B=IndependentVideoPlaybackOwner.cs、I=IndependentMediaIdentity.cs（均 Core/Av），G=Core/Direct3D9SoftwareGdiPresenter.cs。

| 键 / 独立报告 | 签名（CFakePP 成员） | 定义 / 声明 | 候选局部与报告 N01 待证 |
|---|---|---|---|
| [M001](M01-C03-M001.md) | `CFakePP(MediaInstance *pMediaInstance)` | 29–50 / 177 | A 1–58、B 1–87（构造至88）、G 37–93；默认值、构造路由及引用 |
| [M002](M01-C03-M002.md) | `virtual ~CFakePP()` | 59–77 / 178 | A 1–58、B 305–326、G 269–278/303–330；析构及关闭所有权 |
| [M003](M01-C03-M003.md) | `HRESULT Initialize()` | 86–94 / 183 | A 1–58、B 9–14/81–88、G 37–93转引；初始化失败及阶段 |
| [M004](M01-C03-M004.md) | `HRESULT VerifyConsistency()` | 103–120 / 184 | A 1–58、B 9–77/173–195；状态、速率域及错误 |
| [M005](M01-C03-M005.md) | `static HRESULT Create(__in MediaInstance *pMediaInstance, __in DWORD dwFrameDuration, __in UINT uiFrames, __in UINT uiVideoWidth, __in UINT uiVideoHeight, __deref_out_ecount(1) CFakePP **ppFakePP)` | 129–165 / 39–46 | G 35–88、A 1–58、B 81–128；创建及输出所有权 |
| [M006](M01-C03-M006.md) | `HRESULT RaiseEvent(__in AVEvent avEventType)` | 174–187 / 187 | MediaEventProxy.cs 7–71、B 327–387/422–430；事件编码、投递错误 |
| [M007](M01-C03-M007.md) | `static DWORD WINAPI StaticThreadProc(VOID *pv)` | 196–203 / 194 | B 81–106/327–387；线程桥及对象寿命 |
| [M008](M01-C03-M008.md) | `void ThreadProc()` | 212–264 / 186 | B 327–430；终止唤醒、帧循环及事件 |
| [M009](M01-C03-M009.md) | `void NotifyVideoResource()` | 271–285 / 185 | B 389–430、I 184–219/583–597、A 1–58、VideoSlave.cs 197–233；通知与裸资源寿命 |
| [M010](M01-C03-M010.md) | `HRESULT SC Open(__in LPCWSTR pwszURL)` | 298–316 / 96–98 | B 90–128、A 1–58；打开路由、日志及完成时点 |
| [M011](M01-C03-M011.md) | `HRESULT SC Start()` | 325–374 / 180 | I 491–559/638–662/944–982、B 187–195/327–387；启动失败回滚、回调寿命 |
| [M012](M01-C03-M012.md) | `HRESULT SC Stop()` | 383–399 / 102 | I 761–817/971–976、B 197–242；归零、重入与通知 |
| [M013](M01-C03-M013.md) | `HRESULT SC Close()` | 408–417 / 100 | I 819–863/957–960、B 305–325；日志配对与关闭完成 |
| [M014](M01-C03-M014.md) | `HRESULT SC Pause()` | 426–442 / 181 | I 491–557/638–662、B 55–77/187–195；暂停通知与可见性 |
| [M015](M01-C03-M015.md) | `HRESULT SC SetRate(double dblRate)` | 451–484 / 108 | I 491–557/638–662、B 55–77/173–195；倍率准入、状态更新 |

D（库存）=R（专属报告）=C（真实 Reviewed）=F026 M001–M015；D−R、R−D、D−C、C−D、R−C、C−R 均仅在已核文档内为空。15 条 h 声明只配对；M002/M008/M009 报告所列 h 支持窗口较表中单行声明宽，不另建键。支持引用、宏和实际 DBG/链接配置未证。原→候选待证见逐行 N01；候选→原缺 DBG 消费者路由及回调/位置时钟和资源所有权反向归属。最小后续取证（须另授权）：先补实际 DBG 路由及创建/关闭两端的调用者合同。

片内覆盖 15，组增量 0，新增 known/Reviewed 0；只计入 C03 组内分片，不计 B07 组外片。四格 NotRun，Stage3GlobalLocked，父门不勾。
