# M08 七个效果着色器源：静态整组复核

<a id="effect-sources-static-closure"></a>

以[原物理账](../../inventory/m08-device/files-003.md#L23-L30)逐一反查，仅含下列七份 `.fx`，不含 S09 说明。全读至文件末，按原 fileId ＋签名与旧账双向核对。

| 原组／源码文件 | 实际签名起行／文件末 | 已审原证 |
| --- | --- | --- |
| S05 `DropShadow.fx` | VS 36、PS 53／80 | [阴影 PS](methods-s05-drop-shadow-ps.md#s05-drop-shadow-ps-review) |
| S06 `HorizontalBlur.fx` | VS 39、PS 54／69 | [单输入 PS](methods-s06-s11-single-input-blur-ps.md#single-input-blur-ps-review) |
| S07 `HorizontalBlurMulti.fx` | VS 40、PS 56／71 | [累加 PS](methods-s07-s12-multi-blur-ps.md#multi-blur-ps-review) |
| S08 `PassThroughShaderEffectPS.fx` | PS 18／21 | [透传 PS／矩阵 VS](methods-s08-s10-pass-through.md#pass-through-review) |
| S10 `ShaderEffectsVS.fx` | VS 29／37 | [透传 PS／矩阵 VS](methods-s08-s10-pass-through.md#pass-through-review) |
| S11 `VerticalBlur.fx` | VS 39、PS 54／69 | [单输入 PS](methods-s06-s11-single-input-blur-ps.md#single-input-blur-ps-review) |
| S12 `VerticalBlurMulti.fx` | VS 40、PS 55／70 | [累加 PS](methods-s07-s12-multi-blur-ps.md#multi-blur-ps-review) |

五条同源 VS 均对应[已审共用合同](methods-s05-s06-s07-s11-s12-effects-vs.md#effects-vs-support-review)的各自物理键。不另计结构、寄存器常量、采样器声明、警告 pragma、同一 S10 定义的两个 profile；未见额外函数、technique、包含或条件变体。双向差集为空，12 个既有键不重计。H79 的八条目标不选择同源五条 VS；S03/S04 的资源交接回链[静态支持账](static-group-s02-s03-s04-s09.md#effect-support-static-closure)，不从选择文本推断有效配置、绑定或输出正确。七个原组出差，S13 四变体不是本批，正式门不动。
