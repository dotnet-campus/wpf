# M03/B/Q05 位图缓存模式紧凑证据账

[签名及待证](../../checklists/m03-resources/methods-q05.md) · [原队列](../../plans/m03-resources/queue-001.md#L15) · [唯一续接](../m01-av/index.md#stage2-evidence-blocker)。Owner M03/B/Q05；Q14、F097/Q51 仅交叉引用。

<a id="q05-b01"></a>
## B01 — 四个无副作用查询（4 方法）

F010:56–82 无分配、锁、回调、设备调用、错误码或引用变化。M009 经 `CacheMode.h:43–46` 接受本类/基类标签，拒绝其他含未知值；原 `node.cpp:551` 消费基类请求，候选 `GeneratedVisualTargetResources.cs:109–124` 的具体缓存标签不能单独证明基类路由。M010 恒假，原 `VisualCache.cpp:369` 有非常量分支，不能由无动画推断静态。M011/M012 对各自字段作 `!!`，零假、非零真；`VisualCache.cpp:536,851,870` 将两位分别用于 ClearType 和像素对齐。候选生成更新只收 0/1，再保存布尔；软件/硬件消费 `GeneratedBrushResources.cs:301–302`、`GeneratedBitmapCacheBrushResource.Hardware.cs:64` 对任一标志真明确返回不支持 HRESULT，区别于原进入实现分支，尚不证明最终部署路径或原所有输入都成功。验收分别核基类请求、反复失效、单独启用两位的输出或拒绝；保留实际映射/配置/ABI 待证。四签名静态 Reviewed。

<a id="q05-b02"></a>
## B02 — 两条构造路径（2 方法）

F009:M001（26–38）存借用组合、原样写比例和两位并清动画指针，不钳制比例；F010:M007（39–42）只写派生组合指针，缓存字段初始清零来自普通工厂分配合同，不是构造体赋值。两路均调用 `CacheMode.h:38` 的无参基构造，而非把指针传给基类同名字段。构造不 AddRef、无 HRESULT/锁/通知或设备动作；有效组合寿命是前提。原 B04 工厂传显式值，生成工厂使用单参；候选 `GeneratedVisualTargetResources.cs:109–124` 默认构造只传标签，更新之后才填数据。验收区分默认态、显式/负比例随后由 getter 处理、空动画及组合生命周期，ABI/替换待证；静态 Reviewed。

<a id="q05-b03"></a>
## B03 — 析构与动画寿命（1 方法，独占）

F010:M008（44）是空的派生析构体；`CacheMode.h:21–48` 无显式析构实现，`resslave.cpp:23–25` 基析构体亦为空。派生体不释放借用组合、不解绑动画、不返回错误或直接访问设备、锁、回调。原 `marshal_generated.cpp:7841–7855` 将动画注册和解绑放在独立方法，不能推定析构自动调用；末次 Release 删除路径见 `milcom.cpp:43–60`。候选 `GeneratedVisualTargetResources.cs:109–124` 通过依赖基类提交动画，`GeneratedTransformResources.cs:170–178` 在最终释放解除已提交依赖。差异验收须追带动画资源的真实销毁入口，判明原方是否此前已经解绑、双方动画引用及监听是否归零；不能仅凭空体判实际泄漏。静态 Reviewed，实际寿命与 ABI 保留待证。

<a id="q05-b04"></a>
## B04 — 原生缓存模式工厂（1 方法，独占）

F009:M002（49–81）断言输出槽有效，普通 new 调显式构造；NULL 经 IFCOOM，失败不覆写输出。成功 AddRef 并移交，局部清零使 Cleanup 不撤销交付；无本地锁/设备调用，不验证比例或标志。`VisualCacheSet.cpp:607–636` 在无节点缓存且无默认模式时以 1.0/false/false 惰性创建，不是生成命令工厂。候选 `GeneratedVisualTargetResources.cs:109–124` 为独立托管资源，`FrozenCacheRequest.cs:40–65` 的捕获是另一条路径；两处未证同一默认资源身份或发布格式。验收核默认创建触发、失败槽内容、交付引用及重复使用；映射、真实 OOM 和 ABI 待证。静态 Reviewed。

<a id="q05-b05"></a>
## B05 — 比例动画与数值边界（1 方法，独占）

F009:M003（92–104）先取存储比例；动画非空时读 `valueres.h:55–58` 的借用值地址并立即复制 double，最后 `max(scale,0.0)`。有限负值归零、正值保留；未证该目标对 NaN/有符号零的 `max` 绑定，不推断位级等价。无局部空值外校验、HRESULT、引用转移、锁、回调或直接设备操作；`VisualCache.cpp:211,242,331,825` 消费用于尺寸/零比例判断。候选 `GeneratedVisualTargetResources.cs:113–114 → FrozenCacheRequest.cs:29` 按动画/基础选择后 Math.Max，软件 `GeneratedBrushResources.cs:300–302,320–324` 再拒绝非有限或越界。验收用零、有限负/正、NaN/Inf、动画替换及数值转浮点边界，分别比 getter 与实际尺寸/拒绝，保留有效配置、绑定和端到端结果待证。静态 Reviewed。

<a id="q05-b06"></a>
## B06 — 清零分配（2 方法）

F010:M001/M002（37 → `MemUtils.h:230–231`）同合同 [Q01 B02](q01-affine-transform3d.md#q01-b02)，仅用本类计量 tag；按请求大小清零，OOM 返回 NULL，零长不证明额外字节清零；无额外锁、回调、设备访问或引用操作。原 WpfGfx 搜本类 new/delete/限定 operator，只有普通 new 的 F009:65 和 `generated_resource_factory.cpp:321`，无数组/定位证据。候选托管工厂不证明原生堆；判据核两个原普通入口的 OOM/交付，数组则先定位重载与布局。静态 Reviewed，实际 ABI/映射待证。

<a id="q05-b07"></a>
## B07 — 普通和数组释放（2 方法）

F010:M003/M004（37 → `MemUtils.h:232–233`）均交回 ProcessHeap；有效块、空值及错堆前提见 [Q01 B03](q01-affine-transform3d.md#q01-b03)。本地无析构、数组调整、HRESULT、引用变化或显式锁/设备动作。原普通上游 `milcom.cpp:43–60` 末次 Release 删除，B06 搜索不证数组删除；候选 B03 的最终清理只证依赖解绑。验收需定位选中重载，核地址、匹配堆和归还一次；静态 Reviewed，实际发射、数组 ABI 与映射待证。

<a id="q05-b08"></a>
## B08 — 定位清零（1 方法，独占）

F010:M005（37 → `MemUtils.h:234`）在有效对齐可写区内清 `cb` 字节、返原址；零长不写，不承诺空址合法。无分配、HRESULT、锁、所有权转移或设备调用，见 [Q01 B04](q01-affine-transform3d.md#q01-b04)。B06 原搜索只证两条普通 new，候选 B02 只证托管构造。若定位真实调用，核构造前同址、写范围及缓冲来源；静态 Reviewed，ABI/映射待证。

<a id="q05-b09"></a>
## B09 — 匹配定位释放（1 方法，独占）

F010:M006（37 → `MemUtils.h:235`）忽略第二地址，首地址交 ProcessHeap；NULL 不归堆，无 HRESULT、锁或设备访问，不撤销定位清零。共享边界见 [Q01 B05](q01-affine-transform3d.md#q01-b05)。B06 仅见普通分配；候选最终依赖释放不是匹配定位清理。若找到真实定位调用，先核异常配置及选中重载，再核仅失败且匹配堆块归堆一次，不向栈或外部借用存储套用该合同。静态 Reviewed；实际可达性、ABI 和映射待证。

<a id="q05-s01"></a>
## S01 — F009 PCH 与计量（独占）

F009:1–25,39–48,82–91,105–106 为 PCH、注释、空白及 14 行计量初始化，无额外方法。`resources.vcxproj:42–60` 提供 PCH 与输入，`AvalonDebugP.h:192,214–235` 计量启用时注册 `MILRender → CMilBitmapCacheDuce`，禁用为空；F010:17 声明，37 行堆宏消费此 tag。候选 C10 资源创建不证明相同计量路径。有效配置、链接/归账待证，后续核实际绑定。

<a id="q05-s02"></a>
## S02 — F010 声明与数据

F010:1–36,38,43,45–55,60–68,73,78,83–90 为支持范围，无额外定义；`resources.h:70` 消费头文件，`data_generated.h:610–616` 提供 double、动画指针和两个原生 BOOL。F097/Q51 负责外部生成更新及通知定义；F009 构造/读比例、F010 查询消费字段。计量分支见 S01，隐式成员及外部体不计。候选固定包布尔约束与用途见 B01，不证原对象布局；目标准入、实际包含和 ABI 待证。

<a id="q05-reconciliation"></a>
## 组末局部双向对账

[物理登记](../../inventory/m03-resources/files-001.md#L20) ↔ [队列](../../plans/m03-resources/queue-001.md#L15) ↔ [任务](../../checklists/m03-resources/checklist-001.md#q05-expansion) ↔ [签名/支持/待证](../../checklists/m03-resources/methods-q05.md)。F009 三定义依序 B02/B04/B05，余行 S01；F010 六宏键 B06–B09、构造 B02、析构 B03、四查询 B01，余行 S02。无漏项与重复；三个生成体仍归 F097/Q51，Q14、共享宏本体及候选不迁入。实际动画解绑、标志消费、比例边界、配置与 ABI 均按待证表保留，只勾局部对账，按队列转 Q06。
