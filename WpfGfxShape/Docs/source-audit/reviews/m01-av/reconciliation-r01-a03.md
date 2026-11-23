# M01 R01 / A03 有限既有文档对账

范围：F039 MediaInstance.cpp、F040 MediaInstance.h，物理owner=M01。仅既有文档；不读取源码/候选正文，不委派、不运行、不修复。

## 依据与键

已全文读取[queue-a](../../plans/m01-av/queue-a.md)、[types-a03](../../inventory/m01-av/types-a03.md)、[唯一方法库存](../../inventory/m01-av/methods-a03.md)、[真实Reviewed框](../../checklists/m01-av/methods-a03.md)、[四声明报告](a03-support-disposition.md)及下列六份方法报告全文；另读[物理库存](../../inventory/m01-av/files-001.md):50–54、[唯一索引](index.md):1–13及[对账计划](../../plans/m01-av/stage2-reconciliation.md)。

下表完整methodId前缀为M01-F039-；精确签名/SAL以所链库存和真实框同ID逐项核对，短名不另造键。六定义owner=F039，F040匹配声明不计定义；均无文档记载的本地显式条件变体，不代表实际配置已证。S为既有报告的source陈述，本次不重新认证源码/revision。C路径均Core/Av/。

| methodId / 签名短名 | S定义 / h声明 | 全文报告专属段、C边界及每项Pending | 库存→报告→真实框 / 反向 |
|---|---|---|---|
| M001 static HRESULT MediaInstance::Create(CEventProxy*, MediaInstance**) | cpp31–58 / h35–40 | [M001](M01-A03-M001.md)整页；含milav75–100、COM/成员失败寿命上下文；MediaInstance.cs1–36、MediaEventProxy28–40、CompositionNotifier1–108及外层identity局部。实际工厂可达性、延迟失败/非OOM异常、回滚Pending | 唯一Reviewed / 同签名[x] / 专属M001反查一致 |
| M002 HRESULT MediaInstance::Init(void) | cpp60–74 / h42–45 | [M002](M01-A03-M002.md)整页；notifier41–59、proxy174–193；MediaInstance8–12/19–27、proxy28–40、notifier9–20、identity153–169。初始化次序、锁失败/异常Pending | 唯一Reviewed / 同签名[x] / 专属M002一致 |
| M003 STDMETHODIMP MediaInstance::HrFindInterface(REFIID, void**) | cpp83–88 / h69 | [M003](M01-A03-M003.md)整页；milcom.h53–57/cpp65–103为必要上下文；MediaInstance1–36无查询成员，identity898–912仅外层Query。对象角色/ABI映射Pending，不能推缺实现 | 唯一Reviewed / 同签名[x] / 专属M003一致 |
| M004 MediaInstance::MediaInstance(UINT, CEventProxy*) | cpp94–109含初始化列表 / h73–76 | [M004](M01-A03-M004.md)整页；MediaInstance8–17/19–27、identity57–76仅相关。初始AddRef、共享寿命/失败时序Pending | 唯一Reviewed / 同签名[x] / 专属M004一致 |
| M005 MediaInstance::~MediaInstance(void) | cpp111–117 / h78–80 | [M005](M01-A03-M005.md)整页；proxy152–161成员析构；MediaInstance29–35、proxy73–109仅部分寿命。归零、回调排空/notifier成员寿命Pending，空本体不是无清理 | 唯一Reviewed / 同签名[x] / 专属M005一致 |
| M006 UINT MediaInstance::GetID(void) const | cpp119–126 / h47–50 | [M006](M01-A03-M006.md)整页；构造保存ID；MediaInstance8–15/19–25属性/分配。入口、回绕、事件关联及消费者Pending | 唯一Reviewed / 同签名[x] / 专属M006一致 |

## 差集、支持与质量Pending

有限文档集合D={M01-F039-M001,M002,M003,M004,M005,M006}（后五项同前缀）；I库存、R报告专属键、K真实定义[x]均与D相等。D−R、R−D、D−K、K−D为空仅限此六键；不是候选全量或完整分母的空差集。每份报告均有该ID专属内容，非只核文件存在。

四支持[x]逐条反查到支持报告：S01 h52–56 GetMediaEventProxy→A04/M01-F041-M002；S02 h58–62 GetCompositionNotifier→A04/M01-F041-M001，两个声明不重计A03。S03 h85–87私有复制构造、S04 h89–92私有赋值仅DeclarationOnly / NonCopyableSupport；不造定义或推全树无实现。支持报告不能替代宏/生成验收。

质量项Pending：库存统一写UnmappedNeedsEvidence，而报告M001/M002/M004–M006细分MappedCandidatePartialNeedsEvidence，M003仍UnmappedNeedsEvidence；保留粒度差异，不改成等价。报告虽有完整本体陈述，宏、零填充分配、生成tmh、SDK/PCH/实际配置、继承COM及成员寿命source支持仍不足。revision/hash Unknown。physical inventory F039/F040仍NE / P / 待建，与六定义Reviewed及支持登记陈旧不一致；单独保留，不抹Unknown、不修改库存。

原→候选：上表逐项Pending；候选→原：CandidateOnly全量、所有实际入口和反向闭包未证，不填0。下一最小证据为实际资源创建桥/工厂可达边、宏生成及配置来源、失败与共享引用归零合同；本次不补读源码。

- [x] A03六定义及四支持分类的有限既有文档双向对账完成。
- [ ] A03完整覆盖/支持/配置/候选验收：Unknown / Pending / NeedsEvidence。

本次known新增0、Reviewed新增0；A03仍6/6，M01仍1026/1026，完整分母Unknown / MethodInventoryIncomplete。I008及所有未证项保持NeedsEvidence，不关闭。x86/x64/托管NotRun；全部13模块二阶段完成且另获授权前Stage3GlobalLocked。
