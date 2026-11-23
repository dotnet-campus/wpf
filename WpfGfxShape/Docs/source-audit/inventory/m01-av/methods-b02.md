# B02 方法1/2：Optional构造及赋值

[类型/配置去重](types-b02.md) · [下页](methods-b02-002.md) · [完整签名框](../../checklists/m01-av/methods-b02.md)
原根S=`src/Microsoft.DotNet.Wpf/src/WpfGfx/core/av/`；owner=M01-F047 playerstate.inl；声明F046 playerstate.h。source=SourceLocated，mapping/finding=NeedsEvidence，候选入口IndependentMediaIdentity.cs不证明等价；执行NotRun。

| methodId | 完整签名 | 定义 / 声明 | review |
|---|---|---|---|
| M01-F047-M001 | template<class T> inline Optional<T>::Optional() | inl:28–33及37–42，同签名两配置体 / h:49–50 | Reviewed / RelatedCandidate / I014 NeedsEvidence；[review](../../reviews/m01-av/M01-B02-M001.md) |
| M01-F047-M002 | template<class T> inline Optional<T>::Optional(T value) | inl:48–55 / h:52–55 | Reviewed / RelatedCandidate / I014 NeedsEvidence；[独立段](../../reviews/m01-av/M01-B02-M002-M004.md) |
| M01-F047-M003 | template<class T> inline Optional<T>& Optional<T>::operator=(__in T value) | inl:59–71 / h:57–61 | Reviewed / RelatedCandidate / I014 NeedsEvidence；[独立段](../../reviews/m01-av/M01-B02-M002-M004.md) |

两页展开七唯一方法、八物理体，B01声明不重计。M002–M004、M005–M007按3+3两批三个独立段实际写入全文回读后才勾框、同步inventory；每批index/I014写后回读。当前Reviewed349 / known349，B02 7/7，仅本地模板静态交付，非Equivalent/Passed，Confirmed0、NotImplemented0。完整M01分母Unknown。下一真实队列仅名：B03 — F058 SharedState.cpp；F059 SharedState.h，不展开不计数。支持/实例/映射/配置/CandidateOnly/父验收Unknown，父项不勾；Stage3GlobalLocked，全部13模块第二阶段结束且另获授权前不修复。
