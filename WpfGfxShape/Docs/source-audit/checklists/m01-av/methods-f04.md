# M01 F04 两个DBG显式定义

[唯一库存/完整签名](../../inventory/m01-av/methods-f04.md) · [支持分类](../../reviews/m01-av/M01-F04-support.md)

- [x] M01-F008-M001 `AutoTrace::AutoTrace(__in UINT uiID, __in_opt void *pThisPointer, __in const char *functionName, __in_ecount_opt(1) HRESULT *phr)` — cpp26–42；DBG；[独立报告](../../reviews/m01-av/M01-F04-M001.md)已写后全文回读。
- [x] M01-F008-M002 `AutoTrace::~AutoTrace(void)` — cpp44–70；DBG；[独立报告](../../reviews/m01-av/M01-F04-M002.md)已写后全文回读。
- [x] F04-S01 cpp1–73/h1–140完整分类，定义/声明去重及条件位置登记。
- [x] F04-S02 WPP扫描配置、TRACEF/TRACEFID、日志级别/组件/生成头边界登记。
- [ ] F04-S03 实际DBG/RUN_WPP/SDK/生成实体及完整消费者闭包验收：Unknown。
- [ ] F04-S04 候选trace逐方法对应/问题验收：NeedsEvidence，Confirmed0。
- [ ] F04及M01/全部13模块第二阶段父验收。

报告全文回读后才勾方法框；M01 Reviewed1026/known1026，F04 Reviewed2/known2，显式NotReviewed0。宏生成未展开Unknown，不填0；完整分母Unknown / MethodInventoryIncomplete。NotRun；Stage3GlobalLocked至全部13模块第二阶段完成且另获授权；不修复、不推等价、不等价或缺实现。
