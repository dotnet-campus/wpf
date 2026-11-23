# M06 文件级候选定位及缺口

[索引](index.md) · [队列001](queue-001.md) · [002](queue-002.md)
C=`WpfGfxShape/Code/WpfGfxShape/`；下表路径相对C，行号是实际文本搜索结果。
实际取得候选项目完整文件清单并作类型/关键词搜索；没有完整方法体核读或调用链审查。
所有组mapping=NeedsEvidence；类型定位不是方法映射，不判Equivalent、NotImplemented或Passed。

| 键 | 实际候选入口或未定位事实 | 适用组及仍缺证据 |
|---|---|---|
| C0 | 没有独立原生构建/PCH/SDK类型对等入口定位；候选WpfGfxShape.csproj存在于项目清单 | 所有build/pch，J-typedefs/types/sal/warp/simd、P-public/caps/d3dtypes/d3dhal/shim；需配置、include、来源与ABI逐项合同，不把托管编译默认机制当原生对等 |
| C1 | Abi/MilEffectList.cs:7；Core/Direct3D9EffectList.cs:53 | E-list；参数存储、索引/尺寸、QI、引用与无AddRef读取、替换/清理失败路径未映射；不能因同名判等价 |
| C2 | 无专用Collector/SIMDJit/JitterAccess入口定位；邻近Core/SoftwarePixelShaderProgram.cs:8 | 全部J值/指针/分支/access/support/operations/variable组；需逐操作、位宽/lane、内联、地址及上下文寿命直接合同；解释程序入口不证明具有同一收集器 |
| C3 | Core/SoftwarePixelShaderProgram.cs:8；PixelShaderGeneration.cs:5；GeneratedSoftwareShaderEffect.cs:6；GeneratedSoftwareShaderSampler.cs:5 | P-params/macros/reg/rdtrans/trans/shader；需字节码验证、逐指令、常量/采样布局、创建/执行/失败与释放直接链；原生翻译到代码与候选执行结构差异未审 |
| C4 | 无专用原生IR/分配器/发射器入口定位；邻近C3及Core/Direct3D9ShaderResources.cs:156（Direct3D9ShaderCompiler） | 全部C域非build/pch组；后者仅硬件shader候选定位，不冒充CPU JIT映射；需IR阶段不变量、寄存器、分支、重定位与可执行内存证据 |
| C5 | 无专用fxjit Platform入口定位 | L-platform；需实际代码页分配/保护/释放、错误与指令缓存/线程合同及候选调用链；CLR/NativeAOT存在不等于该合同已满足 |

## 实际搜索边界

- 根为C，正则`class (MilEffectList|Direct3D9EffectList|SoftwarePixelShaderProgram|PixelShaderGeneration|GeneratedSoftwareShaderEffect|GeneratedSoftwareShaderSampler)|FxJit|SIMDJit|JitterAccess|class .*Shader`，maxResults=50，返回24文件，无截断提示。
- FxJit、SIMDJit、JitterAccess没有文本命中；此事实局限该根/该表达式，不是全仓库无实现证明。
- 搜索同时定位Core/FrozenShaderInvocation.cs:4、GeneratedEffectResources.cs:49/146、GeneratedHardwareShaderEffect.cs:7、GeneratedHardwareShaderSampler.cs:5。
- 上述为M03效果资源/M08硬件消费者的邻近入口，M06只链接合同，不复制其原始方法owner。
- 实际项目还含Core/SoftwareBitmapEffects.cs、GeneratedSoftwareBlurEffect.cs等文件；只有项目文件存在证据，未作为M06直接方法映射。
- 候选名Generated不构成生成来源证据，不据此排除任何原始文件。
- 未读取候选完整方法体，不声称参数/行为已核；后续每小批补原完整签名、候选完整签名、条件分支和实际调用者。
- 多组共享C2/C3/C4不复制原方法；若同一候选方法服务多合同，主记录唯一、其余交叉链接。
- 未记录缺实现结论或问题单；NeedsEvidence的影响是不能建立方法级映射/等价结论，下一动作是按队列补直接入口与合同切片证据。
