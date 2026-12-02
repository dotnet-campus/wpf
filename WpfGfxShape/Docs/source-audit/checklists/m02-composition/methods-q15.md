# M02-S2-Q15：F027 生成命令分派支持清单

[组](checklist-001.md#q15-expansion-next) · [原队列](../../plans/m02-composition/queue-001.md#L26) · [物理清单](../../inventory/m02-composition/files-001.md#L39) · [唯一续接](../../reviews/m01-av/index.md#stage2-evidence-blocker)。唯一 owner M02/E/Q15。

F027 `core/uce/generated_process_message.inl` 为生成的可执行支持片段，独立方法登记 0。依据原生文件 `1–34,3635–3681` 的首尾、唯一定位到的 `composition.cpp:395` 包含点，以及 `codegen/mcg/generators/commandprocessmessage.cs:63–121,134–212,215–414` 的输出结构：生成器把 case 块写入同一个 `switch`，消费点在 Q08/F013:M005 的方法体内。case、宏调用与局部变量不另计；既有处理器定义和生成器方法均不迁入 Q15。支持展开不等于逐 case 实读或实际项目/预处理绑定已验收。

## 有限支持批

- [x] <a id="q15-b01"></a>B01：首段传输同步刷新、通道资源清理（F027:15–55）及公共生成/包含合同。[报告](../../reviews/m02-composition/q15-b01-transport.md)
- [x] <a id="q15-b02"></a>B02：固定长度资源更新 `BitmapCache` 和未知命令出口（F027:3646–3681）。[报告](../../reviews/m02-composition/q15-b02-fixed-resource.md)
- [x] <a id="q15-b03"></a>B03：变长资源更新 `GuidelineSet`（F027:3612–3644）。[报告](../../reviews/m02-composition/q15-b03-variable-resource.md)
- [x] <a id="q15-b04"></a>B04：分区通知与 tier 请求（F027:57–98），与 Q08 已有处理器证据去重。[报告](../../reviews/m02-composition/q15-b04-notification-tier.md)
- [x] <a id="q15-b05"></a>B05：VBlank 同步与呈现通知（F027:99–139）。[报告](../../reviews/m02-composition/q15-b05-vblank-present.md)
- [x] <a id="q15-b06"></a>B06：通道创建、删除和复制资源句柄（F027:141–202）。[报告](../../reviews/m02-composition/q15-b06-channel-handles.md)
- [x] <a id="q15-b07"></a>B07：D3DImage 与 BitmapSource 的更新、呈现及失效分派（F027:204–318）。[报告](../../reviews/m02-composition/q15-b07-image.md)
- [x] <a id="q15-b08"></a>B08：标量、颜色及二维值资源（F027:320–463，五段）。[报告](../../reviews/m02-composition/q15-b08-value-resources.md)
- [x] <a id="q15-b09"></a>B09：矩阵及三维值资源（F027:465–579，四段）。[报告](../../reviews/m02-composition/q15-b09-matrix-3d-values.md)
- [x] <a id="q15-b10"></a>B10：`MediaPlayer` 分派（F027:581–608，独占）。[报告](../../reviews/m02-composition/q15-b10-media.md)
- [x] <a id="q15-b11"></a>B11：`RenderData` 变长分派（F027:610–640，独占）；不展开内部绘制指令。[证据](../../reviews/m02-composition/q15-b01-transport.md#q15-b11)
- [x] <a id="q15-b12"></a>B12：`EtwEventResource` 定长分派（F027:642–669）。[证据](../../reviews/m02-composition/q15-b01-transport.md#q15-b12)
- [x] <a id="q15-b13"></a>B13：Visual 创建、偏移、变换与效果（F027:671–819）。[证据](../../reviews/m02-composition/q15-b01-transport.md#q15-b13)
- [x] <a id="q15-b14"></a>B14：Visual 缓存模式、裁剪与透明度（F027:821–940）。[证据](../../reviews/m02-composition/q15-b01-transport.md#q15-b14)
- [x] <a id="q15-b15"></a>B15：Visual 渲染选项（F027:942–969，独占）。[证据](../../reviews/m02-composition/q15-b01-transport.md#q15-b15)
- [x] <a id="q15-b16"></a>B16：Visual 内容与透明度蒙版（F027:971–1027）。[证据](../../reviews/m02-composition/q15-b01-transport.md#q15-b16)
- [x] <a id="q15-b17"></a>B17：Visual 子项清空、移除、插入（F027:1029–1148，独占）。[证据](../../reviews/m02-composition/q15-b01-transport.md#q15-b17)
- [x] <a id="q15-b18"></a>B18：Visual 参考线集合变长分派（F027:1150–1180，独占）。[证据](../../reviews/m02-composition/q15-b01-transport.md#q15-b18)
- [x] <a id="q15-b19"></a>B19：Visual 可滚动区域裁剪（F027:1182–1209，独占）。[证据](../../reviews/m02-composition/q15-b01-transport.md#q15-b19)
- [x] <a id="q15-b20"></a>B20：Viewport3DVisual 相机（F027:1211–1255）。[证据](../../reviews/m02-composition/q15-b01-transport.md#q15-b20)
- [x] <a id="q15-b21"></a>B21：Viewport3DVisual 视口（F027:1257–1284）。[证据](../../reviews/m02-composition/q15-b01-transport.md#q15-b21)
- [x] <a id="q15-b22"></a>B22：Viewport3DVisual 3D 子项（F027:1286–1330，独占）。[证据](../../reviews/m02-composition/q15-b01-transport.md#q15-b22)
- [x] <a id="q15-b23"></a>B23：Visual3D 内容、变换（F027:1332–1422）。[证据](../../reviews/m02-composition/q15-b01-transport.md#q15-b23)
- [x] <a id="q15-b24"></a>B24：Visual3D 子项（F027:1424–1543，独占）。[证据](../../reviews/m02-composition/q15-b01-transport.md#q15-b24)
- [x] <a id="q15-b25"></a>B25：HwndTarget 创建（F027:1545–1581，独占）。[证据](../../reviews/m02-composition/q15-b01-transport.md#q15-b25)
- [x] <a id="q15-b26"></a>B26：HwndTarget 分层抑制（F027:1583–1610）。[证据](../../reviews/m02-composition/q15-b01-transport.md#q15-b26)
- [x] <a id="q15-b27"></a>B27：Target 窗口设置更新（F027:1612–1639，独占）。[证据](../../reviews/m02-composition/q15-b01-transport.md#q15-b27)
- [x] <a id="q15-b28"></a>B28：GenericTarget 创建（F027:1641–1660，独占）。[证据](../../reviews/m02-composition/q15-b01-transport.md#q15-b28)
- [x] <a id="q15-b29"></a>B29：Target 根节点与清屏色（F027:1662–1735）。[证据](../../reviews/m02-composition/q15-b01-transport.md#q15-b29)
- [x] <a id="q15-b30"></a>B30：Target 变长失效（F027:1737–1767，独占）。[证据](../../reviews/m02-composition/q15-b01-transport.md#q15-b30)
- [x] <a id="q15-b31"></a>B31：Target 标志（F027:1769–1796，独占）。[证据](../../reviews/m02-composition/q15-dispatch-volume-2.md#q15-b31)
- [x] <a id="q15-b32"></a>B32：HwndTarget DPI 更新（F027:1798–1825）。[证据](../../reviews/m02-composition/q15-dispatch-volume-2.md#q15-b32)
- [x] <a id="q15-b33"></a>B33：GlyphRun 创建（F027:1827–1849，独占）。[证据](../../reviews/m02-composition/q15-dispatch-volume-2.md#q15-b33)
- [x] <a id="q15-b34"></a>B34：双缓冲位图更新（F027:1851–1878，独占）。[证据](../../reviews/m02-composition/q15-dispatch-volume-2.md#q15-b34)
- [x] <a id="q15-b35"></a>B35：双缓冲位图向前复制（F027:1880–1907，独占）。[证据](../../reviews/m02-composition/q15-dispatch-volume-2.md#q15-b35)
- [x] <a id="q15-b36"></a>B36：分区非交互策略通知（F027:1909–1928，独占）。[证据](../../reviews/m02-composition/q15-dispatch-volume-2.md#q15-b36)
- [x] <a id="q15-b37"></a>B37：3D 旋转定长分派（F027:1930–1990）。[证据](../../reviews/m02-composition/q15-dispatch-volume-2.md#q15-b37)
- [x] <a id="q15-b38"></a>B38：3D 相机定长分派（F027:1992–2083）。[证据](../../reviews/m02-composition/q15-dispatch-volume-2.md#q15-b38)
- [x] <a id="q15-b39"></a>B39：Model3DGroup 变长分派（F027:2085–2117，独占）。[证据](../../reviews/m02-composition/q15-dispatch-volume-2.md#q15-b39)
- [x] <a id="q15-b40"></a>B40：3D 灯光与几何模型定长分派（F027:2119–2272）。[证据](../../reviews/m02-composition/q15-dispatch-volume-2.md#q15-b40)
- [x] <a id="q15-b41"></a>B41：MeshGeometry3D 变长分派（F027:2274–2306，独占）。[证据](../../reviews/m02-composition/q15-dispatch-volume-2.md#q15-b41)
- [x] <a id="q15-b42"></a>B42：MaterialGroup 变长分派（F027:2308–2340，独占）。[证据](../../reviews/m02-composition/q15-dispatch-volume-2.md#q15-b42)
- [x] <a id="q15-b43"></a>B43：三类定长材质（F027:2342–2433）。[证据](../../reviews/m02-composition/q15-dispatch-volume-2.md#q15-b43)
- [x] <a id="q15-b44"></a>B44：Transform3DGroup 变长分派（F027:2435–2467，独占）。[证据](../../reviews/m02-composition/q15-dispatch-volume-2.md#q15-b44)
- [x] <a id="q15-b45"></a>B45：3D 定长变换分派（F027:2469–2591）。[证据](../../reviews/m02-composition/q15-dispatch-volume-2.md#q15-b45)
- [x] <a id="q15-b46"></a>B46：PixelShader 变长分派（F027:2593–2625，独占）。[证据](../../reviews/m02-composition/q15-dispatch-volume-3.md#q15-b46)
- [x] <a id="q15-b47"></a>B47：隐式输入画刷和定长效果（F027:2627–2718）。[证据](../../reviews/m02-composition/q15-dispatch-volume-3.md#q15-b47)
- [x] <a id="q15-b48"></a>B48：ShaderEffect 变长分派（F027:2720–2752，独占）。[证据](../../reviews/m02-composition/q15-dispatch-volume-3.md#q15-b48)
- [x] <a id="q15-b49"></a>B49：DrawingImage 定长分派（F027:2754–2783）。[证据](../../reviews/m02-composition/q15-dispatch-volume-3.md#q15-b49)
- [x] <a id="q15-b50"></a>B50：TransformGroup 变长分派（F027:2785–2817，独占）。[证据](../../reviews/m02-composition/q15-dispatch-volume-3.md#q15-b50)
- [x] <a id="q15-b51"></a>B51：二维定长变换分派（F027:2819–2972）。[证据](../../reviews/m02-composition/q15-dispatch-volume-3.md#q15-b51)
- [x] <a id="q15-b52"></a>B52：基础定长几何（F027:2974–3065）。[证据](../../reviews/m02-composition/q15-dispatch-volume-3.md#q15-b52)
- [x] <a id="q15-b53"></a>B53：GeometryGroup 变长分派（F027:3067–3099，独占）。[证据](../../reviews/m02-composition/q15-dispatch-volume-3.md#q15-b53)
- [x] <a id="q15-b54"></a>B54：CombinedGeometry 定长分派（F027:3101–3130）。[证据](../../reviews/m02-composition/q15-dispatch-volume-3.md#q15-b54)
- [x] <a id="q15-b55"></a>B55：PathGeometry 变长分派（F027:3132–3164，独占）。[证据](../../reviews/m02-composition/q15-dispatch-volume-3.md#q15-b55)
- [x] <a id="q15-b56"></a>B56：SolidColorBrush 定长分派（F027:3166–3195）。[证据](../../reviews/m02-composition/q15-dispatch-volume-3.md#q15-b56)
- [x] <a id="q15-b57"></a>B57：LinearGradientBrush 变长分派（F027:3197–3229，独占）。[证据](../../reviews/m02-composition/q15-dispatch-volume-3.md#q15-b57)
- [x] <a id="q15-b58"></a>B58：RadialGradientBrush（F027:3231–3263，独占）。[证据](../../reviews/m02-composition/q15-dispatch-volume-3.md#q15-b58)
- [x] <a id="q15-b59"></a>B59：定长平铺画刷（F027:3265–3356）。[证据](../../reviews/m02-composition/q15-dispatch-volume-3.md#q15-b59)
- [x] <a id="q15-b60"></a>B60：BitmapCacheBrush（F027:3358–3387，独占）。[证据](../../reviews/m02-composition/q15-dispatch-volume-3.md#q15-b60)
- [x] <a id="q15-b61"></a>B61：DashStyle（F027:3389–3421，独占）。[证据](../../reviews/m02-composition/q15-dispatch-volume-3.md#q15-b61)
- [x] <a id="q15-b62"></a>B62：定长画笔及绘图分派（F027:3423–3576）。[证据](../../reviews/m02-composition/q15-dispatch-volume-3.md#q15-b62)
- [x] <a id="q15-b63"></a>B63：DrawingGroup（F027:3578–3610，独占）。[证据](../../reviews/m02-composition/q15-dispatch-volume-3.md#q15-b63)
- [x] <a id="q15-static-reconciliation"></a>[局部静态覆盖对账](../../reviews/m02-composition/q15-dispatch-volume-3.md#q15-static-reconciliation)。仅静态覆盖，不关闭正式待证。

## 待证

<a id="q15-b03-pending"></a>

- [ ] B03：已并入[紧凑组账](../../reviews/m02-composition/q15-b01-transport.md#q15-b03-update-contract)，静态区分成功、解码/路由拒绝与已进入更新后的失败。待绑定实际双架构产物、`DEBUG`、ABI 和生产入口，按组账三类判据核 HRESULT/停止点、旧状态、通知与后续消费；调用通知不代证渲染和动态排程。既有支持片、定义及 Reviewed 不增。

<a id="q15-b63-pending"></a>

- [ ] B63：[依赖替换合同](../../reviews/m02-composition/q15-dispatch-volume-3.md#q15-b63-replacement-contract)已区分正常顺序、路由拒绝、更新失败与引用归属；生产绑定、双架构 ABI、实际 HRESULT、通知、引用余额及后续消费仍待证，不新增支持片或定义。

- [ ] 实际生成输入和产物绑定、Win32/x64 的 `DEBUG` 生效条件、实际解码与消费边界；静态 case 切片对账不能代证生产绑定。
- [ ] 候选生产 handler 绑定、刷新完成与资源清理生命周期、错误传播及 ABI。

组、模块和全局正式门未勾；四格 NotRun，Stage3GlobalLocked。
