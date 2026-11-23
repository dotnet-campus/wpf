# M03 文件级候选入口

P=`WpfGfxShape/Code/WpfGfxShape/`；S=`src/Microsoft.DotNet.Wpf/src/WpfGfx/core/resources/`。
候选路径=P+表内路径；每个队列组引用C键，但全部mapping=NeedsEvidence、review=NotReviewed、GateClosed。
路径/类型存在只证明入口定位，不是方法SourceLocated/CandidateMapped，更不是Equivalent或NotImplemented。

| 键 | 实际候选入口及证据 | 缺证据、影响与下一动作 |
|---|---|---|
| C0 | `Core/GeneratedProtocol.cs`搜索555行GeneratedProtocolResource；`Core/GeneratedValueResources.cs`169行GeneratedResourceFactory；`Core/GeneratedTransformResources.cs`120–150已读依赖解析入口 | 支持/生成项无直接一一对应；核资源工厂、句柄、布局、生成producer和项目消费链，不能把聚合头或ETW写成缺实现 |
| C1 | `Core/GeneratedBrushResources.cs`搜索105/122/149/161/183/198/249–253行，基类/实色/渐变/平铺/图像/绘图/视觉/缓存画笔 | 依赖、动画、透明度、映射与realization调用链未补；按组追全部partial及消费者 |
| C2 | `Core/GeneratedGeometryResources.cs`169/185/217/257/297/326/348/371行，几何基类、各资源与路径验证器；`Core/GeneratedGeometryBounds.cs`5行；`Core/FrozenGeometry.cs`97–129行partial | 原资源与M04算法切片、退化/NaN/Inf、bounds及路径长度合同待证；不能以资源类代替算法审查 |
| C3 | `Core/Generated3DResources.cs`1–40已读命令布局，搜索222/241/256–270行资源基类及旋转/相机/光源/材质/变换；Core目录还定位`Direct3D9MeshDrawPipeline.cs`、`Direct3D9MaterialState.cs` | 搜索单文件命中有截断，仅入口；三维基类/仿射/网格/遍历到实际渲染调用链、数值与所有权待补 |
| C4 | `Core/GeneratedDrawingResources.cs`89/112/130/172/180/187/194/202行，绘图依赖、DashStyle/Pen及各Drawing；`Core/GeneratedDrawingInstructions.cs`5行 | 原图对象、指令与绘制状态多对多；核绘制顺序、栈恢复、引用及失败路径 |
| C5 | `Core/GeneratedEffectResources.cs`24/49/85/98/115/146行，效果/shader/隐式输入/模糊/阴影；`Core/GeneratedSoftwareBlurEffect.cs`11行、`Core/GeneratedHardwareShaderEffect.cs`7行、`Core/GeneratedSoftwareShaderEffect.cs`6行 | 仅资源参数不代表执行效果等价；补寄存器/采样器、字节验证、bounds和软硬件消费，与M06/M08交叉引用 |
| C6 | `Core/GeneratedBitmapSourceResource.cs`47行、`Core/GeneratedD3DImageResource.cs`22行、`Core/GeneratedDoubleBufferedBitmapResource.cs`23行、`Core/GeneratedDrawingImageResource.cs`27行、`Core/GeneratedMediaPlayerResource.cs`29行；`Core/Av/VideoSlave.cs`36行partial | 来源/帧/缓冲/锁与设备寿命、视频通知及partial链未核；M03视频资源不重计M01媒体实现 |
| C7 | `Core/GeneratedGlyphRunResource.cs`21行、`Core/GeneratedGlyphAlpha.cs`目录定位；C4含GlyphRunDrawing | glyph资源、sink与实际字体/缓存调用链未逐方法定位，需链接M07/M08并保留M03物理归属 |
| C8 | `Core/GeneratedTransformResources.cs`181/221/246/276/281/286/314行，二维组/平移/缩放/倾斜/旋转/矩阵 | 原基类/动画/中心点/矩阵组合顺序及错误合同待补；同名不是方法映射 |
| C9 | `Core/GeneratedValueResources.cs`138/144/149行，可更新和值资源；C0依赖基类120–150已读 | CurrentValue/valueres与泛型资源是否同一合同待证，核类型宽度、取值、动画更新和依赖失效 |
| C10 | `Core/GeneratedVisualTargetResources.cs`93/109行GuidelineSet/BitmapCache；`Core/GeneratedBitmapCacheBrushResource.Hardware.cs`5行partial；`Core/SoftwareBrushRealization.cs`4行；目录定位`Core/Direct3D9ImmediateBrushRealizer.cs` | BrushContext、缓存/中间realizer/工具无直接对应证明；从实际资源消费者追坐标、DPI、缓存失效、软硬件/目标创建链 |
| C11 | `Core/GeneratedRenderDataVisual3DResources.cs`147/248/265行RenderData/Visual3D/Viewport3D；`Core/GeneratedVisualTargetResources.cs`127行Visual；`Core/GeneratedVisualRenderer.cs`5行；目录定位`Core/FrozenVisualTree.cs` | node/walker/预遍历/三维渲染不因Visual类型存在就已映射；补父子图、循环、栈、相机/目标及失败恢复链 |

## 定位方式与证据边界

- 原始目录递归列举上限500，完整201文件、0子目录，没有截断；文件分母仅来自此物理枚举及三页逐行对账，不用项目Include或搜索命中数代替。
- 候选Core非递归列举上限300，定位实际文件；随后按class/struct关键字递归文本搜索上限100文件。搜索结果个别文件命中截断，仅用于入口，不统计候选类型/方法分母，也不声称候选全树完整。
- 候选Generated命名不自动判定生成来源；所有C键含实际路径证据，但组→入口仍为低至中置信度合同假设。
- 原始已读：`data_generated.h`1–25、`marshal_generated.cpp`1–28、`renderdata_generated.cpp`1–30、`resources_generated.h`1–28，均明确自动生成标记。
- 前三项分别见数据布局、UnmarshalResourceArray模板入口、CMilSlaveRenderData::GetHandles入口；不是完整方法清单，不报方法数。
- 原始`precomp.hpp`1–79全读：common/scanop/glyph/geometry/api/targets/sw/hw/av/meta/effects/uce/resources/fxjit包含线索。
- 原始`resources.vcxproj`1–65：静态库、非CLR、Win32/x64/arm64配置、PCH和部分编译项；其余89行未读，不以此确认所有条件分支。
- 候选仅短段读取上述两个文件；搜索定位其他入口，不进行方法语义审查。

## 统一NeedsEvidence动作

第二阶段每组先完整读取原定义与签名，确认构析/自由函数/运算符/模板/宏/条件分支/可执行内联，头cpp声明定义去重。
随后追候选partial、工厂/句柄、调用者和消费者；一对多/多对一用同一个原methodId关联，不重复计数。
候选新增单列CandidateOnly；未查到对应仍NeedsEvidence，不能据目录或类名断言NotImplemented。
当前全模块类型/方法分母Unknown，MethodInventoryIncomplete；x86/x64=NotRun，ARM64范围NA非Passed。
