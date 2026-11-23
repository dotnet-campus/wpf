# M04 风险、依赖与后续证据门

[计划](index.md) · [完整队列](queue-001.md) · [候选及读取范围](mapping.md)。
全部NeedsEvidence / NotReviewed / GateClosed，finding=NoneRecorded非无缺陷，x86/x64=NotRun。
下列风险是文件级待核线索，不是行为审查结论，不创建问题单或修复。

| 风险键 | 待核合同与影响 | 第二阶段所需证据 |
|---|---|---|
| R1 数值 | 精确/区间算术、曲线、相交、bounds、裁剪、宽度的数值表示影响输出 | NaN/Inf/极值/退化/奇异、符号/方向、舍入与精度、容差来源、溢出和原候选错误合同；不自行放宽expected |
| R2 路径/曲线 | 长度/切向、展平误差、闭合/开口、段类型与变换顺序影响几何 | 原类型/完整签名、段枚举顺序、端点/切向、误差界、空路径、零长段和矩阵空间；不凭采样相似认等价 |
| R3 拓扑 | 扫描事件、填充规则、重合边、自交和鲁棒谓词影响面积/布尔/分解 | 链与事件状态、不变量、交点分类、输出方向/连通性/边界包含、失败输出；scanner的大类按状态拆小批 |
| R4 布局/所有权 | 原接口/头内联与托管表示/ABI不同，可能跨指针、数组与句柄 | pack/位宽/长度、空和错类型、引用/释放、读取范围、枚举和sink生命周期，x86/x64独立证据 |
| R5 输出/失败 | builder/sink、描边与分解跨多个消费者，部分失败可能留下状态 | HRESULT/异常、分配失败、输出提交/回滚、重入/线程边界、失败后释放和清理；复杂方法单独 |
| R6 配置/支持 | include、PCH、DBG、源项与说明文档决定适用范围 | 实际配置/宏/分支、声明定义与模板内联去重、项目/源项身份、文档公式版本；不把支持项默认零方法 |

## 跨模块与owner边界

| 模块 | 已知线索或待核合同 | 唯一归属与动作 |
|---|---|---|
| M02 uce | [计划](../m02-composition/index.md)；geometry_api.cpp/apifunc.cpp为调用桥线索 | 这些物理文件归M02，不计M04；第二阶段补导出到算法真实调用链 |
| M03 resources | [计划](../m03-resources/index.md)；几何资源、PathGeometryWrapper、笔/虚线、GlyphRunGeometrySink | M03资源/包装保留M03分母，M04只含geometry物理算法；追资源→形状/笔→算法的合同切片，不按同名合并 |
| M05 raster | core/sw、common/scanop为后续软栅格/像素消费边界 | 本模块scanner.cpp仍M04，不因扫描职责转M05；候选SoftwarePathCoverage可共享，后续引用同一原owner记录 |
| M07 text | 字形轮廓到几何sink是待证接口线索 | 字形算法留M07，M03 sink桥留M03；M04仅其原始定义，不复制外部方法 |
| M08 device | 候选Direct3D9GeometryRenderer/PathFillPipeline已由项目枚举定位 | 硬件消费/设备方法留M08，M04分解与输出接口保留本owner，不展开设备行为审查 |
| M09 targets | 输出/中间目标消费为待核合同 | 目标/meta留M09，只记录输出生命周期交汇，尚未确认直接调用边 |
| M10 ABI | 候选Abi/GeometryExports及NativeShape/StrokeReader入口 | 原ABI文件留M10，候选共享按原methodId关联；不得用托管通过替Native |
| M11 foundation | precomp.hpp 1–43含std.h和common/common.h | 基础外部定义留M11；本域BaseTypes/ExactArithmetic/IntervalArithmetic仍M04，不因基础职责改owner |
| M12 generation | 候选Generated命名仅定位事实 | 未核生成来源，不能排除；后续核生产链，原M04未确认Generated项为0，不外推没有生成关系 |
| M13 support | Geometry.vcxproj导入WpfCppProps/VCTargetsPath；sources.inc引用上级sources.inc | 本目录两构建文件留M04；外部导入及全根对账归M13，不执行构建或脚本 |

未建外模块计划不创建空页，统一见[模块索引](../../module-index.md)。
上表include与项目导入是事实，其他跨模块调用关系为排程假设、低至中置信度，下一阶段须真实调用链证据。

## 有限串行顺序

1. S支持配置Q17/Q18/Q25/Q33与说明Q08/Q27先核来源/适用性，N基础Q04/Q37→Q12/Q20→Q21；不沿include无限展开。
2. P先数据Q31及sink Q19/Q23、builder Q30/Q24，再figure基类Q14/实例Q13、形状基类Q29/实例Q28，最后Q10/Q22/Q15。
3. C先曲线表示Q05/Q06、展平Q07、形状适配Q32，再路径Q01；容差/变换/长度分别切片。
4. T先相交前置Q21，再scanner Q26、布尔Q09/面积Q02、填充Q16/分解Q36与裁剪Q34/Q03；先状态结构再单一事件合同。
5. W先笔Q11，再描边Q35；端帽/连接/虚线/轮廓各自拆分，关联曲线和figure前置而不扩成整文件审查。

编号是稳定文件组标识，不强制数值执行；依赖循环先核声明与数据合同。正式审查一次至多1类或1–5方法，复杂方法单独。
全部文件/组已入队不代表全部类/方法被发现；本次不建立空methods/reviews/issues页。

## 未决与门

- NE56个文件内容/来源待分类；两份文档正文与适用性未核；类型/方法及条件变体分母Unknown。
- 原始/候选revision/hash、官方完整runtime身份与源码绑定Unknown，不继承历史绿。
- 全部模块阶段一Ready并完成M13全根对账前GateClosed；之后每个正式小批先建完整详细方法分母，再审查；第三阶段另派修复。
- 全部组mapping=NeedsEvidence、review=NotReviewed；无语义、等价或缺实现判定，x86/x64=NotRun，ARM64范围NA非Passed。
- 本轮禁止项均未执行：子委派、终端/脚本、运行/构建/测试/发布、源码修改、artifacts整理。
- 本模块交付全部回读后唯一下一阶段一任务：M05 m05-raster，core/sw/**与common/scanop/**。
