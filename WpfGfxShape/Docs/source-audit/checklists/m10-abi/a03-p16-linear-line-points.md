# M10／A／A03-P16 线性渐变端点写入

<a id="a03-p16-evidence"></a>

唯一 owner `M10-S2-A03`。按[动态续接](../../reviews/m01-av/index.md#m10-a03-p16-next)领取 [P15 登记范围](a03-p15-linear-lifetime.md#a03-p16-linear-line-points-scope)，仅审[第七窗](a03-remainder-seventh-window.md#a03-remainder-seventh-window)一个既有键。[原签名账](checklist-001.md#a03-p16-linear-line-points) · [M10 权威账](index.md#a03-p16-local)。原生根 `src/Microsoft.DotNet.Wpf/src/WpfGfx/`：`A03a=core/api/api_brush.cpp`、`A03b=core/api/api_brush.h`。按原物理路径、限定签名及局部条件去重；`A03b:132–135` 仅配对。

<a id="a03-p16-set-line-points"></a>

- **`A03a:761–776` `void CMILBrushLinearGradient::SetLinePoints(__in_ecount(1) const MilPoint2F *pptBeginPoint, __in_ecount(1) const MilPoint2F *pptEndPoint)`**：无局部预处理条件或运行分支。先解引用起点 `S` 和终点 `E`，形成局部方向点 `(S.X-(E.Y-S.Y), S.Y+(E.X-S.X))`；即在实数几何意义上把起终点差旋转四分之一圈并平移回起点，不做归一化或空间变换。然后才限定调用 `CMILBrushGradient::SetEndPoints`，按起点、终点、方向点传入两个原指针及局部点地址。[A02-P08 已审合同](a02-p08-gradient-endpoints-tiling.md#a02-p08-evidence)表明被调体依序按值写三个成员、不保留指针、不更新 token；本包不重计该键。本体无可见空指针、重合点或非有限坐标检查，也无失败返回；起终点相同时没有另选方向的分支。

<a id="a03-p16-ne01"></a>

## 候选边界与待证

未扩读调用者或候选；不以方向公式相似证明候选等价，不判缺实现。有效配置、生产绑定、候选映射和双架构 ABI 留原 [A03-NE01](a03-solid-inventory.md#a03-solid-support)。

该键为 `SourceLocated / NeedsEvidence(mapping) / Reviewed / NeedsEvidence(finding)`（有限静态）。**+0 已定位／+1 有限静态 Reviewed**（1 CPP）；A03 **115／49 → 115／50**（未审 **66 → 65**），M10 **150／84 → 150／85**。物理分母 51 组／70 文件，完整方法分母 `Unknown / MethodInventoryIncomplete`；A03 仍 `PendingExpansion`，正式门不动，四格 `NotRun`，`Stage3=GlobalLocked`。

<a id="a03-p17-linear-interface-scope"></a>

## 后继范围（仅登记，未启动）

唯一调度见[动态索引](../../reviews/m01-av/index.md#m10-a03-p17-next)。A03-P17 线性渐变接口查找，仅登记[第七窗](a03-remainder-seventh-window.md#a03-remainder-seventh-window)既有未审键 `A03a:786–806` `CMILBrushLinearGradient::HrFindInterface`；`A03b:122` 只配对其中的宏声明，三个 COM 转发体不纳入。拟核 IID 分支、输出和引用责任；本包未读后继体、不结转、不勾 Reviewed。
