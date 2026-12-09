# M08 H57 普通变换状态与 2D／3D 提交

<a id="transform-state-review"></a>

[唯一串行入口](../../reviews/m01-av/index.md#m08-transform-state-next) · [H57 组任务](checklist-003.md#h57-task) · [H57a／H57b](../../inventory/m08-device/files-002.md#L38-L39) · [权威账](index.md#transform-state-local)。限合法状态键、有效矩阵和常量窗口的普通图形合同；止于变换状态。

## 逐键证据

键为物理文件＋`CHwRenderStateManager` 限定名＋参数类型及 `const` 限定。下列为完整原定义；声明不计。H02 B10／B11 已把相关 H57 位置作为跨组边证，常量批亦只回链 2D 使用端，均未结转这些键；与[绑定批](methods-shader-binding-state.md#shader-binding-state-review)、[常量批](methods-shader-constant-state.md#shader-constant-state-review)逐键无交集。

| 原定义签名 | 文件与范围 | 静态合同 |
| --- | --- | --- |
| `HRESULT GetTransform(D3DTRANSFORMSTATETYPE, CMILMatrix *) const` | [H57a 278–310](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/HwRenderStateManager.cpp#L278-L310) | `<256` 按状态编号读非 World 表，否则按只支持 `D3DTS_WORLD` 的断言约定读独立槽 0；只读本地缓存，未知返回 `E_FAIL` 且不写输出，不读设备。 |
| `HRESULT SetTransform(D3DTRANSFORMSTATETYPE, const D3DMATRIX *)` | [H57a 1355–1381](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/HwRenderStateManager.cpp#L1355-L1381) | 构造 `CBaseMatrix` 后按同一分界转发，World 分支保留同一断言，传播下层失败；断言不是额外的 HRESULT 分支。 |
| `HRESULT SetWorldTransform(const CBaseMatrix *)` | [H57b 462–483](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/HwRenderStateManager.h#L462-L483) | 槽 0 已知且同值即跳过；实际写成功才清两种 2D 已用标记；失败短路，不到清标记语句。 |
| `HRESULT SetNonWorldTransform(D3DTRANSFORMSTATETYPE, const CBaseMatrix *)` | [H57b 435–460](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/HwRenderStateManager.h#L435-L460) | 断言 `<256`，依状态槽判重；与 World 相同，仅实际写成功才清两种 2D 标记。 |
| `HRESULT ForceSetWorldTransform(const CBaseMatrix *)` | [H57a 613–633](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/HwRenderStateManager.cpp#L613-L633) | 直接提交 `D3DTS_WORLD`；共同出口按 HRESULT 更新槽 0，本体不改 2D 标记。 |
| `HRESULT ForceSetNonWorldTransform(D3DTRANSFORMSTATETYPE, const CBaseMatrix *)` | [H57a 643–664](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/HwRenderStateManager.cpp#L643-L664) | 直接提交指定非 World 状态；共同出口按 HRESULT 更新对应槽，本体不改 2D 标记。 |
| `HRESULT Define2DTransforms(const CMatrix<CoordinateSpace::DeviceHPC, CoordinateSpace::D3DHomogeneousClipIPC> *)` | [H57a 1097–1112](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/HwRenderStateManager.cpp#L1097-L1112) | 复制 2D 投影，清两种 2D 标记，VS 起点重置为 `0xffffffff`；不调设备，返回 `S_OK`。 |
| `HRESULT Set2DTransformForFixedFunction()` | [H57a 1123–1149](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/HwRenderStateManager.cpp#L1123-L1149) | 固定功能标记已置即跳过；否则依次强写 World 单位矩阵、View 单位矩阵、已定义的 2D 投影。首个失败停止，标记仅三项全成功才置位，已成功项不回滚；不改 VS 标记。 |
| `HRESULT Set2DTransformForVertexShader(UINT)` | [H57a 1159–1218](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/HwRenderStateManager.cpp#L1159-L1218) | VS 标记已置且起点相同即跳过；否则读取当前投影缓存并转置，强写四槽；DBG 才先读 World／View 并断言为单位矩阵。读或写失败不登记新起点、不改变原 VS 标记；成功才记起点并置位。 |
| `HRESULT Set3DTransformForVertexShader(UINT)` | [H57a 1228–1310](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/HwRenderStateManager.cpp#L1228-L1310) | 先读 World、View，再从起点提交 `(World × View)` 的转置；之后才读 Projection，提交 `(World × View × Projection)` 的转置；最后提交 WorldView 伴随矩阵按 3D 行列式符号调整后的法线矩阵（不再转置）。每段四槽，起点依次为 `s`、`s+4`、`s+8`。任一步失败即返回，不回滚先前提交。 |

## 状态切换与失败边界

- **缓存与设备分开。** 复用 [H02 B11](checklist-001.md#h02-b11) 的 World→View→Projection 顺序与缓存证据：强写成功记录新值为已知；失败只清对应项的已知位，不覆盖旧值。之后同值也不能命中；[H67 `GetState`](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/HwStateTable.h#L304-L333) 对未知项不交付旧值。普通写失败与 2D 标记保持原值是不同层次的结果，不据标记推定实际设备状态。
- **2D 来源。** [H02 B10/M003](checklist-001.md#h02-b10) 由视口更新表面到裁剪矩阵，先登记 2D 投影，再提交固定功能三项；失败保留已登记矩阵，只停止后续提交。VS 2D 读取的是当前 Projection 槽，而非直接读取定义矩阵；固定功能路径的三项写入也不是 VS 常量提交。
- **3D 覆盖 VS 2D。** 复用[常量批](methods-shader-constant-state.md#shader-constant-state-review)：3D 每段经普通 `SetVertexShaderConstantF`，与已记 2D 四槽重叠即在判重及设备写前清 VS 标记，即使随后的常量判重命中或写失败；未碰到的段不执行。强写助手本体只按结果更新请求槽，不替 VS 2D 提交端清标记。因此改起点的 VS 2D 提交失败时，旧起点和原标记保留，失败请求的常量槽变未知；不据此推断设备回退。固定功能与 VS 两种 2D 标记分别处理，不把它们当同一个模式开关。
- **直接调用边只回链。** [H02 B11/M001](checklist-001.md#h02-b11) 的 3D 入口按既有次序写 World、View 和复合 Projection；前一步失败不会继续。可见 [管线状态入口](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/HwShaderPipeline.cpp#L83-L110) 按 `f2D` 以起点 0 选择 VS 2D／3D，变换失败不继续绑定 VS／PS 或恢复默认纹理坐标索引；不展开管线调度。H02 B10／B11／B16、H67、数学助手、构造初始化、包装转发及既有绑定／常量键均净增 0。

## 停止点

本批仅可结转静态定义 **10**：H57a **8**、H57b **2**，不补造 methodId。矩阵后端及实际设备行为、生产绑定、候选映射、运行验收和完整方法分母仍待证；不认定候选等价或实际设备在失败后保留何值。H57 保持 `PendingExpansion`，正式分母 `Unknown / MethodInventoryIncomplete`，四格 `NotRun`，`Stage3=GlobalLocked`。
