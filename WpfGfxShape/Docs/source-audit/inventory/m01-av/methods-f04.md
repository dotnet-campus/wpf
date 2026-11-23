# M01 F04 显式定义唯一库存

全文来源：src/Microsoft.DotNet.Wpf/src/WpfGfx/core/av/avtrace.cpp 1–73 EOF；avtrace.h 1–92及93–140 EOF。定义唯一归F008；F009声明不重复计数。

| 稳定ID | 完整签名 | 实际定义/声明 | 条件 | 状态/报告 |
|---|---|---|---|---|
| M01-F008-M001 | `AutoTrace::AutoTrace(__in UINT uiID, __in_opt void *pThisPointer, __in const char *functionName, __in_ecount_opt(1) HRESULT *phr)` | cpp26–42，初始化列表33；h127–132声明 | cpp24–72及h114–139的#ifdef DBG | Reviewed；[独立报告](../../reviews/m01-av/M01-F04-M001.md) |
| M01-F008-M002 | `AutoTrace::~AutoTrace(void)` | cpp44–70；h134–136声明 | 同上 | Reviewed；[独立报告](../../reviews/m01-av/M01-F04-M002.md) |

先建两个NotReviewed框及库存，known新增2：1024→1026；两报告各写后全文回读后才勾真实框，本轮定义Reviewed唯一新增2：1024→1026。当前M01 Reviewed1026/known1026；F04显式known2 / Reviewed2 / NotReviewed0。头文件无其他显式函数体；这不是生成实体数为0。WPP/tmh/SDK宏生成实体未展开，数量Unknown；完整分母Unknown / MethodInventoryIncomplete。

[真实方法框](../../checklists/m01-av/methods-f04.md) · [支持分类报告](../../reviews/m01-av/M01-F04-support.md)。候选trace对应CandidateOnly / NeedsEvidence，Confirmed0；不推等价、不等价或缺实现。NotRun；所有支持验收及父框未勾；Stage3GlobalLocked至全部13模块第二阶段完成且另获授权。下一仅名F05，不读取其方法源码、不展开。
