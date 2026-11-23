# M01 A03 每签名检查框

[完整方法清单](../../inventory/m01-av/methods-a03.md) · [类型/声明/宏分类](../../inventory/m01-av/types-a03.md)。真实queue A03 F039/F040完整读取后建立；六个显式方法已分别完成静态review并勾选，非Equivalent/Passed。cpp=MediaInstance.cpp，h=MediaInstance.h。累计与调度仅见[进度唯一真源](../../reviews/m01-av/index.md)。

- [x] M01-F039-M001 `static HRESULT MediaInstance::Create(__in CEventProxy *pCEventProxy, __deref_out MediaInstance **ppMediaInstance)` — cpp:31–58 / h:35–40。
- [x] M01-F039-M002 `HRESULT MediaInstance::Init(void)` — cpp:60–74 / h:42–45。
- [x] M01-F039-M003 `STDMETHODIMP MediaInstance::HrFindInterface(__in_ecount(1) REFIID riid, __deref_out void **ppv)` — cpp:83–88 / h:69。
- [x] M01-F039-M004 `MediaInstance::MediaInstance(__in UINT uiID, __in CEventProxy *pCEventProxy)` — cpp:94–109 / h:73–76。
- [x] M01-F039-M005 `MediaInstance::~MediaInstance(void)` — cpp:111–117 / h:78–80。
- [x] M01-F039-M006 `UINT MediaInstance::GetID(void) const` — cpp:119–126 / h:47–50。

## 支持与待证门（不替代方法框）

- [x] S01 h:52–56 GetMediaEventProxy声明已核来源，定义转A04/F041-M002，声明不重计；[处置证据](../../reviews/m01-av/a03-support-disposition.md)。
- [x] S02 h:58–62 GetCompositionNotifier声明已核来源，定义转A04/F041-M001，声明不重计；[处置证据](../../reviews/m01-av/a03-support-disposition.md)。
- [x] S03 h:85–87私有复制构造仅声明，NonCopyableSupport不计可执行分母；[处置证据](../../reviews/m01-av/a03-support-disposition.md)。
- [x] S04 h:89–92私有赋值仅声明，NonCopyableSupport不计可执行分母；[处置证据](../../reviews/m01-av/a03-support-disposition.md)。
- [ ] DECLARE_COM_BASE/DECLARE_METERHEAP_CLEAR、tmh及宏/DBG/SDK/架构闭包完成。
- [ ] 继承COM、成员/事件代理共享寿命与失败清理支持合同闭合。
- [ ] 候选逐方法双向映射及CandidateOnly全量独立清单完成；现仅queue文件级NeedsEvidence。
- [ ] A03全方法已审及支持闭包完成。

h:85–87私有拷贝构造、h:89–92赋值为NonCopyableSupport仅声明（h:82–84明确注释），分列在types页，无函数体，不建立伪可执行方法框。六个匹配声明不重计。全部六个显式定义SourceLocated / UnmappedNeedsEvidence / Reviewed / finding=NeedsEvidence，非Equivalent/Passed，不把无本地条件编译当配置证明。

本轮仅同步既有六方法交付；累计与后续边界仅见[进度唯一真源](../../reviews/m01-av/index.md)，本页不另设下一方法。支持宏、声明、CandidateOnly全量及支持闭包仍待证，上述父门保持未勾；完整分母Unknown / MethodInventoryIncomplete。Stage3 GlobalLocked直到全部13模块第二阶段完成且另获修复授权；x86/x64/托管NotRun。无委派、终端、脚本、运行、构建、测试、源码修改或修复。
