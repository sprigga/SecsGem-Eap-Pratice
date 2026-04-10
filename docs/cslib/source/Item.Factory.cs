using System.Buffers;
using System.Runtime.CompilerServices;
using static System.Runtime.CompilerServices.MethodImplOptions;

namespace Secs4Net;

partial class Item
{
 public static Item L(IEnumerable items) => L(items.ToArray());
 public static Item L(params Item\[\] items) => items.Length > 0 ? new ListItem(items) : EmptyL;

 public static Item A(string? value) => string.IsNullOrEmpty(value) ? EmptyA : new StringItem(SecsFormat.ASCII, value);
 public static Item J(string? value) => string.IsNullOrEmpty(value) ? EmptyJ : new StringItem(SecsFormat.JIS8, value);

 \[MethodImpl(AggressiveInlining)\] public static Item B(params byte\[\] value) => B(value.AsMemory());
 \[MethodImpl(AggressiveInlining)\] public static Item B(IEnumerable value) => B(value.ToArray());
 \[MethodImpl(AggressiveInlining)\] public static Item B(Memory value) => new MemoryItem(SecsFormat.Binary, value);
 \[MethodImpl(AggressiveInlining)\] public static Item B(IMemoryOwner valueOwner) => new MemoryOwnerItem(SecsFormat.Binary, valueOwner);

 \[MethodImpl(AggressiveInlining)\] public static Item U1(params byte\[\] value) => U1(value.AsMemory());
 \[MethodImpl(AggressiveInlining)\] public static Item U1(IEnumerable value) => U1(value.ToArray());
 \[MethodImpl(AggressiveInlining)\] public static Item U1(Memory value) => new MemoryItem(SecsFormat.U1, value);
 \[MethodImpl(AggressiveInlining)\] public static Item U1(IMemoryOwner valueOwner) => new MemoryOwnerItem(SecsFormat.U1, valueOwner);

 \[MethodImpl(AggressiveInlining)\] public static Item U2(params ushort\[\] value) => U2(value.AsMemory());
 \[MethodImpl(AggressiveInlining)\] public static Item U2(IEnumerable value) => U2(value.ToArray());
 \[MethodImpl(AggressiveInlining)\] public static Item U2(Memory value) => new MemoryItem(SecsFormat.U2, value);
 \[MethodImpl(AggressiveInlining)\] public static Item U2(IMemoryOwner valueOwner) => new MemoryOwnerItem(SecsFormat.U2, valueOwner);

 \[MethodImpl(AggressiveInlining)\] public static Item U4(params uint\[\] value) => U4(value.AsMemory());
 \[MethodImpl(AggressiveInlining)\] public static Item U4(IEnumerable value) => U4(value.ToArray());
 \[MethodImpl(AggressiveInlining)\] public static Item U4(Memory value) => new MemoryItem(SecsFormat.U4, value);
 \[MethodImpl(AggressiveInlining)\] public static Item U4(IMemoryOwner valueOwner) => new MemoryOwnerItem(SecsFormat.U4, valueOwner);

 \[MethodImpl(AggressiveInlining)\] public static Item U8(params ulong\[\] value) => U8(value.AsMemory());
 \[MethodImpl(AggressiveInlining)\] public static Item U8(IEnumerable value) => U8(value.ToArray());
 \[MethodImpl(AggressiveInlining)\] public static Item U8(Memory value) => new MemoryItem(SecsFormat.U8, value);
 \[MethodImpl(AggressiveInlining)\] public static Item U8(IMemoryOwner valueOwner) => new MemoryOwnerItem(SecsFormat.U8, valueOwner);

 \[MethodImpl(AggressiveInlining)\] public static Item I1(params sbyte\[\] value) => I1(value.AsMemory());
 \[MethodImpl(AggressiveInlining)\] public static Item I1(IEnumerable value) => I1(value.ToArray());
 \[MethodImpl(AggressiveInlining)\] public static Item I1(Memory value) => new MemoryItem(SecsFormat.I1, value);
 \[MethodImpl(AggressiveInlining)\] public static Item I1(IMemoryOwner valueOwner) => new MemoryOwnerItem(SecsFormat.I1, valueOwner);

 \[MethodImpl(AggressiveInlining)\] public static Item I2(params short\[\] value) => I2(value.AsMemory());
 \[MethodImpl(AggressiveInlining)\] public static Item I2(IEnumerable value) => I2(value.ToArray());
 \[MethodImpl(AggressiveInlining)\] public static Item I2(Memory value) => new MemoryItem(SecsFormat.I2, value);
 \[MethodImpl(AggressiveInlining)\] public static Item I2(IMemoryOwner valueOwner) => new MemoryOwnerItem(SecsFormat.I2, valueOwner);

 \[MethodImpl(AggressiveInlining)\] public static Item I4(params int\[\] value) => I4(value.AsMemory());
 \[MethodImpl(AggressiveInlining)\] public static Item I4(IEnumerable value) => I4(value.ToArray());
 \[MethodImpl(AggressiveInlining)\] public static Item I4(Memory value) => new MemoryItem(SecsFormat.I4, value);
 \[MethodImpl(AggressiveInlining)\] public static Item I4(IMemoryOwner valueOwner) => new MemoryOwnerItem(SecsFormat.I4, valueOwner);

 \[MethodImpl(AggressiveInlining)\] public static Item I8(params long\[\] value) => I8(value.AsMemory());
 \[MethodImpl(AggressiveInlining)\] public static Item I8(IEnumerable value) => I8(value.ToArray());
 \[MethodImpl(AggressiveInlining)\] public static Item I8(Memory value) => new MemoryItem(SecsFormat.I8, value);
 \[MethodImpl(AggressiveInlining)\] public static Item I8(IMemoryOwner valueOwner) => new MemoryOwnerItem(SecsFormat.I8, valueOwner);

 \[MethodImpl(AggressiveInlining)\] public static Item F4(params float\[\] value) => F4(value.AsMemory());
 \[MethodImpl(AggressiveInlining)\] public static Item F4(IEnumerable value) => F4(value.ToArray());
 \[MethodImpl(AggressiveInlining)\] public static Item F4(Memory value) => new MemoryItem(SecsFormat.F4, value);
 \[MethodImpl(AggressiveInlining)\] public static Item F4(IMemoryOwner valueOwner) => new MemoryOwnerItem(SecsFormat.F4, valueOwner);

 \[MethodImpl(AggressiveInlining)\] public static Item F8(params double\[\] value) => F8(value.AsMemory());
 \[MethodImpl(AggressiveInlining)\] public static Item F8(IEnumerable value) => F8(value.ToArray());
 \[MethodImpl(AggressiveInlining)\] public static Item F8(Memory value) => new MemoryItem(SecsFormat.F8, value);
 \[MethodImpl(AggressiveInlining)\] public static Item F8(IMemoryOwner valueOwner) => new MemoryOwnerItem(SecsFormat.F8, valueOwner);

 \[MethodImpl(AggressiveInlining)\] public static Item Boolean(params bool\[\] value) => Boolean(value.AsMemory());
 \[MethodImpl(AggressiveInlining)\] public static Item Boolean(IEnumerable value) => Boolean(value.ToArray());
 \[MethodImpl(AggressiveInlining)\] public static Item Boolean(Memory value) => new MemoryItem(SecsFormat.Boolean, value);
 \[MethodImpl(AggressiveInlining)\] public static Item Boolean(IMemoryOwner valueOwner) => new MemoryOwnerItem(SecsFormat.Boolean, valueOwner);

 \[MethodImpl(AggressiveInlining)\] public static Item L() => EmptyL;
 \[MethodImpl(AggressiveInlining)\] public static Item A() => EmptyA;
 \[MethodImpl(AggressiveInlining)\] public static Item J() => EmptyJ;
 \[MethodImpl(AggressiveInlining)\] public static Item B() => EmptyBinary;
 \[MethodImpl(AggressiveInlining)\] public static Item U1() => EmptyU1;
 \[MethodImpl(AggressiveInlining)\] public static Item U2() => EmptyU2;
 \[MethodImpl(AggressiveInlining)\] public static Item U4() => EmptyU4;
 \[MethodImpl(AggressiveInlining)\] public static Item U8() => EmptyU8;
 \[MethodImpl(AggressiveInlining)\] public static Item I1() => EmptyI1;
 \[MethodImpl(AggressiveInlining)\] public static Item I2() => EmptyI2;
 \[MethodImpl(AggressiveInlining)\] public static Item I4() => EmptyI4;
 \[MethodImpl(AggressiveInlining)\] public static Item I8() => EmptyI8;
 \[MethodImpl(AggressiveInlining)\] public static Item F4() => EmptyF4;
 \[MethodImpl(AggressiveInlining)\] public static Item F8() => EmptyF8;
 \[MethodImpl(AggressiveInlining)\] public static Item Boolean() => EmptyBoolean;

 private static readonly Item EmptyL = new ListItem(\[\]);
 private static readonly Item EmptyA = new StringItem(SecsFormat.ASCII, string.Empty);
 private static readonly Item EmptyJ = new StringItem(SecsFormat.JIS8, string.Empty);
 private static readonly Item EmptyBoolean = Boolean(Memory.Empty);
 private static readonly Item EmptyBinary = B(Memory.Empty);
 private static readonly Item EmptyU1 = U1(Memory.Empty);
 private static readonly Item EmptyU2 = U2(Memory.Empty);
 private static readonly Item EmptyU4 = U4(Memory.Empty);
 private static readonly Item EmptyU8 = U8(Memory.Empty);
 private static readonly Item EmptyI1 = I1(Memory.Empty);
 private static readonly Item EmptyI2 = I2(Memory.Empty);
 private static readonly Item EmptyI4 = I4(Memory.Empty);
 private static readonly Item EmptyI8 = I8(Memory.Empty);
 private static readonly Item EmptyF4 = F4(Memory.Empty);
 private static readonly Item EmptyF8 = F8(Memory.Empty);
}