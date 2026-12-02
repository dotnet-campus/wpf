# M03/D/Q02 环境光紧凑静态证据账

[签名、支持与待证](../../checklists/m03-resources/methods-q02.md) · [队列](../../plans/m03-resources/queue-001.md#L12) · [唯一续接](../m01-av/index.md#stage2-evidence-blocker)。原生根 WpfGfx，候选根 WpfGfxShape/Code/WpfGfxShape/Core。Q48 光源基类、F097/Q51 生成定义仅交叉引用。Owner M03/D/Q02。

<a id="q02-b01"></a>
## B01 — 构造和类型查询（2 方法）

- **F004:M007。** `ambientlight.h:30–33` 转发 `CComposition*` 到 `light.h:30–33 → model3d.h:26–28`，链尾不保存、不解引用，注解仍要求有效指针。基础资源清状态位、COM 引用计数起于 0（`resslave.h:52–60`, `milcom.cpp:20–23`）；内嵌 realization 按 `api_lights.h:60–69,79–89` 默认构造，调试分析位受条件控制，本构造不执行颜色同步或 AddRef。具体 `generated_resource_factory.cpp:60–62,341–345` 选类后查 OOM、AddRef、交付，本地构造不做这些，也无锁、通知或设备操作。候选工厂 `GeneratedValueResources.cs:258` 创建具体托管类型，`Generated3DResources.cs:222–235,261` 保存类型、大小和依赖规则；不证原生布局或借用链。
- **F004:M008。** `ambientlight.h:45–48 → light.h:37–40 → model3d.h:32–35` 接受 `TYPE_AMBIENTLIGHT`、`TYPE_LIGHT`、`TYPE_MODEL3D`，其余（含未知）假。无状态写入、分配、锁或引用操作。原 `htslave.cpp:167–185` 对有效条目虚调并借出；`generated_process_message.inl:2119–2148` 按环境光具体类型取句柄，错类型或空结果拒绝，不调用更新。候选同名搜索命中协议、类型及工厂，`GeneratedProtocol.cs:424,507–522,759–771` 与 `GeneratedValueResources.cs:185,258` 对环境光命令分派后比对确切存储类型并要求可更新对象；模型依赖另按 `Generated3DResources.cs:236` 的存储标签範围（非原虚请求域）。不把父类请求无独立路由视为缺实现。

静态 Reviewed；映射/ABI 待证。核实际绑定后，验收具体环境光更新能选择正确实例、错类型不调用更新，并在模型依赖入口核环境光被作为模型接受；只有定位真实 `TYPE_LIGHT` 请求消费后才比对对应候选边。不将 `DBG_ANALYSIS` 源分支当实际目标配置。

<a id="q02-b02"></a>
## B02 — 获取变换与空清理（2 方法）

- **F003:M002。** `ambientlight.cpp:30–33` 返回 `m_data.m_pTransform` 原值，允许 NULL，不 AddRef、不创建或验证矩阵，无错误码、锁、回调和设备访问。外部 `marshal_generated.cpp:1043–1063,1085–1102` 写入可空变换并管理通知；`prerenderwalker.cpp:128–145` 虚调 getter，非空才取实现、压栈，失败早于 PreRender；不能把消费者错误算在 getter。C3 `Generated3DResources.cs:229–235,261` 解析变换描述，`GeneratedTransformResources.cs:129–167` 分开处理零句柄及提交依赖；这证明状态生产，不证明等价的借用或 traversal 消费。
- **F003:M004。** `ambientlight.cpp:54–57` 空体，无状态、失败、释放/回调或设备副作用。原 resources 树搜 `ClearRealization(` 仅找到本方法声明/定义及其他资源，`marshal_generated.cpp:1040–1104` 的环境光更新不调用它；1977 行同名命中不能归环境光。候选环境光定义/工厂及固定更新入口没有对应清理方法；空合同不是可见缺实现证据。

静态 Reviewed；映射待证。用实际图遍历边验证空变换不压栈、有效变换只在其存活期使用，并记录失败如何由遍历传播。若发现真正调用空清理的路径，核不释放或改写内嵌状态；目前不声称存在该调用。

<a id="q02-b03"></a>
## B03 — 获取环境光实现（1 方法，独占）

**F003:M005。** `ambientlight.cpp:59–77` 要求有效输出槽，先置 NULL；同步后读当前颜色、更新内嵌对象并借出其地址，不分配、不 AddRef、不加锁、不调用设备。`marshal_generated.cpp:1126–1137` 无动画指针时保留当前色；有动画则由 `valueres.h:49–53,136` 的具体 color 特化复制当前值并返回 S_OK。`IFC` 若见失败会先退出，不发布地址或执行本次 `Set`；已见特化正常路径没有可触发 HRESULT 失败，不把保护分支当已复现。`api_lights.cpp:35–44 → pixelformatutils.cpp:559–574` 钳制 alpha，逐通道 scRGB 转 sRGB，分析分支重置标志；不证明二进制布局或特殊浮点值验收。直接消费者 F003:44–48，非拥有指针不可越过对象寿命。

C3 `Generated3DResources.cs:227–252,261` 只证固定命令保存及颜色资源依赖；候选源码搜索 `ResourceType.AmbientLight|MilAmbientLightCommand|AddAmbientLight` 命中协议/工厂/资源，未定位每次取样、转换再消费的匹配路径。验收需从实际渲染入口追无动画/有效动画两路，核每次采样的颜色空间及异常输入语义、失败时不发布实现和借用期限。静态 Reviewed；消费映射、数值边界与 ABI 待证。

<a id="q02-b04"></a>
## B04 — 预渲染递交环境光（1 方法，独占）

**F003:M003。** `prerenderwalker.cpp:128–145` 先在需要时计算/压入模型变换，再借用栈顶矩阵通过虚方法调用；`ambientlight.cpp:35–52` 不读这个矩阵，不等于上游跳过变换或不会因它失败。方法只在 `GetRealization` 成功后断言非空并借指针递交；失败经 IFC 原样传播，不添加环境光，其已见具体彩色值没有失败返回，见 B03。`prerenderwalker.h:44–47 → api_lightdata.cpp:145–154` 同步将 r/g/b 加进累积值，不加 alpha、不持有该指针。无独立堆分配、引用转移、设备调用或新增锁。

候选 B03 搜索只证命令和资源；`GeneratedRenderDataVisual3DResources.cs:253–254` 维护模型/变换入口，不是环境光累加。若找到实际消费，验收比较同一环境光颜色在不同矩阵下的 RGB 增量，成功一次只加一次，失败不加；单独观察上游栈/变换拒绝，不能当本地累加差异。未证候选渲染消费、实际精度或 ABI；静态 Reviewed，不判缺实现。

<a id="q02-b05"></a>
## B05 — 析构与通知解绑（1 方法，独占）

**F003:M001。** `ambientlight.cpp:25–28` 在派生对象析构体中解除两路订阅。`marshal_generated.cpp:1107–1123` 的配对定义只引用；`resslave.h:94–108 → resslave.cpp:67–78` 对两槽分别处理：NULL 不解除、非空仅在移除监听成功时减引用，随后各槽置 NULL。减至零可触发依赖析构；本地无锁、设备访问或错误返回，不能把释放次序当线程保证。`milcom.cpp:43–60` 是最终引用释放入口；`resslave.cpp:23–25` 基类析构体不是这两路解绑者。

C3 对照 `GeneratedProtocol.cs:576–597,681–692 → GeneratedTransformResources.cs:170–178`：句柄删除仅交还一次引用，最终释放才遍历已提交依赖，成功移除监听才 release；本地实现不是原生虚析构 ABI。验收区分空槽、两个有效槽、部分注册失败后的清理与最后引用，观察每条已注册边只解除一次且无残留；需实证实际部署、回调/线程约束与析构发射。静态 Reviewed，映射/ABI 待证。

<a id="q02-b06"></a>
## B06 — 普通与数组清零分配（2 方法）

**F004:M001/M002。** F004:28 → `MemUtils.h:47,230–231,242–244`；两者原样传 `cb` 及环境光 tag（计量关闭时不消费），共享分支、清零范围、零长及 NULL 边界见[Q01 B02](q01-affine-transform3d.md#q01-b02)。包装不构造对象、不改引用、不加锁/回调或触及设备，不返回 HRESULT。区别于 Q01，`generated_resource_factory.cpp:60–62,341–345` 直接选择本类普通 new，NULL 经 IFCOOM 不交付，成功 AddRef；WpfGfx 搜该类普通/定位 new、限定 operator 和 delete 仅得到这个入口，数组 cookie/发射未证。C3 对象构造后入表见 `GeneratedValueResources.cs:258` 与 `GeneratedProtocol.cs:647–666`；未证替换原生堆或数组。验收核实际选中重载、精确清零范围、OOM 不交付及数组布局/归属；静态 Reviewed，映射与 ABI 待证。

<a id="q02-b07"></a>
## B07 — 普通与数组释放（2 方法）

**F004:M003/M004。** F004:28 → `MemUtils.h:50,232–233,244`：两条释放都将指针交回 ProcessHeap；共享实现见 [Q01 B03](q01-affine-transform3d.md#q01-b03)，有效块归堆、NULL 不进 HeapFree、错堆/重复释放不受支持。这里不析构、不调整数组地址、不更新引用，也不加锁、通知或访问设备，无 HRESULT。B05 的原 `delete this` 是普通删除入口，B06 搜索未定位本类数组或显式删除；不能以此代替编译器发射证据。候选 `GeneratedProtocol.cs:681–692` 移除句柄并 Release，不是裸指针或数组归堆。验收需核动态类型、选中重载、数组地址调整与归堆次数；静态 Reviewed，实际 ABI/替换路径待证。

<a id="q02-b08"></a>
## B08 — 定位清零（1 方法，独占）

**F004:M005。** F004:28 → `MemUtils.h:234` 在构造之前对有效对齐、覆盖 `cb` 字节的借用区域 `memset` 并返回原地址；零长不写，不承诺空地址合法。不申请堆、不转移所有权、无长度检查或错误码，无锁、通知或设备动作。见 [Q01 B04](q01-affine-transform3d.md#q01-b04)。B06 类名搜索只找到原普通工厂；候选 C3 的 `GeneratedValueResources.cs:258` 也是对象构造，未证原址清零边。若定位具体调用，按构造前时点核原址、写范围及缓冲来源；已交付静态核读，调用、ABI/映射待证。

<a id="q02-b09"></a>
## B09 — 匹配定位释放（1 方法，独占）

**F004:M006。** F004:28 → `MemUtils.h:235` 丢弃第二个地址、把第一个地址交 ProcessHeap，空指针与错堆边界同 [Q01 B05](q01-affine-transform3d.md#q01-b05)。仅在定位初始化抛出且选择该匹配释放时才可能走语言清理，不回滚清零、不接受任意借用缓冲归堆、无本地错误码、锁、回调或设备操作。B06 原搜索没有定位调用，普通工厂和 B05 析构不能证明这个分支；C3 释放是依赖生命周期而非匹配定位清理。若定位实际调用，先证异常配置、重载和正确堆源，再核失败仅释放一次、成功不走此匹配边。静态 Reviewed；可达性、ABI 与映射待证。

<a id="q02-s01"></a>
## S01 — F003 PCH 与计量（独占支持片）

F003:1–24,29,34,53,58,78–79 无附加方法；19 行 PCH，21/23 行定义父子计量标签。`resources.vcxproj:42–56` 声明 PCH 使用、创建和 F003 输入；`AvalonDebugP.h:192,214–235` 启用时注册 `MILRender → AmbientLightResource → CMilAmbientLightDuce`，关闭时展开为空。`engine.cpp:24` 提供上游，F004:19 声明、28 消费；注册是全局初始化表达式，不建方法键。候选 C3 工厂不是计量注册，名称同源也不证明映射。静态支持交付；需据实际配置和链接核 tag 层级/扣账，禁用分支不应有注册，不据缺同名立缺实现。

<a id="q02-s02"></a>
## S02 — F004 声明、数据与包含

F004:1–27,29,34–44,49–69 为计量声明、类与访问段、配对方法声明以及两个数据成员，不含额外定义。`resources.h:109–115` 先提供基类再包含本头；`MtExtern` 的启用/关闭分支及提供方见 S01。`data_generated.h:85–90` 给出变换指针、颜色和动画指针，F097 的更新/通知/同步为数据写入与维护者，B02–B05 为读用与释放边；四个生成方法仍归 F097/Q51。内嵌 `CMILLightAmbient` 是本地数据不是另一个分配，隐式特殊成员无独立定义。候选 `Generated3DResources.cs:54–60,261` 的显式 32 字节包与依赖偏移是线合同，不是对象布局；实际编译配置、ABI 与颜色/变换消费仍待证。静态支持交付；若验收，应区分包偏移、生成数据字段及具体对象发射。

<a id="q02-reconciliation"></a>
## 组末局部双向对账

[物理 F003/F004](../../inventory/m03-resources/files-001.md#L14) ↔ [队列 Q02](../../plans/m03-resources/queue-001.md#L12) ↔ [任务](../../checklists/m03-resources/checklist-001.md#q02-expansion) ↔ [签名/支持/待证](../../checklists/m03-resources/methods-q02.md)。F003 的五个定义分别是 B05=M001、B02=M002/M004、B04=M003、B03=M005，其余物理行归 S01；F004 B01=M007/M008、28 行六重载依序归 B06–B09，余行归 S02。全部方法键有唯一批证据，两个支持片无重复，其余声明回连 F097/Q51，Q48、共享宏、候选不迁入。本组局部无遗漏、重复或未分配静态路径。

渲染消费、ABI、计量及实际所有权仍按组待证表保留；未授权或作出正式静态验收处置，不勾正式父门。转原队列 Q03。
