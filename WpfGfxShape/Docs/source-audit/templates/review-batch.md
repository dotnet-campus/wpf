# <batch-id> 小批静态审查模板

位置：`reviews/<module-id>/<batch-id>.md`。模板未实例化，不计Reviewed。
一任务最多1类或1–5方法，复杂方法单独；大类拆批，约150行内拆页。

## 范围

- 模块/计划/清单页：<链接>。
- 原methodId、完整签名及实际路径/行：<有限列表>。
- 候选实际路径/签名/行：<证据或Unmapped>。
- 基准身份：<原始与候选revision或Unknown及读取定位>。
- 明确未审范围：<邻接方法/外部调用只引用owner>。

## 对照记录

| methodId | 原合同/状态/所有权 | 候选事实与证据 | 差异/风险/置信度 | source | mapping | review | finding |
|---|---|---|---|---|---|---|---|

逐方法核输入/输出、失败/错误码、异常封锁、状态/事件、引用/释放、锁/线程/回调、取消/设备寿命。
状态值遵守workflow/review-rules.md；NoneRecorded不表示没有缺陷。
原生/托管架构差异比较可观察合同，不机械逐行判等。

## 结论与下一动作

- 确认事实：<带路径定位>。
- 推断及置信度：<不混事实>。
- 问题单：<issues下独立文件链接；这里只链接摘要>。
- NeedsEvidence：<缺口、影响、下一最小证据>。
- 总体计划影响/风险：<明确>。
- x86 Native=NotRun；x64 Native=NotRun；托管=NotRun。
- 本批只排查不修复，无执行，Reviewed不等于Equivalent/Passed。
- 清单更新与回读：<路径>。
- 唯一下一小批建议：<methodId范围，须监督者串行分派>。
