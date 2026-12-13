# M08 H04／H19／H21 图元顶点与边界：静态整组对账

<a id="h04-h19-h21-static-closure"></a>

以 C14 的三个原组分别归账。只审本地缓冲、布局和计算合同，不把外部提交、ABI 测量或生产消费归入本批。

| 原组 | 已审范围及本批查缺 |
| --- | --- |
| H04 | [全文件原证](methods-h04-primitive-vertex-buffer.md#h04-primitive-vertex-buffer-review) a4/b11；跟踪标签和顶点上限宏是支持，`0xFFFE` 不等于设备运行容量。三种类型化写区、扩容失败与清计数均已有证，H02 的 FVF 提交不重计。 |
| H19 | [旧证三布局](methods-h19-vertex-layout-fvf.md#h19-vertex-layout-fvf-review) 32 体；实读 [`d3dvertex.h` 1–328][vertex]，末段按下表补齐遗漏的 DUV8 16 体。布局声明、`Format` 和按 `ptTx` 求槽数的宏不计方法；无其他手写定义或条件变体。 |
| H21 | [头文件全文旧证](methods-h21-delay-computed-bounds.md#h21-delay-computed-bounds-review) 三体；构造/设置中的 `DBG_ANALYSIS` 分别清/设初始化标志，字段同条件，读取入口只有断言；失败求逆不写出参、下次仍可尝试，不重复折入模板实例。 |

## H19 新增原签名键：`CD3DVertexXYZDUV8`

[定义 282–326][duv8] 的 FVF 为 XYZ、Diffuse、TEX8；三位置标量、颜色和八组 UV 声明为源码布局，不宣告二进制尺寸。以下每行两个不同签名，均在 H19；`n` 为该行固定索引，不存在运行期索引或分支。读体按 `const MilPoint2F &UVn() const` 借出成员引用；写体按 `void UVn(const MilPoint2F &)` 只复制该槽、不改其他槽或颜色位置。无额外引用计数、转换或验证。

| 槽 | getter 行 | setter 行 |
| --- | ---: | ---: |
| UV0 | 309 | 318 |
| UV1 | 310 | 319 |
| UV2 | 311 | 320 |
| UV3 | 312 | 321 |
| UV4 | 313 | 322 |
| UV5 | 314 | 323 |
| UV6 | 315 | 324 |
| UV7 | 316 | 325 |

H19 普通静态 Reviewed 32→48，三原组本地差集均空。不给 DUV8 补造候选或 methodId；配置、布局/提交绑定及验收留证，正式门不动。

[vertex]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/d3dvertex.h#L1-L328
[duv8]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/d3dvertex.h#L282-L326
