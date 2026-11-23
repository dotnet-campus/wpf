# M03 依赖、风险与证据门

[计划](index.md) · [候选与实际读取边界](mapping.md)。
全部NeedsEvidence / NotReviewed / GateClosed，finding=NoneRecorded非无缺陷，x86/x64=NotRun。
本页仅文件级风险与前置，不是方法语义结论，不创建修复或问题单。

## 风险键

| 键 | 风险与影响 | 第二阶段最小证据 |
|---|---|---|
| R1 协议/布局/输入 | 生成数据、解包、变长数组、shader、路径/glyph/mesh可能跨ABI和句柄边界 | 原签名、pack/长度/溢出、位宽、空/错类型句柄、HRESULT与候选异常/错误对应；分x86/x64记录 |
| R2 资源图/寿命 | 父子、依赖、动画、画笔/几何/材质/媒体与句柄共享；部分失败可能改变所有权 | 构析/引用/注销/断链、变更通知、循环/重入、释放顺序、失败回滚、候选partial与依赖提交链 |
| R3 数值/状态 | 变换组合、相机投影、bounds、渐变、描边、DPI与绘制栈影响可观察输出 | 坐标系/矩阵顺序、NaN/Inf/空/退化/奇异、中心点、舍入、边界包含、栈恢复与原候选输入输出合同 |
| R4 设备/缓存/后端 | bitmap/D3D/缓存/中间结果、glyph、效果与3D跨软硬件与目标 | 缓存键/失效/比例、锁/缓冲交换、丢设备/恢复、像素格式、目标创建与释放、软硬件路径消费证据 |
| R5 线程/通知/遍历 | 视频通知、节点变更、遍历与追踪可能跨合成线程 | 锁顺序、回调线程/重入、销毁中通知、遍历期间变更、错误/取消后排空与恢复 |
| R6 生成/配置/支持 | 聚合头、PCH、生成输出与项目宏决定实现适用范围 | 完整include/条件分支、生成源→输出身份、宏/模板实例与定义去重、实际编译项；不将支持头默认零方法 |

所有风险均待证；文件名/入口相似不能证明缺陷或等价。C0/C10/C11中的直接对应尤其待补。

## 跨模块依赖与唯一owner

下列include事实来自原始precomp.hpp 1–79；功能影响是待核合同切片，不据include推已完成映射。

| 外模块 | 线索/影响 | 边界与下一动作 |
|---|---|---|
| M01 av | av/av.h；M03 videoslave/VideoDrawing，候选Core/Av/VideoSlave.cs partial | M03仅持资源桥，M01媒体实现只链接[既有计划](../m01-av/index.md)，不重复分母 |
| M02 uce | uce/uce.h；生成UnmarshalResourceArray含CMilSlaveHandleTable；renderdata GetHandles | 通道/表/派发/资源基桥归[M02](../m02-composition/index.md)，M03资源更新与图通知保留本owner |
| M04 geometry | geometry/geometry.h；M03几何资源/PathGeometryWrapper/GlyphRunGeometrySink | 资源与算法不可按同名合并，下一阶段补调用链；M04只审其物理算法，M03路径仍唯一归本模块 |
| M05 sw/scanop | scanop/scanop.h、sw/sw.h | 软件消费/像素合同待证，不将资源类映射当栅格已审 |
| M06 effects/fxjit | effects/effectlist.h、fxjit/public/effectparams.h与pshader.h | Blur/DropShadow/Effect/ShaderEffect/PixelShader物理归M03；编译/效果算法归M06，引用不转owner |
| M07 glyph | glyph/glyph.h；M03 glyphrunslave/GlyphRunDrawing/sink | 字体与glyph算法在M07，M03核资源/桥合同，不重复方法行 |
| M08 hw | hw/hw.h；候选Direct3D9文件入口 | 后续补设备/shader/glyph消费链；设备方法分母留M08 |
| M09 targets/meta | targets/targets.h、meta/meta.h；中间realizer/缓存 | 目标/中间面创建生命周期交汇；原realizer仍M03，目标/meta方法留M09 |
| M10 api/ABI | api/api_include.h、wgx类型头 | 布局/导出共同合同，原资源生成数据在M03，ABI定义在其物理owner |
| M11 foundation | common/common.h与std.h线索 | 补基础数值/引用/同步定义，不因include复制外部方法 |
| M12 generation | 四个原输出均见自动生成标记 | M03保留输出和可执行定义，M12关联producer/协议来源；生成身份与hash尚Unknown |
| M13 support | resources.vcxproj导入WpfCppProps及VCTargetsPath | 仅读项目局部配置；全根对账由M13，不能外推全源分母 |

外模块未建计划时只引用[模块索引](../../module-index.md)，不预建空计划。

## 有限串行顺序

1. S生成/布局/支持：Q70/Q78–Q80、Q20，再Q51/Q77，最后Q17/Q33/Q99；先辨别本地定义与消费者，不展开全仓。
2. T变换基类Q93/Q94、旋转Q83及值引用，再二维/三维具体变换和组；环依赖先核声明，不扩大审查范围。
3. G几何基类Q34、路径Q64/Q65、集合与图形，再笔Q66/Q19及guideline/sink；跨M04合同只链接。
4. B画笔基类Q08、模式Q14/Q05、上下文/工具Q09/Q13/Q92，再实色/渐变/平铺；最后缓存与realizer。
5. I来源Q46/Q06、缓冲/D3D/绘图来源/glyph/视频；再V图基类Q25和各Drawing/RenderData/节点/Visual3D/视口。
6. D几何/模型/材质/光源/相机依赖先核，walker与预渲染最后；E效果基类、参数/字节资源再执行桥，关联M06/M08。

队列编号是稳定标识，不强制数值执行；交叉前置不是已证调用边。每次仅授权一个类或1–5方法，复杂单独；大类必须继续拆。
生成marshal/renderdata跨类的大文件不能一次整文件语义审查，先详细枚举再按资源类型/状态切片。

## 未定与门

- 原/候选revision/hash、官方二进制绑定Unknown；本地源码不等于指定官方runtime revision。
- 196个NE来源/内容分类未核；四个生成输出的producer、模板/宏/内联分支去重待证；构建支持也未假定零方法。
- 所有105组的方法签名、完整调用链/映射未建立；类型/方法分母Unknown，MethodInventoryIncomplete。
- 全模块阶段一和M13根对账完成前第二阶段GateClosed；此后每小批先建详细分母，不能用文件规划覆盖替代方法覆盖。
- 本轮未终端/脚本/构建/测试/运行/发布/子委派/artifacts整理/源码修改；ARM64范围NA非Passed。
- 唯一下一阶段一任务为M04 m04-geometry：core/geometry/**。
