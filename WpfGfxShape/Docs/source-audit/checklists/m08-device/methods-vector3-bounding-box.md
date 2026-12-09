# M08 三维网格轴对齐包围盒

<a id="vector3-bounding-box-review"></a>

[权威结转](index.md#vector3-bounding-box-local) · [X08](checklist-005.md#x08-vector3-bounding-box) · [X20](checklist-006.md#x20-vector3-bounding-box) · [X34](checklist-006.md#x34-vector3-bounding-box)

仅审三个 `static compute_bounding_box` 重载在两个显式特化中的普通图形兼容合同。下表 `V = dxlayer::vector3_t<A>`，各签名均返回 `dxlayer::vector3pair_t<A>`；X08 的 `A = dxapi::d3dx9`，X34 的 `A = dxapi::xmath`。 [X20 L56–70](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/common/DirectXLayer/interfaces/vector3_t.hpp#L56) 对应三条主模板声明，无方法体，计 0。

| 签名 | X08 · D3DX9 | X34 · DirectXMath |
|---|---|---|
| `(const V* points, size_t num_vertices, unsigned long stride)` | [L116–131](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/common/DirectXLayer/D3DX9/vector3_dx9.hpp#L116) | [L158–173](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/common/DirectXLayer/XMath/vector3_xm.hpp#L158) |
| `template<size_t size> (std::array<V, size> points, unsigned long stride)` | [L133–139](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/common/DirectXLayer/D3DX9/vector3_dx9.hpp#L133) | [L175–181](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/common/DirectXLayer/XMath/vector3_xm.hpp#L175) |
| `template<size_t size> (const V (&points)[size], unsigned long stride)` | [L141–147](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/common/DirectXLayer/D3DX9/vector3_dx9.hpp#L141) | [L183–189](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/common/DirectXLayer/XMath/vector3_xm.hpp#L183) |

- [x] X08 指针＋计数＋步长定义。
- [x] X08 `std::array` 包装定义。
- [x] X08 C 数组包装定义。
- [x] X34 指针＋计数＋步长定义。
- [x] X34 `std::array` 包装定义。
- [x] X34 C 数组包装定义。

**转接。** 两后端的 `std::array` 均按值接收，转发 `data()`、模板长度和原步长；C 数组均以 const 引用接收，转发首元素指针、模板长度和原步长。X08 指针入口将计数转成 `DWORD`，将原指针和步长传给 D3DX；X34 先按 `V` 元素范围复制到连续的 `XMFLOAT3` 临时数组，再把原计数和转成 `size_t` 的原字节步长交给 `CreateFromPoints`，没有重算步长。普通紧密顶点的对照以传给各 SDK 的步长匹配其实际读取元素为前提；不把两者推广为任意步长等价，也不以源码观察证明布局或 ABI。

**返回与出参。** 两层包装均无调用者出参，按值返回 `first=min, second=max`（[X14 pair 类型](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/common/DirectXLayer/interfaces/dxlcommon.hpp#L67)，仅边证）。X08 的 SDK 出参是包装内两个局部向量；仅 `D3D_OK` 时返回，其他 HRESULT 转为 `dxlayer_exception(hresult(...))`。X34 的 SDK 出参是局部 `BoundingBox`，无对应的 HRESULT 分支；返回 `Center−Extents` 和 `Center＋Extents`，不声称任意浮点输入逐位等价。

**输入对照（静态判据，不是运行观测）。** 正常有限点 `(-2,4,1)、(3,-1,5)、(0,2,-3)` 的逐轴极值为 `(-2,-1,-3)`、`(3,4,5)`；X34 按中心 `(0.5,1.5,1)` 和半长 `(2.5,2.5,4)` 可还原同一对角。非空退化（单点、全重复、共线／共面）仍按逐轴极值解释：单点和全重复两角相同；恒定轴对应零半长，不能将非空退化解释为空。两包装均无退化分流。指针入口 `count=0` 和 `std::array<V,0>` 没有本地空结果约定；标准 C 数组重载无零长度实例。X08 仅按 SDK 实际状态决定返回或抛出；X34 不作零计数分流，不承诺空盒、返回或异常等价。未定位仓库内 `DirectXCollision` 实现，未核实部署 SDK 的空输入行为或具体 HRESULT。

**网格边界。** [`api_mesh3d.cpp` L859–889](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/api/api_mesh3d.cpp#L859) 仅作调用边：顶点指针非空才将 `m_cVertices` 和 `sizeof(m_pvec3Vertices[0])` 交给指针重载，并按 `first, second` 写入 `m_boxBounds`；捕获 `dxlayer_exception` 后提取 HRESULT，提取类型不匹配时用 `E_FAIL`。指针为空则直接写 `sc_boxEmpty`，不等同于非空指针、计数为零的包装调用。未扩展到投影包围盒或其他算术。

生产绑定、SDK/ABI、候选映射及运行均待证；组仍 PendingExpansion，完整分母 Unknown / MethodInventoryIncomplete，正式门不动；四格 NotRun，Stage3=GlobalLocked。
