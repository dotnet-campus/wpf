# J-C_u128x1 · F015/F046 · 有限静态证据账

[组任务](checklist-002.md#j-u128x1-task) · [现行汇总](index.md#j-u128x1-local) · [原队列](../../plans/m06-effects/queue-001.md#L36) · [F015](../../inventory/m06-effects/files-001.md#L26) / [F046](../../inventory/m06-effects/files-002.md#L18)。签名均由 `C_u128x1::` 限定。未见 M06 既有 methodId，按物理定义位置去重，不新编。

## 布局、构造和复制

核读 F046:1–59、F015:1–113。F046:27–56 公开派生自 `C_XmmValue`，没有本类数据成员或显式对齐声明；128 位是值域宽度，不是 C++ 包装对象的大小或对齐保证。[XmmValue 既有证据](support-j-public.md#j-xmmvalue)仅支持基类分配 `vtXmm` 标识，不证明值已初始化。F015:15 包含 `precomp.h`；`SIMDJit.h`:33 包含 F046，`Collector.vcxproj`:64 列 F015，均仅为文本链。两文件的定义处无本地条件编译分支；无本地自由函数、模板、宏定义或显式析构。隐式与继承成员不计。

- [x] `C_u128x1()` · F046:30。空体，无本地初始化位值；不能把默认构造当作产生全零。
- [x] `C_u128x1(C_u128x1 const& src)` · F015:28–32 ↔ F046:32。登记从源标识到新对象标识的值复制，不复制包装标识本身。
- [x] `C_u128x1& operator=(C_u128x1 const& src)` · F015:45–51 ↔ F046:33。目标为现有对象标识，按引用返回 `*this`；无单独的自赋值分支。

## 整数右项：按值返回

- [x] `C_u128x1 operator&(C_u128x1 const& other) const` · F046:35。转交位与，按值返回。
- [x] `C_u128x1 operator|(C_u128x1 const& other) const` · F046:36。转交位或，按值返回。
- [x] `C_u128x1 operator^(C_u128x1 const& other) const` · F046:37。转交位异或，按值返回。
- [x] `C_u128x1 BinaryOperation(OpType ot, C_u128x1 const& other) const` · F015:63–70 ↔ F046:52。使用两侧标识登记结果到新临时值，按值返回；不显式回写两侧。

## 浮点向量右项：按位，不作数值转换

- [x] `C_u128x1 operator&(C_f32x4 const& other) const` · F046:39。按右项位模式转交位与，返回整数宽值。
- [x] `C_u128x1 operator|(C_f32x4 const& other) const` · F046:40。按右项位模式转交位或，返回整数宽值。
- [x] `C_u128x1 operator^(C_f32x4 const& other) const` · F046:41。按右项位模式转交位异或，返回整数宽值。
- [x] `C_u128x1 BinaryOperationWithFloat(OpType ot, C_f32x4 const& other) const` · F015:72–79 ↔ F046:53。直接使用右侧标识，无本地数值转换或浮点算术；新临时值按值返回。

## 复合赋值：更新左侧并返回原对象引用

- [x] `C_u128x1& operator&=(C_u128x1 const& other)` · F046:43。转交位与复合赋值，返回左侧引用。
- [x] `C_u128x1& operator|=(C_u128x1 const& other)` · F046:44。转交位或复合赋值，返回左侧引用。
- [x] `C_u128x1& operator^=(C_u128x1 const& other)` · F046:45。转交位异或复合赋值，返回左侧引用。
- [x] `C_u128x1& BinaryAssignment(OpType ot, C_u128x1 const& other)` · F015:91–97 ↔ F046:54。目的和左输入使用同一标识，返回 `*this`；无独立自操作分支。

## 引用右项：转发并按值返回

- [x] `C_u128x1 operator&(R_u128x1 const& ref) const` · F046:47。转交引用右项位与，按值返回。
- [x] `C_u128x1 operator|(R_u128x1 const& ref) const` · F046:48。转交引用右项位或，按值返回。
- [x] `C_u128x1 operator^(R_u128x1 const& ref) const` · F046:49。转交引用右项位异或，按值返回。
- [x] `C_u128x1 BinaryReference(OpType ot, R_u128x1 const& ref) const` · F015:109–113 ↔ F046:55。直接按值返回 `ref.BinaryOperation(*this, ot)` 的结果，无本地读写或回退。F068:28 仅定位接收类型与基类，引用类实现不计入本组。

## 普通验收判据（未运行）

位运算覆盖全部 128 位，不做算术、分量重排或饱和。令 `A` 仅置最高位，`B` 仅置最低位，则 `A & B` 为零，`A | B` 和 `A ^ B` 均只置这两位；`A ^ A` 为零。相同右项位模式的整数值、浮点向量和有效引用应给出相同位结果；浮点右项可用对应位置的 `+0.0` 与 `-0.0` 覆盖符号位区别。普通二元操作不改变输入；复制与赋值保留所有位，`operator=` 和复合赋值返回左侧对象引用，自异或复合赋值应清零左侧。以上是合同判据，不是运行结论。

<a id="j-u128x1-ne01"></a>
**J-U128X1-NE01（M06，验收待证）：** 本地登记体依赖有效当前程序和操作数，无显式失败检查或错误返回；引用体仅转发，不能据此确定有效引用的实际读取、失败处理、所有权或寿命。对 `WpfGfxShape/` 按 `C_u128x1` / `R_u128x1` 作字面符号检索，只见审计文档回链，未定位同名托管候选；这不排除异名实现，也不证明缺实现。实际配置绑定、对象 ABI、引用和值型的一致性与 C2 映射保持待证；若另行授权，先核实际绑定与候选消费链，再按上述普通判据取证。

<a id="j-u128x1-closeout"></a>
## 同组有限对账

本组一个类的本地显式本体已交付，头文件的 6 条配对声明只回连，不重计；布局证据不另计方法。计数与门状态见[现行汇总](index.md#j-u128x1-local)，后续只由[唯一续接](../../reviews/m01-av/index.md#stage2-evidence-blocker)调度。
