# M03/E/Q68 · PixelShader

[物理 F130/F131](../../inventory/m03-resources/files-002.md#L67) · [组任务](../../checklists/m03-resources/checklist-004.md#q68-expansion)。首片 F130:1–125，限工厂、寿命与模式。以下为 `CMilPixelShaderDuce` 成员。

- [x] F130:M001 `HRESULT Create(__in_ecount(1) CComposition *pComposition, __in ShaderEffectShaderRenderMode::Enum shaderEffectShaderRenderMode, __in UINT cbBytecodeSize, __in_bcount(cbBytecodeSize) BYTE* pBytecode, __deref_out CMilPixelShaderDuce **ppOut)`（32–55）：分配/AddRef 后初始化，成功才写输出并移交；失败释放局部引用，不预清输出。
- [x] F130:M002 `CMilPixelShaderDuce()`（62–64）：空本体，不在此分配或编译。
- [x] F130:M003 `HRESULT Initialize(__inout_ecount(1) CComposition *pComposition, __in ShaderEffectShaderRenderMode::Enum shaderEffectShaderRenderMode, __in UINT cbBytecodeSize, __in BYTE* pBytecode)`（71–96）：保存借用 composition、模式和大小，分配并复制自有字节块；分配失败传出，本体不复原标量或检查 shader 指令。
- [x] F130:M004 `~CMilPixelShaderDuce()`（104–109）：依次释放软件 compiler、删除硬件缓存、调用生成解绑清字节；不把共享透传字节数据视作本对象所有。
- [x] F130:M005 `ShaderEffectShaderRenderMode::Enum GetShaderRenderMode() const`（121–125）：只读保存的模式，不选择实际设备或回退路径。

[Q51 M079–M081](q51-effect-members.md) 已审生成包路径；本地直接 `Initialize` 不是该包验证路径，不重计生成定义。候选 `GeneratedEffectResources.cs:49–83` 的 generation 生命周期和原生直接工厂/失败所有权待对照。本片 5 定义、0 支持片，类与组均部分；正式门未勾，四格 NotRun，Stage3GlobalLocked。

## 软硬件缓存及回退（F130:126–406）

- [x] F130:M006 `HRESULT GetHwPixelShaderEffectFromCache(__in CD3DDeviceLevel1 *pDevice, __out CHwPixelShaderEffect **ppPixelShaderEffect)`（148–243）：首次建缓存前按标志做软件预编译；按设备 cache index 查找，未命中才建。无字节或忽略硬件时用透传；原字节创建失败时 OOM/显存不足直接传出，其余发坏 shader 通知并尝试透传。缓存成功才移交输出引用，失败清局部引用，不预清输出。
- [x] F130:M007 `HRESULT SetupShader(__in CD3DDeviceLevel1* pDevice)`（257–276）：取硬件实例并发送给设备，成功才清 dirty；统一释放局部引用。
- [x] F130:M008 `HRESULT GetSwPixelShader(__deref_out CPixelShaderCompiler **ppPixelShaderCompiler)`（285–339）：按需编译，空字节走透传；OOM/显存不足不替换，其余失败通知后编译透传，成功才置忽略硬件标志。成功给调用方加引用；失败不预清输出。DEBUG 计量作用域不是另一个方法键。
- [x] F130:M009 `BOOL OnChanged(CMilSlaveResource *pSender, NotificationEventArgs::Flags e)`（347–361）：释放软件编译器，删除并清硬件缓存，返回 TRUE 传播；不读发件者或标志。
- [x] F130:M010 `HRESULT EnsurePassThroughShaderResourceRead()`（369–383，static）：共享字节地址为空才用 Q30 LockResource 加载，传错；本体无锁，不把模块资源当自有缓冲。
- [x] F130:M011 `byte GetShaderMajorVersion()`（391–404）：无字节地址返回 2，否则抽首 DWORD 的主版本字节；不验证长度与字节码内容，直接工厂调用前提须和生成路径分开验证。

## F131 头内定义与支持（1–114）

- [x] F131:M001 `CMilPixelShaderDuce(__in_ecount(1) CComposition* pComposition)`（22 附近）：只存借用 composition；区别于 F130 默认构造。
- [x] F131:M002 `void* operator new(size_t cb)`：CLEAR 同堆零填充。
- [x] F131:M003 `void* operator new[](size_t cb)`：同堆零填充数组。
- [x] F131:M004 `void operator delete(void* pv)`：同堆释放。
- [x] F131:M005 `void operator delete[](void* pv)`：同堆数组释放。
- [x] F131:M006 `void* operator new(size_t cb, void* pv)`：清指定区间返原址。
- [x] F131:M007 `void operator delete(void* pv, void*)`：定位失败匹配释放；六键均为本类 CLEAR 实例，共享限定见 Q40。
- [x] F131:M008 `STDMETHOD_(ULONG, AddRef)(void)`：COM 宏委派 InternalAddRef。
- [x] F131:M009 `STDMETHOD_(ULONG, Release)(void)`：COM 宏委派 InternalRelease。
- [x] F131:M010 `STDMETHOD(QueryInterface)(REFIID riid, void **ppvObject)`：COM 宏委派 InternalQueryInterface；共享体见 Q40。
- [x] F131:M011 `__override virtual bool IsOfType(MIL_RESOURCE_TYPE type) const`（52 附近）：只认 TYPE_PIXELSHADER。

S01/F130：PCH、计量、模块 extern、静态透传字段、DEBUG 计量和注释；S02/F131：计量 extern、友元、字段及配对声明。`GetResource()` 仅定位到头内声明；原 WpfGfx 限域未见此限定名定义，Q51 已审段只含 M079–M081，不补猜定义、不判缺实现，也不把整类标完成。候选沿 `GeneratedEffectResources.cs` 的 generation 替换与 Q86 实际设备消费者，缓存提交、OOM/透传、共享资源寿命及未配对声明仍待证。

本片净增 17 定义、2 支持片，物理组已对账（22 本地定义，复用 Q51 三键），类因 GetResource 归属待证保持部分。正式门未勾，四格 NotRun，Stage3GlobalLocked。
