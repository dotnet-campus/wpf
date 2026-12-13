# M06 J · 公共头静态支持账

[组表](checklist-001.md) · [模块汇总](index.md#e-list-local) · [物理键](../../inventory/m06-effects/files-002.md)。仅文本证据，实际配置及二进制 ABI 不由声明推定。四格 NotRun，Stage3GlobalLocked。

<a id="j-support"></a>
## J-support · F059

`Public/JitterSupport.h:1–37` 读至 EOF。`:16` 前置声明 `CProgram`；`CJitterSupport` 是仅静态成员的接口类，`:31–35` 为五条声明，无本地函数体、内联、运行宏或架构分支；不把带 SAL 的声明计为 Reviewed 定义。

- :31 `static CProgram* __STDCALL GetCurrentProgram()`；:34 `static UINT8* __STDCALL MemoryAllocate(UINT32 cbSize, UINT32 &cbActualSize)`；:35 `static void __STDCALL MemoryFree(void *pAddress)`。只证签名：申请大小和输出大小均为 `UINT32`，后者是引用；不能据声明断定分配器、返回空条件或当前对象寿命。
- :32–33 另两条代码缓冲接口仅登记为声明占位，实作与生成/执行路径不在本轮范围。`core/fxjit` 定向文本搜索定位普通三项定义于 `Platform/Platform.cpp:85,135,165`，普通内存消费者 `Compiler/FlushMemory.cpp:51,97`；仅定位，不审其实现。直接包含边为 F081:15、`PixelShader/precomp.h:57`。

**J-SUPPORT-NE01（M06，验收待证）**：实际配置需核选入的 provider 和 `__STDCALL` 定义来源（F083:97–99 为回退）；ABI 需分别确认 Win32/x64 约定、返回指针、输出引用及所有权，不以 C2 候选名推映射。本组仅有限支持交付，正式门不勾。

<a id="j-operations"></a>
## J-operations · F061

`Public/Operations.h:1–262` 已读。本地为列表宏和枚举，无函数或类体。`:16–190` 的共享类别含标量/向量算术、交错、饱和打包及浮点比较等；这些名字不证明精度、舍入或 lane 结果。`:192–252` 的尾部由 `WPFGFX_FXJIT_X86` 切换：真时含 MM 值类别，假时含 64 位整数类别，不能以 else 注释认定目标架构。`:255–261` 把两份列表合成一个底层类型为 `UINT8` 的 `OpType`；列表展开是枚举声明，不是函数、稳定跨平台编号或生成行为证据。F081:17 是聚合包含边。

**J-OPERATIONS-NE01（M06，验收待证）**：实际宏选择未绑定；`UINT8` 只是文本类型，未证明外部 ABI 或序列化合同。后续仅对普通像素运算逐项对齐消费者与候选结果；不展开操作的生成、编码或执行路径。正式门不勾。

<a id="j-variable"></a>
## J-variable · F084 · C_Variable

`Public/Variable.h:1–201` 已读。以下键均为本地物理定义；不把前置声明或其他文件的定义重计。

- [x] `C_Variable::C_Variable()` · F084:58。把 `UINT32 m_ID` 设为 0，类内注释定义 0 为未定义，不宣称已分配标识或已初始化其他状态。
- [x] `UINT32 C_Variable::GetID() const` · F084:59。原样读取标识，默认对象返回 0；不修改对象，不验证标识来源或有效期。
- [x] `static void C_Variable::AssertSSE41()` · F084:68，非 `DBG` 本地体为空；`DBG` 下 :66 仅声明，定向搜索定位 `Collector/C_u32x4.cpp:677`，不在本组重复计或据此推断机器能力。

`:52–55` 私有分配/释放运算符是声明；`:61` 的 `bool IsInitialized() const` 定义定位 `Collector/jitteraccess.cpp:358`，不以 `GetID()!=0` 代替其合同。`:75–152` 是带 `WPFGFX_FXJIT_X86` 条件的值/指针/引用类前置声明。`:190–199` 是 `RefType` 具名枚举常量，未指定底层类型；此处只登记类别，不查生成、寻址实现或执行路径。直接包含边 F081:18。

**J-VARIABLE-NE01（M06，验收待证）**：未绑定 `DBG`/架构宏、标识消费者及 C2 对应，不能由字段文本推出对象物理大小或对外 ABI。后续只对普通图形消费者核默认值、标识读取与寿命边界；正式组门不勾。

<a id="j-simd"></a>
## J-simd · F081

`Public/SIMDJit.h:1–64` 全读。`:8–12` 仅在 `WPFGFX_FXJIT_X86` 尚未定义且有 `_X86_` 或 `_ARM_` 时设为 1；不覆盖外部预定义，也不把 `_ARM_` 译作 arm64。`:14–20` 为公共接口和标量类型；`:22–30` 真分支引入 MM 值头，假分支引入 `C_u64.h`；`:49–54` 仅真分支加入对应窄向量指针头。`:32–48,56–63` 是共同包含，含浮点与整数向量。F030:21 是直接消费者。无本地方法、类型定义或运行语句；被包含者留原组。

**J-SIMD-NE01（M06，验收待证）**：文本分支不是 Win32/x64/arm64 的求值记录；实际配置尚缺预定义宏及 include 解析（例如 `PVoid.h` 字面拼法与 F064 不同）。头集合不证明类型尺寸、调用约定、外部 ABI 或实际像素值。仅静态聚合支持，正式门不勾。

<a id="j-access"></a>
## J-access · F026/F058 · 普通状态片

F058 `Public/JitterAccess.h:1–60` 为静态成员声明、模式常量及 `DBG_DUMP` 条件声明，无本地函数体。F026 仅核下列普通状态截面，不对生成、执行、分支收集或其他未审定义作覆盖承诺。

- [x] `void CJitterAccess::SetClientData(void *pClientData)` · F026:287–292 ↔ F058:42。要求有效当前上下文；转存不透明指针（包括空），不解引用或接管，`Compiler/Program.h:320` 是赋值边。
- [x] `void *CJitterAccess::GetClientData()` · F026:304–309 ↔ F058:43。同一上下文读取所存指针，`Compiler/Program.h:321` 是读取边，不延长目标寿命；换上下文不承诺同值。
- [x] `bool C_Variable::IsInitialized() const` · F026:358–363 ↔ F084:61。对有效当前上下文和标识转发 `GetID()`；`Compiler/Program.h:291–295` 查询描述项的状态标记，因此不是简单判断标识非零，也不是实际像素值已产出的保证。只计 F026 定义，不重计 F084 声明。

[诊断句柄转接](dump-handle-review.md#dump-handle-review)另结转 F026:321–327 的本地定义（+1）；`DBG_DUMP` 实际选支和句柄寿命仍待证。

**J-ACCESS-NE01（M06，验收待证）**：委托文本不证明配置选入、外部消费者、指针宽度或对象 ABI。后续如需确认，仅对普通上下文内指针往返和有效标识的状态读取补证。其余范围不计审查，不勾正式门。

<a id="j-branch"></a>
## J-Branch · F008/F039 · 声明与初态

F039 `Public/Branch.h:15–110` 声明 `C_Loop`、`C_Branch`、`C_Control`、`C_Subroutine` 与前置类型 `SOperator`，无本地内联体。F081:43 引入该头；F008:15 使用 Collector PCH，F009:58 显式列 `Branch.cpp`。只核下列普通初态，不展开控制流提交及执行职责。

- [x] `C_Branch::C_Branch()` · F008:109–112 ↔ F039:70。起始关联指针为空，不创建关联对象。
- [x] `C_Subroutine::C_Subroutine()` · F008:220–225 ↔ F039:97。起始开始、返回、调用者三个指针均为空，不证明后续所有权或闭合。

**J-BRANCH-NE01（M06）**：本体完整 0 类，局部 2 类；`C_Loop`、`C_Control` 仅声明定位，不计 Reviewed 类。项目列项不证明实际配置选入；未证对象布局、外部 ABI 或候选等价。完整组和正式门保持待证。

<a id="j-mmvalue"></a>
## J-MmValue · F028/F060 · 标识与两种视图

F060:28–59 声明 `C_MmValue : C_Variable`，未声明独有数据成员；注释的 64 位指的是描述的整数值，不是 C++ 包装对象大小。F081:22–30 将该头放入条件包含，F028:17 同宏守卫，F009:76 显式列翻译单元。

- [x] `C_MmValue::C_MmValue()` · F028:28–32 ↔ F060:31。有效当前上下文中把 `vtMm` 类别的标识请求结果存入 `m_ID`，不在本体填充图形数据；不审底层分配实现。
- [x] `C_u16x4 const &C_MmValue::AsC_u16x8() const` · F060:44。按源码名称保留 `AsC_u16x8`，实际返回 `C_u16x4 const &`；是原对象的视图，不复制 lane、不转换数值。
- [x] `C_u32x2 &C_MmValue::AsC_u32x4()` · F060:51。名称写 x4 而实际类型为 x2；返回可变视图，不分配或写入像素。

**J-MMVALUE-NE01（M06）**：本体完整 0 类，局部 1 类。其他视图仅定位 F060:34–56，赋值/存储行为未核；不把名称差异认定为缺陷。实际宏选择、视图的合法消费边、ABI 与候选 lane 等价仍待证，正式门不勾。

<a id="j-xmmvalue"></a>
## J-XmmValue · F038/F086 · 标识与视图

F086:28–74 的 `C_XmmValue` 派生自 `C_Variable`，无独有数据成员；包含边 F081:32，配置文本 F009:79 列 `XmmValue.cpp`。F086:61–63 的 MM 转换声明受架构宏控制，不审转换实作。

- [x] `C_XmmValue::C_XmmValue()` · F038:26–30 ↔ F086:31。在有效当前上下文中记录 `vtXmm` 类别的标识请求结果，不填充值 lane。
- [x] `C_u8x16 const &C_XmmValue::AsC_u8x16() const` · F086:47。const 引用视图，不复制、饱和或重排字节。
- [x] `C_u8x16 &C_XmmValue::AsC_u8x16()` · F086:56。同一类型的可变引用视图，访问器本身不写入 lane。

**J-XMMVALUE-NE01（M06）**：本体完整 0 类、局部 1 类；其他视图、赋值、装载和存储未审。头文件不能证明别名使用、物理布局、实际平台 ABI 或像素等价。实际配置及调用者合同待证，正式门不勾。

<a id="j-lazyvar"></a>
## J-C_LazyVar · F012/F042 · 普通状态与存储

F042:30–43 声明基于 `C_Variable` 的包装，不新增数据字段；默认标识由基类置 0。F081:42 引入头，F009:61 列 `C_LazyVar.cpp`；无本体局部条件，诊断宏受外部配置。

- [x] `static C_LazyVar *C_LazyVar::Alloc(UINT32 size)` · F012:26–39 ↔ F042:33。有效当前上下文下按元素数申请对象存储；超出大小检查或分配失败返回空，成功才构造元素。零数量有断言，不宣称普通分支明确拒绝。
- [x] `C_LazyVar::operator C_u32x4&()` · F012:41–53 ↔ F042:34。首次请求整数视图时记录 `vtXmm` 标识；已有标识保留并断言类别一致。返回原包装对象的引用视图，不把浮点值转换成整数像素。
- [x] `C_LazyVar::operator C_f32x4&()` · F012:55–67 ↔ F042:35。首次请求浮点视图时记录 `vtXmmF4` 标识；已有标识保留并断言类别一致，不做整数到浮点的数值转换。
- [x] `void * __cdecl C_LazyVar::operator new[](size_t, void *pvMemory)` · F042:38。placement 形式仅返回传入地址，不自行分配；F012:38 是本类直接调用点。
- [x] `void __cdecl C_LazyVar::operator delete[](void*, void*)` · F042:39–42。只走 `WarpError` 诊断包装，无释放语句；不据此推断普通数组释放合同。

**J-LAZYVAR-NE01（M06）**：本体显式定义完整 1 类、局部 0 类；不重计继承及隐式成员，也不展开上下文实作。实际配置、对象 ABI、支持内存的有效期及候选视图合同待证；本体文本审查不等于正式验收。

<a id="j-s32"></a>
## J-C_s32 · F044 · 有符号标量包装

`Public/C_s32.h:15–38` 的 `C_s32 : C_u32` 无独有字段；F081:19–20 先包含基类头再包含本头。下列只审普通输入下包装选择的有符号合同及返回形式，不审底层实现、编码或执行结果。

- [x] `C_s32 C_s32::operator/(C_s32 const &other) const` · F044:29。选择有符号除法类别，返回有符号值包装。
- [x] `C_s32 C_s32::operator%(C_s32 const &other) const` · F044:30。选择有符号余数类别，返回有符号值包装。
- [x] `C_s32 &C_s32::operator/=(C_s32 const &other)` · F044:32。选择有符号除法赋值形式，返回有符号引用。
- [x] `C_s32 &C_s32::operator%=(C_s32 const &other)` · F044:33。选择有符号余数赋值形式，返回有符号引用。
- [x] `C_s32 C_s32::operator>>(C_u32 const &other) const` · F044:35。右操作数为无符号标量包装，选择有符号右移类别，返回值包装。
- [x] `C_s32 &C_s32::operator>>=(C_u32 const &other)` · F044:36。与右移同类别，走赋值形式并返回引用。

**J-S32-NE01（M06）**：显式本体完整 1 类、局部 0 类；不计继承与隐式方法。F061 有对应分类，但未绑定实际构建、ABI 或候选数值行为；有符号商、余数和符号扩展只作为后续普通图形兼容性取证目标，正式门不勾。

<a id="j-f32x1"></a>
## J-C_f32x1 · F010/F040 · 标量浮点有限类批

[当前组](checklist-001.md#j-f32x1-task) ↔ [队列](../../plans/m06-effects/queue-001.md#L32) ↔ 物理文件 [F010](../../inventory/m06-effects/files-001.md#L21)、[F040](../../inventory/m06-effects/files-002.md#L12)。`Collector/C_f32x1.cpp` 与 `Public/C_f32x1.h` 无本体局部条件或宏实例；下面以物理文件与定义行、类及签名为键。同一 `.cpp` 定义在头内的声明只回挂，不重计。`C_f32x1 : public C_Variable` 不增数据字段；F040:23–37 只承诺低 32 位的单精度数值语义，高 96 位无保证；128 位描述不是包装对象 ABI。F010:16 → F030:21 → F081:39 是包含文本链；F009:59 列 F010。实际配置未绑定；[J-XmmValue](#j-xmmvalue) 是前置线索，不是本类直接基类。

### 构造、赋值及普通整数输入（7 定义）

- [x] `C_f32x1::C_f32x1()` · F010:27–31 ↔ F040:40。请求 `vtXmmF1` 标识，不写标量初值，不能当成零初始化。
- [x] `C_f32x1::C_f32x1(C_f32x1 const& src)` · F010:44–49 ↔ F040:41。新标识承接源的标量赋值，不复制包装标识，也不承诺高位。
- [x] `C_f32x1::C_f32x1(C_u32 const& src)` · F010:63–68 ↔ F040:44。新标识承接整数转单精度类别；参数名义类型不能证明全域无符号转换。
- [x] `C_f32x1::C_f32x1(float src)` · F010:79–87 ↔ F040:47。值参数作静态标量常量输入，未建立 NaN 载荷或有符号零等保证。
- [x] `C_f32x1& C_f32x1::operator=(C_u32 const& src)` · F010:101–107 ↔ F040:45。沿用目标标识并选择整数转换，返回自身。
- [x] `C_f32x1& C_f32x1::operator=(C_f32x1 const& src)` · F010:120–126 ↔ F040:42。沿用目标标识并选择标量赋值，返回自身；无显式自赋值特判。
- [x] `C_f32x1& C_f32x1::LoadInt(int const* pData)` · F010:137–144 ↔ F040:48。登记整数来源地址并返回自身；此包装体不即时解引用或复制所指值，不证明地址有效期。

### 按值与复合赋值（20 内联、4 定义）

- [x] `C_f32x1 C_f32x1::operator+(C_f32x1 const& other) const` · F040:50。包装值相加，按值返回。
- [x] `C_f32x1 C_f32x1::operator-(C_f32x1 const& other) const` · F040:51。当前值减右包装值，按值返回。
- [x] `C_f32x1 C_f32x1::operator*(C_f32x1 const& other) const` · F040:52。包装值相乘，按值返回。
- [x] `C_f32x1 C_f32x1::operator/(C_f32x1 const& other) const` · F040:53。当前值除以右包装值，包装不检查除数。
- [x] `C_f32x1 C_f32x1::Min(C_f32x1 const& other) const` · F040:54。选择包装值最小项类别。
- [x] `C_f32x1 C_f32x1::Max(C_f32x1 const& other) const` · F040:55。选择包装值最大项类别。
- [x] `C_f32x1 C_f32x1::operator+(float const& src) const` · F040:57。常量为右加数，按值返回。
- [x] `C_f32x1 C_f32x1::operator-(float const& src) const` · F040:58。常量为减数，按值返回。
- [x] `C_f32x1 C_f32x1::operator*(float const& src) const` · F040:59。常量为右乘数，按值返回。
- [x] `C_f32x1 C_f32x1::operator/(float const& src) const` · F040:60。常量为除数，包装不检查零。
- [x] `C_f32x1 C_f32x1::Min(float const& src) const` · F040:61。选择以常量为右项的最小项类别。
- [x] `C_f32x1 C_f32x1::Max(float const& src) const` · F040:62。选择以常量为右项的最大项类别。
- [x] `C_f32x1& C_f32x1::operator+=(C_f32x1 const& other)` · F040:64。包装值加法，目标为自身。
- [x] `C_f32x1& C_f32x1::operator-=(C_f32x1 const& other)` · F040:65。包装值减法，目标为自身。
- [x] `C_f32x1& C_f32x1::operator*=(C_f32x1 const& other)` · F040:66。包装值乘法，目标为自身。
- [x] `C_f32x1& C_f32x1::operator/=(C_f32x1 const& other)` · F040:67。包装值除法，目标为自身。
- [x] `C_f32x1& C_f32x1::operator+=(float const& src)` · F040:69。常量为右加数，目标为自身。
- [x] `C_f32x1& C_f32x1::operator-=(float const& src)` · F040:70。常量为减数，目标为自身。
- [x] `C_f32x1& C_f32x1::operator*=(float const& src)` · F040:71。常量为右乘数，目标为自身。
- [x] `C_f32x1& C_f32x1::operator/=(float const& src)` · F040:72。常量为除数，目标为自身。
- [x] `C_f32x1 C_f32x1::BinaryOperation(OpType ot, C_f32x1 const& other) const` · F010:156–163 ↔ F040:89。当前值在左，另一标量包装在右，结果用独立临时值。
- [x] `C_f32x1 C_f32x1::BinaryOperation(OpType ot, float const& src) const` · F010:175–184 ↔ F040:90。右项为静态常量输入，结果用独立临时值。
- [x] `C_f32x1& C_f32x1::BinaryAssignment(OpType ot, C_f32x1 const& other)` · F010:196–202 ↔ F040:91。当前标识是左项也是目标，返回自身引用。
- [x] `C_f32x1& C_f32x1::BinaryAssignment(OpType ot, float const& src)` · F010:214–222 ↔ F040:92。静态常量右项，当前标识同时作左项和目标，返回自身引用。

### 引用、一元与向量边界（9 内联、3 定义、1 声明待证）

- [x] `C_f32x1 C_f32x1::operator+(R_f32x1 const& ref) const` · F040:74。引用标量右项走加法类别。
- [x] `C_f32x1 C_f32x1::operator-(R_f32x1 const& ref) const` · F040:75。引用标量作减数。
- [x] `C_f32x1 C_f32x1::operator*(R_f32x1 const& ref) const` · F040:76。引用标量作右乘数。
- [x] `C_f32x1 C_f32x1::operator/(R_f32x1 const& ref) const` · F040:77。引用标量作除数。
- [x] `C_f32x1 C_f32x1::Min(R_f32x1 const& ref) const` · F040:78。引用标量为最小项比较的右项。
- [x] `C_f32x1 C_f32x1::Max(R_f32x1 const& ref) const` · F040:79。引用标量为最大项比较的右项。
- [x] `C_f32x1 C_f32x1::BinaryReference(OpType ot, R_f32x1 const& ref) const` · F010:234–238 ↔ F040:93。转交引用包装并传入当前左值，不在本体证实访问时机或所有权。
- [x] `C_f32x1 C_f32x1::Reciprocal() const` · F040:81。只证选择倒数类别及返回值签名。
- [x] `C_f32x1 C_f32x1::Sqrt() const` · F040:82。只证选择平方根类别及返回值签名。
- [x] `C_f32x1 C_f32x1::Rsqrt() const` · F040:83。只证选择平方根倒数类别及返回值签名。
- [ ] `C_f32x1 C_f32x1::UnaryOperation(OpType ot) const` · F040:95。仅声明；两文件未见定义，原生 `WpfGfx` 根限定名文本搜索未命中；不推断缺失实现或实际链接失败，不计定义。
- [x] `C_f32x4 C_f32x1::Replicate() const` · F010:259–267 ↔ F040:85。注释及包装选择一致：低 lane 广播为四 lane，不依赖高位。
- [x] `C_f32x4 C_f32x1::Interleave(C_f32x1 const& src) const` · F010:294–301 ↔ F040:86。注释合同为 lane 0 来自当前标量、lane 1 来自参数、lane 2/3 不保证。

**J-F32X1-NE01（M06，配置及接口）**：有效当前上下文是上述包装的使用前提；本体未提供独立恢复分支。实际 Win32/x64 配置、头解析、对象布局/ABI、标识和引用输入的有效期、`LoadInt` 读取时机及一元共用声明的绑定均待证。既有支持组只回链，不扩审。

**J-F32X1-NE02（M06，数值及映射）**：`PixelShader/pshader.cpp:720–735` 的直接消费者在未屏蔽且目标已初始化时广播缩放量、下限、上限，顺序为乘、向量 Max、向量 Min；不当成标量 Min/Max 或 `LoadInt` 的调用证据。候选 `Core` 内限定文本搜索只定位 `SoftwarePixelShaderProgram.cs:8` 类型入口、未见 `C_f32x1` 同名；[C2](../../plans/m06-effects/mapping.md#L13) 仍为 NeedsEvidence。正常兼容性待核整数符号/舍入、NaN 和有符号零时的 Min/Max 选项、零除及一元精度、广播/交错下游有效 lane；未证明运行结果或像素等价。

**有限对账**：F010 14 定义 ↔ F040 14 配对声明；F040 另有 29 内联定义及 1 条未配对声明。有限 Reviewed 净增 43 定义（14＋29），限定签名 44（含 1 待证），类账完整 0、局部 1；不计继承和隐式成员。Confirmed / NotImplemented 不增，正式组门及子门不勾，四格 NotRun，Stage3GlobalLocked。
