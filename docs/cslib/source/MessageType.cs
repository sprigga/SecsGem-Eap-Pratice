namespace Secs4Net;

public enum MessageType : byte
{
 DataMessage = 0b0000\_0000,
 SelectRequest = 0b0000\_0001,
 SelectResponse = 0b0000\_0010,
 Deselect\_req = 0b0000\_0011,
 Deselect\_rsp = 0b0000\_0100,
 LinkTestRequest = 0b0000\_0101,
 LinkTestResponse = 0b0000\_0110,
 Reject\_req = 0b0000\_0111,
 SeparateRequest = 0b0000\_1001
}