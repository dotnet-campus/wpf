# A08 NE01–NE10 — 网格发布与直接消费余差

Owner `M10-S2-A08` · [原组](checklist-001.md#a08-task) · [十簇往返](module-verification-a03-a11.md#a08-verification)。只追资源发布到直接消费，不递归进入设备或重领 A06 CPU 光照。原生短路径相对于 `src/Microsoft.DotNet.Wpf/src/WpfGfx/core`。

**全集。** [P15](a08-mesh3d.md#p15) 从 P01–P04 原始盘点逐键往返 P05–P13 与独立签名，19 源（含自由及嵌套体）＋10 头，双向差集及重复均为 0。P14 支持不计，之后[宏收口](a08-mesh3d-static-closure.md#a08-disposition)分别核 `A08b:37@54–56` COM 与 `A08b:38@222–227` 分配，不与显式键相交；两文件 **38／38**，双向差集及重复均 0，与[权威账](index.md#a08-closeout)吻合。

- **NE01／04／05／08／10：创建、失败及发布。** 复用 [M03 Q57/F108:M001–M004](../../reviews/m03-resources/q57-mesh-geometry3d.md) 的独立实读：输入按有效三角前缀裁定，资源提供 UV double 路径和原地归一化法线；候选解包不证明裁定或法线行为。最终成功才发布，缓存持有一引用，返回非空另加引用；成功空与失败分开。Create 内部失败释放与 Realize 在 Create 成功后、复制失败的清理缺口不是同一条：后者文本只返回 `hr`，未见释放局部引用；保留失败可达性与引用余额，不判已实证泄漏。Clone、写入和缓冲计量复用 A08 P08/P09/P14，别名／短数组等边界不由资源来路消除。
- **NE02／03／07：原借用的首个窗口。** `hw/hw3dgeometrystreambuffer.cpp:1254–1306` 取 positions／indices／UV 后给 `SetArrays`，字节数仅用于断言，实际传顶点及索引数；无索引时要求空指针并用顶点数给后续路径，不造索引数组。`hw/hwshader.cpp:135–163` 在 pass 循环前取 normals 指针及字节数，不复制；回挂 A06 的 pass 操作，不把缓存有效、实际线程或跨帧保活判定为已证。
- **NE06／09：实际持有者与释放。** `resources/geometrymodel3d.cpp:40–100` 由非空 realization 调 `GetBounds` 计算裁面所需深度，Cleanup 释放本地网格；`resources/modelrenderwalker.cpp:123–207` 跳过空或无可画材质，取得网格后分正常材质、仅 bounds 两支，恢复变换后释放引用。两处都是直接取得并释放具体对象，不是查询 `IID_IMILMesh3D` 的证据；K0 仅转发。未从该窗口推得接口偏移、跨侧等价或全部异常出口。

**净减 3 束有界静态余边；10 簇不销项，方法 +0／+0。** 双架构有效宏、计量及 COM 布局/绑定待产物；失败可达性、引用余额、借用和缓存行为待另行授权验证。四格 `NotRun`，`Stage3=GlobalLocked`。
