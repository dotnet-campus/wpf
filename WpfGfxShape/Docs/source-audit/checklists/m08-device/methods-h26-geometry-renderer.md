# M08 H26：三维几何流渲染器

<a id="h26-renderer-review"></a>

[H26 组框](checklist-001.md#h26-geometry-stream-buffer) · [原文件键](../../inventory/m08-device/files-001.md#L43) · [G→L→A](../../plans/m08-device/dependencies.md#每组通用风险前置键)。H26／P／C5；`a` 为 `hw3dgeometrystreambuffer.cpp`，`b` 为 `Hw3DGeometryStreamBuffer.h`。仅记录普通图形职责的原生静态证据；下列键是定义位置，不是新增文件或正式覆盖分母。

<a id="h26-renderer-nonindexed"></a>

## 首条完整链：非索引三角列表

入口／布局批（4 键）：

| 定义键与完整体 | 签名定位 | 普通职责证据 |
|---|---|---|
| H26a:713（至 725），b292–295 | `CHw3DGeometryRenderer(CMILLightData*, CD3DDeviceLevel1*)` | 保存灯光和无引用设备指针，四个输入流初置空、输入计数置 0；进度由随后 `SetArrays` 初始化。 |
| H26a:740（至 765），b370–377 | `void SetArrays(const vector3*, const TDiffuseOrNormal*, const vector2*, UINT, const UINT*, UINT)` | 记录借用的位置、可选颜色/法线、纹理坐标和索引流及计数，清零已处理索引；断言不视作生产校验。 |
| H26b:306–312 | `DWORD GetVertexStride() const` | 位置、模板分量与纹理坐标大小之和，与填充和单流绑定共用。 |
| H26b:367–368 | `UINT RemainingIndices() const` | 输入总数减去已处理计数；随分批职责记账，不单派。 |

填充／提交批（4 键）：

| 定义键与完整体 | 签名定位 | 普通职责证据 |
|---|---|---|
| H26a:893（至 974），b395–400 | `HRESULT PrepareNonIndexed(UINT*, UINT*, bool*, CHwD3DVertexBuffer*)` | 取下一可用顶点量并按剩余量收窄；在收窄分支中剩余为零则通知结束。锁定输出区、按索引次序填充、按三角形给出图元数并推进进度；清理处若仍锁定则解锁，已有失败优先。 |
| H26a:1081（至 1157），b361–365 | `void CopyIndexOrderedVerticesIntoBuffer(void*, UINT, UINT)` | 有索引流时按索引展开，无索引流时用顺序位置。以步幅将位置、可选颜色/法线（缺省时用调用提供的默认分量）、UV 写入同一顶点流。 |
| H26a:1170（至 1207），b379–384 | `HRESULT SendDeviceState(bool, CD3DDeviceLevel1*, const CHwD3DVertexBuffer*, const CHwD3DIndexBuffer*)` | 组合 XYZ、模板 traits 与 TEX1 的 FVF，绑定单顶点流及步幅；仅索引路径绑定索引缓冲。各设备调用有显式错误出口。 |
| H26a:1220（至 1371），b298–304 | `HRESULT Render(const CMILMesh3D*, const TDiffuseOrNormal*, size_t, const TDiffuseOrNormal&, CD3DDeviceLevel1*)` | 取得设备缓冲和网格流；无索引或顶点量超最大容量时选择非索引，前者以顶点数作为逻辑索引数。保存默认分量、接入输入流，先送设备状态，再循环准备并提交 `DrawTriangleList`；准备给出无需绘制时不读该批绘制出参。原体也定位到索引分支，入口键不重复。 |

链闭合到 `DrawTriangleList` 调用边，并有实际顶点写入、解锁和设备绑定，不只是查询。缓冲容量、锁／解锁和设备 getter 仅回链，不开下游新审。仅凭源码不认证调用者的输入寿命、计数/字节合同、宏的生产绑定、真实驱动状态或绘制结果；`DBG` 绘制计数不作额外定义。

<a id="h26-renderer-remainder"></a>

## 余量：索引填充与提交、几何生成器合同

索引填充批（2 键），承接已审入口和状态两键：

| 定义键与完整体 | 签名定位 | 普通职责证据 |
|---|---|---|
| H26a:779（至 880），b386–393 | `HRESULT PrepareIndexed(UINT*, UINT*, UINT*, bool*, CHwD3DVertexBuffer*, CHwD3DIndexBuffer*)` | 首批锁顶点缓冲并写全顶点流，给出顶点起点；后续批复用。每批按 WORD 区段容量及剩余量交给既有索引复制，更新进度及图元数；顶点清理处按已锁状态解锁，已有失败优先。`Render` 仅在该批需绘制时以顶点基址、网格顶点数、索引起点和图元数提交 `DrawIndexedTriangleList`。 |
| H26a:991（至 1058），b356–359 | `void CopyVerticesIntoBuffer(void*, UINT)` | 按输入顶点顺序将位置、颜色/法线和 UV 交错写入锁区；可选流缺省时复用保存的默认分量。 |

生成器批（4 键）：

| 定义键与完整体 | 签名定位 | 普通职责证据 |
|---|---|---|
| H26a:1384（至 1389），b328–330 | `void GetPerVertexDataType(MilVertexFormat&) const` | 报告完整生成的 XYZ、模板分量和 UV1；a34–55 的 traits 对应 `vector3` 法线与 `DWORD` 漫反射色，并与设备侧 FVF 配对。 |
| H26a:1403（至 1410），b343–345 | `HRESULT SendGeometry(IGeometrySink*)` | 不向 sink 发送图元，返回 `S_OK`；实际网格提交走 `Render`。 |
| H26a:1423（至 1430），b347–349 | `HRESULT SendGeometryModifiers(CHwPipelineBuilder*)` | 实际函数体不添加几何修改，直接返回 `S_OK`；不把标题注释中的混合操作当成实际行为。 |
| H26a:1443（至 1463），b351–353 | `HRESULT SendLighting(CHwPipelineBuilder*)` | 从灯光数据创建色源并交给 builder 的 `Add_Lighting`；共同清理释放局部色源引用，builder 的持有合同不在本包。 |

**去重与界限。** 以 a713–1467、b286–417 中类自有显式定义为差集：首链 8、余量 6，合计 14（a12、b2），已定位普通显式余键为零。a1466–1467 是 `DWORD`／`vector3` 显式实例化语句，a34–55 是 traits 支持，配对声明、隐式成员、既有 H26 28 键（含 H26a:657）、下游调用边及 H58 调用旁证均不重计。生成器两个空操作是已实现的成功返回合同，不是 `NotImplemented`。正式生产配置、两架构实际实例化与链接、输入及引用寿命、错误宏与设备归还/提交观察、候选映射和验收留待证。

[一次结转](index.md#h26-renderer-local) · [下一实际簇（仅登记）](../../reviews/m01-av/index.md#m08-h58-mesh-shader-next)。

<a id="h26-static-closure"></a>

## H26 整组静态覆盖矩阵

| 本地范围 | 对账与支持 |
| --- | --- |
| a/b 普通定义 | [原组签名总账](checklist-001.md#h26-task)管容量、资源创建/释放、顶点与索引锁及复制，再接上文 renderer 与几何/照明；累计 a30/b12，已审窗口不重叠。 |
| b162–167、237–242 | 两条 `PERFMETER` 条件虚方法 `GetPerfMeterTag() const` 分别返回 `D3DResource_VertexBuffer` 与 `D3DResource_IndexBuffer`；只读计量标签，不记录锁状态，作为支持单列。引用/分配宏及配对声明留原物理键。 |
| a34–55、1230/1334/1363、1466–1467 | `vector3` 特化配法线 D3DFVF/MILVF，`DWORD` 配漫反射；两显式 renderer 实例共享源码正文。DBG 计数从零开始，仅成功完成对应绘制调用后增量，不修改退出 HRESULT；不产生独立条件定义。 |

两原文件源码差集为空；42 个既有普通键不重计，计量与实例不按有效产物计数。布局 ABI、实际锁/提交绑定、候选与运行仍待证。
