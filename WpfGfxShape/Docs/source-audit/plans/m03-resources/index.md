# M03 core/resources 第一阶段文件级计划

## 范围与状态

- Stage1PlanReady / FileInventoryComplete：201物理文件、0子目录、105唯一文件组、8互斥子域。
- 唯一原始范围：`src/Microsoft.DotNet.Wpf/src/WpfGfx/core/resources/**`，owner=M03，遵守[唯一归属](../../inventory/ownership.md)。
- 类型分母Unknown、方法分母Unknown；MethodInventoryIncomplete / InventoryIncomplete，不预造空方法页。
- 全部mapping=NeedsEvidence、review=NotReviewed、finding=NoneRecorded（非无缺陷）、x86=NotRun、x64=NotRun。
- 第二阶段GateClosed；没有语义审查/等价/缺实现结论。原始与候选revision/hash及官方二进制绑定Unknown。

## 完整物理清单与fileId覆盖对账

原始目录递归枚举上限500，实际201文件，无子目录、无截断；不以项目Include、命名搜索或方法命中数推分母。
所有路径按实际大小写；没有排除/隔离未登记项；h/cpp通常配对，单文件仍独立归属。

| 清单 | 唯一fileId闭区间 | 物理行数 | 分类 | 唯一队列/组 | 分组复算 |
|---|---|---|---|---|---|
| [files-001](../../inventory/m03-resources/files-001.md) | M03-F001–M03-F071 | 71 | NE70/G1 | [queue-001](queue-001.md)，Q01–Q37 | 34对+3单=71 |
| [files-002](../../inventory/m03-resources/files-002.md) | M03-F072–M03-F141 | 70 | NE69/G1 | [queue-002](queue-002.md)，Q38–Q73 | 34对+2单=70 |
| [files-003](../../inventory/m03-resources/files-003.md) | M03-F142–M03-F201 | 60 | NE57/G2/B1 | [queue-003](queue-003.md)，Q74–Q105 | 28对+4单=60 |
| 合计 | M03-F001–M03-F201，无缺号/交叠 | 201 | NE196/G4/B1 | 105组 | 96对+9单=201 |

上表三个不相交连续区间与队列逐行fileId集合相等，覆盖全部201个ID；组内不重用ID，页间不重叠。
单文件组Q09/Q20/Q25/Q46/Q51/Q77/Q78/Q79/Q80，其余96组均2文件；每个物理文件恰一owner/一组。
NE=NeedsEvidence内容/来源待核；Generated=4见自动生成标记；Build=1项目；Data独立分类=0，但F038保留生成数据布局合同。
ThirdParty/Handwritten/Tool/Debug均无已确认分类行，不证明NE中不存在相应来源。全部201项保留，不把生成/支持排除或虚计方法零。
文件规划覆盖201/201，不是方法覆盖率；全源总分母仍Unknown，须M13全根对账。

## 八子域与串行有限批

| 域 | 文件合同 | 队列记录与顺序 |
|---|---|---|
| S 生成/值/追踪/构建支持 | 生成布局/解包/指令、值资源、PCH/聚合/项目、ETW | 队列域S；先布局/配置，再解包/值/消费者 |
| T 二维/三维变换 | 基类、旋转、矩阵、缩放、平移、组 | 队列域T；先基类/值依赖，再具体变换/组合 |
| G 几何/笔/guideline/sink | 几何资源/路径包装、笔/虚线、字形几何sink | 队列域G；基类→数据/路径→组/组合→消费 |
| B 画笔/缓存/realizer | 画笔家族、缓存模式、上下文、工具、中间实现器 | 队列域B；基类→参数/坐标→缓存→realization |
| I 图像/字形/媒体资源 | 来源、bitmap/双缓冲/D3D/绘图图像、glyph与视频slave | 队列域I；来源寿命→更新→设备/媒体消费 |
| V 绘制/节点/视觉 | Drawing家族、RenderData、node、Visual3D/Viewport | 队列域V；引用图→指令/状态→遍历/恢复 |
| D 三维场景/遍历 | 相机、光源、材质、网格/模型、walker | 队列域D；资源依赖→变换/投影→遍历/消费 |
| E 效果/shader | 基类、模糊/阴影、隐式输入、shader与字节资源 | 队列域E；参数/字节→依赖→软硬件执行桥 |

每组恰一个域；这是物理文件合同排程，不根据名称断言所有方法职责。
[dependencies](dependencies.md)给域间顺序/风险与外模块前置；[mapping](mapping.md)给每组引用的实际候选入口与缺证据动作。
候选`WpfGfxShape/Code/WpfGfxShape/`允许共享实现；同名/入口存在不认定方法已映射。
每组第二阶段先完整枚举详细方法（含自由函数/构析/模板/宏/运算符/可执行内联/条件分支），声明定义去重。
再按1类或1–5方法执行；复杂方法单独，大类继续拆；生成大文件按资源/指令合同切片，不授权整文件无限审查。

## 未定范围、交付门与唯一续接

- 未定：196项NE分类；所有类型/方法详细分母、条件变体、生成producer、候选partial/消费者与直接对应、revision/hash。
- 原始只读生成头/入口、precomp与项目局部；候选只目录/类型入口与短段，准确读取范围见mapping。未读完整方法不虚计方法数。
- 全部模块阶段一Ready且M13全根对账后才可开第二阶段，每正式小批先建详细方法分母；现在仍GateClosed/NotReviewed。
- 本轮只读必要源码与写Docs；无终端/脚本/构建/测试/运行/发布/子委派/源码改动/artifacts整理。
- 交付回读：三页files、三页queue、index、mapping、dependencies、module-index、README，共11文件。
- 唯一下一阶段一任务：M04 m04-geometry，`src/Microsoft.DotNet.Wpf/src/WpfGfx/core/geometry/**`；不启动第二阶段，不扩展M03未读方法。
