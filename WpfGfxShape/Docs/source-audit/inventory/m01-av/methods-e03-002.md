# M01 E03 方法002：宏实例与E04关联inline

[类型](types-e03.md) · [001](methods-e03-001.md) · [签名框](../../checklists/m01-av/methods-e03.md) · [四方法独立短段报告](../../reviews/m01-av/M01-E03-COM-E04-inline.md)

| 唯一ID（前缀M01-） | 完整签名 | 定义证据 | 状态/映射 |
|---|---|---|---|
| F035-M001 | `STDMETHODIMP_(ULONG) CMFMediaBuffer::AddRef(void)` | h52实例；common/shared/milcom.h54，完整体return InternalAddRef()；cpp29–40基类支持 | Reviewed / NeedsEvidence；报告AddRef独立段 |
| F035-M002 | `STDMETHODIMP_(ULONG) CMFMediaBuffer::Release(void)` | h52实例；milcom.h55，完整体return InternalRelease()；cpp42–61基类支持 | Reviewed / NeedsEvidence；报告Release独立段 |
| F035-M003 | `STDMETHODIMP CMFMediaBuffer::QueryInterface(REFIID riid, void **ppvObject)` | h52实例；milcom.h56–57，完整体return InternalQueryInterface(riid, ppvObject)；cpp63–102支持 | Reviewed / NeedsEvidence；报告QI独立段 |
| F036-M001 | `inline LONG CMFMediaBuffer::GetContinuity(void) const` | h114–118声明，h180包含inl；inl22–30完整体return m_continuity | Reviewed / NeedsEvidence；报告inline独立段；E04唯一owner，不重复增量 |

宏实际使用STDMETHOD_/STDMETHOD，保留ULONG/HRESULT与COM调用约定；三个类内inline体不是声明。宏模板M11 owner仅支持，不重复其分母；本组未见DECLARE_METERHEAP分配宏，不从邻组复制六个分配函数。cpp中new派生类型不生成CMFMediaBuffer自定义operator new。

四段报告已按1–12、13–22、23–30全文回读后登记四个Reviewed框。新增Reviewed4，M01 Reviewed685/known685，E03 16/16，E04 1/1；本闭包17唯一physical owner不变，known不增加。原QI成功对输出接口AddRef、失败清NULL、空输出E_INVALIDARG已补足；候选身份及四N01仍归[I001](../../issues/m01-av/M01-E03-I001.md) NeedsEvidence，Confirmed0，非Equivalent/NotImplemented，不修复。
完整模块/配置分母Unknown；支持、映射、验收及组/模块/全局父门Unknown不勾；x86/x64/托管NotRun。Stage3GlobalLocked至全部13模块二阶段全审且另获授权。下一真实queue组仅名字：E05 — hwmediabuffer.cpp / hwmediabuffer.h；不展开。
