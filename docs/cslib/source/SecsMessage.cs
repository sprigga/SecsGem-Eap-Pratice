namespace Secs4Net;

public sealed class SecsMessage : IDisposable
{
 public override string ToString() => $"'S{S}F{F}' {(ReplyExpected ? "W" : string.Empty)} {Name ?? string.Empty}";

 ///
 /// message stream number
 ///
 public byte S { get; }

 ///
 /// message function number
 ///
 public byte F { get; }

 ///
 /// expect reply message
 ///
 public bool ReplyExpected { get; internal set; }

 public string? Name { get; set; }

 ///
 /// the root item of message
 ///
 public Item? SecsItem { get; set; }

 ///
 /// constructor of SecsMessage
 ///
 /// message stream number
 /// message function number
 /// expect reply message
 public SecsMessage(byte s, byte f, bool replyExpected = true)
 {
 if (s > 0b0111\_1111)
 {
 throw new ArgumentOutOfRangeException(nameof(s), s, Resources.SecsMessageStreamNumberMustLessThan127);
 }

 S = s;
 F = f;
 ReplyExpected = replyExpected;
 }

 public void Dispose()
 {
 SecsItem?.Dispose();
 }
}