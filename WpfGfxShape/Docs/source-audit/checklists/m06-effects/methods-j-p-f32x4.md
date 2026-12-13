# M06-S2-J-P_f32x4：四浮点指针与引用代理

[组清单](checklist-002.md#j-p-f32x4-task) · [现行账](index.md#j-p-f32x4-local) · [队列](../../plans/m06-effects/queue-001.md#L49) · [F033](../../inventory/m06-effects/files-001.md#L44) / [F066](../../inventory/m06-effects/files-002.md#L38)

<a id="j-p-f32x4-contract"></a>

## 声明布局与共享合同

`f32x4` 的声明为 `float floats[4]`（F041:26–29）。F066:28–34 的 `R_f32x4` 公有继承 `R_void<R_f32x4, C_f32x4>`，没有自有实例成员，`IndexShift = 4` 是静态尺度声明；F064:222–225 声明基类含两个 `UINT32 const` 标识与一个 `UINT_PTR const` 位移。F066:111–116 的 `P_f32x4` 公有继承 `TIndexer<P_f32x4, R_f32x4>`，没有自有实例成员；F064:26、238–243 的指针基类链为 `TIndexer` → `C_pVoid` → `C_Variable`。三者不是同一种布局；四浮点声明与尺度常量不证明对象大小、对齐、实际地址计算或跨架构 ABI。

以下勾选仅表示 `SourceLocated / Reviewed` 的**普通接口合同**。`mapping=NeedsEvidence`、`finding=NeedsEvidence`。物理文件行与完整签名为键；表内 `R`、`P` 分别展开为 `R_f32x4`、`P_f32x4`，省略形参名，不合并重载。

- **S1 构造：** 只核直接基类的初始化或参数转交；不推断默认代理绑定了有效数据、底层寿命或输入所有权。
- **S2 向量读取／写回：** 转换按值返回 `C_f32x4`；显式赋值请求对代理所引用的目标写回，并返回原 `origin` 的 `const&`，不是目标引用或新值。源身份对应 F064:146 的返回声明和 :167 的 `return origin`。成员 `const` 修饰代理，不取消所引用目标的写回请求；不审实际存储及其可见性。
- **S3 二元封装：** 左项取 `C_f32x4` 值，右项按签名保留为值包装或引用代理，委托同名运算并按值返回 `C_f32x4`；比较也不是返回 `bool`。此层无显式目标写回，不证明位模式、特殊输入结果或下层行为。
- **S4 一元结果封装：** 转交对应 `C_f32x4` 值运算并按签名返回结果，不写回代理目标；整数包装返回类型不证明舍入模式、符号解释或数值边界。F033 三个定义与 F066 声明各合为一键。
- **S5 跨组比较：** F041 声明、F066 定义。以左项和右代理交换顺序转用对应的 `<`/`<=`，返回 `C_f32x4` 值，此层无写回。只核包装及物理配对，不继承对底层比较实现的任何结论。

| 逐键交付 | 物理位置 | 共享证据及区别 |
|---|---|---|
| [x] `R::R(UINT32, UINT32, UINT_PTR)` | F066:33–34 | S1，三参同序交给 `R_void`。 |
| [x] `R::operator C_f32x4() const` | F066:36 | S2，返回读取值。 |
| [x] `C_f32x4 const& R::operator=(C_f32x4 const&) const` | F066:37 | S2，写回请求，回传右项引用。 |
| [x] `C_f32x4 R::operator+(C_f32x4 const&) const` | F066:39 | S3，值右项，加。 |
| [x] `C_f32x4 R::operator-(C_f32x4 const&) const` | F066:40 | S3，值右项，减。 |
| [x] `C_f32x4 R::operator*(C_f32x4 const&) const` | F066:41 | S3，值右项，乘。 |
| [x] `C_f32x4 R::operator/(C_f32x4 const&) const` | F066:42 | S3，值右项，除。 |
| [x] `C_f32x4 R::operator&(C_f32x4 const&) const` | F066:43 | S3，值右项，按位与。 |
| [x] `C_f32x4 R::operator\|(C_f32x4 const&) const` | F066:44 | S3，值右项，按位或。 |
| [x] `C_f32x4 R::operator^(C_f32x4 const&) const` | F066:45 | S3，值右项，按位异或。 |
| [x] `C_f32x4 R::Min(C_f32x4 const&) const` | F066:46 | S3，值右项，`Min`。 |
| [x] `C_f32x4 R::Max(C_f32x4 const&) const` | F066:47 | S3，值右项，`Max`。 |
| [x] `C_f32x4 R::OrderedMin(C_f32x4 const&) const` | F066:48 | S3，值右项，`OrderedMin`。 |
| [x] `C_f32x4 R::OrderedMax(C_f32x4 const&) const` | F066:49 | S3，值右项，`OrderedMax`。 |
| [x] `C_f32x4 R::operator==(C_f32x4 const&) const` | F066:51 | S3，值右项，等于。 |
| [x] `C_f32x4 R::operator<(C_f32x4 const&) const` | F066:52 | S3，值右项，小于。 |
| [x] `C_f32x4 R::operator<=(C_f32x4 const&) const` | F066:53 | S3，值右项，小于等于。 |
| [x] `C_f32x4 R::operator!=(C_f32x4 const&) const` | F066:54 | S3，值右项，不等于。 |
| [x] `C_f32x4 R::operator>=(C_f32x4 const&) const` | F066:55 | S3，值右项，大于等于。 |
| [x] `C_f32x4 R::operator>(C_f32x4 const&) const` | F066:56 | S3，值右项，大于。 |
| [x] `C_f32x4 R::operator+(R_f32x4 const&) const` | F066:58 | S3，代理右项，加。 |
| [x] `C_f32x4 R::operator-(R_f32x4 const&) const` | F066:59 | S3，代理右项，减。 |
| [x] `C_f32x4 R::operator*(R_f32x4 const&) const` | F066:60 | S3，代理右项，乘。 |
| [x] `C_f32x4 R::operator/(R_f32x4 const&) const` | F066:61 | S3，代理右项，除。 |
| [x] `C_f32x4 R::operator&(R_f32x4 const&) const` | F066:62 | S3，代理右项，按位与。 |
| [x] `C_f32x4 R::operator\|(R_f32x4 const&) const` | F066:63 | S3，代理右项，按位或。 |
| [x] `C_f32x4 R::operator^(R_f32x4 const&) const` | F066:64 | S3，代理右项，按位异或。 |
| [x] `C_f32x4 R::Min(R_f32x4 const&) const` | F066:65 | S3，代理右项，`Min`。 |
| [x] `C_f32x4 R::Max(R_f32x4 const&) const` | F066:66 | S3，代理右项，`Max`。 |
| [x] `C_f32x4 R::OrderedMin(R_f32x4 const&) const` | F066:67 | S3，代理右项，`OrderedMin`。 |
| [x] `C_f32x4 R::OrderedMax(R_f32x4 const&) const` | F066:68 | S3，代理右项，`OrderedMax`。 |
| [x] `C_f32x4 R::operator==(R_f32x4 const&) const` | F066:70 | S3，代理右项，等于。 |
| [x] `C_f32x4 R::operator<(R_f32x4 const&) const` | F066:71 | S3，代理右项，小于。 |
| [x] `C_f32x4 R::operator<=(R_f32x4 const&) const` | F066:72 | S3，代理右项，小于等于。 |
| [x] `C_f32x4 R::operator!=(R_f32x4 const&) const` | F066:73 | S3，代理右项，不等于。 |
| [x] `C_f32x4 R::operator>=(R_f32x4 const&) const` | F066:74 | S3，代理右项，大于等于；转入 S5 的 F066:99 键。 |
| [x] `C_f32x4 R::operator>(R_f32x4 const&) const` | F066:75 | S3，代理右项，大于；转入 S5 的 F066:100 键。 |
| [x] `C_u32 R::ExtractSignBits() const` | F066:82 | S4，返回标量包装。 |
| [x] `C_u32x4 R::IntFloor() const` | F033:27–31 ↔ F066:85 | S4，委托 `IntFloor`。 |
| [x] `C_u32x4 R::IntCeil() const` | F033:43–47 ↔ F066:86 | S4，委托 `IntCeil`。 |
| [x] `C_u32x4 R::IntNear() const` | F033:59–63 ↔ F066:87 | S4，委托 `IntNear`。 |
| [x] `C_u32x4 R::Truncate() const` | F066:88 | S4，委托 `Truncate`。 |
| [x] `C_f32x4 R::Fabs() const` | F066:89 | S4，委托 `Fabs`。 |
| [x] `C_f32x4 C_f32x4::operator>=(R_f32x4 const&) const` | F066:99 ↔ F041:142 | S5，交换后 `<=`。 |
| [x] `C_f32x4 C_f32x4::operator>(R_f32x4 const&) const` | F066:100 ↔ F041:143 | S5，交换后 `<`。 |
| [x] `P::P()` | F066:114 | S1，默认初始化直接基类。 |
| [x] `P::P(void*)` | F066:115 | S1，输入指针原样交给直接基类。 |

<a id="j-p-f32x4-ne01"></a>

**NE01 · 物理归属／布局。** F033:15 → `Collector/precomp.h`:21 → `Public/SIMDJit.h`:63 → F066，且 `Collector/Collector.vcxproj`:78 有 F033 的显式 `ClCompile` 项。F066:15 是 `#pragma once`；两文件的定义未见本地条件编译，不据此断定实际平台构建、对象 ABI 或对齐。F041:142–143 的两条配对声明在 [J-C_f32x4 外置账](methods-j-f32x4.md#j-f32x4-external-f066) 不计其本地分母；本组只按 F066 定义各计一次，不将跨组声明算作新增定义。F041:157–159 与 F011:545、562、589 的三条指针参数接口及定义仍归 J-C_f32x4，只定位，不重审、不入本组分母。继承模板及隐式成员也不计本组显式定义。

<a id="j-p-f32x4-ne02"></a>

**NE02 · C2 正常图形映射。** `PixelShader/shaderreg.cpp`:75–87（:84 的 `AsP_f32x4`）给出读取四浮点着色常量的正常消费者线索；候选 `Core/SoftwarePixelShaderProgram.cs`:136–141 则是 `Vector4` 常量复制/覆盖。限定 `WpfGfxShape/Code` 搜索 `P_f32x4|R_f32x4` 无同名命中。相邻职责不足以绑定这里的任一方法键，也不证明缺实现或像素等价。后续只在正常图形输入下对照常量分量、读取与写回职责以及输出，不依赖底层组的实现审查。

<a id="j-p-f32x4-ne03"></a>

## NE03 · 历史定位及独立底层待证

下方四个本地入口的历史状态已由[余项整组证据](j-p-f32x4-group-reconciliation.md#j-p-f32x4-physical)结转为 Reviewed；两条声明和独立底层待证不变。

下列四个显式定义为 `SourceLocated / NotReviewed`，末两项为 `DeclarationOnly / NotReviewed`。在 `src/.../WpfGfx/core/fxjit` 按 `R_f32x4::` 及助手签名搜索，未取得末两项的匹配定义；`C_f32x4` 同名助手和基类同名成员不能代配，不判构建或链接错误。

| 未勾完整键 | 位置 | 只登记范围 |
|---|---|---|
| [ ] `C_f32x4 R::Reciprocal() const` | F066:77 | 直接助手入口；只登记签名与返回型。 |
| [ ] `C_f32x4 R::Sqrt() const` | F066:78 | 同上。 |
| [ ] `C_f32x4 R::Rsqrt() const` | F066:79 | 同上。 |
| [ ] `C_u32x4 R::ToInt32x4() const` | F066:80 | 同上。 |
| [ ] `C_f32x4 R::UnaryOperation(OpType) const` | F066:95 | 私有声明，定义未绑定。 |
| [ ] `C_u32x4 R::CrossOperation(OpType) const` | F066:96 | 私有声明，定义未绑定。 |

- [ ] **NE03-A（依赖合同之外）**：F066:33–37、114–115 所依赖的 F064 `R_void`／`TIndexer`／`C_pVoid` 的实际绑定、索引、读取与写回；沿用 [J-PVOID 独立待证](methods-j-pvoid.md#j-pvoid-ne03)，不重复计方法覆盖。
- [ ] **NE03-B（值操作下层）**：S3/S4/S5 转入 F041/F011 的底层执行、机器码生成与实现。此项只记边界，不沿调用链审查；上方的勾选一律不覆盖此项。
- [ ] **NE03-C（安全范围之外）**：漏洞或利用不审、不验证、不作结论；仅留边界账，不是本轮或普通串行续接的领取项。

**本地对账：** 51 个显式物理定义（F033 3、F066 48）＝47 个普通接口合同 Reviewed（F033 3、F066 44）＋4 个定义 NotReviewed（F066）；另 2 个未绑定私有声明不入定义分母。NE03-A/B/C 为独立待证范围，不占本地方法分母。完整闭包 0 类；无 Confirmed / NotImplemented 新增。正式门不动，四格 NotRun，Stage3GlobalLocked。
