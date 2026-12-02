# M03/B/Q09 BrushContext 支持账

[任务](../../checklists/m03-resources/checklist-001.md#q09-expansion) · [原队列](../../plans/m03-resources/queue-001.md#L19) · [F017](../../inventory/m03-resources/files-001.md#L28) · [唯一续接](../m01-av/index.md#stage2-evidence-blocker)。Owner M03/B/Q09。

<a id="q09-s01"></a>
## S01 — 唯一物理片（独占，零方法）

- [x] F017 `BrushContext.h:1–100`。全文回读：1–36 为注释、`#pragma once` 与前向声明；37–96 是十字段聚合，不含构造体、内联、条件方法、函数宏或默认成员初值；余行空白。隐式成员不计。`resources.h:63` 包含本头。

`drawingcontext.cpp:58–65,111,130` 写组合借用、2D/3D 标志、3D 无限 sample clip 和 content bounder 生命周期。F017:44–68 区分 3D 标记、世界→采样矩阵、相对尺寸 bounds、世界可见 bounds 与采样剪辑，不能把 2D 剪辑当 3D。F017:71–95 包含借用设备、非重入 bounder、程序画刷中间面开关、合成模式、RT creator 和 adapter；`BrushRealizer.cpp:592` 写 adapter，`ViewportAlignedIntermediateRealizer.cpp:102–109` 消费并处理无效 token，[Q08 B07](q08-brush.md#q08-b07) 消费合成模式，[Q04 B05](q04-bitmap-cache-brush.md#q04-b05) 消费设备、尺寸、RT creator。外部消费者不迁入。

候选 `Direct3D9ImmediateBrushRealizer.cs:20–39` 有 cache index 与委托资源矩阵外支；`GeneratedBrushResources.cs:267–280` 有 consumer bounds/变换的缓存入口。均不能证明聚合布局、2D/3D 默认值或 borrowed 对象一一对应。验收待证：追实际初始化、二维/三维剪辑、bounder 排他占用、adapter fallback 和目标 ABI；不凭同名补齐。

- [ ] 正式验收：有效布局/初始化与上述实际消费者映射仍待证。

<a id="q09-reconciliation"></a>
## 局部对账

物理 F017 ↔ 原队列 Q09 ↔ 组任务 ↔ S01 唯一支持片、零定义及上列逐项证据。F017:1–100 全归 S01，外部生产者、消费者与候选不迁入，无遗漏、重复或未分派静态路径。仅关闭局部交付，按队列转 Q10。
