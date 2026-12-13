# M10 A16／D01–D07 问题与待证双向对账

[模块差集](module-candidate-issue-difference.md) · [权威账](index.md) · [唯一续接](../../reviews/m01-av/index.md#m10-module-static-verification-next)。只闭合所列文档的回链，不关闭任何待证。按原组账列出的证据包核对；在 M10 证据目录查待证标记、ID 和措辞后仅回读命中段及归口。`issues/` 的 M10 命中 [M01-AV-I006](../../issues/m01-av/M01-AV-I006.md) 是跨模块支持引用，不接管本表项目，也不以未命中证明无问题。A16/D01–D07 未命中独立编号；Pxx 是证据包编号，不是问题 ID。

<a id="a16-issues"></a>
## A16：显式出口、流槽及宏内联

**正向入口及共同 owner：** [M10-S2-A16 原组](checklist-001.md#a16-task) → P14–P47 → 本表。每条反向由所列原待证段回到该组；不把映射和发现两种状态拆成两个问题。表中下一动作是可先用只读文本补的边，不能替代正式证据。各行均开放：实际配置、x86/x64 导入／导出、ABI、绑定及行为观察统一正式递延，具体观察边界见各行。

| 原待证段 | 未证影响 | 下一静态取证 |
|---|---|---|
| [P14](a16-p14-refcount.md#L8) | 引用平衡、末次释放及可调用性 | [对象生产与引用/释放静态处置](a16-p14-p15-com-object-delta.md#p14-lifetime)已结转；实际绑定、跨通道平衡、末次释放和回调端点保留待证 |
| [P15](a16-p15-query.md#L8) | 接口身份、成功引用与失败出参 | [实际对象来源、导入调用方和身份静态处置](a16-p14-p15-com-object-delta.md#p15-identity)已结转；实际绑定、外部对象 QI、输出和引用配对保留待证 |
| [P16](a16-p16-factory-target.md#L8) | 工厂槽、枚举、失败出参与释放责任 | [静态交付处置已结转](a16-p16-bitmap-target-delta.md#逐簇静态处置)：枚举、分支、写槽及所有权；产物绑定、实际失败出参与引用平衡留原簇 |
| [P17](a16-p17-factory-media.md#L8) | 分派差异、出参哨兵、媒体／代理所有权 | [静态交付已处置](a16-p17-factory-media-delta.md)：独立导入、工厂路由、失败读槽及代理引用；有效分派、封送及平衡留原正式簇 |
| [P18](a16-p18-load-resource.md#L8) | 宿主资源可读性、大小与指针借用期 | [静态交付已处置](a16-p18-load-resource-delta.md)：主 EXE、失败哨兵和借用边界；有效资源表、实际成功字节和寿命留原正式簇 |
| [P19](a16-p19-get-bitmap.md#L8) | 槽 9、失败临时指针、WIC 身份及引用寿命 | [静态交付已处置](a16-p19-p20-target-consumer-delta.md#p19)：本地槽、失败清理与 WIC 消费；有效槽、外部引用及寿命留原正式簇 |
| [P20](a16-p20-clear.md#L8) | 裁剪布局、精度、清除范围与浮点状态 | [静态交付已处置](a16-p19-p20-target-consumer-delta.md#p20)：本地槽、空裁剪和 x86 条件；有效布局、像素与控制字留原正式簇 |
| [P21](a16-p21-media-lifecycle.md#L8) | 会话转换、字符串、停止／关闭资源与事件 | [静态交付已处置](a16-p21-media-lifecycle-delta.md)：三个原键的直接调用、局部操作及关闭边；有效绑定、时序与实际释放留原簇 |
| [P22](a16-p22-media-position.md#L8) | 时间单位、定位边界与失败写槽 | [静态交付已处置](a16-p22-p23-media-numeric-delta.md)：位置单位、失败槽、调用方与边界；实际定位与可见时点留原簇 |
| [P23](a16-p23-media-double.md#L8) | 参数范围、异常输入、失败后状态 | [静态交付已处置](a16-p22-p23-media-numeric-delta.md)：倍率、音量和平衡的参数、接纳与缓存；实际状态与增益留原簇 |
| [P24](a16-p24-media-bool.md#L8) | 开关效果、布尔封送、查询及失败写回 | [静态交付已处置](a16-p24-p25-media-loading-delta.md#p24)：声明、缓存与写回；实际封送、时序及状态留原簇 |
| [P25](a16-p25-media-progress.md#L8) | UI 进度口径、未知值及失败写槽 | [静态交付已处置](a16-p24-p25-media-loading-delta.md#p25)：双缓存对共用状态槽、失败和直接读值；有效 ABI 和实际进度留原簇 |
| [P26](a16-p26-media-tracks.md#L8) | 轨道判据与失败写回 | [静态交付已处置](a16-p26-p27-media-metadata-delta.md#p26)：音视频判据、写槽、消费者；有效封送及真实轨道状态留原簇 |
| [P27](a16-p27-media-metadata.md#L8) | 未就绪值、尺寸／时长单位及失败槽 | [静态交付已处置](a16-p26-p27-media-metadata-delta.md#p27)：宽高、tick、布局与未就绪边；实际元数据与绑定留原簇 |
| [P28](a16-p28-media-notify.md#L8) | 通知时序、退出排空及引用寿命 | [静态交付已处置](a16-p28-media-notification-delta.md)：通知槽、消费和关闭/释放的直接边；有效绑定、排空及回调时序留原簇 |
| [P29](a16-p29-double-create.md#L8) | 格式、调色板、失败哨兵和构造所有权 | [静态已处置](a16-p29-p32-double-buffer-delta.md#p29)：格式判据、调色板、发布及清理；实际格式/绑定留原簇 |
| [P30](a16-p30-double-back.md#L8) | 背缓冲大小、访问边界与释放配对 | [静态已处置](a16-p29-p32-double-buffer-delta.md#p30)：大小、WIC 持有及释放；实际访问留原簇 |
| [P31](a16-p31-double-dirty.md#L8) | 脏区布局、阈值和重绘覆盖 | [静态已处置](a16-p29-p32-double-buffer-delta.md#p31)：脏区、弹出与完成事件；实际覆盖/失败留原簇 |
| [P32](a16-p32-double-protect.md#L8) | 尺寸／地址、失败转换、旧指针写保护与释放 | [静态已处置](a16-p29-p32-double-buffer-delta.md#p32)：区间、写锁、冻结与寿命；实际保护及有效配置留原簇 |
| [P33](a16-p33-stream-lifetime.md#L8) | 描述符布局、回调保活、反向异常和关闭回收 | [静态已处置](a16-p33-p38-p44-managed-stream-delta.md#p33)：生产、保活与关闭回调；实际布局和回收留原簇 |
| [P34](a16-p34-stream-query.md#L8) | IID、槽、指针身份与引用配对 | [静态已处置](a16-p33-p38-p44-managed-stream-delta.md#p34)：同层查询和取得引用；实际指针/绑定留原簇 |
| [P35](a16-p35-stream-io.md#L9) | 回调短读短写、失败写槽及流布局 | [静态已处置](a16-p33-p38-p44-managed-stream-delta.md#p35)：读写、定位及状态写槽；实际封送/结果留原簇 |
| [P36](a16-p36-stream-mutate.md#L9) | 失败后的数据及读写量、布局与绑定 | [静态已处置](a16-p33-p38-p44-managed-stream-delta.md#p36)：分块复制、计数与设长/提交；实际数据状态留原簇 |
| [P37](a16-p37-stream-capabilities.md#L9) | 锁定／解锁、克隆身份及引用、能力值 | [静态已处置](a16-p33-p38-p44-managed-stream-delta.md#p37)：五槽及托管结果；有效绑定与能力宽度留原簇 |
| [P38](a16-p38-stream-exports.md#L9) | 错误常量、回调布局、调用兼容与失败出参 | [静态已处置](a16-p33-p38-p44-managed-stream-delta.md#p38)：两入口与外部目标边界；有效绑定/失败出参留原簇 |
| [P39](a16-p39-event-create.md#L9) | 事件描述符、回调保活、所有权及失败槽 | [静态已处置](a16-p39-event-proxy-delta.md)：接管分界、通知使用和句柄回收；有效封送、失败与实际时序留原簇 |
| [P40](a16-p40-system-update.md#L9) | 显示参数的并发与代际可见性 | [静态已处置](a16-p40-display-policy-delta.md)：设置触发、显示集发布与候选策略读取；实际并发和显示效果留原簇 |
| [P41](a16-p41-wic-context.md#L9) | 容量查询、失败槽、枚举与实际 WIC 槽 | [静态已处置](a16-p41-wic-color-context-delta.md)：对象来源、探测/类型/EXIF 的直接读写消费；有效 WIC 及封送留原簇 |
| [P44](a16-p44-com-inline.md#L8) | 流内联 COM 身份、槽、末次释放及回调重入 | [静态已处置](a16-p33-p38-p44-managed-stream-delta.md#p44)：三宏键的查询/引用边；实际重入与回收留原簇 |
| [P45](a16-p45-heap-inline.md#L9) | 数组消费、分配失败、堆配对与有效计量 | [静态已处置](a16-p45-p47-remaining-static-delta.md#p45)：单体调用/堆配对与数组限定负证；实际配置、计量与失败留原簇 |
| [P46](a16-p46-placement.md#L7) | 外部存储来源、构造失败匹配释放与堆归属 | [静态已处置](a16-p45-p47-remaining-static-delta.md#p46)：流类 placement 调用限定负证和宏分支；实际有效配置或调用留原簇 |
| [P42](a16-p42-support.md#L9)／[P43](a16-p43-macro-inventory.md#L17)／[P47](a16-p47-reconcile.md#L7) | 有效宏／生成定义去重、原候选映射与出入口身份 | [静态已处置](a16-p45-p47-remaining-static-delta.md#support)：签名去重、PCH 及 `.def`／`.i` 文本链；实际产物和有效绑定留原簇 |

**闭合集：** P14–P41 的 28 个命中段、P44–P46 的 3 个命中段各保留一条回链，P42／P43／P47 共享支持合为一行，合计 **34 包 → 32 个开放追踪簇 → A16**。P47 同时是各行为行的归口，不另造总问题；逐签名框的映射／发现标记回原包，不再立项。[静态父项](a16-api-exports-static-closure.md#a16-disposition)只回链；不把 32 当缺陷数或方法数。该有限文本包集合对本表无遗漏包、无孤行；不推断未登记问题为零。

<a id="d01-d07-issues"></a>
## D01–D07：主 DLL 入口、工程、资源及导出

每行首列连回原 owner 的正式待证框；中列连原包，原包与归并行可往返，跨组共享边不转移责任。左列组号即 `M10-S2-` owner 后缀。以下全部开放。[D02／D04–D07 支持余差](d02-d04-d07-main-dll-support-delta.md)已补其 15 包／8 簇的仓内前置与边界，表中对应静态取证不再领取；未物化产物和运行仍按原簇递延。

| 原组 | 待证段及影响 | 可先补的静态证据 | 正式递延（另行授权） |
|---|---|---|---|
| [D01](checklist-001.md#d01-task) | [P01](d01-p01-entry-inventory.md#L7) 的入口保留项归 [P02](d01-p02-entry-forward.md#L9)／[P03](d01-p03-entry-support.md#L9)：加载入口、初始化、部分失败回滚与退出 | [静态已处置](d01-entry-lifecycle-delta.md)：原入口桩/CRT/生命周期接线、候选生成边界；PCH／工程回 D04／D07 | 实际入口桩、加载绑定与初始化／回滚／退出结果 |
| [D02](checklist-002.md#d02-task) | [P01](d02-p01-dll-sources.md#L7)：历史 `.inc` 消费、外部变量与链接输入缺口 | 查历史 sources 父项、变量提供者及链接消费者，不判弃用 | 生效求值、链接消费及产物 |
| [D03](checklist-002.md#d03-task) | [P01](d03-p01-dll-resource.md#L7-L9)：版本来源、资源路径／宏与 ETW | [静态补证](d03-native-version-producer-delta.md)：仓内 SDK 版本生成调用和 RC 路径已定位，ETW 复用 P01；有效外部目标定义仍待证 | 资源编译输入及原／候选 DLL 的版本／ETW 资源 |
| [D04](checklist-002.md#d04-task) | [P01](d04-p01-dll-pch.md#L10-L12)：头解析、同头创建／消费、传递可见性 | 对读项目导入和显式／隐式宏的声明，列创建和消费端搜索路径 | 生效宏、实际头解析、PCH 配置及产物；工程求值回 D07 |
| [D06](checklist-002.md#d06-task) | [P01](d06-p01-dll-solution.md#L8-L15)：解决方案映射与产物身份 | 保存 x86→Win32 映射和项目独有 arm64 声明；引用／资源／链接回 D07 | 实际解析、配置选取与分格产物身份，不扩大验收架构 |
| [D07](checklist-002.md#d07-task) | [P01](d07-p01-dll-project.md#L8)：导入、入口、静态库、资源与链接输入 | 追导入和条件到项目引用、资源、入口及链接声明；`.def`／`.i` 映射回 D05 | 生效配置与宏、实际编译／资源／链接输入、入口／库解析与 PE |

<a id="d07-issues"></a>
D07 的入口见上表，资源输入归 D03，入口职责归 D01；项目选择与实际链接证据不转嫁给上述 owner。

<a id="d05-issues"></a>
### D05：导出定义和 ABI（owner M10-S2-D05）

[原组](checklist-002.md#d05-task) 的 P01–P11 对应下列四行；[P11](d05-p11-support-reconciliation.md#L9-L13) 是共享归口，不把 106 条文本映射计为问题或实际出口。生产方法本体仍归 A16、Q02 等原 owner。

| 待证段 | 未证影响与下一静态动作 | 正式递延 |
|---|---|---|
| [P01](d05-p01-def-first.md#L7)／[P02](d05-p02-def-tail.md#L7)／[P11 配置](d05-p11-support-reconciliation.md#L11) | 生成条件可能改变条目；保存 `.def`→`.i`→链接声明、`DLL_NAME` 与条件归属，项目导入回 D07 | 生效宏、实际 `.i` 与链接消费 |
| [P03](d05-p03-com-factory-exports.md#L12)／[P04](d05-p04-factory-resource-target.md#L14)／[P05](d05-p05-media-control.md#L17)／[P06](d05-p06-media-state.md#L21)／[P07](d05-p07-buffer-stream-version.md#L16)／[P11 ABI](d05-p11-support-reconciliation.md#L13) | 核引用、工厂、资源、目标、媒体、流、版本的原／候选声明形状，保留 `bool`／`byte`、布局、名称修饰及所有权疑点；回 A16 对应行为簇 | 原／候选绑定、调用约定、布局、失败、回调与引用寿命 |
| [P08](d05-p08-composition-connection.md#L22)／[P09](d05-p09-player-messages-commands.md#L29)／[P10](d05-p10-geometry-tail.md#L41) | 核通道、播放器、命令、几何和渲染策略的签名／消费边；句柄、锁、分区语义与 `PRERELEASE` 归原链，不从同名判等价 | 生效分支、实际调用及消费语义 |
| [P11 出口](d05-p11-support-reconciliation.md#L7-L12)／[候选差集](module-candidate-issue-difference.md#candidateonly两条-k9-线索的文本归属) | 原文本正向无法枚举候选额外出口；须以候选声明全集反向核原组和条件，不用 106 或 K9 的两条代替 | 冻结各架构原／候选 PE、符号修饰与绑定，保留不可用架构证据 |

**闭合集：** D01 三包、D02／D03／D04／D06／D07 各一包、D05 十一包，共 **19 包 → 10 个开放追踪簇 → 7 个原 owner**。所列 19 包无遗漏包，10 行均有原证据和归属；P11 和各正式父项不复计。连 A16 共 **8 组／53 包／42 个开放追踪簇**，不并入已编号待证 60 项。组级覆盖、方法或支持不重复结转；本表不授予正式通过，模块问题与 CandidateOnly 全集仍 `Unknown`，四格 `NotRun`，`Stage3=GlobalLocked`。
