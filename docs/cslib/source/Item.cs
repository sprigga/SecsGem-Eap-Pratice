using CommunityToolkit.HighPerformance.Buffers;
using System.Buffers;
using System.Runtime.CompilerServices;
using System.Text;

namespace Secs4Net;

public abstract partial class Item : IEquatable, IDisposable
{
 public static Encoding JIS8Encoding { get; set; } = Encoding.UTF8;
 public static Encoding ASCIIEncoding { get; set; } = Encoding.ASCII;

 public SecsFormat Format { get; }

 static Item()
 {
 if (!BitConverter.IsLittleEndian)
 {
 throw new PlatformNotSupportedException("secs4net is only work on little endian platform.");
 }
 }

 private protected Item(SecsFormat format)
 {
 Format = format;
 }

 public abstract int Count { get; }

 ///
 /// Encode the item to SECS binary format
 ///
 public abstract void EncodeTo(IBufferWriter buffer);

 ///
 /// Indexer of List items.
 /// Be careful of setter operation. Since the original slot will be overridden.
 /// So, it has no chance to be Disposed along with the List's Dispose method.
 /// You can invoke  method on the original item by yourself or till the GC collects it.
 ///
 /// When the item's  is not
 ///
 public virtual Item this\[int index\]
 {
 get => throw ThrowNotSupportException(Format);
 set => throw ThrowNotSupportException(Format);
 }

 ///
 /// Get List's sub-items
 ///
 /// When the item's  is not
 public virtual Item\[\] Items
 =\> throw ThrowNotSupportException(Format);

 ///
 /// Get the first element of item array value
 ///
 ///
 ///
 /// When item is empty or data length less than sizeof()
 /// when the item's  is  or  or
 public virtual ref T FirstValue() where T : unmanaged, IEquatable
 =\> throw ThrowNotSupportException(Format);

 ///
 /// Get the first element of item array value
 ///
 ///
 ///
 /// when  is  or  or
 public virtual T FirstValueOrDefault(T defaultValue = default) where T : unmanaged, IEquatable
 =\> throw ThrowNotSupportException(Format);

 ///
 /// Get item array as
 ///
 /// when  is  or  or
 public virtual Memory GetMemory() where T : unmanaged, IEquatable
 =\> throw ThrowNotSupportException(Format);

 ///
 /// Get item string value
 ///
 ///
 /// when the  is not  or
 public virtual string GetString()
 =\> throw ThrowNotSupportException(Format);

 \[MethodImpl(MethodImplOptions.AggressiveInlining)\]
 private static NotSupportedException ThrowNotSupportException(SecsFormat format, \[CallerMemberName\] string? memberName = null)
 =\> new($"{memberName} is not supported, since the item's {nameof(Format)} is {format}");

 public virtual void Dispose()
 {
 GC.SuppressFinalize(this);
 }

 public static bool operator !=(Item? r1, Item? r2)
 =\> !(r1 == r2);

 public static bool operator ==(Item? r1, Item? r2)
 =\> ReferenceEquals(r1, r2) \|\| (r1?.Equals(r2) ?? false);

 public sealed override bool Equals(object? obj)
 =\> Equals(obj as Item);

 public bool Equals(Item? other)
 =\> other is not null && IsEquals(other);

 private protected abstract bool IsEquals(Item other);

 public sealed override string ToString() => $"{Format.GetName()} \[{Count}\]";

 internal byte\[\] GetEncodedBytes()
 {
 using var buffer = new ArrayPoolBufferWriter();
 EncodeTo(buffer);
 return buffer.WrittenSpan.ToArray();
 }

 \[DebuggerDisplay("Encoded Bytes")\]
 private sealed class EncodedByteDebugView(Item item)
 {

 \[DebuggerBrowsable(DebuggerBrowsableState.RootHidden)\]
 public byte\[\] Bytes => item.GetEncodedBytes();
 }
}