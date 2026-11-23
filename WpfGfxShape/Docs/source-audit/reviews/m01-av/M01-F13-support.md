# M01 F13 / F052 支持图文件处置

## 范围

- 模块M01，真实[queue-f F13](../../plans/m01-av/queue-f.md)；物理唯一owner=M01-F052。
- 实际路径：`src/Microsoft.DotNet.Wpf/src/WpfGfx/core/av/refdiagram.vsd`；目录及文件名查找均实际命中，扩展为`.vsd`，不是`.vsdx`、源码或已转换图片。
- 原/候选revision、hash、dirty、文件大小及修改时间Unknown；未修改二进制。
- 按[小批模板](../../templates/review-batch.md)实例化支持review；无可证methodId/签名，不造方法0，不增加known或定义Reviewed。
- 未审范围：图内页面/对象/连接、嵌入对象或宏、生成来源、业务适用版本、候选映射及全部方法行为。

## 对照与证据

| 支持项 | 实际证据 | 处置/边界 |
|---|---|---|
| F13-S01 物理身份/分类 | 实际av目录列出refdiagram.vsd；[inventory F052](../../inventory/m01-av/files-002.md)为D；queue-f20为引用图/嵌入Unknown | SupportDataClassificationRecorded，仅物理身份及既有用途分类，不确认内容安全或无代码 |
| F13-S02 现有可读引用 | 实读queue-f、files-002、checklist-003及F12目录；源码树文本查找refdiagram仅命中文件自身二进制片段，片段含refdiagram字符串 | 引用范围仅此次文本检索；不是全配置消费者不存在证明，不将二进制片段当图内容 |
| F13-S03 专用读取能力 | 当前可用能力没有Visio/VSD结构读取器；图片读取不能替代VSD解析；未启动应用、转换器或脚本 | Opaque / NeedsEvidence，未读取图页或容器结构，不宣称无嵌入方法/宏 |
| F13-S04 来源/适用性/候选 | 既有inventory记非ClCompile、queue记无候选实现定位；本轮未重新审项目内容 | 来源、实际配置、producer-consumer及图与当前实现一致性Unknown；mapping=NeedsEvidence |

## 结论与下一动作

- 已完成物理身份与支持数据分类登记，及无法读取边界的显式处置记录；不是图内容审查完成。
- Opaque / NeedsEvidence：需后续具备只读VSD专用能力的人工/工具证据，核页面/对象/嵌入内容与宏、来源版本及真实消费者；若只能提供可信导出图，仍须另证原容器嵌入内容，不能用渲染代替完整容器证据。本轮不执行这些动作。
- finding=NeedsEvidence，未确认缺陷，不另造方法问题；Confirmed新增0，不推Equivalent/Passed/NotImplemented。
- [支持处置子框](../../checklists/m01-av/support-f13.md)独立登记；[组父框](../../checklists/m01-av/checklist-003.md)仍未勾。
- 全局唯一计数仍见[index](index.md)：本项known增量0、定义Reviewed增量0。完整分母Unknown / MethodInventoryIncomplete。
- 唯一后继由[全文件余项队列](../../plans/m01-av/stage2-remaining.md)从真实未展开组挑选；不循环已审方法。
- x86 Native=NotRun；x64 Native=NotRun；托管=NotRun。无委派、终端脚本、转换、运行、源码/二进制修改或artifacts整理。
- Stage3GlobalLocked：全部13模块第二阶段结束且另获授权前禁止修复；F13/M01及全部父验收Unknown未勾。
