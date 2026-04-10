using CommunityToolkit.HighPerformance;
using CommunityToolkit.HighPerformance.Buffers;
using System.Buffers;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using System.Text;

namespace Secs4Net;

public partial class Item
{
 \[MethodImpl(MethodImplOptions.AggressiveInlining)\]
 internal static void DecodeFormatAndLengthByteCount(in ReadOnlySequence sourceBytes, out SecsFormat format, out byte lengthByteCount)
 {
#if NET
 var formatSeqFirstSpan = sourceBytes.FirstSpan;
#else
 var formatSeqFirstSpan = sourceBytes.First.Span;
#endif

#if DEBUG
 byte formatAndLengthByte = formatSeqFirstSpan\[0\];
#else
 byte formatAndLengthByte = formatSeqFirstSpan.DangerousGetReference();
#endif
 format = (SecsFormat)(formatAndLengthByte >> 2);
 lengthByteCount = (byte)(formatAndLengthByte & 0b00000011);
 }

 \[MethodImpl(MethodImplOptions.AggressiveInlining)\]
 \[SkipLocalsInit\]
 internal static int DecodeDataLength(in ReadOnlySequence sourceBytes)
 {
 var dataLength = 0;
 var lengthBytes = dataLength.AsBytes();
 sourceBytes.CopyTo(lengthBytes);
 lengthBytes\[..(int)sourceBytes.Length\].Reverse();
 return dataLength;
 }

 \[MethodImpl(MethodImplOptions.NoInlining)\]
 \[SkipLocalsInit\]
 public static Item DecodeFromFullBuffer(ref ReadOnlySequence bytes)
 {
 var formatSeq = bytes.Slice(0, 1);
 DecodeFormatAndLengthByteCount(formatSeq, out var format, out var lengthByteCount);

 var dataLengthSeq = bytes.Slice(formatSeq.End, lengthByteCount);
 var dataLength = DecodeDataLength(dataLengthSeq);
 bytes = bytes.Slice(dataLengthSeq.End);

 if (format == SecsFormat.List)
 {
 if (dataLength == 0)
 {
 return L();
 }

 var items = new Item\[dataLength\];
 foreach (ref var subItem in items.AsSpan())
 {
 subItem = DecodeFromFullBuffer(ref bytes);
 }

 return L(items);
 }

 var dataItemBytes = bytes.Slice(0, dataLength);
 var item = DecodeDataItem(format, dataItemBytes);
 bytes = bytes.Slice(dataItemBytes.End);
 return item;
 }

 internal static Item DecodeDataItem(SecsFormat format, in ReadOnlySequence bytes)
 {
 var length = (int)bytes.Length;
 return (format, length) switch
 {
 (SecsFormat.ASCII, 0) => A(),
 (SecsFormat.ASCII, >= 256) => A(ASCIIEncoding.GetString(bytes)),
 (SecsFormat.ASCII, \_) => A(DecodePooledString(length, bytes, ASCIIEncoding)),

 (SecsFormat.JIS8, 0) => J(),
 (SecsFormat.JIS8, >= 256) => J(JIS8Encoding.GetString(bytes)),
 (SecsFormat.JIS8, \_) => J(DecodePooledString(length, bytes, JIS8Encoding)),

 (SecsFormat.Binary, 0) => B(),
 (SecsFormat.Binary, >= 1024) => B(DecodeMemoryOwner(length, bytes)),
 (SecsFormat.Binary, \_) => B(DecodeMemory(length, bytes)),

 (SecsFormat.Boolean, 0) => Boolean(),
 (SecsFormat.Boolean, >= 1024) => Boolean(DecodeMemoryOwner(length, bytes)),
 (SecsFormat.Boolean, \_) => Boolean(DecodeMemory(length, bytes)),

 (SecsFormat.I8, 0) => I8(),
 (SecsFormat.I8, >= 1024) => I8(DecodeMemoryOwner(length, bytes)),
 (SecsFormat.I8, \_) => I8(DecodeMemory(length, bytes)),

 (SecsFormat.I1, 0) => I1(),
 (SecsFormat.I1, >= 1024) => I1(DecodeMemoryOwner(length, bytes)),
 (SecsFormat.I1, \_) => I1(DecodeMemory(length, bytes)),

 (SecsFormat.I2, 0) => I2(),
 (SecsFormat.I2, >= 1024) => I2(DecodeMemoryOwner(length, bytes)),
 (SecsFormat.I2, \_) => I2(DecodeMemory(length, bytes)),

 (SecsFormat.I4, 0) => I4(),
 (SecsFormat.I4, >= 1024) => I4(DecodeMemoryOwner(length, bytes)),
 (SecsFormat.I4, \_) => I4(DecodeMemory(length, bytes)),

 (SecsFormat.F8, 0) => F8(),
 (SecsFormat.F8, >= 1024) => F8(DecodeMemoryOwner(length, bytes)),
 (SecsFormat.F8, \_) => F8(DecodeMemory(length, bytes)),

 (SecsFormat.F4, 0) => F4(),
 (SecsFormat.F4, >= 1024) => F4(DecodeMemoryOwner(length, bytes)),
 (SecsFormat.F4, \_) => F4(DecodeMemory(length, bytes)),

 (SecsFormat.U8, 0) => U8(),
 (SecsFormat.U8, >= 1024) => U8(DecodeMemoryOwner(length, bytes)),
 (SecsFormat.U8, \_) => U8(DecodeMemory(length, bytes)),

 (SecsFormat.U1, 0) => U1(),
 (SecsFormat.U1, >= 1024) => U1(DecodeMemoryOwner(length, bytes)),
 (SecsFormat.U1, \_) => U1(DecodeMemory(length, bytes)),

 (SecsFormat.U2, 0) => U2(),
 (SecsFormat.U2, >= 1024) => U2(DecodeMemoryOwner(length, bytes)),
 (SecsFormat.U2, \_) => U2(DecodeMemory(length, bytes)),

 (SecsFormat.U4, 0) => U4(),
 (SecsFormat.U4, >= 1024) => U4(DecodeMemoryOwner(length, bytes)),
 (SecsFormat.U4, \_) => U4(DecodeMemory(length, bytes)),
 \_ => ThrowHelper(),
 };

 \[SkipLocalsInit\]
 static string DecodePooledString(int length, in ReadOnlySequence bytes, Encoding encoding)
 {
 using var spanOwner = SpanOwner.Allocate(length);
 var span = spanOwner.Span;
 bytes.CopyTo(span);
 return StringPool.Shared.GetOrAdd(span, encoding);
 }

 \[SkipLocalsInit\]
 static unsafe Memory DecodeMemory(int length, in ReadOnlySequence bytes) where T : unmanaged, IEquatable
 {
 var memory = new T\[length / sizeof(T)\];
 var span = memory.AsSpan();
 bytes.CopyTo(span.AsBytes());
 ReverseEndiannessHelper.Reverse(span);
 return memory;
 }

 \[SkipLocalsInit\]
 static unsafe IMemoryOwner DecodeMemoryOwner(int length, in ReadOnlySequence bytes) where T : unmanaged, IEquatable
 {
 var owner = MemoryOwner.Allocate(length / sizeof(T));
 var span = owner.Span;
 bytes.CopyTo(span.AsBytes());
 ReverseEndiannessHelper.Reverse(span);
 return owner;
 }

 \[DoesNotReturn\]
 static Item ThrowHelper() => throw new ArgumentOutOfRangeException();
 }
}