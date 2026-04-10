# Item Class Hierarchy

## Class Diagram

```
Item (abstract)
├── ListItem            (SecsFormat.List)     - holds Item[]
├── StringItem          (SecsFormat.ASCII/JIS8) - holds string
├── MemoryItem<T>       (all numeric types)    - holds Memory<T>
└── MemoryOwnerItem<T>  (all numeric types)    - holds IMemoryOwner<T> + Memory<T>
```

## Item (abstract base)

```csharp
public abstract partial class Item : IEquatable, IDisposable
{
    public static Encoding JIS8Encoding { get; set; } = Encoding.UTF8;
    public static Encoding ASCIIEncoding { get; set; } = Encoding.ASCII;
    public SecsFormat Format { get; }
    public abstract int Count { get; }

    // List access (only for ListItem)
    public virtual Item this[int index] { get; set; }
    public virtual Item[] Items { get; }

    // Data access (only for MemoryItem)
    public virtual ref T FirstValue<T>() where T : unmanaged, IEquatable;
    public virtual T FirstValueOrDefault<T>(T defaultValue) where T : unmanaged, IEquatable;
    public virtual Memory<T> GetMemory<T>() where T : unmanaged, IEquatable;

    // String access (only for StringItem)
    public virtual string GetString();

    // Encode/Decode
    public abstract void EncodeTo(IBufferWriter<byte> buffer);
    public static Item DecodeFromFullBuffer(ref ReadOnlySequence<byte> bytes);
}
```

## Factory Methods

All factory methods are `static` methods on `Item`, used via `using static Secs4Net.Item;`.

### List
```csharp
Item L(params Item[] items)    // List from items
Item L(IEnumerable<Item> items) // List from enumerable
Item L()                        // Empty list (singleton)
```

### String
```csharp
Item A(string? value)   // ASCII string
Item A()                // Empty ASCII (singleton)
Item J(string? value)   // JIS8 string
Item J()                // Empty JIS8 (singleton)
```

### Numeric arrays (same pattern for all types)
```csharp
// Each type supports 3 input forms:
Item B(params byte[] value)           // From array
Item B(IEnumerable value)             // From enumerable
Item B(Memory<byte> value)            // From memory
Item B(IMemoryOwner<byte> valueOwner) // From pooled memory owner
Item B()                              // Empty (singleton)
```

Supported types: `B` (binary), `U1`, `U2`, `U4`, `U8`, `I1`, `I2`, `I4`, `I8`, `F4`, `F8`, `Boolean`

## ListItem

- `Format` = `SecsFormat.List`
- Stores `Item[]` array
- Indexer `this[int]` returns/sets child items
- `Items` property returns the full array
- `Dispose()` cascades to all child items

## StringItem

- `Format` = `SecsFormat.ASCII` or `SecsFormat.JIS8`
- Stores `string` value
- `GetString()` returns the string
- Immutable (C# string is immutable)

## MemoryItem\<T\>

- Generic: `where T : unmanaged, IEquatable`
- Stores `Memory<T>` value
- `FirstValue<T>()` returns ref to first element (throws if empty)
- `FirstValueOrDefault<T>()` returns first element or default
- `GetMemory<T>()` returns the underlying memory
- Backed by `new T[]` or sliced `Memory<T>`

## MemoryOwnerItem\<T\>

- Inherits from `MemoryItem<T>`
- Additionally holds `IMemoryOwner<T>` reference
- `Dispose()` returns the pooled array to the pool
- Used for large data items (>1024 bytes) to avoid GC pressure
- **Must be disposed** or arrays won't return to pool until GC

## Immutability Rules

- `Item.Count` is fixed at creation time
- List items: can overwrite child items via indexer, but count doesn't change
- String items: completely immutable
- Memory items: can overwrite values in existing memory via `FirstValue<T>()` ref return

## LINQ Item Creation

```csharp
var msg = new SecsMessage(16, 15)
{
    SecsItem = L(
        U4(0),
        L(
            from pj in processJobs
            select L(
                A(pj.Id),
                B(0x0D),
                L(from slot in pj.Slots select U1(slot.SlotNo)))))
};
```
