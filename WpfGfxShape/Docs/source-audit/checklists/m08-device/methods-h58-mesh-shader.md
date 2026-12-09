# M08 H58：CHwShader 三维网格着色与回退

<a id="h58-mesh-shader-review"></a>

[组框](checklist-003.md#h58-task) · [文件键](../../inventory/m08-device/files-002.md#L40) · [H58／S／C6](../../plans/m08-device/queue-001.md#L58)。原生 `core/hw/hwshader.cpp`（a:1–418）与 `hwshader.h`（b:1–171）均已核；下列是整类六个普通显式定义的静态证据，定义位置不是新 methodId 或正式分母。

- [x] H58a:35 `CHwShader::CHwShader(CD3DDeviceLevel1*)`（a35–42／b122–124）。保存设备指针，本体未取得引用；遍数置零。设备寿命及派生类何时建立有效遍数不由此构造器保证。
- [x] H58a:56 `HRESULT CHwShader::DrawMesh3D(CD3DDeviceLevel1*, CHwSurfaceRenderTarget*, CMILMesh3D*, const CMilRectL&, CContextState*, bool)`（a55–113／b65–72）。`Begin` 成功后才选路；H51a:809 要求 VS、PS 均至少 2.0。能力不足直接走固定功能，着色器路径返回任一失败 HRESULT 也改走固定功能；后者从首遍开始并决定绘制结果，本层不撤销此前提交。只有成功 Begin 才 Finish 一次；绘制失败优先，否则以 Finish 的 HRESULT 为准。Finish 本身失败不触发回退。
- [x] H58a:125 `HRESULT CHwShader::ShaderDrawMesh3D(CD3DDeviceLevel1*, const CMILMesh3D*, CContextState*)`（a124–186／b109–113）。局部 3D shader 管线借用法线流（指针及字节数，不复制），进循环前设置照明遍类型。每遍创建 `vector3` renderer，依序 SetupPassVirtual、Execute、Render；Execute 是该 3D 管线的状态发送及色源实现化边，Render 才提交网格。传入 `(1,0,0)` 作为默认法线，源码注释说明未指定法线由网格生成，不把默认值记作生产观测。任一步失败退出；成功每遍释放昂贵资源，公共出口再清理。
- [x] H58a:199 `HRESULT CHwShader::FixedFunctionDrawMesh3D(CD3DDeviceLevel1*, CMILMesh3D*, CContextState*)`（a198–291／b115–119）。先给网格传 World、View、LightData 请求预计算照明。Diffuse、Specular 借用对应颜色流；Emissive 使用转换为零 Alpha D3D 颜色的材质值并落入空流分支；其他值为空流、默认白色。逐遍 `DWORD` renderer：SetupPassVirtual、Execute、Render。这里的 H26 生成器 SendGeometry 返回 S_OK 而不送图元，不把 Execute 认作这条网格的实际提交。逐遍成功释放、公共出口清理，预计算或遍内失败直接走出口。
- [x] H58a:305 `HRESULT CHwShader::DrawHwVertexBuffer(CD3DDeviceLevel1*, CHwSurfaceRenderTarget*, IGeometryGenerator*, CBufferDispenser*, const CMilRectL&, BOOL, bool)`（a304–401／b74–82）。不使用 3D 变换时先设置 2D 固定功能变换；Begin 成功后依生成器输出布局与 AA 位置建 builder，定稿映射并填充。`WGXHR_EMPTYFILL` 是成功码，直接走清理，不提交，最终可被 Finish 结果替换。正常结束构建并发送顶点格式，逐遍以空生成器／管线参数 Setup，再用成员设备绘制；失败或正常退出均删除 builder，成功 Begin 才 Finish，既有失败优先。本体不对返回的顶点缓冲另作删除。
- [x] H58a:413 `UINT CHwShader::GetNumPasses() const`（a412–416／b94）。仅将存储的 int 转成 UINT；返回值范围标注不是运行时校验，生产遍数由派生实现另证。

**支持与去重。** b31–49 是遍数／照明标记载体；本类构造与读取只消费遍数字段，不从声明推断照明标记已接线。b92 `ValidTechniqueFound` 在本文件对仅声明（原生 core/hw 限定定义搜索无命中）；b84–89、137–161 的纯虚接口只有声明，网格入口消费 Begin／Finish／SetupPassVirtual／照明选择，顶点缓冲路径另消费 builder 工厂。a21–24 是聚合头及计量声明，宏展开及生产配置不计。H51 管线执行／资源释放（`hwpipeline.cpp` 84–173、808–826、836–852）及 [H26](methods-h26-geometry-renderer.md#h26-renderer-review) 是旁证；不重计调用、配对声明、隐式成员、派生类或宏。H51 释放色源并清空条目，删除尚存 builder，清空借用生成器／缓冲指针；不等于清空设备所有状态。

**候选边界及待证。** `Direct3D9SurfaceRenderTarget.cs` 1408–1431 将派生 shader 的 Begin／能力／两路 Draw／Finish 交给 `Direct3D9MeshShaderRenderer.Render`（`Direct3D9GeometryRenderer.cs` 591–636），HRESULT 选路及收尾可静态对照；候选能力谓词还要求 shader 数据与设备存在。`Direct3D9FixedFunctionMeshShader.cs` 305–327、368–398 接到候选两路逐遍实现（`Direct3D9GeometryRenderer.cs` 638–869）；候选通过回调取得每遍管线，检查空值，执行并释放，不据此认定与原生单个局部管线复用等价。候选显式拒绝零遍、固定功能实现限制照明枚举；派生路径实际输入与正成功码可见性仍待证。按 `DrawHwVertexBuffer`、`GetNumPasses` 及上述 renderer／factory 调用边在 `WpfGfxShape/Code/WpfGfxShape` 有限定位：遍数有 `PassCount` 数据边而无直接 getter 同名映射；独立 builder 顶点缓冲路径未定位，下一取证是沿候选顶点缓冲 builder→几何生成器→多遍 Draw 边比较，不判缺实现。原生生产绑定、候选生产入口、每遍资源归属、失败回退后提交及实际验收均未验证；不增加 Confirmed／NotImplemented。

[一次结转](index.md#h58-mesh-shader-local) · [唯一续接](../../reviews/m01-av/index.md#m08-h43-mesh-pass-next)。
