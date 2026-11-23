# M01 A08 完整签名框 1/2

[组](checklist-001.md) · [inventory](../../inventory/m01-av/methods-a08.md) · [宏体框](methods-a08-002.md)。初建全部NotReviewed；只在独立report写后回读再勾。每框仅表示静态交付，不表示等价或运行通过。

- [x] M01-F072-M001 `Wmp11ClientSite::Wmp11ClientSite(__in UINT uiID)` — cpp:20–26 / h:80–82；[报告已完整回读](../../reviews/m01-av/M01-A08-M001.md)。
- [x] M01-F072-M002 `virtual Wmp11ClientSite::~Wmp11ClientSite()` — cpp:35–38 / h:84；[报告已完整回读](../../reviews/m01-av/M01-A08-M002.md)。
- [x] M01-F072-M003 `static HRESULT Wmp11ClientSite::Create(__in UINT uiID, __deref_out Wmp11ClientSite **ppSetup)` — cpp:47–70 / h:39–44；[前序核读证据报告已完整回读](../../reviews/m01-av/M01-A08-M003.md)。
- [x] M01-F072-M004 `HRESULT STDMETHODCALLTYPE Wmp11ClientSite::QueryService(REFGUID guidService, REFIID riid, void **ppv)` — cpp:80–84 / h:52。
- [x] M01-F072-M005 `HRESULT STDMETHODCALLTYPE Wmp11ClientSite::HrFindInterface(__in_ecount(1) REFIID riid, __deref_out void **ppvObject)` — cpp:94–152 / h:76。
- [x] M01-F072-M006 `HRESULT STDMETHODCALLTYPE Wmp11ClientSite::GetServiceType(__out BSTR *pType)` — cpp:154–168 / h:60；[独立报告已全文回读](../../reviews/m01-av/M01-A08-M006.md)。
- [x] M01-F072-M007 `HRESULT STDMETHODCALLTYPE Wmp11ClientSite::GetScriptableObject(__out BSTR *pName, __deref_out IDispatch **ppDispatch)` — cpp:170–178 / h:59；[独立报告已全文回读](../../reviews/m01-av/M01-A08-M007.md)。
- [x] M01-F072-M008 `HRESULT STDMETHODCALLTYPE Wmp11ClientSite::GetContainer(LPOLECONTAINER FAR* ppContainer)` — cpp:189–197 / h:65；[独立报告已全文回读](../../reviews/m01-av/M01-A08-M008.md)。
- [x] M01-F072-M009 `HRESULT STDMETHODCALLTYPE Wmp11ClientSite::GetMoniker(DWORD dwAssign, DWORD dwWhichMoniker, IMoniker **ppmk)` — cpp:204–213 / h:66；[M009独立证据段已全文回读](../../reviews/m01-av/M01-A08-M009-M013.md)。

## 支持/验收门（未知不勾）

- [ ] S01 cpp/h物理内容到方法/声明/宏/配置支持路径完整验收；已核读范围见[类型页](../../inventory/m01-av/types-a08.md)，不将局部列全等同完整生成闭包。
- [ ] S02 tmh/TRACEF、MtExtern/MtDefine、RIP/RRETURN及导入配置/SDK/DBG具体展开和适用性验收；不能解析/未读取内容Unknown，不填零。
- [ ] S03 每项候选调用边/反证边界、双向映射及CandidateOnly完成；无同名不判缺实现。
- [ ] S04 NeedsEvidence逐项补证及模块验收决定，问题有独立owner与下一动作。
- [ ] S05 inventory↔两页签名框↔review/issues↔组/索引双向对账及父门全部成立。

A08父项未勾；完整M01分母Unknown。x86/x64/托管NotRun。GlobalStage3Locked直到13模块阶段二完成并另获修复授权。
