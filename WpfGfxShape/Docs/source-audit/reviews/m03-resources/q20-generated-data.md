# M03/S/Q20 · F038 生成布局组账

[物理](../../inventory/m03-resources/files-001.md#L49) ↔ [原队列](../../plans/m03-resources/queue-001.md#L30) ↔ [任务](../../checklists/m03-resources/checklist-001.md#q20-expansion)。`core/resources/data_generated.h:1–618` 全读。沿用[既有类型盘点](../../inventory/module-class-scale.md#m03-resources)的 55 个互异 `CMil…_Data`，不重写名单、不另计手写类。

- [x] S01/F038 · 纯声明布局。23–616 为具名 struct，体内仅数据字段：标量/枚举/嵌入值、资源或动画指针、元素数与指针数组、字节数与数据指针；无显式构析、一般方法、自由函数、宏实例、模板、匿名类型或条件定义。1–22/617–618 为头、`#pragma once` 和 C4995 诊断作用域（push/disable/pop）。本文件独立方法 0；不推断隐式成员或消费方生成代码为零。
- 生成来源 `codegen/mcg/generators/DuceResource.cs:231–256` 打开目标并描述前置声明以断循环；`core/resources/resources.h:58` 消费。数据结构不是 `MILCMD` 本身。以 F038:538–544 为实证：Q19/F037:59 嵌入 DashStyle 数据；Q51/F097:6826–6938 写值、建依赖/复制数组及释放，Q19/F036:53–67 读偏移及字节数/数据。不能从 `_Data` 指针字段推定所有权；其他指针/计数/矩阵布局的具体消费按拥有者回挂。
- **局部静态闭环**：一个独立 generated 支持批，55 个类型的本地声明形状已读，不计作 55 个执行类批；没有 methodId 新增。实际生成输入/生产包含与架构布局、各资源字段 producer→consumer 和候选映射仍待证；未声称 ABI、等价或缺实现。正式门未勾，四格 NotRun，Stage3GlobalLocked。
