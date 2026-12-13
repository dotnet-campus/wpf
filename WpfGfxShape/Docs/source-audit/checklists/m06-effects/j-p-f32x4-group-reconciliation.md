# M06 J-P_f32x4 · F033/F066 本地余项

<a id="j-p-f32x4-physical"></a>

全文核读 `Collector/P_f32x4.cpp:1–65`、`Public/P_f32x4.h:1–118`，复用[既有 47 键和包含、继承支持证据](methods-j-p-f32x4.md#j-p-f32x4-contract)。补齐 F066 中四条同一代理职责：

| 本地定义 | 仅本层可确认的合同 |
|---|---|
| `C_f32x4 R_f32x4::Reciprocal() const`（77） | 将倒数操作类别传给 `UnaryOperation`，返回四浮点值包装。 |
| `C_f32x4 R_f32x4::Sqrt() const`（78） | 同一助手，传平方根类别。 |
| `C_f32x4 R_f32x4::Rsqrt() const`（79） | 同一助手，传倒平方根类别，未在此层组合前两调用。 |
| `C_u32x4 R_f32x4::ToInt32x4() const`（80） | 转给 `CrossOperation`，返回整数包装；不从包装签名推断舍入、异常结果或精度。 |

四条均为 `const` 代理接口，无本地检查或显式写回。私有 `UnaryOperation(OpType) const`、`CrossOperation(OpType) const`（95–96）只有声明，[既有绑定待证](methods-j-p-f32x4.md#j-p-f32x4-ne03)不作为两个已审定义，亦不把 `C_f32x4` 同名助手视为实现。F041 的配对声明、F064 的共享模板与 F011/F041 的下游证据均按原物理归属。

**本地显式定义 51/51**（F033 3，F066 48），净增 4；两条未绑定声明、构建/布局、C2 映射、执行和底层 NE03 保留。四格 NotRun；仅从本地组差集移出，不勾正式门。
