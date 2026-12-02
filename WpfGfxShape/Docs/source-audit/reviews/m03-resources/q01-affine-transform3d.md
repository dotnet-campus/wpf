# M03/T/Q01 仿射基类紧凑静态证据账

[签名及支持](../../checklists/m03-resources/methods-q01.md) · [原 Q01](../../plans/m03-resources/queue-001.md#L11) · [权威汇总](../../checklists/m03-resources/index.md#m03-stage2-summary) · [唯一续接](../m01-av/index.md#stage2-evidence-blocker)。原生根 `src/Microsoft.DotNet.Wpf/src/WpfGfx/`，候选根 `WpfGfxShape/Code/WpfGfxShape/Core/`。Owner `M03/T/Q01`；下文的 Reviewed 只表示静态交付。

<a id="q01-b01"></a>
## B01 — 仿射构造与类型查询（2 方法）

- **F002:M007 构造。** `affinetransform3d.h:30–33 → transform3d.h:30–32`：受保护构造只转发 `__in_ecount(1)` 参数，基类既不保存也不解引用；`core/uce/resslave.h:52–60 → common/shared/milcom.cpp:20–23` 分别清状态 flags 与置引用计数为 0。没有本地校验、HRESULT、AddRef、锁、回调或设备访问；注解约定有效指针，不因函数体不读就授权传空。对象仍有两个纯虚矩阵接口（`transform3d.h:41–42`）；构造不产生矩阵。`core/uce/generated_resource_factory.cpp:104–117` 与旋转/缩放/平移头 `22,30–33,37–42` 证实具体类入口及基类边，分配和派生初始化不归 M007。候选词 `AffineTransform3D` 在 `WpfGfxShape/Code` 仅命中枚举；`GeneratedValueResources.cs:268–272` 直接构造具体类型，`Generated3DResources.cs:222–226` 的抽象基类保存大小与依赖描述，不证相同原生构造、ABI 或生命周期映射。验收要定位实际替换路径并核初始化、所有权与失败责任。
- **F002:M008 类型查询。** `affinetransform3d.h:37–40 → transform3d.h:36–39`：仿射请求短路为真、三维基类为真、其余值（含未知）在这个限定基类实现为假；具体派生覆写先接受自己的类型再走仿射链，不能将其真值表与基类体混为一谈。查询不改变状态、不持有句柄、不分配，不涉及锁、通知或设备；`core/uce/htslave.cpp:167–185` 在有效且非空条目上虚调并返回借用指针，拒绝或无效则返回 NULL；`core/resources/marshal_generated.cpp:131–139,2489–2507` 的变换组以 `TYPE_TRANSFORM3D` 查询非空子句柄，其判定失败不注册新依赖。签名是原生 `const` 虚接口，未核二进制布局。
- **候选直接消费者/限制。** `Generated3DResources.cs:227–235,258–265` 把大小及依赖描述交给更新，摄像机/模型等将 `IsTransform3D` 传入 `TryResolve`；`GeneratedTransformResources.cs:129–144` 对零句柄单列，对非零检查实际对象标签；类型不接受则返回 `UceMalformedPacketHResult`，早于提交。`GeneratedRenderDataVisual3DResources.cs:253–254,262` 的视觉变换也用范围筛选，失败早于替换。`GeneratedProtocol.cs:188–194` 的 27–32 判定的是**存储类型**（含 28、不含 26），原虚方法判定的是**请求类型**，不能把两个布尔域直接相减。验收以真实非零句柄对照：旋转/缩放/平移接受三维依赖，非三维或无效拒绝且不装入新依赖；如果发现请求仿射基类的真实调用，再核该调用的替换筛选。尚未证明基类枚举值可实例化或存在仿射查询消费者；源树同名搜索、枚举、具体工厂分支与这些调用不是部署/ABI 证据。

**B01 处置：** `review=Reviewed`；构造映射、查询消费等价及实际发射/ABI 归 [组待证](../../checklists/m03-resources/methods-q01.md#q01-open-evidence)，不定 Confirmed/NotImplemented，不继承执行结果。

<a id="q01-b02"></a>
## B02 — 普通和数组清零分配（2 方法）

**F002:M001 / M002。** F002:28 → `MemUtils.h:47,229–231,242–244`；两条 `__cdecl` 重载均只将编译器传入的 `size_t cb` 原样交给同一 ProcessHeap 清零分配器，不做数组计数、构造、引用变更或设备操作。`MemUtils.inl:22–34,72–85` 有计量/无计量分发；`MemUtils.cxx:153–193,223–239` 成功时清原始请求字节数，零字节仅在 `AllocImpl` 内提升为 1，不能据此声称额外字节已清；计量模拟 OOM、前置尺寸拒绝或堆失败可得 NULL。包装层不补 HRESULT、不重试，不加锁/通知；底层堆及调试工具是外部依赖。

**调用与验收。** 原工厂 `generated_resource_factory.cpp:104–114,341–345` 的普通 new 是派生类本身 28 行宏（旋转/缩放/平移各自声明），随后 IFCOOM、AddRef 再交付，不是 F002 普通 new 的直接调用。数组 wrapper 只证原样传 `cb`，不证数组 cookie、发射或可达。候选在 `WpfGfxShape/Code` 搜 `Generated(Translate|Scale|Rotate)Transform3DResource`、`NativeMemory.AllocZeroed`：`GeneratedValueResources.cs:269–271` 是托管对象构造；`GeneratedProtocol.cs:647–666` 在工厂成功后入表，未在该边找到 F002 堆或清零数组替换；ABI 的同类分配名不是关系证据。若定位实际调用/替换，应核正常清请求范围、拒绝/OOM 不交付对象及数组 ABI/归属。两项静态 Reviewed；直接调用、实际发射与映射仍 NeedsEvidence。

<a id="q01-b03"></a>
## B03 — 普通和数组释放（2 方法）

**F002:M003 / M004。** F002:28 → `MemUtils.h:50,232–233,242–244` → `MemUtils.inl:42–46,93–98` → `MemUtils.cxx:294–306`。两个 `__cdecl` wrapper 都把 `pv` 交回 ProcessHeap；有效匹配块交 `DbgPreFree → HeapFree → DbgPostFree`，NULL 在堆断言之后返回。二者都不析构元素、不计算数组 cookie，也不转换 HeapFree 的返回值或提供 HRESULT；错堆、重复释放不在有效输入合同。无包装层锁、回调或设备访问。`common/shared/milcom.cpp:43–60` 证最终引用释放的 `delete this`；B02 所列具体派生类声明自身重载，不把该链算作 F002 wrapper 的已证发射。原 WpfGfx 树搜索 `delete` 加四个仿射相关类型名无命中，只界定文本直接调用，不排除隐式析构或宏/别名边。

**候选与判据。** C3 对象从 `GeneratedProtocol.cs:669–692` 移除表项后 `Release()`；错类型先拒绝。未在这条对象链找到与 F002 相配的裸指针释放或数组块。验收需定位编译器选择、动态类型及替换边，核有效单块/数组仅在对应所有权终点归还正确堆、NULL 不进 HeapFree；数组地址调整及实际错误表现不从 wrapper 推断。两项静态 Reviewed；调用、ABI 与映射 NeedsEvidence。

<a id="q01-b04"></a>
## B04 — 定位清零分配（1 方法，独占）

**F002:M005。** F002:28 → `MemUtils.h:229,234`：对调用方提供的 `pv` 写零 `cb` 字节并返回同地址，不另分配或取得新所有权；与 `DECLARE_METERHEAP_ALLOC` 的只返地址版本（226 行）不同。前提是地址满足构造对齐且有足够可写字节；`cb=0` 不写字节，不因此承诺可传空；无长度/对齐校验、显式失败返回、锁、回调或设备访问。清零发生在随后的构造之前，不能用构造后字段快照代替清零证据；此 `__cdecl` 重载不说明实际机器布局。构造失败对应的匹配释放单列 B05。

**边界。** 原 WpfGfx 搜定位 `new(...)` 加四个仿射相关类型名及 `CMilAffineTransform3DDuce::operator` 无文本直连，原派生普通工厂路径及各自堆宏见 B02。候选 Core 搜具体资源名及 `PlacementNew|placement new` 只定位到具体托管对象定义/工厂，未证原址清零或地址借用。需先定位有效真实调用/替换及存储来源；验收核同址、仅清给定范围和构造前时序，未定位不能判 NotImplemented。静态 Reviewed；调用/映射/双架构发射待证。

<a id="q01-b05"></a>
## B05 — 匹配定位释放（1 方法，独占）

**F002:M006。** F002:28 → `MemUtils.h:235`：忽略第二个 `void*`，将第一个作为待释放块交给 `WPFFree(ProcessHeap,pv)`；底层空指针分支及无 HRESULT 见 B03。定位 new 表达式如果选中匹配重载且对象初始化抛出，才可能由语言清理路径调用它；该释放体并非成功构造后的自动步骤，也不会恢复 B04 覆写的内容或检验堆来源。有效 ProcessHeap 块可交回该堆，外借的栈/外部堆缓冲不能因此视为可释放。没有本地锁、设备、通知或析构调用。

**边界与判据。** 沿 B04 的原定位表达式/限定名搜索及 B03 的普通删除边，未找到 F002 匹配释放的实际调用；候选 C3 的对象构造和表移除/Release 是正常生命周期，不证明匹配的构造失败清理。如定位到真实调用，先核编译器异常配置和重载选择，再核 `pv` 的生产者与清理责任：失败只在有效匹配归属下释放一次，正常继续不走该匹配清理，借用块没有已证安全归还。静态 Reviewed；可达性、ABI 和候选映射 NeedsEvidence。

<a id="q01-s01"></a>
## S01 — F001 PCH 和计量注册（1 支持片，独占）

F001:1–24 全读：19 行包含 `precomp.hpp`，21–22 行两个全局计量 tag 初始化；其余注释/空白，无本地方法体。`resources.vcxproj:33–55` 导入 props 并列出 PCH Use/Create 和 F001；`precomp.hpp:69–74` 转入 UCE 和资源聚合头，不迁入其中的方法。`AvalonDebugP.h:192,214–235` 的 `PERFMETER` 分支初始化 `MILRender → AffineTransform3DResource → CMilAffineTransform3DDuce`（`core/common/engine.cpp:24` 定义上游）；无计量分支为空。消费点为 F002:28 的 tag 参数及 B02 的 `AllocClear` 分支。两个调用为初始化表达式而非本地定义；源可见的 `_DbgExMtRegister` 零值桩（`DebugLib.cxx:473–476`）不证明实际 `DbgExMtRegister` 绑定。

候选源码搜 `DbgExMtRegister|AffineTransform3DResource|PERFMETER` 无命中；C3 具体对象工厂不证明存在或需要等价 tag。后续取证须从目标 props/PCH 选项、链接绑定与实际注册消费者追父子标签；启用时应证标签层级及分配扣账，禁用时不应将不存在的注册当缺实现。静态支持片已交付，实际配置、注册效果与映射仍验收待证。

<a id="q01-s02"></a>
## S02 — F002 声明、继承和包含（1 支持片）

F002:1–27,34–36,41–43 只含注释、空白、访问段、类声明及结束、工厂 friend 和 19 行 `MtExtern`。在 `AvalonDebugP.h:192,214–235` 的 `PERFMETER` 分支，`MtExtern` 声明 `PERFMETERTAG`，由 F001:22 提供定义，F002:28 消费；否则声明为空。头部不直接 include：`resources.h:124–130` 先提供 `transform3d.h`，再包含本头和具体派生类；`precomp.hpp:69–74` 消费聚合头。继承实现两条类型请求边，但 `transform3d.h:41–42` 的纯虚矩阵接口仍使仿射类抽象；friend 不证明工厂直接实例化。隐式特殊成员无 F002 本地定义，真正的生成/布局不能从声明推出；该片无新增方法。

原 WpfGfx 搜 `CMilAffineTransform3DDuce|TYPE_AFFINETRANSFORM3D` 的类消费者为旋转/缩放/平移头，枚举和 PCH 是声明侧证；见 B01 工厂边和请求/存储枚举区别。候选 C3 的托管抽象层和类型筛选并非头文件/访问控制或已证 ABI 对应。静态支持交付，正式配置/ABI/映射保留待证；若需验收，追有效包含与目标发射，区别基类/具体类和计量开关，不以生成枚举替代。

<a id="q01-reconciliation"></a>
## 组末局部双向对账

[物理 F001/F002](../../inventory/m03-resources/files-001.md#L12) ↔ [队列 Q01/T](../../plans/m03-resources/queue-001.md#L11) ↔ [任务 M03-S2-Q01](../../checklists/m03-resources/checklist-001.md#q01-first-static-batch) ↔ [签名、支持和待证](../../checklists/m03-resources/methods-q01.md)。F001:1–24 全归 S01；F002:1–27,34–36,41–43 归 S02，28 行六签名按 `MemUtils.h:230–235` 分到 B02–B05，30–33/37–40 归 B01，29 行空白。反查 B01 为 M007/M008、B02 为 M001/M002、B03 为 M003/M004、B04 为 M005、B05 为 M006，全部回到唯一原方法定义键；两个支持片各有物理范围及证据。共享宏、上游 PCH/基类、派生定义、隐式产物及候选不迁入。局部无遗漏、重复或未分配静态路径。

逐批映射/ABI 与支持实际配置待证仍由 Q01 唯一归口。现有证据不能证明匹配调用、目标发射、实际计量绑定或正式映射；没有作静态交付验收豁免决定，不勾正式组/模块门。未新增问题类别；动态计数只见模块权威汇总。Q94 只是交叉证据，按原队列转 Q02；四格 NotRun、Stage3GlobalLocked 不变。
