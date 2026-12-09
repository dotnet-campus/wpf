# M08 H61 设备像素着色器效果包装（整类有限静态审计）

<a id="h61-shader-effect-review"></a>

承接[串行交接](../../reviews/m01-av/index.md#m08-serial-after-h68-ordinary-remainder)；[H61／S／C6](../../plans/m08-device/queue-001.md#L61) · [物理归属](../../inventory/m08-device/files-002.md#L46-L47) · [组框](checklist-003.md#h61-task)。读至 `.cpp` 124、`.h` 141 文件末，只有 `CHwPixelShaderEffect`；队列的输入、采样及执行标签不等于此类实现这些阶段。此类只创建、绑定、查询有效性和释放设备对象；没有采样器设置、常量上传或绘制。本页只核普通图形资源合同，不展开生成实现。

## H61a：创建、绑定、归还

| 原定义键（物理键:定义名行）及配对 | 静态合同 |
|---|---|
| [x] [H61a:28](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/HwShaderEffect.cpp#L27-L49) `HRESULT CHwPixelShaderEffect::Create(CD3DDeviceLevel1 *pDevice, BYTE *pPixelShaderByteCode, UINT sizeInBytes, CHwPixelShaderEffect **ppHwPixelShaderEffect)`；h68–72 | 分配失败经 `IFCOOM` 返回内存不足；分配成功先 `AddRef`，再传设备、输入和大小给 `Init`。仅成功时写包装出参并清空局部槽，转交已持有的一份引用；失败不预清出参，共同出口归还未交接的包装引用并返回 HRESULT。 |
| [x] [H61a:61](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/HwShaderEffect.cpp#L60-L78) `HRESULT CHwPixelShaderEffect::Init(CD3DDeviceLevel1 *pDevice, BYTE *pPixelShaderByteCode, UINT sizeInBytes)`；h127–130 | 把已有着色器输入按 `DWORD *` 传给设备创建入口，目标槽为成员 `m_pD3DPixelShader`。`sizeInBytes` 不传给设备创建调用，只在创建成功后作为资源登记的估计大小。设备创建失败跳过登记及 `DBG` 设备记录并传播 HRESULT；本体无重试或回退。`DBG` 字段是无额外引用的设备指针。 |
| [x] [H61a:91](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/HwShaderEffect.cpp#L90-L104) `HRESULT CHwPixelShaderEffect::SendToDevice(CD3DDeviceLevel1 *pDevice)`；h86–87 | 同设备是调用前提，只有 `DBG` 断言；直接把成员指针交给 `SetPixelShader` 并传播 HRESULT。无本地有效性检查、引用转移、重试或状态回滚；不执行绘制，也不从失败码反推实际设备绑定。 |
| [x] [H61a:119](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/HwShaderEffect.cpp#L118-L122) `void CHwPixelShaderEffect::ReleaseD3DResources()`；h112 | 只释放并清空自有像素着色器槽；槽已空时无操作。可用于设备失效／关停回调，也被析构调用；不显式解绑设备，不把成员清空等同于原生对象立即销毁。 |

## H61b：类内生命周期与有效性

| 原定义键（物理键:定义名行） | 静态合同 |
|---|---|
| [x] [H61b:36](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/HwShaderEffect.h#L34-L36) `CHwPixelShaderEffect::CHwPixelShaderEffect()` | 受保护构造，显式体为空，无成员初始化列表或设备调用。成员零值依据类的清零分配合同，不归因于空构造体。 |
| [x] [H61b:38](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/HwShaderEffect.h#L38-L42) `CHwPixelShaderEffect::~CHwPixelShaderEffect()` | 派生析构体调用同一释放入口；若设备此前已经清空该槽，这里不会再释放同一份成员引用。 |
| [x] [H61b:120](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/HwShaderEffect.h#L120-L123) `bool CHwPixelShaderEffect::IsValid() const` | 直接返回 `CD3DResource::IsValid()`；不另查像素着色器槽、设备身份或缓存命中，不添加引用。 |

## 共享去重表（以下均不新增 H61 定义键）

| 锚点 | 复用范围与停止点 |
|---|---|
| [H02 B14](checklist-001.md#h02-b14) | `CreatePixelShader` 是设备边；分配重试及错误映射归 H02，不归入 H61 的 `Init`。复用清零分配及 `ReleaseInterface` 的放引用、清槽合同；本轮不展开宏产物。 |
| [H02 B37](checklist-001.md#h02-b37) | 旧账引用 H61a:61 只是登记接缝，当时只计 H02 的两键；H61a:61 在本页首次按自有定义归账。借用管理器和 `CD3DResource::Init` 的登记仍为边证。 |
| [H57／H67 绑定](methods-shader-binding-state.md#shader-binding-state-review) | 复用设备 PS 绑定转发与状态表的判重、成功记槽、失败清已知位；不重计且不推定原生设备持有期。 |
| [调用侧缓存](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/resources/PixelShader.cpp#L178-L240)／[绑定调用](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/resources/PixelShader.cpp#L257-L275) | 按设备索引取缓存；新建成功后交缓存，之后才发布包装引用。内存类失败传播，其他初次创建失败的通知及直通回退位于调用者，而非 H61；绑定成功后才清 dirty，共同出口释放本次包装引用。仅核交接，不审调用者完整定义、着色器生成或加载实现。 |
| H61a 14–15、H61b 13–14／53／60／90–104 | 计量声明与宏、引用计数宏和条件计量覆写留支持账；覆写的占位标签不是方法返回未实现错误。`DBG` 字段与断言只作条件证据，不增加普通定义键；四处配对声明不另计。 |

**停止点：** 已定位普通显式余键为空；有效构建条件、设备解绑／失效时序、生产绑定与 C6 行为映射及验收保留 `NeedsEvidence`。不判等价或缺实现。正式分母、父组及子门不变。[一次结转](index.md#h61-shader-effect-local) · [唯一续接](../../reviews/m01-av/index.md#m08-serial-after-h61-shader-effect)。
