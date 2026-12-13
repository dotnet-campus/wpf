# M10／A／A03-P09 位图空间变换

<a id="a03-p09-evidence"></a>

唯一 owner `M10-S2-A03`。按[动态续接](../../reviews/m01-av/index.md#m10-a03-p09-next)领取 [P08 登记范围](a03-p08-bitmap-source.md#a03-p09-bitmap-transform-scope)，只审[第二窗](a03-p06-bitmap-lifetime.md#a03-remainder-second-window)和[第三窗](a03-remainder-third-window.md#a03-remainder-third-window)已定位的三个 CPP 体。[原签名账](checklist-001.md#a03-p09-bitmap-transform) · [M10 权威账](index.md#a03-p09-local)。原生根 `src/Microsoft.DotNet.Wpf/src/WpfGfx/`，`A03a=core/api/api_brush.cpp`、`A03b=core/api/api_brush.h`。[第四窗](a03-remainder-fourth-window.md#a03-remainder-fourth-window) `A03b:320–324,326–329,331–333` 仅配对。以原物理路径、限定签名及局部条件计键：三体均非 `DBG` 限定定义，不按配置、分支或声明拆键。

<a id="a03-p09-set-transform"></a>

- **`A03a:313–350` `SetBitmapToXSpaceTransform`**：先存 `xSpaceDefinition`。`XSpaceIsSampleSpace` 将输入解释为 `RealizationSampling → Device`（位图 → 采样）；否则断言为 `XSpaceIsWorldSpace`，按 `RealizationSampling → BaseSampling`（位图 → 世界）复制。两路都只按选定类型复制矩阵值，不变换输入矩阵、不求逆；`XSpaceIsIrrelevant` 无专门分支，也没有空输入检查或错误返回。`DBG_COMMA_PARAM` 只在 `DBG` 展开为带逗号的可空指针参数；仅采样空间且该指针非空时保存世界 → 采样的诊断快照，否则存单位矩阵。非 `DBG` 无此参数及快照分支。正常控制流每次推进一次唯一性计数，无同值短路。

<a id="a03-p09-get-sample-transform"></a>

- **`A03a:361–384` `GetBitmapToSampleSpaceTransform`**：`DBG` 在空间分流前先调用 `DBGAssertWorldToSampleSpaceHasNotChanged(&matWorldToSampleSpace)`；仅回链第四窗，不展开辅助体。已存采样空间时直接复制矩阵到输出，不用世界 → 采样矩阵做乘法。否则断言为世界空间，并写出 **位图 → 世界 × 世界 → 采样**，即先位图到世界，再到采样；两输入的顺序不反转，不求逆。输出为 `RealizationSampling → Device`，不推进唯一性计数。

<a id="a03-p09-get-world-transform"></a>

- **`A03a:400–409` `GetBitmapToWorldSpaceTransform`**：调用前提是已存世界空间；体内仅 `DBG` 直接断言该前提，随后按值复制到 `RealizationSampling → BaseSampling` 输出。不组合、不求逆，也不会把已存采样矩阵转回世界；非 `DBG` 不走此显式断言，不能依赖它拒绝错误空间。该 `const` 方法不推进唯一性计数。三体均为 `void`，诊断动作不等于 HRESULT 失败路径。

直接支持仅作出处回链，净增 0：`A03b:219–224` 空间枚举、`shared/inc/AvalonDebugP.h:809–817` 条件参数、`core/common/matrix.h:193–200,338–343` 类型化乘法与 `ReinterpretBase`、`core/common/BaseMatrix.cpp:566–572` 的 `m1 * m2`、`core/common/MultiOutSpaceMatrix.h:52–59,72–95` 的类型转换／`DBG_ANALYSIS` 空间标记；[P06 默认世界空间](a03-p06-bitmap-lifetime.md#a03-p06-ctor)、[A02 唯一性计数](a02-p07-gradient-properties.md#默认值来源与共享边仅回链不重审或计数)及[第四窗 DBG 辅助体定位](a03-remainder-fourth-window.md#a03-remainder-fourth-window)不结转。

<a id="a03-p09-ne01"></a>

## 限深候选与待证

只核 [P06 已登记 K3 位图候选边](a03-p06-bitmap-lifetime.md#a03-p06-evidence)，相对 `WpfGfxShape/Code/WpfGfxShape/`：`Abi/NativeBitmapBrushLayout.cs:6–13` 有次基类相对布局中的 `uint Space` 和 `Matrix4x4 Mapping`；`Abi/NativeImmediateSolidRealization.cs:36–56` 在清零分配后给 `Mapping` 和 `ExactMapping` 设单位值或创建时的输入值：传入变换时复制缩放、交叉项和平移到 `Mapping`，`ExactMapping` 保留输入。该切片没有显式写 `Space`；零值不足以证明与原枚举或原默认世界空间对应。创建时字段填充未绑定在位设置、空间分流、诊断快照与计数推进，也未绑定两个 getter 的复制、乘法顺序或错误空间前提。未扩读候选消费者、槽表、裁剪或其他候选根，不据此判缺实现或 ABI 等价。

三键为 `SourceLocated / NeedsEvidence(mapping) / Reviewed / NeedsEvidence(finding)`（有限静态）。有效配置、候选映射、生产绑定及双架构 ABI 留原 [A03-NE01](a03-solid-inventory.md#a03-solid-support)，不关闭。**+0 已定位／+3 有限静态 Reviewed**（3 CPP）；A03 **115／28 → 115／31**（已定位未审 **87 → 84**），M10 **150／63 → 150／66**。物理分母 51 组／70 文件，完整方法分母 `Unknown / MethodInventoryIncomplete`；A03 仍 `PendingExpansion`，正式门不动，四格 `NotRun`，`Stage3=GlobalLocked`。

<a id="a03-p10-bitmap-source-clip-scope"></a>

## 后继范围（仅登记，未启动）

唯一调度见[动态索引](../../reviews/m01-av/index.md#m10-a03-p10-next)。A03-P10 位图源裁剪，仅登记五个已定位未审键：[第三窗](a03-remainder-third-window.md#a03-remainder-third-window) `A03a:421–445` `GetSourceClipSampleSpace`，[第四窗](a03-remainder-fourth-window.md#a03-remainder-fourth-window) `A03b:345–350` `HasSourceClip`、`:352–356` `SourceClipIsEntireSource`、`:358–364` `GetSourceClipWorldSpace`，[第五窗](a03-remainder-fifth-window.md#a03-remainder-fifth-window) `A03a:557–602` `SetSourceClipXSpace`。配对限 `A03b:337–343,366–369`，拟核开关、整源标记、输出空间及条件分支；只回链 P09 与 DBG 辅助体，不扩大到其他方法或组。本轮不读后继方法体、不计键、不勾 Reviewed。
