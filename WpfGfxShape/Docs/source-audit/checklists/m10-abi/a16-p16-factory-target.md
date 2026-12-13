# A16-P16 工厂位图目标创建

Owner `M10-S2-A16` · [领取](a16-p15-query.md#next) · [签名账](checklist-001.md#a16-task) · [权威账](index.md#a16-local) · [动态](../../reviews/m01-av/index.md#m10-a16-p16-next)。仅 `A16:54`、`:94`。

- 原 `core/api/exports.cpp:53–74,93–102`：两个包装器仅验 `THIS_PTR`，为空则 `E_INVALIDARG`，无出参写入；非空分别把尺寸/格式/DPI/标志/出参，或 `IWICBitmap*`/出参传给工厂同名虚方法，经 `RRETURN` 转回其 HRESULT。未在出口预清出参或增加引用；参数细验与所有权属工厂。原 `.def:17–18` 登记两名称。
- 限深候选 `WpfGfxShape/Code/WpfGfxShape/Abi/BitmapRenderTargetExports.cs:78–83,391–396`：同名 Stdcall 出口判空工厂后分别委派槽 5、6，原样传其参数及出参。`:85–93` 只作为位图目标方法的局部线索，不以其校验推及任意工厂或实际二进制绑定。

两键 `SourceLocated / NeedsEvidence(mapping) / Reviewed / NeedsEvidence(finding)`。保留实际工厂生产者、槽/枚举绑定、失败出参与对象所有权待证；影响调用结果和释放责任。后续另领，从工厂创建与两架构 DLL/导入绑定核到目标结果；不判缺实现或等价。+0／+2，A16 **57／5**、M10 **353／301**。正式门和分母不动，四格 `NotRun`，`Stage3=GlobalLocked`。

<a id="next"></a>
唯一后继 A16-P17：仅 `:77` 工厂媒体播放器创建包装器，限深核对候选出口。
