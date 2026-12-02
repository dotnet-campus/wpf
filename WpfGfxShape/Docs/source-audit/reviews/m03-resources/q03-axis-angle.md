# M03/T/Q03 轴角旋转紧凑静态证据账

[签名与待证](../../checklists/m03-resources/methods-q03.md) · [原队列](../../plans/m03-resources/queue-001.md#L13) · [唯一续接](../m01-av/index.md#stage2-evidence-blocker)。Q83 基类、F097/Q51 生成体仅交叉引用。Owner M03/T/Q03。

<a id="q03-b01"></a>
## B01 — 构造与类型查询（2 方法）

**F006:M007。** `axisanglerotation3d.h:30–33 → rotation3d.h:30–32` 仅转发组合指针，无保留或解引用，不改变有效参数约定。`resslave.h:52–60` 与 `milcom.cpp:20–23` 的基类初始化清 flags、置引用数 0；本地无矩阵计算、分配、错误返回、锁/回调或设备接触。原 `generated_resource_factory.cpp` 36 行的具体类型入口与 341–345 行公用 OOM/AddRef 边不是构造体。C3 `GeneratedValueResources.cs:252 → Generated3DResources.cs:222–235,256` 创建托管对象并声明固定大小及两路依赖，不证原生构造及对象 ABI。

**F006:M008。** `axisanglerotation3d.h:39–42 → rotation3d.h:36–39` 接受具体轴角及旋转基类请求，其他（含未知）拒绝，无状态变更、分配、引用或同步；`htslave.cpp:167–185` 在有效非空条目上虚查并借出。候选具体更新 `GeneratedProtocol.cs:419,507–522,759–771`、`GeneratedValueResources.cs:179` 用具体标签及可更新检查，区别于原请求层次。静态 Reviewed；验收追实际旋转依赖消费者，比较有效轴角句柄、错误资源、未绑定句柄及基类请求，不把精确标签分派当继承等价。构造映射、消费路径和 ABI 仍待证。

<a id="q03-b02"></a>
## B02 — 轴角矩阵（1 方法，独占）

**F005:M002。** `axisanglerotation3d.cpp:30–63` 先同步动画；`marshal_generated.cpp:280–295` 轴和角独立可空，有动画才覆盖本字段。同步失败经 IFC 早退，不写矩阵；若第二步失败不能推断资源字段回滚。当前值特化按 `valueres.h:49–53` 复制并返回 S_OK，不称保护分支已触发。`axis.length_sq() > FLT_MIN` 时用角度到弧度的浮点入口求旋转，否则写单位矩阵（含等阈值及比较为假的 NaN），不是注释所述旧 API 的余弦均匀缩放。两后端 `matrix_xm.hpp:204–207` / `matrix_dx9.hpp:179–184` 仅证 API 分派实现，不证目标选择或非有限参数结果。输出矩阵由调用方提供，无分配、引用转移、锁、回调或设备动作。

`rotatetransform3d.cpp:35–78` 虚调本体，成功后才可能加中心补偿；Append 在实现成功后乘矩阵。候选 `Generated3DResources.cs:227–252,256,271` 只证轴、角动画依赖解析和旋转资源标签接受；`WpfGfxShape/Code` 搜 `AxisAngleRotation3D|CreateFromAxisAngle` 未定位实际矩阵消费者。验收追实际矩阵链，核无/有动画、零/阈值上下、NaN/Inf、有限非单位轴、中心与乘法顺序，以及同步失败不写输出；不把比较式推广到后端计算结果。静态 Reviewed，后端/映射与数值验收待证。

<a id="q03-b03"></a>
## B03 — 析构（1 方法，独占）

**F005:M001。** `axisanglerotation3d.cpp:25–28` 调外组 `marshal_generated.cpp:273–277`，依次解绑轴、角动画；复用 [Q02 B05](q02-ambient-light.md#q02-b05) 的释放链：空槽不解绑，移除成功才减引用，随后置空，可能触发依赖最终析构。无 HRESULT、直接设备访问或本地锁；`rotation3d.h:34` 基析构体为空。候选 B02 的固定资源用 `GeneratedTransformResources.cs:170–178` 在最终释放时移除已提交依赖；不证原生析构发射或部分更新失败余额。验收区分空、单动画、两动画及失败后退出，各已登记边只释放一次；线程/回调约束、ABI 和映射待证。静态 Reviewed。

<a id="q03-b04"></a>
## B04 — 普通与数组分配（2 方法）

**F006:M001/M002。** 28 行实例按 `MemUtils.h:230–231` 原样传 `cb`、轴角 tag 到 ProcessHeap；计量分支、NULL、零长和清零范围见 [Q01 B02](q01-affine-transform3d.md#q01-b02)。无本地构造、引用转移、锁/回调、设备动作或 HRESULT。原 WpfGfx 搜本类 new/限定 operator/delete 仅找到 `generated_resource_factory.cpp:36–38` 的普通 new，公用 341–345 查 OOM 后才交付，未证数组。候选 `GeneratedValueResources.cs:252` 构造托管资源，`GeneratedProtocol.cs:647–666` 成功后入表，未见同一堆/数组合同。验收核实际重载、清零与 OOM 交付、数组地址及 ABI；静态 Reviewed，实际映射待证。

<a id="q03-b05"></a>
## B05 — 普通与数组释放（2 方法）

**F006:M003/M004。** F006:28 → `MemUtils.h:232–233` 均将地址交回 ProcessHeap，NULL/匹配块/错堆边界见 [Q01 B03](q01-affine-transform3d.md#q01-b03)。原最终引用 `milcom.cpp:43–60` 走普通删除，B04 未定位显式本类或数组删除；wrapper 不负责析构或数组调整，无引用操作、锁、回调、设备访问或 HRESULT。候选 `GeneratedProtocol.cs:681–692` 走引用释放，不证数组或裸指针归堆。验收核具体选中重载、地址与归堆次数，静态 Reviewed；实际映射和 ABI 待证。

<a id="q03-b06"></a>
## B06 — 定位清零（1 方法，独占）

**F006:M005。** F006:28 → `MemUtils.h:234` 在构造前对有效可写区清 `cb` 字节并返原址；零长不写，不保证 NULL 合法，没有分配、所有权转移、HRESULT、锁或设备接触，边界见 [Q01 B04](q01-affine-transform3d.md#q01-b04)。B04 原搜索与 C3 托管工厂都未见定位调用；若找到，核存储归属、对齐、原址与写范围；静态 Reviewed，映射/ABI 待证。

<a id="q03-b07"></a>
## B07 — 匹配定位释放（1 方法，独占）

**F006:M006。** F006:28 → `MemUtils.h:235` 忽略第二指针，将首指针交 ProcessHeap，NULL 无实际归堆；不恢复清零、不验证堆源，无本地错误返回、锁、回调或设备动作。仅匹配定位初始化抛出时可能由语言清理选中；B04 的工厂搜索只证普通 new，C3 引用释放不证该边。若定位调用，核异常配置、块归属及只释放一次，不能释放非 ProcessHeap 借用区，见 [Q01 B05](q01-affine-transform3d.md#q01-b05)。静态 Reviewed；实际可达性及映射待证。

<a id="q03-s01"></a>
## S01 — F005 PCH、命名空间与计量（独占支持片）

F005:1–24,29,64 不含额外定义；19 行使用 PCH，20 行引入 dxlayer，22–23 行计量初始化。`resources.vcxproj:42–57` 提供 PCH Use/Create 和 F005 输入；共享 `AvalonDebugP.h:192,214–235` 启用时注册 `MILRender → AxisAngleRotation3DResource → CMilAxisAngleRotation3DDuce`，关闭时为空。F006:19 声明、28 消费，数学别名实际绑定见 B02 待证。C3 工厂未证明相同计量路径。静态支持交付；目标配置、注册与扣账需从有效产物及绑定核实。

<a id="q03-s02"></a>
## S02 — F006 声明、数据及包含

F006:1–27,29,34–38,43–58 无更多定义；`resources.h:131–133` 先含基类后含本头，计量声明双方见 S01。`data_generated.h:23–29` 提供浮点轴、双精度角和两个动画指针；F097 提供生成定义并写/维护数据，B02 消费数值，B03 解除依赖。候选 C3 固定包保存字段与引用描述，不可替代原对象布局，见 B02。隐式成员及包含的类型不计。静态支持交付；实际包含、ABI、动画发射与消费待证，需对照目标绑定及两个动画槽。

<a id="q03-reconciliation"></a>
## 组末局部双向对账

[物理 F005/F006](../../inventory/m03-resources/files-001.md#L16) ↔ [队列](../../plans/m03-resources/queue-001.md#L13) ↔ [任务](../../checklists/m03-resources/checklist-001.md#q03-expansion) ↔ [签名及待证](../../checklists/m03-resources/methods-q03.md)。F005 的 25–28/30–63 归 B03/B02，余行归 S01；F006:28 的六键按来源行归 B04–B07，30–33/39–42 归 B01，余行归 S02。批键与物理定义一一对应，无漏项及重复；外部四定义归 F097/Q51，Q83 和候选不入分母。正式后端、消费、计量和 ABI 仍待证，不勾正式门；按队列转 Q04。
