# M06-S2-J-P_f32x1：标量权重指针包装

[组清单](checklist-002.md#j-p-f32x1-task) · [现行账](index.md#j-p-f32x1-local) · [队列](../../plans/m06-effects/queue-001.md#L48) · [F032](../../inventory/m06-effects/files-001.md#L43) / [F065](../../inventory/m06-effects/files-002.md#L37)

<a id="j-p-f32x1-wrapper"></a>

## 本批：`P_f32x1` 的普通类型、布局和构造状态

本批只领 `P_f32x1` 的显式内联构造。F065:62–68 公有继承 `TIndexer<P_f32x1, R_f32x1>`，没有声明自有数据成员；`PVOID.h`（F064）:238–243 显示该基类继承 `C_pVoid`，后者的 `C_Variable` 基类声明含 `UINT32 m_ID`（`Variable.h`:47–70）。这说明状态在基类侧，不证明包装对象的大小、对齐、实际对象类型或跨架构 ABI。F065:28–32 的 `R_f32x1` 类型参数和常量只作接口定位：提供参考代理类型和标量元素尺度，不把它算作第二个已审类，也不核实际地址计算。

**共享合同 S1：** 两个构造的本地行为仅是初始化直接基类；在适用包含条件下无本地条件分支、错误返回、显式所有权转移、锁、回调或设备操作。不能据此推断默认对象已经绑定有效缓冲，也不能断言基类不分配、不会失败或接管输入。继承实现及寿命仍归 [J-PVOID 的待证项](methods-j-pvoid.md#j-pvoid-ne03)。物理行与完整签名为本地定位键，未找到可沿用的 methodId，不另造编号。

| 逐签名交付 | 物理定义及分支 | S1 的正常状态或区别 | 候选证据 |
|---|---|---|---|
| [x] `P_f32x1::P_f32x1()` | F065:66；无本地条件 | 默认初始化直接基类；派生构造体为空，不设立本地权重来源。 | [NE02](#j-p-f32x1-ne02)：未绑定默认构造。 |
| [x] `P_f32x1::P_f32x1(void* pOrigin)` | F065:67；无本地条件 | 将 `pOrigin` 原样交给直接基类；派生层不复制权重、不解引用，也未单独处理空指针。 | [NE02](#j-p-f32x1-ne02)：候选数组参数只是相邻消费职责，未绑定此构造。 |

以上为 `SourceLocated / Reviewed`，`mapping=NeedsEvidence`、`finding=NeedsEvidence`；Reviewed 只涵盖 S1。没有运行结论。

<a id="j-p-f32x1-ne01"></a>

**NE01 · 包含、编译归属及布局。** F065:15、28–68 为头保护指令、类型声明及可执行内联；F032:14 为 PCH 包含，另有下列外置定义文本，两文件都不是零方法支持项。`Collector/precomp.h`:21 至 `Public/SIMDJit.h`:62 为文本包含边。[现有 Collector 配置证据](support-j.md#j-collector-build)未在显式清单见 F032；本批在 `src` 搜索字面 `P_f32x1.cpp` 也未命中内容。F065 不声明 F032 的六个指针类重载与四参数引用构造；同名引用转换在 F065 已有内联体，赋值的 `const` 限定也不同。按物理定义文本分别列账，不配对、不证明同时纳入、也不定性为构建错误。后续须有独立的实际编译单元归属及已有 ABI 证据，才可判定活跃定义与包装布局；机器码不在本批范围。

<a id="j-p-f32x1-ne02"></a>

**NE02 · C2 正常消费者映射。** 原 `core/resources/BlurEffect.cpp`:1718–1723 取得高斯权重类型视图，:2184–2187 的正常采样循环将一项权重读作 `C_f32x1`；该文本未绑定到本批任一构造。按 `P_f32x1|R_f32x1|C_f32x1` 在 `WpfGfxShape/Code` 搜索无命中；另核 `Core/GeneratedSoftwareBlurEffect.cs`:42–45、133–151，候选在两个方向传递同一 `float[]`，循环以 `Math.Abs(k)` 选权重并累加各通道。它是正常图形职责的相邻证据，不证明存在同形包装或映射到本批构造，也不证明缺实现。下一静态取证按相同合法半径和方向，核权重生成、样本与权重配对以及数组在两趟内的有效期；未闭合前不判结果等价。[C2 基线](../../plans/m06-effects/mapping.md#实际搜索边界)。

<a id="j-p-f32x1-unreviewed"></a>

## 历史签名定位

以下为前批状态；[整组证据](j-p-f32x1-group-reconciliation.md#j-p-f32x1-physical)已补核二十个本地文本，不扩底层审查。

以下为 `SourceLocated / NotReviewed`、`mapping=NeedsEvidence`。均未发现本地预处理分支；这不等于 F032 纳入任何架构。F065 的参考代理为独立类型，不在本批；F032 只定位外置定义，不审其实现合同。继承模板与隐式特殊成员不作本组显式定义重计。F032 与 F065 同名转换体分别登记物理文本，活跃定义及总分母仍待证。

| 未勾完整签名 | 物理位置 | 留账原因 |
|---|---|---|
| [ ] `R_f32x1::R_f32x1(UINT32 uBaseVarID, UINT32 uIndexVarID, UINT_PTR uDisplacement)` | F065:34–35 | 引用代理绑定，范围外。 |
| [ ] `R_f32x1::operator C_f32x1() const` | F065:37 | 引用读取，范围外。 |
| [ ] `C_f32x1 const& R_f32x1::operator=(C_f32x1 const& origin) const` | F065:38 | 引用写入，范围外。 |
| [ ] `C_f32x1 R_f32x1::operator+(C_f32x1 const& src) const` | F065:40 | 参考代理运算，范围外。 |
| [ ] `C_f32x1 R_f32x1::operator-(C_f32x1 const& src) const` | F065:41 | 同上。 |
| [ ] `C_f32x1 R_f32x1::operator*(C_f32x1 const& src) const` | F065:42 | 同上。 |
| [ ] `C_f32x1 R_f32x1::operator/(C_f32x1 const& src) const` | F065:43 | 同上。 |
| [ ] `C_f32x1 R_f32x1::operator+(R_f32x1 const& ref) const` | F065:45 | 参考代理右项，范围外。 |
| [ ] `C_f32x1 R_f32x1::operator-(R_f32x1 const& ref) const` | F065:46 | 同上。 |
| [ ] `C_f32x1 R_f32x1::operator*(R_f32x1 const& ref) const` | F065:47 | 同上。 |
| [ ] `C_f32x1 R_f32x1::operator/(R_f32x1 const& ref) const` | F065:48 | 同上。 |
| [ ] `P_f32x1 P_f32x1::operator+(C_u32 const& nIndexDelta) const` | F032:34 | 外置定义，NE01。 |
| [ ] `P_f32x1& P_f32x1::operator+=(int nIndexDelta)` | F032:64 | 同上。 |
| [ ] `P_f32x1& P_f32x1::operator++()` | F032:92 | 同上。 |
| [ ] `P_f32x1 P_f32x1::operator++(int)` | F032:114 | 同上。 |
| [ ] `R_f32x1::R_f32x1(RefType refType, UINT32 uBaseVarID, UINT32 uIndexVarID, UINT_PTR uDisplacement)` | F032:137–142 | 同上。 |
| [ ] `R_f32x1 P_f32x1::operator[](int nIndex) const` | F032:177 | 同上。 |
| [ ] `R_f32x1 P_f32x1::operator[](C_u32 const& index) const` | F032:192 | 同上。 |
| [ ] `R_f32x1::operator C_f32x1() const` | F032:214 | 与 F065:37 同名定义文本，不合并为已审，NE01。 |
| [ ] `C_f32x1 const& R_f32x1::operator=(C_f32x1 const& origin)` | F032:263 | 与 F065:38 的 `const` 限定不同，NE01。 |

[计数及状态](index.md#j-p-f32x1-local)只在模块账维护。组与正式门不动；x86 Managed / x64 Managed / x86 Native / x64 Native 均 NotRun，Stage3GlobalLocked。未核机器码、漏洞或利用。
