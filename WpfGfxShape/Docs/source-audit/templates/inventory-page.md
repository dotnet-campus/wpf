# <module-id> 清单分页模板

模板未实例化，不计覆盖。文件页和方法页分别复制本模板相应部分，约150行内拆页。
位置：`inventory/<module-id>/files-NNN.md` 或 `methods-NNN.md`。

## 页身份

- 基准：<路径/revision或Unknown>。
- owner：<模块>；枚举工具范围/截断：<明确>。
- 前页/后页：<实际链接，未创建不伪链接>。
- 完整性：InventoryIncomplete / InventoryComplete。
- 本页唯一行数：<实际数>；模块总分母：<实际数或Unknown>。

## 文件页

| fileId | 原始物理路径 | owner | 分类 | 纳入/排除及理由证据 | 方法枚举状态 | 方法页 |
|---|---|---|---|---|---|---|

分类：Handwritten / Generated / ThirdParty / Build / Data / Tool / Debug / NeedsEvidence。
排除不删除行；生成ABI/协议消费者仍有合同审查。所有物理文件必须唯一owner。

## 方法页

| methodId | fileId+原类型/完整签名/定位/分支 | source | 候选路径/签名/定位 | mapping | review | finding/问题链接 | x86 | x64 | 批次 |
|---|---|---|---|---|---|---|---|---|---|

source=NotLocated/SourceLocated。
mapping=Unmapped/CandidateMapped/NotImplemented/NeedsEvidence。
review=NotReviewed/Reviewed/NeedsEvidence；finding=NoneRecorded/Issue/NeedsEvidence。
x86/x64默认NotRun，不由Reviewed升级Passed。
声明/定义、内联/模板去重依据：<明确>；自由函数/构造/析构/运算符均覆盖。
同一方法多个候选映射另列关联页，不复制methodId。候选新增实现单列CandidateOnly。

## 待补与核对

- 未枚举/未审范围：<明确>。
- 条件编译及双架构适用性：<明确>。
- 排除依据及风险：<明确>。
- 页间去重与总分母核对：<明确；未齐为Unknown，不给百分比>。
