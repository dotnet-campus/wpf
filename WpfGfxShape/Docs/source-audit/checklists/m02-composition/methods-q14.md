# M02-S2-Q14：绘制上下文静态审查清单

[组](checklist-001.md#q14-expansion-next) · [原队列](../../plans/m02-composition/queue-001.md#L25) · [物理清单](../../inventory/m02-composition/files-001.md#L37) · [清点证据](../../reviews/m02-composition/q14-definition-index.md) · [唯一续接](../../reviews/m01-av/index.md#stage2-evidence-blocker)

唯一 owner M02/C/Q14。物理根 `src/Microsoft.DotNet.Wpf/src/WpfGfx/core/uce/`。F025 `drawingcontext.cpp`：87 个定义（86 类外成员＋1 自由函数）；F026 `drawingcontext.h`：14 个定义（8 类内＋6 宏）。共 101 个已登记定义，静态 Reviewed 101，未审 0。签名表省略的 SAL 从定义/头行回读；`CDrawingContext::` 在成员表由统一所属类给出。编号按各物理文件定义顺序，批次按合同顺序。未知实际预处理/链接配置不从文本推定；若补证发现遗漏，先修正登记，不将索引当作编译器穷尽证明。

- [生命周期与基础状态 B01–B24](methods-q14-lifecycle.md)
- [绘制、栈与图层 B25–B72](methods-q14-drawing.md)
- [遍历、效果与退出 B73–B97](methods-q14-render.md)

共 97 批：常规分配 4 项、定位分配 2 项，其余每批 1 项；复杂项独占。已完成[局部静态对账](../../reviews/m02-composition/q14-static-reconciliation.md)；不替代正式验收。

<a id="pending-evidence"></a>

## 去重与支持（未验收）

- [ ] [B97](../../reviews/m02-composition/M02-F025-M087.md)：诊断轮转、并发、失败区域登记及 ABI 待证。

- [ ] [B96](../../reviews/m02-composition/M02-F025-M086.md)：计数/数组时序、回落和 ABI 待证。

- [ ] [B95](../../reviews/m02-composition/M02-F025-M085.md)：借用期、数量一致性、树级消费者及 ABI 待证。

- [ ] [B94](../../reviews/m02-composition/M02-F025-M084.md)：脏区、滚动、呈现和失败状态及 ABI 待证。

- [ ] [B93](../../reviews/m02-composition/M02-F025-M083.md)：诊断配置绑定、并发与 ABI 待证。

- [ ] [B92](../../reviews/m02-composition/M02-F025-M082.md)：相机/灯光、遍历绑定、次级错误、寿命及 ABI 待证。

- [ ] [B91](../../reviews/m02-composition/M02-F025-M081.md)：树级脏区、滚动/全量、失败重建及 ABI 待证。

- [ ] [B90](../../reviews/m02-composition/M02-F025-M080.md)：3D 采样范围、回调绑定、借用访问期与 ABI 待证。

- [ ] [B89](../../reviews/m02-composition/M02-F025-M079.md)：借用状态消费者、访问期及 ABI 待证。

- [ ] [B88](../../reviews/m02-composition/M02-F025-M078.md)：缓存吸附读回、矩阵精度及 ABI 待证。

- [ ] [B87](../../reviews/m02-composition/M02-F025-M077.md)：换目标引用、查询失败、诊断坐标及 ABI 待证。

- [ ] [B86](../../reviews/m02-composition/M02-F025-M076.md)：源/界输出、失败后引用及实际 ABI 待证。

- [ ] [B85](../../reviews/m02-composition/M02-F025-M075.md)：求界空实现、画刷寿命、错误类型和 ABI 待证。

- [ ] [B84](../../reviews/m02-composition/M02-F025-M074.md)：纯色精度、边界/AA、诊断调用及 ABI 待证。

- [ ] [B83](../../reviews/m02-composition/M02-F025-M073.md)：三态分派、实际降级、未知模式、Meta/dummy 及 ABI 待证。

- [ ] [B82](../../reviews/m02-composition/M02-F025-M072.md)：公共能力与效果分派绑定、版本/SSE2 边界及 ABI 待证。

- [ ] [B81](../../reviews/m02-composition/M02-F025-M071.md)：层输出引用、跨后端合成、失败恢复及 ABI 待证。

- [ ] [B80](../../reviews/m02-composition/M02-F025-M070.md)：软件降级、空域配对、目标寿命及 ABI 待证。

- [ ] [B79](../../reviews/m02-composition/M02-F025-M069.md)：前后序决策稳定性、失败清理、选项及 ABI 待证。

- [ ] [B78](../../reviews/m02-composition/M02-F025-M068.md)：遍历失败清理、缓存/效果分流、滚动及参考线、输出与 ABI 待证。

- [ ] [B77](../../reviews/m02-composition/M02-F025-M067.md)：缓存或空输入、次级尺寸、坐标及引用/ABI 待证。

- [ ] [B76](../../reviews/m02-composition/M02-F025-M066.md)：缓存直用门、早返引用、效果模式及 ABI 待证。

- [ ] [B75](../../reviews/m02-composition/M02-F025-M065.md)：缓存失效、根状态、目标清除与失败恢复、ABI 待证。

- [ ] [B74](../../reviews/m02-composition/M02-F025-M064.md)：脏区、清除、遍历失败、缓存/VisualBrush 与 ABI 待证。

- [ ] [B73](../../reviews/m02-composition/M02-F025-M063.md)：畸形流、选项恢复、层失败传播及 ABI 待证。

- [ ] [B72](../../reviews/m02-composition/M02-F025-M062.md)：嵌套恢复、目标提示失败传播及 ABI 待证。

- [ ] [B71](../../reviews/m02-composition/M02-F025-M061.md)：选项绑定与继承、ClearType 失败清理及 ABI 待证。

- [ ] [B70](../../reviews/m02-composition/M02-F025-M060.md)：滚动吸附、精度、回滚及 ABI 待证。

- [ ] [B69](../../reviews/m02-composition/M02-F025-M059.md)：边界采样、效果坐标、诊断、失败恢复及 ABI 待证。

- [ ] [B68](../../reviews/m02-composition/M02-F025-M058.md)：效果变换顺序、失败状态恢复、目标寿命及 ABI 待证。

- [ ] [B67](../../reviews/m02-composition/M02-F025-M057.md)：能力绑定、软件限值、超限缩放、错误及 ABI 待证。

- [ ] [B66](../../reviews/m02-composition/M02-F025-M056.md)：具体效果裁剪、退化/精度、输出空间、失败分流及 ABI 待证。

- [ ] [B65](../../reviews/m02-composition/M02-F025-M055.md)：跨层恢复、失败后的栈与形状/输出寿命及 ABI 待证。

- [ ] [B64](../../reviews/m02-composition/M02-F025-M054.md)：回落配置、空界、设备/引用与失败恢复及 ABI 待证。

- [ ] [B63](../../reviews/m02-composition/M02-F025-M053.md)：候选纯标记配对、分配失败与 ABI 待证。

- [ ] [B62](../../reviews/m02-composition/M02-F025-M052.md)：输出寿命、空界、失败后外层退栈/目标恢复及 ABI 待证。

- [ ] [B61](../../reviews/m02-composition/M02-F025-M051.md)：遮罩坐标/空面、近 1、失败恢复、引用寿命与 ABI 待证。

- [ ] [B60](../../reviews/m02-composition/M02-F025-M050.md)：组合层顺序、坐标/空界、目标恢复、跨层寿命及 ABI 待证。

- [ ] [B59](../../reviews/m02-composition/M02-F025-M049.md)：候选帧配对、求界分流、嵌套空帧和 ABI 待证。

- [ ] [B58](../../reviews/m02-composition/M02-F025-M048.md)：候选绘制绑定、动态历史、输出与回滚及 ABI 待证。

- [ ] [B57](../../reviews/m02-composition/M02-F025-M047.md)：动态排程、失败退栈、候选消费者、寿命与 ABI 待证。

- [ ] [B56](../../reviews/m02-composition/M02-F025-M046.md)：卸层失败、恢复与设备提交、断言配置及 ABI 待证。

- [ ] [B55](../../reviews/m02-composition/M02-F025-M045.md)：状态栈分配、失败回滚、设备提交及 ABI 待证。

- [ ] [B54](../../reviews/m02-composition/M02-F025-M044.md)：图层与缓存偏移、顺序/取整、失败回滚及 ABI 待证。

- [ ] [B53](../../reviews/m02-composition/M02-F025-M043.md)：原样替换、计算精度、设备提交、失败回滚及 ABI 待证。

- [ ] [B52](../../reviews/m02-composition/M02-F025-M042.md)：分组和动画、矩阵借用、数值与失败码、实际 ABI 待证。

- [ ] [B51](../../reviews/m02-composition/M02-F025-M041.md)：动画错槽及非有限值可达性、近 1 图层、失败/寿命与 ABI 待证。

- [ ] [B50](../../reviews/m02-composition/M02-F025-M040.md)：退栈错误、卸层及设备裁剪恢复、断言配置与 ABI 待证。

- [ ] [B49](../../reviews/m02-composition/M02-F025-M039.md)：栈分配失败、回滚、设备状态和 ABI 待证。

- [ ] [B48](../../reviews/m02-composition/M02-F025-M038.md)：图层裁剪替换、空矩形、延迟应用、配对回滚及 ABI 待证。

- [ ] [B47](../../reviews/m02-composition/M02-F025-M037.md)：浮点/空/无序边界、设备裁剪提交、失败回滚及 ABI 待证。

- [ ] [B46](../../reviews/m02-composition/M02-F025-M036.md)：边界缓存、空画刷、层配对、失败及画刷/目标寿命与 ABI 待证。

- [ ] [B45](../../reviews/m02-composition/M02-F025-M035.md)：软件降级与双层回滚、输入域、效果/表面寿命、错误及 ABI 待证。

- [ ] [B44](../../reviews/m02-composition/M02-F025-M034.md)：空几何配对、填充/坐标、求界/硬件分派及失败后的栈、寿命与 ABI 待证。

- [ ] [B43](../../reviews/m02-composition/M02-F025-M033.md)：嵌套/环、失败后部分绘制与上下文、槽寿命、实际消费者及 ABI 待证。

- [ ] [B42](../../reviews/m02-composition/M02-F025-M032.md)：待追硬件/求界绑定、字形分流及 AA、边界、缺位图 HRESULT、寿命与 ABI。

- [ ] [B41](../../reviews/m02-composition/M02-F025-M031.md)：待追 D3DImage 候选绑定、wrapMode、空源/边界失败、HRESULT、帧寿命与 ABI。

- [ ] [B40](../../reviews/m02-composition/M02-F025-M030.md)：视频表面/样本、变换与通知、配对/异常和 ABI 待证。

- [ ] [B39](../../reviews/m02-composition/M02-F025-M029.md)：仿射退化、边界器/栈状态恢复及实际 ABI 待证。

- [ ] [B38](../../reviews/m02-composition/M02-F025-M028.md)：临时位图绑定、效果寿命、重入及实际 ABI 待证。

- [ ] [B37](../../reviews/m02-composition/M02-F025-M027.md)：坐标/AA、裁剪、非有限与实际 ABI 待证。

- [ ] [B36](../../reviews/m02-composition/M02-F025-M026.md)：仿射/退化、AlphaScale、效果资源寿命及 ABI 待证。

- [ ] [B35](../../reviews/m02-composition/M02-F025-M025.md)：图像分流、QI/边界失败清理、动画及绑定待证。

- [ ] [B34](../../reviews/m02-composition/M02-F025-M024.md)：求界目标、共用画刷实现、失败清理和绑定待证。

- [ ] [B33](../../reviews/m02-composition/M02-F025-M023.md)：边界门、画刷实现资源与目标失败后状态、ABI 待证。

- [ ] [B32](../../reviews/m02-composition/M02-F025-M022.md)：先填后描、错误滤波与部分绘制、借用及映射待证。

- [ ] [B31](../../reviews/m02-composition/M02-F025-M021.md)：笔/画刷借用、缓存重建及类型/出参 ABI 待证。

- [ ] [B30](../../reviews/m02-composition/M02-F025-M020.md)：容差、笔复制、失败出参与实际 ABI 待证。

- [ ] [B29](../../reviews/m02-composition/M02-F025-M019.md)：形状借用、BADNUMBER 过滤及候选路径待证。

- [ ] [B28](../../reviews/m02-composition/M02-F025-M018.md)：椭圆动画、半径边界、精度与消费映射待证。

- [ ] [B27](../../reviews/m02-composition/M02-F025-M017.md)：半径相等分流、退化、动画及 ABI 待证。

- [ ] [B26](../../reviews/m02-composition/M02-F025-M016.md)：浮点、动画、空矩形、失败时 ETW 和 ABI 待证。

- [ ] [B25](../../reviews/m02-composition/M02-F025-M015.md)：动画解释、降精度、无笔/退化路径及 ABI 待证。

- [ ] [B24](../../reviews/m02-composition/M02-F026-M014.md)：默认 AA 虚槽、枚举及实际消费待证。

- [ ] [B23](../../reviews/m02-composition/M02-F026-M013.md)：内嵌数组与计数、失败帧后寿命和 ABI 待证。

- [ ] [B22](../../reviews/m02-composition/M02-F026-M012.md)：DPI 弱指针、调用者保活和 ABI 待证。

- [ ] [B21](../../reviews/m02-composition/M02-F026-M011.md)：边界器借用与反初始化竞态、实际 ABI 待证。

- [ ] [B20](../../reviews/m02-composition/M02-F026-M010.md)：变换脏位布局、恢复与可见性待证。

- [ ] [B19](../../reviews/m02-composition/M02-F026-M009.md)：裁剪脏标志消费、并发可见性和位域待证。

- [ ] [B18](../../reviews/m02-composition/M02-F026-M008.md)：边界目标位、缓存及实际虚槽待证。

- [ ] [B17](../../reviews/m02-composition/M02-F026-M007.md)：资源枚举实际绑定、虚槽和候选消费待证。

- [ ] [B16](../../reviews/m02-composition/M02-F026-M005-M006.md)：异常选槽、外供存储来源及双架构待证。

- [ ] [B15](../../reviews/m02-composition/M02-F026-M001-M004.md)：独立宏实例、实际重载选择、同堆及失败路径待证。

- [ ] [B14](../../reviews/m02-composition/M02-F025-M014.md)：临时状态、诊断标签及异常/重入恢复待证。

- [ ] [B13](../../reviews/m02-composition/M02-F025-M013.md)：出参 ABI、空栈哨兵消费者与实际配置待证。

- [ ] [B12](../../reviews/m02-composition/M02-F025-M012.md)：脏状态、空栈前置和诊断空间恢复、绑定待证。

- [ ] [B11](../../reviews/m02-composition/M02-F025-M008.md)：失败时上下文与目标标志、错误保留及接口绑定待证。

- [ ] [B10](../../reviews/m02-composition/M02-F025-M007.md)：非有限边界、失败状态/配对以及实际绑定和设备寿命待证。

- [ ] [B09](../../reviews/m02-composition/M02-F025-M006.md)：节点借用、DYNCAST 配置及遍历寿命待证。

- [ ] [B08](../../reviews/m02-composition/M02-F025-M005.md)：栈配对、嵌套目标寿命、失败和诊断待证。

- [ ] [B07](../../reviews/m02-composition/M02-F025-M004.md)：QI、目标部分替换、渲染时钟、栈诊断及保活待证。

- [ ] [B06](../../reviews/m02-composition/M02-F025-M011.md)：目标切换失败、图层引用保有、回调及诊断 ABI 待证。

- [ ] [B05](../../reviews/m02-composition/M02-F025-M010.md)：末引用、DPI 借用清理、部分构造及 ABI 待证。

- [ ] [B04](../../reviews/m02-composition/M02-F025-M009.md)：首引用移交、分配/初始化异常及调用者保活待证。

- [ ] [B03](../../reviews/m02-composition/M02-F025-M003.md)：失败后复用、画刷借用清理、退层 HRESULT 和双架构待证。

- [ ] [B02](../../reviews/m02-composition/M02-F025-M002.md)：部分初始化、显示集缺席及两画刷借用待证。

- [ ] [B01](../../reviews/m02-composition/M02-F025-M001.md)：首引用、部分构造及诊断 ABI、候选所有权待证。

- [ ] **签名证据边界。** F025 首尾/间隙见定位页及切片。列首非成员搜索另落实 `GetPenAndItsBrush`；带类名的已知名称排除搜索未新增命中。局部类型关键词与匿名/捕获样式搜索分别补查：cpp 的 `struct/structure` 命中 115、3532 是注释；h 的前置声明、友元、类头及 `SavedRenderOptions` 已实读，后者无方法；匿名体样式未在两文件新增命中。样式可能漏跨行或外层宏展开，不声称逐行审查方法体或已验实际编译分支。
- [ ] **条件与宏。** cpp:185–192 `DBG`、206–216 `NEVER`、460–515/573–578/5607–5614 `DBG_ANALYSIS`、4341–4345 `DBG`/else 归所属方法；`shared/inc/AvalonDebugP.h:33–40` 的 `DBG_ANALYSIS_COMMA_PARAM` 追加参数/实参，`WHEN_DBG_ANALYSIS` 展开语句，不独立生成定义。h:644–649 DBG、672–676 DBG_ANALYSIS 为布局。使用 `MemUtils.h:229–235` 在 h:186 实例化六个重载；声明与类外定义、接口/基类实现、同名重载、声明默认值均按真实定义配对，不重复计数。实际 Win32/x64 调用约定和布局待证。
- [ ] **构建、数据与诊断。** `uce.vcxproj:68` 编译 F025；cpp:12 → `precomp.hpp:87` → `uce.h:82` → F026。cpp:14–15 tag/计量由 `AvalonDebugP.h:218,235,567,604` 的条件宏提供，不属方法；h:12 计量声明，h:27–28/324 常量，cpp:22–45 调试开关/色表，DbgReadControlFlags/Render/叠加路径消费。h:469–474、554–563 枚举、h:518–676 成员栈及嵌套数据支持另记。实际绑定、计量、ETW、宏生效待证。
- [ ] **依赖与映射。** 候选边、错误/恢复、栈配对和资源寿命按有限签名批补证。Q25/Q30/Q35 仅直接依赖，不扩展。CandidateOnly 暂未登记；不判等价或缺实现。正式门未勾，四格 NotRun，Stage3GlobalLocked。
