# M06 C-Program：暂存输出记录的普通状态

<a id="c-program-output-record-review"></a>

[既有输出边界](c-program-output-boundary.md#c-program-output-boundary) · [普通暂存](c-program-state-storage-review.md#c-program-state-storage)。只核常量暂存容器的记录和条件，不核机器码布局、后端串接或缓冲区执行。F111:80–83 的 `Idle()` 依据请求计数；它不检查去重后的存储计数是否为零。以下为共用模板定义，F111:465–468 的三个成员实例不重复计数。

- [x] F111:113–122 `UINT32 StaticStorage<El>::AllocateSpace(UINT32 uSize)`：空闲原样返回输入且不写偏移，否则记元素边界位置并按实际存储条数更新返回尺寸。只更新记录和返回值，不自行分配；不核输出映像布局。
- [x] F111:123–133 `void StaticStorage<El>::CopyData(UINT8 *pBase)`：空闲无写入；活动时按已存元素数复制暂存数据，随后记最终位置及位置差。调用方须提供适用的目标区域；此处无返回状态，也不以源码证明实际缓冲区容量或所有权。
- [x] F111:134–137 `UINT_PTR StaticStorage<El>::GetAddressDelta() const`：返回保存的位置差；F111:151 声明字段为 `INT_PTR`，接口返回 `UINT_PTR`，不是边界验证或地址重计算。

F110:14／F109:27／F093:68 支持回原组；旧已审计数与接口不重计。**净增 3 个 Reviewed，累计 80（F110 31、F111 49）；已知定义不增加。** F110:1432 起 `CProgram::Assemble` 的后端编排与输出发布仍仅定位，保持原组差集。配置、实际分配和布局、失败传播、所有权及 C4 待证，正式门不勾。
