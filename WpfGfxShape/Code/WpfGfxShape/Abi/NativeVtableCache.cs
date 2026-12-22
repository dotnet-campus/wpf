namespace WpfGfxShape.Abi;

internal static unsafe class NativeVtableCache
{
    private static SpinLock _gate;

    internal static void** GetOrCreate(ref nint published, delegate*<void**> create)
    {
        nint table = Volatile.Read(ref published);
        if (table != 0) return (void**)table;

        // Type-associated memory cannot be freed individually, so only one caller may allocate a table.
        bool taken = false;
        try
        {
            _gate.Enter(ref taken);
            table = published;
            if (table == 0)
            {
                table = (nint)create();
                Volatile.Write(ref published, table);
            }
            return (void**)table;
        }
        finally { if (taken) _gate.Exit(); }
    }
}
