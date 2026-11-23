# M01 A03 完整显式方法清单

[类型/声明/宏短页](types-a03.md) · [每签名框](../../checklists/m01-av/methods-a03.md) · [review索引](../../reviews/m01-av/index.md)。
S=`src/Microsoft.DotNet.Wpf/src/WpfGfx/core/av/`；F039=MediaInstance.cpp、F040=MediaInstance.h，均已完整读取。按cpp物理顺序编号，known6；六个匹配声明不重计。没有显式条件编译变体，宏/SDK/生成配置未知，详见类型页，不声称宏生成零方法。

所有下列行共同状态：SourceLocated / UnmappedNeedsEvidence / Reviewed / finding=NeedsEvidence；六方法报告见逐行链接，非Equivalent/Passed。x86=NotRun、x64=NotRun、托管=NotRun。Q为真实queue A03文件级候选`Core/Av/MediaInstance.cs`、`Core/Av/IndependentMediaIdentity.cs`（根`WpfGfxShape/Code/WpfGfxShape/`）；已有局部方法证据，完整双向映射及CandidateOnly全量仍待证，不由未映射推缺实现。累计与调度仅见[进度唯一真源](../../reviews/m01-av/index.md)。

| methodId | 精确限定签名 | cpp完整定义 | h匹配声明 | 条件/映射来源 | review |
|---|---|---|---|---|---|
| M01-F039-M001 | static HRESULT MediaInstance::Create(__in CEventProxy *pCEventProxy, __deref_out MediaInstance **ppMediaInstance) | 31–58 | 35–40 | 无显式条件变体；Q/部分映射NeedsEvidence | Reviewed：[M001](../../reviews/m01-av/M01-A03-M001.md) |
| M01-F039-M002 | HRESULT MediaInstance::Init(void) | 60–74 | 42–45 | 部分候选映射NeedsEvidence | Reviewed：[M002](../../reviews/m01-av/M01-A03-M002.md) |
| M01-F039-M003 | STDMETHODIMP MediaInstance::HrFindInterface(__in_ecount(1) REFIID riid, __deref_out void **ppv) | 83–88 | 69，STDMETHOD声明 | 同上；ABI宏待证 | Reviewed：[M003](../../reviews/m01-av/M01-A03-M003.md) |
| M01-F039-M004 | MediaInstance::MediaInstance(__in UINT uiID, __in CEventProxy *pCEventProxy) | 94–109，含初始化列表 | 73–76 | 部分候选映射NeedsEvidence | Reviewed：[M004](../../reviews/m01-av/M01-A03-M004.md) |
| M01-F039-M005 | MediaInstance::~MediaInstance(void) | 111–117 | 78–80 | 部分寿命候选映射NeedsEvidence | Reviewed：[M005](../../reviews/m01-av/M01-A03-M005.md) |
| M01-F039-M006 | UINT MediaInstance::GetID(void) const | 119–126 | 47–50 | 局部取值候选映射NeedsEvidence | Reviewed：[M006](../../reviews/m01-av/M01-A03-M006.md) |

## 不纳入本页显式定义分母

- h:52–56 `inline CMediaEventProxy& MediaInstance::GetMediaEventProxy(void)`、h:58–62 `inline CompositionNotifier& MediaInstance::GetCompositionNotifier(void)`：本组仅声明，A04/F041定义待展开与去重；不虚构定义位置。
- h:85–87 `MediaInstance::MediaInstance(__in const MediaInstance &)`、h:89–92 `MediaInstance & MediaInstance::operator=(__in const MediaInstance &)`：私有禁拷贝仅声明，各自单列，不计可执行方法。
- DECLARE_COM_BASE、DECLARE_METERHEAP_CLEAR及其他宏/生成项单列在types-a03；继承方法、编译器隐式特殊成员、数据初始化不伪装手写定义。宏/条件闭包待证。

A03六个显式方法均已Reviewed；本轮仅同步既有交付，不新增审查。累计与后续边界以[进度唯一真源](../../reviews/m01-av/index.md)为准，不保留本页独立调度。支持宏、声明、CandidateOnly全量及支持闭包未完成，父门不勾；完整分母Unknown / MethodInventoryIncomplete。Stage3 GlobalLocked直到全部13模块第二阶段完成且另获修复授权；不修复、不运行。
