# M09 依赖、风险与证据门

[索引](index.md) · [清单](../../inventory/m09-targets/files-001.md) · [候选](mapping.md) · [队列](queue-001.md)
以下为路径/职责推导的待核风险，不是源码行为或缺陷结论；本轮未读取原实现方法体。
全部NeedsEvidence / NotReviewed / GateClosed；类型/方法Unknown / MethodInventoryIncomplete；x86/x64=NotRun。

## 每组风险与前置键

| 键 | 风险与影响 | 正式小批前置及证据需求 |
|---|---|---|
| A | 项目条件、PCH宏、聚合可见性、架构分支与配置 | 先T07/M05项目与T03/M14 PCH合同；只读核导入、包含、条件与消费者，不执行项目或脚本 |
| B | 基础目标状态、COM引用、失败返回、线程/重入、设备失效与释放 | 先A与M08设备/资源合同、M11锁/分配；补创建/拥有/借用/失效/销毁边界及HRESULT传播 |
| L | layer栈、clip/alpha、临时目标、状态保存/恢复及失败回滚 | 先B及M03资源、M06效果；h/inl实际定义去重，嵌套/空层/提前失败分别取证 |
| G | 有限边界、裁剪、坐标/矩阵、舍入/溢出/非有限值及对象恢复 | 先B、M04几何/变换及M05软件消费合同；先明确输入空间与输出合同，再拆操作族；不凭FEB缩写推断已知算法 |
| D | desktop/HWND、多显示器、DPI、resize/present、设备切换及部分失败 | 先B与M08目标后端、M02调度、M10系统边界；补选择/枚举/重定向/呈现及设备代际证据 |
| I | meta聚合/迭代、多目标索引、空集合/dummy、部分完成、位图同步与所有权 | 先B/D及M03位图合同；补集合生命周期、迭代边界、临时调整恢复及跨后端失败传播 |

## 跨模块物理owner边界

| 边界 | 合同及动作 |
|---|---|
| M02 core/uce | 调度/命令与目标消费者；原方法留M02，交叉链接而不复制 |
| M03 core/resources | 位图/画刷/资源实现与失效；本模块只持目标侧合同 |
| M04 geometry / M05 raster | shape、矩阵、bounds、clip及软件绘制；源算法留其owner |
| M06 effects / M07 glyph | layer/效果与文字消费者依赖，不因目标调用转移原方法 |
| M08 hw / DirectXLayer | 硬件目标、swapchain、设备/资源与回退；本地基础/meta原文件仍归M09，不能按功能重分 |
| M10 ABI | core/api、core/dll、core/control及include（排除Generated/processed）；唯一下一阶段一范围，本轮不展开 |
| M11 foundation | 引用、锁、内存、系统调用、错误及共享类型；逐架构核布局与寿命 |
| M12 generation / M13 support | 关联生成源及最终根对账；不能凭名称排除或吞入未归属文件 |
| ExternalReference | Windows HWND/GDI、COM、D3D及桌面/驱动；仅待核外部边界，版本、调用点、许可证和适用条件未确认，不复制SDK实现到本模块分母 |

## 分类、去重和未知项

- 两原根完整枚举33文件/0子目录，无Generated/processed子树，无物理排除；这不证明所有文件均手写。
- NE31来源/执行角色待核，B2项目角色来自实际文件名；第三方/生成确认数Unknown，无证据不排除、不自动计入手写算法分母。
- RTLayer.h与RTLayer.inl是两个物理文件、一个逻辑组；纯声明、可执行内联、模板定义及实例化须按实际定义去重，不能按include次数计方法。
- 五个metaadjust头均独立组，不以头扩展名当零方法；自由函数、构析、运算符、宏/模板及条件变体待详细枚举。
- precomp及聚合头保留配置/可见性合同；项目不等于运行证据，队列不意味着已核项目项覆盖。
- revision/hash、候选dirty、官方二进制与源码对应、SDK/GPU/runtime身份仍Unknown / NeedsEvidence，未冻结、未继承历史绿。

## 续接前最终确认

已回读本页全部依赖/边界与queue-001：targets12/meta21=33文件、7+14=21组；支持项目、PCH、聚合头、inl均保留。
M10承接的是跨模块ABI合同，不把M09原方法或候选文件重复计入M10分母；未知项与所有证据门不变。

## 门与权限

全部模块阶段一及M13根对账前第二阶段GateClosed；正式小批前补完整签名/实际定义/调用者/条件与去重证据。
之后每批一类或1–5方法、复杂方法单独、大类续拆；来源不明和对应未定位处保持NeedsEvidence。
第三阶段修复另派；ARM64范围NA非Passed；finding=NoneRecorded不是无缺陷。
本轮只读结构/规则及候选文件名定位并写Docs，无子委派、终端、脚本、运行、构建、测试、发布、源码修改或artifacts整理。
