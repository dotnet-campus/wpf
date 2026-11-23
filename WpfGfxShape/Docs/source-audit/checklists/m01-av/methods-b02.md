# B02 / M01-S2-B02 完整签名与支持框

[queue](../../plans/m01-av/queue-b.md) · [类型去重](../../inventory/m01-av/types-b02.md) · [方法1](../../inventory/m01-av/methods-b02.md) · [方法2](../../inventory/m01-av/methods-b02-002.md)
全部七签名已展开；框仅代表独立静态交付，不代表Equivalent或待证关闭。

- [x] M01-F047-M001 `template<class T> inline Optional<T>::Optional()`；inl:28–33/37–42，h:49–50；两配置体计一次。[独立review](../../reviews/m01-av/M01-B02-M001.md)及[I014 NeedsEvidence](../../issues/m01-av/M01-AV-I014.md)均已写入全文回读；仅静态交付。
- [x] M01-F047-M002 `template<class T> inline Optional<T>::Optional(T value)`；inl:48–55，h:52–55；[独立段](../../reviews/m01-av/M01-B02-M002-M004.md)已写入全文回读，仅静态交付。
- [x] M01-F047-M003 `template<class T> inline Optional<T>& Optional<T>::operator=(__in T value)`；inl:59–71，h:57–61；[独立段](../../reviews/m01-av/M01-B02-M002-M004.md)已写入全文回读，仅静态交付。
- [x] M01-F047-M004 `template<class T> bool Optional<T>::DoesMatch(T value) const`；inl:84–93，h:63；[独立段](../../reviews/m01-av/M01-B02-M002-M004.md)已写入全文回读，仅静态交付。
- [x] M01-F047-M005 `template<class T> T Optional<T>::ApplyAsMask(T value) const`；inl:105–121，h:65；[独立段](../../reviews/m01-av/M01-B02-M005-M007.md)已写入全文回读，仅静态交付。
- [x] M01-F047-M006 `template<class T> bool operator==(__in Optional<T>& o1, __in Optional<T>& o2)`；inl:132–140，h:97–101；[独立段](../../reviews/m01-av/M01-B02-M005-M007.md)已写入全文回读，仅静态交付。
- [x] M01-F047-M007 `template<class T> bool operator!=(__in Optional<T>& o1, __in Optional<T>& o2)`；inl:151–158，h:103–107；[独立段](../../reviews/m01-av/M01-B02-M005-M007.md)已写入全文回读，仅静态交付。

## 父支持与验收

- [ ] 模板实参、旧分析器分支、SAL及配置适用性闭包；Unknown。
- [ ] 候选双向映射及CandidateOnly闭包；Unknown。
- [ ] 初始化语义等待证全部验收；Unknown。
- [ ] 七方法全部静态交付及文档双向对账完成。
- [ ] B02组验收完成；模块完整分母Unknown，不能因局部清单展开而勾父项。

执行NotRun；GlobalStage3Locked，全部13模块第二阶段全审且另获授权前不修复。
