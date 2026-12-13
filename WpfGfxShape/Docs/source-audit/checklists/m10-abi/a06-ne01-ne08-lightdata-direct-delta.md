# A06 NE01–NE08 — 光照聚合直接静态余差

Owner `M10-S2-A06` · [原组](checklist-001.md#a06-task) · [八簇往返](module-verification-a03-a11.md#a06-verification)。不重审函数体，不跨入设备后端或重新枚举 K4。原生短路径相对于 `src/Microsoft.DotNet.Wpf/src/WpfGfx/core`。

**全集证明。** [P01–P12 → P21](a06-p21-reconciliation.md#evidence) 从原定位逐键对到 P13–P19，26 源＋9 头，反向差及重复均为 0；P08/P09 跨窗续体不另计。[静态收口](a06-lightdata-static-closure.md#a06-disposition)另有 `A06b:33@222–227` 六个不相交键，P20 是共享支持而非第二套定义。与[权威账](index.md#a06-closeout)合为两文件 41／41，双向差集及重复均 0；不据此确定有效配置下的模块分母。

| 处置的直接余边 | 源证及保留边界 |
|---|---|
| NE01：候选 pass 接线的静态边界 | `WpfGfxShape/Code/WpfGfxShape/Core/Direct3D9FixedFunctionMeshShader.cs:43–75,388` 由 draw-data 构造接收可空 lighting source 与 pass setter，属性把 setter 转至 `Direct3D9GeometryRenderer.cs:683–690` 的调用。该生产根精确类型名只命中定义和本文件三处形参，未见显式具名构造调用；不排除目标类型推断构造。接 [P13](a06-p13-shader-pass.md#a06-ne01) 的上传、读回与混合，不把转发当实际绑定。 |
| NE02／06：CPU 输入与空间接入 | `api/api_mesh3d.cpp:297–344,386–440`：顶点存在且至少开一路才入缓存计算；失效时按已启用分支准备输出数组。可逆模型空间分支供原顶点和法线，设逆矩阵相机位置；另一支以相机原点、伴随转置及手性修正后的归一法线计算。逐顶点禁用槽传 NULL。`TransformType_Copy` 是灯变换模式，不是 A06 聚合 Copy；保留退化法线、候选委托及写入条件待证。 |
| NE03／07：材质 → 缓存 | `resources/modelrenderwalker.cpp:244–304` 按首材质设开关、初色及反面法线并失效网格缓存（Cleanup 恢复 CullMode）；`diffusematerial.cpp:76–94`、`specularmaterial.cpp:78–104` 将后续两 setter 结果用 `&=` 合并，非短路，任一不匹配即失效。接 [P19](a06-p19-rgb-helpers.md#a06-ne07) 原比较与累加，不从原辅助函数名推出候选数值等价。 |
| NE04／05／08：采集、借用与分配界线 | `uce/drawingcontext.cpp:5766–5808` 计算裁面与否均将同一内嵌对象地址传出。`uce/Prerender3DContext.cpp:71–110,151–165` 存指针供遍历并转给栈上 walker；Compute 清变换栈不回滚聚合，析构仅删除 iterator。`resources/prerenderwalker.cpp:75–101` 借指针进 Walk；同名头 :44–62 四个 void AddLight 透传，不增加 HRESULT 传播。与 P17 的默认 Reset、P20 的分配支持分开：内嵌地址不选择类分配重载，未把本链当成 Copy 调用、堆配对或候选所有权证明。 |

**净减 4 束有界静态余边，8 簇均保留，方法 +0／+0。** 实际回调和对象绑定、失败／部分写入、借用期限与数值边界仍待证；有效双架构/DBG/PCH、计量堆与布局须取有效产物，行为观察须另授权。四格 `NotRun`，`Stage3=GlobalLocked`。
