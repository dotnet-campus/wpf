总目标：候选 DLL 能直接替换原版 `wpfgfx.dll`，且可观察行为一致。

## 查找并完成待办

1. 在本目录内递归搜索 Markdown 文件，关闭正则，按字面量搜索：将行首短横线 `-`、一个空格、`[ ]` 依次拼接；只认行首命中。
2. 只处理某个模块时，把递归搜索范围缩小到该模块目录。下方每个模块入口 `<slug>/README.md` 就是该模块的唯一清单，条目位于 `## 待办` 下。
3. 从任一命中行按稳定 ID 独立认领一项，读取该项的证据、候选入口和验收条件，完成修正或核验。
4. 按该项条件验证通过后，仅勾选该项；未通过则保持未勾选，不改动其他条目。

空目录或无命中不证明行为一致。新增条目按 [编写规范](AUTHORING.md) 串行续号、降序前插；日常不另建清单。

## 模块入口

- [M01 AV](m01-av/README.md)
- [M02 Composition](m02-composition/README.md)
- [M03 Resources](m03-resources/README.md)
- [M04 Geometry](m04-geometry/README.md)
- [M05 Raster](m05-raster/README.md)
- [M06 Effects](m06-effects/README.md)
- [M07 Text](m07-text/README.md)
- [M08 Device](m08-device/README.md)
- [M09 Targets](m09-targets/README.md)
- [M10 ABI](m10-abi/README.md)
- [M11 Foundation](m11-foundation/README.md)
- [M12 Generation](m12-generation/README.md)
- [M13 Support](m13-support/README.md)
