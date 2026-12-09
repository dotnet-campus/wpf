# M06-S2-C-BitArray · F089 普通集合状态／布局

<a id="c-bitarray-contract"></a>

[物理清单 F089](../../inventory/m06-effects/files-003.md#L12) · [原队列](../../plans/m06-effects/queue-002.md#L12) · [组框](checklist-003.md#c-bitarray-task) · [模块现行账](index.md#c-bitarray-local)。本次只领取 `CBitArray` 一个类，核读 [BitArray.h](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/fxjit/Compiler/BitArray.h) 1–111 行。未定位既有 methodId，沿用 F089 并以物理签名行为稳定键；两个 `Data` 重载各一键。类内定义无本地条件编译分支；`#pragma once` 是包含支持，不计方法。无本地自由函数、运算符、模板或可执行宏定义；隐式特殊成员不计作显式定义。

<a id="c-bitarray-shared"></a>

## 共享证据与正常输入合同

- **S01 · 表示与寿命（21–32、106–110）：** 头注释要求调用者提供 `UINT32` 数组，类只作借用视图。无实例字段、长度、容量或所有权记录，无虚成员或本地 pack 指示；两个 `Data` 返回视图起点转换后的指针，不另设数据偏移。不能用 `sizeof(CBitArray)` 推算容量或相邻视图步长。调用者须确保存储存活、对齐、容量足够且具备所需读写权限。类不分配、不释放，无锁、回调、设备或状态码合同；并发协调在类外。对象模型及有效 ABI 不由头注释或文本转换证明，见 [NE01](#c-bitarray-ne01)。
- **S02 · 单位与边界（35–104）：** `uBitSize` 和 `index` 以位计；整数组操作的 `size` 以 DWORD 计。对可表示的正常计数，零位对应零字，1–32 位用一字，33 位用两字。逐位操作限逻辑范围内，想读集合内容前须初始化相应字。整字操作并不接收逻辑位长，也不自动掩码尾部；要让 `Count` 等于逻辑集大小，未使用的尾位须由调用者维持为零。零字操作的循环不读写元素，仍不把空指针当作合法接收对象。无类内错误返回或参数校验，本次不扩展异常输入调查。
- **S03 · 包含／类型与消费定位（共享、不重计）：** [C-pch](checklist-003.md#c-pch-contract) 的 F109 `precomp.h:31` 直接包含 F089；类型配置沿用 [J-types](support-j.md#j-types) 和 [C-build/C-pch 待证](checklist-003.md#c-support-ne)。在原 `Compiler` 目录仅按 `CBitArray` 和直接 include 定位：`DependencyGraph.cpp:743,749,753,757,761` 显示用位数换算字数并按字分配；`Mapper.cpp:38,318` 同样显示换算与集合存储入口；`Locator.h:76,78` 及 `Program.h:550–559` 仅显示集合视图声明。头注释 `CDiagram` 不当成现行调用边。未核读这些消费者的实现、失败链或运行调用关系，不新增其键。

## 独立签名证据

每个已勾键只表示同一批正常合同静态 Reviewed；继承 [S01–S03](#c-bitarray-shared) 的读写与布局前提，候选均回链 [NE02](#c-bitarray-ne02)，不代表等价或运行通过。

- [x] **F089:35** · `static UINT32 CBitArray::GetSizeInDWords(UINT32 uBitSize)` · 35–38。将正常位长向上换算为整字数；不访问对象或分配内存。零、整字、部分尾字的结果见 S02；适用前提是舍入的中间算术可表示。
- [x] **F089:40** · `CBitArray& CBitArray::Clear(UINT32 size)` · 40–45。把指定前缀的每个字写零，含所覆盖尾字；范围以外不写。零字不改元素，返回接收者引用。
- [x] **F089:47** · `CBitArray& CBitArray::Copy(CBitArray const &that, UINT32 size)` · 47–53。按正序复制整字前缀，源为只读访问，返回接收者引用；同一视图自复制不改变值。普通独立存储间复制不等同于承诺任意重叠区间的搬移语义。
- [x] **F089:55** · `CBitArray& CBitArray::And(CBitArray const &that, UINT32 size)` · 55–61。按字在目标原地取交集，不单独修改源、不屏蔽尾位；同一视图与自身相交保持原值，返回接收者引用。
- [x] **F089:63** · `CBitArray& CBitArray::Or(CBitArray const &that, UINT32 size)` · 63–69。按字在目标原地取并集，不单独修改源、不屏蔽尾位；同一视图与自身相并保持原值，返回接收者引用。
- [x] **F089:71** · `bool CBitArray::Get(UINT32 index) const` · 71–74。用索引的字号和字内位号选位，返回是否置位且不修改；正常索引 31、32 分属相邻两字，字内最高位的表达式语义留 [NE01](#c-bitarray-ne01)。
- [x] **F089:76** · `void CBitArray::Set(UINT32 index)` · 76–79。原地将所选位设为 1，不改同字其他位或别的字；重复设置保持该状态。字内最高位同 [NE01](#c-bitarray-ne01)。
- [x] **F089:81** · `void CBitArray::Reset(UINT32 index)` · 81–84。原地将所选位清为 0，不改同字其他位或别的字；重复清除保持该状态。字内最高位同 [NE01](#c-bitarray-ne01)。
- [x] **F089:86** · `UINT32 CBitArray::Count(UINT32 size) const` · 86–104。零字返回 0；在合计可表示的正常范围内，遍历指定字、跳过零值字并按组归并各字置位数，不改状态。末字也全量计数，逻辑尾位合同见 S02。
- [x] **F089:108** · `UINT32 const *CBitArray::Data() const` · 108。私有只读视图转换，返回与 `this` 对应的起点；供 `Get`、`Count` 和三个二元整字操作的源读取使用。不分配、不确定视图容量。
- [x] **F089:109** · `UINT32 *CBitArray::Data()` · 109。私有可写视图转换，同一起点；供 `Clear`、三个二元整字操作及 `Set`/`Reset` 写目标。转换本身不读写元素、不转交所有权。
- [ ] **F089:107** · `CBitArray::CBitArray()` · 107 仅私有声明，注释说明禁止直接使用；在原 `Compiler` 子树的 `CBitArray` 文本定位未见外置构造定义。只登记、未审构造实现，不计入定义分母，不判缺实现。

<a id="c-bitarray-ne01"></a>

- [ ] **C-BITARRAY-NE01（M06，验收待证）**：未验证实际类型绑定、工具链对字内最高位掩码表达式（从 `int` 字面量起算）的语义，以及视图的有效对齐与对象寿命规则；头注释并非运行或 ABI 保证。影响是不能把声明和正常状态推导直接视为跨配置验收。后续在另行授权的配置验收中先获取生效类型／编译配置及调用者存储合同，再核对零字、相邻字交界和非整字尾部的正常结果；本次不执行。

<a id="c-bitarray-ne02"></a>

- [ ] **C-BITARRAY-NE02（M06，验收待证）**：沿用 [C4](../../plans/m06-effects/mapping.md#实际搜索边界) 的邻近候选；本轮在 `WpfGfxShape/Code/WpfGfxShape` 按完整词 `CBitArray`、`BitArray`、`GetSizeInDWords` 搜索无命中。仅为该目录和词集的反证边界，不证明无等价实现。尚未绑定候选集合的容量单位、尾位约定或同一正常集合状态演进；后续沿候选的正常状态生产/消费定位直接集合合同后逐键对照，不凭相邻着色器入口判等价或缺实现。

[正式门和计数](index.md#c-bitarray-local)仍按模块维护；[唯一续接](../../reviews/m01-av/index.md#stage2-evidence-blocker)仅登记，不领取后继。本批不涉及漏洞复现、利用或机器码机制。
