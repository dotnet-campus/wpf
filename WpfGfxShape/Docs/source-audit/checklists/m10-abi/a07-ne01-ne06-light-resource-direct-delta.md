# A07 NE01–NE06 — 分类光源生产、借用及消费余差

Owner `M10-S2-A07` · [原组](checklist-001.md#a07-task) · [六簇往返](module-verification-a03-a11.md#a07-verification)。只查分类资源到首次消费，不重领 A06 聚合、全 shader 或已读 P08–P13 函数体。原生短路径相对于 `src/Microsoft.DotNet.Wpf/src/WpfGfx/core`。

**全集。** [P01–P07 → P14](a07-p14-reconciliation.md#evidence) 按物理键连 P08–P12：15 源＋6 头，双向差集及重复均 0。[宏收口](a07-lights-static-closure.md#a07-disposition) 的 `A07b:{85,126,166,223}@222–227` 各按类独立且不与显式键相交；与[权威账](index.md#a07-closeout)核得两文件 45／45，双向差集及重复均 0。P13 共用宏体、计量和 DBG 字段不加键。

- **NE01／02：内嵌 realization 的写入和发布。** `resources/{ambientlight,directionallight,pointlight,spotlight}.cpp` 的 GetRealization（分别约 :58–77、:61–86、:67–94、:65–98）先清有效 out 槽，动画同步通过后调用分类 `Set`，成功才返回成员地址。方向灯局部 direction 在同步前从字段取值，而颜色传址在同步后；聚光局部 position/direction 和角度转换在同步后，角度入 Set 前由度转弧度。此处只确认求值顺序，不断言某字段有动画更新或失败时回滚成员。各 `ClearRealization` 为空，不是显式 delete。
- **NE03／06：首次消费与借用边界。** 上述四文件 PreRender（各文件 :36–61 内）先检查获取结果。环境灯直接注册；方向灯以 `ViewSpace`、scale=1 变换再注册；点灯和聚光先取上 3×3 行列式绝对值的立方根，仅非零才变换并注册，非零比较不是有限性校验。借用不单分配、未见 AddRef；失败不发布给 walker。注册后持多久仍回 A06，不把原查无直接 `new CMILLight...` 当有效编译分配闭包。
- **NE04／05：分开实际消费点。** 限 core 的精确查询，`api/api_lightdata.cpp:654` 对工作向量虚调用 `GetSpotlightFactor` 供 CPU 贡献；:846、857 以 `IsSpot` 划开 GPU 上传顺序并 `IFC` 调用。查询分类、数值因子及上传失败是三种合同；GPU 回边接 [P11](a07-p11-shader-upload.md#a07-ne04) 和 A06 [P13](a06-p13-shader-pass.md#a06-ne01)，不增加聚合方法或假定整批回滚。
- **候选分类生产。** `WpfGfxShape/Code/WpfGfxShape/Core/GeneratedValueResources.cs:258–261` 确实按四个资源类型各 `new` 对应托管类，与 `Generated3DResources.cs:261–264` 的声明相接；只证资源工厂分类，不是 A07 realization、查询、计量分配或 shader 绑定。

**净减 4 束有界静态余边；六簇均保留，方法 +0／+0。** 尚需有效 x86/x64 布局、DBG、计量与释放配对及候选消费绑定；数值边界、部分写入和借用寿命另行授权观察。四格 `NotRun`，`Stage3=GlobalLocked`。
