# M10／A／A03-P10 位图源裁剪

<a id="a03-p10-evidence"></a>

唯一 owner `M10-S2-A03`。按[动态续接](../../reviews/m01-av/index.md#m10-a03-p10-next)领取 [P09 登记范围](a03-p09-bitmap-transform.md#a03-p10-bitmap-source-clip-scope)：[第三窗](a03-remainder-third-window.md#a03-remainder-third-window)一键、[第四窗](a03-remainder-fourth-window.md#a03-remainder-fourth-window)三键、[第五窗](a03-remainder-fifth-window.md#a03-remainder-fifth-window)一键。[原签名账](checklist-001.md#a03-p10-bitmap-source-clip) · [M10 权威账](index.md#a03-p10-local)。原生根 `src/Microsoft.DotNet.Wpf/src/WpfGfx/`：`A03a=core/api/api_brush.cpp`、`A03b=core/api/api_brush.h`。按原物理路径、限定签名及局部条件去重；`A03b:337–343,366–369` 仅配对。五个定义均非 `DBG` 限定，不按参数配置或内部条件拆键。

<a id="a03-p10-get-sample-clip"></a>

- **`A03a:421–445` `GetSourceClipSampleSpace`**：`DBG` 在分流前以可空的世界→采样矩阵调用一致性诊断。当前是采样空间则给输出 `Set` 传空矩阵（即使调用者传了矩阵）；其他空间走传入矩阵，允许为空，没有单独断言此路必为世界空间。空矩阵直接复制四点，非空逐点变换，不求逆。该 `const void` 入口总向输出写几何，不检查裁剪开关、整源位或空输出，也不推进唯一性计数；禁用裁剪时不能把这一输出当作有效裁剪。

<a id="a03-p10-has-clip"></a>

- **`A03b:345–350` `HasSourceClip`**：直接返回 `m_fUseSourceClip`，不以几何内容或整源位推断是否启用。

<a id="a03-p10-entire-source"></a>

- **`A03b:352–356` `SourceClipIsEntireSource`**：以 `Assert(m_fUseSourceClip)` 表达先启用的前提，随后直接返回缓存的整源位；不重新计算或按开关返回假。禁用后缓存值可能保留，不能把断言视作运行时分支保护。

<a id="a03-p10-get-world-clip"></a>

- **`A03b:358–364` `GetSourceClipWorldSpace`**：先断言当前空间为世界空间（禁用时也先断言）；启用时返回内部几何的借用 `const` 指针，禁用时返回空。不复制或转换，不按整源位分流；不能把该断言当成错误空间的空返回保证。三个头内读取均不推进唯一性计数。

<a id="a03-p10-set-clip"></a>

- **`A03a:557–602` `SetSourceClipXSpace`**：仅 `DBG` 有额外空间参数及可空诊断矩阵；若该参数指定采样空间，在开关分流前按 P09 设置先行的合同作一致性诊断，重解释指针类型不变换几何。启用时写整源位并以空矩阵复制输入平行四边形（输入须有效，无空检查）；禁用时不解引用输入、不清几何或整源位。两路均写裁剪开关并推进一次唯一性计数，无同值短路；不写当前空间，正常控制流经 `RRETURN` 返回 `S_OK`，无显式失败分支。

仅作直接支持、净增 0：`core/geometry/CompactShapes.h:740–748` 与 `core/geometry/compactshapes.cpp:646–676` 核实复制及变换；`shared/inc/AvalonDebugP.h:505–535` 显示 `Assert` 受 `DBG`／`RETAILDEBUGLIB`／`ANALYSIS` 条件影响；条件参数宏见 [P09](a03-p09-bitmap-transform.md#a03-p09-evidence)。[P06 默认不裁源](a03-p06-bitmap-lifetime.md#a03-p06-ctor)、[P09 空间设置](a03-p09-bitmap-transform.md#a03-p09-set-transform)、[第四窗 DBG 辅助体](a03-remainder-fourth-window.md#a03-remainder-fourth-window)仅回链，不重审或结转。

<a id="a03-p10-ne01"></a>

## 限深候选与待证

仅沿 [P06 的 K3 位图候选边](a03-p06-bitmap-lifetime.md#a03-p06-evidence)核 `WpfGfxShape/Code/WpfGfxShape/` 下 `Abi/NativeBitmapBrushLayout.cs:6–15,30–44` 与 `Abi/NativeImmediateSolidRealization.cs:36–77`：候选含 `Clip` 四点、`HasSourceClip` 和 `EntireSource`。创建时清零分配；仅同时传入 `mapping` 与 `sourceClip` 才保存精确矩形，用 `clipMapping ?? transform` 映射四角并置 `HasSourceClip=1`；独立裁剪映射如有则另存。该切片不显式写 `EntireSource`，创建时填充不证明在位启停、缓存保留、空间断言、借用／输出或计数合同。未扩查候选消费者和槽表，不判缺实现或 ABI 等价。

五键状态为 `SourceLocated / NeedsEvidence(mapping) / Reviewed / NeedsEvidence(finding)`（有限静态）。有效配置、候选映射、生产绑定及双架构 ABI 留 [A03-NE01](a03-solid-inventory.md#a03-solid-support)，不关闭。**+0 已定位／+5 有限静态 Reviewed**（2 CPP＋3 头）；A03 **115／31 → 115／36**（未审 **84 → 79**），M10 **150／66 → 150／71**。物理分母 51 组／70 文件；完整方法分母 `Unknown / MethodInventoryIncomplete`；A03 仍 `PendingExpansion`，四格 `NotRun`，`Stage3=GlobalLocked`，正式门不动。

<a id="a03-p11-bitmap-texture-access-scope"></a>

## 后继范围（仅登记，未启动）

唯一调度见[动态索引](../../reviews/m01-av/index.md#m10-a03-p11-next)。A03-P11 位图纹理直接访问与唯一性令牌：仅登记[第五窗](a03-remainder-fifth-window.md#a03-remainder-fifth-window)三个既有未审键 `A03a:604–610` `GetUniquenessToken`、`A03b:372–375` `GetTextureNoAddRef`、`A03b:378–382` `SetTextureNoAddRef`；拟核令牌输出与不增引用的访问合同。未读后继方法体，不结转、不勾 Reviewed。
