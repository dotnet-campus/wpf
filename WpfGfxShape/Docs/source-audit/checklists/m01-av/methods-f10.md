# F10 七模板方法真实框

[完整目录](../../inventory/m01-av/methods-f10.md) · [唯一七签名库存](../../inventory/m01-av/methods-f10-001.md) · [types](../../inventory/m01-av/types-f10.md)。首次写入全部未勾；仅各自报告全文写后读完才能勾对应方法。框表示有限静态Reviewed，不是合同验收。

- [x] M01-F066-M001 `template <typename Type> UniqueList<Type>::UniqueList(void)`；inl7–12；Reviewed（完整本体/必要candidate局部有限静态）；[独立报告](../../reviews/m01-av/M01-F10-M001.md)已全文回读。
- [x] M01-F066-M002 `template <typename Type> UniqueList<Type>::~UniqueList(void)`；inl14–30；Reviewed（完整本体/必要candidate局部有限静态）；[独立报告](../../reviews/m01-av/M01-F10-M002.md)已全文回读。
- [x] M01-F066-M003 `template <typename Type> HRESULT UniqueList<Type>::AddHead(Type instance)`；inl32–73；Reviewed（完整本体/必要candidate局部有限静态）；[独立报告](../../reviews/m01-av/M01-F10-M003.md)已全文回读。
- [x] M01-F066-M004 `template <typename Type> bool UniqueList<Type>::Remove(Type instance)`；inl75–109；Reviewed（完整本体/必要candidate局部有限静态）；[独立报告](../../reviews/m01-av/M01-F10-M004.md)行引用沿前序核读校正，已写后全文回读。
- [x] M01-F066-M005 `template <typename Type> UniqueList<Type>::Node::Node(void)`；inl111–119；Reviewed（完整本体/必要candidate局部有限静态）；[独立报告](../../reviews/m01-av/M01-F10-M005.md)行引用沿前序核读校正，已写后全文回读。
- [x] M01-F066-M006 `template <typename Type> bool UniqueList<Type>::IsEmpty(void)`；inl121–129；Reviewed（完整本体/必要candidate局部有限静态）；[独立报告](../../reviews/m01-av/M01-F10-M006.md)行引用沿前序核读校正，已写后全文回读。
- [x] M01-F066-M007 `template <typename Type> typename UniqueList<Type>::Node* UniqueList<Type>::GetHead(void)`；inl131–139；Reviewed（完整本体/必要candidate局部有限静态）；[独立报告](../../reviews/m01-av/M01-F10-M007.md)行引用沿前序核读校正，已写后全文回读。

- [ ] 支持/宏/实际配置/模板实例/声明闭包验收：Unknown。
- [ ] candidate逐方法映射及问题验收：NeedsEvidence，Confirmed0。
- [ ] F10/M01/全部13模块第二阶段父验收：Unknown。
- [ ] Stage3GlobalLocked：全13模块第二阶段结束且另获授权前不解锁、不修复。

F09声明不重计，M11共享宏仅引用。完整分母Unknown / MethodInventoryIncomplete；x86/x64/托管NotRun。不推等价、不等价或缺实现。仅串行静态文档，无委派、终端脚本、运行、源码修改或artifacts整理。
