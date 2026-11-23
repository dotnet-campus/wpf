# M02-S2-Q14：清单展开中的已核范围

[权威续接](../m01-av/index.md#stage2-evidence-blocker) · [原队列](../../plans/m02-composition/queue-001.md#L25) · [组清单](../../checklists/m02-composition/checklist-001.md#q14-expansion-next)。唯一 owner M02/C/Q14；物理根 `src/Microsoft.DotNet.Wpf/src/WpfGfx/core/uce/`，仅 F025/F026。本页保留展开过程的历史读证。最新计数、方法 ID、支持与分批见[已落盘清单](../../checklists/m02-composition/methods-q14.md)。

| 已核切片 | 清单线索（非方法审查） |
| --- | --- |
| F025 `drawingcontext.cpp:1–151` | 12 含 `precomp.hpp`，14–15 诊断 tag 与计量，22–45 脏区/透明度调试状态与色表不计方法；51–84 构造、90–135 Initialize、140–150 Uninitialize 已定位。构造的 `WHEN_DBG_ANALYSIS` 在 72 行，不另计签名。 |
| F026 `drawingcontext.h:178–215` | 178–182 关联三项声明，184/187/191–194 诊断、析构及工厂声明待与 F025 核对；186 有本类 `DECLARE_METERHEAP_CLEAR`，跨类共享宏不重计，本类实例待正式登记；197–200 有 `IsOfType` 类内体，202–215 为查询/Render 声明。 |
| 编译与包含 | `uce.vcxproj:68` 编译 F025，`uce.h:82` 含 F026。实际 PCH、宏生效、Win32/x64 布局及绑定仍待证。 |

另已顺序实读并核对以下连续切片；正则命中只作定位，尤其姓名模式会漏 `Begin3D` / `End3D`，不能用其统计作分母。

| 新增覆盖 | 实读定位（不计 Reviewed） |
| --- | --- |
| F025:152–600 | `HRESULT CDrawingContext::BeginFrame(__in_ecount(1) IMILRenderTarget* pIRenderTarget DBG_ANALYSIS_COMMA_PARAM(CoordinateSpaceId::Enum dbgTargetCoordSpaceId))` 156–197（185–192 `DBG`）；`VOID CDrawingContext::EndFrame(bool fNestedDrawingContext)` 203–240（206–216 `NEVER`）；`__out_ecount(1) CMilVisual* CDrawingContext::GetCurrentVisual() const` 247–252；`HRESULT CDrawingContext::Begin3D(__in_ecount(1) const CRectF<CoordinateSpace::LocalRendering>& rcViewportRect, __in_ecount(1) const CRectF<CoordinateSpace::LocalRendering>& rcBoundsNode)` 273–325；`HRESULT CDrawingContext::End3D()` 338–350。 |
| F025:356–600 | `static HRESULT CDrawingContext::Create(__inout_ecount(1) CComposition* pDevice, __deref_out_ecount(1) CDrawingContext** ppDrawingContext)` 356–380 配 h:191–194；`virtual CDrawingContext::~CDrawingContext()` 386–397 配 h:187；`VOID CDrawingContext::ReleaseLayers()` 408–423；`void CDrawingContext::ApplyRenderState()` 441–540 配 h:147（460–515 `DBG_ANALYSIS`）；`void CDrawingContext::GetClipBoundsWorld(__out_ecount(1) CRectF<CoordinateSpace::PageInPixels>* pClipBounds)` 550–556；`VOID CDrawingContext::TemporarilySetWorldTransform(__in_ecount(1) const CMatrix<CoordinateSpace::LocalRendering,CoordinateSpace::PageInPixels>& matTempWorld)` 567–580（573–578 `DBG_ANALYSIS`）；582–600 是 DrawLine 注释。 |
| F026:1–177 | h:12 计量声明 ↔ cpp:15；h:18–23 前置类型，25 矩阵别名，27–28 软件中间表面常量；34–39 绘制上下文多继承及友元关系。46–174 为绘制和栈操作声明，无方法体；138–145 同名 `PushGuidelineCollection` 实参类型不同，待分别回连，不按名称合并。 |

后续切片已落盘：[双文件定义定位索引](q14-definition-index.md)。F026:216–679 已实读，F026 文本至 EOF；F025:601–6117 已做名称族与条件索引，只有索引页列明的位置定点实读，不宣称后段全文覆盖。Begin3D/End3D 已定位 h:458–463。

[新增 601–1034 切片](q14-verified-signatures-601-1034.md)已回读：六个类外成员配对并确认边界；非类名搜索补出一个文件级自由函数。未审方法内部合同。

[新增 1044–1634 切片](q14-verified-signatures-1044-1634.md)已落盘并回读：七个类外定义首尾及头声明已配对，位图重载及默认参数未重计。

[新增 1658–2279 切片](q14-verified-signatures-1658-2279.md)已落盘：12 个成员定点核首尾、头反查，补读两个定义间空隙均为注释；不宣称未读的内部行已覆盖。

[新增 2295–2655 切片](q14-verified-signatures-2295-2655.md)已回读：九个成员首尾与头反查、所有定义间隙；未逐读内部两处范围。

[新增 2666–4283 切片](q14-verified-signatures-2666-4283.md)已核 13 个成员签名/边界及定义间隙；方法内留待核查。

[新增 4298–EOF 切片](q14-verified-signatures-4298-eof.md)已落盘：25 个成员定点核首尾与头反查；Pop DBG、ChangeRenderTarget DBG_ANALYSIS、DrawEffect 条件实参宏均仍归原签名。

续做：F025 现有索引的成员首尾已核至 EOF，补不依赖类名的全物理范围边界检查；统一核类、嵌套体、自由函数、重载、条件分支、共享宏实例与支持项，再配对去重。按原队列“生命周期→状态栈→绘制→失败恢复”拆 1–5 方法批，复杂方法独占。完成并回读全量清单前不得领取首批，Q25/Q30/Q35 不扩审。

上述过程记录的基线为 M02 253/253（已登记）、11/51 组展开。展开闭环后 M02 为 253/354（已登记），12/51 组展开、39 组待展开；Q14 新增 101 个登记定义，Reviewed 净增 0。正式门未勾、四格 NotRun、Stage3GlobalLocked。
