# M06 C-Shuffle：CHookList 记录容器

<a id="c-shuffle-hook-list"></a>

[原组](checklist-004.md#c-shuffle-next)。F113:188–238 同处声明定义，无本地条件。仅核链与计数，`Hook` 和操作记录的定义归原组，不审调度、生成或执行。访问有效链、有效且未重复入链的节点，维持计数可表示，是调用前置。

- [x] F113:191–196 `CHookList::CHookList()`：置空表头并把当前和峰值计数置零。
- [x] F113:197–200 `bool CHookList::IsEmpty() const`：仅检查头指针，不检查计数。
- [x] F113:201–207 `void CHookList::AddAsFirst(Hook *pNewHook)`：顶插新节点，递增当前计数，必要时更新峰值；不比较排序键。
- [x] F113:208–222 `void CHookList::Insert(Hook *pNewHook)`：按操作记录的顺序值找到首个不小于新值的位置并插入；相等时新项在旧项前。计数及峰值更新与头插相同；要求原链按该值排列，不修复乱序。
- [x] F113:223–230 `void CHookList::Exclude(Hook **ppHook)`：把指定链接改为当前节点的后继，递减当前计数，保留峰值；不清被摘节点的后继、不释放，断言不是发布态保护。
- [x] F113:231 `Hook **CHookList::GetHead()`：返回表头字段的可写地址；调用者若直接写入可绕过计数接口，不据此推定链与计数自动同步。
- [x] F113:232 `UINT32 CHookList::GetMaxSize() const`：返回历史峰值，不是当前长度或容量上限。

结转 +7，`CHookList` 7/7，类内定义差集为零。初始化和空查询此前只作支持，本次各计一次；F113 其余 `CProgram` 定义仍未审，诊断局部不计完整方法。正式配置、生命周期、消费者及 C4 未证。
