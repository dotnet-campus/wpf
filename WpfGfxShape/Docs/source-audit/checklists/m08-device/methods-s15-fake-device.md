# M08 S15 ShaderGen fake device（静态整组）

<a id="s15-fake-device-review"></a>

[原队列 Q／CA](../../plans/m08-device/queue-002.md#L25) · [S15a/b](../../inventory/m08-device/files-003.md#L37-L38)。读至 [CPP 276][cpp]、[头 184][hdr] 文件末；S15b 只有配对声明和一个引用计数字段，不把 `STDMETHOD` 或 `THIS` 声明宏另计正文。

| S15a 已审定义／逐键定位 | 静态合同 |
| --- | --- |
| `Create(IDirect3DDevice9 **)` 24–37 | 分配后先检查失败，成功才发布指针并转交初始引用；失败未写输出。 |
| `CFakeDevice()` 46–49；`~CFakeDevice()` 58–60 | 初始引用为一；析构体为空，无原生设备可释放。 |
| `AddRef()` 69–73；`Release()` 82–91 | 直接增减字段，非原子；减至零自删并返回局部快照。 |
| `CreatePixelShader(const DWORD *, IDirect3DPixelShader9 **)` 101–108；`CreateVertexShader(const DWORD *, IDirect3DVertexShader9 **)` 118–125 | 不读取 shader 或写输出；直接返回 `D3DERR_INVALIDCALL`，不同于断点桩。D3DX 是否继续仅是源码注释，不视为运行证据。 |
| `GetNPatchMode` 188、`GetSoftwareVertexProcessing` 190、`GetNumberOfSwapChains` 253、`ShowCursor` 256、`GetAvailableTextureMem` 264 | 五条独立正文：`DebugBreak` 后返回标量零，不更新状态。 |
| `GetGammaRamp` 246、`SetGammaRamp` 247、`SetCursorPosition` 257 | 三条 `void` 正文仅断点；不写输出或改状态。 |
| `QueryInterface` 142；[144–265][stubs] 除上述八行；[268–274][lh] | 122 条 `STUB` 实例，一行就是一个完整签名键。138–139 的单一宏正文先 `DebugBreak` 再返回 `E_FAIL`（若继续执行），不写输出；包括 `QueryInterface`，不提供普通 COM 查询语义。同名 `PresentEx`、GPU 优先级按参数分开，不按名字合并。 |

静态对账：S15a **137** 个键（15 个显式括号正文、122 个仓内 `STUB` 实例）；S15b **0** 个正文。宏定义本身不另计；末尾 LH 注释不是预处理条件。不推定 SDK 宏实际展开、ABI 或候选 `NotImplemented`。[S14](methods-s14-code-generator.md#s14-code-generator-review) 与 [S16 初始化／效果加载][consumer] 各从工厂取引用交 D3DX，析构负责释放；并非生产 D3D9 设备。无新增 methodId；静态差集移出 S15，正式门、环境及运行不变。

[cpp]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/shaders/ShaderGen/Device.cpp#L1-L276
[hdr]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/shaders/ShaderGen/Device.h#L1-L184
[stubs]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/shaders/ShaderGen/Device.cpp#L144-L265
[lh]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/shaders/ShaderGen/Device.cpp#L268-L274
[consumer]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/shaders/ShaderGen/ResourceGen.cpp#L35-L125
