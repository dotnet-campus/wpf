# M08 设备着色器 profile、对象创建与局部引用归还

<a id="device-shader-review"></a>

从[唯一串行入口](../../reviews/m01-av/index.md#m08-shader-profile-next)接手。以同一 `IDirect3DDevice9` 的 VS／PS profile 为起点，跟到 H02 的对象创建出口和直接调用方的局部引用归还。只核普通图形 API、所有权和 HRESULT；不展开生成／发射实现、常量、设备失效或候选映射。

| 本批原定义键（物理组＋签名） | 正常 API 与失败合同 |
|---|---|
| [X06 PS](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/common/DirectXLayer/D3DX9/shader_compiler_dx9.hpp#L134-L138) · `std::string get_pixel_shader_profile_name<IDirect3DDevice9>(IDirect3DDevice9*)` | 借用设备指针，原样传 `D3DXGetPixelShaderProfile`；返回值构造 `std::string`，无本地空指针分流、默认值或 HRESULT。 |
| [X06 VS](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/common/DirectXLayer/D3DX9/shader_compiler_dx9.hpp#L152-L156) · `std::string get_vertex_shader_profile_name<IDirect3DDevice9>(IDirect3DDevice9*)` | 同一合同，调用 `D3DXGetVertexShaderProfile`。两条均不能把 SDK 返回空指针解释为包装返回空串；SDK 对设备及无支持 profile 的具体行为留待证。 |
| [X32 PS](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/common/DirectXLayer/XMath/shader_compiler_xm.hpp#L125-L184) · `std::string get_pixel_shader_profile_name<IDirect3DDevice9>(IDirect3DDevice9*)` | 设备非空才调用 `GetDeviceCaps`，仅 `SUCCEEDED` 后读 `PixelShaderVersion`。2.0／2.2／3.0 对应 `ps_2_0`／`ps_2_a`／`ps_3_0`；4.0 在至少 32 个临时寄存器且满足源码五项 PS20 能力位时选 `ps_4_0_level_9_3`，否则至少 12 个时选 `ps_4_0_level_9_1`。其余保留 `ps_3_0`，包括空设备、查询失败、未匹配版本和 4.0 未达门槛。 |
| [X32 VS](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/common/DirectXLayer/XMath/shader_compiler_xm.hpp#L198-L253) · `std::string get_vertex_shader_profile_name<IDirect3DDevice9>(IDirect3DDevice9*)` | 同样以 `SUCCEEDED(GetDeviceCaps)` 决定是否读 `VertexShaderVersion`。2.0／2.2／3.0 对应 `vs_2_0`／`vs_2_a`／`vs_3_0`；4.0 在至少 32 个临时寄存器且支持 predication 时选 `vs_4_0_level_9_3`，否则至少 12 个时选 `vs_4_0_level_9_1`；其余保留 `vs_3_0`。两条 X32 都不返回查询 HRESULT；默认字符串不证明支持。 |

<a id="h02-b47"></a>

## H02 / B47：profile 消费与设备对象交接

- [x] **H02-B47/M001** [`HRESULT CD3DDeviceLevel1::CompilePipelineVertexShader(PCSTR, UINT, IDirect3DVertexShader9 ** const)`](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/d3ddevice.cpp#L4196-L4230)：从 `m_pD3DDevice` 取 VS profile，编译调用以其为输入；仅编译成功才调用 `CreateVertexShader` 写调用方槽，创建结果接替编译 HRESULT。失败经 `handle_errors_and_transform_hresult`，统一经 `HandleDIE` 返回。
- [x] **H02-B47/M002** [`HRESULT CD3DDeviceLevel1::CompilePipelinePixelShader(PCSTR, UINT, IDirect3DPixelShader9 ** const)`](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/d3ddevice.cpp#L4241-L4275)：对应 PS profile 和像素对象；同样仅在编译成功时尝试创建，创建失败与编译失败走同一诊断入口，最终经 `HandleDIE` 返回。

两入口的两个局部 `shared_ptr` 覆盖同步调用与诊断，创建只借用编译缓冲的数据视图；局部句柄离开作用域时归还。入口不先清调用者出参、不在本地释放已返回的着色器接口；编译失败不调用创建，不能据包装断言原生创建失败会清空出参。创建重试、原生写槽与 HRESULT 复用 [B14/M005–M006](checklist-001.md#h02-b14)，诊断与缓冲复用[既有编译账](index.md#shader-compile-local)和[归属账](index.md#shader-compiler-ownership-local)。[H02b:350–360](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/d3ddevice.h#L350-L360)及 X06／X32 的成员模板原型、X18 主模板只配声明。

**交还边（不计定义）：** [H69a `DerivePipelineShader`](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hwsurfrtdata.cpp#L218-L246)的两个接口槽初始为空；先取得 VS 再取得 PS，任一步失败跳到共同清理。两者成功才交包装工厂，包装失败也走同一清理；成功和失败都归还两个局部接口。这里只证明调用方引用归还，不把传参当成转移所有权，也不展开包装持有、缓存或输入来源。

**停止点：** 只登记上表 X06／X32 各两条和 B47 两条。已审创建、错误处理、缓冲、配对声明、H69a 调用边及外部 SDK 不重计；权威增量见[局部结转](index.md#device-shader-profile-resource-local)。SDK 实际行为、后端生产绑定、失败出参和错误映射观察留原组待证；不据静态证据推进验收。
