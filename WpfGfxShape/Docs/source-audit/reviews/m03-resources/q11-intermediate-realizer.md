# M03/B/Q11 中间实现基类组账

[签名/支持](../../checklists/m03-resources/methods-q11.md) · [原队列](../../plans/m03-resources/queue-001.md#L21) · [唯一续接](../m01-av/index.md#stage2-evidence-blocker)。Owner M03/B/Q11。

<a id="q11-b01"></a>
## B01 — 构造

F020:M001（107–128）保存 context、两矩阵及可空缓存参数的借用地址，把 viewport 的 double XYWH 转存为 float LTRB；不保留 viewport 地址、不分配/加锁/接触设备、不返回状态。`DeviceAlignedIntermediateRealizer.cpp:40` 与 `ViewportAlignedIntermediateRealizer.cpp:45` 转发至基类，后者的缓存只作交叉引用。候选 `GeneratedShaderInputScope.cs:15–37` 存变换与尺寸但负责求范围并可拒绝，不能证明这个构造、借用期限或 ABI。验收区分无缓存、含缓存、分数边界和有效期间借用；实际精度和映射待证。静态 Reviewed；已补回读签名、勾证、计数与续接。

<a id="q11-b02"></a>
## B02 — 创建中间面及绘图上下文（独占）

F020:M002（139–215）按 tileMode 转 wrap，指定 ForBlending、3D 时另加 ForUseIn3D；先经 context 的 creator 写出中间面，再发 ETW、清透明、创建绘图上下文并压入表面矩形裁剪。IFC 首失败返回；本体未预清两个输出、未回滚已发布对象或释放它们，调用者须按实际完成阶段管理引用；Cleanup 只对局部 pRTInternal 执行释放，它在本体内未获值。无新增本地锁，不把设备/回调下游当无副作用。原 `DeviceAlignedIntermediateRealizer.cpp:186–199` 成功后再压变换，`ViewportAlignedIntermediateRealizer.cpp:1130` 转发基类入口。候选 `GeneratedShaderInputScope.cs:15–37` 是尺寸/变换计算，不证同样的双输出接口；`GeneratedSoftwareBlurEffect.cs:70–81` 有单独位图创建、绘制和 finally 释放。验收核 2D/3D 标记、透明清理与裁剪，以及面创建、清面、上下文创建和压裁剪各失败阶段的输出、引用和后续行为。静态 Reviewed，实际设备、ABI 和映射待证。

<a id="q11-s01"></a>
## S01 — F020 PCH 与坐标说明

F020:1–106,129–138,216–219 为 PCH（20 行）与文档、空白；`resources.vcxproj:64` 收录本单元。21–96 区分平铺时 viewport→世界缩放/去缩放及采样分支、理想表面到整数表面的映射；非平铺使用较直接的 viewport→sample 路径。文档不另计定义，也不证明运行时单位。B01 保存矩阵，派生计算/消费见 B02 的两个原调用；候选 `GeneratedShaderInputScope.cs:15–37` 仅为分解与表面范围近邻。需核有效构建包含、空间顺序和真实采样。

<a id="q11-s02"></a>
## S02 — F021 声明与尺寸上限

F021:1–72 无本地定义；45–51、55–61 分别配对 F020 的构造与创建，65–69 的指针/视口字段由 B01 写、派生及 B02 读。`precomp.hpp:72` 包含此头；29 行 2048 是数据型常量，非方法，`DeviceAlignedIntermediateRealizer.cpp:316–334` 和 `ViewportAlignedIntermediateRealizer.cpp:1005–1075` 在派生尺寸合同中使用，不是 B02 本地校验。没有候选共用上限的直接证据；实际包含、目标设备边界与布局待证。

<a id="q11-reconciliation"></a>
## 组末局部双向对账

[F020/F021](../../inventory/m03-resources/files-001.md#L31) ↔ [队列](../../plans/m03-resources/queue-001.md#L21) ↔ [任务](../../checklists/m03-resources/checklist-001.md#q11-expansion) ↔ [签名、支持及待证](../../checklists/m03-resources/methods-q11.md)。F020 两定义为 B01/B02，余段 S01；F021 全归 S02，声明只配对不计。无遗漏、重复或未分派本地路径；派生和候选仅交叉引用。正式布局、设备消费与失败引用待证；仅勾局部对账，转 Q12。
