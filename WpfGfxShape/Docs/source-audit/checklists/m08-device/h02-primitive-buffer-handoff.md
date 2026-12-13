# M08 H02 顶点输入与图元缓冲交接

<a id="h02-primitive-buffer-review"></a>

按 [原定义索引](h02-remainder-inventory.md) 和 [B39](checklist-001.md#h02-b39) 去重；以下两体均属 H02b `CD3DDeviceLevel1`，不是 H04 缓冲类的定义。参数是有效的可写输出槽，无本地空检查。

| 新增源码 Reviewed | 遇 FVF 失败时仍成立的交接 |
| --- | --- |
| [`HRESULT StartPrimitive(CD3DVertexBufferDUV6 **)` b626–632][duv6] | 先清 DUV6 逻辑顶点数，再写本成员地址，最后用 `CD3DVertexXYZDUV6::Format` 调 `SetFVF`，直接返回其 HRESULT。 |
| [`HRESULT StartPrimitive(CD3DVertexBufferXYZNDSUV4 **)` b634–640][normal] | 同顺序作用于另一个成员，选 XYZ/Normal/Diffuse/Specular/TEX4 对应的类型格式；不从 DUV6 继承布局。 |

两者不分配、不转移缓冲所有权、不绘制，FVF 失败既不撤销写出地址也不恢复计数。旧 DUV2 重载相反先写地址后清计数，仍为 B39/M002。`EndPrimitiveFan` 是 B39/M003，DUV2/DUV8 泛型缓冲借用是 B40/M008–009，均有原证，无新增结束或借用键。H19 格式与 H57 状态提交只回链，不将静态 FVF 枚举推为实际布局。净增两键，H02 仍未关组。

[duv6]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/d3ddevice.h#L626-L632
[normal]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/d3ddevice.h#L634-L640
