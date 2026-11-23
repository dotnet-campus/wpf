# M01 E03 方法001：F034全部13显式体

[类型/仅声明/配置](types-e03.md) · [002宏及inline](methods-e03-002.md) · [签名框](../../checklists/m01-av/methods-e03.md)

定义根S=`src/Microsoft.DotNet.Wpf/src/WpfGfx/core/av/`。h声明不重复计。首批领取前全部NotReviewed，mapping全部NeedsEvidence；候选实际入口需审查再定位，不以文件名断等价。

| 唯一ID（前缀M01-） | 完整签名 | 定义行 / h声明 | 状态 |
|---|---|---|---|
| F034-M001 | `CMFMediaBuffer::CMFMediaBuffer(UINT uiID, LONG continuity, UINT uiWidth, UINT uiHeight, D3DFORMAT format, CD3DDeviceLevel1 *pRenderDevice)` | cpp29–56 / h133–140 | Reviewed；[M001](../../reviews/m01-av/M01-E03-M001.md)，NeedsEvidence |
| F034-M002 | `virtual CMFMediaBuffer::~CMFMediaBuffer()` | cpp63–78 / h142–144 | Reviewed；[M002](../../reviews/m01-av/M01-E03-M002.md)，NeedsEvidence |
| F034-M003 | `HRESULT CMFMediaBuffer::Init(IDirect3DSurface9 *pIDecodeSurface)` | cpp85–109 / h122–125 | Reviewed；[M003](../../reviews/m01-av/M01-E03-M003.md)，NeedsEvidence |
| F034-M004 | `static HRESULT CMFMediaBuffer::Create(UINT uiID, LONG continuity, UINT uiWidth, UINT uiHeight, D3DFORMAT format, CD3DDeviceLevel1 *pRenderDevice, CD3DDeviceLevel1 *pMixerDevice, D3DDEVTYPE deviceType, CMFMediaBuffer **ppMFMediaBuffer)` | cpp116–193 / h37–49 | Reviewed；[M004](../../reviews/m01-av/M01-E03-M004.md)，NeedsEvidence |
| F034-M005 | `HRESULT CMFMediaBuffer::Lock(BYTE **ppbBuffer, DWORD *pcbMaxLength, DWORD *pcbCurrentLength)` | cpp200–221 / h66–70 | Reviewed；[独立M005段](../../reviews/m01-av/M01-E03-M005-M009.md#m005--m01-f034-m005-lock)，NeedsEvidence |
| F034-M006 | `HRESULT CMFMediaBuffer::Unlock()` | cpp228–240 / h72 | Reviewed；[独立M006段](../../reviews/m01-av/M01-E03-M005-M009.md#m006--m01-f034-m006-unlock)，NeedsEvidence |
| F034-M007 | `HRESULT CMFMediaBuffer::GetCurrentLength(DWORD *pcbCurrentLength)` | cpp247–261 / h74–76 | Reviewed；[独立M007段](../../reviews/m01-av/M01-E03-M005-M009.md#m007--m01-f034-m007-getcurrentlength)，NeedsEvidence |
| F034-M008 | `HRESULT CMFMediaBuffer::SetCurrentLength(DWORD cbCurrentLength)` | cpp268–281 / h78–80 | Reviewed；[独立M008段](../../reviews/m01-av/M01-E03-M005-M009.md#m008--m01-f034-m008-setcurrentlength)，NeedsEvidence |
| F034-M009 | `HRESULT CMFMediaBuffer::GetMaxLength(DWORD *pcbMaxLength)` | cpp288–300 / h82–84 | Reviewed；[独立M009段](../../reviews/m01-av/M01-E03-M005-M009.md#m009--m01-f034-m009-getmaxlength)，NeedsEvidence |
| F034-M010 | `virtual void CMFMediaBuffer::InvalidateCachedResources(void)` | cpp313–320 / h97–101 | Reviewed；[独立M010段](../../reviews/m01-av/M01-E03-M010-M013.md#m010--m01-f034-m010-invalidatecachedresources)，NeedsEvidence |
| F034-M011 | `HRESULT CMFMediaBuffer::GetService(REFGUID guidService, REFIID riid, LPVOID *ppvObject)` | cpp329–344 / h57–60 | Reviewed；[独立M011段](../../reviews/m01-av/M01-E03-M010-M013.md#m011--m01-f034-m011-getservice)，NeedsEvidence |
| F034-M012 | `HRESULT CMFMediaBuffer::GetDevice(CD3DDeviceLevel1 **ppD3DDevice)` | cpp356–366 / h109–112 | Reviewed；[独立M012段](../../reviews/m01-av/M01-E03-M010-M013.md#m012--m01-f034-m012-getdevice)，NeedsEvidence |
| F034-M013 | `HRESULT CMFMediaBuffer::HrFindInterface(REFIID riid, void **ppvObject)` | cpp374–415 / h149 | Reviewed；[独立M013段](../../reviews/m01-av/M01-E03-M010-M013.md#m013--m01-f034-m013-hrfindinterface)，NeedsEvidence |

最新节点覆盖下方历史：四独立段报告已全文回读，新增4；M01 Reviewed681/known685、E03 13/16余3、E04关联0/1，17唯一physical owner不变。M010–M013-N01均归I001 NeedsEvidence，Confirmed0。后3个F035 COM宏留E04 inline支持续接，本轮不审不勾不重计；F036仍为E04唯一owner。局部candidate未证；支持/配置/映射及父验收Unknown且未勾，NotRun，Stage3GlobalLocked至全部13模块二阶段结束且另获授权，不修复。

当前节点覆盖下方M004历史：五独立段报告已全文回读后勾框并登记；M01 Reviewed677/known685，E03 9/16余7，E04关联0/1。新增5，known及17唯一physical owner不变；支持不另计。E03-M005-N01–M009-N01关联I001，均NeedsEvidence、Confirmed0，不推等价不判缺实现不修复。下一M010未领取；完整分母/支持/映射/配置及父验收Unknown未勾，NotRun，Stage3GlobalLocked至全13模块二阶段结束且另获授权。

COM方法在h为STDMETHOD（HRESULT / STDMETHODCALLTYPE），cpp GetService写STDMETHODIMP；保留同一方法身份，不造不同ABI重载。SAL：Lock ppbBuffer为deref_out_bcount_part、两个长度为out_opt；GetCurrentLength/GetMaxLength为out_ecount(1)；Create输出deref_out；GetDevice out；HrFindInterface输出deref_out。全部参数名/类型已逐体定位，完整SAL原文以所列源码行作依据。

M004既有报告已全文回读并补齐登记，不重复新审：M01 Reviewed672/known685，E03 4/16余12，E04关联0/1；17唯一physical owner不变。M004-N01设备、输出、容量/对齐及失败清理合同NeedsEvidence，见[I001](../../issues/m01-av/M01-E03-I001.md)。下一M005；所有支持/映射/父验收Unknown且未勾，NotRun，Stage3GlobalLocked至全13模块二阶段结束且另获授权。

候选队列入口：`Core/Av/MediaFoundationSample.cs`、`Core/Av/SystemVideoSample.cs`；未逐方法证明前均NeedsEvidence，不判Unmapped或缺实现。支持Unknown、NotRun、Stage3GlobalLocked；本页不新增支持Reviewed。
