# M08 H83 线段分格配置与 sink 交接

<a id="h83-line-configuration-review"></a>

[串行领取](../../reviews/m01-av/index.md#m08-serial-after-h82-software-fallback) · [H83 组任务](checklist-004.md#h83-task) · [物理归属](../../inventory/m08-device/files-003.md#L16-L17) · [权威账](index.md#h83-line-configuration-local)。

## 九键查重与新增定义

原账为 [线段首片](methods-h83-waffler.md#h83-line-waffler-review) 1 键及 [三角形职责](methods-h83-waffler.md#h83-triangle-waffler-package) 8 键。本包不是纯重复：首片曾把线段 `Set`／`SetSink` 作为支持边，但没有逐签名交付；三角形包明确排除线段配置，三角形同名成员不配对到线段类。原九键不重读、不重审、不重计；只补 H83b 三个不同的显式定义：

- [x] `LineWaffler<T>::LineWaffler()` · [H83b L167–173][ctor]。空构造不初始化分区字段或消费者；不能把栈上构造当作节点已配置。候选类没有显式构造，默认字段状态也不构成可用配置。
- [x] `void LineWaffler<T>::Set(float, float, float, ILineSink<T> *)` · [H83b L177–196][set]。写入 `a/b`，把 `c` 转为 `double` 后用 `modf` 取带符号小数部分，再存回 `float`；保存传入的借用 sink，不检查 null，不接管所有权。候选先校验委托非 null，再存 `a/b`、`c - MathF.Truncate(c)` 和委托。有限普通值的格线配置可对照，负零的符号不作逐位等价承诺。
- [x] `void LineWaffler<T>::SetSink(ILineSink<T> *)` · [H83b L198–201][sink]。仅更换借用指针，不改变分区；候选 `SetConsumer` 也仅换回调，但在写入前拒绝 null。候选两条配置见 [L8–30][managed]，拒绝 null 不等于原生 HRESULT 合同。

三键均 `SourceLocated / Reviewed`（静态），无外层 DBG 门，`mapping=NeedsEvidence`，`finding=NoneRecorded`；不另造 methodId。

## 直接支持：接线及借用寿命

- **原生。** [H75a 接线][builder]按启用的纹理坐标顺序取每个矩阵的第一列、第二列；仅在 `a²+b² < 16` 时接入（[最小格宽 0.25px][width]），`Set` 暂接下一数组槽，末个已用节点由 `SetSink` 改接 `m_pVB`，再返回首节点。没有节点时 helper 返回 `m_pVB` 并标记未用；[扫描调用方][caller]清掉该返回值，仅在靠近视口顶行时重新选缓冲 sink，其余走直接线列表。数组由扫描调用栈持有；[同步调用][dispatch]借用局部 `PointXYA`，首个失败经 `IFC` 退出，已发送片段不因配置或换接而回滚。这里不推断缓冲提交或资源所有权转移。
- **候选。** [BuildLine][managed-builder]先给节点装占位委托，完成收集后依序换成下一节点或最终委托；无节点时交回最终委托与 `false`。节点和终端随委托引用存活，不是原生栈借用。对有限平方和，门限相等时两端均不接入；原生 `<` 排除 NaN，候选 [`>=` 提前退出][managed-filter]不排除 NaN，生产可达性待证。[扫描 sink 分流][managed-caller]与原生同样先看实际成链，再看视口顶行；终端拓扑差异只回链 [H75 扫描证据](methods-h75-complex-scan.md#几何状态与退化)，不以候选普通线列表接线替代扫描生产绑定。

`ILineSink<T>::AddLine` 纯虚声明、配对声明及模板实例不计定义；评分／插值等已有支持仅回链。`BuildWafflePipeline`、`AddComplexScan` 与末端缓冲写入留 H75，只作接线证据，不重计。H84 文档支持不重走。

**待证边界。** 有效生产配置、实际终端绑定、C5 逐键等价和验收仍 `NeedsEvidence`。另获授权后，核无节点／单节点／多节点、两列顺序、正负平移及门限等号两侧，确认换 sink 不改变分区，并比对同一配置下终端回调顺序和首错传递；异常数值及 null 单列，不当作普通生产等价。H83 保持 `PendingExpansion`，正式分母 `Unknown / MethodInventoryIncomplete`；组子门、P、M08 及全局正式门不动。x86 Managed／x64 Managed／x86 Native／x64 Native 均 `NotRun`；`Stage3=GlobalLocked`。

[ctor]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/Waffler.h#L167-L173
[set]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/Waffler.h#L177-L196
[sink]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/Waffler.h#L198-L201
[width]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hwvertexbuffer.cpp#L100
[builder]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hwvertexbuffer.cpp#L1870-L1940
[caller]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hwvertexbuffer.cpp#L1557-L1587
[dispatch]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hwvertexbuffer.cpp#L1662-L1673
[managed]: ../../../Code/WpfGfxShape/Core/Direct3D9LineWaffler.cs#L8-L30
[managed-builder]: ../../../Code/WpfGfxShape/Core/Direct3D9WafflePipelineBuilder.cs#L41-L62
[managed-filter]: ../../../Code/WpfGfxShape/Core/Direct3D9WafflePipelineBuilder.cs#L87-L135
[managed-caller]: ../../../Code/WpfGfxShape/Core/Direct3D9ComplexScanLineBuilder.cs#L17-L55
