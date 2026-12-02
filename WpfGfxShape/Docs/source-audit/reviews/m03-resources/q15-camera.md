# M03/D/Q15 相机基类证据账

[签名与待证](../../checklists/m03-resources/methods-q15.md) · [原队列](../../plans/m03-resources/queue-001.md#L25) · [唯一续接](../m01-av/index.md#stage2-evidence-blocker)。

<a id="q15-b01"></a>
## B01 — 构造和类型查询（2 方法）

F029:M007（30–32）空体，不保存或读取组合指针；基初始化清 flags、引用计数起零（`resslave.h:52–60`, `milcom.cpp:20–23`），四个纯虚不因构造实现。M008（53–56）只接纳 TYPE_CAMERA，具体标签由派生覆盖；`viewport3dvisual.cpp:95` 请求基类类型，`htslave.cpp:167–185` 借出通过虚查询的对象。无新增引用、分配、HRESULT、锁、通知或设备动作。候选 `Generated3DResources.cs:258–260` 与 `GeneratedValueResources.cs:254–256` 证三具体对象的字段依赖与工厂，不证同一基类 ABI。核实际基类请求、错标签和对象寿命；静态 Reviewed，映射待证。

<a id="q15-b02"></a>
## B02 — 前置逆变换（独占）

F028:M001（47–73）空变换返回成功且不动原视图；非空先求局部实现，HRESULT 失败在改视图前 IFC；可逆则逆矩阵前乘视图，不可逆将整个视图清零仍返回成功。不能把清零当单位阵或错误。`matrixcamera.cpp:83`、`orthographiccamera.cpp:105`、`perspectivecamera.cpp:124` 直接调用；本体借用参数，无新引用、锁或直接设备。候选 Core 搜 `Camera.*Invert|ViewMatrix|CameraTransform` 无命中，C3 具体相机字段不证同一计算或缺实现。核空、不可交换矩阵、失败及奇异零视图后的实际消费；静态 Reviewed，数值与映射待证。

<a id="q15-b03"></a>
## B03 — 普通与数组清零分配（2 方法）

F029:M001/M002（28 → `MemUtils.h:230–231`）各传原 `cb` 和相机标签到 ProcessHeap 的清零分配；NULL、零长边界复用 [Q01 B02](q01-affine-transform3d.md#q01-b02)。本层不构造、不持引用、不加锁或直接访问设备。WpfGfx 查本类普通/定位 new 与限定 operator 无命中；F029:35–51 有四个纯虚，不能把具体相机工厂归于本基类。C3 托管构造不证同一堆。验收先定位继承重载，再核清零、OOM、数组发射及 ABI；静态 Reviewed。

<a id="q15-b04"></a>
## B04 — 普通及数组释放（2 方法）

F029:M003/M004（28 → `MemUtils.h:232–233`）同堆归还，NULL 不进 HeapFree，见 [Q01 B03](q01-affine-transform3d.md#q01-b03)。本层不调用析构、不调整数组地址、无 HRESULT、锁、引用操作或设备访问。`milcom.cpp:43–60` 之末次 Release 只证普通删除上游，B03 的抽象基类搜索不证明这两个重载选中。候选托管对象回收不证相同归堆。核动态类型、重载、匹配堆及一次释放。静态 Reviewed。

<a id="q15-b05"></a>
## B05 — 定位清零（独占）

F029:M005（28 → `MemUtils.h:234`）清给定有效地址 `cb` 字节并回同址；容量、对齐预设，零长无写不许据此传空，不接管所有权，不分配、加锁或调用设备。B03 的检索未证本类定位调用，候选构造不等于原址清零。验收定位继承/限定调用并核构造前写范围、归属及 ABI。静态 Reviewed。

<a id="q15-b06"></a>
## B06 — 匹配定位释放（独占）

F029:M006（28 → `MemUtils.h:235`）忽略第二指针，首址交 ProcessHeap；NULL 不归堆，不恢复清零，无 HRESULT、锁或设备行为。只在匹配释放选中且初始化异常时可能调用，B03 未见该边；候选通常的对象回收不是此清理。核候选实际替代、异常配置与同堆一次释放。静态 Reviewed。

<a id="q15-s01"></a>
## S01 — F028 PCH、计量及逆变换约定

F028:1–46,74 为 PCH、命名空间、计量及注释空白，无额外定义。`resources.vcxproj:68` 登记输入；`AvalonDebugP.h:192,214–235` 启用时注册 `MILRender → CameraResource → CMilCameraDuce`，关闭时为空；F029:19 声明、28 宏消费。25–46 的逆变换约定由 B02 实证，不把注释视作运行结果。实际配置、计量归账及 dxlayer 绑定待证。

<a id="q15-s02"></a>
## S02 — F029 抽象合同

F029:1–27,29,33–52,57–65 无额外定义。`resources.h:104` 包含本头，19 行计量声明回连 S01，59–62 唯一外置配对 F028:B02。四纯虚由派生提供，分别为视图、裁剪面、动画及 context 应用，不能计入基类定义。候选三个具体相机对象不证明抽象接口布局或真实消费。核实际包含、绑定、虚接口 ABI。

<a id="q15-reconciliation"></a>
## 局部双向对账

[物理 F028/F029](../../inventory/m03-resources/files-001.md#L39) ↔ [原队列](../../plans/m03-resources/queue-001.md#L25) ↔ [任务](../../checklists/m03-resources/checklist-001.md#q15-expansion) ↔ [签名/支持/待证](../../checklists/m03-resources/methods-q15.md)。F028 一定义及 S01，F029 两内联＋六宏键及 S02 按范围覆盖。九方法各自勾证、两支持已交付；纯虚、配对声明、派生、共享源宏与候选均不重计。无遗漏或重复路径；正式映射、数值、目标配置等仍待证。转 Q16。
