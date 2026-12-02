# M02 组任务001：Q01–Q25

[模块](index.md) · [规则](../rules.md) · [后页](checklist-002.md)
fileId前缀均为M02-；组内集合逐行转录原queue，路径回连模块inventory。Q03 已展开且 43/43 方法静态 Reviewed；Q04 已展开且 8/8 方法静态 Reviewed。Q05 已展开 15 个原定义，15 静态 Reviewed、0 未审。Q06 已展开 16 个原定义，16 静态 Reviewed、0 未审。Q07 已展开 3 个原定义，3 静态 Reviewed、0 未审；Q08 已展开 64 个原定义，8 静态 Reviewed、56 未审。六组正式组门均未勾，本页其余组仍 PendingExpansion / NotReviewed。不创建空方法页或 review。
展开须含自由函数、构析、运算符、模板、宏、内联、匿名体和条件分支，声明/定义/包含者及CandidateOnly去重。审查须记录正常/边界/失败、ABI、所有权、锁/回调/设备寿命和候选调用链。

<a id="q01-expansion-next"></a>
- [ ] M02-S2-Q01 · C · {F001,F002} · [原Q01](../../plans/m02-composition/queue-001.md#L12)
  - [x] [签名及支持项已展开](methods-q01.md)。
  - [ ] [有限审查及正式支持/映射](methods-q01.md)：[局部静态对账](methods-q01.md#q01-reconciliation)已交付，正式处置待证。
  - [ ] 方法/review/问题待证及父状态文档同步，实际回读。
<a id="q02-expansion-next"></a>
- [ ] M02-S2-Q02 · A · {F003} · [原Q02](../../plans/m02-composition/queue-001.md#L13)
  - [x] [签名及支持项已展开](methods-q02.md)。
  - [ ] [有限审查及正式支持/映射](methods-q02.md)：[局部静态对账](methods-q02.md#q02-reconciliation)及 [B27/B28 所有权合同](methods-q02.md#q02-glyph-buffer-disposition)已静态落账，正式处置待证。
  - [ ] 方法/review/问题待证及父状态文档同步，实际回读。
<a id="q03"></a>

- [ ] M02-S2-Q03 · A · {F004,F005} · [原 Q03](../../plans/m02-composition/queue-001.md#L14) · [F004 签名与有限批](methods-q03.md) · [F005 签名与支持项](methods-q03-f005.md)
  - [x] 已展开 43 个唯一定义（25+18）；声明去重、配置/候选近邻及有限批顺序已登记，复杂方法独占。
  - [x] 组方法账完结：静态 Reviewed 43/43、未审 0；[F004 25/25](methods-q03.md)、[F005 18/18](methods-q03-f005.md)已勾并链接报告，末批仅 [F005:M013–M014 `Zombie` / `Disconnect`](methods-q03-f005.md#zombie-disconnect-next)。
  - [x] 方法签名、报告、待证及父状态已同步；唯一续接见[权威索引](../../reviews/m01-av/index.md#stage2-evidence-blocker)。
  - [ ] 正式验收：[全组支持最终处置及候选映射验收待证](methods-q03-f005.md#pending-evidence)未闭，正式组门保持未勾。
<a id="q04"></a>

- [ ] M02-S2-Q04 · A · {F006,F007} · [原 Q04](../../plans/m02-composition/queue-001.md#L15) · [签名与支持项](methods-q04.md)
  - [x] 已展开 8 个唯一定义、声明去重、支持项登记及有限批拆分。
  - [x] M001–M008 共 8/8 [独立签名框](methods-q04.md)已静态 Reviewed；未审 0，不代表等价或验收。
  - [x] 方法签名、review、待证和父状态已同步；唯一续接见[动态索引](../../reviews/m01-av/index.md#stage2-evidence-blocker)。
  - [ ] 正式验收：[支持最终处置及映射待证](methods-q04.md#pending-evidence)未闭，正式组门保持未勾。
<a id="q05"></a>
<a id="q05-expansion-next"></a>

- [ ] M02-S2-Q05 · C · {F008,F009} · [原 Q05](../../plans/m02-composition/queue-001.md#L16) · [签名与支持项](methods-q05.md)
  - [x] 原定义展开已交付：15 个去重定义（F008 5 + F009 10），已登记定义行、条件、支持、C6 近邻与有限批；不再是 PendingExpansion。
  - [x] 静态方法审查：15/15 Reviewed、0 未审（F008 5/5、F009 10/10）；末次方法批为 [F009:M007/M010 两条 `Top` 转发](methods-q05.md#top-forwarders-next)。
  - [x] [组级静态交付与待证文档对账](../../reviews/m02-composition/M02-Q05-static-evidence-reconciliation.md)：物理清单、原队列、15 个签名及其报告、待证与父状态已同步；只完成文档交付，不关闭支持/映射验收。续接见[唯一动态索引](../../reviews/m01-av/index.md#stage2-evidence-blocker)。
  - [x] [F008–F009 构建与 PCH 包含链静态补证](../../reviews/m02-composition/M02-Q05-build-include-support.md)已交付并全文回读；仅证项目/包含文本，Win32 与 x64 实际配置、PCH 和预处理待证。
  - [x] [F009 成员、计量与堆静态补证](../../reviews/m02-composition/M02-Q05-F009-member-meter-heap-support.md)已交付并全文回读；实际计量/堆绑定、初始化/关闭、故障触发及双架构布局仍待证。
  - [x] [F008 原生矩形合同静态补证](../../reviews/m02-composition/M02-Q05-F008-rectangle-contract-support.md)已交付并全文回读；仅证交集和有限极值哨兵的直接源码合同，实际数值与目标配置仍待证。
  - [x] [F008 `Verify` 宏诊断静态补证](../../reviews/m02-composition/M02-Q05-F008-verify-diagnostic-support.md)已交付并全文回读；仅证两个消费点与直接分支，Win32/x64 实际选择及诊断分别待证。
  - [x] [F008 `THR` / `IFC` / `RRETURN` 静态补证](../../reviews/m02-composition/M02-Q05-F008-hresult-macro-support.md)已交付并全文回读；仅证三个消费点与直接宏分支，实际目标预处理、诊断及故障传播分别待证。
  - [x] [F008:M003 `PushExact` 有限映射取证](../../reviews/m02-composition/M02-Q05-F008-push-exact-mapping.md)已交付并全文回读；原生精确入栈已定位，C6 同职责原值提交仍待证，Q25 未开。
  - [ ] 正式验收：[支持最终处置与候选映射](methods-q05.md#pending-evidence)待证；四格 NotRun，Stage3GlobalLocked。
<a id="q06"></a>

- [ ] M02-S2-Q06 · A · {F010,F011} · [原 Q06](../../plans/m02-composition/queue-001.md#L17) · [签名与支持项](methods-q06.md)
  - [x] 已展开 16 个去重定义（F010 5 + F011 11，含 6 个宏生成运算符）；条件、声明、支持项、C2/C3 和有限批已登记。
  - [ ] 静态审查及支持处置：方法账 16/16 Reviewed、0 未审；F010 M001–M005、F011 M001–M011 的[独立签名](methods-q06.md)已勾，支持处置尚未完成。
  - [ ] [末批 F011:M006 报告](../../reviews/m02-composition/M02-F011-M006.md)、[`IMilBatchDevice::SubmitBatch` 声明支持报告](../../reviews/m02-composition/M02-Q06-SubmitBatch-support.md)及[构建与包含支持短账](../../reviews/m02-composition/M02-Q06-build-include-support.md)已交付；[计量与堆支持短账](../../reviews/m02-composition/M02-Q06-meter-heap-support.md)已交付并全文回读。[常量、类型与布局支持短账](../../reviews/m02-composition/M02-Q06-constants-types-layout-support.md)已交付并全文回读。实际配置、堆绑定、运行行为及 x86/x64 ABI/布局仍待证；[支持与待证文档对账](methods-q06.md#support-evidence-reconciliation-next)已交付，不代表正式支持处置或验收，唯一续接见[权威索引](../../reviews/m01-av/index.md#stage2-evidence-blocker)。
  - [ ] 正式验收：[支持最终处置及候选绑定待证](methods-q06.md#pending-evidence)，组门保持未勾。
<a id="q07"></a>

- [ ] M02-S2-Q07 · F · {F012} · [原 Q07](../../plans/m02-composition/queue-001.md#L18) · [签名与支持](methods-q07.md)
  - [x] 已展开 3 个唯一定义及独立签名框，已登记内联/配置、候选入口并拆为 1＋2 两个有限批。
  - [x] 静态方法审查：3/3 Reviewed、0 未审；[M001 构造与默认状态](../../reviews/m02-composition/M02-F012-M001.md)为前次交付，[M002/M003 策略读写报告](../../reviews/m02-composition/M02-F012-M002-M003.md)已落盘并全文回读，[两条独立签名](methods-q07.md#policy-accessors-batch)已勾。
  - [ ] [支持与映射最终处置](methods-q07.md#pending-evidence)及正式验收待证；唯一续接见[动态索引](../../reviews/m01-av/index.md#stage2-evidence-blocker)。
<a id="q08"></a>

- [ ] M02-S2-Q08 · B · {F013,F014} · [原 Q08](../../plans/m02-composition/queue-001.md#L19) · [展开与支持](methods-q08.md)
  - [x] 签名/定义/条件及去重已登记：F013 45、F014 19（含 8 宏生成）；64 个独立签名拆为 48 个有限批，复杂方法独占。
  - [x] 静态逐方法审查 64/64，余 0；[B01 / F013:M001 构造](methods-q08-f013.md#construction-next)、[B02 / F013:M003 初始化](methods-q08-f013.md#initialization-next)、[B03 / F013:M002 析构](methods-q08-f013.md#destruction-next)、[B04 / F013:M041 关闭](methods-q08-f013.md#shutdown-next)、[B05 / F013:M042 通知表释放](methods-q08-f013.md#notification-release-next)、[B06 / F013:M034 通道接入](methods-q08-f013.md#channel-attach-next)、[B07 / F013:M035 通道拆离](methods-q08-f013.md#channel-detach-next)、[B08 / F013:M036 通道查询](methods-q08-f013.md#channel-query-next)、[B09 / F013:M004 分区命令入口](methods-q08-f013.md#partition-command-next)、[B10 / F013:M005 命令批入口](methods-q08-f013.md#command-batch-next)、[B11 / F013:M020 策略命令](methods-q08-f013.md#policy-command-next)、[B12 / F013:M021 通知登记](methods-q08-f013.md#notification-registration-next)、[B13 / F013:M022 销毁通道资源](methods-q08-f013.md#destroy-channel-resources-next)、[B14 / F013:M023 同步刷新命令](methods-q08-f013.md#sync-flush-next)、[B15 / F013:M024 删除资源](methods-q08-f013.md#delete-resource-next)、[B16 / F013:M025 创建资源](methods-q08-f013.md#create-resource-next)、[B17 / F013:M026 复制句柄](methods-q08-f013.md#duplicate-handle-next)、[B18 / F013:M027 查询能力](methods-q08-f013.md#request-tier-next)、[B19 / F013:M028 垂直同步命令](methods-q08-f013.md#vblank-sync-mode-next)、[B20 / F013:M029 呈现通知命令](methods-q08-f013.md#notify-present-next)、[B21 / F013:M030 字形命令](methods-q08-f013.md#glyph-run-create-next)、[B22 / F013:M031 HWND 目标命令](methods-q08-f013.md#hwnd-target-create-next)、[B23 / F013:M032 通用目标命令](methods-q08-f013.md#generic-target-create-next)、[B24 / F013:M044 资源释放](methods-q08-f013.md#release-resource-next)、[B25 / F013:M009 合成入口](methods-q08-f013.md#compose-next)、[B26 / F013:M008 合成处理](methods-q08-f013.md#process-composition-next)、[B27 / F013:M006 视频开始](methods-q08-f013.md#begin-process-video-next)、[B28 / F013:M007 视频结束](methods-q08-f013.md#end-process-video-next)、[B29 / F013:M014–M015 视频登记与移除](methods-q08-f013.md#video-registration-next)、[B30 / F013:M016–M017 管理器借用访问](methods-q08-f013.md#manager-access-next)、[B31 / F013:M010 渲染](methods-q08-f013.md#render-next)、[B32 / F013:M033 垂直同步等待](methods-q08-f013.md#wait-vblank-next)、[B33 / F013:M013 呈现](methods-q08-f013.md#present-next)、[B34 / F013:M011 渲染状态分类](methods-q08-f013.md#rendering-status-next)、[B35 / F013:M039 渲染状态处理](methods-q08-f013.md#process-rendering-status-next)、[B36 / F013:M012、M040 通知装配与分发](methods-q08-f013.md#render-notification-next)、[B37 / F013:M043 呈现回告](methods-q08-f013.md#notify-present-listeners-next)、[B38 / F013:M045 等级回告](methods-q08-f013.md#notify-tier-change-next)、[B39 / F013:M018、M019 ETW 登记与移除](methods-q08-f013.md#etw-registration-next)、[B40 / F013:M037 通道刷新](methods-q08-f013.md#flush-channels-next)、[B41 / F013:M038 僵死通知](methods-q08-f013.md#notify-zombie-next)已勾；F013 45/45 仅静态完成；[B42 / F014:M001–M004 常规分配/释放](methods-q08-f014.md#regular-allocation-next)、[B43 / F014:M005–M006 定位分配/释放](methods-q08-f014.md#placement-allocation-next)、[B44 / F014:M007–M008 引用计数转发](methods-q08-f014.md#reference-forwarding-next)、[B45 / F014:M009–M011 封送与时间状态](methods-q08-f014.md#marshal-time-next)、[B46 / F014:M012 工厂引用](methods-q08-f014.md#factory-reference-next)、[B47 / F014:M013、M014、M016 组件及设备状态](methods-q08-f014.md#component-state-next)、[B48 / F014:M015、M017–M019](methods-q08-f014.md#resource-state-next)已勾；仅静态方法完成。
  - [ ] [支持与候选映射验收](methods-q08.md#pending-evidence)待证；[局部静态对账](../../reviews/m02-composition/q08-static-reconciliation.md)已交付，正式组门保持未勾，唯一续接见[权威索引](../../reviews/m01-av/index.md#stage2-evidence-blocker)。
<a id="q09-expansion-next"></a>

- [ ] M02-S2-Q09 · A · {F015,F016} · [原Q09](../../plans/m02-composition/queue-001.md#l20) · [Inventory](../../inventory/m02-composition/files-001.md#l27)
  - [x] [签名、定义、条件与去重](methods-q09.md)已展开：F015 12＋F016 12，24 个签名、16 批，复杂方法独占。
  - [x] 静态逐方法审查 24/24，余 0；[B01 / F015:M001 构造](methods-q09.md#constructor-next)、[B02 / F015:M003 工厂](methods-q09.md#connection-factory-next)、[B03 / F015:M004 初始化](methods-q09.md#client-transport-init-next)、[B04 / F016:M010–M012 封送及句柄](methods-q09.md#marshal-handles-next)、[B05 常规分配/释放](methods-q09.md#connection-regular-allocation-next)、[B06 定位分配/释放](methods-q09.md#connection-placement-next)、[B07 COM 引用转发](methods-q09.md#connection-com-ref-next)、[B08 接口查询](methods-q09.md#connection-query-interface-next)已勾；F016 12/12 仅静态方法完成；[B09 通道创建](methods-q09.md#create-channel-next)、[B10 创建辅助](methods-q09.md#create-channel-helper-next)、[B11 同步刷新](methods-q09.md#synchronize-channel-next)、[B12 提交与分区呈现](methods-q09.md#submit-present-next)、[B13 反向通知](methods-q09.md#post-message-client-next)、[B14 通道销毁](methods-q09.md#destroy-channel-next)、[B15 关闭传输](methods-q09.md#shutdown-transport-next)、[B16 析构](methods-q09.md#connection-destruction-next)已勾；仅静态方法完成。
  - [ ] [支持与映射最终处置](methods-q09.md#pending-evidence)及正式验收待证；[局部对账](../../reviews/m02-composition/q09-static-reconciliation.md)已交付。
<a id="q10-expansion-next"></a>

- [ ] M02-S2-Q10 · A · {F017,F018} · [原Q10](../../plans/m02-composition/queue-001.md#L21) · [Inventory](../../inventory/m02-composition/files-001.md#L29)
  - [x] [完整签名与支持](methods-q10.md)已展开：F017 15＋F018 9，24 签名、16 有限批。
  - [x] 静态逐方法审查 24/24，余 0；[B01 构造](methods-q10.md#context-constructor-next)、[B02 分配释放](methods-q10.md#context-regular-allocation-next)、[B03 定位分配与释放](methods-q10.md#context-placement-next)、[B04 COM 引用](methods-q10.md#context-com-ref-next)、[B05 接口查询](methods-q10.md#context-query-interface-next)已勾。F018 9/9 仅静态方法完成；[B06 查表借用](methods-q10.md#context-borrowed-lookup-next)、[B07 分区归属](methods-q10.md#owning-composition-next)、[B08 表槽关联](methods-q10.md#assign-channel-table-next)、[B09 开通频道](methods-q10.md#context-open-channel-next)、[B10 批提交与回告](methods-q10.md#context-submit-notify-next)、[B11 根分区合成](methods-q10.md#context-present-all-next)、[B12 清理记录器](methods-q10.md#context-ensure-recorder-next)、[B13 强制关闭](methods-q10.md#context-forced-close-next)、[B14 普通关闭](methods-q10.md#context-close-channel-next)、[B15 全频道关闭](methods-q10.md#context-shutdown-all-next)、[B16 表释放与析构](methods-q10.md#context-removal-destruction-next)已勾；仅方法静态完成。
  - [ ] [支持与映射最终处置](methods-q10.md#pending-evidence)及正式验收待证；[局部对账](../../reviews/m02-composition/q10-static-reconciliation.md)已交付。
<a id="q11-expansion-next"></a>

- [ ] M02-S2-Q11 · B · {F019,F020} · [原Q11](../../plans/m02-composition/queue-001.md#L22) · [Inventory](../../inventory/m02-composition/files-001.md#L31)
  - [x] [完整签名与支持](methods-q11.md)已展开：F019 15＋F020 8，23 个签名、18 个有限批。
  - [x] 静态逐方法审查 23/23，余 0；[B01 构造](methods-q11.md#cross-thread-constructor-next)、[B02 工厂](methods-q11.md#cross-thread-factory-next)、[B03 常规分配与释放](methods-q11.md#cross-thread-allocation-next)、[B04 定位分配与释放](methods-q11.md#cross-thread-placement-next)、[B05 引用转发](methods-q11.md#cross-thread-ref-next)已勾。F020 8/8 仅静态方法完成；[B06 提交与拒绝](methods-q11.md#cross-thread-submit-next)、[B07 原子入队](methods-q11.md#cross-thread-enqueue-next)、[B08 请求额外合成](methods-q11.md#cross-thread-schedule-next)、[B09 队列交接](methods-q11.md#cross-thread-pending-next)、[B10 批处理](methods-q11.md#cross-thread-process-batches-next)、[B11 合成开始](methods-q11.md#cross-thread-begin-next)、[B12 合成结束](methods-q11.md#cross-thread-end-next)、[B13 僵死分区处理](methods-q11.md#cross-thread-zombie-next)、[B14 待处理批排空](methods-q11.md#cross-thread-release-pending-next)、[B15 停机钩子](methods-q11.md#cross-thread-shutdown-next)、[B16 析构](methods-q11.md#cross-thread-destructor-next)、[B17 诊断初始化](methods-q11.md#cross-thread-dbg-init-next)、[B18 性能采集](methods-q11.md#cross-thread-performance-next)已勾；仅方法静态完成。
  - [ ] [支持与映射最终处置](methods-q11.md#pending-evidence)待证；[局部对账](../../reviews/m02-composition/q11-static-reconciliation.md)已交付。
<a id="q12-expansion-next"></a>

- [ ] M02-S2-Q12 · C · {F021,F022} · [原Q12](../../plans/m02-composition/queue-001.md#L23) · [Inventory](../../inventory/m02-composition/files-001.md#L33)
  - [x] [签名与支持](methods-q12.md)已展开：F021 16＋F022 10，26 签名、14 有限批。
  - [x] 静态逐方法审查 26/26，余 0；[B01 构造](methods-q12.md#dirty-region-constructor-next)、[B02 初始化](methods-q12.md#dirty-region-init-next)、[B03 常规分配与释放](methods-q12.md#dirty-region-allocation-next)、[B04 定位分配与释放](methods-q12.md#dirty-region-placement-next)、[B05 嵌套禁用与查询](methods-q12.md#dirty-region-disable-next)、[B06 空性与计数](methods-q12.md#dirty-region-empty-count-next)、[B07 面积与开销槽](methods-q12.md#dirty-region-area-overhead-next)已勾；F022 10/10 仅方法静态完成；[B08 合并计算](methods-q12.md#dirty-region-union-next)、[B09 开销刷新](methods-q12.md#dirty-region-update-overhead-next)、[B10 增加区域](methods-q12.md#dirty-region-add-next)、[B11 解析区域](methods-q12.md#dirty-region-resolve-next)、[B12 矩形扩边](methods-q12.md#dirty-region-inflate-next)、[B13 帧统计](methods-q12.md#dirty-region-frame-stats-next)、[B14 析构](methods-q12.md#dirty-region-destruction-next)已勾；仅方法静态完成。
  - [ ] [支持与映射最终处置](methods-q12.md#pending-evidence)待证；[局部对账](../../reviews/m02-composition/q12-static-reconciliation.md)已交付。
<a id="q13-expansion-next"></a>

- [ ] M02-S2-Q13 · D · {F023,F024} · [原Q13](../../plans/m02-composition/queue-001.md#L24) · [Inventory](../../inventory/m02-composition/files-001.md#L35)
  - [x] [签名与支持](methods-q13.md)已展开，F023 5＋F024 2，7 签名、4 批。
  - [x] 静态逐方法审查 7/7，余 0；[B01 构造](methods-q13.md#dpi-constructors-next)、[B02 比例](methods-q13.md#dpi-scale-state-next)、[B03 设置上下文](methods-q13.md#dpi-set-context-next)、[B04 查询](methods-q13.md#dpi-query-context-next)已勾；仅方法静态完成。
  - [ ] [支持与映射](methods-q13.md#pending-evidence)最终处置及验收待证；[局部对账](../../reviews/m02-composition/q13-static-reconciliation.md)已交付。
<a id="q14-expansion-next"></a>

- [ ] M02-S2-Q14 · C · {F025,F026} · [原Q14](../../plans/m02-composition/queue-001.md#L25) · [Inventory](../../inventory/m02-composition/files-001.md#L37)
  - [x] [签名与支持](methods-q14.md)已展开：F025 87＋F026 14，101 定义、97 有限批，复杂方法独占。
  - [x] 静态逐方法审查 101/101，余 0；[局部对账](../../reviews/m02-composition/q14-static-reconciliation.md)。[B01 构造](methods-q14-lifecycle.md#drawing-context-constructor-next)、[B02 初始化](methods-q14-lifecycle.md#drawing-context-initialize-next)、[B03 反初始化](methods-q14-lifecycle.md#drawing-context-uninitialize-next)、[B04 工厂](methods-q14-lifecycle.md#drawing-context-factory-next)、[B05 析构](methods-q14-lifecycle.md#drawing-context-destructor-next)、[B06 释放图层](methods-q14-lifecycle.md#drawing-context-release-layers-next)、[B07 开始帧](methods-q14-lifecycle.md#drawing-context-begin-frame-next)、[B08 结束帧](methods-q14-lifecycle.md#drawing-context-end-frame-next)、[B09 当前节点](methods-q14-lifecycle.md#drawing-context-current-visual-next)、[B10 Begin3D](methods-q14-lifecycle.md#drawing-context-begin-3d-next)、[B11 End3D](methods-q14-lifecycle.md#drawing-context-end-3d-next)、[B12 应用渲染状态](methods-q14-lifecycle.md#drawing-context-apply-state-next)、[B13 裁剪边界](methods-q14-lifecycle.md#drawing-context-clip-bounds-next)、[B14 临时变换](methods-q14-lifecycle.md#drawing-context-temporary-transform-next)、[B15 常规分配与释放](methods-q14-lifecycle.md#drawing-context-allocation-next)、[B16 定位分配与释放](methods-q14-lifecycle.md#drawing-context-placement-next)、[B17 类型判定](methods-q14-lifecycle.md#drawing-context-is-of-type-next)、[B18 边界渲染判定](methods-q14-lifecycle.md#drawing-context-is-bounding-next)、[B19 裁剪置脏](methods-q14-lifecycle.md#drawing-context-invalidate-clip-next)、[B20 变换置脏](methods-q14-lifecycle.md#drawing-context-invalidate-transform-next)、[B21 内容边界器](methods-q14-lifecycle.md#drawing-context-content-bounder-next)、[B22 DPI 提供者](methods-q14-lifecycle.md#drawing-context-dpi-provider-next)、[B23 已渲染区域](methods-q14-lifecycle.md#drawing-context-rendered-regions-next)、[B24 默认抗锯齿](methods-q14-lifecycle.md#drawing-context-default-aa-next)已勾。F026 14/14 仅方法静态完成；[B25 绘线](methods-q14-drawing.md#drawing-context-draw-line-next)、[B26 矩形](methods-q14-drawing.md#drawing-context-draw-rectangle-next)、[B27 圆角矩形](methods-q14-drawing.md#drawing-context-draw-rounded-rectangle-next)、[B28 椭圆](methods-q14-drawing.md#drawing-context-draw-ellipse-next)、[B29 几何](methods-q14-drawing.md#drawing-context-draw-geometry-next)、[B30 描边边界](methods-q14-drawing.md#drawing-context-get-stroke-bounds-next)、[B31 笔与画刷](methods-q14-drawing.md#drawing-context-pen-brush-next)、[B32 绘制形状](methods-q14-drawing.md#drawing-context-draw-shape-next)、[B33 填充或描边](methods-q14-drawing.md#drawing-context-fill-or-stroke-next)、[B34 填描求界](methods-q14-drawing.md#drawing-context-fill-and-stroke-bounds-next)、[B35 图像](methods-q14-drawing.md#drawing-context-draw-image-next)、[B36 位图矩形重载](methods-q14-drawing.md#drawing-context-draw-bitmap-source-next)、[B37 裁剪世界边界](methods-q14-drawing.md#drawing-context-clipped-world-bounds-next)、[B38 位图填充](methods-q14-drawing.md#drawing-context-fill-bitmap-next)、[B39 绘图矩形重载](methods-q14-drawing.md#drawing-context-draw-drawing-dest-next)、[B40 视频](methods-q14-drawing.md#drawing-context-draw-video-next)、[B41 位图资源重载](methods-q14-drawing.md#drawing-context-draw-bitmap-resource-next)、[B42 字形](methods-q14-drawing.md#drawing-context-draw-glyph-run-next)、[B43 单参绘图](methods-q14-drawing.md#drawing-context-draw-drawing-next)、[B44 压裁剪](methods-q14-drawing.md#drawing-context-push-clip-next)、[B45 压图像效果](methods-q14-drawing.md#drawing-context-push-image-effect-next)、[B46 压透明度遮罩](methods-q14-drawing.md#drawing-context-push-opacity-mask-next)、[B47 压矩形裁剪](methods-q14-drawing.md#drawing-context-push-clip-rect-next)、[B48 压精确裁剪](methods-q14-drawing.md#drawing-context-push-exact-clip-next)、[B49 登记裁剪状态](methods-q14-drawing.md#drawing-context-push-clip-stack-state-next)、[B50 退裁剪](methods-q14-drawing.md#drawing-context-pop-clip-next)、[B51 压不透明度](methods-q14-drawing.md#drawing-context-push-opacity-next)、[B52 压资源变换](methods-q14-drawing.md#drawing-context-push-transform-resource-next)、[B53 压矩阵](methods-q14-drawing.md#drawing-context-push-transform-matrix-next)、[B54 后乘偏移](methods-q14-drawing.md#drawing-context-push-transform-post-offset-next)、[B55 登记变换状态](methods-q14-drawing.md#drawing-context-push-transform-state-next)、[B56 退变换](methods-q14-drawing.md#drawing-context-pop-transform-next)、[B57 参考线资源](methods-q14-drawing.md#drawing-context-push-guideline-resource-next)、[B58 压参考线帧](methods-q14-drawing.md#drawing-context-push-guideline-frame-next)、[B59 退参考线帧](methods-q14-drawing.md#drawing-context-pop-guideline-next)、[B60 压组合效果](methods-q14-drawing.md#drawing-context-push-effects-next)、[B61 退效果](methods-q14-drawing.md#drawing-context-pop-effects-next)、[B62 创建并填充层](methods-q14-drawing.md#drawing-context-create-fill-layer-next)、[B63 压不修改层](methods-q14-drawing.md#drawing-context-push-no-modification-next)、[B64 压层](methods-q14-drawing.md#drawing-context-push-layer-next)、[B65 退层](methods-q14-drawing.md#drawing-context-pop-layer-next)、[B66 效果变换](methods-q14-drawing.md#drawing-context-setup-effect-transform-next)、[B67 效果纹理限值](methods-q14-drawing.md#drawing-context-effect-texture-limits-next)、[B68 绘制效果层](methods-q14-drawing.md#drawing-context-draw-effect-layer-next)、[B69 绘制普通层](methods-q14-drawing.md#drawing-context-draw-layer-next)、[B70 前置偏移](methods-q14-drawing.md#drawing-context-push-offset-next)、[B71 压渲染选项](methods-q14-drawing.md#drawing-context-push-render-options-next)、[B72 退渲染选项](methods-q14-drawing.md#drawing-context-pop-render-options-next)、[B73 通用退栈](methods-q14-render.md#drawing-context-pop-next)、[B74 绘制视觉树](methods-q14-render.md#drawing-context-draw-visual-tree-next)、[B75 绘制缓存树](methods-q14-render.md#drawing-context-draw-cache-tree-next)、[B76 缓存效果输入](methods-q14-render.md#drawing-context-cache-effect-input-next)、[B77 绘制效果](methods-q14-render.md#drawing-context-draw-effect-next)、[B78 子图前序](methods-q14-render.md#drawing-context-pre-subgraph-next)、[B79 子图后序](methods-q14-render.md#drawing-context-post-subgraph-next)、[B80 压软件过渡层](methods-q14-render.md#drawing-context-push-dummy-layer-next)、[B81 退软件过渡层](methods-q14-render.md#drawing-context-pop-dummy-next)、[B82 效果支持](methods-q14-render.md#drawing-context-check-effect-support-next)、[B83 效果合成模式](methods-q14-render.md#drawing-context-effect-composition-mode-next)、[B84 纯色矩形](methods-q14-render.md#drawing-context-draw-solid-rectangle-next)、[B85 取画刷实现](methods-q14-render.md#drawing-context-get-brush-realizer-next)、[B86 取位图源](methods-q14-render.md#drawing-context-get-bitmap-source-next)、[B87 切换目标](methods-q14-render.md#drawing-context-change-target-next)、[B88 世界变换](methods-q14-render.md#drawing-context-get-world-transform-next)、[B89 借出状态](methods-q14-render.md#drawing-context-get-state-next)、[B90 3D 画刷上下文](methods-q14-render.md#drawing-context-get-3d-brush-next)、[B91 预计算](methods-q14-render.md#drawing-context-pre-compute-next)、[B92 3D 渲染](methods-q14-render.md#drawing-context-render-3d-next)、[B93–B97](methods-q14-render.md#drawing-context-read-control-flags-next)已勾。支持及映射最终处置待证。
  - [ ] 方法/review/问题待证及父状态文档同步，实际回读。
<a id="q15-expansion-next"></a>

- [ ] M02-S2-Q15 · E · {F027} · [原Q15](../../plans/m02-composition/queue-001.md) · [Inventory](../../inventory/m02-composition/files-001.md#L39)
  - [x] [F027 支持清单](methods-q15.md)已展开：Q08/F013:M005 内联 switch，独立方法 0，case 不重计。
  - [ ] [支持分段静态审查](methods-q15.md)：[局部静态对账](methods-q15.md#q15-static-reconciliation)已交付；正式支持处置、生成配置及映射仍待证。
  - [ ] 方法/review/问题待证及父状态文档同步，实际回读。
<a id="q16-expansion-next"></a>

- [ ] M02-S2-Q16 · E · {F028,F029} · [原Q16](../../plans/m02-composition/queue-001.md#L27)
  - [x] [独立签名已展开并去重](methods-q16.md)，工厂复杂项独占。
  - [ ] [有限审查及生成/映射待证](methods-q16.md)：B01/B02 和[局部静态对账](methods-q16.md#q16-reconciliation)已交付；正式支持与映射待证。
  - [ ] 方法/review/问题待证及父状态文档同步，实际回读。
<a id="q17-expansion-next"></a>

- [ ] M02-S2-Q17 · D · {F030} · [原Q17](../../plans/m02-composition/queue-001.md#L28)
  - [x] [独立签名已展开并去重](methods-q17.md)，物理 owner 不转 M04/M10。
  - [ ] [有限审查及支持/映射](methods-q17.md)：已交付[局部静态对账](methods-q17.md#q17-reconciliation)，正式支持与映射待证。
  - [ ] 方法/review/问题待证及父状态文档同步，实际回读。
<a id="q18-expansion-next"></a>

- [ ] M02-S2-Q18 · F · {F031,F032} · [原Q18](../../plans/m02-composition/queue-001.md#L29)
  - [x] [独立签名及支持项已展开](methods-q18.md)。
  - [ ] [有限方法审查及支持/映射](methods-q18.md)：[局部静态对账](methods-q18.md#q18-reconciliation)已交付，正式支持与映射待证。
  - [ ] 方法/review/问题待证及父状态文档同步，实际回读。
<a id="q19-expansion-next"></a>

- [ ] M02-S2-Q19 · E · {F033,F034} · [原Q19](../../plans/m02-composition/queue-001.md#L30)
  - [x] [独立签名、宏及支持项已展开](methods-q19.md)。
  - [ ] [有限审查及支持/映射待证](methods-q19.md)：[局部静态对账](methods-q19.md#q19-reconciliation)已交付，正式处置未勾。
  - [ ] 方法/review/问题待证及父状态文档同步，实际回读。
<a id="q20-expansion-next"></a>

- [ ] M02-S2-Q20 · C · {F035,F036} · [原Q20](../../plans/m02-composition/queue-001.md#L31)
  - [x] [独立签名及支持项已展开](methods-q20.md)。
  - [ ] [有限审查及支持/映射](methods-q20.md)：[局部静态对账](methods-q20.md#q20-reconciliation)已交付，正式处置未勾。
  - [ ] 方法/review/问题待证及父状态文档同步，实际回读。
<a id="q21-expansion-next"></a>

- [ ] M02-S2-Q21 · A · {F037,F038} · [原Q21](../../plans/m02-composition/queue-001.md#L32)
  - [x] [独立签名及支持项已展开](methods-q21.md)。
  - [ ] [有限审查及支持/映射](methods-q21.md)：[局部静态对账](methods-q21.md#q21-reconciliation)已交付，正式处置待证。
  - [ ] 方法/review/问题待证及父状态文档同步，实际回读。
<a id="q22-expansion-next"></a>

- [ ] M02-S2-Q22 · A · {F039,F040} · [原Q22](../../plans/m02-composition/queue-001.md#L33)
  - [x] [独立签名及支持项已展开](methods-q22.md)。
  - [ ] [有限审查及正式支持/映射](methods-q22.md)：[局部静态对账](methods-q22.md#q22-reconciliation)已交付，正式处置待证。
  - [ ] 方法/review/问题待证及父状态文档同步，实际回读。
<a id="q23-expansion-next"></a>
- [ ] M02-S2-Q23 · A · {F041,F042} · [原Q23](../../plans/m02-composition/queue-001.md#L34)
  - [x] [独立签名及支持项已展开](methods-q23.md)。
  - [ ] [有限审查及正式支持/映射](methods-q23.md)：[局部静态对账](methods-q23.md#q23-reconciliation)已交付，正式处置待证。
  - [ ] 方法/review/问题待证及父状态文档同步，实际回读。
<a id="q24-expansion-next"></a>
- [ ] M02-S2-Q24 · D · {F043,F044} · [原Q24](../../plans/m02-composition/queue-001.md#L35)
  - [x] [独立签名及支持项已展开](methods-q24.md)。
  - [ ] [有限审查及正式支持/映射](methods-q24.md)：[局部静态对账](methods-q24.md#q24-reconciliation)已交付，正式处置待证。
  - [ ] 方法/review/问题待证及父状态文档同步，实际回读。
<a id="q25-expansion-next"></a>
- [ ] M02-S2-Q25 · C · {F045} · [原Q25](../../plans/m02-composition/queue-001.md#L36)
  - [x] [独立签名与支持项已展开](methods-q25.md)，Q14 覆盖实现不重计。
  - [ ] [有限审查及正式支持/映射](methods-q25.md)：[局部静态对账](methods-q25.md#q25-reconciliation)已交付，正式处置待证。
  - [ ] 方法/review/问题待证及父状态文档同步，实际回读。

本页25组/45文件，20对+5单；单组Q02/Q07/Q15/Q17/Q25。所有父项未完成，x86/x64/托管NotRun；Stage3=GlobalLocked。
