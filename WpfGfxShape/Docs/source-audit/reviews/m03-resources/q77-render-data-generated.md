# M03/S/Q77 · RenderData 生成指令

[物理 F148](../../inventory/m03-resources/files-003.md#L16) · [任务](../../checklists/m03-resources/checklist-004.md#q77-expansion) · [Q76 手写](q76-render-data.md)。静态核 `renderdata_generated.cpp:1–491`，只审兼容性、正常派发、状态和资源归属。

- [x] F148:M001 `HRESULT CMilSlaveRenderData::GetHandles(CMilSlaveHandleTable *pHandleTable)`（16–490，F147 声明回接）：为资源数组预留空槽，遍历指令。图元及媒体类把对应 Pen/Brush、Geometry、ImageSource、Drawing、MediaPlayer 或 GlyphRun 和动画依赖交共享 helper 转为槽引用；光栅执行不在这里。状态类累计 Push/Pop，结束核配对余额；Y1/Y2 将坐标转换为动态指南 kit 并保存 kit 索引，指南创建报告畸形时允许存空 kit，数组追加失败删除尚未移交的 kit。资源和已移交 kit 的统一销毁归 Q76。分支不是独立定义，共享 helper 不移入 F148。

S01/F148：生成头、PCH 与指令覆盖声明；`codegen/mcg/generators/renderdata.cs:77` 定位生成文件名，`resources.vcxproj` 的编译项与 Q76 消费共同给出静态链；实际再生、配置、产物与 ABI 待证。候选 `GeneratedRenderDataVisual3DResources.cs:147–176` 先组织独立指令与依赖，再提交，区别于原生资源流槽绑定与 Q76 更新时销毁旧流。实际正常指令顺序、指南与绘制消费仍待验证。

新增 1 生成定义、1 支持片、0 类型；Q76 手写不重计，回挂后 `CMilSlaveRenderData` 显式本体完成。正式门未勾，四格 NotRun，Stage3GlobalLocked。下一组 Q78。
