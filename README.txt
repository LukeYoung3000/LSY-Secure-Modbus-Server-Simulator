Description: 
A limited feature modbus server simulator that uses the NModbus.v4 (v4.0.0-alpha010) library.
Most modbus server simulators do not implement modbus TLS.
This simulator includes the ability to wrap raw modbus TCP data with secure TLS by selecting the TLS protocol
and providing a server certificate .pfx file and password. 

Usage:
- Download the latest version of the simulator in the releases section of this repo.
- Make sure you have .NET 8 runtime installed.
- Run "ModbusServer-Simulator.exe".

Limitations:
- Only read holding registers (FC3) in implemented.
- Only server certs are implemented, not currently able to request and validate client certs.
- No modbus exception codes are returned to the modbus client.

Testing:
- A standard modbus client/polling software was used with TLS wrapping via stunnel (TLS proxy software).
- Certificates were generated using XCA (certificate and key management software).

Links:
NModbus.v4 - https://github.com/NModbus/NModbus.v4/tree/v4.0.0-alpha010
.Net 8 Runtime - https://dotnet.microsoft.com/en-us/download/dotnet/8.0/runtime
Stunnel TLS Proxy - https://www.stunnel.org/
XCA Certificate Manager - https://hohnstaedt.de/xca