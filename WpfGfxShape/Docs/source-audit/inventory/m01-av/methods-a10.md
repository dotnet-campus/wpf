# A10 方法1/3：F078 M001–M015

[类型/计数/配置分类](types-a10.md) · [后15? 实为余14项](methods-a10-002.md) · [宏9项](methods-a10-003.md) · [签名框](../../checklists/m01-av/methods-a10.md)
S=src/Microsoft.DotNet.Wpf/src/WpfGfx/core/av/WmpPlayer.cpp。所有签名均CWmpPlayer作用域；HRESULT STDMETHODCALLTYPE为STDMETHODIMP展开。h同名声明配对不重计；default；source=SourceLocated；初始review=NotReviewed，finding=NoneRecorded；x86/x64/托管NotRun。
候选C=WpfGfxShape/Code/WpfGfxShape/Core/Av/。M001 RelatedCandidate：IndependentMediaIdentity.cs:132–146私有构造/Create及SystemMediaSource.cs:10构造；M002 RelatedCandidate：IndependentMediaIdentity.cs:819–863、892–896、920–948关闭及最终释放切片。M003 RelatedCandidate：SystemMediaSource.cs:12–29、IndependentMediaIdentity.cs:20、57–75、132–145与Abi/MediaExports.cs:11–23创建链；见[M003独立报告](../../reviews/m01-av/M01-A10-M003.md)。M004 RelatedCandidate：SystemMediaSource.cs:10–29及IndependentMediaIdentity.cs:11–75、89–94、132–145初始化/登记/事件引用切片，见[M004独立报告](../../reviews/m01-av/M01-A10-M004.md)。M005 RelatedCandidate：IndependentMediaIdentity.cs:147–219、950–956的Resolve/BeginOpen及非托管Open入口，见[M005独立报告](../../reviews/m01-av/M01-A10-M005.md)。M006–M010 RelatedCandidate：IndependentMediaIdentity.cs中Stop/BeginSeek、Close/BeginClose、Rate/BeginPlay及Height/Width/Dimension局部实现，分别见[M006](../../reviews/m01-av/M01-A10-M006.md)、[M007](../../reviews/m01-av/M01-A10-M007.md)、[M008](../../reviews/m01-av/M01-A10-M008.md)、[M009](../../reviews/m01-av/M01-A10-M009.md)、[M010](../../reviews/m01-av/M01-A10-M010.md)独立报告。M011–M015 RelatedCandidate：IndependentMediaIdentity.cs 的 Volume/Balance/SetAudioTarget、Scrub、Length/QueryLength、Seek/BeginSeek，原量化/目标提交与候选缓存、状态、异步错误边详见[M011–M015五独立段报告](../../reviews/m01-av/M01-A10-M011-M015.md)。十五项mapping/finding NeedsEvidence，见[I013](../../issues/m01-av/M01-AV-I013.md)，非等价。其余23项逐项NeedsEvidence（尚未定向定位候选，不是缺实现）。

| methodId | 完整签名 | cpp定位 | review / mapping |
|---|---|---|---|
| M01-F078-M001 | CWmpPlayer::CWmpPlayer(__in MediaInstance *pMediaInstance) | 22–36 | [Reviewed](../../reviews/m01-av/M01-A10-M001.md) / NeedsEvidence（I013） |
| M01-F078-M002 | CWmpPlayer::~CWmpPlayer() | 45–57 | [Reviewed](../../reviews/m01-av/M01-A10-M002.md) / NeedsEvidence（I013） |
| M01-F078-M003 | static HRESULT STDMETHODCALLTYPE CWmpPlayer::Create(__in MediaInstance *pMediaInstance, __in bool canOpenAnyMedia, __deref_out CWmpPlayer **ppPlayer) | 66–97 | [Reviewed](../../reviews/m01-av/M01-A10-M003.md) / NeedsEvidence（I013） |
| M01-F078-M004 | HRESULT CWmpPlayer::Init(__in bool canOpenAnyMedia) | 99–133 | [Reviewed](../../reviews/m01-av/M01-A10-M004.md) / NeedsEvidence（I013） |
| M01-F078-M005 | HRESULT STDMETHODCALLTYPE CWmpPlayer::Open(__in LPCWSTR pwszURL) | 144–188 | [Reviewed](../../reviews/m01-av/M01-A10-M005.md) / NeedsEvidence（I013） |
| M01-F078-M006 | HRESULT STDMETHODCALLTYPE CWmpPlayer::Stop() | 198–219 | [Reviewed](../../reviews/m01-av/M01-A10-M006.md) / NeedsEvidence（I013） |
| M01-F078-M007 | HRESULT STDMETHODCALLTYPE CWmpPlayer::Close() | 229–260 | [Reviewed](../../reviews/m01-av/M01-A10-M007.md) / NeedsEvidence（I013） |
| M01-F078-M008 | HRESULT STDMETHODCALLTYPE CWmpPlayer::SetRate(__in double dRate) | 269–293 | [Reviewed](../../reviews/m01-av/M01-A10-M008.md) / NeedsEvidence（I013） |
| M01-F078-M009 | HRESULT STDMETHODCALLTYPE CWmpPlayer::GetNaturalHeight(__out UINT *puiHeight) | 303–320 | [Reviewed](../../reviews/m01-av/M01-A10-M009.md) / NeedsEvidence（I013） |
| M01-F078-M010 | HRESULT STDMETHODCALLTYPE CWmpPlayer::GetNaturalWidth(__out UINT *puiWidth) | 329–346 | [Reviewed](../../reviews/m01-av/M01-A10-M010.md) / NeedsEvidence（I013） |
| M01-F078-M011 | HRESULT STDMETHODCALLTYPE CWmpPlayer::SetVolume(__in double dblVolume) | 357–390 | [Reviewed](../../reviews/m01-av/M01-A10-M011-M015.md#m01-f078-m011--setvolumedouble) / NeedsEvidence（I013） |
| M01-F078-M012 | HRESULT STDMETHODCALLTYPE CWmpPlayer::SetBalance(__in double dblBalance) | 400–434 | [Reviewed](../../reviews/m01-av/M01-A10-M011-M015.md#m01-f078-m012--setbalancedouble) / NeedsEvidence（I013） |
| M01-F078-M013 | HRESULT STDMETHODCALLTYPE CWmpPlayer::SetIsScrubbingEnabled(__in bool isScrubbingEnabled) | 436–458 | [Reviewed](../../reviews/m01-av/M01-A10-M011-M015.md#m01-f078-m013--setisscrubbingenabledbool) / NeedsEvidence（I013） |
| M01-F078-M014 | HRESULT STDMETHODCALLTYPE CWmpPlayer::GetMediaLength(__out LONGLONG *pllLength) | 467–487 | [Reviewed](../../reviews/m01-av/M01-A10-M011-M015.md#m01-f078-m014--getmedialengthlonglong) / NeedsEvidence（I013） |
| M01-F078-M015 | HRESULT STDMETHODCALLTYPE CWmpPlayer::SetPosition(__in LONGLONG llTime) | 498–528 | [Reviewed](../../reviews/m01-av/M01-A10-M011-M015.md#m01-f078-m015--setpositionlonglong) / NeedsEvidence（I013） |

参数拼写差异dRate/dblRate不造重载；h顺序不替代cpp定义顺序。M011–M015既有五独立段报告已完整回读，真实框已勾，本页对应行登记Reviewed；M015终点按报告校正528。支持/候选不另计。当前累计仅以[唯一review索引](../../reviews/m01-av/index.md)为真源，不在多入口复制动态数。RelatedCandidate，mapping/finding NeedsEvidence（I013），非等价/通过。完整M01分母及支持/配置/映射/验收Unknown，父门不勾，NotRun；全部13模块第二阶段完成且另获授权前Stage3GlobalLocked（GlobalStage3Locked），不修复。
