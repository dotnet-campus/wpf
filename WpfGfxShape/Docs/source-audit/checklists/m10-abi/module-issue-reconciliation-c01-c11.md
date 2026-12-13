# M10 C01–C11 问题与待证双向对账

[原组账](checklist-002.md#c01-task) · [模块差集](module-candidate-issue-difference.md) · [唯一动态](../../reviews/m01-av/index.md#m10-module-static-verification-next)。按原组的 P 包边界核对 `NeedsEvidence`、未证措辞和编号；只回读命中和归口，不复审行为。C01–C11 编号式待证未命中，`issues/` 仅见 [M01-AV-I006](../../issues/m01-av/M01-AV-I006.md) 的跨模块引用，均不是无问题的证据。表中组号是 `M10-S2-` owner 后缀；各包从原组进入，按下列问题回查该组。所有行仍开放。

<a id="c01-c04-issues"></a>
## C01–C04：入口、出口、托管包装与 DEF

[Control 构建支持余差](c01-c04-c08-c10-c11-control-build-delta.md)已处置 C01、C04–C08、C10–C11 的 8 包／8 簇仓内前置；表中对应静态取证不再领取，产物与运行留原簇。C02/C03/C09 直接合同另见 [四出口证据](c02-c03-c09-control-access-lifetime-delta.md)：C02、C03 导入/接入与 P15/P17、C09-P02–P04 共 7 簇的限定静态余边已处置，不关闭正式簇；P14/P07 的字段布局不在该结转内，另由[布局、渲染与着色证据](c03-c09-control-layout-render-flags-delta.md)与 C03-P03/P04、P05/P06/P16 及 C09-P06 共 5 簇处置；C03-P07–P13 与 C09-P01/P05 的 4 簇见[统计生产及复位](c03-c09-control-statistics-delta.md)。C 域 24 簇的限定静态处置均有回链，正式待证保留。

| 原组 | 原待证及影响 | 下一只读静态动作 | 正式递延 |
|---|---|---|---|
| [C01](checklist-002.md#c01-task) | [P01](c01-p01-control-entry.md#L7-L9)／[处置](c01-control-entry-static-closure.md#c01-disposition)：入口符号、CRT 与候选职责；有限未命中不判缺实现 | 从 C06 编译／入口声明追 CRT 桩与候选生成接线 | 实际编译项、x86/x64 入口及加载职责 |
| [C02](checklist-002.md#c02-task) | [P01](c02-p01-control-exports.md#L12-L14)：四包装的 ABI、失败出参及寿命；K8 同名未定位不是 CandidateOnly | 对照四签名、C04 DEF、C03 导入及 C09 生产边，补同责候选映射 | 真实出口绑定、封送及失败与寿命等价 |
| [C04](checklist-002.md#c04-task) | [P01](c04-p01-control-def.md#L12)：四个名字不能代替真实出口或修饰名 | 核 DEF→C06 链接声明→C02 四定义的文本配对 | 冻结的链接输入、PE 名及修饰、入口绑定及封送 |

以下八行均回 [C03 原组](checklist-002.md#c03-task)。P19 是归口，不替代逐包待证；C02 保留原包装、C04 保留 DEF、C09 保留原生内部状态。

| 原待证段 | 未证影响与下一只读静态动作 | 正式递延 |
|---|---|---|
| [P01](c03-p01-managed-attach.md#L11-L15)／[P02](c03-p02-managed-factories.md#L13-L15)／[P18](c03-p18-import-export-marshalling.md#L12)／[P19](c03-p19-source-reconciliation.md#L7) | 核程序集纳入与 checked 属性声明、四项导入和 C02/C04 签名；沿两阶段 Attach 查失败清理和句柄所有者 | 实际程序集／加载、x86/x64 布尔／句柄／出参封送、失败清理 |
| [P03](c03-p03-backbuffer-dirty-region.md#L12)／[P04](c03-p04-translucency-alpha.md#L10) | 背缓冲、脏区、透明／alpha：配对字段槽和真实读写路径 | 在用布局、绑定、并发借用及渲染结果 |
| [P05](c03-p05-software-fallback.md#L10)／[P06](c03-p06-fant-draw3d.md#L10)／[P16](c03-p16-recolor-flag.md#L7) | 软回退、着色、缩放和 3D：逐读边核标志语义；异名同槽不等于启动回退 | 实际偏移、选支、同步与效果 |
| [P07](c03-p07-frame-composition-metrics.md#L9)／[P08](c03-p08-triangle-metrics.md#L9)／[P09](c03-p09-filled-pixel-metrics.md#L9)／[P10](c03-p10-texture-update-metrics.md#L9) | 帧、三角、像素和纹理计数：追原生生产者、单位、周期和清零边 | checked 转换、并发取样、更新／复位和借用 |
| [P11](c03-p11-video-memory-metrics.md#L9)／[P12](c03-p12-render-target-counts.md#L8)／[P13](c03-p13-intermediate-target-max.md#L10) | 显存、目标数与中间目标极值：追统计范围、单位和 C09 更新边 | 实际溢出、极值周期、复位、布局与借用 |
| [P14](c03-p14-shared-layout.md#L13) | 30 个声明槽不是有效 ABI；分清原生版本前缀、payload 与异名字段读写边 | 实际 pack、大小、出参基址、偏移和生产绑定 |
| [P15](c03-p15-data-pointer-borrow.md#L12) | 追 `_data`→`_pFile` 到 C09 解除映射，核 SafeHandle 保活及释放边 | 跨调用 GC／并发借用、字段同步和实际封送 |
| [P17](c03-p17-section-name-version.md#L9) | 追 `MilCore-` 节名提供方与 C09 创建／附着／探查边，区分探查与能附着 | 实际节名解析、兼容性、绑定和封送 |

<a id="c05-c11-issues"></a>
## C05–C11：工程、PCH、资源与 util

| 原组 | 原待证及下一只读静态动作 | 正式递延 |
|---|---|---|
| [C05](checklist-002.md#c05-task) | [P01](c05-p01-control-resource.md#L7)：追 `NativeVersion.rc` 生产／外部输入与 RC 搜索边；D03 只交叉引用 | 实际输入身份、版本值和目标资源 |
| [C06](checklist-002.md#c06-task) | [P01](c06-p01-control-project.md#L8)／[处置](c06-control-dll-project-static-closure.md#c06-disposition)：追属性导入、入口、编译项、资源和 C11 引用，区分本体与继承声明 | 平台求值、真实编译／资源／库、链接器入口和 DEF |
| [C07](checklist-002.md#c07-task) | [P01](c07-p01-control-pch.md#L7)：对照两个字面包含消费者与 C06 编译声明，不推定启用 PCH | 生效编译项、SDK／共享头、宏和 PCH 创建、消费与产物 |
| [C08](checklist-002.md#c08-task) | [P01](c08-p01-control-common.md#L6)：追公共头解析及覆盖顺序到 `IFCW32` 消费 | 生效配置、宏展开及产物绑定 |
| [C10](checklist-002.md#c10-task) | [P01](c10-p01-util-pch.md#L7)：从 C11 声明核同头创建、消费与继承覆盖，不合并 C07 | 实际头搜索、宏、选项和 PCH 产物 |
| [C11](checklist-002.md#c11-task) | [P01](c11-p01-util-project.md#L7)／[处置](c11-control-util-project-static-closure.md#c11-disposition)：追 `WpfGraphicsDir` 和 GUID 到控制及主 DLL 的两条静态引用 | 属性求值、库输出身份及两侧实际链接／导出 |

以下七行均回 [C09 原组](checklist-002.md#c09-task)，只登记原生 util 责任；C03 是读取方，不复计。

| 原待证段 | 未证影响与下一只读静态动作 | 正式递延 |
|---|---|---|
| [P01](c09-p01-performance-counter.md#L12) | 追 QPC 调用顺序、读数失败及溢出消费 | 实际计时、失败和同步 |
| [P02](c09-p02-control-init.md#L8) | 追映射创建输入、访问控制与清理链 | 系统状态、生效布局和清理 |
| [P03](c09-p03-attach-probe.md#L8) | 对照探查和后续附着的映射大小／访问路径 | 实际访问、平台宏和清理 |
| [P04](c09-p04-control-lifetime.md#L12) | 追创建／附着失败后的分配、释放和指针交接 | 跨侧借用寿命、错误现场和布局 |
| [P05](c09-p05-per-frame-counters.md#L8) | 追帧更新、清零和托管复位消费 | 对齐、并发与复位协议 |
| [P06](c09-p06-argb-tint.md#L5) | 追颜色别名及调用者缓冲区长度、行距 | 生效布局和着色调用合同 |
| [P07](c09-p07-native-layout-reconciliation.md#L7) | 核版本包装和 payload 区分，配对 C03 声明及跨进程访问边 | 有效类型偏移、大小保证、同步与释放 |

**有限闭合集：** C01–C04 22 包／11 簇；C05–C11 13 包／13 簇。合计 **11 组／35 包／24 个开放追踪簇**，每个 P 包有归口，每行都回原 owner；静态父项不是额外问题。只清除所列文档回链差集，不清除实际待证、候选差集或模块完整分母；方法 +0／+0，四格 `NotRun`，`Stage3=GlobalLocked`。
