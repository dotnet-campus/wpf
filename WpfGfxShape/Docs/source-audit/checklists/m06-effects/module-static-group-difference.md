# M06 原组静态覆盖差集

<a id="m06-static-group-difference"></a>

按[模块权威账](index.md)的五域、四个清单分页及两页原队列逐组归类；基数 **86 组／136 文件**。本页是已落盘证据的调度差集，不是重审 136 个文件。归为「本地已覆盖」须有整组本地定义／直接支持的正面证据，或全文仅配置／声明且本地支持已核的证据；单类计数、诊断切片、定位或只见正式待证不补足余项。仅声明且无本地定义不进定义分母，配对与外组定义按物理归属，外部绑定放正式待证；不能证明本地已全覆盖的组保守留差集。不得从勾选状态、旧队尾快照或配置生效与否直接推本地覆盖。

| 域（原组数） | 本地已覆盖 | 尚有本地未审或未证齐 | 合计 |
|---|---:|---:|---:|
| E | 3 | 0 | 3 |
| J | 48 | 0 | 48 |
| C | 19 | 0 | 19 |
| P | 13 | 0 | 13 |
| L | 3 | 0 | 3 |
| **合计** | **86** | **0** | **86** |

## 组级静态差集：0

[仓内组覆盖收口原件](module-static-closure-review.md#m06-static-closure-review)。模块完整方法分母、映射、配置生效、产物及运行仍待证。

方法键另计：[第一批](module-method-key-reconciliation.md#m06-method-key-reconciliation)及[第二批](module-method-key-reconciliation-002.md#m06-method-keys-002)及[第三批](module-method-key-reconciliation-003.md#m06-method-keys-003)为截止快照；[本次重算](module-static-signature-review.md#m06-static-denominator)结转 F020 五个 Reviewed，仓内定义 86/86 组双向零差集，不改本页组级覆盖结论。

## 已覆盖组（86 个，各归原域）

- **C 两趟后端（1）：** [C-Assemble](c-assemble-backend-contract-review.md#c-assemble-backend-contract-review)，F087/F088 20/20 签名键及 20 个物理正文。

- **C 后端基础（1）：** [C-Coder86](c-coder86-backend-contract-review.md#c-coder86-backend-contract-review)，F092 覆盖 133 个签名键／141 个物理正文及静态支持。

- **C 搬移记录（1）：** [C-ShuffleRegs](c-shuffle-regs-consumer-review.md#c-shuffle-regs-consumer-review)，F114/F115 7/7，含记录消费与直接支持。

- **C 程序（1）：** [C-Program](c-program-assemble-contract-review.md#c-program-assemble-contract-review)，81/81，本地编排及发布合同已核。

- **C 操作表（1）：** [C-OperatorOpcodes](c-operator-opcodes-contract-review.md#c-operator-opcodes-contract-review)，1 张表、0 方法；标量最小/最大映射待核不抵销本地静态覆盖。

- **C 通用操作（1）：** [C-Operator](c-operator-generic-dispatch-review.md#c-operator-generic-dispatch-review)，F104/F105 44/44，本地表及直接支持已覆盖。

- **C 属性支持（1）：** [C-OperatorFlags](c-operator-flags-metadata-review.md#c-operator-flags-metadata-review)，F106 的属性记录与直接支持已覆盖，0 个本地方法。

- **J 共享指针（1）：** [J-PVOID](j-pvoid-group-reconciliation.md#j-pvoid-physical)，本地 68/68；模板实际实例、编译与 ABI 仍待证。

- **J 标量浮点指针（1）：** [J-P_f32x1](j-p-f32x1-group-reconciliation.md#j-p-f32x1-physical)，本地 22/22，活动绑定不以物理文本推定。

- **J 无符号标量指针（1）：** [J-P_u32](j-p-u32-group-reconciliation.md#j-p-u32-physical)，31/31 个本地文本；活动编译仍待证。

- **J 无符号指针余项（3）：** [J-P_u16](j-p-u16-group-reconciliation.md#j-p-u16-physical)、[J-P_u16x8](j-p-u16x8-group-reconciliation.md#j-p-u16x8-physical)、[J-P_u32x4](j-p-u32x4-group-reconciliation.md#j-p-u32x4-physical)，本地分别 11/11、23/23、28/28，编译绑定仍待证。

- **J 四浮点指针（1）：** [J-P_f32x4](j-p-f32x4-group-reconciliation.md#j-p-f32x4-physical)，本地 51/51，另有两条声明绑定待证。

- **J 值包装（2）：** [J-MmValue](j-mmvalue-group-reconciliation.md#j-mmvalue-physical)、[J-XmmValue](j-xmmvalue-group-reconciliation.md#j-xmmvalue-physical)，本地定义与条件支持已核。

- **J 分支记录（1）：** [J-Branch](j-branch-group-reconciliation.md#j-branch-physical)，F008/F039 四类显式定义与配对支持已核。

- **J 上下文接口（1）：** [J-access](j-access-group-reconciliation.md#j-access-physical)，F026/F058 本地接口与直接支持已覆盖，下游绑定仍待证。

- **J 类型兼容（1）：** [J-typedefs](j-typedefs-group-reconciliation.md#j-typedefs-physical)，F082 整头显式定义与直接支持已覆盖；ABI 不在此计数。

- **E（3）：** E-build、E-pch（[原件](e-build-pch-physical-review.md#e-build-pch-physical)）；E-list（[组尾支持与配对](methods-e-list.md#b10--自由函数及组尾)）。
- **J 配置／声明支持（10）：** J-build、J-collector-build、J-collector-pch、J-types、J-sal、J-warp（[相邻支持](support-j.md)）；J-support、J-operations、J-variable、J-simd（[公共头支持](support-j-public.md)）。J-types 的语句宏及 J-warp 的诊断宏按支持账，不据此证明展开与实际绑定。
- **J 值类（17）：** J-C_LazyVar、J-C_s32、J-C_f32x1、J-C_f32x4、J-C_s16x8、J-C_s32x4、J-C_u128x1、J-C_u16x4、J-C_u16x8、J-C_u32、J-C_u32x2、J-C_u32x4、J-C_u64、J-C_u64x1、J-C_u64x2、J-C_u8x16、J-C_u8x8（[原清单 001](checklist-001.md)／[002](checklist-002.md)及[模块账](index.md)）；只闭物理定义及已核本地支持，不把未绑定、外置声明算作已验收。
- **J 指针类（9）：** J-P_s32x4、J-P_u128x1、J-P_u16x4、J-P_u32x2、J-P_u64x1、J-P_u64x2、J-P_u8、J-P_u8x16、J-P_u8x8（[原清单 002](checklist-002.md)／[003](checklist-003.md)）。继承或代理下游未审的键仍留在物理原组，本地声明不凭空建定义。
- **C（12）：** C-build、C-pch、C-BitArray、C-Register、C-DependencyGraph、C-Bubbler、C-FlowControl、C-Locator、C-Mapper、C-FlushMemory、C-Shuffle、C-Dump（[原清单 003](checklist-003.md)／[004](checklist-004.md)）。C-BitArray 的私有构造仅声明，另留绑定证据。
- **P（13）：** P-params、P-public（[003](checklist-003.md)）；P-build、P-pch、P-caps、P-d3dtypes、P-d3dhal、P-shim、P-macros、P-reg、P-rdtrans、P-trans、P-shader（[004](checklist-004.md)的现行记录）。
- **L（3）：** L-build、L-pch、L-platform（[004](checklist-004.md)与[模块现行账](index.md#l-build-local)）。不复领历史平台队尾项。

**近期减项：** 上轮 C-Register 移出差集；本轮 F094 新增 26 个普通定义，由 10 到 36/36，移出 C-DependencyGraph 1 组；J-C_s32x4 证据对账 22/22，再移出 1 组，不增加定义。模块方法分母仍 Unknown / MethodInventoryIncomplete；四格 NotRun，Stage3GlobalLocked；本页不勾正式门、不断言配置生效、也不作修复或运行授权。唯一动态后继见[总索引](../../reviews/m01-av/index.md#stage2-evidence-blocker)。
