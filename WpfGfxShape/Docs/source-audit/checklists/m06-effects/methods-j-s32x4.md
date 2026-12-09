# J-C_s32x4 · F014/F045 · 有限静态证据账

[组任务](checklist-002.md#j-s32x4-task) · [模块现行账](index.md#j-s32x4-local) · [原队列](../../plans/m06-effects/queue-001.md#L35) · [F014](../../inventory/m06-effects/files-001.md#L25) / [F045](../../inventory/m06-effects/files-002.md#L17)。本片未见既有 methodId，以物理定义位置去重，不另编号；配对声明、隐式和继承成员不计。

<a id="j-s32x4-first"></a>
## 首片：布局、同型构造与赋值、普通算术右移

**布局支持（零方法）：** F045:26–29 的 `s32x4` 存储声明为 `UINT32 data[4]`，保存四个 32 位分量的位表示；有符号解释属于向量操作，不由数组元素类型提供。F045:37–45 的 `C_s32x4 : public C_u32x4` 表示原型里的四分量值，本片未见新增实例字段或显式对齐声明；128 位是值宽，不等于 C++ 包装对象的大小或 ABI。F045 无本地显式析构；不将隐式析构算作已审定义。[既有 J-XmmValue 账](support-j-public.md#j-xmmvalue)仅为标识和视图前置证据，不重审基类。F014:15 包含 `precomp.h`；本片定义处无局部条件编译，实际构建绑定未证。

- [x] `C_s32x4::C_s32x4()` · F045:45。内联体为空，按 C++ 常规先构造基类；本地不初始化四个分量，不据此推断默认值为零。
- [x] `C_s32x4::C_s32x4(C_s32x4 const& src)` · F045:47 → F014:28–32。对当前程序登记 `otXmmAssign`，源为 `src.GetID()`，目标为新包装对象的 `m_ID`；本地不做数值转换。
- [x] `C_s32x4& C_s32x4::operator=(C_s32x4 const& src)` · F045:48 → F014:45–51。对当前程序登记 `otXmmAssign`，目标为已有左值的标识；返回 `*this`。未见本地自赋值特判，不据此推断下游处置。
- [x] `C_s32x4 C_s32x4::operator>>(int shift) const` · F045:67 → F014:147–163。按值返回临时结果；非零计数登记 `otXmmDWordsSignedShiftRight` 并保留 `shift`，零计数仍登记到临时结果的赋值。两路均不把原左值作为目标。
- [x] `C_s32x4& C_s32x4::operator>>=(int shift)` · F045:68 → F014:181–191。非零时登记相同的算术右移，左值同时为源和目标；零时不取当前程序、不登记操作。两路均返回 `*this`。

普通验收判据（未运行）：复制和同型赋值应保留 `[-2147483648, -3, 0, 2147483647]` 的分量位表示；该向量右移一位应得 `[-1073741824, -2, 0, 1073741823]`，零位移应保留原分量。`>>` 保留左值并按值返回，`>>=` 原位更新并返回同一左值引用。包装层不做移位计数校验；本片未见本地错误返回或恢复路径。需要登记操作的分支依赖有效当前程序；不从本地推断非常规计数、下游失败或资源寿命合同。

<a id="j-s32x4-ne01"></a>
**J-S32X4-NE01（M06，验收待证）：** 仅核 F014/F045 本片及既有 XmmValue 账。C2 为原队列线索，未搜索或绑定托管候选，未核实际构建、ABI 或消费者，不能判缺实现。以后单独定位实际图形候选，按位保持、算术右移及按值／回写区别取证。四格 NotRun，Stage3GlobalLocked。

<a id="j-s32x4-numeric"></a>
## 续片：标量与四分量来源、普通数值运算

### 来源构造与赋值（4 条）

- [x] `C_s32x4::C_s32x4(C_u32 const& src)` · F045:50 → F014:64–68。对当前程序登记 `otXmmLoadDWord`，以 `src.GetID()` 为源、新对象 `m_ID` 为目标；不在包装层做有符号数值转换或标量广播。
- [x] `C_s32x4& C_s32x4::operator=(C_u32 const& src)` · F045:51 → F014:81–87。同样登记 `otXmmLoadDWord`，但目标是既有左值，返回 `*this`。两条标量路径均未在本地指定其余分量如何填充。
- [x] `C_s32x4::C_s32x4(s32x4 const& src)` · F045:53 → F014:101–107。对新对象登记 `otXmmIntLoad`，引用类型设为 `RefType_Static`，位移取 `SnapData(src)` 的返回值；不逐分量转换。
- [x] `C_s32x4& C_s32x4::operator=(s32x4 const& src)` · F045:54 → F014:121–129。登记同样的静态数据加载及位移，目标为既有左值，返回 `*this`。本片不从调用点推断 `SnapData` 的对齐、去重或寿命合同。

### 比较与数值辅助（7 条）

- [x] `C_s32x4 C_s32x4::operator>(C_s32x4 const& other) const` · F045:56。向同型 `BinaryOperation` 传 `otXmmDWordsGreater` 及右操作数，按值返回比较掩码。
- [x] `C_s32x4 C_s32x4::operator>(s32x4 const& src) const` · F045:57。同一操作种类转给存储值重载，按值返回；不同于引用型比较。
- [x] `C_s32x4 C_s32x4::operator<(C_s32x4 const& other) const` · F045:60。交换操作数复用 `>`。
- [x] `C_s32x4 C_s32x4::operator<=(C_s32x4 const& other) const` · F045:61。对本方向 `>` 的掩码按位取反，包含相等分量。
- [x] `C_s32x4 C_s32x4::operator>=(C_s32x4 const& other) const` · F045:62。对交换方向 `>` 的掩码按位取反，包含相等分量。
- [x] `C_s32x4 C_s32x4::BinaryOperation(OpType ot, C_s32x4 const& other) const` · F045:75–78。转交基类同型二元运算入口，再以 `C_s32x4` 返回；不把此强制转换视作逐分量数值转换。
- [x] `C_s32x4 C_s32x4::BinaryOperation(OpType ot, s32x4 const& src) const` · F045:79–82。将来源作为 `u32x4 const&` 转交基类存储值入口，再以 `C_s32x4` 返回；仅记录本地转发，不据此证明跨类型别名或 ABI。

### Min/Max、左移与取符号位（5 条）

- [x] `C_s32x4 C_s32x4::Max(C_s32x4 const& other) const` · F045:64 → F014:227–240。读取当前程序的 `m_fUseSSE41`；开启时转交 `otXmmDWordsSignedMax`，否则用 `other > *this` 的掩码调用 `Blend(other, mask)`。
- [x] `C_s32x4 C_s32x4::Min(C_s32x4 const& other) const` · F045:65 → F014:251–264。开启时转交 `otXmmDWordsSignedMin`，否则用 `*this > other` 的掩码调用同样的混合入口；分支是运行期选择，不是本地条件编译。
- [x] `C_s32x4 C_s32x4::operator<<(int shift) const` · F045:69。按值包装基类 `operator <<(shift)` 的结果；本地不校验计数。
- [x] `C_s32x4& C_s32x4::operator<<=(int shift)` · F045:70。源码显式调用基类 `operator <<(shift)`，不是 `operator <<=(shift)`，并将结果强制转为 `C_s32x4&`。列为待证差异：本地没有显式写回，不能按名称认定左值被更新或引用契约成立；本轮不追基类定义、不改源码。
- [x] `C_u32 C_s32x4::ExtractSignBits() const` · F045:72 → F014:209–216。登记 `otXmmFloat4ExtractSignBits`，目标是临时标量、源是当前向量；注释合同为四个 32 位分量的符号位形成四位掩码，不表示先把整数值转换为浮点数。

普通验收判据（未运行）：以 `[-3, 0, 7, -1]` 和 `[-4, 0, 9, 1]` 覆盖负值、相等和正值，前者 `>` 后者应仅在首分量为真；`<=` 应在后三个分量为真。逐分量 Min/Max 预期分别为 `[-4, 0, 7, -1]`、`[-3, 0, 9, 1]`，两分支应一致。首向量应仅提取第 0、3 分量的符号位。另须分别核标量位表示（含最高位为 1 的输入）、其余分量的填充合同、四分量来源的位保持，以及普通左移按值与复合左移写回／引用合同；不得将 `<<=` 的名称当作证据。需要登记的路径依赖有效当前程序，本地未见错误返回或恢复路径，不推断下游处置。

<a id="j-s32x4-ne02"></a>
**J-S32X4-NE02（M06，验收待证）：** 仅核 F014/F045 的本地登记、转发及分支；标量加载分量合同、静态数据绑定、比较与混合、左移写回及引用行为、符号位顺序、构建与托管映射仍待证。C2 仍为 NeedsEvidence；不把源码差异判为已确认缺陷或缺实现。四格 NotRun，Stage3GlobalLocked。

<a id="j-s32x4-reference"></a>
## 末片：引用型比较与 `BinaryReference` 归属

- [x] `C_s32x4 C_s32x4::operator>(R_s32x4 const& ref) const` · F045:58。内联体无本地分支、显式加载或写回；将 `otXmmDWordsGreater` 与右侧引用转交本类私有 `BinaryReference`，按值返回。与 F045:56–57 的值型比较选择同一操作种类，但不是同一转发入口。
- [ ] `C_s32x4 C_s32x4::BinaryReference(OpType ot, R_s32x4 const& ref) const` · F045:85，仅声明。声明属于 `C_s32x4` / F045；F014 无配对定义。工作区文本搜索限定限定名和带 `R_s32x4` 参数的签名，仅命中该声明。F067:35、38–44 的转换及比较等内联属于 `R_s32x4` / J-P_s32x4；其中 F067:42 是转发调用，不是此辅助函数定义。本轮不计跨组方法，不以其他类型的同名辅助函数充作配对定义。

**普通比较判据（未运行）：** 对有效右侧引用，应按对应位置作有符号 32 位严格 `>`，每个分量独立产生掩码（真为 `0xFFFFFFFF`，假为 `0x00000000`），不是整向量布尔值，相等为假。左值 `[-3, 0, 7, -1]` 与右侧引用所指 `[-4, 0, 9, 1]` 的预期掩码为 `[0xFFFFFFFF, 0, 0, 0]`，应与同值的值型比较一致，且不改变两侧操作数。以上是验收合同，不是辅助函数运行结果。

<a id="j-s32x4-ne03"></a>
**J-S32X4-NE03（M06，验收待证）：** 声明归属和包装层转发已静态交付；定义物理归属、实际构建绑定、引用读取及掩码行为仍待证。文本未命中不排除宏、生成或其他构建来源，也不证明链接失败、无调用或缺实现。后续仅在另行授权下核实际绑定来源，再按上述普通判据验收；未定位托管候选，C2 仍为 NeedsEvidence。

<a id="j-s32x4-next"></a>
## 同组有限对账

末片净增 **1 条** F045 定义；F014 的配对声明只回连，不重计。F045:83–84 两条 `BinaryAssignment` 仍仅登记声明，不计 Reviewed；布局支持零显式方法。总数及验收状态见[模块现行账](index.md#j-s32x4-local)；[下一组](../../reviews/m01-av/index.md#stage2-evidence-blocker)仅登记。
