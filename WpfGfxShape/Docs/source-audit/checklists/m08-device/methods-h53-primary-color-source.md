# M08 H53 主色源普通接口

<a id="h53-primary-color-source-review"></a>

**范围：** H53／B／C4；[单一物理键](../../inventory/m08-device/files-002.md#L31)，[头文件 L1–72 全读](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/HwPrimaryColorSource.h#L1-L72)。

| 位置 | 有限静态证据 |
|---|---|
| h27–47 | 接口让图元向管线提供设备所需的主色源信息：准备设备相关色数据并指定主混合操作与操作数；纹理阶段和顶点格式不归接口选择。准备、缓存、缩放和环绕是职责说明，不是此头内的实现。 |
| h51、h53–69 | h51 是类前置声明。`IHwPrimaryColorSource` 唯一成员为 `virtual HRESULT SendOperations(CHwPipelineBuilder *pBuilder) PURE`（h66–68），标注为一个非可选的 in/out builder 参数；提交主混合操作和色源，接口不返回色源对象，也未声明引用转移。它是纯虚声明，无方法体、显式内联或本地条件定义。 |
| 直接消费 | [H52a:172 既有派发证据](checklist-002.md#h52-builder-entry-review)：共享 builder 用 `this` 调用 `SendOperations`；失败直接走 HRESULT 返回，跳过效果、几何修饰、照明和裁剪，此处无回滚。固定功能走同一派发；[H59 着色器路径](methods-h59-shader-builder.md#h59-shader-builder-review)也复用它。[H49 线性画刷](methods-h49-linear-brush.md#h49-linear-brush-review)和[H54 径向画刷](methods-h54-radial-brush.md#h54-radial-brush-review)仅为既有实现回链，不重审、不重计。 |

**局部结论：** 1 条声明级支持；自有普通显式定义 0，已定位差集 0，局部 known／原生静态 Reviewed 均不增。声明、前置声明和跨组调用均不产生方法键。此结论不是正式零分母；正式支持、有效配置、C4 生产绑定、候选映射和验收仍待证，留原归属，不续查运行事项。

<a id="material-primary-static-closure"></a>

## H43／H53 整组静态对账

- **H43（两文件）**：[a1–511/b1–222 原证](methods-h43-mesh-pass.md#h43-ordinary-remainder-review)的 17/3 个普通体包含共用生命周期、三个派生工厂/遍设置及显式拒绝 builder 的返回路径。头部三类 `DEFINE_REF_COUNT_BASE` 各引用[同一宏](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/common/shared/RefCountBase.h#L74-L76)，从源码上分别转发 `AddRef`/`Release` 给 `CMILRefCountBase`；无第二份计数状态，计量分配及配对声明只作支持。固定功能和设备派发不重审。
- **H53（单文件）**：复核全文至 72，唯一纯虚 `SendOperations(CHwPipelineBuilder *)` 与上表一致；无本地方法、条件分支或额外接口。以 H52 既审派发及 H49/H54 既审实现作为直接边，不转移归属。

两个原组、三个文件本地定义及支持差集为空；20 个既审普通键不重计。生产绑定、有效配置、映射和运行不外推；正式门不动。
