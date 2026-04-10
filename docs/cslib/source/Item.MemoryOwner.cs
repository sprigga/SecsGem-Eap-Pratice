using System.Buffers;

namespace Secs4Net;

partial class Item
{
 private sealed class MemoryOwnerItem : MemoryItem where T : unmanaged, IEquatable
 {
 private readonly IMemoryOwner \_owner;

 internal MemoryOwnerItem(SecsFormat format, IMemoryOwner memoryOwner)
 : base(format, memoryOwner.Memory)
 =\> \_owner = memoryOwner;

 public override void Dispose()
 =\> \_owner.Dispose();
 }
}