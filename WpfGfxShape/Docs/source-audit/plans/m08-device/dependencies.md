# M08 依赖、分类与风险门

[索引](index.md) · [候选](mapping.md) · [队列001](queue-001.md) · [002](queue-002.md)
全部NeedsEvidence / NotReviewed / GateClosed；x86=NotRun、x64=NotRun。以下是风险线索，不是缺陷结论。

## 每组通用风险/前置键

| 键 | 风险与影响 | 第二阶段前置及证据需求 |
|---|---|---|
| A | 配置/宏、资源ID、诊断副作用、架构与生成链 | 先基准及H25项目/H78 PCH/H79 targets；核导入、条件、ID producer-consumer，不执行脚本，不把配置当零合同 |
| L | 设备丢失/重置、COM引用、线程重入、资源池/显存、锁与失败释放 | 先A及M11分配/锁合同；补设备代际、借用/拥有、HRESULT路径、创建与销毁顺序 |
| T | ClearType/subpixel、bank纹理、glyph realization、采样坐标与设备失效 | 先L与M03/M07生产者合同；逐shader变体、alpha通道与寿命核完整定义 |
| B | 色彩/预乘alpha、滤波/环绕、变换、缓存键、共享句柄/同步 | 先L、M03位图资源/M04变换合同；补尺寸/stride/区域/容量、创建更新与释放，未定位渐变/照明候选保留缺口 |
| G | 顶点布局/对齐、容量/溢出、拓扑、退化及非有限输入、切分/打包 | 先L与M04几何/M05软件合同；完整列模板/内联/自由函数，再按操作族及复杂方法拆 |
| S | shader ID/字节码/profile、常量布局、编译错误、cache与效果采样 | 先A/L及M06效果合同；补源→编译→资源→绑定链、版本与错误/释放；不把字节码相似当等价 |
| R | target/clip、present/resize、DC借还、多采样与软硬件回退 | 先L/G及M09调用者合同；分别核创建/输出/失败，M09原方法不转移 |
| X | C++模板/显式特化、后端宏互斥、布局/SIMD对齐、矩阵顺序、浮点边界、编译器/COM寿命 | 先A及X10选择/X14/X36表示；核实际后端、定义与实例化去重、外部SDK版本，再定位候选合同 |

## 物理owner与外部依赖

| 边界 | 合同/后续动作 |
|---|---|
| M02 uce / M03 resources | 命令分派、资源生产/失效与硬件消费者；只交叉链接原owner方法 |
| M04 geometry / M05 raster | 坐标、几何与软件回退/扫描合同，不能从输出相似推同方法 |
| M06 effects / M07 glyph | 效果资源/JIT与glyph基础生产者留原owner；本地硬件shader/painter方法归M08 |
| M09 targets/meta | 目标/调度/后端桥消费者，唯一下一阶段一范围，不在本轮展开 |
| M10 ABI / M11 foundation | HRESULT、布局、引用/锁/分配、系统API，位宽与条件分支分别取证 |
| M12 generation | 关联生成源而不转移M08内工具、模板或输出的物理owner |
| ExternalReference | D3D9、D3DX9、DirectXMath/Collision、D3DCompiler、WRL、Windows、GPU/驱动；仓库外SDK实现不复制计数，版本/许可证及ABI合同待补 |

## DirectXLayer分类：不丢分母、不自动语义纳入

- 完整36文件均保留M08物理行；目前来源分类NE36，第三方确认数Unknown，生成确认数Unknown；没有依据将整个目录ExcludedThirdParty/ExcludedGenerated。
- 实际搜索`template\s*<|auto.generated|generated|Copyright|DirectXMath|#include`，maxResults=40，返回36文件，无截断提示；部分长行省略，只作结构证据，不证明无其他标记。
- Factories/factory.hpp全文1–20有.NET Foundation/MIT头及D3D9EXTENSIONS/DIRECTXMATH互斥选择；仅证明该文件事实，不能外推36文件来源。
- 搜索可见interfaces为模板、D3DX9/XMath为显式特化线索，base为本地表示；模板定义不是自动生成，也不能凭hpp或SDK名判第三方。
- D3DX9/dx9layercommon.hpp:9包含d3dx9math.h；XMath/extensions_xm.hpp:17包含DirectXMath.h、vector3_xm.hpp:13包含DirectXCollision.h；两shader_compiler头包含SDK编译器/WRL，属外部依赖线索，不等于本地适配代码外部化。
- 第二阶段逐文件先查来源头/许可证/producer关系，再将已证实第三方或生成单列排除手写算法分母，并保留布局、适配、失败/生命周期合同。未知期间不自动纳入语义实现分母，方法总数Unknown。
- 模板方法键以实际定义+限定类型/签名+条件变体登记；接口声明/实现/内联/实例化不得重复算，显式特化按实际定义及适用后端分别记录。

## shader生成与工具

- ShaderAssemblies/readme.txt全文1–18明确当前ShaderAssemblies.targets动态生成二进制，并复制ResourceFileTemplate/EmbeddedShaders.RC至中间目录；不是本轮生成/构建结果。
- 模板S03保留TPL待核标签（RC模板角色有说明证据），具体展开/ID及生成版本未核；H79未读取，不能宣称生成链已验证。
- S14–S17中的工具源码10文件保留T，项目B及RC数据D保留；工具原方法不凭“非生产”删除，后续明确适用性/算法合同。
- 原树未枚举出中间目录的生成shader二进制，不能虚造物理行；输出若在其他范围由对应owner/M13核对。

## 身份和门

revision/hash、候选dirty、官方二进制绑定及GPU/SDK/runtime身份均Unknown / NeedsEvidence，不继承历史绿。
正式方法盘点覆盖构析、运算符、自由函数、可执行内联、宏/模板与条件变体；不创建空方法页，不伪SourceLocated。
全部模块阶段一及M13根对账后才允许第二阶段；第三阶段修复另行授权。ARM64范围NA非Passed。
本轮只读目录、少量文件及结构搜索并写Docs，无子委派、终端、脚本、构建、测试、发布、运行、源码修改或artifacts整理。
