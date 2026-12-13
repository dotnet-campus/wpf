# M10 A10 — Shader 宏方法差集与静态收口

[原账](checklist-001.md#a10-task) · [权威账](index.md#a10-local) · [差集](static-open-difference.md#closeout-delta) · [动态](../../reviews/m01-av/index.md#m10-a10-closeout-next)。[P15](a10-shader.md#p15) 的两原键、25 个显式评审及计量支持原样回链。此次只补物理宏调用点产生的类内定义。

**分配合同**（`shared/util/UtilLib/MemUtils.h:45–50,221–227,242–244`）：@222 标量、@223 数组均把原字节数交给 `WPF::Alloc`（同 ProcessHeap、各类自己的 Mt），透传返回值，不清零、不算元素数、不产生 HRESULT。@224 标量、@225 数组释放直接交 `WPF::Free`，本体不遍历元素、不额外判空。@226 placement 返回入参地址、不分配或校验；@227 配对释放仍交同一堆，不据此断言 placement 实际选中或任意地址可释放。各调用点无局部预处理分支；计量配置见 P15。

**COM 合同**（`api_base.h:45–48` → `common/shared/milcom.h:53–57`）：@54/@55 分别原样返回单次 `InternalAddRef`/`InternalRelease`；引用归零路径见 [A01](a01-com-lifetime.md#a01-com-lifetime-evidence)，此处不二次调计数。@56 把 IID 与出参直接传 `InternalQueryInterface` 并原样返回；其查找声明分别配既有 A10a:239/363/456，不另计。基础 `CMILShaderBrush` 不在自身类体复写这三个槽。

<a id="allocation"></a>
## 分配：24 个新增独立审查键

各小节标题给出限定类名，`@` 后为共享宏体定义行；下列签名均为对应类的成员。

### CMILShaderBrush
- [x] `A10b:76@222` `void* __cdecl operator new(size_t)`
- [x] `A10b:76@223` `void* __cdecl operator new[](size_t)`
- [x] `A10b:76@224` `void __cdecl operator delete(void*)`
- [x] `A10b:76@225` `void __cdecl operator delete[](void*)`
- [x] `A10b:76@226` `void* __cdecl operator new(size_t, void*)`
- [x] `A10b:76@227` `void __cdecl operator delete(void*, void*)`

### CMILShaderDiffuse
- [x] `A10b:126@222` `void* __cdecl operator new(size_t)`
- [x] `A10b:126@223` `void* __cdecl operator new[](size_t)`
- [x] `A10b:126@224` `void __cdecl operator delete(void*)`
- [x] `A10b:126@225` `void __cdecl operator delete[](void*)`
- [x] `A10b:126@226` `void* __cdecl operator new(size_t, void*)`
- [x] `A10b:126@227` `void __cdecl operator delete(void*, void*)`

### CMILShaderSpecular
- [x] `A10b:167@222` `void* __cdecl operator new(size_t)`
- [x] `A10b:167@223` `void* __cdecl operator new[](size_t)`
- [x] `A10b:167@224` `void __cdecl operator delete(void*)`
- [x] `A10b:167@225` `void __cdecl operator delete[](void*)`
- [x] `A10b:167@226` `void* __cdecl operator new(size_t, void*)`
- [x] `A10b:167@227` `void __cdecl operator delete(void*, void*)`

### CMILShaderEmissive
- [x] `A10b:216@222` `void* __cdecl operator new(size_t)`
- [x] `A10b:216@223` `void* __cdecl operator new[](size_t)`
- [x] `A10b:216@224` `void __cdecl operator delete(void*)`
- [x] `A10b:216@225` `void __cdecl operator delete[](void*)`
- [x] `A10b:216@226` `void* __cdecl operator new(size_t, void*)`
- [x] `A10b:216@227` `void __cdecl operator delete(void*, void*)`

<a id="com"></a>
## COM：9 个新增独立审查键

### CMILShaderDiffuse
- [x] `A10b:132@54` `ULONG AddRef()`
- [x] `A10b:132@55` `ULONG Release()`
- [x] `A10b:132@56` `HRESULT QueryInterface(REFIID, void**)`

### CMILShaderSpecular
- [x] `A10b:175@54` `ULONG AddRef()`
- [x] `A10b:175@55` `ULONG Release()`
- [x] `A10b:175@56` `HRESULT QueryInterface(REFIID, void**)`

### CMILShaderEmissive
- [x] `A10b:224@54` `ULONG AddRef()`
- [x] `A10b:224@55` `ULONG Release()`
- [x] `A10b:224@56` `HRESULT QueryInterface(REFIID, void**)`

**生产/消费文本。** `api.vcxproj:42–53,63` 将 `api_shader.cpp` 列入编译项并配置 PCH Use/Create，`api_include.h:76` 汇入头。WpfGfx 搜索各 `CMILShader…::Create`，直接材料消费落在 `core/resources/diffusematerial.cpp:103`、`specularmaterial.cpp:112`、`emissivematerial.cpp:84`；不从这些调用推断各分配重载均被调用。

**候选静态差异。** 在 `Code/WpfGfxShape/Core` 定位 `Generated3DResources.cs:266–268` 和 `GeneratedValueResources.cs:265–267`：三种材质由资源类型分派创建为托管资源，具 brush 依赖；该路径不是按 shader 类 IID 创建或发布的同签名入口。`Direct3D9MaterialState.cs:8–19` 的默认 `Material9` 初始化也不承接这些类内分配与 COM 转发签名。与 P12/P14 的 Abi 接口搜索合用，只说明已核路径不同，不推候选整体缺实现。

<a id="a10-disposition"></a>
静态父项可结转：对 P15 列出的四个分配调用点逐一补 6 体、三个 COM 调用点逐一补 3 体，按调用点×宏体去重。+33 定位／+33 静态 Reviewed；A10 25＋33＝58，两物理键不重计。A10-NE01–09 保持原 owner；生产 PCH、宏/SDK 有效展开、实际材质调用与候选绑定、计量堆、失败及引用、x86/x64 槽位和 ABI 为正式验收递延。后续需冻结两架构实际配置，核预处理/符号与实际调用者，再验证分配失败、末引用和 QI 身份；本轮不执行。完整分母未知、四格 `NotRun`、`Stage3=GlobalLocked`。
