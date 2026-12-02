# M02-S2-Q36：渲染目标管理器证据账

[签名与支持](../../checklists/m02-composition/methods-q36.md) · [唯一续接](../m01-av/index.md#stage2-evidence-blocker)。owner M02/D/Q36。

<a id="q36-b01"></a>
## B01 · 管理器构造（独占）

F066:M001（29–54）保存借用 composition，置空 DWM 函数地址、清初始化/合成位、帧号和失败计数，显示数 -1、刷新率 0。DBG 才清 missed-sleep 计数。QueryPerformanceFrequency 成功才写 m_fQPCSupported=true；失败未显式写 false，h:48 分配宏非清零堆，不推定该字段失败初值。候选 `SameThreadChannel.cs:6–27` 构造目标注册表，`GeneratedTargetRegistry.cs:5–13` 持列表，无这些计时初态。待证频率失败、有效首次帧和 composition 贯穿寿命。

<a id="q36-b02"></a>
## B02 · 工厂（独占）

F066:M003（83–103）普通 new，IFCOOM 先于 SetInterface 输出（成功加首引用）；失败未写输出，清理局部指针。原 `composition.cpp:118` 消费。候选 `SameThreadChannel.cs:23–27` 直接构造目标注册表，无 HRESULT/out 或原生首引用合同。待核空分配哨兵、首引用和关闭释放。

<a id="q36-b03"></a>
## B03 · 注册目标（独占）

F066:M017（874–891）仅断言非空及 HWND/generic 类型；先 AddRef，再用最近显示计数发通知，不检查消息结果，最后添加并返回 HRESULT。失败本体没有撤销先前引用及通知。候选 `GeneratedTargetRegistry.cs:7–13` 先确保容量再加引用并入列表，没有此通知；两者调用点都未在这里判重。待核添加失败、重复目标及最初显示数 -1 的观察结果。

<a id="q36-b04"></a>
## B04 · 移除目标（独占）

F066:M018（910–927）查成员，缺失无动作；命中先 Release 再按指针摘除，余量为零才通知 composition 设备释放，无本地锁或错误返回。候选 `GeneratedTargetRegistry.cs:15–21` 先摘项再释放；`SameThreadChannel.cs:683–684` 另按通道数量清表，非最后目标通知。待核缺失、最后引用和重入时列表与设备状态。

<a id="q36-b05"></a>
## B05 · 析构与释放目标

F066:M002（67–70）析构调用 ReleaseTargets；M005（166–181）遍历原计数逐项释放后报告 DEVICE_RELEASED，最后重置数组（空表也报告）。本体不释放借用 composition，也不处理 VBlank 通道列表；不从此推定无重入。候选 `GeneratedTargetRegistry.cs:44–53` 每次先摘尾再释放，不见这里的状态回调。待核空表、最后持有与通知时可见列表。

<a id="q36-b06"></a>
## B06 · 显示集与标志广播

F066:M006（198–213）逐项给目标 invalid、旧显示数、新显示数；首个失败终止，仍在 Cleanup 提交新显示数。M007（224–236）逐项更新标志，首失败短路，无回滚。候选 `GeneratedTargetRegistry.cs:23–42` 有渲染遍历与失败短路，却未在该注册表定位同样广播；`HardwareRenderTargetExports.cs:39–44` 是单目标策略代际检查。待证中途失败后未通知成员、后续旧值及实际设备重建。

<a id="q36-b07"></a>
## B07 · 目标渲染遍历（独占）

F066:M009（325–393）按初始计数遍历；每目标从 false 开始，经错误处置后把呈现需求 OR 入调用者原值，不初始化它。被吞的负结果保存最后一个，非可恢复错误立即退出；非空表按失败帧累计，到阈值通知，恢复时先通知 S_OK 再清计数。通知失败可中止复位。候选 `GeneratedTargetRegistry.cs:23–42` 先持快照、见负即返回并 finally 释放；实际 windowPresented 非待呈现需求。待核空表、阈值/恢复、多目标失败与持有时点。

<a id="q36-b08"></a>
## B08 · 渲染错误处置（独占）

F066:M010（407–451）仅负结果更新 composition 渲染状态；OOM/OOVM 原样传播，NOTAVAILABLE/DISPLAYSTATEINVALID 转 S_OK，其他记录 unexpected 后仍传播。候选 `GeneratedTargetRegistry.cs:23–42` 不做此映射，`SameThreadChannel.cs:29–45` 可记负结果为 Failure；底层设备映射另见 Q24/B15。待证不同错误在设备状态、累计失败及后续呈现中的反映。

<a id="q36-b09"></a>
## B09 · 遍历呈现（独占）

F066:M013（588–655）每帧重查 GPU 节流并按需先等 GPU，再等呈现；成功后缓存刷新率给下帧，仅向 HWND 分派 Present 并逐一处理错误。所有出口 AdvanceFrame（包括提前失败），允许遮挡状态。候选 `GeneratedTargetRegistry.cs:23–42` 从渲染收实际呈现结果，`HardwareRenderTargetExports.cs:212–244` 分软硬后端，未定位相同等待和独立遍历。待核提前失败、非 HWND、刷新率切换及帧号。

<a id="q36-b10"></a>
## B10 · 呈现错误处置（独占）

F066:M011（468–521）无论成败都先更新 composition 渲染状态。NOTAVAILABLE/DISPLAYSTATEINVALID 转 S_OK；OOM/OOVM 与其他失败保留，ERROR_PROC_NOT_FOUND 虽有忽略字样却只跟踪并保留原 HRESULT。返回允许 S_PRESENT_OCCLUDED。候选 `GeneratedTargetRegistry.cs:23–42` 在遍历层直接传播负值，只向回调报告成功呈现；设备层近邻不代证该映射。待核每类 HRESULT、状态通知与后续目标是否仍呈现。

<a id="q36-b11"></a>
## B11 · DWM 初始化（独占）

F066:M004（116–153）Load 成功才解析 timing 和 flush，两者均存在才查询合成状态；Load 失败或缺符号未改初始 S_OK，查询失败传播且未提交合成位。B12 在调用前已置一次初始化标志。候选 `SameThreadChannel.cs:29–38` 在有订阅通道时调用 DwmFlush，未证双动态地址门。待核缺模块、缺单符号、查询失败后的回退与重试。

<a id="q36-b12"></a>
## B12 · 等待呈现（独占）

F066:M014（670–720）先写 VSyncUnsupported/60；无订阅不改时间。有订阅时按 QPC 能力读计数（未查返回），首次先标初始化再按 OS 门尝试 DWM；根据缓存合成位选择 DWM 或显示目标等待，失败传播且不回滚已写默认值。候选 `SameThreadChannel.cs:29–38` 在合成入口可调用 DwmFlush，无刷新率/时间输出或本地显示回退合同。待核首失败后重试、无订阅时间哨兵和等待路径切换。

<a id="q36-b13"></a>
## B13 · 等待 DWM（独占）

F066:M024（1154–1221）无 QPC 或请求时间仍在未来才 flush；timeout、composition disabled、channel sync abandoned 改 S_OK，其余负值返回。随后取 timing，失败吞掉并保留上层默认结果，成功写 Dwm、整数刷新率和 qpcVBlank；不本地验证分母。候选 `SameThreadChannel.cs:29–38` 仅见 DwmFlush 与失败记录，未见同样输出或错误过滤。待核时间分支及各失败/成功时的结果、刷新率和时间哨兵。

<a id="q36-b14"></a>
## B14 · 等待显示目标（独占）

F066:M025（1232–1311）无目标不动输出；有目标取显示集，DISPLAYSTATEINVALID 吞掉，其余错误传播。仅本地且非空显示集取同步显示；有 QPC 才写刷新率/VSync、未来请求最多睡 30ms，零时间再取 QPC（不查 BOOL）。所有出口归还三个引用。候选 B12 的 DwmFlush 未定位同层显示选择/睡眠输出。待核远程、无 QPC、显示获取失败及三个输出的组合。

<a id="q36-b15"></a>
## B15 · 同步显示选择（独占）

F066:M012（534–574）从索引 0/最大面积 0 开始，逐显示、逐目标累加 HWND 交集面积；内循环按严格大于更新，平局保留先命中项，无溢出检查，空输入返回 0。B14 消费选择；Q24/B19 的候选搜索未见交集层，`HardwareRenderTargetExports.cs:15–16` 的单窗口监视器查询只是近邻。待证多目标、平局、无交集和极端面积对选索引的影响。

<a id="q36-b16"></a>
## B16 · GPU 节流判定（独占）

F066:M008（252 起）先写 false，取 factory/display set，将 DISPLAYSTATEINVALID 归成功，其余负值传播。无显示集、D3DEx 存在或注册表显式禁用均不启用；其余写 true。清理归还临时接口。候选 `SameThreadChannel.cs:29–45` 的显示门不等于驱动及注册表节流门；待核无显示集、WDDM/非 WDDM 与配置失败时输出和引用。

<a id="q36-b17"></a>
## B17 · 等待 GPU（独占）

F066:M015（735–777）仅上帧刷新率正值时查最大队列；队列大于 2 且累计请求睡眠低于上限时，以整数 `1000/rate` 睡眠后重查。查询失败传播；上限不是实际耗时，单步可越上限，步长为零时累计值不进。候选 Q24/B19 的单目标 queued-present 查询不是管理器节流循环。待核阈值、极端刷新率和查询失败。

<a id="q36-b18"></a>
## B18 · 节流睡眠与诊断（独占）

F066:M016（792–861）非正值不睡；正值睡前后按 QPC 能力取时间，不查 BOOL。误差阈值按请求小于 5×8 取 5ms，否则取请求/8；超限跟踪，DBG 另累加。上限仅断言。候选 Q24/B19 的设备等待不证该请求/实测诊断。待核零、阈值两侧、无 QPC 与误差计数。

<a id="q36-b19"></a>
## B19 · 启用 VBlank 同步（独占）

F066:M019（942–991）查重；首次先 timeBeginPeriod，失败 E_FAIL；新项插入失败总调用 timeEndPeriod，即使原已有订阅。Cleanup 向通道发送 SyncModeStatus，采用次级错误宏。候选 `SameThreadChannel.cs:85–101` 先确保集合容量再申请周期，订阅无重复；待证首次/后续插入失败、计时器平衡、重复请求与报告结果，不能从集合去重推定等价。

<a id="q36-b20"></a>
## B20 · 停用 VBlank 同步

F066:M020（1006–1021）移除通道，只有命中且剩余为空才 timeEndPeriod；不检查返回，不发通知。候选 `SameThreadChannel.cs:85–94` HashSet 的移除分支同样仅最后成员归还周期；容器与关闭调用边仍未证。待核重复停用、最后成员和 B19 失败后周期平衡。

<a id="q36-b21"></a>
## B21 · 等待 VBlank（独占）

F066:M021（1035–1070）默认无硬件；遮挡直接保留，否则按列表只调用首个 HWND，即使该目标失败也不尝试后续；其他负值进入诊断。候选 `Direct3D9SurfaceRenderTarget.cs:808–818` 是单设备 guard 等待，与 `SameThreadChannel.cs:29–38` 的 DwmFlush 均非管理器首项选择。待核遮挡、无 HWND、首项无硬件而次项可用及 HRESULT。

<a id="q36-b22"></a>
## B22 · 帧号与队列计数

F066:M022（1085 起）无条件递增 UINT 帧号，仅向 HWND 广播；M023（1112 起）取各 HWND 队列最大值，空表成功写零，首失败跳过最终输出，不发布部分最大值。候选 `Direct3D9SurfaceRenderTarget.cs:795–829` 提供单目标计数与推进，不证聚合层。待核空表、溢回、非 HWND、多目标与失败哨兵。

<a id="q36-b23"></a>
## B23 · 获取硬件接口（独占）

F066:M026（1322–1365）仅遍历 HWND，查询内部接口再取类型；非硬件释放，首硬件移交引用，无匹配成功写 NULL；负 HRESULT 释放临时接口且不写输出。SAL 标可选但成功仍解引用。候选 `GeneratedVisualTargetResources.cs:328–350` 用底层识别单目标，未证同一查询 ABI/聚合。待核首匹配、无匹配、QI/GetType 失败及引用配对。

<a id="q36-b24"></a>
## B24 · 堆分配与归还

F067:48 / `MemUtils.h:221–225`：M001/M002 分别把标量/数组尺寸交 WPFAlloc，包括 ProcessHeap 和本类计量；不清零。M003/M004 把地址交相同堆 WPFFree；无本地 HRESULT。B02 标量空结果直接退出；候选 B01 托管列表不证堆绑定。待核 OOM、计量配置与数组匹配释放。

<a id="q36-b25"></a>
## B25 · 定位构造与删除

F067:M005/M006（48；`MemUtils.h:226–227`）定位 new 返回原地址、不清零；配对 delete 忽略第二参数并归还首地址到 ProcessHeap。B02 是普通 new，候选 B01 托管路径非定位绑定。待核实际调用和构造失败责任，不推定存在定位调用。

<a id="q36-s01"></a>
## S01 · F066 编译与分派支持

`uce.vcxproj:87` 编入 F066；cpp:15–17 引入 PCH 并定义 MILRender 计量，F067:15/48 声明与消费。`precomp.hpp:87` 经 `uce.h:87` 聚合管理器头。DBG 睡眠计数归 B01/B18；1035 起的允许 HRESULT 列表是诊断数据，不是另一方法或运行时回退。`composition.cpp:118` 建管理器，Q24/Q35 目标实现消费其虚分派；候选注册表和设备入口只提供分层对照。待证生效 PCH/计量及诊断配置，不执行构建。

<a id="q36-s02"></a>
## S02 · F067 布局与动态 API 支持

F067:17–20 的睡眠常量供 B17/B18，23–32 的 WINAPI 函数指针仅声明；B11 填入 timing/flush 并由 B13 消费。h:15/48 回连 F066 计量；其余配对声明归原定义。159–191 的借用 composition、目标/订阅数组、QPC、显示和失败状态的生产与消费见 B01、B03–B09、B11–B22；DBG 计数不增键。`uce.h:87` 聚合。候选 `GeneratedTargetRegistry.cs:5–42`、`SameThreadChannel.cs:85–101` 为列表和订阅近邻，不证明原布局/动态 ABI。待核两架构类型、导入生效、计数寿命及堆绑定。

<a id="q36-reconciliation"></a>
## 局部静态对账

[物理登记](../../inventory/m02-composition/files-002.md#L29) ↔ [队列](../../plans/m02-composition/queue-002.md#L20) ↔ [组门](../../checklists/m02-composition/checklist-002.md#q36-expansion-next) ↔ [签名/支持](../../checklists/m02-composition/methods-q36.md) ↔ 本账。F066:M001–M026 与 F067:M001–M006 共 32 个已勾签名；S01/S02 不增键，声明、动态指针类型、诊断数据及共享模板不重计。本组无遗漏、重复或未分派。M02/D/Q36 拥有计时、节流、状态、引用、ABI 与候选映射待证；父门未勾、四格 NotRun、Stage3GlobalLocked。
