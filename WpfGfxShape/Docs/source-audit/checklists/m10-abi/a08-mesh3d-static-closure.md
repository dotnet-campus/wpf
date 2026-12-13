# M10 A08 — 网格静态收口

[原账](checklist-001.md#a08-task) · [权威账](index.md#a08-closeout) · [差集](static-open-difference.md#closeout-delta) · [动态](../../reviews/m01-av/index.md#m10-a08-closeout-next)。复用 [P14](a08-mesh3d.md#p14) 支持与 [P15](a08-mesh3d.md#p15) 两原键和 29 个显式／嵌套签名，不重审。

## CMILMesh3D 的 9 个宏定义

`api_mesh3d.h:22–38`：`CMILObject` 与 `IMILMesh3D` 的派生类在 public 中发出两组方法，无局部条件；符号后缀 `@` 指宏体物理行。直接套用 [分配合同](a10-shader-static-closure.md#allocation) 和 [COM 合同](a10-shader-static-closure.md#com)，接入本网格类的 ProcessHeap／`Mt(CMILMesh3D)` 与内部引用及查询。对象 meter 与 [P14](a08-mesh3d.md#p14) 缓冲 meter 分开。

- [x] `A08b:38@222` `void* __cdecl operator new(size_t)` — 原字节数交对象堆，不初始化缓冲。
- [x] `A08b:38@223` `void* __cdecl operator new[](size_t)` — 同堆及对象 meter，不计算元素数。
- [x] `A08b:38@224` `void __cdecl operator delete(void*)` — 原指针直接交该堆。
- [x] `A08b:38@225` `void __cdecl operator delete[](void*)` — 同堆释放，体内无逐元素操作。
- [x] `A08b:38@226` `void* __cdecl operator new(size_t, void*)` — 返回原址，不分配、不清零。
- [x] `A08b:38@227` `void __cdecl operator delete(void*, void*)` — placement 配对仍走堆释放，使用条件、地址来源不能由本体保证。
- [x] `A08b:37@54` `ULONG AddRef()` — 调一次内部增引并原样返回。
- [x] `A08b:37@55` `ULONG Release()` — 调一次内部减引并原样返回；归零销毁由内部实现承担。
- [x] `A08b:37@56` `HRESULT QueryInterface(REFIID, void**)` — 转发原 IID／输出；查找声明配既有 A08a:938，不重计。

**消费及候选边界。** `api.vcxproj:61` 列出网格源，P14 的 PCH／聚合头路径仍为文本接线。精确搜索原 `CMILMesh3D::Create(`，得到网格克隆 `api_mesh3d.cpp:712`、资源 `meshgeometry3d.cpp:137` 的直接调用，不推每种分配重载均被调用。候选 `Core/GeneratedValueResources.cs:263` 分派构造 `GeneratedMeshGeometry3DResource`；`Core/Generated3DResources.cs:291–300` 先核包长／元素宽度，再复制四组托管数组并提交。该资源路径不展示原 COM 对象发布、缓冲借用或对象堆入口。与 [NE01](a08-mesh3d.md#a08-ne01) 的 Abi 有界搜索分列，不因其中一个不支持的绘制槽裁定全候选缺实现。

<a id="a08-disposition"></a>
静态父项可结转：2 文件，29＋9 个独立定义，按调用点×宏体去重；+9 定位／+9 静态 Reviewed，A08 **38／38**。A08-NE01–10 仍保持原 owner。实际配置、堆与失败注入、接口调整和 ABI、原候选寿命等价正式递延；后续按双架构冻结预处理/符号，观察创建失败、末次 Release 与借用边，本轮不执行。四格 `NotRun`，`Stage3=GlobalLocked`。
