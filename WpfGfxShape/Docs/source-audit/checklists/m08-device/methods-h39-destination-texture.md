# M08 H39／D／C1 普通目的纹理内容：填充、复用判定与失效

<a id="h39-destination-texture-review"></a>

范围：[H39a／H39b](../../inventory/m08-device/files-001.md#L61-L62) 的普通显式定义；H40 等跨组调用边不计。证据仅为有限静态审查。

## H39a（实现）

| 定义键 | 源码 | 逐键实证 |
|---|---|---|
| `CHwDestinationTexture::Create` | [cpp37–56][create] | 分配包装并写出参，`IFCOOM` 走 HRESULT 清理出口；只在分配成功后 `AddRef`，不分配底层纹理、不填充内容。 |
| `CHwDestinationTexture::CHwDestinationTexture` | [cpp67–88][ctor] | 池和设备分别交给基类；底层纹理与目标指针为空，纹理信息清零、格式未定义、尺寸及复制偏移均零，逻辑有效位为假。 |
| `CHwDestinationTexture::~CHwDestinationTexture` | [cpp99–102][dtor] | 释放持有的背景纹理引用；是包装析构，不等同普通归池。 |
| `CHwDestinationTexture::Contains` | [cpp114–152][contains] | 同目标仅有断言；先取目标尺寸，取尺寸失败走 HRESULT 出口且不写布尔出参；成功按裁到目标尺寸的源矩形判包含。此处不查逻辑有效位或资源有效性，不能单独证明像素可复用。 |
| `CHwDestinationTexture::IsOpaque` | [cpp164–169](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hwdestinationtexture.cpp#L164-L169) | 只按缓存像素格式是否有 alpha 通道判断不透明，不采样像素。 |
| `CHwDestinationTexture::Realize` | [cpp182–190](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hwdestinationtexture.cpp#L182-L190) | 仅断言有效位和纹理指针，然后返回 `S_OK`；不分配、不复制，也不作运行时修复。 |
| `CHwDestinationTexture::SendDeviceStates` | [cpp202–222](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hwdestinationtexture.cpp#L202-L222) | 在有效位与纹理指针断言后先交基类提交 stage／sampler 状态；基类成功才在指定 sampler 绑定纹理，任一步失败传播 HRESULT。 |
| `CHwDestinationTexture::TransformDeviceSpaceBoundsToClippedDeviceSpaceBounds` | [cpp234–258](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hwdestinationtexture.cpp#L234-L258) | 从记录的目标取尺寸，失败直接退出；成功委托 `CalculateSourceRect` 写设备空间裁剪矩形，不写纹理坐标。 |
| `CHwDestinationTexture::TransformDeviceSpaceBoundsToTextureSpaceBounds` | [cpp269–290](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hwdestinationtexture.cpp#L269-L290) | 四边分别减去对应轴的设备空间偏移（转 `LONG`），不裁剪、不缩放。 |
| `CHwDestinationTexture::TransformDeviceSpaceToTextureCoordinates` | [cpp303–329](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hwdestinationtexture.cpp#L303-L329) | 断言背景纹理存在；四边先减设备偏移，再乘对应轴的纹理比例，写浮点纹理坐标。 |
| `CHwDestinationTexture::CalculateSourceRect` | [cpp340–370](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hwdestinationtexture.cpp#L340-L370) | 断言请求边界在目标内；实现复制请求矩形，将各边钳在零与对应目标尺寸之间，没有额外扩边。 |
| `CHwDestinationTexture::SetContents` | [cpp382–639](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hwdestinationtexture.cpp#L382-L639) | 先查目标尺寸／格式，再记录目标及源矩形。纹理缺失、无效、异格式或容量不足时释放并重建（尺寸各自取历史容量与本次需求的较大值）；重建分支在分配前清逻辑有效位，成功使用不可逐出的单级纹理和最近邻钳位。复用底层纹理仍走复制：触及右／下目标边时贴同侧，否则偏移为零；写设备偏移与纹理尺寸倒数，计算变换后按非空子矩形或整个源矩形复制。清理只返回 HRESULT、不统一清位也不回滚：早期查询失败不改变旧状态；原纹理复用时失败可能保留旧有效位；前一子矩形成功后后一项失败，可留下已置真的位及部分写入。子列表全空时不调用 `UpdateSourceRect`，不因返回成功而置真。 |
| `CHwDestinationTexture::UpdateSourceRect` | [cpp651–684](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hwdestinationtexture.cpp#L651-L684) | 两个纹理尺寸均正才向目标提交源／目的矩形和无增引用的纹理指针；复制失败跳过置真且不清旧位；正常落下（含尺寸保护跳过复制）即置真，不代表整个子矩形批完成。 |

## H39b（内联）

| 定义键 | 源码 | 逐键实证 |
|---|---|---|
| `CHwDestinationTexture::GetTextureSize` | [h50–59](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hwdestinationtexture.h#L50-L59) | 将两出参转交背景纹理查询，返回实际底层纹理尺寸而非复制矩形尺寸；无空检查或回退。 |
| `CHwDestinationTexture::GetTextureNoRef` | [h98–99](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hwdestinationtexture.h#L98-L99) | 直接返回成员指针，不 `AddRef`，也不校验逻辑有效位。 |

## 合同边界与局部收口

- **三件事分开。** [H40 池返回包装](methods-h40-destination-texture-pool.md#h40-destination-texture-pool-review)不证明旧像素可用；共享数据取用边在填充成功后才发布输出，失败释放借出引用。H39 的分配条件只决定是否复用底层存储；`Contains` 只证明几何包含，不证明本次复制完成或旧像素仍能用。
- **失效分层。** 底层 `IsValid`、H39 逻辑有效位与 DBG 整面标色互不等同。以 `SetContents` 的 HRESULT 区分本次填充是否成功，不把位仍为真解释为失败回滚，也不把 DBG 标色当成正式失效协议。
- **计键边界。** 本包限定普通显式定义：H39a **13**、H39b **2**，合计 15 键。配对声明、计量分配／池引用宏、隐式方法及跨组调用边均不另计。[DBG 整面标色入口](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hwdestinationtexture.cpp#L686-L731)及 [PERFMETER 标签入口](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hwdestinationtexture.h#L119-L124)只作配置边界旁证，不计入本包：前者取第零级表面、紫色填整面并在出口释放表面，调用点忽略其 HRESULT；后者只返回目的纹理资源计量标签。有效配置、实际像素复用条件／消费者约束、生产绑定、托管映射和验收仍待证，不给出等价或缺实现结论。

[create]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hwdestinationtexture.cpp#L37-L56
[ctor]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hwdestinationtexture.cpp#L67-L88
[dtor]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hwdestinationtexture.cpp#L99-L102
[contains]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hwdestinationtexture.cpp#L114-L152
