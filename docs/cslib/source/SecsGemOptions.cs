namespace Secs4Net;

public class SecsGemOptions
{
 public ushort DeviceId { get; set; }

 ///
 /// Configure connection as Active or Passive mode.
 ///
 public bool IsActive { get; set; }

 ///
 /// When  is  the IP address will be treated remote device's IP address,
 /// opposite the connection will bind on this IP address as Passive mode.
 /// Default value is "127.0.0.1".
 ///
 public string IpAddress { get; set; } = "127.0.0.1";

 ///
 /// When  is  the port number will be treated remote device's TCP port number,
 /// opposite the connection will bind on the port number as Passive mode.
 /// Default value is 5000.
 ///
 public int Port { get; set; } = 5000;

 ///
 /// Configure the timeout interval in milliseconds between the primary message sent till to receive the secondary message.
 /// Default value is 45000 milliseconds.
 ///
 public int T3 { get; set; } = 45000;

 ///
 /// Configure the timeout interval in milliseconds between the connection state transition from  to .
 /// Default value is 10000 milliseconds.
 ///
 public int T5 { get; set; } = 10000;

 ///
 /// Configure the timeout interval in milliseconds between the control message sent till to receive the reply message.
 /// Default value is 5000 milliseconds.
 ///
 public int T6 { get; set; } = 5000;

 ///
 /// Configure the timeout interval in milliseconds between the connection state transition from  to .
 /// Default value is 10000 milliseconds.
 ///
 public int T7 { get; set; } = 10000;

 ///
 /// Configure the timeout interval in milliseconds between the chunk received to next chunk during decoding a .
 /// Default value is 5000 milliseconds.
 ///
 public int T8 { get; set; } = 5000;

 ///
 /// Configure the timer interval in milliseconds between each  request.
 /// Default value is 60000.
 ///
 public int LinkTestInterval { get; set; } = 60000;

 ///
 /// Configure a value that specifies the size of the receive buffer of the System.Net.Sockets.Socket.
 /// Default value is 8192 bytes.
 ///
 public int SocketReceiveBufferSize { get; set; } = 8192;

 ///
 /// Configure the initial buffer size in bytes for the  encoding.
 /// Default value is 4096 bytes.
 ///
 public int EncodeBufferInitialSize { get; set; } = 4096;
}