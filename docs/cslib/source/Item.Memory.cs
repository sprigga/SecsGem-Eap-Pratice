using CommunityToolkit.HighPerformance;
using System.Buffers;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;

namespace Secs4Net;

public partial class Item
{
 \[DebuggerTypeProxy(typeof(MemoryItem<>.ItemDebugView))\]
 \[SkipLocalsInit\]
 private class MemoryItem : Item where T : unmanaged, IEquatable
 {
 private readonly Memory \_value;

 internal MemoryItem(SecsFormat format, Memory value)
 : base(format)
 =\> \_value = value;

 public sealed override int Count => \_value.Length;

 public sealed override ref TResult FirstValue()
 {
 var span = \_value.Span;
 if (span.Length \* Unsafe.SizeOf() < Unsafe.SizeOf())
 {
 ThrowHelper();
 }

 return ref Unsafe.As(ref MemoryMarshal.GetReference(span));

 \[DoesNotReturn\]
 static void ThrowHelper() => throw new IndexOutOfRangeException($"The item is empty or data length less than sizeof({typeof(T).Name})");
 }

 public sealed override TResult FirstValueOrDefault(TResult defaultValue = default)
 {
 var span = \_value.Span;
 if (span.Length \* Unsafe.SizeOf() < Unsafe.SizeOf())
 {
 return defaultValue;
 }

 return Unsafe.As(ref MemoryMarshal.GetReference(span));
 }

 public sealed override Memory GetMemory()
 =\> \_value.Cast();

 public sealed override unsafe void EncodeTo(IBufferWriter buffer)
 {
 var value = \_value;
 if (value.IsEmpty)
 {
 EncodeEmptyItem(Format, buffer);
 return;
 }

 var valueByteSpan = MemoryMarshal.AsBytes(value.Span);
 var byteLength = valueByteSpan.Length;

 EncodeItemHeader(Format, byteLength, buffer);

 var bufferByteSpan = buffer.GetSpan(byteLength)\[..byteLength\];
 valueByteSpan.CopyTo(bufferByteSpan);
 ReverseEndiannessHelper.Reverse(Cast(bufferByteSpan));
 buffer.Advance(byteLength);

#if NET
 \[MethodImpl(MethodImplOptions.AggressiveInlining)\]
 static Span Cast(Span bytes)
 =\> MemoryMarshal.CreateSpan(ref Unsafe.As(ref MemoryMarshal.GetReference(bytes)), bytes.Length / sizeof(T));
#else
 \[MethodImpl(MethodImplOptions.AggressiveInlining)\]
 static Span Cast(Span bytes)
 =\> new(Unsafe.AsPointer(ref MemoryMarshal.GetReference(bytes)), bytes.Length / sizeof(T));
#endif
 }

 private protected sealed override bool IsEquals(Item other)
 =\> Format == other.Format && \_value.Span.SequenceEqual(Unsafe.As>(other).\_value.Span);

 private sealed class ItemDebugView(MemoryItem item)
 {
 public Span Value => item.\_value.Span;
 public EncodedByteDebugView EncodedBytes { get; } = new EncodedByteDebugView(item);
 }
 }
}