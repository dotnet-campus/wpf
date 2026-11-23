# C03 方法清单 001：M001–M015

F026=fakepp.cpp；F027=fakepp.h，原根 `src/Microsoft.DotNet.Wpf/src/WpfGfx/core/av/`。全部配置键DBG!=0；声明/定义按签名去重，STDMETHODIMP规范为HRESULT STDMETHODCALLTYPE。候选入口A=`Core/Av/VideoComposition.cs`、B=`Core/Av/IndependentVideoPlaybackOwner.cs`（相对WpfGfxShape/Code/WpfGfxShape）；全行入口NeedsEvidence，非逐方法映射。全行SourceLocated；M001–M015 Reviewed（有限静态）。报告见各行；枚举读取不是行为审查。

| C03键 / 唯一methodId | 完整限定签名 | cpp完整范围 / h声明 | 状态 |
|---|---|---|---|
| M001 / M01-F026-M001 | `CFakePP::CFakePP(MediaInstance *pMediaInstance)` | 29–50 / 177 | Reviewed（有限静态）；[报告](../../reviews/m01-av/M01-C03-M001.md)；CandidateOnly / NeedsEvidence |
| M002 / M01-F026-M002 | `CFakePP::~CFakePP()`（virtual） | 59–77 / 178 | Reviewed（有限静态）；[报告](../../reviews/m01-av/M01-C03-M002.md)；CandidateOnly / NeedsEvidence |
| M003 / M01-F026-M003 | `HRESULT CFakePP::Initialize()` | 86–94 / 183 | Reviewed（有限静态）；[报告](../../reviews/m01-av/M01-C03-M003.md)；CandidateOnly / NeedsEvidence |
| M004 / M01-F026-M004 | `HRESULT CFakePP::VerifyConsistency()` | 103–120 / 184 | Reviewed（有限静态）；[报告](../../reviews/m01-av/M01-C03-M004.md)；CandidateOnly / NeedsEvidence |
| M005 / M01-F026-M005 | `static HRESULT CFakePP::Create(__in MediaInstance *pMediaInstance, __in DWORD dwFrameDuration, __in UINT uiFrames, __in UINT uiVideoWidth, __in UINT uiVideoHeight, __deref_out_ecount(1) CFakePP **ppFakePP)` | 129–165 / 39–46（ppFake同参） | Reviewed（有限静态）；[报告](../../reviews/m01-av/M01-C03-M005.md)；CandidateOnly / NeedsEvidence |
| M006 / M01-F026-M006 | `HRESULT CFakePP::RaiseEvent(__in AVEvent avEventType)` | 174–187 / 187 | Reviewed（有限静态）；[报告](../../reviews/m01-av/M01-C03-M006.md)；CandidateOnly / NeedsEvidence |
| M007 / M01-F026-M007 | `static DWORD WINAPI CFakePP::StaticThreadProc(VOID *pv)` | 196–203 / 194 | Reviewed（有限静态）；[报告](../../reviews/m01-av/M01-C03-M007.md)；CandidateOnly / NeedsEvidence |
| M008 / M01-F026-M008 | `void CFakePP::ThreadProc()` | 212–264 / 186 | Reviewed（有限静态）；[报告](../../reviews/m01-av/M01-C03-M008.md)；CandidateOnly / NeedsEvidence |
| M009 / M01-F026-M009 | `void CFakePP::NotifyVideoResource()` | 271–285 / 185 | Reviewed（有限静态）；[报告](../../reviews/m01-av/M01-C03-M009.md)；CandidateOnly / NeedsEvidence |
| M010 / M01-F026-M010 | `HRESULT STDMETHODCALLTYPE CFakePP::Open(__in LPCWSTR pwszURL)` | 298–316 / 96–98 | Reviewed（有限静态）；[报告](../../reviews/m01-av/M01-C03-M010.md)；CandidateOnly / NeedsEvidence |
| M011 / M01-F026-M011 | `HRESULT STDMETHODCALLTYPE CFakePP::Start()` | 325–374 / 180 | Reviewed（有限静态）；[报告](../../reviews/m01-av/M01-C03-M011.md)；CandidateOnly / NeedsEvidence |
| M012 / M01-F026-M012 | `HRESULT STDMETHODCALLTYPE CFakePP::Stop()` | 383–399 / 102 | Reviewed（有限静态）；[报告](../../reviews/m01-av/M01-C03-M012.md)；CandidateOnly / NeedsEvidence |
| M013 / M01-F026-M013 | `HRESULT STDMETHODCALLTYPE CFakePP::Close()` | 408–417 / 100 | Reviewed（有限静态）；[报告](../../reviews/m01-av/M01-C03-M013.md)；CandidateOnly / NeedsEvidence |
| M014 / M01-F026-M014 | `HRESULT STDMETHODCALLTYPE CFakePP::Pause()` | 426–442 / 181 | Reviewed（有限静态）；[报告](../../reviews/m01-av/M01-C03-M014.md)；CandidateOnly / NeedsEvidence |
| M015 / M01-F026-M015 | `HRESULT STDMETHODCALLTYPE CFakePP::SetRate(double dblRate)` | 451–484 / 108（dRate同参） | Reviewed（有限静态）；[报告](../../reviews/m01-av/M01-C03-M015.md)；CandidateOnly / NeedsEvidence |

后页[002](methods-c03-002.md)；[清单总入口](types-c03.md)；[唯一累计索引](../../reviews/m01-av/index.md)。本页Reviewed15/known15。支持/配置/映射及父验收Unknown未勾；NotRun，Stage3GlobalLocked至全部13模块第二阶段全部结束且另获授权。本批后续M016–M018见002；不自动领取其他方法。
