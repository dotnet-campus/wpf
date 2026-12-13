# M08 H17／H18／H20 纹理与表面包装：静态整组对账

<a id="h17-h18-h20-static-closure"></a>

按[原物理账](../../inventory/m08-device/files-001.md#L30-L36)逐组反查，不并入 H19、设备或资源管理器。复用六文件全读原证，区分普通正文、条件体和宏支持。

| 原组 | 完整本地范围与闭合判据 |
| --- | --- |
| H17 | [原证](methods-h17-texture.md#h17-texture-review) a1–354/b1–117，共 9/6 个普通体。级数、逐层记账、两种取面路径、mipmap 和释放均已对账。`TextureSurfaceCache` 是计量定义，`RequiresDelayedRelease` 恒真是既审本地体；裸面交接不进入 H18 缓存，继承回收不另计。 |
| H18 | [原证](methods-h18-texture-surface.md#h18-texture-surface-review) a1–136/b1–54，a4 个普通体、b1 个已审条件体。原生表面与包装分别持引用，登记大小为零；`PERFMETER` 的 `GetPerfMeterTag() const` 返回表面计量标签，不改资源状态。分配实例、声明和隐式析构原样保留。 |
| H20 | [原证](methods-h20-vidmem-texture.md#h20-vidmem-texture-review) a1–178/b1–61，a5 个普通体、b1 个已审条件体。工厂择机登记可淘汰，不提前释放；`PERFMETER` 的标签是显存纹理专用。头内 `DEFINE_RESOURCE_REF_COUNT_BASE` [共享宏](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/d3dresource.h#L163-L165)分别转发 `AddRef`／`Release` 并返还基类结果，不新建计数合同，作为本地支持而不重计方法。 |

三组静态本地差集均为空，26 个原键不重计。分配、记账和引用宏只确认源码接线，不认定有效构建展开；回收调度、共享句柄、绑定、候选和验收仍留各原组，正式门不动。
