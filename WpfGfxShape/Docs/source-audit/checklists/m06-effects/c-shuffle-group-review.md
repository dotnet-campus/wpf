# M06 C-Shuffle：记录汇总及整组对账

<a id="c-shuffle-group"></a>

[依赖记录](c-shuffle-dependencies-review.md#c-shuffle-dependencies) · [记录容器](c-shuffle-hook-list-review.md#c-shuffle-hook-list) · [挂钩生命周期](c-shuffle-hook-lifecycle-review.md#c-shuffle-hook-lifecycle)。仅核表、链接、计数和失败；不推导机器调度、生成或执行。

- [x] F113:25–116 ↔ F111:410 `__checkReturn HRESULT CProgram::Shuffle()`：遍历操作表，非控制项检查非零操作数，后项受前项存在条件约束，同一项内重复 ID 避免重复提交；标志依赖入口独立按元数据触发。关闭内存重排配置时另扫外部依赖／效果或列举的索引／基址引用类型，只对同 span 的相邻入选记录追加边。最后按 span 表交给 `ShuffleSpan`。任一 `IFC` 失败跳至共同返回；已追加记录不在本定义回滚。交接需要合法记录、来源表和 span 范围，不能据此推定真实别名或配置生效。
- [x] F113:247–343 ↔ F111:413 `__checkReturn HRESULT CProgram::ShuffleSpan(OpSpan *pSpan)`：从 `[first,last)` 记录中收集阻塞计数为零者，末项不纳入重排区间。每轮将就绪头写回表及顺序字段，并消费上一轮记录的依赖链：摘链、回收、递减消费者阻塞计数，归零后加入就绪链；同步维护消费者链长和 span 最大链长候选。结束断言写入边界后记录最大链长和就绪队列历史峰值；不是图完整性验证。分配失败返回内存错误，不恢复表、链、计数或写入进度。复用[既有诊断](c-shuffle-dbg-review.md#c-shuffle-dbg)：252–254 的 `DBG` 索引及 309 的断言仅为比对，不保证宏实际展开或发布态检查，不计第二个定义。

**本地对账：** F113:1–398，15/15（`CHookList` 7，`CProgram` 8），本批 +2；显式定义与直接支持差集为零。`ShuffleCtx`、PCH、项目项与 F111 配对声明不重计。实际配置、图和索引有效性、消费者、生命周期及 C4 待证，正式组门未勾，四格 NotRun，Stage3GlobalLocked。
