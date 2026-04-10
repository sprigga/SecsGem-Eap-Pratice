# SecsFormat Enum

## Definition

```csharp
public enum SecsFormat
{
    List    = 0b_0000_00,  // 0x00
    Binary  = 0b_0010_00,  // 0x20
    Boolean = 0b_0010_01,  // 0x21
    ASCII   = 0b_0100_00,  // 0x40
    JIS8    = 0b_0100_01,  // 0x41
    I8      = 0b_0110_00,  // 0x60
    I1      = 0b_0110_01,  // 0x61
    I2      = 0b_0110_10,  // 0x62
    I4      = 0b_0111_00,  // 0x64
    F8      = 0b_1000_00,  // 0x80
    F4      = 0b_1001_00,  // 0x90
    U8      = 0b_1010_00,  // 0xA0
    U1      = 0b_1010_01,  // 0xA1
    U2      = 0b_1010_10,  // 0xA2
    U4      = 0b_1011_00,  // 0xB0
}
```

## Wire Format Byte Structure

The first byte of each Item on the wire:

```
Bit 7-2: Format code (SecsFormat value)
Bit 1-0: Length byte count (0-3, but 0 means something else)

┌───┬───┬───┬───┬───┬───┬───┬───┐
│ F5│ F4│ F3│ F2│ F1│ F0│ L1│ L0│
└───┴───┴───┴───┴───┴───┴───┴───┘
  ├──────────────┤   ├──────────┤
  Format Code        Length Bytes
```

## Format Code Reference

| Format Code | Bits | Format | C# Type | Size (bytes) |
|-------------|------|--------|---------|-------------|
| 0x00 | 000000 | List | - | Item count (not byte length) |
| 0x20 | 100000 | Binary | byte | 1 per element |
| 0x21 | 100001 | Boolean | bool | 1 per element |
| 0x40 | 010000 | ASCII | char (ASCII) | 1 per char |
| 0x41 | 010001 | JIS8 | char (JIS8) | 1-2 per char |
| 0x60 | 110000 | I8 | long | 8 per element |
| 0x61 | 110001 | I1 | sbyte | 1 per element |
| 0x62 | 110010 | I2 | short | 2 per element |
| 0x64 | 111100 | I4 | int | 4 per element |
| 0x80 | 1000000 | F8 | double | 8 per element |
| 0x90 | 10010000 | F4 | float | 4 per element |
| 0xA0 | 10100000 | U8 | ulong | 8 per element |
| 0xA1 | 10100001 | U1 | byte | 1 per element |
| 0xA2 | 10100010 | U2 | ushort | 2 per element |
| 0xB0 | 10110000 | U4 | uint | 4 per element |

## Length Field Encoding

The 2-bit `L` field determines how many bytes follow for the length:

| L Value | Length Bytes | Max Length |
|---------|-------------|------------|
| 1 | 1 byte | 255 |
| 2 | 2 bytes | 65,535 |
| 3 | 3 bytes | 16,777,215 |

Length bytes are in **big-endian** order (most significant byte first).

For List items, the length represents the **number of child items**, not bytes.
For all other items, the length represents the **number of bytes** of data.

## SML Format Names (via SmlWriter)

| SecsFormat | SML Name |
|------------|----------|
| List | `L` |
| Binary | `B` |
| Boolean | `Boolean` |
| ASCII | `A` |
| JIS8 | `J` |
| I8 | `I8` |
| I1 | `I1` |
| I2 | `I2` |
| I4 | `I4` |
| F8 | `F8` |
| F4 | `F4` |
| U8 | `U8` |
| U1 | `U1` |
| U2 | `U2` |
| U4 | `U4` |
