# M08 X26 三维向量基类值操作与比较

<a id="x26-vector3-base-review"></a>

[X26 组](checklist-006.md#x26-vector3-base) · [权威账](index.md#vector3-base-local) · [物理键 X26](../../inventory/m08-device/files-003.md#L72)。以物理 fileId＋限定类型＋完整签名去重；`B`＝`dxlayer::basetypes<dxapi::xmath>::vector3_base_t`。仅结转以下 9 个此前未计的定义。

## 构造、指针转换与复制赋值

- [x] [`B::B()` L24](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/common/DirectXLayer/XMath/base/vector3_base_t.hpp#L24)：三个分量显式初始化为零。
- [x] [`B::B(const FLOAT*)` L25–26](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/common/DirectXLayer/XMath/base/vector3_base_t.hpp#L25)：读 `values[0..2]` 后分别复制到 `x/y/z`，不保留指针；要求输入可读三项，定义内无空值或长度检查。
- [x] [`B::B(FLOAT, FLOAT, FLOAT)` L27–28](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/common/DirectXLayer/XMath/base/vector3_base_t.hpp#L27)：按参数顺序初始化 `x/y/z`。
- [x] [`B::B(const B&)` L29–30](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/common/DirectXLayer/XMath/base/vector3_base_t.hpp#L29)：以来源三分量委托分量构造，形成独立值。
- [x] [`B::operator float*()` L35–38](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/common/DirectXLayer/XMath/base/vector3_base_t.hpp#L35)：返回可写的 `&x`，借用自身存储，不作快照。
- [x] [`B::operator float const*() const` L40–43](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/common/DirectXLayer/XMath/base/vector3_base_t.hpp#L40)：返回只读的 `&x`；借用受对象生命周期约束。两个定义只直接证明首分量地址，不单凭该返回式认定数组或 ABI 合同。
- [x] [`B& B::operator=(const B&)` L85–92](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/common/DirectXLayer/XMath/base/vector3_base_t.hpp#L85)：依次复制同名分量并返回 `*this` 的引用；自赋值逐项保持原值。

## 相等与不等比较

- [x] [`bool B::operator==(const B&) const` L139–146](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/common/DirectXLayer/XMath/base/vector3_base_t.hpp#L139)：按 `x/y/z` 顺序调用 `comparer<float>::is_essentially_equal_to`，以 `&&` 短路合取；不写回输入，不是逐位比较。
- [x] [`bool B::operator!=(const B&) const` L148–151](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/common/DirectXLayer/XMath/base/vector3_base_t.hpp#L148)：直接取上述相等结果的逻辑反，不另设判据。

## 计数与待证边界

比较辅助、X34 继承及既有值交接／算术引用仅作直接边，不另计；原 X26 算术 11 定义不重计。比较容差及特殊浮点、消费者实际重载、有效配置／SDK、ABI 和候选映射不由本批静态签名结转确认。组仍 `PendingExpansion`，完整分母仍 `Unknown / MethodInventoryIncomplete`；正式门不动，四格 `NotRun`，`Stage3=GlobalLocked`。[后续 X25 结转](../../reviews/m01-av/index.md#m08-x25-next)另记。
