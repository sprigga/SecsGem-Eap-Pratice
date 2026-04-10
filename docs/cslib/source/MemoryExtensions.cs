using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace System;

internal delegate TResult SpanParser(ReadOnlySpan span);

//https://github.com/bbartels/coreclr/blob/master/src/System.Private.CoreLib/shared/System/MemoryExtensions.Split.cs
// https://github.com/dotnet/runtime/pull/295

internal static partial class MemoryExtensions
{
 ///
 /// Returns an enumerator that iterates through a ,
 /// which is split by separator .
 ///
 /// The source span which should be iterated over.
 /// The separator used to separate the .
 /// The  which should be applied with this operation.
 /// Returns an enumerator for the specified sequence.
 public static SpanSplitEnumerator Split(in this ReadOnlySpan span, char separator, StringSplitOptions options = StringSplitOptions.None)
 =\> new(span, separator, options == StringSplitOptions.RemoveEmptyEntries);

 public static bool IsEmpty(this SpanSplitEnumerator source) where T : unmanaged, IEquatable
 =\> !source.MoveNext();

 public static TResult\[\] ToArray(ref this SpanSplitEnumerator source, SpanParser selector, int? size)
 {
 if (size.HasValue)
 {
 var list = new TResult\[size.GetValueOrDefault()\];
 ref var r0 = ref MemoryMarshal.GetReference(list.AsSpan());
 uint i = 0;
 foreach (var span in source)
 {
 Unsafe.Add(ref r0, i++) = selector.Invoke(span);
 if (i == list.Length)
 {
 break;
 }
 }

 return list;
 }
 else
 {
 var list = new List();
 foreach (var span in source)
 {
 list.Add(selector.Invoke(span));
 }

 return list.ToArray();
 }
 }
}

internal ref struct SpanSplitEnumerator where T : unmanaged, IEquatable
{
 private ReadOnlySpan \_sequence;
 private readonly T \_separator;
 private SpanSplitInfo \_spanSplitInfo;

 private bool ShouldRemoveEmptyEntries => \_spanSplitInfo.HasFlag(SpanSplitInfo.RemoveEmptyEntries);
 private bool IsFinished => \_spanSplitInfo.HasFlag(SpanSplitInfo.FinishedEnumeration);

 ///
 /// Gets the element at the current position of the enumerator.
 ///
 public ReadOnlySpan Current { get; private set; }

 ///
 /// Returns the current enumerator.
 ///
 /// Returns the current enumerator.
 public SpanSplitEnumerator GetEnumerator() => this;

 internal SpanSplitEnumerator(ReadOnlySpan span, T separator, bool removeEmptyEntries)
 {
 Current = default;
 \_sequence = span;
 \_separator = separator;
 \_spanSplitInfo = default(SpanSplitInfo) \| (removeEmptyEntries ? SpanSplitInfo.RemoveEmptyEntries : 0);
 }

 ///
 /// Advances the enumerator to the next element in the .
 ///
 /// Returns whether there is another item in the enumerator.
 public bool MoveNext()
 {
 if (IsFinished) { return false; }

 do
 {
 int index = \_sequence.IndexOf(\_separator);
 if (index < 0)
 {
 Current = \_sequence;
 \_spanSplitInfo \|= SpanSplitInfo.FinishedEnumeration;
 return !(ShouldRemoveEmptyEntries && Current.IsEmpty);
 }

 Current = \_sequence\[..index\];
 \_sequence = \_sequence\[(index + 1)..\];
 } while (Current.IsEmpty && ShouldRemoveEmptyEntries);

 return true;
 }

 \[Flags\]
 private enum SpanSplitInfo : byte
 {
 RemoveEmptyEntries = 0x1,
 FinishedEnumeration = 0x2
 }
}