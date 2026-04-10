using System.Net;

namespace Secs4Net;

public interface ISecsConnection
{
 public event EventHandler? ConnectionChanged;

 ///
 /// Connection state
 ///
 ConnectionState State { get; }

 ///
 /// Is Active or Passive mode
 ///
 bool IsActive { get; }

 ///
 /// When  is  the IP address will be treated remote device's IP address,
 /// opposite the connection will bind on this IP address as Passive mode.
 ///
 IPAddress IpAddress { get; }

 ///
 /// When  is  the port number will be treated remote device's TCP port number,
 /// opposite the connection will bind on the port number as Passive mode.
 ///
 int Port { get; }

 ///
 /// Remote device's IP address.

 /// In Active mode, it is the same as IPAddress property

 /// In Passive mode, remote IP Address can be resolved successfully only
 /// when  is  or ,
 /// otherwise, return "N/A"
 ///
 string DeviceIpAddress { get; }
 bool LinkTestEnabled { get; set; }
 void Start(CancellationToken cancellation);
 void Reconnect();

 internal Task SendAsync(ReadOnlyMemory buffer, CancellationToken cancellationToken);
 internal IAsyncEnumerable<(MessageHeader header, Item? rootItem)> GetDataMessages(CancellationToken cancellation);
}