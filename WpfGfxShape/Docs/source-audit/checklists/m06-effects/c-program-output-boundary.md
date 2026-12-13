# M06 C-Program：剩余输出边界对账

<a id="c-program-output-boundary"></a>

[原组](checklist-003.md#c-program-unreviewed) · [普通暂存已审范围](c-program-state-storage-review.md#c-program-state-storage) · [阶段壳](c-program-stage-review.md#c-program-stage) · [最近化简](c-program-address-ir-review.md#c-program-address-ir)。本页只登记现有未审定义及边界，不把已取得的定位/诊断截面视作实现 Reviewed。

| 物理定义 | 未展开的职责 |
|---|---|
| F111:113–122 `UINT32 StaticStorage<El>::AllocateSpace(UINT32 uSize)` | 输出区的容量与位置合同；与已审普通暂存估算不是同一方法。 |
| F111:123–133 `void StaticStorage<El>::CopyData(UINT8* pBase)` | 向输出位置复制与记录状态；与已审 `Store` 的暂存归并不是同一方法。 |
| F111:134–137 `UINT_PTR StaticStorage<El>::GetAddressDelta() const` | 只登记为输出位置差相关接口；与已审最终计数和位置访问器分开。 |
| F110:1432 起 `__checkReturn HRESULT CProgram::Assemble(__deref_out UINT8** ppBinaryCode)` | 后端编排与输出发布，F111 的声明仅配对。以前的诊断条件与顺序回旧页，不代表整方法覆盖。 |

**上表为结转前定位快照。** [三个暂存定义](c-program-output-record-review.md#c-program-output-record-review)已结转，先达到 80 个本地 Reviewed；[后端编排与发布](c-program-assemble-contract-review.md#c-program-assemble-contract-review)结转末一键，现 81/81（F110 32、F111 49）。 另组提供的定义不因 F111 有声明而加入这里；不填模块完整分母，不勾正式门。实际布局、复制/分配绑定、所有权、失败传播及 C4 保留正式待证。未展开机器码布局、发射或执行。四格 NotRun，Stage3GlobalLocked。
