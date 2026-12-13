# M06 P-shader：F062/F124 全组支持与差集

<a id="p-shader-reconciliation"></a>

[原组](checklist-004.md#p-shader-task) · [原队列](../../plans/m06-effects/queue-002.md#L39) · [C3](../../plans/m06-effects/mapping.md#L14)。本地定义 **17/17**：F062:M001 及 F124:M001–M016，无未展开定义。只对账，不新计方法。

| 职责 | 已结转的定义 |
|---|---|
| [对象](p-shader-lifetime-review.md#p-shader-lifetime) | F062:M001、F124:M002–M007（7） |
| [图形数据](p-shader-data-review.md#p-shader-data) | F124:M008–M010（3） |
| [诊断与宏](p-shader-dbg-review.md#p-shader-dbg) | F124:M001（1） |
| [自由辅助](p-shader-helpers-review.md#p-shader-helpers) | F124:M011–M012（2） |
| [预取及编译会话](p-shader-orchestration-review.md#p-shader-orchestration) | F124:M014、M016（2） |
| [分派](p-shader-dispatch-review.md#p-shader-dispatch) | F124:M013、M015（2） |

**支持。** F124:14 → F123，目标与项目项仅回 [P-build/P-pch](checklist-004.md#p-pch-task)；F062 不作 `ClCompile` 重计。F062:14–26 只有 `#pragma once`、状态别名及外部类型前置声明；F062 类内声明与源定义配对，只有弱指针访问器定义在头中，不计隐式构造、复制操作或销毁两局部结构的隐式行为。F124:33–58 的纹理/指令变量是采样参数、四通道寄存器和编译状态载体；外围调试条件和宏已由诊断职责覆盖，实际求值未证。翻译、设备状态、寄存器和平台释放分别回原 owner，F062 不复制到其他组。

**候选直接交点。** `Core/PixelShaderGeneration.cs:28–53` 的 `AddRef`/`Release` 及 `GetSoftwareProgram` 使用托管对象缓存，非内存级失败可通知及重试，归零清理拥有的硬件对象；不是发布/释放原生函数指针。`Core/GeneratedSoftwareShaderEffect.cs:23–65` 的 `Capture` 读取软件程序并单独捕获常量、采样资料及刷子，不能替代逐记录与布局合同。入口验证差异回 [P-trans](p-trans-review.md#p-trans-review)。

**正式差集。** 本地定义及支持未展开差集均为零；有效导入及跨目标绑定、消费者持有/释放配对、逐操作与采样数值对照、目标产物和实际执行仍待证。C3=NeedsEvidence；本页不新增 Confirmed/NotImplemented，不勾正式门。四格 NotRun，Stage3GlobalLocked。
