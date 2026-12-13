# M10 A02 — 基础画刷静态收口

[原账](checklist-001.md#a02-task) · [权威账](index.md#a02-closeout) · [差集](static-open-difference.md#closeout-delta) · [动态](../../reviews/m01-av/index.md#m10-a02-closeout-next)。复用[盘点与支持](a02-basebrushes-inventory.md#a02-support-boundary)和[显式对账](index.md#a02-finite-reconciliation)：两原文件，13 源＋10 头（含一个仅 DBG 的定义），23 个逐签名评审均保留。13 配对声明、2 纯虚、无本地方法体的缓存子类、共享模板实例、签名与控制流宏不增定义。

**消费与支持。** 原 `core` 查 `CMILBrushWithCache|GetColorData(`，除了 A02 自身，A03 位图类与基础梯度类复用缓存基类；资源线性/径向梯度的 CopyFrom 写边与软/硬渲染颜色源读边对应 [P09](a02-p09-color-data-view.md#a02-p09-evidence)。借用对象、元素缓冲和缓存 token 不合并为一个寿命保证。生成枚举及结构、共享缓存及容器按原 owner 回链，PCH 文本不证明实际生效。

**候选与递延。** 复用 P01–P12 的 K3 有界对照，尤其 [P09](a02-p09-color-data-view.md#a02-p09-ne01) 的借用视图及 [P12](a02-p12-gradient-lifetime.md#a02-p12-ne01) 的构析边；不把观察到的绘制或数据路径认成原可写成员别名、缓存失效或寿命的等价实现。后续经授权核有效宏/生成布局、缓冲和 token 消费、拷贝失败及退出清理，按实际双架构绑定验证。原各待证不关闭。

<a id="a02-disposition"></a>
两原键静态收口，A02 **23／23**，+0／+0；正式验收未勾，四格 `NotRun`，`Stage3=GlobalLocked`。
