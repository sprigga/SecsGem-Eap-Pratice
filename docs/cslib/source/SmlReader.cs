using CommunityToolkit.HighPerformance;
using System;
using System.Buffers;
using System.Collections.Generic;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.IO;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using static Secs4Net.Item;

namespace Secs4Net.Sml;

public static class SmlReader
{
 public static async IAsyncEnumerable ToSecsMessages(this TextReader reader)
 {
 var stack = new Stack>();
 while (reader.Peek() != -1)
 {
 yield return await reader.ToSecsMessageAsync(stack).ConfigureAwait(false);
 stack.Clear();
 }
 }

 public static SecsMessage ToSecsMessage(this string str)
 {
 using var sr = new StringReader(str);
 return sr.ToSecsMessage();
 }

 public static Task ToSecsMessageAsync(this TextReader sr)
 {
 return sr.ToSecsMessageAsync(new Stack>());
 }

 private static async Task ToSecsMessageAsync(this TextReader sr, Stack\> stack)
 {
 var line = await sr.ReadLineAsync().ConfigureAwait(false);
#if NET
 var (name, s, f, replyExpected) = ParseFirstLine(line);
#else
 var (name, s, f, replyExpected) = ParseFirstLine(line.AsSpan());
#endif

 Item? rootItem = null;

#if NET
 while ((line = await sr.ReadLineAsync().ConfigureAwait(false)) != null && ParseItem(line, stack, ref rootItem)) { }
#else
 while ((line = await sr.ReadLineAsync().ConfigureAwait(false)) != null && ParseItem(line.AsSpan(), stack, ref rootItem)) { }
#endif

 return new SecsMessage(s, f, replyExpected)
 {
 Name = name,
 SecsItem = rootItem,
 };

 static (string name, byte s, byte f, bool replyExpected) ParseFirstLine(ReadOnlySpan line)
 {
 // Parse First Line
 int i = line.IndexOf(':');

 var name = i > 0 ? line\[..i\].ToString() : string.Empty;
 line = line\[name.Length..\];
#if NET
 i = line.IndexOf("'S", StringComparison.Ordinal) + 2;
#else
 i = line.IndexOf("'S".AsSpan(), StringComparison.Ordinal) + 2;
#endif

 int j = line.IndexOf('F');

#if NET
 var s = byte.Parse(line\[i..j\], provider: CultureInfo.InvariantCulture);
#else
 var s = byte.Parse(line\[i..j\].ToString(), CultureInfo.InvariantCulture);
#endif

 line = line\[(j + 1)..\];
 i = line.IndexOf('\\'');

#if NET
 var f = byte.Parse(line\[0..i\], provider: CultureInfo.InvariantCulture);
#else
 var f = byte.Parse(line\[0..i\].ToString(), CultureInfo.InvariantCulture);
#endif

 var replyExpected = line\[i..\].IndexOf('W') != -1;
 return (name, s, f, replyExpected);
 }
 }

 public static SecsMessage ToSecsMessage(this TextReader sr)
 {
#if NET
 ReadOnlySpan line = sr.ReadLine();
#else
 ReadOnlySpan line = sr.ReadLine().AsSpan();
#endif
 // Parse First Line
 int i = line.IndexOf(':');

 var name = i > 0 ? line\[..i\].ToString() : string.Empty;

 line = line\[name.Length..\];

#if NET
 i = line.IndexOf("'S", StringComparison.Ordinal) + 2;
#else
 i = line.IndexOf("'S".AsSpan(), StringComparison.Ordinal) + 2;
#endif

 int j = line.IndexOf('F');

#if NET
 var s = byte.Parse(line\[i..j\], provider: CultureInfo.InvariantCulture);
#else
 var s = byte.Parse(line\[i..j\].ToString(), CultureInfo.InvariantCulture);
#endif

 line = line\[(j + 1)..\];
 i = line.IndexOf('\\'');

#if NET
 var f = byte.Parse(line\[0..i\], provider: CultureInfo.InvariantCulture);
#else
 var f = byte.Parse(line\[0..i\].ToString(), CultureInfo.InvariantCulture);
#endif

 var replyExpected = line\[i..\].IndexOf('W') != -1;

 Item? rootItem = null;
 var stack = new Stack>();

#if NET
 while ((line = sr.ReadLine()) != null && ParseItem(line, stack, ref rootItem)) { }
#else
 while ((line = sr.ReadLine().AsSpan()) != null && ParseItem(line, stack, ref rootItem)) { }
#endif

 return new SecsMessage(s, f, replyExpected)
 {
 Name = name,
 SecsItem = rootItem,
 };
 }

 private static bool ParseItem(ReadOnlySpan line, Stack\> stack, ref Item? rootSecsItem)
 {
 line = line.TrimStart();

 if (line.DangerousGetReference() is '.')
 {
 return false;
 }

 if (line.DangerousGetReference() is '>')
 {
 var itemList = stack.Pop();
 var item = itemList.Count > 0 ? L(itemList) : L();
 if (stack.Count > 0)
 {
 stack.Peek().Add(item);
 }
 else
 {
 rootSecsItem = item;
 }

 return true;
 }

 // (size ?? 0));
 }
 else
 {
 int indexItemR = line.LastIndexOf('>');
 Debug.Assert(indexItemR != -1);

 var valueStr = line.Slice(indexSizeR + 1, indexItemR - indexSizeR - 1);
 var item = Create(ParseFormat(format), valueStr, size);
 if (stack.Count > 0)
 {
 stack.Peek().Add(item);
 }
 else
 {
 rootSecsItem = item;
 }
 }

 return true;
 }

 private static byte HexByteParser(ReadOnlySpan str)
#if NET
 =\> str.StartsWith("0x", StringComparison.OrdinalIgnoreCase)
 ? byte.Parse(str\[2..\], NumberStyles.HexNumber, provider: CultureInfo.InvariantCulture)
 : byte.Parse(str, provider: CultureInfo.InvariantCulture);
#else
 =\> str.StartsWith("0x".AsSpan(), StringComparison.OrdinalIgnoreCase)
 ? byte.Parse(str\[2..\].ToString(), NumberStyles.HexNumber, CultureInfo.InvariantCulture)
 : byte.Parse(str.ToString(), CultureInfo.InvariantCulture);
#endif

 private static readonly (Func, Func, SpanParser) BinaryParser = (B, B, HexByteParser);
#if NET
 private static readonly (Func, Func, SpanParser) I1Parser = (I1, I1, static span => sbyte.Parse(span, provider: CultureInfo.InvariantCulture));
 private static readonly (Func, Func, SpanParser) I2Parser = (I2, I2, static span => short.Parse(span, provider: CultureInfo.InvariantCulture));
 private static readonly (Func, Func, SpanParser) I4Parser = (I4, I4, static span => int.Parse(span, provider: CultureInfo.InvariantCulture));
 private static readonly (Func, Func, SpanParser) I8Parser = (I8, I8, static span => long.Parse(span, provider: CultureInfo.InvariantCulture));
 private static readonly (Func, Func, SpanParser) U1Parser = (U1, U1, static span => byte.Parse(span, provider: CultureInfo.InvariantCulture));
 private static readonly (Func, Func, SpanParser) U2Parser = (U2, U2, static span => ushort.Parse(span, provider: CultureInfo.InvariantCulture));
 private static readonly (Func, Func, SpanParser) U4Parser = (U4, U4, static span => uint.Parse(span, provider: CultureInfo.InvariantCulture));
 private static readonly (Func, Func, SpanParser) U8Parser = (U8, U8, static span => ulong.Parse(span, provider: CultureInfo.InvariantCulture));
 private static readonly (Func, Func, SpanParser) F4Parser = (F4, F4, static span => float.Parse(span, provider: CultureInfo.InvariantCulture));
 private static readonly (Func, Func, SpanParser) F8Parser = (F8, F8, static span => double.Parse(span, provider: CultureInfo.InvariantCulture));
 private static readonly (Func, Func, SpanParser) BoolParser = (Boolean, Boolean, bool.Parse);
#else
 private static readonly (Func, Func, SpanParser) I1Parser = (I1, I1, static span => sbyte.Parse(span.ToString(), CultureInfo.InvariantCulture));
 private static readonly (Func, Func, SpanParser) I2Parser = (I2, I2, static span => short.Parse(span.ToString(), CultureInfo.InvariantCulture));
 private static readonly (Func, Func, SpanParser) I4Parser = (I4, I4, static span => int.Parse(span.ToString(), CultureInfo.InvariantCulture));
 private static readonly (Func, Func, SpanParser) I8Parser = (I8, I8, static span => long.Parse(span.ToString(), CultureInfo.InvariantCulture));
 private static readonly (Func, Func, SpanParser) U1Parser = (U1, U1, static span => byte.Parse(span.ToString(), CultureInfo.InvariantCulture));
 private static readonly (Func, Func, SpanParser) U2Parser = (U2, U2, static span => ushort.Parse(span.ToString(), CultureInfo.InvariantCulture));
 private static readonly (Func, Func, SpanParser) U4Parser = (U4, U4, static span => uint.Parse(span.ToString(), CultureInfo.InvariantCulture));
 private static readonly (Func, Func, SpanParser) U8Parser = (U8, U8, static span => ulong.Parse(span.ToString(), CultureInfo.InvariantCulture));
 private static readonly (Func, Func, SpanParser) F4Parser = (F4, F4, static span => float.Parse(span.ToString(), CultureInfo.InvariantCulture));
 private static readonly (Func, Func, SpanParser) F8Parser = (F8, F8, static span => double.Parse(span.ToString(), CultureInfo.InvariantCulture));
 private static readonly (Func, Func, SpanParser) BoolParser = (Boolean, Boolean, static span => bool.Parse(span.ToString()));
#endif
 private static readonly (Func, Func) AParser = (A, A);
 private static readonly (Func, Func) JParser = (J, J);

 private static readonly char\[\] trimElement = \[' ', '\\'', '"'\];

 \[MethodImpl(MethodImplOptions.AggressiveInlining)\]
 private static SecsFormat ParseFormat(ReadOnlySpan format)
 {
 return format.ToString() switch
 {
 "A" => SecsFormat.ASCII,
 "JIS8" or "J" => SecsFormat.JIS8,
 "Bool" or "Boolean" => SecsFormat.Boolean,
 "Binary" or "B" => SecsFormat.Binary,
 "I1" => SecsFormat.I1,
 "I2" => SecsFormat.I2,
 "I4" => SecsFormat.I4,
 "I8" => SecsFormat.I8,
 "U1" => SecsFormat.U1,
 "U2" => SecsFormat.U2,
 "U4" => SecsFormat.U4,
 "U8" => SecsFormat.U8,
 "F4" => SecsFormat.F4,
 "F8" => SecsFormat.F8,
 "L" => SecsFormat.List,
 \_ => ThrowHelper(format),
 };

#if NET
 \[DoesNotReturn\]
 static SecsFormat ThrowHelper(ReadOnlySpan format) => throw new SecsException($"Unknown SML format: {format}");
#else
 \[DoesNotReturn\]
 static SecsFormat ThrowHelper(ReadOnlySpan format) => throw new SecsException($"Unknown SML format: " + format.ToString());
#endif
 }

 \[MethodImpl(MethodImplOptions.AggressiveInlining)\]
 private static Item Create(this SecsFormat format, ReadOnlySpan smlValue, int? size = null)
 {
 return format switch
 {
 SecsFormat.ASCII => ParseStringItem(smlValue, AParser),
 SecsFormat.JIS8 => ParseStringItem(smlValue, JParser),
 SecsFormat.Boolean => ParseArrayItem(smlValue, BoolParser, size),
 SecsFormat.Binary => ParseArrayItem(smlValue, BinaryParser, size),
 SecsFormat.I1 => ParseArrayItem(smlValue, I1Parser, size),
 SecsFormat.I2 => ParseArrayItem(smlValue, I2Parser, size),
 SecsFormat.I4 => ParseArrayItem(smlValue, I4Parser, size),
 SecsFormat.I8 => ParseArrayItem(smlValue, I8Parser, size),
 SecsFormat.U1 => ParseArrayItem(smlValue, U1Parser, size),
 SecsFormat.U2 => ParseArrayItem(smlValue, U2Parser, size),
 SecsFormat.U4 => ParseArrayItem(smlValue, U4Parser, size),
 SecsFormat.U8 => ParseArrayItem(smlValue, U8Parser, size),
 SecsFormat.F4 => ParseArrayItem(smlValue, F4Parser, size),
 SecsFormat.F8 => ParseArrayItem(smlValue, F8Parser, size),
 SecsFormat.List => ThrowHelper("Please use Item.L(...) to create list item."),
 \_ => ThrowHelper("Unknown SML format: " + format),
 };

#if NET8\_0
 //static Item ParseMemoryItem(ReadOnlySpan str, (Func emptyCreator, Func creator) parser, int? size)
 // where T : unmanaged

 // , ISpanParsable
 //{
 // var s = SearchValues.Create(" ");
 // str.IndexOf()
 // var range = new Range\[09\];
 // str.Split(range, ' ');
 // var valueStrs = str.Split(' ', StringSplitOptions.RemoveEmptyEntries);
 // return valueStrs.IsEmpty()
 // ? parser.emptyCreator()
 // : parser.creator(valueStrs.ToArray(parser.converter, size));
 //}
#endif

 static Item ParseArrayItem(ReadOnlySpan str, (Func emptyCreator, Func creator, SpanParser converter) parser, int? size) where T : unmanaged
 {
 var valueStrs = str.Split(' ', StringSplitOptions.RemoveEmptyEntries);
 return valueStrs.IsEmpty()
 ? parser.emptyCreator()
 : parser.creator(valueStrs.ToArray(parser.converter, size));
 }

 static Item ParseStringItem(ReadOnlySpan str, (Func emptyCreator, Func creator) parser)
 {
 str = str.TrimStart(trimElement).TrimEnd(trimElement);
 return str.IsEmpty
 ? parser.emptyCreator()
 : parser.creator(str.ToString());
 }

 \[DoesNotReturn\]
 static Item ThrowHelper(string message) => throw new SecsException(message);
 }

 public static Item Create(this SecsFormat format, string smlValue)
 =\> Create(format, smlValue.AsSpan());
}