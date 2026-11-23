# M08 文件级候选入口

[索引](index.md) · [队列001](queue-001.md) · [队列002](queue-002.md)
C=`WpfGfxShape/Code/WpfGfxShape/`；下列路径相对C，除C8外均在Core/。
本轮仅在C按文件名Direct3D9实际递归定位（maxResults=150，无截断提示），未读取候选方法体。
因此仅文件级邻近入口，不是完整类型/签名定位；全部mapping=NeedsEvidence、NotReviewed、GateClosed，x86/x64=NotRun。
无候选完整方法映射，不判断Equivalent、Passed或NotImplemented；不存在同名结果也不能断言缺实现。

| 键 | 实际存在的候选文件入口 | 合同切片与缺口 |
|---|---|---|
| C0 | Direct3D9Factory.cs、Direct3D9Device.cs、Direct3D9DeviceManager.cs、Direct3D9DeviceEntryGuard.cs、Direct3D9UseContextGuard.cs | 创建/重入/设备丢失/线程与释放；完整签名、状态机及调用者待核 |
| C1 | Direct3D9Resource.cs、Direct3D9ResourceManager.cs、Direct3D9Texture.cs、Direct3D9Surface.cs、Direct3D9VideoMemoryTextureManager.cs、Direct3D9LockableTexturePair.cs | COM/缓存/锁/显存与共享寿命；失败路径及设备重置待核 |
| C2 | Direct3D9RenderState.cs、Direct3D9DefaultState.cs、Direct3D9StateBlock.cs、Direct3D9SamplerState.cs、Direct3D9TransformState.cs | 状态缓存、恢复与脏位；浮点/位模式、状态变化时序待核 |
| C3 | Direct3D9GlyphModel.cs、Direct3D9GlyphDrawPipeline.cs、Direct3D9TextPixelShaderResources.cs | bank/run/painter及文字shader；仅邻近位置，M07生产者合同与纹理通道待核 |
| C4 | Direct3D9BitmapBrush.cs、Direct3D9BitmapColorSource.cs、Direct3D9BitmapCacheResolver.cs、Direct3D9BitBltColorSourceCreation.cs、Direct3D9InteropColorSource.cs、Direct3D9BitmapPipelineColorSourceFactory.cs | 位图/画刷/缓存/共享句柄；渐变、照明及常量色未独立定位，不能认为该文件覆盖全部色源 |
| C5 | Direct3D9Pipeline.cs、Direct3D9ProductionPipelineBuilder.cs、Direct3D9VertexBufferBuilder.cs、Direct3D9GeometryRenderer.cs、Direct3D9FixedFunctionMeshShader.cs、Direct3D9LineWaffler.cs、Direct3D9TriangleWaffler.cs、Direct3D9DelayedBounds.cs | 管线/几何/顶点与切分；数值、容量、拓扑、布局及大类拆分待核 |
| C6 | Direct3D9Shaders.cs、Direct3D9ShaderResources.cs、Direct3D9EffectList.cs、Direct3D9PixelShaderConstantState.cs、Direct3D9VertexShaderConstantState.cs | shader创建/常量/资源与效果消费者；编译器、fragment转换、cache及源到字节码关系未建立 |
| C7 | Direct3D9SurfaceRenderTarget.cs、Direct3D9TextureRenderTarget.cs、Direct3D9SwapChain.cs、Direct3D9SoftwareGdiPresenter.cs、Direct3D9Software3DSurface.cs | 硬件目标、present、DC与回退；M09调用者不转归M08，失败与多目标序列待核 |
| C8 | 未定位本地DirectXLayer模板逐文件对等入口；候选数学/编译器映射Unknown | DirectXMath/D3DX9是原外部依赖线索，不是候选映射；后续按布局、矩阵顺序及编译合同补定位 |
| C9 | Direct3D9GpuMarker.cs、Direct3D9HardwareDiagnostics.cs、Direct3D9RegistryDatabase.cs、Direct3D9HardwareCapabilities.cs、Direct3D9DeviceDriverWorkarounds.cs | 诊断/注册表/能力与设备策略；条件编译、副作用、架构与驱动身份待核 |
| CA | 无独立原生PCH、RC、vcxproj及ShaderGen工具对等入口定位 | 配置/生成链只核producer-consumer合同，不用托管默认机制代替，不作为缺实现结论 |

## 证据限制及下一动作

- 清单及队列的候选键只是有限搜索起点；大类及非同名方法对应Unknown。
- 共享文件可承载多个原合同；原methodId唯一，候选方法主记录唯一，问题主单唯一，跨模块只链接。
- 本轮没有候选文本符号搜索/调用链或完整方法体证据；文件名不证明类型存在或可执行合同相同。
- 正式小批先补原完整签名/定义/条件变体、候选完整签名/定义/调用者，再建立方法级状态；未建立之前保持NeedsEvidence。
- 原根Shaders.rc及ShaderAssemblies/Source/ShaderEffectsVS.fx的候选嵌入关系来自既有source-baseline，不重计物理文件；本轮未重读项目文件。
- 候选入口可跨M03/M04/M05/M06/M07/M09合同；不复制其他模块原方法，也不由文件名Generated排除候选。
