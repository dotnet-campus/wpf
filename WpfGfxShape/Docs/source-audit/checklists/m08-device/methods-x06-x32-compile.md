# M08 X06／X32 普通着色器编译与诊断

仅核对普通编译 API 的输入、输出、诊断寿命和失败清理。按原文件键分别登记；[X18 声明及两后端缓冲包装](index.md#shader-compiler-ownership-local)只回链，不重计。下述输出槽变化仅指两个槽独立、包装操作正常完成的静态路径。

<a id="x06-compile"></a>
## X06 — D3DX9

- [`compile` L81–122](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/common/DirectXLayer/D3DX9/shader_compiler_dx9.hpp#L81)：将内存中的输入字符串及转为 `UINT` 的长度、入口名、目标 profile 和 `flags1` 传给 `D3DXCompileShader`；`flags2` 不使用，不传宏表或 include 处理器，不请求常量表。两个 API 原始输出预先置空，返回原 `HRESULT`。
- 成功时替换着色器槽、清空诊断槽；失败时清空着色器槽、替换诊断槽。重置只放下该槽先前持有的共享引用；其他持有者不受影响。被选中的原始接口进入由 `shared_ptr` 管理的 `buffer_d3dx`，其 `ComPtr` 从原始指针构造，并非显式接管 API 返回的引用；本入口未见配对释放，也未处理非选中原始输出（如成功时的警告）。失败分支无底层诊断指针的非空检查，因此非空包装不保证有诊断数据。
- [`handle_errors_and_transform_hresult` L167–193](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/common/DirectXLayer/D3DX9/shader_compiler_dx9.hpp#L167)：对 `D3DERR_INVALIDCALL`、`D3DXERR_INVALIDDATA`、`E_FAIL` 写入局部映射值，但实际返回原 `hResult`。调试条件下经传入共享句柄借用诊断文本并同步交给跟踪调用，方法自身不延长寿命，也不检查句柄或底层对象是否为空；非调试路径不读取诊断。未验证 SDK 实际输出或调用方寿命。

<a id="x32-compile"></a>
## X32 — XMath

- [`compile` L75–113](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/common/DirectXLayer/XMath/shader_compiler_xm.hpp#L75)：将内存中的输入字符串及字节数、入口名、目标 profile、`flags1` 和 `flags2` 传给 `D3DCompile`；不传源名称、宏表或 include 处理器。两个 API 原始输出预先置空，返回原 `HRESULT`。
- 成功时替换着色器槽、清空诊断槽；失败时清空着色器槽、替换诊断槽。重置只放下该槽持有的共享引用。被选中的原始接口进入 `buffer_xm`，其 `ComPtr` 同样从原始指针构造，不是显式接管；本入口未见 API 返回引用的配对释放，也未处理非选中原始输出。失败分支同样不以底层诊断指针非空作为包装前提。
- [`handle_errors_and_transform_hresult` L262–288](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/common/DirectXLayer/XMath/shader_compiler_xm.hpp#L262)：对 `D3DERR_INVALIDCALL`、`DXGI_ERROR_INVALID_CALL`、`E_FAIL` 写入局部映射值，但实际返回原 `hResult`。仅在调试宏启用且未定义 `TESTUSE_NOTRACETAG` 时借用诊断文本并同步交给跟踪调用；不延长寿命、不检查句柄或底层对象是否为空。其他配置不读取诊断。未验证 SDK 实际输出或调用方寿命。
