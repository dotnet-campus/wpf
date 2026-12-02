# M03/B/Q10 中间画刷缓存组账

[签名及待证](../../checklists/m03-resources/methods-q10.md) · [队列](../../plans/m03-resources/queue-001.md#L20) · [唯一续接](../m01-av/index.md#stage2-evidence-blocker)。Owner M03/B/Q10，Q11 等仅交叉引用。

<a id="q10-b01"></a>
## B01 — 空缓存构造及交付（2 方法）

F019:M001（54–58）显式将指针置空、adapter token 置 InvalidToken，不初始化三矩形具体值；ALLOC 宏不承诺存储清零。本体不取引用、加锁、通知或访问设备。F018:M001（51–63）把 new 的结果直接写有效输出槽，再以 IFCOOM 检查；失败时槽收到 NULL、返回失败，成功把堆对象所有权交给调用者，不做 COM AddRef。原 `tilebrush.cpp:270` 是实际惰性创建点；候选 `GeneratedBitmapCacheBrushResource.Hardware.cs` 的设备字典邻边不证相同的原生构造和输出。验收核初态空/非法 token、OOM 清槽及后续首次 Store，保留实际分配/ABI 与消费者映射待证。静态 Reviewed。

<a id="q10-b02"></a>
## B02 — 缓存析构（独占）

F019:M008（64–67）只释放缓存持有的位图引用，空槽跳过，不触碰调用者另持的一份引用。`tilebrush.h:67` 是拥有者删除边；本体无 HRESULT、锁或直接设备动作，但 Release 可触发间接析构。候选 `GeneratedBitmapCacheBrushResource.Hardware.cs:26–42` 以租约计数和资源管理器清设备面，不是同一原生拥有关系。验收区分空槽、已存位图、尚有外部引用三路，核只释放本身份额和设备时序；映射/ABI 待证。静态 Reviewed。

<a id="q10-b03"></a>
## B03 — 缓存失效（独占）

F019:M009（90–94）先把 index 置 InvalidToken，再 ReleaseInterface 清位图槽；未改三矩形快照，不能视作有效命中。空槽仍复位 token。`tilebrush.cpp:286,394–404` 核到不使用中间缓存等路径主动失效，不能仅依赖 dirty。没有本地 HRESULT、锁或设备动作。候选 `GeneratedBitmapCacheBrushResource.Hardware.cs:51–56` 先清设备索引再回收各条目，只作相似顺序对照。验收核旧命中失效、重复失效和外部位图引用；实际触发与 ABI 待证。静态 Reviewed。

<a id="q10-b04"></a>
## B04 — 缓存写入（独占）

F018:M002（80–108）检查非空、token 非 InvalidToken 的断言；DBG 下硬件 token 再断言设备位图有效。正常以 ReplaceInterface 留新引用并归还旧引用，随后写 token 和三矩形快照，无 HRESULT、锁或设备复位；断言不是发布版拒绝。`ViewportAlignedIntermediateRealizer.cpp:288` 提供实际写入，候选硬件字典与租约是邻边，未证同一输入。验收核 SW/HW、换指针与同指针、快照与引用余额，实际映射待证。静态 Reviewed。

<a id="q10-b05"></a>
## B05 — 缓存命中与输出（独占）

F018:M003（124–196）先清位图输出并计算当前理想状态，再取一份候选引用；只有通过复用判据才移交该引用并用旧快照覆盖输出，否则释放候选并保留新理想状态供重建。未命中不等于失效旧槽，无 HRESULT、新锁或直接设备操作。原进入 FindValid/阈值子边见 B06/B08；候选 `GeneratedBrushResources.cs:307–314` 以键匹配后 AddRef，不证原几何阈值和双输出。验收核没有候选、有效候选拒用、命中及输出状态/引用差异。静态 Reviewed，真实消费待证。

<a id="q10-b06"></a>
## B06 — 适配器与有效性（独占）

F018:M004（214–252）先清输出；SW token 不限 adapter，经 SetInterface 取得候选引用；HW 必须 token 相同且设备位图有效才取得引用。类型成立依赖调用前提及断言，不另作失败处理；未命中保留旧槽，无 HRESULT、锁或设备资源重建。B05 负责后续移交/释放。候选硬件路径按设备字典管理租约（`GeneratedBitmapCacheBrushResource.Hardware.cs:26–49`），未证 SW 跨设备回退等价。验收核空槽、SW 跨设备、HW 错 token/失效和成功引用。静态 Reviewed，实际设备映射待证。

<a id="q10-b07"></a>
## B07 — 理想缓存状态（独占）

F018:M005（266–317）可空 viewport→world 缩放缺失时直接复制内容矩形，再做 world→sample 缩放；中间面以单独的 surface→sample-scaled 变换，原 surface 矩形仍原样输出。三个结果由 B05 用作未命中新快照；不是同一空间互换。无 HRESULT、引用、锁或设备调用，不保证非有限矩阵输出。候选 `GeneratedBrushResources.cs:267–280,307–314` 用 bounds 与变换作为键，未证同一快照算法。验收核无/有首段缩放、异向缩放、非有限边界及三矩形空间。静态 Reviewed。

<a id="q10-b08"></a>
## B08 — 复用与裁剪判据（独占）

F018:M006（403–519）双轴必须通过 B09，随后将旧中间面各边相对旧内容原点按新旧尺寸比重映射，加当前原点；用 `AreTransformedRectanglesClose` 及 `INSIGNIFICANT_PIXEL_COVERAGE_SRGB` 比较，不以包含关系替代接近。只读借用状态、无分配、HRESULT、锁或设备；尺寸为零可能进入除法，是否通过前置见 B09。B05 失败使用新理想状态。候选 `GeneratedBrushResources.cs:307–314` 用键相等，未证几何阈值替换。验收分缩放越界、单纯平移、剪辑及退化，实际映射待证。静态 Reviewed。

<a id="q10-b09"></a>
## B09 — 尺寸阈值（独占）

F018:M007（542–602）以 `new/original` 比率判定：小于 1 时比较包含下界，大于等于 1 时比较包含上界，其余含 NaN 返回 false。零原值分支的 FLT_MIN 赋值随后被无条件除法覆盖；不把注释当保护。普通浮点语义下 0/0 拒绝，正值/零可产生 +Inf，若上界为 +Inf 可通过；实际浮点环境仍待证。无引用、HRESULT、锁或设备；B08 分别检查宽高。候选键相等见 B08，未证同一比率判据。验收核两端点、0/0、正/零、NaN 和无限阈值。静态 Reviewed。

<a id="q10-b10"></a>
## B10 — 普通及数组分配（2 方法）

F019:M002/M003（62 → `MemUtils.h:222–223`）把各自 `cb` 和计量 tag 传 ProcessHeap 的 WPFAlloc，不保证清零；共享边界见 [Q06 B10](q06-bitmap-resource.md#q06-b10)。无本地构造、锁、回调或设备动作。源码搜本类 new/限定 operator 仅见 F018:59；普通 OOM 清输出见 B01，数组实际调用未证。候选托管缓存不是同堆分配。核清零不作合同、OOM 与数组 ABI；静态 Reviewed。

<a id="q10-b11"></a>
## B11 — 普通及数组释放（2 方法）

F019:M004/M005（62 → `MemUtils.h:224–225`）将地址交回 ProcessHeap；空值/匹配块合同见 [Q06 B11](q06-bitmap-resource.md#q06-b11)。B02 的 `tilebrush.h:67` 是普通 delete 消费，数组未证。wrapper 不析构、不做数组调整或返回 HRESULT，无锁或设备动作；候选租约回收非同一归堆。核普通/数组实际选中重载与一次释放。静态 Reviewed，ABI 待证。

<a id="q10-b12"></a>
## B12 — 定位原址返回（独占）

F019:M006（62 → `MemUtils.h:226`）原样返回 `pv`，`cb` 不参与写入或分配；见 [Q06 B12](q06-bitmap-resource.md#q06-b12)。有效对齐及容量由调用方保证；不转移所有权，无错误码、锁或设备。B10 未定位本类实际定位 new；候选托管构造不是原址路径。验收先证调用及归属，再核同址且构造前无写入。静态 Reviewed。

<a id="q10-b13"></a>
## B13 — 匹配定位释放（独占）

F019:M007（62 → `MemUtils.h:227`）忽略第二指针，首址交 ProcessHeap；NULL 不进 HeapFree，无本地 HRESULT、锁或设备动作。只有实际选中匹配释放且初始化抛出才可能触发，非堆借用块不满足合同。B10 只见普通 new；候选租约清理不是匹配释放。核调用、异常配置、同堆及一次归还；静态 Reviewed，发射与映射待证。

<a id="q10-s01"></a>
## S01 — F018 支持及物理覆盖（独占）

F018:1–50,64–78,109–122,197–212,253–264,318–401,520–540,603–605 为注释/空白、37 行 PCH、39 行计量初始化。`resources.vcxproj:63` 登记编译输入；`AvalonDebugP.h:192,214–235` 计量启用时挂 `TileBrushResource → CBrushIntermediateCache`，禁用为空；F019:22 声明、62 的分配宏消费 tag。七定义分片以 51,79,123,213,265,402,541 开始，对应限定名命中 52,80,124,214,266,403,542，并与 F019 七声明配对。已核接缝、注释区及文件末；95–103 的 DBG 分支属于 Store，不增键。结构搜索及已核分片无额外自由、模板或匿名定义。候选没有已证计量对应，实际配置/归账待证。

<a id="q10-s02"></a>
## S02 — F019 声明及缓存布局

F019:1–53,59–61,63,68–89,95–133 为注释、声明、布局及空白；54–58、64–67、90–94 是三个内联，62 是六个堆宏调用点。`resources.h:90` 消费本头；22 行计量声明与 F018 配对。36–48 三矩形空间由 B07 生产，B04 存储、B05/B08 消费；127–129 的位图拥有、token、状态是独立字段，B02/B03 负责清理。候选缓存键不证明对象布局、有效包含或 ABI，验收仍待证。

<a id="q10-reconciliation"></a>
## 组末局部双向对账

[F018/F019](../../inventory/m03-resources/files-001.md#L29) ↔ [队列](../../plans/m03-resources/queue-001.md#L20) ↔ [任务](../../checklists/m03-resources/checklist-001.md#q10-expansion) ↔ [签名、支持及待证](../../checklists/m03-resources/methods-q10.md)。F018 七限定定义与七声明逐项对应，支持分片见 S01；F019 三内联及六宏成员，余段 S02，无重复键。16 定义均有勾证和批锚，两个支持片已交付。物理核定用分片、限定定义索引、声明和命中核验，不声称 F018 逐行全文回读。候选与 Q11 不迁入，实际转换、设备、配置及 ABI 待证。仅勾展开与局部对账，转队列 Q11。
