# M11 依赖、风险与后续门禁

[入口](index.md) / [有限队列](queue-001.md) / [候选证据](mapping.md)。本页依赖为后续静态核对方向，不是已证明调用图。

## 原始归属与跨模块引用

| 边界 | owner / 本计划处理 | 后续证据与风险 |
|---|---|---|
| 基础矩阵/矩形/坐标/算术 | M11本清单，M04/M05等只引用 | h/cpp/inl可执行定义只能计一次；浮点、边界、溢出和位宽先冻结 |
| 显示/D3D装载/Tier与设备 | M11基础合同；设备实现M08 | 后续从真实消费者连接，不重复M08方法分母；配置、设备失效、DPI、拓扑及线程寿命 |
| 字形/对比度/Gamma/DWrite | M11基础合同；文字消费M07 | LUT生成来源、COM工厂、区域/舍入、版本依赖；不可由候选同名认定一致 |
| 内存/缓冲/容器/池/缓存 | M11；M02/M03仅为消费者方向 | 分配释放配对、长度/对齐、低资源失败、引用计数与并发；GC不是等价证据 |
| 导出/初始化/装载 | M11物理文件保留；ABI总合同M10 | 只引用[模块索引](../../module-index.md)，本轮不调查M09/M10；后续核loader锁、回调、异常封锁、HRESULT |
| 生成类型/协议与构建条件 | 输出/生成器owner M12；本地inc/宏仍M11 | 查实际Include与producer-consumer，未核头标记不排除；M12阶段一是唯一后继 |
| debug/util/exe/dll/console支持 | shared子树M11；根exts/DbgXHelper等M13 | 项目选择、预处理分支、DLL入口与诊断副作用；M13全根对账，不把同名exts搬走 |
| 注册表/系统DLL/COM/CPU | M11文件+外部系统依赖引用 | WOW64视图、调用约定、线程/重入、可用性、失败返回；系统SDK不复制入文件分母 |

## 定义去重与正式小批前置

1. 五范围物理文件唯一键见三页files；声明/实现引用可以跨组，不创建重复fileId或owner。
2. 正式小批先核实际项目Include、预处理分支、宏/模板/inl定义；类型+完整签名+定义文件+分支组成方法键。
3. cpp/h重复声明只计定义；可执行内联/模板归实际定义文件，实例调用不另重复；自由函数、构造/析构、运算符不得漏。
4. 大文件先建立该正式小批完整方法清单，再按1类或1–5方法拆分；复杂方法单独，未读余项显式续接，不推全文件Reviewed。
5. 两处engine、basetypes、List、Invariant及多处precomp/Data均为不同物理路径；不能按文件名合并。
6. 原始NE211来源与生成/第三方性质未核；Build9/Data8/Tool1仍全部保留文件分母，0排除。方法适用性Unknown，不能将支持文件默认零方法。

## 双架构与后续验证合同（本轮不执行）

x86=NotRun、x64=NotRun独立；特别核指针/size_t、pack、栈对齐、SIMD/CPU条件、原子、COM与函数指针调用约定、WOW64配置视图。
ARM64按现行规则范围NA，不是Passed。尚未核具体分支，不能外推同一方法两架构相同。
未来运行须另行分派：同架构original→repeat→candidate各业务独立进程且唯一gfx，父/observer零gfx；同冻结harness/runtime/input/config/顺序，仅身份及证据目录不同。
禁止同进程双加载、fallback、生产原版委托、候选专属补偿、容差或放宽expected；公开系统DLL可用不代表原语义已证实。
需记录官方完整runtime/DLL与候选身份，源码revision和二进制关联Unknown不强绑；正常/边界/失败、清理、回调排空与退出各留证。
托管不能替Native，历史绿不继承。本轮构建/测试/发布/运行/终端/脚本/子委派/源码改动/artifacts整理全部0。

## 状态限制与影响

风险是待核线索，无已确认Issue、NotImplemented或Equivalent结论。
Stage1PlanReady只表示229文件唯一归属、候选入口或缺口、有限队列/风险/前置齐备；方法仍Unknown / MethodInventoryIncomplete / NotReviewed，第二阶段GateClosed。
全部模块阶段一与M13全根对账完成后才可正式审查；发现问题独立建单，第三阶段另派修复。未完成证据不以阶段一Ready消除。
