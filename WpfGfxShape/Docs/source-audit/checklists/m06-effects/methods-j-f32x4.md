# J-C_f32x4 · F011/F041 · 有限静态证据账

[组及状态](checklist-001.md#j-f32x4-task) · [现行汇总](index.md#j-f32x4-local) · [原队列](../../plans/m06-effects/queue-001.md#L33) · [F011](../../inventory/m06-effects/files-001.md#L22) / [F041](../../inventory/m06-effects/files-002.md#L13)。以下签名均以 `C_f32x4::` 限定，按物理定义位置去重；未见该对的既有 methodId，不新编。勾选仅表示本页静态交付，参见页末待证，不是运行验证或等价结论。

<a id="j-f32x4-layout-memory"></a>
## 布局、构析与访存

F041:26–29 `f32x4` 是包含 `float[4]` 的内存值，无显式方法和显式 16 字节对齐约束；F041:37–42,177–187 `C_f32x4 : public C_Variable` 不增字段，128 位是值语义，不是包装对象大小。未声明显式析构，不计隐式或继承成员。F011:15 走 `precomp.h`；本地签名窗无预处理分岔，实际配置及 ABI 待证。现行操作须有有效当前上下文；仅核操作选择与签名，不追入机器码路径。

- [x] `C_f32x4()` · F011:26–30 ↔ F041:45。取四浮点值标识，不写初值。
- [x] `C_f32x4(C_f32x4 const&)` · F011:43–48 ↔ F041:47。分配新标识，承接源向量值。
- [x] `C_f32x4& operator=(C_f32x4 const&)` · F011:62–67 ↔ F041:48。保留目标标识，返回自身；无自赋值特判。
- [x] `C_f32x4(f32x4 const&)` · F011:81–88 ↔ F041:50。新标识以 `SnapData` 的静态值为载入来源。
- [x] `C_f32x4& operator=(f32x4 const&)` · F011:103–110 ↔ F041:51。静态值载入已有目标，返回自身。
- [x] `operator C_f32x1() const` · F011:118–124 ↔ F041:53。选择低位标量赋值类别；不承诺目标高 96 位。
- [x] `void LoadUnaligned(P_f32x4 const&, INT32 = 0)` · F011:545–550 ↔ F041:157。四 lane 载入当前值；偏移按 `sizeof(f32x4)`，不要求 16 字节对齐的合同来自本体注释。
- [x] `void StoreUnaligned(P_f32x4 const&, INT32 = 0)` · F011:562–567 ↔ F041:158。四 lane 存入目标，偏移单位同上；包装未返回结果值。
- [x] `void StoreNonTemporal(P_f32x4 const&, INT32 = 0)` · F011:589–595 ↔ F041:159。选择四 lane 非时序写入，使用基址加向量单位位移；不沿用非对齐存储保证。
- [x] `void Load64(P_u8 const&)` · F011:677–681 ↔ F041:162。低 64 位来自内存，高 64 位按注释应为零；包装不另设高位。
- [x] `void Store64(P_u8 const&) const` · F011:702–706 ↔ F041:163。只选择低 64 位写入类别，不承诺写剩余字节。

<a id="j-f32x4-ordinary"></a>
## 普通向量运算

以下 `const` 按值运算不回写左值，复合赋值通过目标标识更新左值。位运算处理浮点位表示而非逻辑布尔值；比较结果是向量掩码，不是 C++ `bool`。具体掩码位及特殊值行为待验收。

- [x] `C_f32x4 operator+(C_f32x4 const&) const` · F041:55。对应 lane 加。
- [x] `C_f32x4 operator-(C_f32x4 const&) const` · F041:56。对应 lane 左减右。
- [x] `C_f32x4 operator*(C_f32x4 const&) const` · F041:57。对应 lane 乘。
- [x] `C_f32x4 operator/(C_f32x4 const&) const` · F041:58。对应 lane 左除右，不检查零。
- [x] `C_f32x4 operator&(C_f32x4 const&) const` · F041:59。位与。
- [x] `C_f32x4 operator|(C_f32x4 const&) const` · F041:60。位或。
- [x] `C_f32x4 operator^(C_f32x4 const&) const` · F041:61。位异或。
- [x] `C_f32x4 Min(C_f32x4 const&) const` · F041:62。选普通最小值类别。
- [x] `C_f32x4 Max(C_f32x4 const&) const` · F041:63。选普通最大值类别。
- [x] `C_f32x4 AndNot(C_f32x4 const&) const` · F041:64。选与非类别，按左、右顺序传参。
- [x] `C_f32x4 OrderedMin(C_f32x4 const&) const` · F041:66–70。任一 lane 操作数为 NaN 时按注释取右项，不同于普通 Min。
- [x] `C_f32x4 OrderedMax(C_f32x4 const&) const` · F041:66–71。同一右项规则，选择有序 Max 类别。
- [x] `C_f32x4 operator==(C_f32x4 const&) const` · F041:74。等于类别。
- [x] `C_f32x4 operator<(C_f32x4 const&) const` · F041:75。小于类别。
- [x] `C_f32x4 operator<=(C_f32x4 const&) const` · F041:76。不大于类别（直接 `<=` 比较，不是大于取反）。
- [x] `C_f32x4 operator!=(C_f32x4 const&) const` · F041:77。不等于类别。
- [x] `C_f32x4 operator>=(C_f32x4 const&) const` · F041:78。交换输入使用 `<=`，不是否定 `<`。
- [x] `C_f32x4 operator>(C_f32x4 const&) const` · F041:79。交换输入使用 `<`，不是否定 `<=`。
- [x] `C_f32x4 operator&(C_u128x1 const&) const` · F041:81。整数掩码右项作位与，未做数值转换。
- [x] `C_f32x4 operator|(C_u128x1 const&) const` · F041:82。整数掩码右项作位或。
- [x] `C_f32x4 operator^(C_u128x1 const&) const` · F041:83。整数掩码右项作位异或。
- [x] `C_f32x4 AndNot(C_u128x1 const&) const` · F041:84。整数掩码右项走与非类别。
- [x] `C_f32x4 operator+(f32x4 const&) const` · F041:86。静态右加数。
- [x] `C_f32x4 operator-(f32x4 const&) const` · F041:87。静态减数。
- [x] `C_f32x4 operator*(f32x4 const&) const` · F041:88。静态右乘数。
- [x] `C_f32x4 operator/(f32x4 const&) const` · F041:89。静态除数，不检查零。
- [x] `C_f32x4 operator&(f32x4 const&) const` · F041:90。与静态位表示作位与。
- [x] `C_f32x4 operator|(f32x4 const&) const` · F041:91。静态右项作位或。
- [x] `C_f32x4 operator^(f32x4 const&) const` · F041:92。静态右项作位异或。
- [x] `C_f32x4 Min(f32x4 const&) const` · F041:93。普通 Min，静态右项。
- [x] `C_f32x4 Max(f32x4 const&) const` · F041:94。普通 Max，静态右项。
- [x] `C_f32x4 OrderedMin(f32x4 const&) const` · F041:95。选有序 Min，静态右项。
- [x] `C_f32x4 OrderedMax(f32x4 const&) const` · F041:96。选有序 Max，静态右项。
- [x] `C_f32x4 operator==(f32x4 const&) const` · F041:98。等于静态右项。
- [x] `C_f32x4 operator<(f32x4 const&) const` · F041:99。小于静态右项。
- [x] `C_f32x4 operator<=(f32x4 const&) const` · F041:100。直接与静态右项作 `<=` 比较。
- [x] `C_f32x4 operator!=(f32x4 const&) const` · F041:101。不等于静态右项。
- [x] `C_f32x4 operator>=(f32x4 const&) const` · F041:103–107。先载入临时向量，再换序使用 `<=`，避免以取反代替 NaN 敏感比较。
- [x] `C_f32x4 operator>(f32x4 const&) const` · F041:103–108。先载入临时向量，再换序使用 `<`。
- [x] `C_f32x4& operator+=(C_f32x4 const&)` · F041:110。向量加后更新左值。
- [x] `C_f32x4& operator-=(C_f32x4 const&)` · F041:111。向量减后更新左值。
- [x] `C_f32x4& operator*=(C_f32x4 const&)` · F041:112。向量乘后更新左值。
- [x] `C_f32x4& operator/=(C_f32x4 const&)` · F041:113。向量除后更新左值，不检查零。
- [x] `C_f32x4& operator&=(C_f32x4 const&)` · F041:114。位与结果写回左值。
- [x] `C_f32x4& operator|=(C_f32x4 const&)` · F041:115。位或结果写回左值。
- [x] `C_f32x4& operator^=(C_f32x4 const&)` · F041:116。位异或结果写回左值。
- [x] `C_f32x4& operator+=(f32x4 const&)` · F041:118。加静态右项并写回。
- [x] `C_f32x4& operator-=(f32x4 const&)` · F041:119。减静态右项并写回。
- [x] `C_f32x4& operator*=(f32x4 const&)` · F041:120。乘静态右项并写回。
- [x] `C_f32x4& operator/=(f32x4 const&)` · F041:121。除静态右项并写回，不检查零。
- [x] `C_f32x4& operator&=(f32x4 const&)` · F041:122。与静态右项位与并写回。
- [x] `C_f32x4& operator|=(f32x4 const&)` · F041:123。与静态右项位或并写回。
- [x] `C_f32x4& operator^=(f32x4 const&)` · F041:124。与静态右项位异或并写回。
- [x] `C_f32x4 operator+(R_f32x4 const&) const` · F041:126。引用右加数。
- [x] `C_f32x4 operator-(R_f32x4 const&) const` · F041:127。引用减数。
- [x] `C_f32x4 operator*(R_f32x4 const&) const` · F041:128。引用右乘数。
- [x] `C_f32x4 operator/(R_f32x4 const&) const` · F041:129。引用除数，不检查零。
- [x] `C_f32x4 operator&(R_f32x4 const&) const` · F041:130。引用右项作位与。
- [x] `C_f32x4 operator|(R_f32x4 const&) const` · F041:131。引用右项作位或。
- [x] `C_f32x4 operator^(R_f32x4 const&) const` · F041:132。引用右项作位异或。
- [x] `C_f32x4 Min(R_f32x4 const&) const` · F041:133。引用右项走普通 Min。
- [x] `C_f32x4 Max(R_f32x4 const&) const` · F041:134。引用右项走普通 Max。
- [x] `C_f32x4 OrderedMin(R_f32x4 const&) const` · F041:135。引用右项走有序 Min。
- [x] `C_f32x4 OrderedMax(R_f32x4 const&) const` · F041:136。引用右项走有序 Max。
- [x] `C_f32x4 operator==(R_f32x4 const&) const` · F041:138。等于引用右项。
- [x] `C_f32x4 operator<(R_f32x4 const&) const` · F041:139。小于引用右项。
- [x] `C_f32x4 operator<=(R_f32x4 const&) const` · F041:140。直接与引用右项作 `<=` 比较。
- [x] `C_f32x4 operator!=(R_f32x4 const&) const` · F041:141。不等于引用右项。
- [x] `C_f32x4 UnpackHigh(C_f32x4 const&) const` · F011:235–261 ↔ F041:145。按注释交错左/右的 lane 2、3，左项先。
- [x] `C_f32x4 UnpackLow(C_f32x4 const&) const` · F011:269–295 ↔ F041:146。按注释交错左/右的 lane 0、1，左项先。
- [x] `C_f32x4 Shuffle(C_f32x4 const&, UINT8) const` · F011:303–336 ↔ F041:147。注释约定低两 lane 从左项、高两 lane 从右项选，各用对应两位选择。
- [x] `C_f32x4 Reciprocal() const` · F041:149。四 lane 倒数类别，不证近似精度。
- [x] `C_f32x4 Sqrt() const` · F041:150。四 lane 平方根类别，不证负数结果。
- [x] `C_f32x4 Rsqrt() const` · F041:151。四 lane 平方根倒数类别，不证近似精度。
- [x] `C_f32x4 operator~() const` · F011:647–651 ↔ F041:155。以全一位常量选取反类别；本页不证明常量重解释的编译器合同。
- [x] `C_u32 ExtractSignBits() const` · F011:600–629 ↔ F041:160。符号位按 lane 汇为低四位；注释以 `< 0` 示意，不能据此把负零或带符号 NaN 当数值比较。
- [x] `C_f32x4 BinaryOperation(OpType, C_f32x4 const&) const` · F011:137–143 ↔ F041:178。新结果承接左、右值。
- [x] `C_f32x4 BinaryOperationWithInt(OpType, C_u128x1 const&) const` · F011:146–152 ↔ F041:179。新结果，直接用整数右项标识而非数值转换。
- [x] `C_f32x4 BinaryOperation(OpType, f32x4 const&) const` · F011:165–173 ↔ F041:180。新结果，右项为 `SnapData` 静态值。
- [x] `C_f32x4& BinaryAssignment(OpType, C_f32x4 const&)` · F011:186–191 ↔ F041:181。左值同时是目标，返回自身。
- [x] `C_f32x4& BinaryAssignment(OpType, f32x4 const&)` · F011:204–211 ↔ F041:182。静态右项，左值同时是目标。
- [x] `C_f32x4 BinaryReference(OpType, R_f32x4 const&) const` · F011:224–227 ↔ F041:183。将当前左值委托给引用包装；不证引用寿命及读取时机。
- [x] `C_f32x4 UnaryOperation(OpType) const` · F011:349–355 ↔ F041:185。以当前值为唯一输入，结果使用新标识。

## 验收待证 · owner M06

- **J-F32X4-NE01（布局与访存）**：原生 `PixelShader/shaderreg.cpp:75–87` 在常量未初始化时从状态读取一组四浮点值，随后按索引取分量并广播。候选 `Core/SoftwarePixelShaderProgram.cs:136–141` 复制 `Vector4` 常量到寄存器区并覆盖定义，不证明相同地址与初始化合同。后续核配置/ABI、上下文寿命及有效期、常量快照、有效索引下的偏移单位、存储对齐和可见性、低半宽载入清零与存储宽度。包装本身无错误返回或独立恢复；未核最终访存行为。
- **J-F32X4-NE02（数值及 C2 映射）**：原生 `PixelShader/pshader.cpp:720–735` 在未掩码且目标已初始化时走 `*=`、`Max`、`Min`；候选 `Core/SoftwarePixelShaderProgram.cs:125–128,178–198` 有按 lane 的 Min/Max 及缩放夹取路径，比较不成立取右项；这不证明普通 Min/Max、Ordered 变体、有符号零及 NaN 在两侧一致。限定 `WpfGfxShape/Code` 搜索 `C_f32x4|R_f32x4|LoadUnaligned|StoreNonTemporal|OrderedMin|OrderedMax|ExtractSignBits` 无匹配；邻近着色执行入口不是收集器对等映射。后续应逐操作比对普通有限值、零除、NaN/有符号零、掩码与重排 lane、倒数精度和像素夹取；[C2](../../plans/m06-effects/mapping.md#L13) 保持 NeedsEvidence，不判缺实现或像素等价。

<a id="j-f32x4-remainder"></a>
## 余片 · 转换与复合运算有限静态交付

只核已登记的签名窗。下列转换逐 lane 返回 `C_u32x4` 包装，不能由返回类型推导为无符号数值转换；各体不回写源值，依赖有效的当前收集上下文，不另报错或恢复。

- [x] `C_u32x4 ToInt32x4() const` · F041:152。选浮点到 32 位整数的数值转换；如 `IntNear` 注释所示，默认舍入前提是最近、半整数取偶，不同于截断。
- [x] `C_u32x4 AsInt32x4() const` · F041:153。选赋值类别以按整数视图承接 lane 位表示，不做数值舍入。
- [x] `C_u32x4 Truncate() const` · F041:154。选截断转换类别，语义是向零而非向下舍入；未从包装推断越界结果。
- [x] `C_u32x4 CrossOperation(OpType) const` · F011:367–373 ↔ F041:186。以当前值作唯一输入，按调用者给定类别收集到新的整数向量标识，不在此判定舍入或校验类别。
- [x] `C_u32x4 IntFloor() const` · F011:378–419 ↔ F041:166。SSE4.1 分支选浮点向下取整再转整数；回退先转整数并转回浮点，回转值大于原值的 lane 减一，其余不修正。
- [x] `C_u32x4 IntCeil() const` · F011:424–462 ↔ F041:167。SSE4.1 分支选浮点向上取整再转整数；回退中回转值小于原值的 lane 加一，其余不修正。回退的比较方向与 `IntFloor` 相反。
- [x] `C_u32x4 IntNear() const` · F011:467–517 ↔ F041:168。以默认最近取偶为前提，回转值减原值恰为 −0.5 的 lane 加一，使半整数朝正无穷方向取整（如 −1.5 → −1）；不是先加 0.5 再取 Floor。
- [x] `C_f32x4 Fabs() const` · F011:522–533 ↔ F041:169。与静态掩码逐 lane 按位与，清除符号位而非比较后取负；普通值取绝对值，−0 的符号位也清除。
- [x] `C_f32x4 Blend(C_f32x4 const&, C_f32x4 const&) const` · F011:712–744 ↔ F041:171。每个有效掩码 lane 全一取 `src`，全零取当前值。SSE4.1 分支选字节混合，其余用位与、与非和或组合；每 lane 全零或全一由调用者保证，非规范掩码不承诺两路等价。
- [x] `C_f32x4 Blend(C_f32x4 const&, C_u32x4 const&) const` · F041:172。把整数掩码按位视为浮点向量后委托上述重载，不做数值转换，也不把非零掩码规范化。
- [x] `C_f32x4 MinNumber(C_f32x4 const&) const` · F011:749–763 ↔ F041:174。用右项自比较的掩码选择 `OrderedMin` 或保留左项；按注释，单侧 NaN 取非 NaN，两侧 NaN 取左项。
- [x] `C_f32x4 MaxNumber(C_f32x4 const&) const` · F011:768–782 ↔ F041:175。同样按右项自比较选择，使用 `OrderedMax`，而非交换 Min 的参数；NaN 选择规则与 `MinNumber` 相同。

<a id="j-f32x4-external-f066"></a>

### F066 · 仅物理归属（本组未审）

下列条目在本组仍不勾、不计数；普通包装合同见 [F066 定义归属组账](methods-j-p-f32x4.md#j-p-f32x4-contract)，不代表底层比较已审。

- [ ] `C_f32x4 operator>=(R_f32x4 const&) const` · F041:142 声明；定义归 [F066 / J-P_f32x4](../../inventory/m06-effects/files-002.md#L38):99。
- [ ] `C_f32x4 operator>(R_f32x4 const&) const` · F041:143 声明；定义归 F066 / J-P_f32x4:100。

原生 `PixelShader/pshader.cpp:407–408,442–443,880–905,1081` 的命中给出采样、取小数及绝对值线索。候选 `Core/SoftwarePixelShaderProgram.cs:125–128,229–257` 只定位标量绝对值、取小数、量化和按 lane 比较等邻近行为，不是通用收集器或 `MinNumber`/`MaxNumber` 的等价映射。限定 `WpfGfxShape/Code` 搜索 `ToInt32x4|AsInt32x4|IntFloor|IntCeil|IntNear|MinNumber|MaxNumber|CrossOperation` 无同名命中，不判缺实现。

J-F32X4-NE01/02 仍待证：后续核实际配置和上下文；在正常图形输入与边界上核对正负半整数、整数转换范围、NaN/无穷/有符号零、两路规范掩码选择及消费者的像素结果。仅静态文本交付，未证运行行为或配置分支等价。F066 两条不入本地分母；统计见[现行汇总](index.md#j-f32x4-local)，正式组门、子门和验收门均不动。
