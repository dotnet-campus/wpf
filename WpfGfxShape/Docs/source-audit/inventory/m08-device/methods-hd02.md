# HD02 可锁纹理：独立静态证据

<a id="hd02-methods"></a>

[物理账](files-delta-001.md) · [审查入口](../../checklists/m08-device/delta-001.md#hd02)。实读 `core/hw/d3dlockabletexture.cpp` 1–441、`core/hw/d3dlockabletexture.h` 1–183 至 EOF。键前缀 `M08-HDF`，表按文件位置编号；状态为 `SourceLocated / Reviewed / Unmapped`（源级，含一条件方法）。

| 键 | 限定签名／物理行 | 静态合同 |
|---|---|---|
| 003-M001 | `HRESULT CD3DLockableTexture::Create(CD3DResourceManager*, IDirect3DTexture9*, CD3DLockableTexture**)` 42–71 | 先清输出，分配、加引用、初始化；失败释放输出。 |
| 003-M002 | `CD3DLockableTexture::CD3DLockableTexture()` 82–84 | 空体，交基类。 |
| 003-M003 | `CD3DLockableTexture::~CD3DLockableTexture()` 95–99 | 空体，不重复基类销毁。 |
| 003-M004 | `HRESULT CD3DLockableTexture::Init(CD3DResourceManager*, IDirect3DTexture9*)` 111–126 | 转交基类初始化。 |
| 003-M005 | `HRESULT CD3DLockableTexture::LockRect(D3DLOCKED_RECT*, const RECT*, DWORD)` 139–154 | 断言管理池或系统池；锁第 0 层。 |
| 003-M006 | `HRESULT CD3DLockableTexture::UnlockRect()` 166–174 | 解第 0 层。 |
| 003-M007 | `HRESULT CD3DLockableTexture::AddDirtyRect(const RECT&)` 186–196 | 转传脏矩形地址。 |
| 003-M008 | `CD3DLockableTexturePair::CD3DLockableTexturePair()` 210–214 | 双指针均置空。 |
| 003-M009 | `CD3DLockableTexturePair::~CD3DLockableTexturePair()` 225–229 | 依次释放主、辅。 |
| 003-M010 | `VOID CD3DLockableTexturePair::InitMain(CD3DLockableTexture*)` 241–248 | 断言主为空，保存并 AddRef。 |
| 003-M011 | `VOID CD3DLockableTexturePair::InitAux(CD3DLockableTexture*)` 260–267 | 对辅执行同一所有权协议。 |
| 003-M012 | `HRESULT CD3DLockableTexturePair::Draw(CD3DDeviceLevel1*, const MilPointAndSizeL&, bool)` 280–317 | 普通一次主默认；向量 alpha 先辅再主加色，前段失败即停。 |
| 003-M013 | `HRESULT CD3DLockableTexturePairLock::Lock(UINT, UINT, LockData&, bool)` 330–395 | 主先锁，成功才立标志并写主地址/pitch；辅同理，断言 pitch 相等、辅 pitch 非正返回内部错；无辅时清辅输出。失败不在本体解锁。 |
| 003-M014 | `HRESULT CD3DLockableTexturePairLock::LockOne(CD3DLockableTexture*, UINT, UINT, D3DLOCKED_RECT*)` 408–439 | 原点矩形，锁时不自动标脏，随后显式标脏，再按 pitch 逐行清宽×ARGB 大小。标脏失败先退出，未本地解锁，外层也尚未登记本次锁位。 |
| 004-M001 | `PERFMETERTAG CD3DLockableTexture::GetPerfMeterTag() const` 69–72 | `virtual`，只在 `#if PERFMETER`，返回纹理计量标签，无替代体。 |
| 004-M002 | `CD3DLockableTexturePairLock::CD3DLockableTexturePairLock(const CD3DLockableTexturePair*)` 129–136 | 借 pair 引用，两个锁位清零。 |
| 004-M003 | `CD3DLockableTexturePairLock::~CD3DLockableTexturePairLock()` 157–167 | 对已登记锁位按主后辅解锁，忽略 HRESULT。 |

## 条件与支持

头 39–66 七声明、93–108 五声明、150–155/170–175 两声明回配实现；154 默认参数不另计。头 68–73 的 PERFMETER 包围一个完整体；`DBG_ANALYSIS` 的实现 341–364 校验尺寸并填两诊断字段，与头 144–147 的附加字段相配，不另计 `Lock`。`LockData`、pair 指针、守卫借用及锁位是数据，29、111 为前置／友元，不计；无显式模板实例。

实现 27 PCH、项目 68、`hw.h` 24 仅为静态纳入；实现 29–30 与头 26–27 配对两套计量。头 34 `DECLARE_METERHEAP_ALLOC` 源模板 `MemUtils.h:221–227` 提供标量/数组/placement new/delete 六体；头 37 `DEFINE_RESOURCE_REF_COUNT_BASE` 对应 `d3dresource.h:163–165`，两体转发资源基类 AddRef/Release。八宏体位单列；SAL、断言及错误宏只作支持。H17/H82 原键不迁。

## 候选与差集

候选 `Code/WpfGfxShape/Core/Direct3D9Texture.cs`：`LockRect(out LockedRect, Direct3D9SurfaceRect?, uint)` 302–319、`UnlockRect()` 321–329、`AddDirtyRect(Direct3D9SurfaceRect)` 331–339 提供相应 D3D 转发，但托管侧有对象有效性防护，并非同一原生资源包装。

候选 `Code/WpfGfxShape/Core/Direct3D9LockableTexturePair.cs`：`Draw(Direct3D9Device, Direct3D9PointAndSizeRect, bool)` 51–72 有同样的两种绘制序列，缺辅走异常；`Lock(uint, uint, out Direct3D9LockableTextureData, bool)` 92–140、`LockOne(Direct3D9Texture, uint, uint, out LockedRect)` 142–170、`Dispose()` 172–191 可对照锁位、标脏、清行与解锁，但失败输出、诊断 pitch/尺寸约束与资源所有权尚未确立等价。29–44 构造/初始化只存托管对象引用；不证明原 AddRef/Release。仅作候选证据，不提升映射状态。

已列显式体位 17、规范键 17（14 实现＋3 头，包含 PERFMETER 一键），双向显式差集为空；8 宏体位单列。17 键仍无确立候选映射，有效条件、生产绑定与验收待证；四格 `NotRun`，`Stage3=GlobalLocked`。
