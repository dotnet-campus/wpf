# M06 C-Program F110：普通常量暂存归并

<a id="c-program-constant-pool"></a>

[原组](checklist-003.md#c-program-contract) · [暂存定义](c-program-state-storage-review.md#c-program-state-storage) · [诊断消费](c-program-diagnostics-review.md#c-program-diagnostics)。只审 F110:1371–1425 的 `__checkReturn HRESULT CProgram::CompressConstants()`；F111 声明不计定义，源码无本地预处理分支。

- **准备。** 依序查看 4、8、16 量级暂存，只有非空闲项才按已计请求估算大小并经上下文普通内存申请，成功才绑定该缓冲。若中途失败，返回原状态且尚未开始遍历记录；先前已成功绑定的缓冲不作本地回滚。请求计数的生产位置是 F094:1087、1092、1097，仅回链。
- **分类委托。** 只处理静态引用的中间记录；32 位记录类别进入 4 组，64 位进入 8 组，128 位进入 16 组。无匹配分支不改记录，不作错误返回。`Store` 按值表示去重并更新传入的地址槽，已审定义不重数。本方法不复制到后端输出，也不验证记录字段或计数与分类完全一致。

本地 Reviewed **+1**，累计 **72**（F110 26、F111 46）。F110 目前余 `Compile`、四个化简及 `Assemble`；F111 输出布局/复制/地址差三个定义仍未审。正式宏、实际输入与分配器绑定、寿命及 C4 单列待证；四格 NotRun，Stage3GlobalLocked。
