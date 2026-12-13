# M09／M01 HWND 位置与尺寸变更

<a id="m01-position-size-evidence"></a>

[原组签名](checklist-001.md#m01-position-size-next) · [权威账](index.md#m01-local) · [原物理键](../../inventory/m09-targets/files-001.md) · [候选 C4](../../plans/m09-targets/mapping.md)

范围：D 域 M01a [`desktophwndrt.cpp`](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/meta/desktophwndrt.cpp)，M01b [`desktophwndrt.h`](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/meta/desktophwndrt.h)。以下四条均核至结束括号；M01b 相应位置只有声明。四个定义本身均非条件编译定义；`DBG_COMMA_PARAM`、断言及追踪是体内诊断边，不另计。创建五键仅回链；不纳入独立失效区消费、呈现、呈现属性更新或 M02 实现。

## M01a:442 `STDMETHODIMP CDesktopHWNDRenderTarget::SetPosition(__in_ecount(1) MilRectF const *prc)`

定义 442–755；声明 M01b:75–77。借用输入桌面矩形，不写入调用方参数；`core/uce/hwndtarget.cpp:941` 将 `m_rcWindow` 传入并检查 HRESULT，仅作原调用边。

- **442–507，输入与状态。** 显示状态变化先转 `NeedRecreate`；该状态用 `MIL_THR` 记 `WGXERR_DISPLAYSTATEINVALID` 并改用空矩形以走资源归还路径，不是直接返回。其他状态四边分别经 `RasterizerConvertRealToInteger`（`core/common/rtutils.h:108–125`：`GpFix4Round(GpRealToFix4(value) - 1)`）；不把注释当成独立的极值输入校验。等价矩形走 `Cleanup`，有 `FlagNeedSetPosition` 时先转 `Ready`；非等价才检查矩形有序的诊断断言，并以新旧宽高差决定 `fResize`，因此纯平移不是尺寸变化，但仍可能启用新槽。
- **509–624，显示裁剪与坐标。** 默认禁用多屏裁剪取 `DisableDisplayClipping && Win8+`；兼容位有效时，指定禁用位与 `Win8+` 相同则保留默认，否则反转。每槽先求窗口与虚拟设备矩形交集；重试时也接受最近屏矩形相等的槽。禁裁剪、多槽且窗口未被该槽完全包含时改用整个窗口矩形；再减新窗口左上坐标进入本地空间，调用本组边界助手。
- **630–695，子目标交接与失败。** 命中槽未启用或尺寸变化时，以整个窗口宽高调 `ResizeSubRT`；失败时显示状态无效转 `NeedRecreate`，其余转 `NeedSetPosition`。`MIL_THR` 保存该失败；置宽高为零、矩形置空且重启槽循环，通过未命中路径对仍启用的槽先清 `fEnable` 再 `Resize(0,0)`，清理 HRESULT 不覆盖主结果。这不是还原旧尺寸；失败槽由助手自己标失效。仍启用的命中槽收到虚拟桌面原点 `POINT`，不是本地裁剪矩形。
- **698–755，显示间隙与提交。** 无命中时在 HWND 的 DPI 上下文范围内检查总体显示矩形，重叠才取最近监视器；`GetMonitorInfo` 成功才写最近屏矩形并设重试。外循环条件是已设重试且仍未命中，源码未设显式次数上限，不据此断言所有拓扑都能匹配。只在原 `fResize` 为真时写表面右／下边，窗口位置提交当前归一化矩形（失败路径可能为空），成功且有等待定位标志才转 `Ready`；返回保留的 `hr`。位置不变短路不经过此提交段。

## M01a:242 `HRESULT CDesktopHWNDRenderTarget::ResizeSubRT(__in_range(<=, (this->m_cRT)) UINT i, __in_range(>=, 1) UINT uWidthNew, __in_range(>=, 1) UINT uHeightNew)`

定义 241–431；声明 M01b:55–59。按调用方槽索引取条目（本体无额外索引检查），先清本地有效内容边界。已有 HW 优先 `Resize`。HW 恢复成功且原活动接口不是 HW 时，归还旧内部引用，持有 HW 内部引用并更新 HWND 接口别名，释放并置空旧 SW 实例，清 `fEnable` 以重送呈现属性。以实际赋值判定切换方向，不依赖 275–278 和 295–300 的注释。

失败且不是 `WGXERR_DISPLAYSTATEINVALID` 时，有 SW 即原地调整；没有 SW 且非 `HardwareOnly` 才尝试创建。普通回退按当前槽选显示、替换活动引用，保留 HW 供以后尝试。旧式 `UpdateLayeredWindow` 且系统不支持间接更新时选显示 0，SW 创建成功后清所有旧 HW／活动接口及旧虚拟边界，调用 M02 `SetSingleSubRT`，改写槽 0。成功创建的 SW 引用转给槽，活动内部接口另持一引用，HWND 接口为别名。成功且未启用时发当前透明度、alpha 与色键，然后启用；失败时清 `fEnable` 并返回失败。不把子目标属性转发算作独立 `UpdatePresentProperties` 的审查。

## M01a:56 `void CDesktopHWNDRenderTarget::ComputeRenderAndAdjustPresentBounds(__inout_ecount(1) MetaData &oDevData, __in_range(0,INT_MAX) UINT uMaxRight, __in_range(0,INT_MAX) UINT uMaxBottom) const`

定义 56–130；声明 M01b:47–51。输入为本地呈现矩形及窗口表面上界。源码常量为 20（cpp:35）。非分层、仅一槽，或应用管理分层且无 D3D9Ex 对象时才走膨胀分支；左／上不低于零，右／下按代码顺序在加边距后与表面上界取小。分层窗口在该分支把呈现边界同步为渲染边界；非分层窗口保留原呈现边界。不膨胀时仅复制呈现边界到渲染边界。无 HRESULT、引用转移或呈现调用；源码注释与诊断断言不等于对全部输入的算术证明。

## M01a:1002 `STDMETHODIMP_(VOID) CDesktopHWNDRenderTarget::GetIntersectionWithDisplay(UINT iDisplay, __out_ecount(1) MilRectL &rcIntersection)`

定义 1002–1019；声明 M01b:85–88。源码将输出引用视为 `CMILSurfaceRect`；有效索引写槽的虚拟设备边界与当前窗口矩形的交集，越界写标准空矩形。无 HRESULT；不读 `fEnable`，不返回膨胀后的本地渲染边界，也不走最近屏重试。这里只核原生写出合同，不认证托管布局或 ABI。

## 直接交接边（不计定义）

- M02 `desktoprt.h:92–95` 转发显示变化检查；`desktoprt.cpp:1189–1227` 写状态并做诊断；`:151–173` 将槽 0 虚拟边界设为总体显示边界并将槽数缩为 1；`:1371` 消费设备交集。`core/uce/hwndtarget.cpp:377–384` 也是交集转发边。`shared/util/UtilLib/instrumentationapi.h:32–44` 表明 `MIL_THR` 给本地 `hr` 赋值，不是在宏处跳到 `Cleanup`。
- HW/SW 子目标的 `Resize`、`SetPosition` 保留 [M08 H46](../m08-device/checklist-002.md)／[M05 Q14](../m05-raster/methods-q14.md) 原归属；本包不递归展开子目标或系统 DPI／显示枚举实现。

<a id="m01-position-size-ne01"></a>

## M01-NE01：生产映射与兼容验收

- [ ] `NeedsEvidence`；唯一 owner：M09／D／M01 位置尺寸职责。四条源定义为有限 `SourceLocated / Reviewed`，完整映射及 finding 保持 `NeedsEvidence`。仅确认下列候选尺寸子边，不据此认定四个定义等价或缺实现。

候选限定范围：在 `WpfGfxShape/Code/WpfGfxShape/Abi` 按四个原名和调用括号查找，仅命中无关的 `MediaExports.SetPosition`。另核 `Abi/HardwareRenderTargetExports.cs:26–81,129–168,200–209,247–258` 及一个直接调用者 `Core/GeneratedVisualTargetResources.cs:272–305`。后者按设置包计算并夹取宽高，只有已知 HWND、两维非零且尺寸有变才调用候选 `Resize`；失败在同步宽高／通知前返回。候选尺寸入口拒绝零尺寸，目标按当前 HW 或 SW 后端调整，HW 初始化按最近监视器选择适配器；所读硬件目标表不含 HWND 位置或显示交集槽。该尺寸边不是逐槽定位、空矩形归还、坐标变换或渲染／呈现边界合同的完成证据；本轮未对整个候选树作否定搜索。

后续取证：从候选窗口设置分派与呈现入口继续追同尺寸移动、跨屏与 DPI 间隙、分层窗口裁剪及显示状态重建的活动调用边，按场景核桌面交集／本地边界、槽启停、零尺寸资源归还、HW/SW 切换和 HRESULT／状态传播；候选单一尺寸路径须另证何处承担其余可观察合同。正式验收待授权后以同架构、同输入／配置的严格合同取证；本轮不执行。`Confirmed`／`NotImplemented` 净增 0，x86 Managed / x64 Managed / x86 Native / x64 Native 均 `NotRun`，`Stage3=GlobalLocked`。

<a id="m01-invalid-regions-next"></a>

## HWND 失效区导出

<a id="m01-invalid-regions-evidence"></a>

### M01a:769 `STDMETHODIMP CDesktopHWNDRenderTarget::GetInvalidRegions(__deref_outro_ecount(*pNumRegions) MilRectF const ** const prgRegions, __out_ecount(1) UINT *pNumRegions, __out bool *fWholeTargetInvalid)`

定义 769–990；M01b:79–83 为声明。定义本身无条件编译，体内 `#if DBG` 仅作计数诊断。三个出参均写，正常返回恒为 `S_OK`。从计数零、整目标标志假开始，仅扫描已启用且有效内容未覆盖呈现边界的槽；筛选按呈现边界，实际生成按本地渲染边界，不用桌面坐标。

- 823–845：有效内容副本与渲染边界无交集时，本槽不追加矩形，置全局整目标标志，调用 `ExtendBaseByAdjacentSectionsOfRect` 以渲染矩形为底更新原槽有效边界；继续扫描其他槽，故整目标标志为真不排斥非零计数。
- 847–983：相交时从渲染矩形减去有效交集，按左、上、下、右顺序仅在有差额时追加。左右条覆盖渲染全高，上下条只占交集宽度；整数局部边界转成 `FLOAT`，不做跨槽合并或最小化。差额依固定交集副本判断，各分支同时改写原槽 `rcValid`；这是为本轮后续绘制推进有效边界，不是查询已完成的像素。每槽至多四条；`C_ASSERT` 固定常量，逐槽与总数的诊断断言不另计定义。
- 985–990：写出计数、对象内部数组指针和整目标标志；零计数时仍写该指针。返回的是只读借用而非复制或所有权转移；仅使用计数范围，下次同对象调用可能覆写，不能跨对象销毁保留。

### 同一次失效区生命周期（直接边，不重计）

1. **产生及归属。** `core/uce/hwndtarget.cpp:915–941` 调 `SetPosition`；位置包已核本地渲染／呈现边界和 `ResizeSubRT` 的有效区清空（M01a:257）。[创建包](checklist-001.md#m01-hwnd-creation-static)已核按最大槽数每槽预留四个矩形，缓冲紧随 MetaData，与对象同次释放；M01a:216 启用有效边界维护。`common/shared/MILRect.h:1198–1255` 的直接模板助手先取得两轴延伸判定，再逐边写结果：某轴无间隙且另一轴完整覆盖底矩形才沿该轴延伸（接边允许）；本调用可让旧有效矩形兼作输出，不取简单包围盒。
2. **消耗。** `include/wgx_render.h:351–356` 是纯接口声明；另一实现 M03a `dummyrt.cpp:541–552` 写 `NULL/0/false` 并返回 `S_OK`，不与桌面实现合并计键。`hwndtarget.cpp:93–145,162–195` 在可绘制的 HWND 分支取出三值，将整目标标志并入全量绘制；不保留交换链内容亦强制全量。无根时全量分支走清背景与全区失效；有根且目标非空时将指针和计数同步传给绘制上下文，有失效矩形就禁用滚动加速。`drawingcontext.cpp:5944–5952,5679–5690` 转交 precompute；`precompctx.cpp:97–126` 在启用脏区优化且指针非空时按计数加入脏区，全量路径不收集这批矩形。该链不接管对象尾部数组。
3. **绘制与清理。** `desktoprt.cpp:552–560` 转发 `Clear`；`metart.cpp:415–436,155–193,335–368` 在子目标清除成功后、有效边界维护启用时更新：无裁剪重置为渲染边界，有裁剪时可收回受影响的渲染边界外有效部分。`hwndtarget.cpp:197–229,968–1022` 将实际绘制所得区域或全区失效记录到自己的累积器；这和借用数组不是同一份存储。有积累才发送，发全区用 `Invalidate(NULL)`，否则逐矩形发送；`desktoprt.cpp:890–967` 仅作直接交接：裁到表面／槽呈现边界并分派到启用子目标。全数发送成功才 `Reset(FALSE)`、清本地无效区标志并请求呈现；发送失败先经 `IFC` 退出，不执行该成功清理。`Render` 的失败出口先清 `m_fNeedsPresent` 再交通用窗口错误处理（240–250）；不把该边扩大为呈现实现审查，也不承诺失败后的跨帧恢复。

<a id="m01-ne02"></a>

### M01-NE02：失效区生产映射与兼容验收

- [ ] `NeedsEvidence`；唯一 owner：M09／D／M01 失效区导出。候选仅在 `WpfGfxShape/Code/WpfGfxShape/Abi` 搜索 `InvalidRegions|InvalidateRect|GetUpdateRgn|NeedsFullRender`，无文本命中不代表缺实现。后续从 [C4](../../plans/m09-targets/mapping.md) 的活动 HWND 路径追失效区生产、同步消费及清理，取证零区、部分重绘、整目标与混合槽、重复调用的可观察合同及发送失败清理边。本轮仅有限原生静态审查；四格 `NotRun`，`Stage3=GlobalLocked`。

<a id="m01-hwnd-present-next"></a>

## HWND 呈现入口及同次显示状态收尾

<a id="m01-hwnd-present-evidence"></a>

### M01a:1110 `STDMETHODIMP CDesktopHWNDRenderTarget::Present()`

完整定义 M01a:1110–1151；M01b:96–97 为覆写声明，`include/wgx_render.h:365–367` 为纯接口声明。定义不受条件编译控制，无显式参数或出参；注释里的 `prc` 不属于该入口。`Ready` 是断言前置，不是运行时分流。先以限定调用执行 `CDesktopRenderTarget::Present()`，`MIL_THR` 将结果存入本地 `hr`，不是提前返回。`API_ENTRY_NOFPU` 不建立 FPU 范围，`API_CHECK` 使用局部副本作诊断／检测，不替换此返回值（`common/shared/utils.h:292–328`）。

- **显示状态失效（1121–1130）。** 基类在返回该值前已进入 `NeedRecreate`，派生入口断言该状态，再将静态空矩形借给已审 `SetPosition`。`IGNORE_HR` 仍执行调用，但不把定位结果覆盖到呈现的 `hr`。已审位置链（cpp:464–495,682–694,730–755）在 `NeedRecreate` 使用空矩形，若与当前位置等价可提前退出，否则在未命中分支禁用此前仍启用的槽并请求 `Resize(0,0)`；不声明每槽必经调整或下层必释放成功。此处不同于上层释放整个目标引用。
- **尺寸不符（1132–1145）。** 仅当基类的最终结果为 `HRESULT_FROM_WIN32(ERROR_INCORRECT_SIZE)` 才写 `NeedResize`，本次不调 `SetPosition`、不重试呈现；`desktoprt.h:263–283` 表明它带 `FlagNeedSetPosition`。后续定位可在矩形等价分支恢复 `Ready`，不是要求尺寸数值必须改变。`TransitionToState` 实际写状态（M02a:1189–1227）；DBG 验证不纳入本批。
- **其他结果（1147–1151）。** 不执行上述派生收尾，直接返回基类 `hr`（含 `S_PRESENT_OCCLUDED` 或一般失败）；上层随后可能再转换结果。此入口不转移引用、不自行调用窗口呈现系统 API。

### 同次呈现的直接交接（不计定义）

1. **调用门与返回消费。** `core/uce/hwndtarget.cpp:262–300` 先消费 `m_fNeedsPresent`；仅在目标存在、渲染启用、有屏幕访问且非僵尸时才经接口调用。失败由 `IFC` 直接走 `Cleanup`，跳过清 `m_fNeedsFullRender`；通用窗口错误处理在成功与失败都调用。该处理（1034–1047,1070–1091,1097–1102,1119–1134；释放边 1254–1258）在窗口仍有效的相关分支中：显示状态失效时释放目标及绘制上下文、标记屏幕访问受限、按显示可用性条件触发窗口失效并向上传回该码；尺寸不符时触发窗口失效并转 `S_OK`；失败路径标记全量重绘及透明度待更新。遮挡成功码另作内部失效；不把上层归一化与 M01 原返回混为一谈。
2. **基类结果与本帧收尾。** M02a `desktoprt.cpp:605–701,756–785` 仅作直接交接：对启用且表面与槽呈现边界相交的子目标，转换到子目标坐标后调用 `Present`。普通失败继续扫槽并保留最近失败；失败时若检测到显示变更则改为显示状态失效，该码触发 `NeedRecreate` 并跳出循环。遮挡只在累计结果仍成功时上提。`Cleanup` 先按需更新帧计数；非 `NeedRecreate` 时清所有启用槽的失效矩形（不要求本次曾呈现该槽，亦不覆盖主结果），`NeedRecreate` 则跳过，继由派生的空定位路径收尾。这些相邻边解释同次收尾，不作为 M02、子目标或新增支持包结转。

<a id="m01-ne03"></a>

### M01-NE03：呈现结果、收尾顺序及生产绑定

- [ ] `NeedsEvidence`；唯一 owner：M09／D／M01 HWND 呈现。有限静态 `SourceLocated / Reviewed` 仅指上述 M01a:1110。候选在 `WpfGfxShape/Code/WpfGfxShape/Abi` 搜索 `Present` 调用、`DwmFlush` 及两类状态码；实际读 [C4](../../plans/m09-targets/mapping.md#L15) 的 `Abi/HardwareRenderTargetExports.cs:200–245` 和直接调用者 `Core/GeneratedVisualTargetResources.cs:324–351`。候选调用者持有目标及根引用至 `finally`，按目标类型约束 `windowPresented`；C4 将绘制与软／硬呈现合在 `Render`，另有 `Resize` 拒绝零宽高。这是邻近入口和合同差异，不能把候选 `Resize` 直接等同于原生子目标 `Resize(0,0)`，也不能推断候选没有其他状态恢复路径。
- 独立授权后再沿活动 HWND 的生产调度及 presenter 返回消费取证，验证正常／未请求呈现、遮挡、尺寸不符与等价定位、显示状态切换时的队列清理／零尺寸请求／上层引用释放顺序和 HRESULT；x86／x64 托管及原生四格 `NotRun`，`Stage3=GlobalLocked`。本批不展开基类或下层实现，不纳入独立呈现属性或 DBG 定义。

<a id="hwnd-present-properties-evidence"></a>

## 窗口呈现属性、状态与边界：五键有限静态证据

| 原 owner／定义 | 核实的原生合同 |
|---|---|
| M09／D／M01 · M01a:1030–1094 `CDesktopHWNDRenderTarget::UpdatePresentProperties` | 非分层窗口仅断言 `Opaque`，以 `S_OK` 退出，不改缓存。分层窗口先缓存透明标志、夹取并舍入至字节的 alpha，以及经预乘 sRGB 转换后取 RGB 的色键。系统管理层将 `ConstantAlpha`／`ColorKey` 映射到 `LWA_ALPHA`／`LWA_COLORKEY`，直接调用 `SetLayeredWindowAttributes`，失败经 `IFCW32` 返回，不回滚缓存；应用管理层只向已启用子目标转发缓存值，不在此呈现。 |
| M09／D／M01 · M01a:1163–1212（DBG 窗 1153–1213） `CDesktopHWNDRenderTarget::DbgIsValidTransition` | 外层 `#if DBG`；只读判定。`Ready` 允许 `NeedSetPosition`／`NeedResize`／`NeedRecreate`；`NeedSetPosition` 与 `NeedResize` 均允许 `Ready`／`NeedSetPosition`／`NeedRecreate`；`NeedRecreate` 只允许自身；其余拒绝。 |
| M09／D／M02 · M02a:1189–1227 `CDesktopRenderTarget::TransitionToState` | `DBG` 下先断言虚函数判定，诊断标签启用时可追踪新旧状态；方法名参数仅 `DBG`。随后直接写 `m_eState`，无 HRESULT；非 DBG 不把判定当作运行时拦截。 |
| M09／D／M02 · M02b:92–95 `CDesktopRenderTarget::DangerousHasDisplayChanged() const` | 头内定义，仅将显示集合的 `DangerousHasDisplayStateChanged()` 结果返回；本层不写目标状态。注释要求调用者消费或传播变更，不能把查询当作恢复。 |
| M09／D／M02 · M02a:1238–1247 `CDesktopRenderTarget::GetBounds` | 把 `m_rcSurfaceBounds` 四边逐个转换为 `FLOAT` 写入调用方 `MilRectF`；`VOID`，不重算边界、不枚举子目标，也不转移所有权。 |

只计五条物理定义；配对声明、既审 `Present`／`SetPosition`、显示集合与子目标均只作接缝，不重计。

<a id="hwnd-present-properties-ne"></a>

- [ ] `NeedsEvidence`：M09／D／M01 保留属性分层分流、系统错误传播及 DBG 配置的生产绑定和兼容验收；M09／D／M02 保留状态写入、显示变化消费及边界输出的生产绑定和兼容验收。不以本地静态文本证明活动配置、候选等价或缺实现。`Confirmed`／`NotImplemented` 净增 0；四格 `NotRun`，`Stage3=GlobalLocked`，正式父门不动。
