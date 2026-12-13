# M09／I／M03 — 静态 dummy 目标

<a id="m03-dummy-identity-evidence"></a>

[原组](checklist-001.md#m03-task) · [权威账](index.md#m03-local) · [物理键](../../inventory/m09-targets/files-001.md#L30-L31)。`a`／`b` 为 `src/Microsoft.DotNet.Wpf/src/WpfGfx/core/meta/dummyrt.cpp`／`dummyrt.h`。先核构造、接口身份与引用四键；`a:29–36` 的空派生类、文件静态实例及 `sc_pDummyRT` 常量指针为支持，不另计方法。

| 键／入口 | 定义 ↔ 声明 | 已核源码合同 |
|---|---|---|
| `M03a:41` `CDummyRenderTarget()` | a:41–48 ↔ b:30–37 | 受保护构造；先置设备变换为单位矩阵，再仅将 `_11`、`_22` 写为 `96.0f`。静态实例由空派生类实例化，不是每次调用创建目标。 |
| `M03a:58` `ULONG AddRef()` | a:57–61 ↔ b:56 | 固定返回 1，不增加引用计数或写对象状态。 |
| `M03a:71` `ULONG Release()` | a:70–74 ↔ b:57 | 固定返回 0，不减计数、不销毁。不能按返回值推断对象失效。 |
| `M03a:87` `HRESULT QueryInterface(REFIID riid, void **ppvObject)` | a:87–142 ↔ b:58–61 | 输出地址为空返回 `E_INVALIDARG`；否则先清空。`IUnknown`、`IMILRenderTarget` 均经 `IMILRenderTargetHWND` 路径；`IRenderTargetInternal`、`IMILRenderTargetBitmap`、`IMILRenderTargetHWND`、`IWGXBitmapSource` 分别转换为对应基接口。六个匹配返回 `S_OK`，不调用 `AddRef`；未知 IID 保持空输出并返回 `E_NOINTERFACE`。不由源码转换推定实际 ABI 指针偏移。 |

<a id="m03-dummy-contract-evidence"></a>

## 普通 dummy 无操作、转发与状态合同

原 owner 全为 **M09／I／M03**；每行的 `M03a`／`M03b` 即原物理归属。读 `a:143–635`、`b:23–281`；所有表内方法定义均无本地条件编译守卫。普通无操作不派发、不绘制、不更改输入或目标状态；写输出者以表中列出的写入为限，按原签名要求提供有效地址，不推断空指针容错。`RRETURN`／`INLINED_RRETURN` 保留宏边界：候选 `shared/util/UtilLib/instrumentationapi.h:242–243,304–313,329–335` 显示前者检查并返回同一 HRESULT，后者按 `DBG` 选择受检返回或直接返回；尚未确认有效包含及实际诊断副作用。

`core` 内按 `sc_pDummyRT` 定位两个消费者：`desktoprt.cpp:58–77`（`M02a:58`，Null 类型分支写 HWND 接口）及 `1159–1177`（`M02a:1125`，到达回退块时写位图目标接口）。均只回链 [M02 原证据](m02-intermediate-bitmap-ownership.md#m02-bitmap-ownership-evidence)，不重计；未由工厂返回推定下游逐方法实际绑定。

| 原键／入口 | 定义 ↔ 声明 | 最小源码证据与合同 |
|---|---|---|
| `M03a:152` `GetBounds` | a:151–160 ↔ b:65–67 | 157 写 `CMilRectF::sc_rcEmpty`；不求实际包围盒。 |
| `M03a:165` `Clear` | a:164–174 ↔ b:69–72 | 170–173 忽略颜色和裁剪，返回 `S_OK`。 |
| `M03a:180` `Begin3D` | a:179–193 ↔ b:74–79 | 187–192 忽略边界、抗锯齿、深度开关及值；`S_OK`，不建立 3D 状态。 |
| `M03a:196` `End3D` | a:195–200 ↔ b:81 | 199 直接 `S_OK`；不要求配对状态。 |
| `M03a:210` `GetDeviceTransform` | a:209–213 ↔ b:85 | 212 返回内部矩阵的只读地址，无复制；初始化见 `M03a:41`。 |
| `M03a:218` `DrawBitmap` | a:217–225 ↔ b:87–91 | 224 直接 `S_OK`，不读位图或消费效果。 |
| `M03a:230` `DrawMesh3D` | a:229–239 ↔ b:93–99 | 238 直接 `S_OK`，不访问网格、着色器或效果。 |
| `M03a:244` `DrawPath` | a:243–254 ↔ b:101–108 | 253 直接 `S_OK`，不访问形状、画笔或画刷。 |
| `M03a:259` `DrawInfinitePath` | a:258–266 ↔ b:110–114 | 265 直接 `S_OK`，不访问填充画刷。 |
| `M03a:271` `ComposeEffect` | a:270–281 ↔ b:116–123 | 280 直接 `S_OK`；不访问效果、矩阵、隐式输入，不分配中间目标。 |
| `M03a:286` `DrawGlyphs` | a:285–289 ↔ b:125 | 288 直接 `S_OK`；虽收可变引用, 不改参数。 |
| `M03a:294` `DrawVideo` | a:293–302 ↔ b:173–178 | 301 直接 `S_OK`，不使用视频渲染器或位图。 |
| `M03a:307` `CreateRenderTargetBitmap` | a:306–323 ↔ b:127–134 | 316–322 写 `this`，不创建新对象、不 `AddRef`，不使用尺寸、用途、标志或显示数组；`RRETURN(S_OK)` 的值来自局部 `hr`。 |
| `M03a:328` `BeginLayer` | a:327–345 ↔ b:136–143 | 337–344 忽略全部六参数，`S_OK`；不压层。 |
| `M03a:350` `EndLayer` | a:349–354 ↔ b:145 | 353 直接 `S_OK`，不弹层。 |
| `M03a:358` `EndAndIgnoreAllLayers` | a:358–362 ↔ b:147 | 361 直接 `void` 返回，不清栈。 |
| `M03a:375` `ReadEnabledDisplays` | a:374–382 ↔ b:149–151 | 379–381 忽略数组，不清空或填充；`RRETURN(S_OK)`。 |
| `M03b:156` `GetType` | b:156–160（类内） | 158–159 写 `DummyRenderTarget`，`RRETURN(S_OK)`。 |
| `M03b:164` `SetClearTypeHint` | b:164–169（类内） | 168 `RRETURN(S_OK)`，不保存开关。 |
| `M03a:401` `GetBitmapSource` | a:400–412 ↔ b:182–184 | 405–411 写本对象的位图源接口，不 `AddRef`；`RRETURN` 返回局部 `S_OK`。 |
| `M03a:417` `GetCacheableBitmapSource` | a:416–422 ↔ b:186–188 | 421 同一输出地址转发至 `M03a:401`，经 `INLINED_RRETURN` 返回其结果；没有额外缓存操作。 |
| `M03a:427` `GetBitmap` | a:426–432 ↔ b:190–192 | 431 `RRETURN(WGXERR_NOTIMPLEMENTED)`，未写输出；这是显式源码返回合同，不是审计 `NotImplemented` 判定。 |
| `M03a:442` `GetSize` | a:441–453 ↔ b:251–254 | 447–452 写宽高各 1，经 `RRETURN` 返回 `S_OK`；不代表实际像素可读。 |
| `M03a:458` `GetPixelFormat` | a:457–463 ↔ b:256–258 | 462 `RRETURN(E_ACCESSDENIED)`，不写格式。 |
| `M03a:468` `GetResolution` | a:467–474 ↔ b:260–263 | 473 `RRETURN(E_ACCESSDENIED)`，不写两轴 DPI；与内部矩阵值不等同。 |
| `M03a:479` `CopyPalette` | a:478–484 ↔ b:265–267 | 483 `RRETURN(E_ACCESSDENIED)`，不读取或写调色板。 |
| `M03a:489` `CopyPixels` | a:488–497 ↔ b:269–274 | 496 `RRETURN(E_ACCESSDENIED)`，不读矩形、步长、长度，也不写缓冲。 |
| `M03a:502` `Present` | a:501–506 ↔ b:212–213 | 505 直接 `S_OK`，不提交或排队呈现。 |
| `M03a:511` `ScrollBlt` | a:510–517 ↔ b:215–219 | 516 直接 `S_OK`，不读两个矩形或搬移内容。 |
| `M03a:522` `Invalidate` | a:521–527 ↔ b:221–223 | 526 直接 `S_OK`，不记录失效区域。 |
| `M03a:532` `SetPosition` | a:531–537 ↔ b:196–198 | 536 直接 `S_OK`，不记录位置。 |
| `M03a:542` `GetInvalidRegions` | a:541–552 ↔ b:200–204 | 548–551 三输出依次写 `NULL`、0、`false`，返回 `S_OK`。 |
| `M03a:557` `UpdatePresentProperties` | a:556–564 ↔ b:206–210 | 563 直接 `S_OK`，不保存透明标志、alpha 或色键。 |
| `M03a:569` `GetIntersectionWithDisplay` | a:568–576 ↔ b:225–228 | 574–575 写整型空矩形 `CMilRectL::sc_rcEmpty`，不使用显示索引。 |
| `M03a:581` `WaitForVBlank` | a:580–585 ↔ b:230 | 584 `RRETURN(WGXERR_NO_HARDWARE_DEVICE)`，没有等待或设备调用。 |
| `M03a:590` `AdvanceFrame` | a:589–592 ↔ b:232–234 | 591–592 空函数体，无帧号更新。 |
| `M03a:597` `GetNumQueuedPresents` | a:596–604 ↔ b:236–238 | 601–603 写 0，返回 `S_OK`。 |
| `M03a:609` `CanReuseForThisFrame` | a:608–621 ↔ b:240–243 | 620 固定 `false`，不读取父目标；理由见 614–618，不把它当成动态父类型检查。 |
| `M03a:626` `CanAccelerateScroll` | a:625–632 ↔ b:245–247 | 630–631 输出 `false`，`RRETURN(S_OK)`；与 `ScrollBlt` 成功空操作并不矛盾。 |

<a id="m03-dummy-ne"></a>

- [ ] **M03-NE01（原 owner M09／I／M03）：生产绑定与兼容验收。** 本地表仅有限 `Reviewed`；两个消费者是候选交接，未证明不同生产配置中的实例、ABI 或每个虚调用的实际目标。另获授权后核 x86／x64 有效包含、宏与工厂绑定，再按静态实例身份、不计引用、成功但无工作、固定输出及返回拒绝时输出未写等分别验收；不要把 `S_OK` 当作真实渲染成功。四格 `NotRun`，`Stage3=GlobalLocked`。

<a id="m03-dummy-remainder"></a>

## 本地显式定义差集与诊断待证

既有 4 键只回链；40 个已定位余定义中，表内 39 键属普通无操作、转发或固定状态（M03a 37、M03b 2）。配对声明、宏、支持符号和候选消费者不另计方法。局部差集不是完整方法分母。

- [ ] **M03-NE02（原 owner M09／I／M03）：诊断与支持边界。** `M03a:387` `UINT CDummyRenderTarget::GetRealizationCacheIndex()`（a:386–392 ↔ b:171）先调用 `RIP("Currently unused.")`，仅在控制流继续时返回 `CMILResourceCache::InvalidToken`。候选 `shared/inc/AvalonDebugP.h:500,505–533` 中，非 `ANALYSIS` 时 `!DBG && !RETAILDEBUGLIB` 为空展开，否则经 `FreRIPA` 到 `AssertW`（294–298、443–473）；`ANALYSIS` 文本分支展开为 `exit(1)`（399–419）。该键只计已定位，仍 `NotReviewed`／`NeedsEvidence`，不纳入本批 Reviewed。`a:26` 的 PCH 文本边见 [M14 既有证据](m14-meta-pch.md#m14-pch-config-evidence)，并不证明有效 `RIP` 绑定或诊断后是否返回。`b:45–46` 是引用类型别名和静态成员声明，不是方法或 `a:36` 的指针定义；不据此断言不存在定义或引用。有效 PCH／宏、诊断控制流及该声明的定义与使用需另获授权后在同一支持片取证；不单派该方法。
