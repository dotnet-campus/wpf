# M09／M13 — 接口识别与设备查询尾包

<a id="m13-interface-device-tail-evidence"></a>

唯一串行、有限原生静态审查。[原组](checklist-001.md#m13-task) · [原队列](../../plans/m09-targets/queue-001.md#L31) · [权威账](index.md#m13-local)。`a`、`b` 分别为 `src/Microsoft.DotNet.Wpf/src/WpfGfx/core/meta/metart.cpp`、`metart.h`；定义键按文件和签名行去重。

- [x] `M13a:72` `HRESULT CMetaRenderTarget::HrFindInterface(REFIID, void **)`（a71–100 ↔ b94）：输出地址为空时返回 `E_INVALIDARG`；非空时仅识别 `IID_IMILRenderTarget`、`IID_IRenderTargetInternal`，写对应 `this` 接口并返回 `S_OK`；未知 IID 返回 `E_NOINTERFACE`，本层不写输出。成功指针在此辅助层不增引用；不等同公开 QI。代表边 `desktoprt.cpp:517–539`、`metabitmaprt.cpp:171–206` 先处理派生接口，其余回落本键；`common/shared/milcom.cpp:63–102` 的 `InternalQueryInterface` 在外层单独处理 `IUnknown`，成功 `AddRef`、失败清空有效输出。外层和派生定义不计入本组，不证明所有调用路径已覆盖。
- [x] `M13a:568` `const CMILMatrix *CMetaRenderTarget::GetDeviceTransform() const`（a567–595 ↔ b131；接口 `core/common/InternalRT.h:48–50`）：断言槽数大于零，从索引 0 寻找首个启用槽。a29 本地源码将 `SUPPORT_NO_ACTIVE_TARGETS` 置 1；无启用槽时回到索引 0 寻找首个 `pInternalRT` 非空的槽，允许该槽未启用。`#else` 仅断言推进不越槽数；当前文本下不走该分支。选中目标必须非空，回退也要求至少一个非空子目标；这些是断言和结构前提，不是空集合 HRESULT／空指针回退合同。直接返回所选子目标的只读矩阵指针，本层无复制、增引用或寿命延长，不承诺跨槽变更使用。
- [x] `M13a:1437` `UINT CMetaRenderTarget::GetRealizationCacheIndex()`（a1436–1442 ↔ b215；接口 `core/common/InternalRT.h:180`）：不遍历子目标，先执行 `RIP("Currently unused.")`，控制继续时按值返回 `CMILResourceCache::InvalidToken`（`common/shared/ResourceCache.h:135` 声明为 `0xFFFFFFFF`），不是有效索引。`shared/inc/AvalonDebugP.h:498–534` 的普通非 `ANALYSIS` 分支中，`!DBG && !RETAILDEBUGLIB` 时 `RIPA` 为空，否则转 `FreRIPA`；不据此断言实际诊断行为、所有配置都会返回或方法无调用者。a1612 已审相邻键查询的是子目标虚方法，不能当成本实现的直接调用证明。
- [x] `M13b:226` `CMetaRenderTarget *CMetaRenderTarget::DynCastToMeta()`（b226 类内声明和定义同体；接口 `core/common/InternalRT.h:186`）：覆盖基类默认返回 `NULL` 的实现，直接返回当前对象 `this`，没有额外检查、写入、引用计数或所有权转移；指针为借用，不能据 `override` 推导生产槽绑定或对象寿命。基类默认实现归外组，仅作对照。

## 本地显式定义双向核对

承接[上一批物理差集](m13-drawing-dispatch.md#m13-shared-context-dispatch-evidence)：`a1–1627`、`b1–298` 的显式定义按下列集合与各实证签名框逐键对照。前 **25 键**只回链，本批差集 `a:{72,568,1437}`、`b:{226}` 各勾一次。

| 文件 | 物理显式定义键（行号） | 已勾证据键数 |
|---|---|---:|
| M13a | 35, 72, 111, 134, 156, 382, 454, 536, 568, 614, 683, 763, 844, 908, 975, 1040, 1116, 1241, 1272, 1299, 1328, 1390, 1437, 1457, 1563, 1603 | 26 |
| M13b | 103, 226, 281 | 3 |

[生命周期](m13-meta-target-lifetime.md#m13-lifetime-evidence)、[启用槽](m13-enabled-slots.md#m13-enabled-slots-evidence)、[层派发](m13-layer-dispatch.md#m13-layer-dispatch-evidence)、[3D 派发](m13-3d-dispatch.md#m13-3d-dispatch-evidence)及[绘制两批](m13-drawing-dispatch.md#m13-drawing-evidence)连同本页的签名框，与表中集合双向无缺漏、无重复。差集 **4 → 0** 仅限这两份文件的上述显式定义；配对声明、宏及隐式或生成成员、数据字段、外组支持均不进入该差集。不以此替代正式分母或配置闭包。

<a id="m13-ne07"></a>

- [ ] **M13-NE07（owner=M09／M13）**：四键 `source=SourceLocated`、`review=Reviewed`（有限原生静态），`mapping=NeedsEvidence`、`finding=NeedsEvidence`。另获授权后核候选生产对象与实际接口槽、有效宏和编译绑定；再独立验收 QI 成败与引用计数、设备矩阵回退及借用寿命、无效令牌及诊断配置、meta 类型借用和 x86／x64 ABI。`Confirmed`／`NotImplemented` 净增 0；完整方法分母仍 `Unknown / MethodInventoryIncomplete`，M13 仍 `PendingExpansion`，正式门不勾，四格 `NotRun`，`Stage3=GlobalLocked`。
