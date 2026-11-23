# C03 方法清单 003：M031–M043

继001约定：全部DBG!=0、SourceLocated；M031–M043 Reviewed（有限静态），各独立短报告已写后立即全文回读再登记，各N01 NeedsEvidence、Confirmed0，候选映射仍待证。HRESULT签名均STDMETHODCALLTYPE，唯CreateDevice为普通HRESULT方法；BeginRender/EndRender定义文本为HRESULT，按头声明保留调用约定。

| C03键 / 唯一methodId | 完整限定签名 | cpp完整范围 / h声明 | 状态 |
|---|---|---|---|
| M031 / M01-F026-M031 | `HRESULT STDMETHODCALLTYPE CFakePP::NeedUIFrameUpdate()` | 815–819 / 157 | Reviewed（有限静态）；[报告](../../reviews/m01-av/M01-C03-M031.md) |
| M032 / M01-F026-M032 | `HRESULT STDMETHODCALLTYPE CFakePP::Shutdown()` | 829–850 / 159 | Reviewed（有限静态）；[报告](../../reviews/m01-av/M01-C03-M032.md) |
| M033 / M01-F026-M033 | `HRESULT STDMETHODCALLTYPE CFakePP::ProcessExitHandler()` | 859–865 / 161 | Reviewed（有限静态）；[报告](../../reviews/m01-av/M01-C03-M033.md) |
| M034 / M01-F026-M034 | `HRESULT STDMETHODCALLTYPE CFakePP::HrFindInterface(__in_ecount(1) REFIID riid, __deref_out void **ppvObject)` | 875–913 / 174（ppv同参） | Reviewed（有限静态）；[报告](../../reviews/m01-av/M01-C03-M034.md) |
| M035 / M01-F026-M035 | `HRESULT STDMETHODCALLTYPE CFakePP::BeginComposition(__in CMilSlaveVideo *pCaller, __in BOOL displaySetChanged, __in BOOL syncChannel, __inout LONGLONG *pLastCompositionSampleTime, __out BOOL *pbFrameReady)` | 919–939 / 54–60 | Reviewed（有限静态）；[报告](../../reviews/m01-av/M01-C03-M035.md) |
| M036 / M01-F026-M036 | `HRESULT CFakePP::CreateDevice(__deref_out CD3DDeviceLevel1 **ppD3DDevice)` | 942–998 / 196–200 | Reviewed（有限静态）；[报告](../../reviews/m01-av/M01-C03-M036.md) |
| M037 / M01-F026-M037 | `HRESULT STDMETHODCALLTYPE CFakePP::BeginRender(__in_ecount_opt(1) CD3DDeviceLevel1 *pDeviceLevel1, __deref_out_ecount(1) IWGXBitmapSource **ppWGXBitmapSource)` | 1015–1094 / 62–65（ppMILBitmapSource同参） | Reviewed（有限静态）；[报告](../../reviews/m01-av/M01-C03-M037.md) |
| M038 / M01-F026-M038 | `HRESULT STDMETHODCALLTYPE CFakePP::EndRender()` | 1101–1112 / 67–68 | Reviewed（有限静态）；[报告](../../reviews/m01-av/M01-C03-M038.md) |
| M039 / M01-F026-M039 | `HRESULT STDMETHODCALLTYPE CFakePP::EndComposition(__in CMilSlaveVideo *pCaller)` | 1114–1120 / 70–72 | Reviewed（有限静态）；[报告](../../reviews/m01-av/M01-C03-M039.md) |
| M040 / M01-F026-M040 | `HRESULT STDMETHODCALLTYPE CFakePP::GetContentRectF(__out_ecount(1) MilPointAndSizeF *prcContent)` | 1130–1160 / 78–80 | Reviewed（有限静态）；[报告](../../reviews/m01-av/M01-C03-M040.md) |
| M041 / M01-F026-M041 | `HRESULT STDMETHODCALLTYPE CFakePP::GetContentRect(__out_ecount(1) MilPointAndSizeL *prcContent)` | 1171–1191 / 74–76 | Reviewed（有限静态）；[报告](../../reviews/m01-av/M01-C03-M041.md) |
| M042 / M01-F026-M042 | `HRESULT STDMETHODCALLTYPE CFakePP::RegisterResource(__in CMilSlaveVideo *pSlaveVideo)` | 1199–1215 / 84–86 | Reviewed（有限静态）；[报告](../../reviews/m01-av/M01-C03-M042.md) |
| M043 / M01-F026-M043 | `HRESULT STDMETHODCALLTYPE CFakePP::UnregisterResource(__in CMilSlaveVideo *pSlaveVideo)` | 1222–1239 / 88–90 | Reviewed（有限静态）；[报告](../../reviews/m01-av/M01-C03-M043.md) |

本页Reviewed13/known13，NotReviewed0；M039–M043五份既有报告已逐份完整回读，完整限定签名、methodId及本页已有Reviewed行和报告链接一致。本次仅登记收尾：真实方法框003补五勾及链接、types-c03补五报告链接及M044–M057未审范围、唯一review索引同步M01 Reviewed846/known860和C03 Reviewed43/known57；前三文档均写后立即回读，本库存最后写入并立即全文回读。五报告此前各独立写后立即回读，本次不重写、不新审源码或candidate、不新增行为结论、不重复计数，支持局部不计数。各N01 NeedsEvidence、Confirmed0，CandidateOnly / NeedsEvidence；支持/配置/映射及父验收Unknown未勾；NotRun，Stage3GlobalLocked至全部13模块第二阶段全部结束且另获授权；不修复，不推Equivalent、Passed、NotImplemented、等价或缺实现。
