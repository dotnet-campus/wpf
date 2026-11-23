# C06 001 完整签名清单（M001–M011已勾，11/11）

勾选仅代表独立有限静态review已落盘并全文回读，不代表等价或验收。F023=core/av/evrpresenter.cpp，F024=core/av/EvrPresenter.h，完整根路径及证据见[库存001](../../inventory/m01-av/methods-c06-001.md)。范围均闭区间；签名按实现保留SAL/返回标记，static来自静态声明。声明与定义去重。

- [x] M01-F023-M001 `static HRESULT EvrPresenter::Create(__in MediaInstance *pMediaInstance, __in UINT resetToken, __in CWmpStateEngine *pWmpStateEngine, __in CDXVAManagerWrapper *pDXVAManagerWrapper, __deref_out EvrPresenterObj **ppEvrPresenter)`；定义44–88；体53–88；h63–71；Reviewed；[独立报告/N01](../../reviews/m01-av/M01-C06-M001.md) NeedsEvidence。
- [x] M01-F023-M002 `HRESULT EvrPresenter::Init()`；定义101–121；体103–121；h73–76；Reviewed；[独立报告/N02](../../reviews/m01-av/M01-C06-M002.md) NeedsEvidence。
- [x] M01-F023-M003 `STDMETHODIMP EvrPresenter::ProcessMessage(MFVP_MESSAGE_TYPE eMessage, ULONG_PTR ulParam)`；定义133–190；体141–190；h81–84；Reviewed；[独立报告/N03](../../reviews/m01-av/M01-C06-M003.md) NeedsEvidence。
- [x] M01-F023-M004 `STDMETHODIMP EvrPresenter::GetCurrentMediaType(__deref_out IMFVideoMediaType **ppIMediaType)`；定义201–223；体207–223；h86–88；Reviewed；[独立报告/N04](../../reviews/m01-av/M01-C06-M004.md) NeedsEvidence。
- [x] M01-F023-M005 `STDMETHODIMP EvrPresenter::GetDeviceID(__out_ecount(1) IID *pDeviceID)`；定义234–251；体239–251；h93–95；Reviewed；[独立报告/N05](../../reviews/m01-av/M01-C06-M005.md) NeedsEvidence。
- [x] M01-F023-M006 `STDMETHODIMP EvrPresenter::InitServicePointers(__in IMFTopologyServiceLookup *pILookup)`；定义263–395；体269–395；h100–102；Reviewed；[独立报告/N06](../../reviews/m01-av/M01-C06-M006.md) NeedsEvidence。
- [x] M01-F023-M007 `STDMETHODIMP EvrPresenter::ReleaseServicePointers()`；定义407–450；体411–450；h104–106；Reviewed；[独立报告/N07](../../reviews/m01-av/M01-C06-M007.md) NeedsEvidence。
- [x] M01-F023-M008 `HRESULT EvrPresenter::ClockStarted(void)`；定义461–505；体466–505；h570–573；Reviewed；[独立报告/N08](../../reviews/m01-av/M01-C06-M008.md) NeedsEvidence。
- [x] M01-F023-M009 `STDMETHODIMP EvrPresenter::OnClockStart(MFTIME systemTime, MFTIME startOffset)`；定义516–531；体522–531；h111–114；Reviewed；[独立报告/N09](../../reviews/m01-av/M01-C06-M009.md) NeedsEvidence。
- [x] M01-F023-M010 `STDMETHODIMP EvrPresenter::OnClockStop(MFTIME systemTime)`；定义542–567；体547–567；h116–118；Reviewed；[独立报告/N10](../../reviews/m01-av/M01-C06-M010.md) NeedsEvidence。
- [x] M01-F023-M011 `STDMETHODIMP EvrPresenter::OnClockPause(MFTIME SystemTime)`；定义578–609；体583–609；h120–122；Reviewed；[独立报告/N11](../../reviews/m01-av/M01-C06-M011.md) NeedsEvidence。

本页known11 / Reviewed11 / NotReviewed0；M01 Reviewed910 / known990 / NotReviewed80；C06 Reviewed14 / known94 / NotReviewed80。不重复计known。Init、ReleaseServicePointers的头void/实现空参数，OnClockStart/Stop形参大小写差异均不另计。完整C06分母Unknown / MethodInventoryIncomplete；F025 inline归C07，宏/声明支持/配置Unknown独立列于[types-c06](../../inventory/m01-av/types-c06.md)，不拿未知填充分母。

- [ ] 支持闭包及候选映射：Unknown / NeedsEvidence。
- [ ] C06/M01/全部13模块第二阶段父验收：Unknown。
- [ ] 第三阶段：Stage3GlobalLocked，全部13模块第二阶段全结束且另获授权前不解锁。

M001–M009历史不重审不重计。本批仅登记M010–M014既有五份独立报告，均已全文回读并核对报告签名；本页实际勾选M010/M011，M012–M014见002。止于M014，不启动M015，不新增审查结论。Reviewed仅有限静态登记，非等价、非缺实现、非验收通过。x86/x64/托管NotRun。仅文档，无委派、终端脚本、运行、源码修改或artifacts整理。
