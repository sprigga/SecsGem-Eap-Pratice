# secs4net - C# SECS-II/HSMS-SS/GEM Library Reference

Source: https://github.com/mkjeff/secs4net (MIT License, by mkjeff)

## Overview

secs4net is a .NET implementation of the SECS-II/HSMS-SS/GEM (SEMI Equipment Communications Standard) protocol. It provides:

- **SECS-II message construction** via `SecsMessage` and `Item` classes
- **HSMS-SS communication** via `HsmsConnection` (Active/Passive modes)
- **SML (SECS Message Language) parsing** via `SmlReader`/`SmlWriter`
- **Pipe-based message decoding** via `PipeDecoder` using System.IO.Pipelines

## Directory Structure

```
docs/cslib/
  overview/
    README.md            # This file
    architecture.md      # System architecture and component relationships
    configuration.md     # SecsGemOptions, DI setup, timeouts
  item-system/
    item-overview.md     # Item class hierarchy and factory methods
    item-decode.md       # Binary decode logic (Item.Decode.cs, PipeDecoder.cs)
    item-encode.md       # Binary encode logic (Item.Encode.cs, MessageHeader.cs)
    secs-format.md       # SecsFormat enum and binary wire format
  message-system/
    secs-message.md      # SecsMessage, PrimaryMessageWrapper, SecsException
    secs-gem.md          # SecsGem (ISecsGem) - send/receive orchestration
    message-types.md     # MessageType enum (HSMS control messages)
  sml-parser/
    sml-reader.md        # SmlReader - SML text to SecsMessage
    sml-writer.md        # SmlWriter - SecsMessage to SML text
  hsms-connection/
    hsms-connection.md   # HsmsConnection - TCP socket, control messages, timers
  samples/
    device-worker.md     # Sample DeviceWorkerService implementation
  definitions/
    common.sml           # SML message definitions (all SxFy messages)
    common.json          # JSON message definitions
```

## Quick Reference: Item Factory Methods

```csharp
using static Secs4Net.Item;

// List
L(item1, item2, ...)       // List with items
L()                         // Empty list

// String types
A("text")                   // ASCII string
J("text")                   // JIS8 string

// Binary
B(0x0D, 0x0A)              // Binary bytes

// Unsigned integers
U1(1, 2, 3)                // Unsigned 1-byte
U2(100, 200)               // Unsigned 2-byte
U4(1000)                   // Unsigned 4-byte
U8(10000)                  // Unsigned 8-byte

// Signed integers
I1(-1, -2)                 // Signed 1-byte
I2(-100, -200)             // Signed 2-byte
I4(-1000)                  // Signed 4-byte
I8(-10000)                 // Signed 8-byte

// Floating point
F4(1.5f)                   // 4-byte float
F8(3.14159)                // 8-byte double

// Boolean
Boolean(true, false)       // Boolean array
```

## Key Patterns

### Send a message and await reply
```csharp
var s3f17 = new SecsMessage(3, 17) { Name = "CreateProcessJob", SecsItem = L(...) };
var s3f18 = await secsGem.SendAsync(s3f17);
```

### Handle primary messages
```csharp
await foreach (var e in secsGem.GetPrimaryMessageAsync(cancellationToken))
{
    using var primaryMsg = e.PrimaryMessage;
    using var secondaryMsg = new SecsMessage(primaryMsg.S, (byte)(primaryMsg.F + 1)) { ... };
    await e.TryReplyAsync(secondaryMsg);
}
```

### Parse SML text
```csharp
var msg = SmlReader.ToSecsMessage("S1F13 W");
var sml = msg.ToSml();  // Convert back to SML text
```
