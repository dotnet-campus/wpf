# M10 I17 — WIC private 静态对账

[物理清单](../../inventory/m10-abi/files-002.md) · [原账](checklist-003.md#i17-task) · [权威账](index.md#i17-local) · [动态](../../reviews/m01-av/index.md#m10-i17-next)

## 唯一物理键与完整签名集合

`src/Microsoft.DotNet.Wpf/src/WpfGfx/include/wincodec_private.h:1–171`。:15–28 引入外部 WIC 头，在 C++ 下包 `extern "C"` 声明 `HRESULT WINAPI WICCreateImagingFactory_Proxy(UINT, IWICImagingFactory **)`，没有本地定义。:30–47 的默认普通枚举宏、:49–98 的默认 flags 宏和模板分受两个前置宏保护，:64–66 的 SDK 值 `0x0236` 与工厂 CLSID 也在默认 flags 分支；不可无条件归给所有有效配置。:159–168 `IManagedStream : IStream` 新增顺序为 `HRESULT STDMETHODCALLTYPE CanWrite(BOOL *)`、`HRESULT STDMETHODCALLTYPE CanSeek(BOOL *)`，纯声明，不计方法；基槽不重计。

### B01 flags 构造与观察（4 个定义）

| ID、独立签名（均 `template<class E>`） | 默认 flags 分支静态行为 |
|---|---|
| I17:73 `TMILFlagsEnum<E>::TMILFlagsEnum()` | 空体，不初始化 `flags`；不能读作默认值 0。 |
| I17:74 `TMILFlagsEnum<E>::TMILFlagsEnum(const E &)` | :74 复制枚举，不遮罩。 |
| I17:75 `TMILFlagsEnum<E>::TMILFlagsEnum(const int &)` | :75 `static_cast<E>`；无值域校验。 |
| I17:77 `TMILFlagsEnum<E>::operator const E &() const` | :77 借出成员 const 引用，不是副本或所有权转移。 |

### B02 flags 修改（3 个定义）

| ID、独立签名（均 `template<class E>`） | 默认 flags 分支静态行为 |
|---|---|
| I17:79 `TMILFlagsEnum<E> &TMILFlagsEnum<E>::operator\|=(const int &)` | :79–83 OR 后转回 E 写入原成员，返回自身引用。 |
| I17:85 `TMILFlagsEnum<E> &TMILFlagsEnum<E>::operator&=(const int &)` | :85–89 AND 后转回 E 写入，返回自身引用。 |
| I17:91 `TMILFlagsEnum<E> &TMILFlagsEnum<E>::operator^=(const int &)` | :91–95 XOR 后转回 E 写入，返回自身引用。 |

模板静态评审只计共享定义，每条为 `SourceLocated / NeedsEvidence / Reviewed / NeedsEvidence / NotRun / NotRun`（SourceLocated 指上表定义，不声称方法实例已定位）。生成的 MilBitmapLock 及 `core/hw/HwColorSource.h:62` 的 TypeFlags 为类型实例接边；不计第二套方法，不声称各运算符均进入有效构建。候选 `WpfGfxShape/Code` 搜索 `TMILFlagsEnum` 无同名边，不把 C# enum 通用按位操作当作 C++ 引用/默认构造合同，也不判缺实现。

### B03 像素 GUID 投影（4 个定义）

| ID、独立签名（头保护内） | 静态行为与候选边 |
|---|---|
| I17:106 `inline bool WicPfIsMil(REFWICPixelFormatGUID)` | :106–124 先检查尾字节 ≤ CMYK32bpp `0x1c`，再比较 DontCare 前 15 字节；只是连续区间判定而非具名成员查询。候选 `Abi/SoftwareBitmap.cs:120–126` 有同类前缀/上界条件，返回的是 code 或 0。 |
| I17:126 `inline HRESULT WicPfToMil(REFWICPixelFormatGUID, MilPixelFormat::Enum *)` | :126–141 成功写尾字节，失败写 Undefined 并返回 `WINCODEC_ERR_UNSUPPORTEDPIXELFORMAT`；没判空 out。候选 FormatCode 同样归零但不携 HRESULT，不能判合同等价。 |
| I17:143 `inline WICPixelFormatGUID MilPfToWic(MilPixelFormat::Enum)` | :143–149 复制 DontCare 再写低字节，无支持性校验；候选 `Abi/MilBitmapSourceAdapter.cs:87–99` 有同一投影，但先做 out、来源 HRESULT 和 bpp 检查。 |
| I17:151 `inline bool WicPfEqualsMil(REFWICPixelFormatGUID, MilPixelFormat::Enum)` | :151–154 仅合法 WIC 前缀及区间才比较尾字节；不能只比尾字节。候选未确认统一同职责辅助方法。 |

前 3 项 mapping=`CandidateMapped`（局部语义边），第 4 项 `NeedsEvidence`；均 `SourceLocated / Reviewed`，finding=`NeedsEvidence`，两架构 `NotRun`。`common/scanop/bitmapwrappers.cpp:152,611` 是两个方向的实际消费点；不重记该文件方法。像素 enum 差集回连 [I14 P02](i14-p02-data-layout.md)。

## 生成、工厂与 stream 边界

- `include/std.h:369` 到本头，:100 包含 `Generated/wincodec_private_generated.h`（M12）。`codegen/mcg/xml/Resource.xml:4236–4241` 六个 `NativeWincodecPrivate` 名与输出 :15、20、54、60、92、183 的 BitmapLock（flags）、InterpolationMode、AlphaChannelOption、DitherType、PaletteType、PixelFormat 对账。`WincodecPrivateGenerated.cs:55–84` 分别筛选枚举／资源并写头；本输出只见上述枚举，不重计生成器、输出或枚举宏。
- `common/scanop/bitmap.cpp:609–633` 使用 proxy 和 SDK 值，工厂仅作临时引用；成功初始化后保留 palette，失败释放 palette，无论成败都释放工厂。候选 `Abi/BitmapFormatConverter.cs:8–28` 用同 CLSID 经 `CoCreateInstance`（没有 proxy SDK 参数），成功交接 palette，finally 清工厂及未转移对象。不是已证明同一激活路径；对接 [A04](index.md#a04-local) 不重计。
- `include/InternalGUIDs.h:64–66` 定义 IID `3a55501a-bdcc-4e63-96bc-4ddb6f44ccdd`；`core/api/exports.cpp:711–741` 查得原对象暴露该 IID 并在析构通知 descriptor。候选 `Abi/ManagedStreamExports.cs:44–60,83–112` 保持 IID、尾槽 14/15、查询成功增引用及末次释放调用 Dispose 后释放内存；不能由局部阅读证明失败 out、回调异常、跨架构调用约定等价。实现/导出键保留 [A16](index.md#a16-local)、[D05](d05-p07-buffer-stream-version.md)。

<a id="i17-disposition"></a>
NE01 全头定义/分支及声明盘点、NE02 六生成枚举与入边、NE03 像素、工厂与 stream 的静态映射差集闭合。NE04 有效头选择、模板实例／宏展开、生成再现、WIC 运行时导入与 COM ABI；NE05 像素边界/错误、工厂引用、stream 槽/回调及生命周期仍正式 `NeedsEvidence`。后续以冻结的预处理、导入和两架构的真实调用收据处置。1 支持包、1 既有物理键，11 个共享/内联定义 +11／+11，不计实例、副本或纯声明；Confirmed／NotImplemented +0，四格 `NotRun`，`Stage3=GlobalLocked`。
