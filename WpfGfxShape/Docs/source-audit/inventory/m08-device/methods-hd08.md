# HD08 D3D 表面：独立静态证据

<a id="hd08-methods"></a>

[物理账](files-delta-001.md) · [审查入口](../../checklists/m08-device/delta-001.md#hd08)。只读 `core/hw/d3dsurface.cpp`（015:1–487）和 `core/hw/d3dsurface.h`（016:1–122）至 EOF。键 `M08-HDF<文件号>-L<名行>`，下表限定类 `CD3DSurface`，状态 `SourceLocated / Reviewed / Unmapped`。

| 文件:名行 | 限定类的签名／正文 | 静态合同 |
|---|---|---|
| 015:30 | `HRESULT Create(CD3DResourceManager*,IDirect3DSurface9*,CD3DSurface**)` 30–62 | 清出参、分配并持包装引用、Init；失败清理包装。 |
| 015:71,86 | `CD3DSurface(IDirect3DSurface9*)` 71–77；`~CD3DSurface()` 86–89 | 构造增持原生表面；析构只释放仍保有的指针，不写 const 字段。 |
| 015:99 | `HRESULT Init(CD3DResourceManager*)` 99–138 | 先 GetDesc；系统池计量为零，其他按字节格式×宽高×采样（枚举低于 2 时按 1）；成功才调基类登记。 |
| 015:152 | `void ReleaseD3DResources()` 152–173 | 失效或零引用合同，按 Usage 位通知退出 RT/DS 使用，再释放并置空原生指针。 |
| 015:183 | `void GetSurfaceSize(UINT*,UINT*) const` 183–192 | 断言有效，从缓存描述写出宽高。 |
| 015:202 | `HRESULT GetDC(HDC*)` 202–254 | 清输出后请求；仅 E_FAIL 交 GDI 配额重新分类，成功才交接句柄，未交接的非空句柄在清理中归还。 |
| 015:278 | `HRESULT ReadIntoSysMemBuffer(const CMilRectU&,UINT,const CMilRectU*,MilPixelFormat::Enum,UINT,[UINT],BYTE*)` 278–483 | 方括号为分析版缓冲大小。拒绝分数 byte 并核 stride。Managed/Systemmem 需同格式并直接借用表面；其余创建系统表面，只有 LDDM、stride 相等且无裁片才包装目标缓冲免 CPU 复制。尺寸/格式不匹配则临时 RT、StretchRect，再 GetRenderTargetData。CPU 路径锁原点矩形，逐相交区域以分别的 pitch/stride 复制；无裁片或空表指针回退整源。正常路径解锁；锁后算术步骤失败可跳 Cleanup（仅释放表面引用，未见统一解锁）。 |
| 016:30 | `const D3DSURFACE_DESC& Desc() const` | 借缓存描述。 |
| 016:36,45 | `HRESULT LockRect(D3DLOCKED_RECT*,const RECT*,DWORD)`；`HRESULT UnlockRect()` | 直接传到底层表面。 |
| 016:52,57 | `IDirect3DSurface9* GetD3DSurfaceNoAddRef() const`；`IDirect3DSurface9* ID3DSurface() const` | 都不增持，前者允许为空，后者断言存在。 |
| 016:72 | `HRESULT ReleaseDC(HDC)` | 透传原生 ReleaseDC HRESULT。 |
| 016:98 | `PERFMETERTAG GetPerfMeterTag() const` | PERFMETER 独有，返回表面计量标签。 |

## 条件、支持与候选

016:24–28、63–70、79–87、90–95、110 八处外定义声明回配 015；016:117/119 是常指针及描述数据。`AvalonDebugP.h:30–41` 使 015:284/016:85 分别在分析版插入长度参数、另支路为空；两种签名投影归同源位，不虚增物理体。015:311–314、430–432、466 属分析检查与取值，335–345 为 DBG 检查设备同一性；016:97–102 独立条件体，无替代。015:19–20/016:14–15 配计量；016:21 的堆宏匹配 `MemUtils.h:221–227` 的六个 new/delete 体位（标量、数组、placement），独立支持。项目 74、PCH 015:17、`hw.h` 23 仅文本纳入；H18 派生纹理表面、HD06 资源基类、H74 读回帮助均另属原位置；无显式模板实例。

候选 `Code/WpfGfxShape/Core/Direct3D9Surface.cs`：`TryCreateReference(Direct3D9ResourceManager,IDirect3DSurface9*,out Direct3D9Surface?)` 117–155 的可选增持/GetDesc 分支与原工厂相邻；101–106 另一包装入口不增持。242–264 锁/解有对象有效性保护。`ReadIntoSystemMemoryBuffer(Direct3D9BitmapRealizationRectangle,IReadOnlyList<Direct3D9BitmapRealizationRectangle>,MilPixelFormat,uint,uint,nint)` 266–467 同见 WDDM 直写与临时表面路径，但常规检查缓冲尺寸、原池路径锁传入源矩形而非原点、异常时 finally 解锁；不能提升为原合同等价。未确立其余候选绑定。

组内双向显式体位差集为空，015 八体＋016 七体＝**15 规范键**，六个堆宏体位单列。正式支持、有效条件、生产绑定、候选映射及验收待证；四格 `NotRun`，`Stage3=GlobalLocked`。
