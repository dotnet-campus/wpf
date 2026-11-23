# B02 方法2/2：Optional匹配、掩码及比较

[上页](methods-b02.md) · [类型/配置](types-b02.md) · [签名框](../../checklists/m01-av/methods-b02.md)
原根S=`src/Microsoft.DotNet.Wpf/src/WpfGfx/core/av/`；owner=M01-F047，声明F046。source=SourceLocated；mapping/finding=NeedsEvidence；执行NotRun。

| methodId | 完整签名 | 定义 / 声明 | review |
|---|---|---|---|
| M01-F047-M004 | template<class T> bool Optional<T>::DoesMatch(T value) const | playerstate.inl:84–93 / playerstate.h:63 | Reviewed / RelatedCandidate / I014 NeedsEvidence；[独立段](../../reviews/m01-av/M01-B02-M002-M004.md) |
| M01-F047-M005 | template<class T> T Optional<T>::ApplyAsMask(T value) const | inl:105–121 / h:65 | Reviewed / RelatedCandidate / I014 NeedsEvidence；[独立段](../../reviews/m01-av/M01-B02-M005-M007.md) |
| M01-F047-M006 | template<class T> bool operator==(__in Optional<T>& o1, __in Optional<T>& o2) | inl:132–140 / h:97–101 | Reviewed / RelatedCandidate / I014 NeedsEvidence；[独立段](../../reviews/m01-av/M01-B02-M005-M007.md) |
| M01-F047-M007 | template<class T> bool operator!=(__in Optional<T>& o1, __in Optional<T>& o2) | inl:151–158 / h:103–107 | Reviewed / RelatedCandidate / I014 NeedsEvidence；[独立段](../../reviews/m01-av/M01-B02-M005-M007.md) |

本页四方法独立段均已实际写入全文回读后勾真实框；B02 7/7，Reviewed349 / known349，仅本地模板静态交付；两个自由函数保留原非const引用，不按值传或const引用改写签名。七方法总数与当前累计/续接以[首方法页](methods-b02.md)及[review索引](../../reviews/m01-av/index.md)为准；不是完整M01分母。父支持/配置/映射/验收Unknown且不勾；全部13模块第二阶段全审且另获授权前GlobalStage3Locked，不修复。
