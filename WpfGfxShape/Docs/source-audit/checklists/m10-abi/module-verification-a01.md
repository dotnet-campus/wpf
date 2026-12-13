# M10 模块核验 — A01 API 基类

[模块核验](module-static-verification.md) · [物理键](../../inventory/m10-abi/files-001.md#L13-L14) · [原队列](../../plans/m10-abi/queue-001.md#L12) · [原组账](checklist-001.md#a01-identity-reviewed) · [原收口](a01-base-static-closure.md#a01-disposition)。只复用原组文档及候选回链，未重审源码；以下差集只对实核键有效。

## 独立签名框 ↔ 审查证据

| 原组独立框（同一行的不同签名仍是独立键） | 反向归属 |
|---|---|
| `A01b:28 CMILObject::QueryInterface`、`A01a:39 CMILObject::HrFindInterface` | [身份 2 键](a01-interface-identity.md#a01-identity-evidence) → A01 身份框；`:39` 的头声明不另计。 |
| `A01b:28 CMILObject::AddRef`、`A01b:28 CMILObject::Release`、`A01a:22 CMILObject::CMILObject`、`A01a:30 CMILObject::~CMILObject` | [寿命 4 键](a01-com-lifetime.md#a01-com-lifetime-evidence) → A01 寿命框；构析头声明和共享实现不另计。 |
| `A01b:82 LocalMILObject()`、`:89 ~LocalMILObject()`、`:113 AddRef`、`:123 Release`、`:143 QueryInterface`、`:155 HrFindInterface`（均属 `LocalMILObject<MILObject>`） | [模板 6 键](a01-com-lifetime.md#a01-local-template-evidence) → A01 模板框；`:89/:143/:155` 仅 `DBG`，`:82/:113/:123` 的两分支保留为各一键，隐式析构不另计。 |

两物理键均回原组。逐行对照完整签名及既有 `[x]`：原组框减证据 **0**，证据减原组框 **0**，重键 **0**（`:28` 为 3 个不同签名）。`:105–107` 三个私有分配声明、`:45–48` 包装宏、外组宏消费、模板使用点及共享宏/基类定义不入 A01 计数。没有新增签名、Reviewed 或勾选。

## 候选回查与问题处置

- 正向：A01 身份、寿命和模板证据均只使用 K0 作转发边，不把候选槽位当作 A01 对象实现。反向：`Abi/ComIdentityExports.cs:11–15` 的 `MILAddRef/Release` 回 [A16-P14](a16-p14-refcount.md)（原 `A16:16/:24`），`:17–23` 的 `MILQueryInterface` 回 [A16-P15](a16-p15-query.md)（原 `A16:32`）；托管声明与 DEF 也不归 A01。此三个已登记候选边中误列 `CandidateOnly` **0**；无 A01 本地 CandidateOnly 键可反配。K0 其他入口、K9 两条候选线索及模块候选全集不在本段，不判差集为零。
- [原组待证框](checklist-001.md#a01-com-lifetime-reviewed) ↔ [A01-NE01](a01-interface-identity.md#a01-ne01) ↔ [寿命与模板证据](a01-com-lifetime.md) ↔ [A01 收口](a01-base-static-closure.md#a01-disposition)：唯一 owner `M10-S2-A01`，一个既有未关闭待证；证据侧重复引用不另立项，相关 A16 导出绑定待证不转成 A01 owner。问题目录未见独立 A01-NE01 条目，不用别模块同名 A01 或跨模块引用代替本 owner，也不以此断言无问题。
- **有限直接静态处置：** [后续对象证据](a01-ne01-object-production-delta.md)区分已核堆交付、成员借用及候选标准/私有槽；不将有限生产者或导出反查扩大成实际对象绑定或生产全集。**正式递延：** 另获授权后用冻结的 `DBG`/非 `DBG` 有效预处理及 x86/x64 布局、调用约定、实际导出→托管导入绑定验证身份和引用交接；风险为虚表/签名不一致、首末引用与存储期不符。两类仍挂 A01-NE01，本轮均不关闭，不报 Confirmed 或 NotImplemented。

A01 已登记差集：独立签名 0/0、已核候选转发孤边 0、待证无回链 0、正式待证仍 1（含静态补证边）。模块物理差集仍 0 组／0 文件；模块签名、CandidateOnly 和待证的未核范围不清零。四格 `NotRun`，`Stage3=GlobalLocked`。
