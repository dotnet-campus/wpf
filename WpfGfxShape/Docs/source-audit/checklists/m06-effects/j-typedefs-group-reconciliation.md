# M06 J-typedefs · F082 整头本地对账

<a id="j-typedefs-physical"></a>

全文核读 `core/fxjit/Public/typedefs.h:1–1379`；另核直接包含者 `PixelShader/windowsshim.h:1–57`，不转移其 owner。以下以物理文件中的定义和支持为范围，不假定任何一条预处理分支实际入选。

| F082 物理区段 | 本地合同与支持边界 |
|---|---|
| 1–250 | 文件首部先重命名 `GetComputerNameExW`，然后才进 `_WINDEF_`；Mac 兼容宏亦有守卫外设定。`BASETYPES`、字符类型、`STRICT`、C/C++ linkage 和空指针表示有各自条件；回调约定分 Mac、支持 stdcall、空回退三类，`WINAPI_INLINE` 另分纯托管配置。标量与句柄别名是声明性支持。 |
| 251–410 | `LARGE_INTEGER` 的半字顺序受端序控制，始终声明 `QuadPart`；`POINTS` 的 Mac 顺序不同。RECT/RECTL、POINT/POINTL、SIZE、FILETIME 记录字段而非布局实测。`min`/`max` 受 `NOMINMAX` 和同名宏保护，被选表达式可重复求值；`SIZEOF_ARRAY` 是对象大小与首元素大小之比，不是指针长度。设备模式/能力常量、字符指针别名均为支持项。 |
| 411–581 | C linkage、COM 调用约定和 nothrow 受平台、编译器及 MIDL 条件控制；`MF_JOLT` 提供进程函数指针别名及 Windows 头守卫，`va_*` 在非 Mac 分支转发 CRT 宏。`_W64`、`_UINT_PTR_DEFINED`、`INT_PTR_DEFINED` 各有条件，`DWORD_PTR` 归 `ULONG_PTR`；`XUINT16` 来自包含环境。两转换函数见下，同名窄分支宏不冒充定义。 |
| 582–846 | `ZeroMemory`/`FillMemory` 转 `memset`，`CopyMemory` 先取得 `size_t` 长度、零长度不求值源/目标，非零交 `memcpy`；重叠搬移另走 `memmove`。双向/单向链、GUID、SECURITY_ATTRIBUTES、OVERLAPPED 为类型支持；GUID 的 `__midl` 变体和外部 GUID 符号不计方法。系统错误、打开模式和访问标志只记录常量；`OVERLAPPED` 的偏移对与指针共用联合。 |
| 847–980 | `IsRectEmpty` 与 HRESULT 转换见下。`DEBUGBREAK` 按 Jolt/DBG 选择诊断调用或空展开；`GetLastError`/`SetLastError` 为占位，不是系统状态读写。整数算术转给相应 `UInt*` 辅助，`SizeT*` 按 `_WIN64` 选择宽度，未审外部实现。`offsetof` 分宽指针、Mac 内建回退和普通表达式；HRESULT/SCODE 字段分别提取低 16 位、设施 13 位和严重性位。另有对齐注记与零结尾字符指针支持。 |
| 981–1098 | `MAKEFOURCC` 已有本地审查，直接供 D3DFORMAT 的打包格式枚举。其余为显式格式/池/特性常量；池的 0–3 与 FORCE_DWORD 是值合同，不证明外部存储和 ABI。 |
| 1099–1237 | `CFloat16` 只别名 `WORD`，不是浮点转换；BI、CLSCTX、NTSTATUS、COINIT（附版本/DCOM 守卫）、文件属性/共享/打开方式为声明支持；重复的 `OPEN_EXISTING`、`CREATE_ALWAYS` 值相同。`LOWORD`/`HIWORD` 经 `DWORD_PTR` 后取低两半字，`VS_FIXEDFILEINFO` 仅字段。 |
| 1238–1379 | 计算机名 A/W 接口仅声明，`UNICODE` 选号且 W 名受首部别名影响。等待标志有一条原地设位宏，等待/计时接口仅声明；`GetTickCount` 宏取 `gps` 时间除以百万，`#if 0` 的声明不计。OLE/XMLLite 为别名和占位宏；IUnknown 的 IID 和三条纯虚接口无本地定义。 |

**显式定义（4/4）：** `UlongToPtr(unsigned long)`（540–548，`_WIN64`）经无符号指针宽别名后转指针；其反向 `PtrToUlong(const void*)`（550–557，同分支）先转 `ULONG_PTR` 再转 `unsigned long`，不保证保留全宽。569–570 的非 `_WIN64` 同名宏只计条件支持。`IsRectEmpty(LPCRECT)`（847–850）复用[既有结论](support-j.md#j-typedefs-graphics)，要求有效指针且不把正常坐标差结论推广到溢出。`HRESULT_FROM_WIN32(unsigned long)`（952–953）按转换后的 HRESULT 判非正值并原样返回该值，否则用低 16 位、Win32 facility 与失败位构造结果；950 的同义表达式宏是另一个支持项，实参可重复求值，不能当作函数等价替代。相对既有 F082 证据新增 **3 个显式定义**；既有 `MAKEFOURCC` 为支持宏，不新计方法键。

**直接来源和待证：** `windowsshim.h` 条件提供 `XRESULT long`、`XUINT16 unsigned short`，包含前预设 `__INC_XCPUNKNWN__`，因而该文本包含边不引入本头 IUnknown 声明；其后 `memset`/`memcpy` 只声明，不替代外部绑定证据。C0 无直接行为候选。J-TYPEDEFS-NE01 仍须真实包含路径、守卫生效、外部辅助/声明绑定、平台 SDK 布局/编号和 ABI 对照。本地静态差集为零不等于正式验收；方法总分母 Unknown，四格 NotRun，Stage3GlobalLocked。
