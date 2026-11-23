# M01 F05 支持分类真实子框

[独立支持报告](../../reviews/m01-av/M01-F05-support.md) · [唯一支持库存](../../inventory/m01-av/support-f05.md)

- [x] F05-S01 M01-F029 globals.cpp1–30及M01-F030 globals.h1–48全文分类，物理owner=M01。
- [x] F05-S02 五项常量声明/定义模式、文本owner F030及F029双包含去重登记；本地显式方法/函数定义0，不计方法known。
- [x] F05-S03 DECLARE_GLOBALS、EXTERN/EQ、两门宏拼写、清理范围及F08 PCH依赖边界按原文登记。
- [x] F05-S04 候选仅文件级粗入口与默认音量局部线索登记；CandidateOnly / NeedsEvidence，不替代映射验收。
- [ ] F05-S05 实际PCH/SDK/极值宏/包含及编译链接配置闭包验收：Unknown。
- [ ] F05-S06 五常量全部消费者/声明定义及候选双向映射验收：NeedsEvidence，Confirmed0。
- [ ] F05及M01/全部13模块第二阶段父验收：Unknown。

支持报告及库存均已写后全文回读后登记分类框。没有新增方法行为review，新增定义Reviewed0/known0；完整方法分母Unknown / MethodInventoryIncomplete。分类完成不是验收通过。x86/x64/托管NotRun；Stage3GlobalLocked至全部13模块第二阶段结束且另获授权，不修复、不推等价、不等价或缺实现。下一仅名F06 / M01-F033 internal.h。
