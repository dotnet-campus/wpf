# M02-S2-Q08：合成状态静态分类、签名去重与有限批

[模块](index.md) · [组复选框](checklist-001.md#q08) · [原队列](../../plans/m02-composition/queue-001.md#L19) · [物理清单](../../inventory/m02-composition/files-001.md#L25) · [权威续接](../../reviews/m01-av/index.md#stage2-evidence-blocker)

唯一 owner：**M02 / B / Q08**。原物理根 `src/Microsoft.DotNet.Wpf/src/WpfGfx/core/uce/`。F013 是 `CComposition` 的类外实现单元；F014 是声明与可执行内联/宏混合头，不是纯支持项。分类依据是两文件的签名、声明、自由函数/匿名体形态及预处理定位，另读直接宏定义、包含与项目配置；不把定位当作逐方法合同审查。

| 物理文件 | 去重原定义 | 静态 Reviewed | 未审 | 有限批 |
|---|---:|---:|---:|---|
| [F013 `composition.cpp`](methods-q08-f013.md) | 45 | 45 | 0 | B01–B41 |
| [F014 `composition.h`](methods-q08-f014.md) | 19（11 类内 + 8 宏） | 19 | 0 | B42–B48 |
| 合计 | 64 | 64 | 0 | 48 批，每批 1–4 项，复杂方法独占 |

去重键为所属类型和完整签名（含重载及限定）；类外定义与头声明一对一回连，块注释的伪标题不计；宏调用点给成员归属，原宏定义只作来源；类内条件体共用本签名。未发现独立自由函数、函数模板、lambda 或匿名类型可执行定义；`NotifyPresentInfo` 为具名数据结构，`DynArray` 为使用而非这里定义的模板。未建立 CandidateOnly 方法条目；候选入口与调用边不进入原定义分母。没有 `CandidateMapped` / `Confirmed` / `NotImplemented` 新结论。

**已交付：[B01 / M02-F013-M001 构造](../../reviews/m02-composition/M02-F013-M001.md)。** 仅 cpp:44–54、h:75 及直接构造边；已勾该独立签名，支持与映射仍待证。

**已交付：[B02 / M02-F013-M003 初始化](../../reviews/m02-composition/M02-F013-M003.md)。** 仅 cpp:106–144、h:249 及直接初始化边；已勾独立签名，部分失败、释放和候选映射仍待证。

**已交付：[B03 / M02-F013-M002 析构](../../reviews/m02-composition/M02-F013-M002.md)。** 仅 cpp:64–93、h:77 及直接析构/释放边；已勾独立签名，候选分区级寿命、所有权及配置仍待证。

**已交付：[B04 / M02-F013-M041 关闭](../../reviews/m02-composition/M02-F013-M041.md)。** 仅 cpp:2305–2340、h:472 及直接关闭、释放边；已勾独立签名，分区级关闭映射仍待证。B05 未随批领取。

**已交付：[B05 / M02-F013-M042 通知表释放](../../reviews/m02-composition/M02-F013-M042.md)。** 仅 cpp:2353–2366、h:475 及通知表的直接释放边；独立签名已勾。B06 未随批领取。

**已交付：[B06 / M02-F013-M034 通道接入](../../reviews/m02-composition/M02-F013-M034.md)。** 仅 cpp:1913–1948、h:252–255 及直接通道接入边；独立签名已勾。B07 未随批领取。

**已交付：[B07 / M02-F013-M035 通道拆离](../../reviews/m02-composition/M02-F013-M035.md)。** 仅 cpp:1962–2017、h:258–260 及直接拆离边；独立签名已勾。B08 未随批领取。

**已交付：[B08 / M02-F013-M036 通道查询](../../reviews/m02-composition/M02-F013-M036.md)。** 仅 cpp:2030–2055、h:263–266 及直接查询边；独立签名已勾。B09 未随批领取。

**已交付：[B09 / M02-F013-M004 分区命令入口](../../reviews/m02-composition/M02-F013-M004.md)。** 仅 cpp:156–157、真实方法体 161–217、h:275–278 及直接分派边；独立签名已勾，不独立审被调方法。B10 未随批领取。

**已交付：[B10 / M02-F013-M005 命令批入口](../../reviews/m02-composition/M02-F013-M005.md)。** 仅 cpp:230–233、真实方法体 234–510、h:281–283 与直接调用和分派边；独立签名已勾，未展开被调实现或领取 B11。

**已交付：[B11 / M02-F013-M020 策略命令](../../reviews/m02-composition/M02-F013-M020.md)。** 仅 cpp:1219–1231、h:389–393 与直接分派、共享策略字段读写边；独立签名已勾，B12 未随批领取。

**已交付：[B12 / M02-F013-M021 通知登记](../../reviews/m02-composition/M02-F013-M021.md)。** 仅 cpp:1241–1245、真实方法体 1246–1285、h:395–399 及直接分派、通知表、引用和通知边；独立签名已勾，B13 未随批领取。

**已交付：[B13 / M02-F013-M022 销毁通道资源](../../reviews/m02-composition/M02-F013-M022.md)。** 仅 cpp:1306–1320、h:401–405 与直接分派、清理调用边；独立签名已勾，不展开关闭实现。B14 未随批领取。

**已交付：[B14 / M02-F013-M023 同步刷新命令](../../reviews/m02-composition/M02-F013-M023.md)。** 仅 cpp:1342–1346、真实方法体 1347–1360、h:407–411 与直接分派、入队、加引用和同队列消费边；独立签名已勾，B15 未随批领取。

**已交付：[B15 / M02-F013-M024 删除资源](../../reviews/m02-composition/M02-F013-M024.md)。** 报告已全文回读；仅 cpp:1377 入口、真实方法体 1382–1437、h:413–417 及直接调用边。独立签名已勾。

**已交付：[B16 / M02-F013-M025 创建资源](../../reviews/m02-composition/M02-F013-M025.md)。** 报告已全文回读；仅 cpp:1453–1457、真实方法体 1458–1509、h:419–423 及直接调用边。独立签名已勾。

**已交付：[B17 / M02-F013-M026 复制句柄](../../reviews/m02-composition/M02-F013-M026.md)。** 报告已全文回读；仅 cpp:1521–1525、真实方法体 1526–1552、h:425–429 及直接分派和调用边。独立签名已勾。

**已交付：[B18 / M02-F013-M027 查询能力](../../reviews/m02-composition/M02-F013-M027.md)。** 报告已全文回读；仅 cpp:1566–1571、真实方法体 1572–1634、h:432–436 及直接边。独立签名已勾。

**已交付：[B19 / M02-F013-M028 垂直同步命令](../../reviews/m02-composition/M02-F013-M028.md)。** 报告已全文回读；仅 cpp:1649–1653、真实方法体 1654–1668、h:438–442 及直接边。独立签名已勾。

**已交付：[B20 / M02-F013-M029 呈现通知命令](../../reviews/m02-composition/M02-F013-M029.md)。** 报告已全文回读；仅 cpp:1684–1688、真实方法体 1689–1695、h:444–448 及直接边。独立签名已勾。

**已交付：[B21 / M02-F013-M030 字形命令](../../reviews/m02-composition/M02-F013-M030.md)。** 报告已全文回读；仅 cpp:1712–1718、真实方法体 1719–1781、h:450–456 及直接边。独立签名已勾。

**已交付：[B22 / M02-F013-M031 HWND 目标命令](../../reviews/m02-composition/M02-F013-M031.md)。** 仅 cpp:1799–1803、真实方法体 1804–1838、h:458–462 及直接边。独立签名已勾。

**已交付：[B23 / M02-F013-M032 通用目标命令](../../reviews/m02-composition/M02-F013-M032.md)。** 报告已全文回读；仅 cpp:1852–1853 入口、真实方法体 1858–1881、h:464–468 及直接边。独立签名已勾。

**已交付：[B24 / M02-F013-M044 资源释放](../../reviews/m02-composition/M02-F013-M044.md)。** 报告已全文回读；仅 cpp:2433–2434 入口、真实方法体 2440–2473、h:215–220 及直接边。独立签名已勾。

**已交付：[B25 / M02-F013-M009 合成入口](../../reviews/m02-composition/M02-F013-M009.md)。** 已全文回读；仅 cpp:774–826、h:145–147 及必要直接边。独立签名已勾。

**已交付：[B26 / M02-F013-M008 合成处理](../../reviews/m02-composition/M02-F013-M008.md)。** 已全文回读；仅 cpp:599–762、h:287–289 及必要直接边。[独立签名](methods-q08-f013.md#process-composition-next)已勾；唯一续接以[权威索引](../../reviews/m01-av/index.md#stage2-evidence-blocker)为准。

**已交付：[B27 / M02-F013-M006 视频开始](../../reviews/m02-composition/M02-F013-M006.md)。** 报告已全文回读；仅 cpp:524–565、h:268–270 及必要直接边。[独立签名](methods-q08-f013.md#begin-process-video-next)已勾；唯一续接以[权威索引](../../reviews/m01-av/index.md#stage2-evidence-blocker)为准。

**已交付：[B28 / M02-F013-M007 视频结束](../../reviews/m02-composition/M02-F013-M007.md)。** 报告已全文回读；仅 cpp:579–586、h:272 及必要直接边。[签名](methods-q08-f013.md#end-process-video-next)已勾；唯一续接见[权威索引](../../reviews/m01-av/index.md#stage2-evidence-blocker)。

**已交付：[B29 / M02-F013-M014–M015 视频登记与移除](../../reviews/m02-composition/M02-F013-M014-M015.md)。** 报告已全文回读，[两条独立签名](methods-q08-f013.md#video-registration-next)已勾；唯一续接见[权威索引](../../reviews/m01-av/index.md#stage2-evidence-blocker)。

**已交付：[B30 / M02-F013-M016–M017 管理器借用访问](../../reviews/m02-composition/M02-F013-M016-M017.md)。** 报告已全文回读，[两条独立签名](methods-q08-f013.md#manager-access-next)已勾；唯一续接见[权威索引](../../reviews/m01-av/index.md#stage2-evidence-blocker)。

**已交付：[B31 / M02-F013-M010 渲染](../../reviews/m02-composition/M02-F013-M010.md)。** 报告已全文回读，[独立签名](methods-q08-f013.md#render-next)已勾；唯一续接见[权威索引](../../reviews/m01-av/index.md#stage2-evidence-blocker)。

**已交付：[B32 / M02-F013-M033 垂直同步等待](../../reviews/m02-composition/M02-F013-M033.md)。** 报告已全文回读，[签名](methods-q08-f013.md#wait-vblank-next)已勾；唯一续接见[权威索引](../../reviews/m01-av/index.md#stage2-evidence-blocker)。

**已交付：[B33 / M02-F013-M013 呈现](../../reviews/m02-composition/q08-presentation-timing-contract.md#b33-present-static-evidence)。** 报告已全文回读，[签名](methods-q08-f013.md#present-next)已勾。

**已交付：[B34 / M02-F013-M011 渲染状态分类](../../reviews/m02-composition/M02-F013-M011.md)。** 报告已全文回读，[独立签名](methods-q08-f013.md#rendering-status-next)已勾；唯一续接见[权威索引](../../reviews/m01-av/index.md#stage2-evidence-blocker)。

**已交付：[B35 / F013:M039 渲染状态处理](../../reviews/m02-composition/M02-F013-M039.md)。** [签名](methods-q08-f013.md#process-rendering-status-next)已勾，报告已回读。

**已交付：[B36 / F013:M012、M040 通知装配与分发](../../reviews/m02-composition/M02-F013-M012-M040.md)。** [两签名](methods-q08-f013.md#render-notification-next)已勾，报告已回读。

**已交付：[B37 / F013:M043 呈现回告](../../reviews/m02-composition/q08-presentation-timing-contract.md#b37-notify-present-listeners-static-evidence)。** [签名](methods-q08-f013.md#notify-present-listeners-next)已勾，报告已回读。

**已交付：[B38 / F013:M045 等级回告](../../reviews/m02-composition/M02-F013-M045.md)。** [签名](methods-q08-f013.md#notify-tier-change-next)已勾，报告已回读。

**已交付：[B39 / F013:M018、M019 ETW 登记与移除](../../reviews/m02-composition/M02-F013-M018-M019.md)。** [两签名](methods-q08-f013.md#etw-registration-next)已勾，报告已回读。

**已交付：[B40 / F013:M037 通道刷新](../../reviews/m02-composition/M02-F013-M037.md)。** [签名](methods-q08-f013.md#flush-channels-next)已勾，报告已回读。

**已交付：[B41 / F013:M038 僵死分区通知](../../reviews/m02-composition/M02-F013-M038.md)。** [签名](methods-q08-f013.md#notify-zombie-next)已勾，F013 45/45 仅静态完成；Q08 仍须审 F014，正式门不动。

**已交付：[B42 / F014:M001–M004 常规分配/释放](../../reviews/m02-composition/M02-F014-M001-M004.md)。** 报告已回读，[四签名](methods-q08-f014.md#regular-allocation-next)已勾。

**已交付：[B43 / F014:M005–M006 定位分配/释放](../../reviews/m02-composition/M02-F014-M005-M006.md)。** 报告已回读，[两签名](methods-q08-f014.md#placement-allocation-next)已勾。

**已交付：[B44 / F014:M007–M008 引用计数转发](../../reviews/m02-composition/M02-F014-M007-M008.md)。** 报告已回读，[两签名](methods-q08-f014.md#reference-forwarding-next)已勾。

**已交付：[B45 / F014:M009–M011 封送与时间状态](../../reviews/m02-composition/M02-F014-M009-M011.md)。** 报告已回读，[三签名](methods-q08-f014.md#marshal-time-next)已勾。

**已交付：[B46 / F014:M012 工厂引用](../../reviews/m02-composition/M02-F014-M012.md)。** 报告已回读，[签名](methods-q08-f014.md#factory-reference-next)已勾。

**已交付：[B47 / F014:M013、M014、M016 组件及设备状态访问](../../reviews/m02-composition/M02-F014-M013-M014-M016.md)。** 报告已回读，[三签名](methods-q08-f014.md#component-state-next)已勾。

**已交付：[B48 / F014:M015、M017–M019 通知标志与当前资源状态](../../reviews/m02-composition/M02-F014-B48.md)。** 报告已回读，[四签名](methods-q08-f014.md#resource-state-next)已勾。

**已交付：[Q08 局部静态对账与支持边界](../../reviews/m02-composition/q08-static-reconciliation.md)。**

<a id="pending-evidence"></a>

## 支持项与映射验收（均未处置完成）

B33 / B37 的可观察判据见[呈现时点行为验收合同](../../reviews/m02-composition/q08-presentation-timing-contract.md)，不替代以下待证项。

- [ ] **构建 / PCH / 生效分支。** `uce.vcxproj:3–28,29–52,64` 列 Debug/Release Win32、x64、arm64；静态库、C++ 属性导入、PCH 默认 `Use`、`precomp.cpp` 项为 `Create`、F013 明列于 `ClCompile`。包含链 `composition.cpp:12 → precomp.hpp:87 → uce.h:51 → composition.h`。下一取证：分别确认 Win32 与 x64 的项目求值、PCH、目标宏和链接归属；arm64 不是四格之一。
- [ ] **条件 / 诊断。** F013:14–28 的 `PRERELEASE` 块把两个本地 fuzz 开关均写为 `0`；M005 条件位置为 241、307、417、463，均在同一个方法内。F013:1090/1119/2257 与 F014:518–521 受 `DBG` 控制；分别影响调试代码和字段布局。M005:389–397 的警告作用域与生成片段中的 `DEBUG` 另记，不与 `DBG` 混同。下一取证：双架构实际预处理、调试诊断和 ABI/布局；此处不改变或行使任何开关。
- [ ] **分配 / 引用 / 状态支持。** h:24 `MtExtern` ↔ cpp:30 `MtDefine`；h:73 `DECLARE_METERHEAP_CLEAR(ProcessHeap, Mt(CComposition))` → `MemUtils.h:229–235,244`，h:80 `DEFINE_REF_COUNT_BASE` → `RefCountBase.h:74–76`，宏生成方法已独立入账。cpp:32 `ExternTag(tagMILResources)` 的提供者是 `global.cpp:17`；cpp:34 静态帧时间 ↔ h:346；h:49–54、181–187 为枚举，h:325、372–380 与 518–521 为常量/监听数据/布局支撑。下一取证：宏实际绑定、基类与分配器 ABI、计量/诊断、静态状态与目标布局。成员、常量、类型、声明、PCH 不另计方法。
- [ ] **生成分发 / 直接依赖。** `codegen/mcg/generators/commandprocessmessage.cs:72` 生成 `generated_process_message.inl`；已读该片段 1–23 的标记、`switch` 和 `DEBUG` 入口。F013:395 在 M005 内消费它；物主仍为 F027/Q15，不复制定义、不展开 Q15。Q36、Q37 保留为原队列风险依赖，不在本次展开范围。B10 已在 M005 的限界内核直接入口、样例分派与默认失败出口；实际生成物选取、双架构 `DEBUG` 生效情况与协议目标绑定仍待证。

- [ ] **C2 合成、生命周期与命令近邻。** 原侧构造边 `samethreadcomposition.cpp:37`、`crossthreadcomposition.cpp:36` → F013:44；命令边分别从同文件 122、450 指到 F013:157。原调度调用 `partitionthread.cpp:134,181` 指到 Compose/Present 虚入口。候选实际根 `WpfGfxShape/Code/WpfGfxShape/Core/`：`SameThreadChannel.cs:15,23–29` 定位设备初态、构造、Compose，`:437` 为 Commit 入口，`PartitionScheduler.cs:139,164` 有 Compose 调用；`:58–64`（`SameThreadChannel.cs`）有呈现通知入口。B01 已核直接构造边，设备初态对应；封送、QPC、软件回退缓存及引用寿命仍待证。其余按签名批取证，尤其是命令交接、关闭/失败/通知是否同职责。静态入口不证明双线程或 ABI 等价。
- [ ] **C5 目标/呈现近邻。** 原 F013:859、1029 分别调用目标管理器 Render/Present；候选 `SameThreadChannel.cs:42` → `GeneratedTargetRegistry.cs:24,30–33` Render → `GeneratedTargetResource.Render`（`GeneratedVisualTargetResources.cs:222,328`）。只登记文本调用边，未确认实际目标配置与原生 Present 的映射。下一取证：按目标创建、Render、Present 与通知各有限批追踪直接入口、输出与失败处理，不扩审依赖组。

- [ ] **F013:M003 初始化。** [B02](../../reviews/m02-composition/M02-F013-M003.md) 已核本体与直接边。候选四项职责、部分写入失败后的所有权释放、错误传播及有效配置待证；按报告限定范围另派补证，不据局部近邻验收映射。

- [ ] **F013:M002 析构。** [B03](../../reviews/m02-composition/M02-F013-M002.md) 已核本体与直接边。候选分区级释放、通知与缓存所有权、部分初始化释放、末引用/重入时序及实际双架构绑定仍待证；关闭与通知表释放各归独立批。

- [ ] **F013:M041 关闭。** [B04](../../reviews/m02-composition/M02-F013-M041.md) 已核本体与直接边。候选分区级关闭映射、跨通道释放顺序与主/从表所有权、重复关闭和重入、实际双架构绑定仍待证；通知表释放另归 B05。

- [ ] **F013:M042 通知表释放。** [B05](../../reviews/m02-composition/M02-F013-M042.md) 已核本体与直接释放边。槽非空与遍历期间稳定的保证、候选同职责映射和实际双架构绑定仍待证。

- [ ] **F013:M034 通道接入。** [B06](../../reviews/m02-composition/M02-F013-M034.md) 已核本体与直接接入边。输入指针非空与表访问串行化保证、批指针清除的所有权语义、扩表失败时的内部状态、候选同职责映射及实际双架构绑定仍待证。

- [ ] **F013:M035 通道拆离。** [B07](../../reviews/m02-composition/M02-F013-M035.md) 已核本体与直接拆离边。串行化和末引用重入、通知表唯一性、重复/无效拆离的查询合同、删尾失败可达性、候选同职责映射和实际双架构绑定仍待证；查询本体与失败输出见独立 B08 短账。

- [ ] **F013:M036 通道查询。** [B08](../../reviews/m02-composition/M02-F013-M036.md) 已核本体与直接查询边。槽稳定性及串行化、输出指针前置条件、候选同职责映射与实际 Win32/x64 诊断/返回路径仍待证。

- [ ] **F013:M005 命令批分派。** [B10](../../reviews/m02-composition/M02-F013-M005.md) 已核读取、分派、HRESULT 与批清理的直接边；候选同职责映射、块/引用末端释放、部分副作用与外层失败状态、实际双架构配置仍待证，按报告另派补证。

- [ ] **F013:M020 策略命令。** [B11](../../reviews/m02-composition/M02-F013-M020.md) 已核命令分派及管理器兼容策略字段的直接写入和读取；候选同职责映射、包与管理器前置条件、跨线程可见性及目标 `DEBUG`/协议绑定仍待证。

- [ ] **F013:M021 通知登记。** [B12](../../reviews/m02-composition/M02-F013-M021.md) 已核直接分派、通知表、引用操作与状态通知边；包和通道前置条件、表串行化及引用寿命、追加失败可达性和容器状态、消息交付、候选映射与实际双架构配置仍待证。

- [ ] **F013:M022 销毁通道资源。** [B13](../../reviews/m02-composition/M02-F013-M022.md) 已核本体、直接分派及清理调用；强制关闭和最后通道的上游时序、重复调用与实际清理结果、候选映射及实际配置仍待证。

- [ ] **F013:M023 同步刷新命令。** [B14](../../reviews/m02-composition/M02-F013-M023.md) 已核本体及直接分派、入队、加引用和同队列消费边；通道前置条件与串行化、追加失败可达性与容器状态、通知及引用配对、候选映射和实际配置仍待证。

- [ ] **F013:M024 删除资源。** [B15](../../reviews/m02-composition/M02-F013-M024.md) 已核本体和直接调用边；句柄表与管理器的前置条件、移除与释放间的所有权和失败后状态、候选映射及实际配置仍待证。

- [ ] **F013:M025 创建资源。** [B16](../../reviews/m02-composition/M02-F013-M025.md) 已核本体和直接调用边；句柄槽前置条件、断言配置、创建失败后的表项与输出状态、局部引用与表所有权、候选映射及实际配置仍待证。

- [ ] **F013:M026 复制句柄。** [B17](../../reviews/m02-composition/M02-F013-M026.md) 已核本体和直接边；源/目标槽前置条件、同表情形、失败后槽状态和清理责任、候选映射及实际配置仍待证。

- [ ] **F013:M027 查询能力。** [B18](../../reviews/m02-composition/M02-F013-M027.md) 已核本体和直接边；候选 Tier 请求/回复边、消息复制与寿命、WinSAT 视图、实际分派配置及消息布局仍待证。

- [ ] **F013:M028 垂直同步命令。** [B19](../../reviews/m02-composition/M02-F013-M028.md) 已核本体和直接边；分配和投递失败合同、消息布局与交付寿命、计时器配对和多通道时序、Win32/x64 生效包校验与绑定仍待证。

- [ ] **F013:M029 呈现通知命令。** [B20](../../reviews/m02-composition/M02-F013-M029.md) 已核本体和直接边；Win32/x64 生效包布局与 `DEBUG` 分支、分配失败到分派结果的对应、通道保活与退出清理、呈现时间基准和通知时序仍待证。

- [ ] **F013:M030 字形命令。** [B21](../../reviews/m02-composition/M02-F013-M030.md) 已核本体和直接边；Win32/x64 生效头布局与 `DEBUG` 门、句柄槽及失败 HRESULT 对应、初始化失败后的表项与引用配对、负载及字体引用交接仍待证。

- [ ] **F013:M031 HWND 目标命令。** [B22](../../reviews/m02-composition/M02-F013-M031.md) 已核本体和直接边；Win32/x64 包布局和 `DEBUG` 校验、DPI/标志、初始化与登记失败后的状态和引用、候选容量异常/HRESULT 与显示通知仍待证。

- [ ] **F013:M032 通用目标命令。** [B23](../../reviews/m02-composition/M02-F013-M032.md) 已核本体和直接边；Win32/x64 生效包布局、指针转换与 `DEBUG` 门、空接口与同接口替换、登记失败后的引用和清理、容量异常/HRESULT 与显示通知仍待证。

- [ ] **F013:M044 资源释放。** [B24](../../reviews/m02-composition/M02-F013-M044.md) 已核本体与直接边；槽和对象一致性、末引用与重入、错误传播、剩余渲染引用下的字形缓存寿命、候选映射和 Win32/x64 实际绑定仍待证。

- [ ] **F013:M009 合成入口。** [B25](../../reviews/m02-composition/M02-F013-M009.md) 已核本体与直接边；Win32/x64 绑定和诊断、共享帧计数线程保证、zombie 管理批及 HRESULT 对应、呈现通知顺序与资源保活仍待证。

- [ ] **F013:M008 合成处理。** [B26](../../reviews/m02-composition/M02-F013-M008.md) 已核本体与必要直接边；实际双架构绑定、显示与软件策略、设备/缓存/tier 通知、动画调度、部分失败与重入保活、HRESULT 与呈现通知顺序仍待证。

- [ ] **F013:M006 视频开始。** [B27](../../reviews/m02-composition/M02-F013-M006.md) 已核本体与必要直接边；双架构绑定、实际显示变更、重入期间列表与资源保活、部分失败或异常下的配对清理和 `Failure`／zombie 可观察行为仍待证。

- [ ] **F013:M007 视频结束。** [B28](../../reviews/m02-composition/M02-F013-M007.md) 已核配对结束与错误抑制；双架构绑定、清理顺序、重入改表、媒体引用保活及 End 异常对剩余项和通知的影响仍待证。

- [ ] **F013:M014–M015 视频登记与移除。** [B29](../../reviews/m02-composition/M02-F013-M014-M015.md) 已核正常、重复、缺席和失败清理边；双架构绑定、provider 部分登记后的重试与析构、普通/系统登记交叠、回调重入及协议/COM 保活仍待证。

- [ ] **F013:M016–M017 管理器借用访问。** [B30](../../reviews/m02-composition/M02-F013-M016-M017.md) 已核 getter 及直接边；分区初始化失败与销毁时的借用寿命、设备丢失与缓存重建、硬件接口保活和软件回退、候选线程约束及双架构绑定仍待证。

- [ ] **F013:M010 渲染。** [B31](../../reviews/m02-composition/M02-F013-M010.md) 已核 Tick、目标渲染与调用直边；双架构布局、重入保活、部分失败下输出聚合、错误抑制与呈现通知仍待证。

- [ ] **F013:M033 垂直同步等待。** [B32](../../reviews/m02-composition/M02-F013-M033.md) 已核首 HWND 选择、HRESULT 与候选 DwmFlush/设备边；双架构绑定、遮挡与设备寿命、阻塞与错误传播仍待证。

- [ ] **F013:M013 呈现。** [B33 静态证据](../../reviews/m02-composition/q08-presentation-timing-contract.md#b33-present-static-evidence)；双架构布局、等待与帧推进、部分失败、字形缓存寿命及通知仍待证。

- [ ] **F013:M011 渲染状态分类。** [B34](../../reviews/m02-composition/M02-F013-M011.md) 已核精确码分类及直接消费边；双架构值绑定、未知正码、遮挡及设备变化后状态消费与通知仍待证。

- [ ] **F013:M039 渲染状态处理。** [B35](../../reviews/m02-composition/M02-F013-M039.md) 已核状态提交与副作用；设备保活、重调度、回调重入和双架构消息绑定仍待证。

- [ ] **F013:M012、M040 通知装配与分发。** [B36](../../reviews/m02-composition/M02-F013-M012-M040.md) 已核载荷、阈值和首个负投递结果；双架构布局、部分失败、消息复制寿命与监听重入仍待证。

- [ ] **F013:M043 呈现回告。** [B37 静态证据](../../reviews/m02-composition/q08-presentation-timing-contract.md#b37-notify-present-listeners-static-evidence)；双架构布局、时基、失败保留、重入与频道寿命仍待证。

- [ ] **F013:M045 等级回告。** [B38](../../reviews/m02-composition/M02-F013-M045.md) 已核固定 common 与软件回退；主动广播映射、布局、显示身份与投递保活仍待证。

- [ ] **F013:M018、M019 ETW 登记与移除。** [B39](../../reviews/m02-composition/M02-F013-M018-M019.md) 已核非持有数组与资源生命周期；登记失败清理、刷新重入、实际 ETW 绑定及候选路由仍待证。

- [ ] **F013:M037 通道刷新。** [B40](../../reviews/m02-composition/M02-F013-M037.md) 已核 ETW、逐频道及强制信号；事件/消息绑定、重复通知、候选 barrier 与失败保活仍待证。

- [ ] **F013:M038 僵死分区通知。** [B41](../../reviews/m02-composition/M02-F013-M038.md) 已核清理、强制刷新与重试；部分投递、幂等性、等待者保活及双架构绑定待证。

- [ ] **F014:M001–M004 常规分配/释放。** [B42](../../reviews/m02-composition/M02-F014-M001-M004.md) 已核清零、同堆释放和直边；双架构、堆/宏、失败及数组重载选择仍待证。

- [ ] **F014:M005–M006 定位分配/释放。** [B43](../../reviews/m02-composition/M02-F014-M005-M006.md) 已核外供存储清零与同堆释放；构造异常、存储来源、双架构重载选择及候选映射仍待证。

- [ ] **F014:M007–M008 引用计数转发。** [B44](../../reviews/m02-composition/M02-F014-M007-M008.md) 已核原子增减与末释放；实际 ABI 槽、并发与候选分区寿命仍待证。

- [ ] **F014:M009–M011 封送与时间状态。** [B45](../../reviews/m02-composition/M02-F014-M009-M011.md) 已核字段、共享计数及调用边；实例时点生产、并发/位宽、帧序与候选映射仍待证。

- [ ] **F014:M012 工厂引用。** [B46](../../reviews/m02-composition/M02-F014-M012.md) 已核返回增持与 Cleanup；实际 ABI、关闭竞争与候选工厂映射仍待证。

- [ ] **F014:M013、M014、M016 组件及设备状态访问。** [B47](../../reviews/m02-composition/M02-F014-M013-M014-M016.md) 已核两个借用与一个按值设备状态；组件寿命、线程可见性与双架构槽待证。

- [ ] **F014:M015、M017–M019 通知标志与当前资源状态。** [B48](../../reviews/m02-composition/M02-F014-B48.md) 已核通知消费、软件策略读取及借用/恢复；重入、采样、节点与 IRT 寿命及双架构仍待证。

Q08：64/64 已登记方法静态 Reviewed；`source=SourceLocated / mapping=NeedsEvidence / finding=NeedsEvidence`（待证，不是问题确认）。F013 的 M001、M002、M003、M004、M005、M006、M007、M008、M009、M010、M011、M012、M013、M014、M015、M016、M017、M018、M019、M020、M021、M022、M023、M024、M025、M026、M027、M028、M029、M030、M031、M032、M033、M034、M035、M036、M037、M038、M039、M040、M041、M042、M043、M044、M045，以及 F014 的 M001–M019 为 `Reviewed` 并勾签名；支持、映射验收及 Q08/B/M02/全局正式门均未勾。x86 Managed / x64 Managed / x86 Native / x64 Native 均 `NotRun`，`Stage3GlobalLocked`。
