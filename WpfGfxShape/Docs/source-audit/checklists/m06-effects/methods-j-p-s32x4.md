# M06-S2-J-P_s32x4 · F067 · 有限静态证据账

[组清单](checklist-002.md#j-p-s32x4-task) · [模块现行账](index.md#j-p-s32x4-local) · [队列](../../plans/m06-effects/queue-001.md#L50) · [物理文件](../../inventory/m06-effects/files-002.md#L39)

<a id="j-p-s32x4-contract"></a>
## 声明布局与逐键合同

本批只交付 `s32x4*` 这一图形指针类型的公开包装合同，包含其下标引用代理。F067:27–45 的 `R_s32x4` 公有继承 `R_void<R_s32x4, C_s32x4>`；其本地只有静态尺度常量 `IndexShift = 4`，无自有实例字段。F064:222–225 声明代理基类有两个 `UINT32 const` 标识和一个 `UINT_PTR const` 位移。F067:56–61 的 `P_s32x4` 公有继承 `TIndexer<P_s32x4, R_s32x4>`，无自有实例字段；`TIndexer` 继承 `C_pVoid`（F064:238–243）。[F045 布局账](methods-j-s32x4.md#j-s32x4-first)的 `s32x4` 以 `UINT32 data[4]` 保存四个 32 位分量的位表示；有符号解释属于值运算。向量值、指针包装和引用代理不是同一布局；不由值宽、尺度或继承声明推定对象大小、对齐和 ABI。

键按 F067 物理定义行和完整签名去重；`R`、`P` 分别展开为 `R_s32x4`、`P_s32x4`。勾仅表示普通接口 `SourceLocated / Reviewed`，不外推为实际绑定或运行结果。

| 逐键交付 | 物理位置 | 普通接口证据 |
|---|---|---|
| [x] `R::R(UINT32, UINT32, UINT_PTR)` | F067:32–33 | 基址标识、索引标识和位移同序交给代理基类；本体为空。 |
| [x] `R::operator C_s32x4() const` | F067:35 | 请求读取引用目标，按值返回 `C_s32x4`。 |
| [x] `C_s32x4 const& R::operator=(C_s32x4 const&) const` | F067:36 | 请求向代理目标写回；返回右项 `origin` 的 `const&`，不是目标引用（F064:146、167）。成员 `const` 修饰代理，不取消写回请求。 |
| [x] `C_s32x4 R::operator>(C_s32x4 const&) const` | F067:38 | 左代理转成值，转交值右项的严格比较；按值返回比较掩码，不是 `bool`。 |
| [x] `C_s32x4 R::Min(C_s32x4 const&) const` | F067:39 | 左代理转成值，对值右项转交 `Min`；按值返回。 |
| [x] `C_s32x4 R::Max(C_s32x4 const&) const` | F067:40 | 左代理转成值，对值右项转交 `Max`；按值返回。 |
| [x] `C_s32x4 R::operator>(R const&) const` | F067:42 | 左代理转成值，右项作为引用代理进入 F045:58 的比较重载；按值返回。不是 F045:85 的 `BinaryReference` 定义。 |
| [x] `C_s32x4 R::Min(R const&) const` | F067:43 | 左代理转成值，右代理隐式转成 `C_s32x4` 以匹配值 `Min`（F045:65）；按值返回。 |
| [x] `C_s32x4 R::Max(R const&) const` | F067:44 | 左代理转成值，右代理隐式转成 `C_s32x4` 以匹配值 `Max`（F045:64）；按值返回。 |
| [x] `P::P()` | F067:59 | 本体为空，使用基类默认构造；不等于已绑定有效图形数据。 |
| [x] `P::P(void*)` | F067:60 | 将 `pOrigin` 转交 `TIndexer`；本层不声明所有权或寿命保证。 |

**正常状态判据（未运行）：** 对已绑定且指向有效图形数据的代理，读取应保留四分量位表示；赋值请求写回目标并返回同一右项引用。比较、Min、Max 在本层无写回；对 `[-3, 0, 7, -1]` 和 `[-4, 0, 9, 1]`，有符号 `>` 预期仅首分量为真（相等为假），Min/Max 分别预期 `[-4, 0, 7, -1]`、`[-3, 0, 9, 1]`，值右项与同值代理右项应一致。不推断未绑定状态或实际访问时序。

## 未勾验收与组末对账

- [ ] <a id="j-p-s32x4-ne01"></a>**NE01 · 绑定与布局。** F067 无局部条件编译（`#pragma once` 不算分支），`SIMDJit.h:59` 为包含线索。实际构建归属、ABI、对齐和对象寿命未证；F045:85 的未绑定声明留在 [J-C_s32x4 原账](methods-j-s32x4.md#j-s32x4-ne03)，不跨组重计。
- [ ] <a id="j-p-s32x4-ne02"></a>**NE02 · 正常图形映射。** `WpfGfxShape/Code` 当前按 `P_s32x4` / `R_s32x4` 搜索无同名命中；未绑定行为候选，C2 (`mapping` / `finding`) 保持 `NeedsEvidence`。同名搜索不足以判断缺实现，也不能证明输出等价。
- [ ] <a id="j-p-s32x4-ne03"></a>**NE03 · 底层独立待审，未领取。** 继承索引、实际访存、下层执行与机器码不在本批；漏洞及利用不审、不验证。沿用 [J-PVOID 边界](methods-j-pvoid.md#j-pvoid-ne03)，不计入本地分母，也不转为普通续接任务。

**本地对账：** F067 显式物理定义 **11 = 9 代理 + 2 指针构造**，普通接口 Reviewed **11/11**；本地未审定义、未绑定声明均为 **0**。隐式、继承、前置支持及跨组成员不计。正式闭包 **0 类**；Confirmed / NotImplemented 净增 0，正式门不勾。四格 NotRun，Stage3GlobalLocked；[唯一续接](../../reviews/m01-av/index.md#stage2-evidence-blocker)仅登记。
