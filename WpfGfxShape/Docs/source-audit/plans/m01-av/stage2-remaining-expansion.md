# M01 有限分类收尾与覆盖对账续接

[余项总览](stage2-remaining.md) · [真实父框003](../../checklists/m01-av/checklist-003.md) · [唯一当前计数](../../reviews/m01-av/index.md) · [分批覆盖对账计划](stage2-reconciliation.md)

## 已分类而非已验收

F01–F08有限支持分类已登记，不能再按旧入口调度F06/F07/F08全文分类。F04两个DBG定义沿原报告计一次；F06的10纯虚+4自由声明不是定义Reviewed；F07聚合包含不复制外部定义。

F08/F048 precomp.cpp、F049 precomp.hpp分别全文证据及边界见[支持报告](../../reviews/m01-av/M01-F08-support.md)、[唯一库存](../../inventory/m01-av/support-f08.md)及[真实分类框](../../checklists/m01-av/support-f08.md)：0本地独立具名body；hpp62 include、4对象宏、1条无体声明。NOTIMPL_METHOD宏模板含执行文本，实例沿使用owner去重，不在F08新增方法。

此处仅同步既有分类，不新增known/Reviewed。未发现需新建方法ID的本地独立体；外部/生成实体及完整分母仍Unknown / MethodInventoryIncomplete，不能说剩余全部为0。

## 唯一下一小范围

[覆盖对账R01：A01–A05五组](stage2-reconciliation.md)，只核既有文档的真实方法ID→库存→报告→Reviewed框及反向差集，另列仅声明支持、生成/配置Unknown和双向候选缺口，交付独立短账后回读。本次未执行此批，不自动重审全部方法。后续每批4–8组，不以全模块一轮核查替代小批交付。

声明实现/消费者闭包、宏/生成/实际SDK/PCH/编译链接配置、原→候选/候选→原验收各自Pending / NeedsEvidence。F13/F052图内容及嵌入可执行性独立Opaque，不预设方法0。有限分类或静态Reviewed不等于问题验收关闭；所有父验收未勾。

x86/x64/托管NotRun。无新源码读取、委派、终端脚本、运行、源码修改或artifacts整理。Stage3GlobalLocked至全部13模块第二阶段全完且另获授权，不修复、不推等价、不等价或缺实现。
