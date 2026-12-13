# A16-P18 模块资源借用

Owner `M10-S2-A16` · [领取](a16-p17-factory-media.md#next) · [签名账](checklist-001.md#a16-task) · [权威账](index.md#a16-local) · [动态](../../reviews/m01-av/index.md#m10-a16-p18-next)。仅 `A16:112`。

- 原 `core/api/exports.cpp:104–133`、`core/dll/wpfgfx.def:19`：以空模块句柄从当前进程可执行映像查 `IMAGE` 资源再加载；查找或加载失败即 `E_FAIL`，两槽不写。加载成功后先写 `LockResource` 的地址，再写 `SizeofResource` 至 Windows `long`；不复制、不移交可释放分配，也不因空地址或零大小改写成功 HRESULT。包装器不验出参，也不把注释中的扩展名要求实现为检查。
- 限深候选 `WpfGfxShape/Code/WpfGfxShape/Abi/SystemPolicyExports.cs:34–45,69–76`：同名 Stdcall，显式 Unicode 查找与相同模块/类型，前两步失败回 `GenericFailureHResult`；之后顺序写地址、`unchecked` 32 位大小并返回 0，无预清或复制。

`SourceLocated / NeedsEvidence(mapping) / Reviewed / NeedsEvidence(finding)`。留原组：实际宿主资源表、调用方对借用指针/大小的消费及两架构绑定仍待证；影响可读资源与借用寿命。另领核宿主资源声明、真实导入及消费者，不以名称命中判等价。+0／+1，A16 **57／7**、M10 **353／303**；正式门及分母不动，四格 `NotRun`，`Stage3=GlobalLocked`。

<a id="next"></a>
唯一后继 A16-P19：仅 `:140` `MILRenderTargetBitmapGetBitmap` 的包装、输出与临时引用清理。
