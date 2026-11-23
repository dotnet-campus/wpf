# M07 风险、依赖与证据门

[索引](index.md) · [候选定位](mapping.md) · [有限队列](queue-001.md)
仅文件级风险规划，不是已确认缺陷；全部NeedsEvidence / NotReviewed / GateClosed，x86/x64=NotRun。

## 原始owner边界

| owner/依赖 | M07合同边界 | 后续证据需求 |
|---|---|---|
| M02 core/uce | glyph创建包/命令的传输与分派 | 长度、版本、校验、错误与资源句柄；不重复通道原方法 |
| M03 core/resources | glyph资源、realization及字体/缓存引用生产者 | 更新/失效、无AddRef访问、释放及资源寿命；原资源方法留M03 |
| M04 core/geometry | 变换、边界及路径合同 | 坐标系/矩阵组合、空或退化边界；不在本轮追踪实现 |
| M05 core/sw、common/scanop | 软件glyph绘制及alpha消费 | stride、采样、clip、像素/alpha与失败传播；不复制软件绘制原方法 |
| M06 effects/fxjit | 如文字消费效果，仅关联效果合同 | 不扩大到效果程序或JIT的原方法 |
| M08 core/hw、common/DirectXLayer | 硬件glyph painter、bank、设备纹理/着色器 | realization及缓存键、设备丢失、ClearType/subpixel、纹理寿命；后继阶段一处理 |
| M09 core/targets、core/meta | 绘制目标/上下文及预合成消费者 | 目标clip/变换、DPI、混合及输出失败边界 |
| M10 include、core/api等 | MILCMD_GLYPHRUN_CREATE及ABI/公开入口 | pack/位宽/指针、HRESULT、调用约定与外部可见性 |
| M11 基础共享 | 分配、计数/锁、矩阵及系统支持 | 容量溢出、零初始化假设、引用/并发与错误传播 |
| M12 生成源 | 若后续确认命令/布局生成producer | 生成版本、字段布局及消费者对应，不凭名称分类 |
| ExternalReference | DirectWrite、字体、Windows与候选runtime | 字体文件/版本、系统API、DPI/区域/测量模式冻结；仓库外不计本模块物理分母 |

## 风险与有限证据动作

| 风险域 | 待核影响/缺口 | 后续动作 |
|---|---|---|
| 存储与输入 | 紧凑布局、可变长包、glyph数/offset、对齐与溢出 | S-storage先签名/表示，再初始化/安全检查，失败/释放独立小批；不是本轮语义判断 |
| 内联与基础run | 头文件访问器/状态假设、声明定义重复 | S-base与S-storage逐定义去重，完整列构析、自由函数、运算符及条件变体 |
| painter变换 | glyph/work/filtered空间、缩放、退化/非有限输入、subpixel | T-painter先上下文合同，再初始化/变换/alpha分片；复杂方法单独 |
| realization与字体 | 借用指针、缓存失效、字体/COM寿命、线程 | 先M03/M08合同证据，再对照候选的创建/消费/释放，不能继承其他模块结论 |
| 条件辅助 | BITMAP_IO读写、ENABLE_SIMPLE_PERF计量及副作用 | D域逐配置盘点，核来源与实际消费者；未确认前保持NE，不排除调试路径 |
| 配置与聚合 | PCH宏/包含、Win32/x64及项目大小写引用 | A域配置→包含合同；项目多次Include及大小写差异不增物理分母 |
| 共享候选 | 存储/资源/软硬件入口可能多对一 | 原methodId唯一，候选主记录与问题主单唯一，其他owner仅交叉链接 |

## 实际只读证据

- 递归目录枚举13文件/0子目录，无截断；没有排除构建、辅助或头文件。
- glyph.h全文1–30：公开聚合glyphruncore/baseglyphrun/baseglyphpainter/perf，包含大小写不改物理路径。
- glyph.vcxproj全文1–61：StaticLibrary、CLRSupport=false、Win32/x64/arm64的Debug/Release项及PCH/五个cpp编译项；本轮未解析导入树。
- GlyphRunCore.h请求1–160，工具仅返回1–136且超长截断；只用可见类型/接口/布局注释，不声称全文读取。
- baseglyphpainter.h读取40–100：空间说明、基础painter声明、上下文/realization指针及接口；不是完整方法清单。
- 原根glyph内搜索`^class |^struct |^#if|^#include`，maxResults=30，返回12文件，无截断提示：BITMAP_IO及ENABLE_SIMPLE_PERF是实际条件线索，不能推断所有架构适用性。
- 候选只作文本定位，搜索表达式、范围及缺口见mapping；未读完整方法体、未作调用链/语义审查。

## 方法、基准与门

类型/方法Unknown / MethodInventoryIncomplete / InventoryIncomplete；13/13只是文件规划覆盖。
构析、自由函数、运算符、内联、模板/宏及条件分支必须在正式小批前完整枚举，声明/定义共享唯一methodId。
原始revision/hash、候选revision/dirty及官方DLL源码对应仍Unknown，不伪造冻结身份。
finding=NoneRecorded不等于无缺陷；第二阶段须全部模块阶段一及M13根对账完成后另派；第三阶段修复独立授权。
本轮无子委派、终端、脚本、源码改动、构建、测试、发布、运行或artifacts整理；ARM64范围NA，非Passed。
