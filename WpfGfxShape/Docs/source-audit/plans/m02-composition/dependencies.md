# M02 风险、依赖与第二阶段证据

范围仅原始core/uce；全部NotReviewed / NeedsEvidence / GateClosed，x86/x64=NotRun。
本页是文件级风险假设，不是方法语义审查结论，不创建问题单或源码修复。
事实边界见[mapping](mapping.md)；原始include、生成入口和候选短段可支持依赖方向，不能证明合同等价。

## 风险键（所有组通过队列表引用）

| 键 | 风险线索/影响 | 第二阶段所需最小证据 |
|---|---|---|
| R1 ABI/协议 | 原生导出、批命令、句柄类型与生成分派可能涉及长度/布局/位宽；错误会跨边界 | 原完整签名/调用约定、pack/sizeof、x86/x64分支、包长验证/错误码、候选解码路径 |
| R2 线程/状态 | 候选存在共享Gate、队列和线程；同/跨线程提交、flush、回调、停机存在时序风险 | 原/候选状态转换、锁顺序、等待/唤醒、销毁中提交、失败排空、回调线程与重入合同 |
| R3 所有权/寿命 | 连接/通道/主从句柄/资源/缓存/目标形成共享图 | 创建/引用/断链/释放、部分失败回滚、无效句柄、重复释放、跨通道引用及清理顺序 |
| R4 数值/绘制状态 | 裁剪/变换/bounds/脏区/3D/DPI可能受退化值、栈恢复和排序影响 | 坐标系、NaN/Inf/空区域、矩形边界、push/pop配对、失败后的状态、原候选可观察输出 |
| R5 设备/目标/缓存 | 合成状态与窗口/打印/文字/3D/缓存有设备和显示依赖 | 目标类型、无显示/丢设备/恢复、present失败、缓存失效、DPI变更、输出/通知及资源寿命 |
| R6 配置/支持 | 预编译聚合、兼容宏、ETW数据、项目架构可能影响实际实现适用性 | 完整配置/include图、宏/模板本地执行定义、条件编译变体、ETW消费关系；不把支持头默认零方法 |

这些是待核风险而非已证缺陷；finding=NoneRecorded不等于不存在问题。

## 跨模块所有权（模块入口统一见[索引](../../module-index.md)）

| owner | 依赖/入口线索 | 本模块边界与后续动作 |
|---|---|---|
| M01 core/av | composition.h前置CMilSlaveVideo；候选SameThreadPartition读到Av.VideoComposition | 仅记录合成/视频通知桥，链接[M01计划](../m01-av/index.md)；不重审/重计AV方法 |
| M03 core/resources | 生成工厂按资源类型构造，composition头含slave资源前置线索 | M02持有派发/表/资源基桥物理文件，具体资源实现由M03枚举；引用其未来清单 |
| M04 core/geometry | precomp.hpp包含geometry；M02物理geometry_api.cpp | API函数仍M02 owner，算法只引用M04；不能移动或重复方法分母 |
| M05 core/sw/common/scanop | precomp.hpp包含scanop | 后续核软件消费合同，不审扫描实现 |
| M06 effects | 遮罩/绘制候选共享效果路径为推断 | 需补真实调用链才确定依赖切片，不以文件名认定已实现 |
| M07 core/glyph | precomp.hpp包含glyph；glyphcacheslave物理在UCE | UCE缓存桥归M02，glyph算法归M07；后续核缓存失效/资源寿命 |
| M08 core/hw | 合成/目标/3D候选可能经过硬件后端（推断） | 第二阶段补设备调用链，设备实现分母仍归M08 |
| M09 core/targets/core/meta | precomp.hpp包含meta；头部说明Render Target层依赖 | UCE目标/manager归M02，底层目标/meta归M09，区分生命周期与后端输出 |
| M10 ABI/api/dll/control | precomp.hpp包含api；候选ABI导出为共享入口 | UCE的apifunc/geometry_api/vt_api/rsapi仍归M02，不按功能改owner |
| M11 foundation | precomp.hpp包含common；全局/配置支持候选待核 | 补基础类型/同步/系统依赖，不复制被include定义 |
| M12 generation | 三个生成输出已见自动生成标记，inl为命令片段 | 输出归M02；生成源/协议枚举归M12；须补producer-consumer关系及生成身份，当前Unknown |
| M13 support | uce.vcxproj局部项目配置，其他构建导入范围未展开 | M13最终全根对账；本模块91文件不等于全源总数 |

## 建议拆分顺序与前置

1. 支持/配置布局Q07/Q18/Q29/Q40/Q44–Q46；仅有限文件定义分类，不展开全仓依赖。
2. 句柄Q21–Q23及表Q04/Q43，再连接Q09/Q10和API Q02/Q38。
3. 批/通道Q06/Q03/Q42，再分区/线程/调度Q26–Q28/Q41及合成Q08/Q11/Q39。
4. 资源桥Q37、生成Q15/Q16与glyph Q19；inl与实际包含者去重。
5. 绘制/遍历/边界/3D及目标，最后缓存Q47–Q49与外部设备/资源切片汇合。

以上是未来排程前置，不是当前可执行小批；每组完整详细方法清单完成后才按1类或1–5方法切片，复杂方法单独。
跨组依赖闭环先记录状态/签名引用，不以一个环为由扩大为整模块语义审查。

## 阶段一未决与交付门

- revision/hash、官方二进制绑定Unknown；影响后续可复现身份，不伪造冻结结论。
- 86个NE内容分类、全部详细方法、生成inl包含者/分支去重、候选直接对应均待证；方法分母Unknown。
- 生成输出3项保留ABI/协议与可执行定义追踪，不默认排除；B/D支持项仍在文件分母和唯一队列。
- 阶段一文件规划91/91、51组齐备，Stage1PlanReady；不宣称方法覆盖或已审。
- 全部模块阶段一完成且M13根对账后门才可打开；现在GateClosed。
- 所有构建/测试/终端/脚本/发布/运行/Native对照未执行，无artifacts操作，无子委派、无源码修改。
- 唯一下一任务M03阶段一：core/resources，不扩展M01或current整理。
